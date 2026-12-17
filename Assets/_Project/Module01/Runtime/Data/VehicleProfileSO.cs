using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

namespace RideSafe.Module01
{
    /// <summary>
    /// Un vehículo y sus puntos de inspección.
    /// <para>
    /// Cada vehículo es uno de estos, con su <see cref="VehicleContextValue"/>. Ningún código
    /// pregunta por el vehículo: lo resuelve <c>ContextRequirement</c> sobre la clave
    /// <c>vehicle</c>.
    /// </para>
    /// </summary>
    [CreateAssetMenu(fileName = "SO_VehicleProfile", menuName = "RideSafe/Module 01/Vehicle Profile")]
    public class VehicleProfileSO : ScriptableObject
    {
        [Tooltip("Valor que debe reportar la clave 'vehicle', p. ej. ebike.")]
        [SerializeField] private string _vehicleContextValue = "ebike";

        [Tooltip("Modelo que se instancia. Greybox mientras 3D entrega el definitivo.")]
        [SerializeField] private GameObject _model;

        [Tooltip("Zonas de inspección del vehículo, en orden.")]
        [SerializeField] private List<ZoneSO> _inspectionZones = new List<ZoneSO>();

        /// <summary>
        /// Cuánto gira el vehículo para enseñar cada zona. El aprendiz no se mueve: el
        /// vehículo se presenta solo, de costado para las ruedas y de frente para las luces.
        /// <para>
        /// Es dato y no código porque el giro que "se ve bien" depende de cómo esté
        /// orientada cada malla, y eso solo se acierta mirándolo en la escena.
        /// </para>
        /// </summary>
        [Serializable]
        private class ZoneView
        {
            public ZoneSO Zone;
            [Range(-180f, 180f)] public float Yaw;
        }

        [Tooltip("Giro del vehículo en cada zona, en grados. Ajustar a ojo contra la malla.")]
        [SerializeField] private List<ZoneView> _zoneViews = new List<ZoneView>();

        /// <summary>
        /// Qué pieza de la malla delinea cada punto de inspección, por nombre.
        /// <para>
        /// Es dato y por vehículo porque cada uno despieza su FBX a su manera, y no coinciden
        /// ni en los nombres ni en el corte: la e-bike (2026-10-21) trae <c>marco</c> con
        /// <c>tenedor</c>, frenos, ruedas, luces y <c>pantalla</c>; el patinete, <c>Manubrio</c> con
        /// <c>freno_iz</c>, <c>freno_de</c> y <c>llanta_delantera</c> dentro, y <c>cuerpo</c> con
        /// <c>llanta_tracera</c> y <c>soporte</c>. Y es un <b>nombre</b>, no una referencia a la
        /// escena, porque hay una sola entidad por punto para los dos vehículos y la pieza se
        /// busca en el que esté encendido.
        /// </para>
        /// <para>
        /// Lo que no esté aquí no es un fallo: la batería va dentro del chasis en los dos y el
        /// faro no existe como pieza en ninguno. Esos puntos caen al signo de exclamación de
        /// <see cref="InspectionMarker"/>, que es lo que había antes de esto.
        /// </para>
        /// </summary>
        [Serializable]
        private class PartBinding
        {
            [Tooltip("Id del punto, p. ej. point_steering.")]
            public string ItemId;

            [Tooltip("Nombre de la pieza dentro de la malla, p. ej. manubrio.")]
            public string PartName;
        }

        [Tooltip("Pieza que delinea cada punto. Vacío = ese punto se queda con el signo.")]
        [SerializeField] private List<PartBinding> _partBindings = new List<PartBinding>();

        /// <summary>El render del vehículo con la pieza de un punto resaltada, para su tarjeta.</summary>
        [Serializable]
        private class PointRender
        {
            public string ItemId;
            public Sprite Image;
        }

        [Tooltip("Render por punto para la revisión del vehículo (VehiclePartRenderer).")]
        [SerializeField] private List<PointRender> _pointRenders = new List<PointRender>();

        /// <summary>El render de ese punto en este vehículo, o null si no se ha fotografiado.</summary>
        public Sprite RenderFor(string itemId)
        {
            string wanted = Normalize(itemId);
            foreach (PointRender render in _pointRenders)
                if (render != null && Normalize(render.ItemId) == wanted)
                    return render.Image;
            return null;
        }

        /// <summary>Usado por el fotógrafo de piezas y por los tests.</summary>
        public void ConfigurePointRenders(IEnumerable<(string ItemId, Sprite Image)> renders)
        {
            _pointRenders = new List<PointRender>();
            foreach ((string itemId, Sprite image) in renders)
                _pointRenders.Add(new PointRender { ItemId = itemId, Image = image });
        }

        /// <summary>Lo que se pone en el podio para un punto, en vez de copiar sus piezas.</summary>
        [Serializable]
        private class PodiumModel
        {
            public string ItemId;
            public GameObject Model;
        }

        [Tooltip("Modelo del podio por punto (los frenos de la bici: frenos.fbx). Vacío = copia de las piezas.")]
        [SerializeField] private List<PodiumModel> _podiumModels = new List<PodiumModel>();

        /// <summary>El modelo del podio de ese punto en este vehículo, o null si se copian sus piezas.</summary>
        public GameObject PodiumModelFor(string itemId)
        {
            string wanted = Normalize(itemId);
            foreach (PodiumModel podium in _podiumModels)
                if (podium != null && podium.Model != null && Normalize(podium.ItemId) == wanted)
                    return podium.Model;
            return null;
        }

        /// <summary>Usado por el montador del vehículo y por los tests.</summary>
        public void ConfigurePodiumModels(IEnumerable<(string ItemId, GameObject Model)> models)
        {
            _podiumModels = new List<PodiumModel>();
            foreach ((string itemId, GameObject model) in models)
                _podiumModels.Add(new PodiumModel { ItemId = itemId, Model = model });
        }

        [Tooltip("Piezas que se delinean en el modelo del podio de cada punto. Sin entrada, ninguna.")]
        [SerializeField] private List<PartBinding> _podiumOutlineParts = new List<PartBinding>();

        /// <summary>
        /// Las piezas que se delinean en el podio de ese punto (revisión 24-11, T7): las manetas de los
        /// frenos, el kit de arrastre. Vacío = el podio no se delinea, ya se mueve.
        /// </summary>
        public IReadOnlyList<string> PodiumOutlinePartsFor(string itemId)
        {
            List<string> names = new List<string>();
            string wanted = Normalize(itemId);
            if (wanted.Length == 0 || _podiumOutlineParts == null)
                return names;
            foreach (PartBinding binding in _podiumOutlineParts)
                if (binding != null && Normalize(binding.ItemId) == wanted && !string.IsNullOrWhiteSpace(binding.PartName))
                    names.Add(binding.PartName.Trim());
            return names;
        }

        /// <summary>Usado por el montador del vehículo y por los tests.</summary>
        public void ConfigurePodiumOutlineParts(IEnumerable<(string ItemId, string PartName)> parts)
        {
            _podiumOutlineParts = new List<PartBinding>();
            foreach ((string itemId, string partName) in parts)
                _podiumOutlineParts.Add(new PartBinding { ItemId = itemId, PartName = partName });
        }

        [Serializable]
        private class PodiumPose
        {
            public string ItemId;
            [Tooltip("Grados que se gira en el podio al aparecer, además de su pose.")]
            public float Yaw;
            [Tooltip("Lado mayor en el podio, en metros. 0 = el de siempre.")]
            public float Size;
            [Tooltip("Grados que se inclina hacia quien mira lo que en el vehículo va tumbado (la pantalla de la patineta).")]
            public float Tilt;
        }

        [Tooltip("Cómo sale cada punto en el podio en este vehículo (reunión 09-12: el display y el manubrio salían de espaldas).")]
        [SerializeField] private List<PodiumPose> _podiumPoses = new List<PodiumPose>();

        /// <summary>Giro extra, tamaño e inclinación en el podio de ese punto en este vehículo; ceros = lo de siempre.</summary>
        public (float Yaw, float Size, float Tilt) PodiumPoseFor(string itemId)
        {
            string wanted = Normalize(itemId);
            if (_podiumPoses != null)
                foreach (PodiumPose pose in _podiumPoses)
                    if (pose != null && Normalize(pose.ItemId) == wanted)
                        return (pose.Yaw, pose.Size, pose.Tilt);
            return (0f, 0f, 0f);
        }

        /// <summary>Usado por el montador del vehículo y por los tests.</summary>
        public void ConfigurePodiumPoses(IEnumerable<(string ItemId, float Yaw, float Size, float Tilt)> poses)
        {
            _podiumPoses = new List<PodiumPose>();
            foreach ((string itemId, float yaw, float size, float tilt) in poses)
                _podiumPoses.Add(new PodiumPose { ItemId = itemId, Yaw = yaw, Size = size, Tilt = tilt });
        }

        [Tooltip("Video que explica la revisión de este vehículo, tras «Mi Elección».")]
        [SerializeField] private VideoClip _explanationVideo;

        public string VehicleContextValue =>
            string.IsNullOrWhiteSpace(_vehicleContextValue)
                ? string.Empty
                : _vehicleContextValue.Trim().ToLowerInvariant();

        public GameObject Model => _model;
        public IReadOnlyList<ZoneSO> InspectionZones => _inspectionZones;

        /// <summary>
        /// La revisión de este vehículo en video. La bici y la patineta se revisan parecido, pero
        /// son vehículos distintos y cada una tiene el suyo (PO, 2026-10-27).
        /// </summary>
        public VideoClip ExplanationVideo => _explanationVideo;

        /// <summary>Usado por el generador de datos y por los tests.</summary>
        public void ConfigureVideo(VideoClip video) => _explanationVideo = video;

        /// <summary>Grados que debe girar el vehículo en esa zona. Sin declarar, no gira.</summary>
        public float YawFor(ZoneSO zone)
        {
            if (zone == null)
                return 0f;
            zone = zone.Primary;
            foreach (ZoneView view in _zoneViews)
                if (view != null && view.Zone == zone)
                    return view.Yaw;
            return 0f;
        }

        /// <summary>
        /// Nombre de la (primera) pieza que delinea ese punto, o cadena vacía si no tiene ninguna.
        /// Vacío es la respuesta normal, no un error: ver <see cref="PartBinding"/>.
        /// </summary>
        public string PartNameFor(string itemId)
        {
            string wanted = Normalize(itemId);
            if (wanted.Length == 0)
                return string.Empty;

            foreach (PartBinding binding in _partBindings)
            {
                if (binding == null || Normalize(binding.ItemId) != wanted)
                    continue;
                return string.IsNullOrWhiteSpace(binding.PartName)
                    ? string.Empty
                    : binding.PartName.Trim();
            }
            return string.Empty;
        }

        /// <summary>
        /// Todas las piezas que delinea ese punto, en el orden declarado: un punto se declara una
        /// vez por pieza. La e-bike de 2026-10-21 trae frenos, ruedas y luces en dos piezas, y se
        /// delinean las dos (Cindy). La primera es la que lleva la esfera del punto.
        /// </summary>
        public IReadOnlyList<string> PartNamesFor(string itemId)
        {
            List<string> names = new List<string>();
            string wanted = Normalize(itemId);
            if (wanted.Length == 0)
                return names;

            foreach (PartBinding binding in _partBindings)
                if (binding != null && Normalize(binding.ItemId) == wanted && !string.IsNullOrWhiteSpace(binding.PartName))
                    names.Add(binding.PartName.Trim());
            return names;
        }

        /// <summary>
        /// ¿Revisa este vehículo ese punto? Los cinco de siempre los revisan los dos; la
        /// plataforma, solo el scooter (narrativa §4.8.2).
        /// </summary>
        public bool Inspects(string itemId)
        {
            string wanted = Normalize(itemId);
            if (wanted.Length == 0)
                return false;
            foreach (ZoneSO zone in _inspectionZones)
                if (zone != null)
                    foreach (SafetyItemSO item in zone.Items)
                        if (item != null && Normalize(item.ItemId) == wanted)
                            return true;
            return false;
        }

        /// <summary>Usado por el montador de escena y por los tests.</summary>
        public void ConfigurePartBindings(IEnumerable<(string ItemId, string PartName)> bindings)
        {
            _partBindings = new List<PartBinding>();
            foreach ((string itemId, string partName) in bindings)
                _partBindings.Add(new PartBinding { ItemId = itemId, PartName = partName });
        }

        private static string Normalize(string value) =>
            string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim().ToLowerInvariant();

        /// <summary>Usado por el generador de escena y por los tests.</summary>
        public void ConfigureZoneViews(IEnumerable<(ZoneSO Zone, float Yaw)> views)
        {
            _zoneViews = new List<ZoneView>();
            foreach ((ZoneSO zone, float yaw) in views)
                _zoneViews.Add(new ZoneView { Zone = zone, Yaw = yaw });
        }

        /// <summary>Usado por el generador de la primera pasada y por los tests.</summary>
        public void Configure(string vehicleContextValue, GameObject model, IEnumerable<ZoneSO> zones)
        {
            _vehicleContextValue = vehicleContextValue;
            _model = model;
            _inspectionZones = new List<ZoneSO>(zones);
        }
    }
}
