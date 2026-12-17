using System;
using System.Collections.Generic;
using UnityEngine;

namespace RideSafe.Module01
{
    /// <summary>
    /// Encadena el módulo completo: lleva al aprendiz por las zonas de protección
    /// personal, cierra esa sección con su reporte, pasa a las zonas del vehículo y
    /// cierra la segunda.
    /// <para>
    /// Las zonas del vehículo salen del <see cref="VehicleProfileSO"/> elegido. El
    /// director tiene un perfil por vehículo y <see cref="SelectVehicle"/> decide cuál,
    /// porque con un solo perfil serializado elegir patinete recorría las zonas de la
    /// bici. Quien elige es <c>Module01Experience</c>, que es quien tiene el contexto.
    /// </para>
    /// <para>
    /// El libro se reinicia entre secciones porque son dos entregas independientes: lo
    /// que el aprendiz tomó del estante no puede contar como un componente inspeccionado.
    /// </para>
    /// </summary>
    [AddComponentMenu("RideSafe/Module 01/Module 01 Director")]
    public class Module01Director : MonoBehaviour
    {
        [SerializeField] private Module01CatalogSO _catalog;

        [Tooltip("Un perfil por vehículo elegible. El módulo 0 decide cuál con SelectVehicle.")]
        [SerializeField] private List<VehicleProfileSO> _vehicles = new List<VehicleProfileSO>();

        [Tooltip("Opcional: enciende la malla del vehículo elegido y apaga las demás.")]
        [SerializeField] private VehicleStage _stage;

        /// <summary>El escenario del vehículo, para que el flujo pueda esperar a que acabe de girar.</summary>
        public VehicleStage Stage => _stage;

        [SerializeField] private GuidedTour _tour;
        [SerializeField] private ZoneRunner _runner;
        [SerializeField] private ReportPresenter _report;

        [Tooltip("Arranca solo al entrar en Play. Apagalo si lo dispara el modulo 0.")]
        [SerializeField] private bool _beginOnStart;
        [SerializeField] private bool _manualProgress;
        private bool _awaitingReview;
        public bool InVehicleSection => _inVehicleSection;
        public bool IsLastZone => _index == ActiveList.Count - 1;

        /// <summary>
        /// La primera estación de la sección en curso: no tiene anterior. No se vuelve al módulo 0
        /// desde la primera de los EPP, ni a los EPP —ya enviados— desde la primera del vehículo.
        /// </summary>
        public bool IsFirstZone => _index <= 0;

        /// <summary>Id de la jurisdicción del módulo 0. Decide qué EPP es esencial al calificar.</summary>
        public string Jurisdiction { get; set; }
        public event Action<ZoneSO> ZoneEntered;
        public SelectionReport PersonalReport { get; private set; }
        public SelectionReport VehicleReport { get; private set; }

        /// <summary>
        /// Nota de cada sección, calculada contra el catálogo acotado de esa sección.
        /// <para>
        /// Se calcula aquí y no en la pantalla final porque aquí es donde existe ese catálogo
        /// acotado: desde fuera solo se ve el catálogo entero, y puntuar el reporte personal
        /// contra él daría por omitidos los cinco puntos del vehículo.
        /// </para>
        /// </summary>
        public SelectionScore PersonalScore { get; private set; }
        public SelectionScore VehicleScore { get; private set; }

        /// <summary>
        /// La nota con la que se cierra el módulo: el <b>promedio</b> de las dos secciones, cada
        /// una sobre 100 (PO, 2026-10-29). Con 70 o menos repite el módulo entero.
        /// </summary>
        public FinalScore ModuleScore => SelectionScore.Average(PersonalScore, VehicleScore);

        private readonly List<ZoneSO> _personalZones = new List<ZoneSO>();
        private readonly List<ZoneSO> _vehicleZones = new List<ZoneSO>();

        /// <summary>Las zonas de la inspección del vehículo elegido: de ahí sale el total del progreso (06 en la bici, 05 en la patineta).</summary>
        public IReadOnlyList<ZoneSO> VehicleZones => _vehicleZones;
        private int _index = -1;
        private bool _inVehicleSection;
        private bool _subscribed;
        private VehicleProfileSO _selected;

        public event Action<SelectionReport> PersonalSectionCompleted;
        public event Action<SelectionReport> VehicleSectionCompleted;
        public event Action Finished;

        public ZoneSO CurrentZone { get; private set; }
        public bool IsFinished { get; private set; }

        private void Start()
        {
            if (_beginOnStart)
                Begin();
        }

        private void OnDisable() => Unsubscribe();

        private void OnDestroy()
        {
            if (_catalog != null)
                ReleaseVehicleViews();
        }

        public void Begin()
        {
            if (_catalog == null || _runner == null)
            {
                Debug.LogError("[Module01] El director necesita catalogo y ZoneRunner.", this);
                return;
            }

            VehicleProfileSO vehicle = SelectedVehicle;
            string vehicleValue = vehicle != null ? vehicle.VehicleContextValue : null;

            // Con lo que aplica al vehículo elegido y nada más: la alforja no aparece con el
            // scooter ni la mochila con la e-bike (hoja, «Aplicabilidad»). Filtrar aquí, al armar
            // la vuelta, es lo que hace que el recorrido, la nota y el reporte cuadren solos.
            ReleaseVehicleViews();
            foreach (ZoneSO zone in _catalog.Zones)
                if (zone != null)
                    _personalZones.Add(zone.ForVehicle(vehicleValue));
            ShowOnlyItemsFor(vehicleValue);

            if (vehicle != null)
            {
                // Una sola parada con todos los puntos (reunión 09-12): todos los aros de una vez.
                // Las zonas del perfil ya miraban igual —la bici a 0°, la patineta a −90°—.
                List<ZoneSO> zones = new List<ZoneSO>();
                foreach (ZoneSO zone in vehicle.InspectionZones)
                    if (zone != null)
                        zones.Add(zone);
                if (zones.Count > 0)
                    _vehicleZones.Add(ZoneSO.Merge(zones));
            }

            IsFinished = false;
            _awaitingReview = false;
            PersonalReport = VehicleReport = null;
            PersonalScore = VehicleScore = default;
            _inVehicleSection = false;
            _index = -1;
            _runner.Ledger.Clear();

            Subscribe();
            Advance();
        }

        /// <summary>Suelta las copias por vehículo de la vuelta anterior; las zonas del catálogo se quedan.</summary>
        private void ReleaseVehicleViews()
        {
            HashSet<ZoneSO> assets = new HashSet<ZoneSO>(_catalog.Zones);
            foreach (ZoneSO zone in _personalZones)
                if (zone != null && !assets.Contains(zone))
                {
                    if (Application.isPlaying) Destroy(zone);
                    else DestroyImmediate(zone);
                }
            _personalZones.Clear();
            foreach (ZoneSO zone in _vehicleZones)
                if (zone != null && zone.Primary != zone)
                {
                    if (Application.isPlaying) Destroy(zone);
                    else DestroyImmediate(zone);
                }
            _vehicleZones.Clear();
        }

        /// <summary>
        /// Enciende en el garaje los EPP que aplican al vehículo y apaga los que no: elegir el
        /// scooter esconde la alforja de la mesa, no solo la saca de la nota.
        /// </summary>
        private void ShowOnlyItemsFor(string vehicleValue)
        {
            Dictionary<string, bool> shows = new Dictionary<string, bool>();
            foreach (SafetyItemSO item in _catalog.AllItems)
                shows[item.ItemId] = item.AppliesTo(vehicleValue);

            foreach (WorldObjectTaskEntity entity in FindObjectsByType<WorldObjectTaskEntity>(
                         FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (shows.TryGetValue(entity.ItemId, out bool show) && entity.gameObject.activeSelf != show)
                    entity.gameObject.SetActive(show);
        }

        private void Subscribe()
        {
            if (_subscribed)
                return;
            _runner.ZoneCompleted += HandleZoneCompleted;
            _subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!_subscribed || _runner == null)
                return;
            _runner.ZoneCompleted -= HandleZoneCompleted;
            _subscribed = false;
        }

        private List<ZoneSO> ActiveList => _inVehicleSection ? _vehicleZones : _personalZones;

        private void HandleZoneCompleted(ZoneSO zone) { if (!_manualProgress) Advance(); }

        public void AdvanceZone()
        {
            if (_manualProgress && !_awaitingReview && !IsFinished) Advance();
        }

        public void PreviousZone()
        {
            if (_manualProgress && !_awaitingReview && _index > 0) { _index--; EnterZone(ActiveList[_index]); }
        }

        public void ContinueAfterReview()
        {
            if (!_awaitingReview) return;
            _awaitingReview = false;

            // Reprobada la sección, aquí ya se vio el video —este método es lo que se llama al
            // terminarlo— y toca repetir la selección entera desde el checkpoint inicial.
            if ((_inVehicleSection ? VehicleScore : PersonalScore).FailsExam)
            {
                if (_inVehicleSection)
                    RestartVehicleSection();
                else
                    RestartSelection();
                return;
            }

            if (!_inVehicleSection)
            {
                _inVehicleSection = true;
                _index = -1;
                _runner.Ledger.Clear();
                Advance();
            }
            else { CurrentZone = null; IsFinished = true; Unsubscribe(); Finished?.Invoke(); }
        }

        /// <summary>
        /// Vuelta al checkpoint inicial: se repite la selección entera, no solo la sección que
        /// se suspendió (documento del equipo, 2026-11-04: «repetir la selección completa»).
        /// <para>
        /// Deja el estado como lo deja <see cref="Begin"/>, salvo las listas de zona y la
        /// suscripción, que ya están hechas y no cambian entre vueltas.
        /// </para>
        /// </summary>
        private void RestartSelection()
        {
            PersonalReport = VehicleReport = null;
            PersonalScore = VehicleScore = default;
            _inVehicleSection = false;
            _index = -1;
            _runner.Ledger.Clear();
            Advance();
        }

        /// <summary>
        /// Con el vehículo sin revisar se repite su revisión, no el módulo: los EPP ya se enviaron y
        /// aprobaron, y volver a la mesa no le enseña nada de lo que le faltó (PO, 2026-11-06).
        /// </summary>
        private void RestartVehicleSection()
        {
            VehicleReport = null;
            VehicleScore = default;
            _index = -1;
            _runner.Ledger.Clear();
            Advance();
        }

        private void Advance()
        {
            _index++;

            if (_index < ActiveList.Count)
            {
                EnterZone(ActiveList[_index]);
                return;
            }

            // Se acabó la lista en curso: cerrar la sección.
            SelectionReport report = Grade();
            if (_manualProgress)
            {
                _awaitingReview = true;
                _runner.Begin(null);
                if (_inVehicleSection) { VehicleReport = report; VehicleSectionCompleted?.Invoke(report); }
                else { PersonalReport = report; PersonalSectionCompleted?.Invoke(report); }
                return;
            }

            if (!_inVehicleSection)
            {
                // Sin la lista de ReportPresenter: el cliente quiere las tarjetas con el render
                // (reunión 2026-11-11), y las pinta Module01Experience al recibir el evento.
                PersonalSectionCompleted?.Invoke(report);

                _inVehicleSection = true;
                _index = -1;
                _runner.Ledger.Clear();
                Advance();
                return;
            }

            VehicleSectionCompleted?.Invoke(report);

            CurrentZone = null;
            IsFinished = true;
            Unsubscribe();
            Finished?.Invoke();
        }

        /// <summary>
        /// En las zonas personales el aprendiz viaja entre estaciones. En las del vehículo
        /// no: se queda en el punto de exhibición y es el vehículo el que gira para enseñar
        /// cada zona. Por eso solo se llama al recorrido cuando el ancla cambia de verdad —
        /// si no, cada zona del vehículo metería un fundido a negro que taparía el giro,
        /// que es justo lo que hay que ver.
        /// </summary>
        private void EnterZone(ZoneSO zone)
        {
            CurrentZone = zone;

            // El punto unico de exhibicion solo manda si la escena ya tiene su ancla. Mientras
            // no exista, cada zona del vehiculo sigue teniendo la suya y el recorrido es el de
            // siempre: asi el codigo nuevo no rompe una escena que aun no se ha remontado.
            bool singleViewpoint = _inVehicleSection && _tour != null && _tour.HasAnchor(VehicleAnchorId);
            string anchorId = singleViewpoint ? VehicleAnchorId : zone.ZoneId;
            if (_tour != null && _tour.CurrentZoneId != anchorId)
                _tour.TryGoTo(anchorId);

            if (_inVehicleSection && _stage != null)
                _stage.FaceYaw(SelectedVehicle != null ? SelectedVehicle.YawFor(zone) : 0f);

            _runner.Begin(zone);
            ZoneEntered?.Invoke(zone);
        }

        /// <summary>Ancla única desde la que se mira el vehículo, sea cual sea la zona.</summary>
        public const string VehicleAnchorId = "vehicle";

        /// <summary>
        /// Gradúa contra un catálogo que contiene solo las zonas de la sección que
        /// cierra, para que el reporte del vehículo no liste elementos personales.
        /// </summary>
        private SelectionReport Grade()
        {
            Module01CatalogSO scope = ScriptableObject.CreateInstance<Module01CatalogSO>();
            scope.ConfigureForTests(ActiveList);
            SelectionReport report = SelectionGrader.Grade(scope, _runner.Ledger, Jurisdiction);

            SelectionScore score = SelectionScore.Of(scope, report, null, Jurisdiction);
            if (_inVehicleSection)
                VehicleScore = score;
            else
                PersonalScore = score;

            if (Application.isPlaying)
                Destroy(scope);
            else
                DestroyImmediate(scope);

            return report;
        }

        /// <summary>
        /// El perfil en uso: el elegido, y mientras nadie elija, el primero de la lista.
        /// Nunca queda en null teniendo perfiles, porque un vehículo sin zonas salta la
        /// sección entera sin que nadie se entere.
        /// </summary>
        public VehicleProfileSO SelectedVehicle
        {
            get
            {
                if (_selected != null)
                    return _selected;
                foreach (VehicleProfileSO profile in _vehicles)
                    if (profile != null)
                        return profile;
                return null;
            }
        }

        /// <summary>
        /// Lo que el aprendiz eligió en el panel Vehicle. Llamar antes de
        /// <see cref="Begin"/>, que es donde se arma el recorrido.
        /// </summary>
        public void SelectVehicle(string vehicleContextValue)
        {
            string wanted = Normalize(vehicleContextValue);
            foreach (VehicleProfileSO profile in _vehicles)
            {
                if (profile == null || profile.VehicleContextValue != wanted)
                    continue;

                _selected = profile;
                // Con el perfil y no con su clave: es el perfil quien sabe qué piezas de la
                // malla se delinean, y sin él el escenario solo puede encender y apagar.
                if (_stage != null)
                    _stage.Show(profile);
                return;
            }

            Debug.LogError(
                $"[Module01] No hay perfil de vehiculo para '{vehicleContextValue}'. Sigue el anterior.", this);
        }

        private static string Normalize(string value) =>
            string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim().ToLowerInvariant();

        /// <summary>Solo para tests: inyecta las dependencias sin pasar por el inspector.</summary>
        public void ConfigureForTests(Module01CatalogSO catalog, VehicleProfileSO vehicle,
                                      GuidedTour tour, ZoneRunner runner, ReportPresenter report)
            => ConfigureForTests(catalog, new[] { vehicle }, tour, runner, report);

        /// <summary>Solo para tests: varios perfiles, como los tendrá la escena.</summary>
        public void ConfigureForTests(Module01CatalogSO catalog, IEnumerable<VehicleProfileSO> vehicles,
                                      GuidedTour tour, ZoneRunner runner, ReportPresenter report)
        {
            _catalog = catalog;
            _vehicles = new List<VehicleProfileSO>(vehicles);
            _selected = null;
            _tour = tour;
            _runner = runner;
            _report = report;
        }

        /// <summary>Solo para tests: el escenario que enciende y apaga las mallas.</summary>
        public void ConfigureStageForTests(VehicleStage stage) => _stage = stage;
    }
}

