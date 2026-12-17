using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cachacos;
using RideSafe.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Video;

namespace RideSafe.Module01
{
    /// <summary>Presentation flow shared by onboarding and the editor's quick-start command.</summary>
    public class Module01Experience : MonoBehaviour
    {
        [SerializeField] private Module01Director _director;
        [SerializeField] private Module01Binding _binding;
        [SerializeField] private GuidedTour _tour;
        [SerializeField] private ItemInspector _inspector;
        [SerializeField] private ZoneRunner _runner;
        [SerializeField] private ModuleUI _onboarding;
        [SerializeField] private Transform _door;
        [SerializeField] private Transform _camera;
        [SerializeField] private SubtitleView _subtitles;
        [SerializeField] private VideoPlayer _video;
        [SerializeField] private GameObject _sidebar;
        [SerializeField] private GameObject _navigation;
        private Button _previousZoneButton;
        [SerializeField] private GameObject _decision;
        [SerializeField] private GameObject _instruction;
        [SerializeField] private TMP_Text _instructionText;
        [Tooltip("«02 / 06» del encabezado de inspección (gramática G4). Lo crea Module01Review1130 dentro del cartel.")]
        [SerializeField] private TMP_Text _inspectionCounter;
        [Tooltip("Barra segmentada del encabezado de inspección (G4, G10).")]
        [SerializeField] private InspectionProgressBar _progressBar;
        [SerializeField] private Module01CatalogSO _allItems;
        [Tooltip("Atenúa el garaje durante los videos. Opcional: sin él no hay efecto cine.")]
        [SerializeField] private TheaterMode _theater;
        [Tooltip("Burbuja oscura alrededor de la cabeza mientras hay un punto del vehiculo abierto.")]
        [SerializeField] private FocusDome _focus;
        [Tooltip("El logo de la pared bajo el que se centra la primera «¡Felicitaciones!» (T10).")]
        [SerializeField] private Renderer _wallLogo;
        [Tooltip("Barra de salida del reporte final: «Continuar al Módulo 2» y «Repetir Módulo».")]
        [SerializeField] private GameObject _result;

        [Tooltip("Panel de la nota final: las dos secciones, su promedio y el veredicto.")]
        [SerializeField] private GameObject _finalScorePanel;
        // El panel aparte de la nota final y sus textos: desde el 2026-10-29 la nota va dentro de
        // «Mi Elección» (ScoreNote) y el panel solo se apaga. Siguen cableados por el constructor.
        [SerializeField] private TMP_Text _finalAverageText;
        [SerializeField] private TMP_Text _finalSectionsText;
        [SerializeField] private TMP_Text _finalVerdictText;
        [Tooltip("Con un asset aquí, Begin salta las pantallas del módulo 0 y usa estos valores. Vacío corre el onboarding completo.")]
        [SerializeField] private Module00SettingsSO _quickStart;
        public UnityEvent onOrientation = new UnityEvent();
        public UnityEvent onLeaveOrientation = new UnityEvent();

        /// <summary>
        /// El aprendiz aprobó y pulsó «Continuar al Módulo 2». Es un evento y no una llamada
        /// porque el módulo 2 todavía no existe: cuando exista, se engancha aquí sin tocar esta
        /// clase. Mientras tanto el botón sigue siendo honesto —solo se enciende al aprobar—,
        /// simplemente no lleva a ningún sitio.
        /// </summary>
        public UnityEvent onContinueToModule2 = new UnityEvent();

        /// <summary>Se abre la bienvenida del módulo 0: la voz que explica cómo usar el control (cliente, 2026-11-11).</summary>
        public UnityEvent onWelcome = new UnityEvent();
        public UnityEvent onLeaveWelcome = new UnityEvent();

        /// <summary>Empieza la sección de EPP: la instrucción hablada (cliente, 2026-11-11).</summary>
        public UnityEvent onSelectionStarted = new UnityEvent();

        /// <summary>
        /// Llega a la primera zona del vehículo: la voz de entrada a la sección (M02_Welcome, hoja del
        /// cliente). Suena una sola vez en el módulo.
        /// </summary>
        public UnityEvent onVehicleSectionStarted = new UnityEvent();

        /// <summary>
        /// El aprendiz actúa —abre un elemento o cambia de estación—: corta la instrucción hablada.
        /// Su subtítulo dura unos 10 s y, si sigue, se pisa con el nombre del podio y los botones.
        /// </summary>
        public UnityEvent onLearnerActs = new UnityEvent();

        /// <summary>
        /// Los veredictos, para sus voces: aprobó la sección de EPP, no aprobó la de EPP o la del
        /// vehículo, y completó el módulo. <see cref="onLeaveAchievement"/> las corta al pulsar.
        /// </summary>
        public UnityEvent onEppPassed = new UnityEvent();
        public UnityEvent onEppFailed = new UnityEvent();
        public UnityEvent onVehicleFailed = new UnityEvent();
        public UnityEvent onModuleCompleted = new UnityEvent();
        public UnityEvent onLeaveAchievement = new UnityEvent();

        /// <summary>Panel de logro: la felicitación al aprobar una sección y el cierre del módulo.</summary>
        public const string AchievementPanel = "Achievement";
        public string Phase { get; private set; } = "Outside";
        public bool SubtitlesEnabled { get; private set; } = true;
        /// <summary>Lo que el módulo 0 dejó decidido. Es lo que leen los requisitos de secuencia.</summary>
        public Module01Context Context { get; } = new Module01Context();
        private ILocalizationProvider _localization;
        /// <summary>The language the module 0 screens open in (PO, 2026-10-29).</summary>
        public const string DefaultLanguage = "en";
        private bool _started;
        private bool _videoComplete;
        private List<ComparisonEntry> _personalEntries;
        private List<ComparisonEntry> _vehicleEntries;
        /// <summary>The vehicle section's result, kept for the go/no-go that now comes after its review.</summary>
        private SelectionReport _vehicleReport;
        private string _instructionKey;
        private readonly List<(Button button, UnityAction action)> _listeners = new List<(Button, UnityAction)>();

        private void Start()
        {
            _localization = ServiceLocator.Instance.RequestService<ILocalizationProvider>();
            if (_localization != null) _localization.LanguageChanged += RefreshInstruction;
            // El progreso de la inspección se actualiza por evento, no en Update (unity-ui-patterns).
            _runner.Ledger.Added += HandleLedgerChanged;
            _runner.Ledger.Removed += HandleLedgerChanged;
            _runner.Ledger.Cleared += RefreshInspectionProgress;
            // Un único contexto para toda la sesión: el onboarding lo va llenando a medida que
            // el aprendiz elige, y el runner lee de ahí. Acepta asignación antes o después de su Awake.
            var service = GetComponent<RideSafe.TaskSequence.TaskSequenceService>();
            if (service != null) service.ContextLookup = Context.Lookup;
            _sidebar = _binding.Sidebar;
            _binding.Module.gameObject.SetActive(true);
            _binding.Module.HideAll();
            // El «¿qué decides?» y la barra del resumen general ya no salen (reunión del 2026-11-11):
            // cada sección cierra con su resumen y el módulo con el panel de logro.
            _sidebar.SetActive(false); _navigation.SetActive(false); _decision.SetActive(false); _instruction.SetActive(false);
            if (_result != null) _result.SetActive(false);
            Bind(_binding.Module.Get<RectTransform>(AchievementPanel), "ContinueButton", ContinueFromAchievement);
            Bind(_binding.Module.Get<RectTransform>("Orientation"), "StartButton", StartZones);
            Bind(_binding.Module.Get<RectTransform>("Orientation"), "RepeatAudioButton", () => onOrientation.Invoke());
            Bind(_navigation.transform, "NextZoneButton", NextZone);
            Bind(_navigation.transform, "PreviousZoneButton", PreviousZone);
            _previousZoneButton = Find<Button>(_navigation.transform, "PreviousZoneButton");
            Bind(_binding.Module.Get<RectTransform>("ReviewChoices"), "KeepChoosingButton", KeepChoosing);
            Bind(_binding.Module.Get<RectTransform>("ReviewChoices"), "ConfirmButton", Submit);
            Bind(_binding.Comparison.transform, "ExplainButton", ShowVerdict);
            Bind(_binding.Explanation.transform, "PauseButton", () => { if (_video.isPlaying) _video.Pause(); else _video.Play(); });
            Bind(_binding.Explanation.transform, "ReplayButton", () => { _video.time = 0; _video.Play(); });
            Bind(_binding.Explanation.transform, "ContinueButton", FinishVideo);
            _director.ZoneEntered += EnterZone;
            _director.PersonalSectionCompleted += ShowPersonalReport;
            _director.VehicleSectionCompleted += ShowVehicleReport;
            _director.Finished += ShowModuleComplete;
            _inspector.Accepted += _ => _navigation.SetActive(Phase == "Choosing" && !_explaining);
            _inspector.Declined += _ => _navigation.SetActive(Phase == "Choosing" && !_explaining);
            // Actuar corta la voz de la sección sin pasar por su onFinished: la navegación vuelve igual.
            onLearnerActs.AddListener(ReleaseNavigation);
            // Los botones de estación cuelgan bajos: en la parada del logo la mesa queda más cerca que
            // ellos y los tapaba (PO, 2026-12-04). Mismo arreglo que los subtítulos, en PC y en el visor.
            SubtitleView.DrawOnTop(_navigation.transform);
            // Lo mismo con el botón del puntaje de los EPP: lo tapaba la mesa (reunión 09-12).
            Button scoreContinue = Find<Button>(_binding.Comparison.transform, "ExplainButton");
            if (scoreContinue != null) SubtitleView.DrawOnTop(scoreContinue);
            // Foco al revisar (Cindy, 2026-10-23): con el popup abierto se oscurece todo -el vehiculo
            // incluido- menos el popup y el pedestal, con fundido. Desde el 2026-10-26 tambien en las
            // mesas de EPP, para que destaque el elemento elegido: las tres quedan a 2,6 m o mas del
            // punto de vista y el radio es 1,6 (FocusDomeSceneTests).
            _inspector.Presenting += _ => { if (_focus != null) _focus.SetOn(true); };
            // T9: abrir un objeto en los EPP retira la instrucción de la primera parada, y no vuelve.
            _inspector.Presenting += _ => { if (!_director.InVehicleSection) _instructionKey = null; };
            _inspector.Presenting += _ => onLearnerActs.Invoke();
            _inspector.Accepted += _ => { if (_focus != null) _focus.SetOn(false); };
            _inspector.Declined += _ => { if (_focus != null) _focus.SetOn(false); };
            _inspector.Dismissed += () => { if (_focus != null && _focus.IsOn) _focus.SetOn(false); };
            _video.loopPointReached += VideoEnded;
            _video.errorReceived += VideoError;
            if (_onboarding != null)
            {
                Bind(_onboarding.Get<RectTransform>("Welcome"), "BeginButton", Begin);
                var language = _onboarding.Get<ChoicePanel>("Language");
                language.onSelectionChanged.AddListener(SetLanguage);
                language.onContinue.AddListener(id => { SetLanguage(id); _onboarding.Show("Jurisdiction"); });
                // Las elecciones del módulo 0 se publican en el contexto, no solo pasan de pantalla:
                // de esto depende que elegir escooter corra sus secuencias y no las de la e-bike.
                _onboarding.Get<ChoicePanel>("Jurisdiction").onContinue.AddListener(id => { Context.Set(Module01Context.JurisdictionKey, id); _onboarding.Show("Vehicle"); });
                _onboarding.Get<ChoicePanel>("Vehicle").onContinue.AddListener(id => { Context.Set(Module01Context.VehicleKey, id); _onboarding.Show("Comfort"); });
                _onboarding.Get<ComfortSettingsPanel>("Comfort").onStart.AddListener(StartFromOnboarding);
                // Atrás, a la pantalla anterior. Cindy, 2026-10-21: lo pulsaba y no pasaba nada,
                // porque se cableó cada Continuar y ningún Atrás. Vehículo no lleva: tiene «Cambiar».
                language.onBack.AddListener(() => _onboarding.Show("Welcome"));
                _onboarding.Get<ChoicePanel>("Jurisdiction").onBack.AddListener(() => _onboarding.Show("Language"));
                Bind(_onboarding.Get<RectTransform>("Comfort"), "BackButton", () => _onboarding.Show("Vehicle"));
                // Every session opens in English (PO, 2026-10-29), whatever the device's language or
                // the one chosen last time (I2 remembers it); the learner picks theirs on the next screen.
                SetLanguage(DefaultLanguage);
                onWelcome.Invoke();
            }
        }
        /// <summary>Begin: con parámetros de prueba asignados entra al módulo 1; si no, al onboarding.</summary>
        private void Begin()
        {
            onLeaveWelcome.Invoke();
            if (_quickStart == null) { _onboarding.Show("Language"); return; }
            Apply(_quickStart);
            StartEntrance();
        }
        private void SetLanguage(string value)
        {
            _localization?.SetLanguage(value);
            Context.Set(Module01Context.LanguageKey, value);
        }
        /// <summary>Aplica una pasada escrita del módulo 0: idioma, jurisdicción, vehículo y confort.</summary>
        private void Apply(Module00SettingsSO settings)
        {
            SetLanguage(settings.Language);
            Context.Set(Module01Context.JurisdictionKey, settings.Jurisdiction);
            Context.Set(Module01Context.VehicleKey, settings.Vehicle);
            ApplyComfort(settings.Comfort);
        }
        private void ApplyComfort(ComfortSettings settings)
        {
            SubtitlesEnabled = settings.Subtitles;
            _subtitles.SetSubtitlesEnabled(settings.Subtitles);
            _subtitles.SetTextScale(settings.TextScalePercent);
        }
        private void StartFromOnboarding(ComfortSettings settings)
        {
            ApplyComfort(settings);
            StartEntrance();
        }
        /// <summary>
        /// Entrada para el menú de pruebas del Editor: salta las pantallas del módulo 0 y conserva
        /// la entrada real al garaje. Sin asset asignado no inventa valores, avisa.
        /// </summary>
        public void StartWithDefaults(Module00SettingsSO settings = null)
        {
            var scripted = settings ?? _quickStart;
            if (scripted == null) { Debug.LogError("[Module01] Falta el asset de parametros del modulo 0 en _quickStart."); return; }
            Apply(scripted);
            StartEntrance();
        }
        private void StartEntrance()
        {
            if (_started) return;
            _started = true;
            // Apagar el onboarding lo hace Entrance, con la pantalla ya en negro: hacerlo aqui
            // dejaba ver el garaje un instante antes del fundido.
            StartCoroutine(Entrance());
        }
        private IEnumerator Entrance()
        {
            Phase = "Entrance";
            // A negro antes de dejar el modulo 0 y de vuelta ya dentro del garaje: el corte
            // entre la pantalla de configuracion y el mundo 3D es el salto mas brusco del
            // recorrido, y en VR un corte asi es justo lo que marea.
            yield return _tour.FadeToBlack();
            if (_onboarding != null) _onboarding.gameObject.SetActive(false);
            yield return _tour.FadeFromBlack();

            Vector3 closed = _door.position;
            float elapsed = 0;
            while (elapsed < .8f) { elapsed += Time.unscaledDeltaTime; _door.position = Vector3.Lerp(closed, closed + Vector3.up * 3.2f, elapsed / .8f); yield return null; }
            // La primera estación sale del catálogo, no de un nombre escrito aquí. Con las
            // mesas de la biblioteca del cliente «head» dejó de existir, y un TryGoTo a una
            // zona que no está no falla: deja al aprendiz plantado en la puerta mirando el
            // garaje, sin un solo error en consola.
            _tour.TryGoTo(FirstZoneId());
            while (_tour.IsMoving) yield return null;
            _binding.Module.Show("Orientation");
            Phase = "Orientation";
            onOrientation.Invoke();
        }
        /// <summary>
        /// La primera estación del recorrido, tomada del catálogo.
        /// <para>
        /// Antes esto era el literal <c>"head"</c>. Al pasar a las mesas de la biblioteca del
        /// cliente esa zona dejó de existir, y <see cref="GuidedTour.TryGoTo"/> con un id
        /// desconocido <b>no revienta</b>: devuelve false y el aprendiz se queda en la puerta
        /// sin que nada lo avise. Derivarlo del dato es lo que impide que vuelva a pasar al
        /// próximo cambio de catálogo.
        /// </para>
        /// </summary>
        private string FirstZoneId()
        {
            if (_allItems != null)
                foreach (ZoneSO zone in _allItems.Zones)
                    if (zone != null && !string.IsNullOrWhiteSpace(zone.ZoneId))
                        return zone.ZoneId;

            Debug.LogError("[Module01] El catálogo no tiene ninguna zona: el recorrido no "
                           + "puede empezar. Revisa SO_Module01Catalog.", this);
            return string.Empty;
        }

        private void StartZones()
        {
            onLeaveOrientation.Invoke();
            _binding.PreparationList.Clear();
            // El director no consulta el contexto: quien lo tiene es esta clase. Va antes
            // de Begin, que es donde se arma el recorrido del vehiculo.
            _director.SelectVehicle(Context.Get(Module01Context.VehicleKey));
            _director.Jurisdiction = Context.Get(Module01Context.JurisdictionKey);
            _director.Begin();
            onSelectionStarted.Invoke();
        }
        private void EnterZone(ZoneSO zone) { onLearnerActs.Invoke(); StartCoroutine(Arrive(zone)); }
        private IEnumerator Arrive(ZoneSO zone)
        {
            Phase = "Moving";
            _runner.Begin(null);
            _binding.Module.HideAll(); _sidebar.SetActive(false); _navigation.SetActive(false); _instruction.SetActive(false);
            while (_tour.IsMoving) yield return null;
            // Y tambien a que el vehiculo acabe de girar. En las zonas del vehiculo no hay
            // teletransporte, asi que sin esta espera la zona se daba por lista al instante y
            // el aprendiz podia pulsar un punto que todavia estaba viajando: medido, el de las
            // llantas se quedaba un 5 % por debajo del borde inferior de la pantalla.
            while (_director.Stage != null && _director.Stage.IsTurning) yield return null;
            _runner.Begin(zone);
            _inspector.SetQuestion(_director.InVehicleSection ? "M1/Inspect_Question" : "M1/Confirm_Question");
            // ✓ es primaria al confirmar una revisión del vehículo y neutral, igual que ✕, en los EPP (G2).
            _inspector.SetAcceptEmphasis(_director.InVehicleSection);
            // Durante la inspección no hay checklist completo: el encabezado lleva el progreso (G4, G10).
            _sidebar.SetActive(!_director.InVehicleSection); _navigation.SetActive(!_explaining);
            // Sin estación anterior en la primera de cada sección, el botón no se enseña: ahí no
            // hacía nada (Cindy, 2026-10-21).
            if (_previousZoneButton != null) _previousZoneButton.gameObject.SetActive(!_director.IsFirstZone);
            _instructionKey = _director.InVehicleSection ? VehicleSectionTitleKey : FirstStopHintKey();
            RefreshInstruction();
            RefreshInspectionProgress();
            Phase = "Choosing";
            // Una sola vez: ni al volver con «Estación anterior» ni al repetir la sección.
            if (_director.InVehicleSection && !_vehicleIntroDone) { _vehicleIntroDone = true; onVehicleSectionStarted.Invoke(); }
        }
        private bool _vehicleIntroDone;

        /// <summary>
        /// Revisión 24-11, T9: en los EPP no hay cartel por estación. La instrucción sale una vez, en la
        /// primera parada tras «Iniciar», y no vuelve: ni al regresar ni al repetir la sección. Se pone a
        /// false solo con una sesión nueva.
        /// </summary>
        private bool _selectionHintShown;

        public const string SelectionHintKey = "M1/Choose_Instruction";

        private string FirstStopHintKey()
        {
            if (_selectionHintShown) return null;
            _selectionHintShown = true;
            return SelectionHintKey;
        }

        /// <summary>La regla del cartel, en un solo sitio: hay algo que decir, se puede ver y no hay ficha abierta.</summary>
        private bool ShouldShowInstruction() =>
            ShowsSign() && !string.IsNullOrEmpty(_instructionKey) && !_inspector.IsPresenting
            && (Phase == "Choosing" || Phase == "Moving");

        private void RefreshInstruction()
        {
            if (string.IsNullOrEmpty(_instructionKey)) { _instruction.SetActive(false); return; }
            bool vehicle = _director.InVehicleSection;
            _instructionText.text = vehicle
                ? HeaderText(UIText.Resolve(_instructionKey))
                : SignText(string.Empty, UIText.Resolve(_instructionKey));
            // El contador va en el margen derecho del texto: el cartel (HugText) cuenta ese margen al abrazarlo.
            Vector4 margin = _instructionText.margin;
            _instructionText.margin = new Vector4(margin.x, margin.y,
                vehicle && _inspectionCounter != null ? InspectionCounterRoom : 0f,
                vehicle && _progressBar != null ? InspectionBarRoom : 0f);
            if (_inspectionCounter != null) _inspectionCounter.gameObject.SetActive(vehicle);
            if (_progressBar != null) _progressBar.gameObject.SetActive(vehicle);
            _instruction.SetActive(ShouldShowInstruction());
        }

        /// <summary>
        /// El cartel de la parada sigue la preferencia de subtítulos: es instrucción. El encabezado de
        /// la inspección no: es sección + progreso (G4) y se ve siempre que no haya ficha abierta.
        /// </summary>
        private bool ShowsSign() => _director.InVehicleSection || SubtitlesEnabled;

        public const string VehicleSectionTitleKey = "M1/Vehicle_Section_Title";

        /// <summary>Nombre del texto «02 / 06» dentro del cartel, para el builder y los tests.</summary>
        public const string InspectionCounterName = "InspectionCounter";

        /// <summary>Hueco a la derecha del título para «02 / 06», en unidades del kit (rol Numeral de 22 + aire).</summary>
        public const float InspectionCounterRoom = 104f;

        /// <summary>Margen de abajo del título para la barra de progreso (4 de barra + aire), en unidades del kit.</summary>
        public const float InspectionBarRoom = 14f;

        /// <summary>El progreso compacto de la inspección: «02 / 06» (G4, G10). Sin término I2: son números.</summary>
        public static string InspectionProgress(int done, int total)
        {
            total = Mathf.Max(0, total);
            return Mathf.Clamp(done, 0, total).ToString("00") + " / " + total.ToString("00");
        }

        /// <summary>
        /// El título del encabezado de inspección: rol Meta de la gramática (G11), en mayúsculas por
        /// estilo y no en I2 —el término va en sentence case y el inglés sale «PRE-RIDE INSPECTION»—.
        /// </summary>
        public static string HeaderText(string title)
        {
            var invariant = System.Globalization.CultureInfo.InvariantCulture;
            // TMP mide el espaciado en em: +8 % es 0.08em. La fuente es la del cartel aprobado (G16).
            string tracking = (UITokens.Type.MetaTracking / 100f).ToString("0.###", invariant) + "em";
            return "<size=" + UITokens.Type.MetaSize.ToString("0.#", invariant) + "><uppercase><cspace=" + tracking + ">"
                   + title + "</cspace></uppercase></size>";
        }

        private void HandleLedgerChanged(string _) => RefreshInspectionProgress();

        /// <summary>Cuenta los puntos del vehículo ya revisados (los que están en el ledger) contra el total.</summary>
        private void RefreshInspectionProgress()
        {
            if (_inspectionCounter == null && _progressBar == null) return;
            var points = new HashSet<string>(_director.VehicleZones.Where(z => z != null)
                .SelectMany(z => z.Items).Where(i => i != null).Select(i => i.ItemId));
            int done = _runner.Ledger.Selected.Count(points.Contains);
            if (_inspectionCounter != null) _inspectionCounter.text = InspectionProgress(done, points.Count);
            if (_progressBar != null) _progressBar.Set(done, points.Count);
        }
        /// <summary>
        /// El cartel de la parada: el nombre como título y la instrucción como subtítulo, separados
        /// y con jerarquía clara (PO, 2026-11-07: «separar título y subtítulo; más contraste entre H1
        /// y H2»). El título más grande y en negrita; la instrucción algo menor y atenuada, con
        /// aire entre los dos. Antes iban a 112 % y 100 %, pegados: se leían como un solo párrafo.
        /// </summary>
        public static string SignText(string title, string instruction) =>
            string.IsNullOrEmpty(title) ? instruction :
            "<line-height=" + SignTitleLineHeight + "%><b><size=" + SignTitleSize + "%>" + title + "</size></b>\n</line-height>" +
            "<size=" + SignInstructionSize + "%><alpha=#" + SignInstructionAlpha + ">" + instruction;

        public const int SignTitleSize = 128, SignTitleLineHeight = 150, SignInstructionSize = 90;
        public const string SignInstructionAlpha = "B3";

        private bool _explaining;

        /// <summary>
        /// Mientras suena la explicación de la sección no hay «Continuar» ni «Estación anterior»: se
        /// saltaba la voz sin oírla (PO, 2026-12-04). Lo llaman el onStarted de esas voces
        /// (Module01Review1130.WireExplanationGate); al acabar, <see cref="ReleaseNavigation"/>.
        /// </summary>
        public void HoldNavigation()
        {
            _explaining = true;
            _navigation.SetActive(false);
        }

        /// <summary>La explicación acabó o el aprendiz actuó: vuelve la navegación de estación.</summary>
        public void ReleaseNavigation() => _explaining = false;

        /// <summary>Si la navegación está retenida por una explicación en curso.</summary>
        public bool NavigationHeld => _explaining;

        private GazeFollower _subtitleFollower;
        private bool? _vehicleSubtitles;

        /// <summary>T12: en la inspección del vehículo, los subtítulos por encima de la bici; fuera, donde siempre.</summary>
        private void RefreshSubtitleProfile()
        {
            bool vehicle = _director.InVehicleSection && (Phase == "Choosing" || Phase == "Moving");
            if (_vehicleSubtitles == vehicle || _subtitles == null) return;
            if (_subtitleFollower == null) _subtitleFollower = _subtitles.GetComponentInParent<GazeFollower>(true);
            if (_subtitleFollower == null) _subtitleFollower = _subtitles.GetComponentInChildren<GazeFollower>(true);
            if (_subtitleFollower == null) return;
            _vehicleSubtitles = vehicle;
            (vehicle ? SubtitleProfile.Vehicle : SubtitleProfile.Default).ApplyTo(_subtitleFollower);
        }

        private void Update()
        {
            RefreshSubtitleProfile();
            if (Phase == "Choosing")
            {
                _navigation.SetActive(!_inspector.IsPresenting && !_explaining);
                _instruction.SetActive(ShouldShowInstruction());
                // El checklist tambien se aparta mientras hay un objeto en el pedestal.
                // Al bajarlo para liberar el centro del campo visual paso a solaparse con el
                // popup de confirmacion -lo caza AssertHudDoesNotOverlap-, y ademas mientras
                // el aprendiz responde "si o no" a un objeto que tiene delante, la lista de lo
                // que lleva elegido no le aporta nada.
                _sidebar.SetActive(!_inspector.IsPresenting && !_director.InVehicleSection);
            }
            if (Phase == "Video")
            {
                _binding.Explanation.SetPlaying(_video.isPlaying);
                if (_video.length > 0) _binding.Explanation.SetVideoProgress((float)(_video.time / _video.length));
            }
        }
        private void NextZone()
        {
            if (Phase != "Choosing" || _inspector.IsPresenting || _tour.IsMoving) return;
            if (!_director.IsLastZone) { _director.AdvanceZone(); return; }
            _runner.Begin(null); _navigation.SetActive(false); _instruction.SetActive(false); _sidebar.SetActive(false);
            // Las dos secciones cierran igual (reunión 09-12): enviar → video → puntaje → aprobó o no.
            // La del vehículo antes se saltaba el «enviar»; ahora confirma los puntos revisados.
            bool vehicle = _director.InVehicleSection;
            Phase = "Review";
            _binding.Module.Show("ReviewChoices");
            RectTransform review = _binding.Module.Get<RectTransform>("ReviewChoices");
            Label(Find<TMP_Text>(review, "Title"), vehicle ? "M1/VehicleReviewChoices_Title" : "M1/Review_Title");
            Label(Find<TMP_Text>(review, "Subtitle"), vehicle ? "M1/VehicleReviewChoices_Subtitle" : "M1/Review_Subtitle");
            Button keep = Find<Button>(review, "KeepChoosingButton");
            if (keep != null) Label(keep.GetComponentInChildren<TMP_Text>(true), vehicle ? "M1/KeepInspecting" : "M1/KeepChoosing");
            // Tarjetas sin icono (PO, 2026-11-04): lo elegido, todavía sin calificar.
            _binding.Module.Get<CardGrid>("ReviewChoices").Show(_runner.Ledger.Selected.Select(ReviewCard).ToList());
        }
        private void PreviousZone() { if (Phase == "Choosing" && !_inspector.IsPresenting) _director.PreviousZone(); }
        private string NameOf(string id) => _allItems.TryGetItem(id, out var item) ? UIText.Resolve(item.NameKey) : id;

        /// <summary>
        /// La tarjeta de un elemento elegido en «Revisa tus elecciones»: su render y su nombre. Un punto
        /// del vehículo lleva el render del vehículo con esa pieza resaltada, como en su revisión.
        /// </summary>
        private ComparisonEntry ReviewCard(string id) =>
            new ComparisonEntry(ItemStatus.Selected, NameOf(id))
            {
                ItemId = id,
                Image = _director.InVehicleSection && _director.SelectedVehicle != null
                    ? _director.SelectedVehicle.RenderFor(id)
                    : _allItems.TryGetItem(id, out var item) ? item.Thumbnail : null,
            };
        private void KeepChoosing() => EnterZone(_director.CurrentZone);
        private void Submit() { if (Phase == "Review") _director.AdvanceZone(); }
        private void ShowPersonalReport(SelectionReport report)
        {
            _personalEntries = Entries(report);
            // Reunión 09-12: tras enviar va el video, y el puntaje después (FinishVideo).
            PlayVideo();
        }
        private void ShowVehicleReport(SelectionReport report)
        {
            // El informe llega por el evento porque todavia no esta publicado en el director:
            // se asigna justo antes de avisar. Se guarda para la decisión, que ahora viene después.
            _vehicleReport = report;
            _vehicleEntries = ReportPresenter.BuildInspectionEntries(_allItems, report, UIText.Resolve);
            // Cada tarjeta, el render del vehículo con esa pieza resaltada (cliente, 2026-11-11).
            VehicleProfileSO vehicle = _director.SelectedVehicle;
            for (int i = 0; i < _vehicleEntries.Count; i++)
            {
                ComparisonEntry entry = _vehicleEntries[i];
                entry.Image = vehicle != null ? vehicle.RenderFor(entry.ItemId) : null;
                _vehicleEntries[i] = entry;
            }
            PlayVideo();
        }
        private List<ComparisonEntry> Entries(SelectionReport report)
        {
            var ids = new HashSet<string>(report.CoreSelected.Concat(report.CoreOmitted).Concat(report.OptionalSelected).Concat(report.ConditionDependentSelected).Concat(report.InappropriateSelected));
            return ReportPresenter.BuildEntries(_allItems, report, UIText.Resolve).Where(e => ids.Contains(e.Detail)).ToList();
        }
        /// <summary>
        /// «Mi Elección»: un único panel con lo que el aprendiz eligió.
        /// <para>
        /// Antes pintaba dos tablas, la suya y una «Referencia para este recorrido» derivada de
        /// la primera. La reunión la mandó quitar, y con razón: la referencia se calculaba desde
        /// las mismas filas cambiando los estados, así que no aportaba información nueva y
        /// duplicaba doce renglones en una pantalla que ya iba justa.
        /// </para>
        /// </summary>
        /// <summary>
        /// «Evaluación de tus elecciones» de la sección de EPP (PO, 2026-11-04): una tarjeta por
        /// elemento elegido con el icono de su estado y, bajo el título, el puntaje de la sección y
        /// nada más: «solo muestra el puntaje total solito». La nota sale de las fórmulas de la hoja
        /// del cliente (<see cref="SelectionScore"/>); el veredicto en palabras ya no se escribe,
        /// pero repetir al reprobar sigue igual, después del video.
        /// </summary>
        private void ShowGearEvaluation(List<ComparisonEntry> entries, SelectionScore score)
        {
            Phase = "Report";
            _binding.Module.Show("Comparison");
            _binding.Comparison.SetCards(
                UIText.Resolve("M1/Evaluation_Title"),
                string.Format(UIText.Resolve("M1/Score_Label"), score.Percent),
                entries);
        }

        /// <summary>
        /// La revisión del vehículo: lo que se revisó y lo que no, y nada más (PO, 2026-11-06: «no es
        /// necesario el puntaje»). Desde el 2026-11-11 en tarjetas con el render del vehículo y la
        /// pieza resaltada, en vez de la lista. La nota sigue por dentro para decidir si se repite.
        /// </summary>
        private void ShowVehicleReview(List<ComparisonEntry> entries)
        {
            Phase = "Report";
            _binding.Module.Show("Comparison");
            _binding.Comparison.SetCards(UIText.Resolve("M1/VehicleReview_Title"), string.Empty, entries);
        }

        private void PlayVideo()
        {
            if (Phase != "Review") return;
            Phase = "Video";
            _binding.Module.Show("Explanation");
            // No se puede saltar el video: la reunion lo pidio. Se apaga el boton en vez de
            // ignorar el clic, porque un boton que responde y no hace nada parece roto.
            _binding.Explanation.SetContinueEnabled(false);
            // Y se apaga el garaje alrededor, que es el "efecto cine".
            if (_theater != null) _theater.SetOn(true);
            // La pantalla toma la textura del reproductor en runtime: así no depende de un override
            // guardado en la escena, que es justo lo que se perdía y dejaba el video en negro.
            _binding.Explanation.ShowVideo(_video.targetTexture);
            // Demo media can be replaced independently for the personal and vehicle reviews.
            // Cada vehículo trae el suyo: la revisión de la bici no es la de la patineta.
            _video.clip = _director.InVehicleSection ? _director.SelectedVehicle.ExplanationVideo : _personalVideo;
            _videoComplete = false;
            StartCoroutine(PrepareAndPlay());
        }

        /// <summary>
        /// Prepara el clip y lo arranca.
        /// <para>
        /// <b>Esperando a <c>isPrepared</c>, no al evento <c>prepareCompleted</c>.</b> Play()
        /// sobre un clip sin preparar se queda en <c>prepared=true, playing=false</c> y la
        /// pantalla sale negra, así que hay que preparar primero; pero colgarse del evento tiene
        /// su propio fallo: <b>si el reproductor ya estaba preparado, <c>Prepare()</c> no vuelve
        /// a emitirlo</b> y el video se queda esperando un aviso que no llega. Sondear el estado
        /// no tiene esa carrera.
        /// </para>
        /// <para>
        /// <c>waitForFirstFrame</c> en false para no esperar a que alguien dibuje la Game View,
        /// que en un test de PlayMode no pasa. Y si la preparación no llega, se desbloquea el
        /// botón igual: un video que no carga no puede encerrar al aprendiz en la pantalla.
        /// </para>
        /// </summary>
        private IEnumerator PrepareAndPlay()
        {
            _video.waitForFirstFrame = false;

            // Stop() antes de preparar, siempre: devuelve el reproductor a un estado limpio y es
            // barato aunque no estuviera reproduciendo.
            _video.Stop();

            if (!_video.isPrepared)
            {
                _video.Prepare();
                float until = Time.realtimeSinceStartup + 10f;
                while (!_video.isPrepared && Time.realtimeSinceStartup < until)
                    yield return null;
            }

            if (!_video.isPrepared)
            {
                Debug.LogError("[Module01] El video no llego a prepararse; se desbloquea Continuar.");
                _videoComplete = true;
                _binding.Explanation.SetContinueEnabled(true);
                yield break;
            }

            if (Phase != "Video")
            {
                Debug.LogWarning($"[Module01] La fase paso a '{Phase}' mientras el video se preparaba; no se arranca.");
                yield break;
            }

            _video.Play();

            // Un reintento, y despues rendirse abriendo la puerta.
            //
            // VideoPlayer puede devolver playing=false y paused=true en el mismo fotograma de
            // Play(), sin error ni excepcion. La causa mas comun no es el clip: es que la
            // aplicacion no tiene el foco —Unity pausa el video entonces—, que es lo que pasa
            // siempre en una corrida automatizada. Tambien puede serlo un archivo que la maquina
            // no sepa decodificar.
            //
            // Pase lo que pase, lo que NO puede ocurrir es que el aprendiz se quede encerrado en
            // una pantalla cuyo boton solo se abre al terminar un video que nunca empieza.
            float hasta = Time.realtimeSinceStartup + 1.5f;
            while (!_video.isPlaying && Phase == "Video" && Time.realtimeSinceStartup < hasta)
                yield return null;
            if (!_video.isPlaying && Phase == "Video")
                _video.Play();

            hasta = Time.realtimeSinceStartup + 4f;
            while (!_video.isPlaying && Phase == "Video" && Time.realtimeSinceStartup < hasta)
                yield return null;

            if (!_video.isPlaying && Phase == "Video")
            {
                // Aviso, no error: es una condicion de la que el modulo sabe salir, y marcarla
                // como error tiñe de rojo cualquier test que pase por aqui.
                Debug.LogWarning(
                    "[Module01] El video no arranca (prepared=" + _video.isPrepared + ", paused=" + _video.isPaused
                    + "). Se desbloquea Continuar para no dejar al aprendiz encerrado en una pantalla cuyo boton "
                    + "solo abre al terminar un video que nunca empieza.");
                _videoComplete = true;
                _binding.Explanation.SetContinueEnabled(true);
            }
        }
        [SerializeField] private VideoClip _personalVideo;
        private void VideoEnded(VideoPlayer _) { _videoComplete = true; _binding.Explanation.SetContinueEnabled(true); }
        /// <summary>
        /// Un video que no carga tambien desbloquea el boton: si no, un archivo roto deja al
        /// aprendiz encerrado en una pantalla de la que no se puede salir.
        /// </summary>
        private void VideoError(VideoPlayer _, string message)
        {
            _videoComplete = true;
            _binding.Explanation.SetContinueEnabled(true);
            Debug.LogError("[Module01] Video: " + message);
        }
        /// <summary>Tras el video, el puntaje de la sección (reunión 09-12: enviar → video → puntaje → veredicto).</summary>
        private void FinishVideo()
        {
            if (Phase != "Video") return;
            if (!_videoComplete) return;
            if (_theater != null) _theater.SetOn(false);
            _video.Stop();
            if (_director.InVehicleSection) ShowVehicleReview(_vehicleEntries);
            else ShowGearEvaluation(_personalEntries, _director.PersonalScore);
        }

        /// <summary>«Continuar» del puntaje: aprobó o no.</summary>
        private void ShowVerdict()
        {
            if (Phase != "Report") return;
            _binding.Module.HideAll();
            _binding.PreparationList.Clear();
            // Aprobada la sección tras el video: felicitación en tono de logro, en lugar del cuadro
            // que venía antes (cliente, 2026-11-11). Reprobada, se repite sin más.
            bool failed = (_director.InVehicleSection ? _director.VehicleScore : _director.PersonalScore).FailsExam;
            // No aprobada: se dice por qué y se repite la sección al pulsar (Charlie, 2026-11-18;
            // los textos son los del flujo del 2026-11-07). Antes se reiniciaba sin decir nada.
            if (failed)
            {
                bool vehicle = _director.InVehicleSection;
                ShowAchievement("Retry", "M1/Retry_Title", vehicle ? "M1/Retry_Vehicle_Body" : "M1/Retry_Epp_Body", "M1/Retry_Button", false);
                (vehicle ? onVehicleFailed : onEppFailed).Invoke();
                return;
            }
            // Tras el video de la inspección, la felicitación ES el cierre del módulo, con su premio
            // (hoja «Feedback Modulo 1», 8:57): no va un panel de sección antes.
            if (_director.InVehicleSection) { _director.ContinueAfterReview(); return; }
            // Bajo «¡Felicitaciones!», lo que sacó frente al total de la hoja del Excel, en porcentaje (reunión 09-12).
            SelectionScore score = _director.PersonalScore;
            int total = Mathf.RoundToInt(score.EssentialApplicable);
            ShowAchievement("Congrats", "M1/Congrats_Title", "M1/Congrats_ScoreBody", "M1/Continue", false,
                bodyArgs: new object[] { Mathf.RoundToInt(score.SafetyScore / 100f * total), total, score.Percent });
            onEppPassed.Invoke();
        }

        /// <summary>
        /// El cierre del módulo: ilustración de premio, lo aprendido y «Continuar al módulo 2»
        /// (cliente, 2026-11-11). Sustituye al resumen general, que mezclaba las dos secciones.
        /// </summary>
        private void ShowModuleComplete()
        {
            if (_finalScorePanel != null) _finalScorePanel.SetActive(false);
            // La tarjeta solo dice el estado (revisión 24-11, 06:48). El repaso sigue en la voz y en sus
            // subtítulos: M01_ModuleComplete lee M1/Complete_Body, que no se toca.
            ShowAchievement("Finished", "M1/Complete_Title", "M1/Complete_Status", "M1/Complete_Continue", true, showTag: false);
            onModuleCompleted.Invoke();
        }

        private void ShowAchievement(string phase, string titleKey, string bodyKey, string buttonKey, bool award, bool showTag = true, object[] bodyArgs = null)
        {
            Phase = phase;
            _binding.Module.Show(AchievementPanel);
            RectTransform panel = _binding.Module.Get<RectTransform>(AchievementPanel);
            // T10: solo la felicitación de los EPP va bajo el logo; las demás, en su sitio de siempre.
            RectTransform card = AchievementCard(panel);
            if (!_achievementRest.HasValue) _achievementRest = card.anchoredPosition;
            card.anchoredPosition = _achievementRest.Value;
            if (phase == "Congrats" && _wallLogo != null) StartCoroutine(AlignBelowLogo(card));
            // En el cierre, «Módulo 1 completado» ya dice el módulo: la etiqueta no lo repite.
            TMP_Text tag = Find<TMP_Text>(panel, "ModuleTag");
            if (tag != null) tag.gameObject.SetActive(showTag);
            // El punto coral es parte de la etiqueta: sin ella se quedaba suelto sobre el título.
            RectTransform tagDot = Find<RectTransform>(panel, ModuleDotName);
            if (tagDot != null) tagDot.gameObject.SetActive(showTag);
            if (showTag) Label(tag, "M1/Orientation_Tag");
            Label(Find<TMP_Text>(panel, "Title"), titleKey);
            Label(Find<TMP_Text>(panel, "Body"), bodyKey, bodyArgs);
            Button button = Find<Button>(panel, "ContinueButton");
            if (button != null) Label(button.GetComponentInChildren<TMP_Text>(true), buttonKey);
            Image icon = Find<Image>(panel, "Award");
            if (icon != null) icon.gameObject.SetActive(award);
        }

        private Vector2? _achievementRest;

        /// <summary>Nombre de la caja visible dentro del panel de logro, que ocupa toda la pantalla (UIAchievementPanel).</summary>
        public const string AchievementCardName = "AchievementPanel";

        /// <summary>La caja que se ve; el panel de logro es un contenedor de pantalla completa.</summary>
        public static RectTransform AchievementCard(RectTransform panel)
        {
            var card = panel.Find(AchievementCardName) as RectTransform;
            return card != null ? card : panel;
        }

        /// <summary>Un fotograma después de abrirla: el canvas ya está delante de la cabeza.</summary>
        private IEnumerator AlignBelowLogo(RectTransform panel)
        {
            yield return null;
            if (Phase != "Congrats")
                yield break;
            // El ojo es la cámara de la que cuelga el canvas (en PC, Desktop Camera): Camera.main
            // puede ser la del visor, a otra altura, y la tarjeta caía detrás de la mesa.
            Camera eye = panel.GetComponentInParent<Camera>();
            if (eye == null) eye = Camera.main;
            AlignBelowMark.Apply(panel, _wallLogo, eye);
        }

        /// <summary>El punto coral que acompaña a la etiqueta «Módulo 1 · …» (UIModules.Module01).</summary>
        public const string ModuleDotName = "ModuleDot";

        private static void Label(TMP_Text text, string key, object[] args = null)
        {
            if (text == null) return;
            Module01Text label = text.GetComponent<Module01Text>();
            if (label == null) label = text.gameObject.AddComponent<Module01Text>();
            label.Configure(key, args);
        }

        private void ContinueFromAchievement()
        {
            onLeaveAchievement.Invoke();
            if (Phase == "Congrats" || Phase == "Retry") { _binding.Module.HideAll(); _director.ContinueAfterReview(); }
            else if (Phase == "Finished") onContinueToModule2.Invoke();
        }
        private void Bind(Transform root, string name, UnityAction action)
        { var b = Find<Button>(root, name); if (b == null) { Debug.LogError("[Module01] Falta boton " + name); return; } b.onClick.AddListener(action); _listeners.Add((b,action)); }
        public static T Find<T>(Transform root, string name) where T : Component => root.GetComponentsInChildren<T>(true).FirstOrDefault(c => c.name == name);
        private void OnDestroy()
        {
            foreach (var listener in _listeners) if (listener.button != null) listener.button.onClick.RemoveListener(listener.action);
            if (_localization != null) _localization.LanguageChanged -= RefreshInstruction;
            if (_runner != null) { _runner.Ledger.Added -= HandleLedgerChanged; _runner.Ledger.Removed -= HandleLedgerChanged; _runner.Ledger.Cleared -= RefreshInspectionProgress; }
            if (_director != null) { _director.ZoneEntered -= EnterZone; _director.PersonalSectionCompleted -= ShowPersonalReport; _director.VehicleSectionCompleted -= ShowVehicleReport; _director.Finished -= ShowModuleComplete; }
        }
    }
}




