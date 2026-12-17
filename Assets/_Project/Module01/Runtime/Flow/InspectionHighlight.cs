using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace RideSafe.Module01
{
    /// <summary>
    /// Delinea la pieza real del vehículo que toca revisar: el manubrio para la dirección,
    /// la rueda para las llantas. Es lo que pidió la reunión y hasta el garaje v8 no se podía
    /// hacer, porque las mallas que entregaba el equipo de arte eran una pieza única sin hijos.
    /// <para>
    /// <b>El contorno es un hijo con la misma malla, nunca un material añadido al
    /// <c>MeshRenderer</c> del arte.</b> Dos razones. Una: añadir un material a la lista de un
    /// renderer solo repite la <i>primera</i> submalla, así que una pieza con dos materiales
    /// —y la bici tiene dos— se delinearía a medias. Y dos: al cambiar de vehículo no hay nada
    /// que restaurar, se borra el hijo y la pieza queda como estaba.
    /// </para>
    /// <para>
    /// El color va por <see cref="MaterialPropertyBlock"/> y no por instancia de material: así
    /// los cinco puntos comparten un solo material y encenderlos no multiplica draw calls.
    /// </para>
    /// <para>
    /// <b>Lo que brilla se puede tocar.</b> Además del contorno, el punto gana un área de clic
    /// del tamaño de la pieza, que solo responde cuando ese punto es el <i>único</i> por
    /// revisar. Prueba en Quest 2026-10-16: en «Ruedas y estructura» brillaba la rueda entera
    /// y lo único que respondía era la esfera invisible de 15 cm en el borde de la llanta. Con
    /// varios puntos a la vez —la cabina— cada uno se queda con su esfera: el manubrio es todo
    /// el tren delantero y su área enterraría los frenos (ver <c>VehicleStage.MoveToPart</c>).
    /// </para>
    /// <para>
    /// <b>Un punto puede delinear varias piezas</b> (e-bike de 2026-10-21: dos frenos, dos ruedas,
    /// dos luces). Cada una lleva su contorno y su área de clic —una caja que abarcara las dos
    /// ruedas taparía la bici entera—, y la primera es la que manda: la esfera va a ella.
    /// </para>
    /// </summary>
    [AddComponentMenu("RideSafe/Module 01/Inspection Highlight")]
    [DisallowMultipleComponent]
    public class InspectionHighlight : MonoBehaviour, IInspectionCue
    {
        /// <summary>Nombre del hijo que lleva el contorno. Se busca por él para no duplicarlo.</summary>
        public const string OutlineName = "Outline";

        /// <summary>Nombre del hijo del punto con el área de clic del tamaño de la pieza.</summary>
        public const string PartAreaName = "PartClickArea";

        // Los puntos con pieza, para saber si este es el único por revisar.
        private static readonly List<InspectionHighlight> Bound = new List<InspectionHighlight>();

        private static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");
        private static readonly int GlowColorId = Shader.PropertyToID("_GlowColor");
        private static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");
        private static readonly int GlowWidthId = Shader.PropertyToID("_GlowWidth");

        /// <summary>Grosores del contorno en el podio, en metros: las piezas ahí son pequeñas.</summary>
        public const float PodiumOutlineWidth = .003f, PodiumGlowWidth = .008f;

        /// <summary>
        /// Blanco apenas azulado: el núcleo de la línea de la referencia del cliente (Excel 11-13,
        /// «limpio y tecnológico, de color blanco/azuloso así tal cual»). El halo lo pone el shader.
        /// </summary>
        public static readonly Color DefaultActiveColor = new Color(.9f, .95f, 1f, 1f);

        /// <summary>El halo azul alrededor de la línea blanca, como en la referencia.</summary>
        public static readonly Color ActiveGlow = new Color(.28f, .5f, 1f, .75f);

        [Tooltip("Material de casco invertido. M_InspectionOutline.")]
        [SerializeField] private Material _outlineMaterial;

        [Tooltip("Núcleo de la línea en el podio: blanco azulado. En el vehículo manda InspectionOutlineStyle.")]
        [SerializeField] private Color _activeColor = new Color(.9f, .95f, 1f, 1f);

        // Uno por pieza, en el mismo orden que _parts.
        private readonly List<Transform> _parts = new List<Transform>();
        private readonly List<MeshRenderer> _outlines = new List<MeshRenderer>();
        private readonly List<BoxCollider> _areas = new List<BoxCollider>();
        private bool _highlighted;
        private bool _resolved;
        private bool _obscured;
        private bool _focused;
        private bool _dimmed;
        private WorldObjectTaskEntity _entity;

        // Lo que se está dibujando y su fundido de entrada (T6): -1 = sin fundido en curso.
        private OutlineLook _look;
        private bool _lit;
        private float _fadeElapsed = -1f;

        /// <summary>
        /// El rayo del control está sobre el punto o sobre su pieza. Solo entonces se delinea el
        /// punto en revisión: con todo delineado de entrada no se distingue lo que se apunta
        /// (cliente, 2026-11-19, 34:27-38:59). Lo resuelto sigue en verde sin apuntar.
        /// </summary>
        public void SetFocused(bool value)
        {
            if (_focused == value)
                return;
            _focused = value;
            Repaint();
        }

        public bool IsFocused => _focused;

        /// <summary>¿Se ve algún contorno de este punto? Para que un test afirme sin mirar la pantalla.</summary>
        public bool IsOutlineVisible
        {
            get
            {
                foreach (MeshRenderer outline in _outlines)
                    if (outline != null && outline.enabled)
                        return true;
                return false;
            }
        }

        /// <summary>
        /// Otro punto tiene el foco (G8): lo revisado baja a ×<see cref="RideSafe.UI.UITokens.DimResolvedFactor"/>,
        /// al instante. Lo pendiente no tiene contorno sin foco, así que no hay nada más que atenuar.
        /// </summary>
        public void SetDimmed(bool value)
        {
            if (_dimmed == value)
                return;
            _dimmed = value;
            Repaint();
        }

        // También desde BindParts: en modo edición (tests, montador) no hay OnEnable.
        private void HookEntity()
        {
            if (_entity != null)
                return;
            _entity = GetComponent<WorldObjectTaskEntity>();
            if (_entity != null)
                _entity.FocusChanged += HandleFocus;
        }

        private void OnEnable() => HookEntity();

        private void OnDisable() => SetFocused(false);

        private void HandleFocus(RideSafe.TaskSequence.ITaskEntity _, bool focused) => SetFocused(focused);

        /// <summary>
        /// Lo que va al podio en vez de la copia de las piezas, si el vehículo lo declara (los frenos
        /// de la bici: el manubrio entero, <c>frenos.fbx</c>). Lo pone <c>VehicleStage</c>.
        /// </summary>
        public GameObject PodiumModel { get; set; }

        /// <summary>
        /// Lo que se delinea en el modelo del podio (revisión 24-11, T7): las manetas de los frenos, el
        /// kit de arrastre. Vacío = el podio no se delinea. Lo pone <c>VehicleStage</c> desde el perfil.
        /// </summary>
        public IReadOnlyList<string> PodiumOutlineParts { get; set; } = new string[0];

        /// <summary>Giro extra, tamaño e inclinación en el podio en este vehículo (reunión 09-12). Lo pone <c>VehicleStage</c> desde el perfil.</summary>
        public (float Yaw, float Size, float Tilt) PodiumPose { get; set; }

        /// <summary>El contorno de la primera pieza, o null si este punto no tiene pieza.</summary>
        public Renderer Outline => _outlines.Count > 0 ? _outlines[0] : null;

        /// <summary>
        /// La primera pieza del vehículo que delinea —la que lleva la esfera—, o null si este
        /// punto no tiene ninguna.
        /// </summary>
        public Transform Part => _parts.Count > 0 ? _parts[0] : null;

        /// <summary>
        /// Todas las piezas que delinea. Las usa el inspector para enseñar en el pedestal
        /// exactamente lo que brilla en el vehículo.
        /// </summary>
        public IReadOnlyList<Transform> Parts => _parts;

        /// <summary>
        /// Color que lleva puesto el contorno. Se lee del bloque de propiedades del renderer,
        /// no de un campo guardado, para que un test afirme lo que se va a dibujar de verdad.
        /// </summary>
        public Color CurrentColor
        {
            get
            {
                Renderer outline = Outline;
                if (outline == null)
                    return Color.clear;
                MaterialPropertyBlock block = new MaterialPropertyBlock();
                outline.GetPropertyBlock(block);
                return block.GetColor(OutlineColorId);
            }
        }

        /// <summary>
        /// Cuelga el contorno de <paramref name="part"/>. Devuelve si pudo: un punto sin pieza
        /// real —la batería vive dentro del chasis en los dos vehículos y el faro no existe en
        /// ninguno— devuelve <c>false</c> y se queda con el signo de exclamación.
        /// </summary>
        public bool Bind(Transform part) => BindParts(part == null ? new Transform[0] : new[] { part });

        /// <summary>
        /// Cuelga un contorno y un área de clic de cada una de <paramref name="parts"/>. Las que
        /// no tengan malla se saltan avisando, sin dejar sin contorno a las demás. Devuelve si
        /// delineó alguna.
        /// </summary>
        public bool BindParts(IEnumerable<Transform> parts)
        {
            Release();
            HookEntity();

            if (parts != null)
                foreach (Transform part in parts)
                    BindOne(part);

            if (_parts.Count == 0)
                return false;
            Bound.Add(this);
            Repaint();
            return true;
        }

        private void BindOne(Transform part)
        {
            if (part == null)
                return;

            MeshFilter filter = part.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null)
            {
                Debug.LogWarning(
                    $"[Module01] La pieza '{part.name}' no tiene malla, asi que no se puede " +
                    $"delinear; '{name}' no la delinea.", this);
                return;
            }

            _parts.Add(part);
            _outlines.Add(CreateOutline(part, filter.sharedMesh));
            _areas.Add(CreateArea(filter.sharedMesh));
            PlaceArea(_areas.Count - 1);
        }

        /// <summary>
        /// Delinea, dentro del modelo del podio, las piezas que se llaman como las que delinea este
        /// punto: en <c>frenos.fbx</c>, solo las manetas y no el manubrio (cliente, 2026-11-11). Van
        /// con el color de «por revisar» y se destruyen con el modelo.
        /// </summary>
        public int OutlinePodium(GameObject podium, IEnumerable<string> partNames = null)
        {
            if (podium == null)
                return 0;
            // Con nombres declarados, exactamente esos (la transmisión: cadena y platos, no los
            // pedales que delinea en la bici); sin ellos, los de las piezas del punto.
            HashSet<string> names = new HashSet<string>();
            if (partNames != null)
                foreach (string partName in partNames)
                    names.Add(partName);
            else
                foreach (Transform part in _parts)
                    if (part != null)
                        names.Add(part.name);
            int count = 0;
            foreach (MeshFilter filter in podium.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.sharedMesh == null || filter.name == OutlineName || !names.Contains(filter.name))
                    continue;
                MeshRenderer outline = CreateOutline(filter.transform, filter.sharedMesh);
                Paint(outline, _activeColor, ActiveGlow);
                // Más fino que en el vehículo: el grosor va en metros, y 3,5 cm de halo sobre unas
                // manetas de 7 cm en el podio las tapaban (captura 2026-11-18).
                SetWidths(outline, PodiumOutlineWidth, PodiumGlowWidth);
                outline.enabled = true;
                count++;
            }
            return count;
        }

        private MeshRenderer CreateOutline(Transform part, Mesh mesh)
        {
            // Un contorno de una sesion anterior que alguien guardara en la escena.
            Transform stale = part.Find(OutlineName);
            if (stale != null)
                Discard(stale.gameObject);

            GameObject go = new GameObject(OutlineName, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(part, false);
            go.layer = part.gameObject.layer;
            go.GetComponent<MeshFilter>().sharedMesh = mesh;

            MeshRenderer outline = go.GetComponent<MeshRenderer>();
            // Un material por submalla: con uno solo Unity dibuja la primera y nada mas, y el
            // Manubrio del scooter o la pantalla de la e-bike se quedaban medio delineados.
            Material[] materials = new Material[Mathf.Max(1, mesh.subMeshCount)];
            for (int i = 0; i < materials.Length; i++)
                materials[i] = _outlineMaterial;
            outline.sharedMaterials = materials;
            // Un contorno no es geometria: ni proyecta sombra, ni la recibe, ni se ilumina.
            // Dejarlo participar lo mete ademas en el horneado, que aqui viene dado del v8.
            outline.shadowCastingMode = ShadowCastingMode.Off;
            outline.receiveShadows = false;
            outline.lightProbeUsage = LightProbeUsage.Off;
            outline.reflectionProbeUsage = ReflectionProbeUsage.Off;
            outline.staticShadowCaster = false;
            return outline;
        }

        /// <summary>
        /// Suelta la pieza y borra el contorno. Hay que llamarlo al cambiar de vehículo: el
        /// contorno cuelga de la malla <b>anterior</b>, y dejarlo ahí significa que la bici
        /// apagada se queda con el manubrio delineado.
        /// </summary>
        public void Release()
        {
            foreach (MeshRenderer outline in _outlines)
                if (outline != null)
                    Discard(outline.gameObject);
            foreach (BoxCollider area in _areas)
                if (area != null)
                    Discard(area.gameObject);
            _outlines.Clear();
            _areas.Clear();
            _parts.Clear();
            _lit = false;
            _fadeElapsed = -1f;
            if (Bound.Remove(this))
                RefreshAreas();
        }

        /// <summary>
        /// Una caja con la malla de la pieza, colgada del punto —es el punto el que recibe el
        /// clic, y el evento sube por los padres, no baja—. Se pone sobre la pieza en
        /// <see cref="PlaceArea"/>.
        /// </summary>
        private BoxCollider CreateArea(Mesh mesh)
        {
            GameObject go = new GameObject(PartAreaName, typeof(BoxCollider));
            go.transform.SetParent(transform, false);
            go.layer = gameObject.layer;

            BoxCollider area = go.GetComponent<BoxCollider>();
            area.center = mesh.bounds.center;
            area.size = mesh.bounds.size;
            Collider sphere = GetComponent<Collider>();
            area.isTrigger = sphere == null || sphere.isTrigger;
            area.enabled = false;
            return area;
        }

        /// <summary>
        /// Encima de la pieza, cada vez que se enciende: <c>VehicleStage.MoveToPart</c> mueve el
        /// punto después de <see cref="Bind"/>, y el área, que cuelga de él, se iba con él
        /// —0,83 m al lado de la rueda en la escena—.
        /// </summary>
        private void PlaceArea(int index)
        {
            Transform part = _parts[index], area = _areas[index].transform;
            if (part == null)
                return;
            area.SetPositionAndRotation(part.position, part.rotation);
            Vector3 own = part.lossyScale, parent = transform.lossyScale;
            area.localScale = new Vector3(own.x / parent.x, own.y / parent.y, own.z / parent.z);
        }

        private bool Pending => _areas.Count > 0 && _highlighted && !_resolved && !_obscured &&
                                gameObject.activeInHierarchy;

        private static void RefreshAreas()
        {
            Bound.RemoveAll(h => h == null);
            int pending = 0;
            foreach (InspectionHighlight h in Bound)
                if (h.Pending)
                    pending++;
            foreach (InspectionHighlight h in Bound)
            {
                bool on = h.Pending && pending == 1;
                for (int i = 0; i < h._areas.Count; i++)
                {
                    BoxCollider area = h._areas[i];
                    if (area == null)
                        continue;
                    if (on && !area.enabled)
                        h.PlaceArea(i);
                    area.enabled = on;
                }
            }
        }

        public void SetHighlighted(bool value)
        {
            if (_highlighted == value)
                return;
            _highlighted = value;
            Repaint();
        }

        public void SetResolved(bool value)
        {
            if (_resolved == value)
                return;
            _resolved = value;
            Repaint();
        }

        public void SetObscured(bool value)
        {
            if (_obscured == value)
                return;
            _obscured = value;
            Repaint();
        }

        /// <summary>
        /// Plan de la revisión del 24-11, T6 (<see cref="InspectionOutlineStyle"/>): lo pendiente no se
        /// delinea hasta que se le apunta, y entonces solo esa pieza, en azul fino; lo revisado queda en
        /// cyan fino y translúcido, se apunte o no. Delinear las cinco piezas a la vez es no señalar
        /// ninguna (cliente, 2026-11-19).
        /// <para>
        /// Al encenderse funde de 0 a 1 en <see cref="FeedbackTiming.OutlineFade"/>; al apagarse, de
        /// golpe (G8: solo anima lo que entra). Pasar de azul a cyan no vuelve a fundir: ya se veía.
        /// </para>
        /// </summary>
        private void Repaint()
        {
            RefreshAreas();
            _look = InspectionOutlineStyle.For(_focused && _highlighted && !_resolved, _resolved);
            bool visible = !_obscured && _look.Visible && _outlines.Count > 0;
            if (visible && !_lit)
                _fadeElapsed = 0f;
            if (!visible)
                _fadeElapsed = -1f;
            _lit = visible;
            foreach (MeshRenderer outline in _outlines)
                if (outline != null)
                    outline.enabled = visible;
            PaintOutlines();
        }

        /// <summary>Colores y anchos del estado, con el atenuado (G8) y el fundido de entrada aplicados.</summary>
        private void PaintOutlines()
        {
            if (!_lit)
                return;
            float fade = _fadeElapsed < 0f ? 1f : RideSafe.UI.UITokens.Motion.EaseOut(_fadeElapsed / FeedbackTiming.OutlineFade);
            float dim = _dimmed && _resolved ? RideSafe.UI.UITokens.DimResolvedFactor : 1f;
            Color core = _look.Core, glow = _look.Glow;
            core.a *= fade * dim;
            glow.a *= fade * dim;
            foreach (MeshRenderer outline in _outlines)
            {
                if (outline == null)
                    continue;
                Paint(outline, core, glow);
                SetWidths(outline, _look.Width, _look.GlowWidth);
            }
        }

        private void LateUpdate()
        {
            if (_fadeElapsed >= 0f)
                AdvanceFade(Time.unscaledDeltaTime);
        }

        private void AdvanceFade(float seconds)
        {
            if (_fadeElapsed < 0f)
                return;
            _fadeElapsed += seconds;
            if (_fadeElapsed >= FeedbackTiming.OutlineFade)
                _fadeElapsed = -1f;
            PaintOutlines();
        }

        /// <summary>Avanza el fundido como si pasaran <paramref name="seconds"/>. Para tests.</summary>
        public void TickForTests(float seconds) => AdvanceFade(seconds);

        /// <summary>¿Está fundiendo la entrada? En reposo, nunca.</summary>
        public bool IsFading => _fadeElapsed >= 0f;

        private static void SetWidths(Renderer outline, float width, float glowWidth)
        {
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            outline.GetPropertyBlock(block);
            block.SetFloat(OutlineWidthId, width);
            block.SetFloat(GlowWidthId, glowWidth);
            outline.SetPropertyBlock(block);
        }

        private static void Paint(Renderer outline, Color core, Color glow)
        {
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            outline.GetPropertyBlock(block);
            block.SetColor(OutlineColorId, core);
            block.SetColor(GlowColorId, glow);
            outline.SetPropertyBlock(block);
        }

        private void OnDestroy()
        {
            if (_entity != null)
                _entity.FocusChanged -= HandleFocus;
            Release();
        }

        /// <summary>
        /// En modo edición <c>Destroy</c> no se aplica hasta el siguiente ciclo, así que el
        /// contorno viejo seguiría colgando y <see cref="Bind"/> dejaría dos.
        /// </summary>
        private static void Discard(Object target)
        {
            if (target == null)
                return;
            if (Application.isPlaying)
                Destroy(target);
            else
                DestroyImmediate(target);
        }

        /// <summary>Solo para tests y para el montador de escena.</summary>
        public void ConfigureForTests(Material outlineMaterial)
        {
            _outlineMaterial = outlineMaterial;
            Repaint();
        }
    }
}
