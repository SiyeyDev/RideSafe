using TMPro;
using UnityEngine;

namespace RideSafe.Module01
{
    /// <summary>
    /// El signo de exclamación flotante sobre un punto de inspección del vehículo, al estilo
    /// de los marcadores de misión de un RPG, como pidió la reunión.
    /// <para>
    /// Hace tres cosas: mirar siempre al aprendiz, latir despacio para que el ojo lo encuentre,
    /// y cambiar de estado cuando el punto de su zona está en revisión o ya se ha resuelto.
    /// </para>
    /// <para>
    /// <b>Va en todos los puntos, también en los que delinean su pieza</b> con
    /// <see cref="InspectionHighlight"/>. Durante un tiempo se silenciaba donde había contorno,
    /// para no marcar lo mismo dos veces, pero recorriendo la experiencia (Cindy, 2026-10-21)
    /// encontrar todas las piezas solo con el contorno costaba: el signo se ve de lejos, se puede
    /// pulsar, y en verde dice de un vistazo cuáles van. Donde no hay pieza propia —la batería
    /// del patinete va dentro del <c>cuerpo</c>, y el patinete no trae faro— es el único aviso.
    /// </para>
    /// </summary>
    [AddComponentMenu("RideSafe/Module 01/Inspection Marker")]
    [DisallowMultipleComponent]
    public class InspectionMarker : MonoBehaviour, IInspectionCue
    {
        [Tooltip("La '!' que flota sobre el punto.")]
        [SerializeField] private TMP_Text _glyph;

        [Tooltip("Lo que gira para mirar al aprendiz.")]
        [SerializeField] private Transform _billboard;

        [Tooltip("Naranja neón del punto que toca revisar ahora.")]
        [SerializeField] private Color _activeColor = new Color(1f, .42f, .05f, 1f);

        [Tooltip("Color de un punto de otra zona: presente pero sin reclamar atención.")]
        [SerializeField] private Color _idleColor = new Color(1f, 1f, 1f, .35f);

        [Tooltip("Color de un punto ya resuelto.")]
        [SerializeField] private Color _resolvedColor = new Color(.46f, .83f, .54f, .9f);

        [Tooltip("Cuánto crece el punto en cada golpe del latido, en tanto por uno.")]
        [SerializeField, Range(0f, .5f)] private float _pulse = .28f;

        [Tooltip("Latidos (dos golpes cada uno) por segundo.")]
        [SerializeField, Min(0f)] private float _pulseSpeed = 1.1f;

        /// <summary>Hijo del signo con el punto que sustituye a la «!» (cliente, 2026-11-19).</summary>
        public const string DotName = "Dot";

        /// <summary>Diámetro del punto en unidades del canvas del signo (70×112): unos 9 cm en mundo.</summary>
        private const float DotSize = 50f;

        /// <summary>
        /// Metros del punto sobre el centro de su esfera. La «!» flotaba a 26 cm y no se sabía a qué
        /// pieza iba: «pegarlos a lo que es» (cliente, 2026-11-19, 32:58).
        /// </summary>
        public const float DotLift = .05f;

        private static Texture2D _dotTexture;
        private UnityEngine.UI.RawImage _dot;

        [Tooltip("Ancho y alto, en metros, de la zona de clic: el recuadro del punto.")]
        [SerializeField] private Vector2 _clickSize = ClickSize;

        /// <summary>
        /// La zona de clic es un recuadro y no una esfera: en la cabina de la patineta el signo de la
        /// dirección queda 11-14 cm al lado del del display y más cerca, y la esfera de 12 cm tapaba el
        /// del display (Cindy, PO 2026-11-19). Era de 8×20 cm, lo que medía la «!»; desde que es el punto
        /// de 9 cm va a su tamaño, y así tampoco tapa de costado el freno a la dirección.
        /// </summary>
        public static readonly Vector2 ClickSize = new Vector2(.1f, .1f);

        /// <summary>Hijo del signo que recibe el clic y se lo pasa al punto.</summary>
        public const string ClickAreaName = "ClickArea";

        private Transform _head;
        private Vector3 _baseScale;
        private bool _highlighted;
        private bool _resolved;
        private bool _obscured;
        private bool _suppressed;

        /// <summary>
        /// Lo silencia porque su punto ya se señala delineando la pieza real. Lo decide
        /// <see cref="VehicleStage"/> al encender el vehículo, y cambia con el vehículo: el
        /// mismo punto tiene pieza en la e-bike y no la tiene en el patinete.
        /// <para>
        /// Es una bandera aparte de <see cref="SetObscured"/> a propósito. Tapar es transitorio
        /// —dura lo que dura el popup— y el recorrido lo quita solo al cerrarlo; silenciar dura
        /// lo que dure el vehículo. Con una sola bandera, cerrar el popup devolvería el signo
        /// encima del contorno.
        /// </para>
        /// </summary>
        public void SetSuppressed(bool value)
        {
            if (_suppressed == value)
                return;
            _suppressed = value;
            Repaint();
        }

        /// <summary>¿Se está viendo el signo? Para que un test afirme sin mirar la pantalla.</summary>
        public bool IsVisible => _billboard != null && _billboard.gameObject.activeSelf;

        /// <summary>
        /// Lo tapa algo y no debe verse, pase lo que pase con su estado. Lo usa el recorrido
        /// mientras hay un objeto en el pedestal: el popup de confirmación ocupa el centro de la
        /// pantalla y un marcador por detrás se le cruza por encima —está en la capa de overlay,
        /// así que no lo tapa la geometría—.
        /// </summary>
        public void SetObscured(bool value)
        {
            if (_obscured == value)
                return;
            _obscured = value;
            Repaint();
        }

        /// <summary>¿Es el punto que toca revisar ahora?</summary>
        public bool IsHighlighted => _highlighted;

        /// <summary>¿Ya lo resolvió el aprendiz?</summary>
        public bool IsResolved => _resolved;

        /// <summary>Color actual del punto. Para que un test pueda afirmar sin mirar la pantalla.</summary>
        public Color CurrentColor => _dot == null ? Color.clear : _dot.color;

        /// <summary>El punto que se ve, o null si el signo no tiene dónde colgarlo.</summary>
        public UnityEngine.UI.RawImage Dot => _dot;

        /// <summary>Dónde está el signo en el mundo. Para que un test afirme sin mirar la pantalla.</summary>
        public Vector3 SignPosition => _billboard != null ? _billboard.position : transform.position;

        private void Awake()
        {
            _baseScale = _billboard != null ? _billboard.localScale : Vector3.one;
            EnsureClickArea();
            EnsureDot();
            Repaint();
        }

        /// <summary>
        /// La «!» se leía como «lo estás haciendo mal» antes de empezar (cliente, 2026-11-19,
        /// 32:27): va un punto naranja que late. Se monta aquí y no en la escena para no rehacer
        /// los marcadores guardados; la «!» de la escena se queda apagada. La textura se dibuja
        /// por código —círculo con borde oscuro— porque este ensamblado no alcanza el atlas del kit.
        /// </summary>
        private void EnsureDot()
        {
            if (_glyph != null)
                _glyph.enabled = false;
            if (_billboard == null || _dot != null)
                return;
            // En unidades del punto, que va escalado: así mide lo mismo cuelgue de donde cuelgue.
            float scale = Mathf.Max(Mathf.Abs(transform.lossyScale.y), 1e-6f);
            _billboard.localPosition = new Vector3(0f, DotLift / scale, 0f);
            Transform existing = _billboard.Find(DotName);
            GameObject go = existing != null ? existing.gameObject : new GameObject(DotName, typeof(RectTransform));
            go.transform.SetParent(_billboard, false);
            go.layer = _billboard.gameObject.layer;
            _dot = go.GetComponent<UnityEngine.UI.RawImage>();
            if (_dot == null)
                _dot = go.AddComponent<UnityEngine.UI.RawImage>();
            _dot.texture = DotTexture();
            _dot.raycastTarget = false;
            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(DotSize, DotSize);
            rect.anchoredPosition = Vector2.zero;
        }

        /// <summary>Relleno blanco (lo tiñe el color del estado) con un aro oscuro, antialiasado.</summary>
        private static Texture2D DotTexture()
        {
            if (_dotTexture != null)
                return _dotTexture;
            const int size = 64;
            const float fill = 25f, ring = 31f;
            Color dark = new Color32(10, 20, 35, 255);
            _dotTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "InspectionDot", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave,
            };
            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(size / 2f, size / 2f));
                Color c = Color.Lerp(Color.white, dark, Mathf.Clamp01(d - fill + .5f));
                c.a = Mathf.Clamp01(ring - d + .5f);
                pixels[y * size + x] = c;
            }
            _dotTexture.SetPixels(pixels);
            _dotTexture.Apply();
            return _dotTexture;
        }

        /// <summary>Dos golpes y una pausa, como un corazón: 0 en reposo, 1 en el primer golpe.</summary>
        public static float Heartbeat(float phase)
        {
            phase -= Mathf.Floor(phase);
            return Bump(phase, 0f) + .6f * Bump(phase, .22f);
        }

        private static float Bump(float phase, float start)
        {
            const float width = .14f;
            float t = (phase - start) / width;
            return t < 0f || t > 1f ? 0f : Mathf.Sin(t * Mathf.PI);
        }

        /// <summary>
        /// El aprendiz apunta al «!», pero el clic lo recibía solo la esfera del punto: 8 cm de
        /// radio y 26 cm por debajo del signo, invisible. Apuntar al signo no hacía nada.
        /// <para>
        /// La zona va en un hijo del signo, así que se apaga con él; y en capa Default, porque el
        /// signo está en la capa UI —la dibuja la cámara de overlay— y el PhysicsRaycaster de la
        /// cámara principal no la ve. Es trigger para no empujar ni las manos ni el vehículo. El
        /// clic sube por la jerarquía hasta el WorldObjectTaskEntity del punto.
        /// </para>
        /// </summary>
        private void EnsureClickArea()
        {
            if (_billboard == null)
                return;
            Transform area = _billboard.Find(ClickAreaName);
            if (area == null)
            {
                area = new GameObject(ClickAreaName).transform;
                area.SetParent(_billboard, false);
            }
            area.gameObject.layer = 0;
            // La esfera de antes, si la escena la trae guardada: dos zonas volverían a pisarse.
            SphereCollider sphere = area.GetComponent<SphereCollider>();
            if (sphere != null)
            {
                sphere.enabled = false;
                if (Application.isPlaying) Destroy(sphere);
                else DestroyImmediate(sphere);
            }
            BoxCollider box = area.GetComponent<BoxCollider>();
            if (box == null)
                box = area.gameObject.AddComponent<BoxCollider>();
            box.isTrigger = true;
            // El hijo cuelga del signo, que gira para mirar al aprendiz: la caja le da la cara.
            Vector3 scale = area.lossyScale;
            float sx = Mathf.Max(Mathf.Abs(scale.x), 1e-6f), sy = Mathf.Max(Mathf.Abs(scale.y), 1e-6f);
            box.center = Vector3.zero;
            box.size = new Vector3(_clickSize.x / sx, _clickSize.y / sy, .02f / sx);
        }

        private void LateUpdate()
        {
            // Hidden sign: nothing to turn or pulse (and its click area would be moved for nothing).
            if (_billboard == null || !_billboard.gameObject.activeSelf)
                return;

            if (_head == null)
            {
                Camera camera = Camera.main;
                if (camera != null)
                    _head = camera.transform;
            }

            if (_head != null)
            {
                // Los textos se leen desde delante, asi que el forward apunta AL CONTRARIO
                // del aprendiz, igual que en los canvas de world space.
                Vector3 away = _billboard.position - _head.position;
                if (away.sqrMagnitude > .0001f)
                    _billboard.rotation = Quaternion.LookRotation(away, Vector3.up);
            }

            // El latido solo lo da el punto activo: si latieran todos, ninguno destacaria.
            float scale = _highlighted && !_resolved
                ? 1f + Heartbeat(Time.unscaledTime * _pulseSpeed) * _pulse
                : 1f;
            _billboard.localScale = _baseScale * scale;
        }

        /// <summary>Lo enciende como punto en revisión, o lo apaga a presencia discreta.</summary>
        public void SetHighlighted(bool value)
        {
            if (_highlighted == value)
                return;
            _highlighted = value;
            Repaint();
        }

        /// <summary>Marca el punto como ya revisado. No se apaga: se queda visible en verde.</summary>
        public void SetResolved(bool value)
        {
            if (_resolved == value)
                return;
            _resolved = value;
            Repaint();
        }

        /// <summary>
        /// Solo se ven los puntos de la zona en curso y los ya resueltos. Los de otras zonas se
        /// apagan del todo.
        /// <para>
        /// No es solo orden: es que <b>se montaban unos sobre otros</b>. Los cinco cuelgan a
        /// distintas profundidades a lo largo del vehículo, y cuando este se gira de frente para
        /// enseñar el manubrio, el de las llantas y el del sistema eléctrico se proyectan casi
        /// en el mismo punto de la pantalla: dos signos de exclamación pisados. Medido en
        /// PlayMode, no supuesto.
        /// </para>
        /// </summary>
        private void Repaint()
        {
            // Que se vea o no es independiente de que haya glifo: un marcador sin texto sigue
            // teniendo que apagarse cuando lo silencian.
            if (_dot != null)
                _dot.color = _resolved ? _resolvedColor : _activeColor;
            if (_billboard != null)
                _billboard.gameObject.SetActive(
                    !_obscured && !_suppressed && (_highlighted || _resolved));
        }

        /// <summary>Solo para tests y para el montador de escena.</summary>
        public void ConfigureForTests(TMP_Text glyph, Transform billboard)
        {
            _glyph = glyph;
            _billboard = billboard;
            _baseScale = billboard != null ? billboard.localScale : Vector3.one;
            _dot = null;
            EnsureClickArea();
            EnsureDot();
            Repaint();
        }
    }
}
