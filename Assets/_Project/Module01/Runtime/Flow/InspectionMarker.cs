using TMPro;
using UnityEngine;

namespace RideSafe.Module01
{
    /// <summary>
    /// El marcador flotante de un punto de inspección del vehículo: un aro azul pendiente, más
    /// grueso con foco y un ✓ cyan revisado (plan de la revisión del 24-11, T4; estados en
    /// <see cref="MarkerStyles"/>).
    /// <para>
    /// Hace tres cosas: mirar siempre al aprendiz, enseñar su estado, y quedarse quieto en reposo.
    /// Antes latía para que el ojo lo encontrara; la revisión lo quita (G7, manual de marca: «avoid
    /// rapid pulses»). Solo anima el cambio de estado del elemento enfocado.
    /// </para>
    /// <para>
    /// <b>Va en todos los puntos, también en los que delinean su pieza</b> con
    /// <see cref="InspectionHighlight"/>. Durante un tiempo se silenciaba donde había contorno,
    /// para no marcar lo mismo dos veces, pero recorriendo la experiencia (Cindy, 2026-10-21)
    /// encontrar todas las piezas solo con el contorno costaba: el marcador se ve de lejos, se puede
    /// pulsar, y revisado dice de un vistazo cuáles van. Donde no hay pieza propia —la batería del
    /// patinete va dentro del <c>cuerpo</c>, y el patinete no trae faro— es el único aviso.
    /// </para>
    /// </summary>
    [AddComponentMenu("RideSafe/Module 01/Inspection Marker")]
    [DisallowMultipleComponent]
    public partial class InspectionMarker : MonoBehaviour, IInspectionCue
    {
        [Tooltip("La '!' de la escena, que ya no se ve: la sustituye el aro.")]
        [SerializeField] private TMP_Text _glyph;

        [Tooltip("Lo que gira para mirar al aprendiz.")]
        [SerializeField] private Transform _billboard;

        /// <summary>Hijo del signo con el aro o el ✓ (antes, el punto que sustituyó a la «!»).</summary>
        public const string DotName = "Dot";

        /// <summary>El aro que se va mientras entra el ✓: solo existe durante el swap.</summary>
        private const string OutgoingName = "DotOut";

        /// <summary>
        /// Metros del aro sobre el centro de su esfera. La «!» flotaba a 26 cm y no se sabía a qué
        /// pieza iba: «pegarlos a lo que es» (cliente, 2026-11-19, 32:58). De 5 a 2 cm: «bajar un poco más
        /// los círculos» (reunión 09-12).
        /// </summary>
        public const float DotLift = .02f;

        private UnityEngine.UI.RawImage _dot;
        private UnityEngine.UI.RawImage _outgoing;

        [Tooltip("Ancho y alto, en metros, de la zona de clic: el recuadro del aro.")]
        [SerializeField] private Vector2 _clickSize = ClickSize;

        /// <summary>
        /// La zona de clic es un recuadro y no una esfera: en la cabina de la patineta el signo de la
        /// dirección queda 11-14 cm al lado del del display y más cerca, y la esfera de 12 cm tapaba el
        /// del display (Cindy, PO 2026-11-19). Sigue en 10×10 cm con el aro de 6 cm: si dos aros quedan
        /// demasiado cerca se separan sus anclajes, no se encoge el área (plan T5, paso 6).
        /// </summary>
        public static readonly Vector2 ClickSize = new Vector2(.1f, .1f);

        /// <summary>Hijo del signo que recibe el clic y se lo pasa al punto.</summary>
        public const string ClickAreaName = "ClickArea";

        private Transform _head;
        private Vector3 _baseScale;
        private bool _highlighted;
        private bool _resolved;
        private bool _focused;
        private bool _obscured;
        private bool _suppressed;
        private bool _dimmed;
        private WorldObjectTaskEntity _entity;
        private readonly StableFocus _stableFocus = new StableFocus(FeedbackTiming.FocusDwell, FeedbackTiming.FocusCooldown);

        // El estado que se está enseñando y su transición en curso.
        private MarkerState _shown;
        private bool _painted;
        private Color _fromColor;
        // El color del estado que se enseña, con su opacidad. La imagen solo lleva la opacidad: los
        // colores van pintados en la textura (MarkerTextures).
        private Color _color;
        private float _fromScale = 1f;
        private float _elapsed;
        private float _duration;
        private bool _swapping;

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

        /// <summary>¿Es un punto de la zona que toca revisar ahora?</summary>
        public bool IsHighlighted => _highlighted;

        /// <summary>¿Ya lo resolvió el aprendiz?</summary>
        public bool IsResolved => _resolved;

        /// <summary>El estado que enseña: revisado manda sobre el foco, y el foco solo cuenta en su zona.</summary>
        public MarkerState State =>
            _resolved ? MarkerState.Resolved : _focused && _highlighted ? MarkerState.Focused : MarkerState.Pending;

        /// <summary>La forma que enseña: aro o ✓.</summary>
        public MarkerGlyph Glyph => MarkerStyles.For(State).Glyph;

        /// <summary>¿Hay una transición en curso —del aro o la entrada del callout—? En reposo, nunca.</summary>
        public bool IsAnimating => (_duration > 0f && _elapsed < _duration) || IsCalloutAnimating;

        /// <summary>¿Lo atenúa el foco de otro punto (G8)?</summary>
        public bool IsDimmed => _dimmed;

        /// <summary>Color actual del aro. Para que un test pueda afirmar sin mirar la pantalla.</summary>
        public Color CurrentColor => _dot == null ? Color.clear : _color;

        /// <summary>El aro que se ve, o null si el signo no tiene dónde colgarlo.</summary>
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

        // También desde ConfigureForTests: en modo edición (tests, montador) no hay OnEnable.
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

        private void OnDestroy()
        {
            if (_entity != null)
                _entity.FocusChanged -= HandleFocus;
            ReleaseLocalization();
        }

        private void HandleFocus(RideSafe.TaskSequence.ITaskEntity _, bool focused) => SetFocused(focused);

        /// <summary>
        /// Monta el aro. Se hace aquí y no en la escena para no rehacer los marcadores guardados; la
        /// «!» de la escena se queda apagada. Mide <see cref="MarkerStyles.RingDiameterMm"/> en el
        /// mundo cuelgue de donde cuelgue: se divide por la escala del signo.
        /// </summary>
        private void EnsureDot()
        {
            if (_glyph != null)
                _glyph.enabled = false;
            if (_billboard == null || _dot != null)
                return;
            float scale = Mathf.Max(Mathf.Abs(transform.lossyScale.y), 1e-6f);
            _billboard.localPosition = new Vector3(0f, DotLift / scale, 0f);
            _dot = RingImage(DotName);
            _outgoing = RingImage(OutgoingName);
            _outgoing.gameObject.SetActive(false);
            EnsureFill();
        }

        private UnityEngine.UI.RawImage RingImage(string name)
        {
            Transform existing = _billboard.Find(name);
            GameObject go = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(_billboard, false);
            go.layer = _billboard.gameObject.layer;
            UnityEngine.UI.RawImage image = go.GetComponent<UnityEngine.UI.RawImage>();
            if (image == null)
                image = go.AddComponent<UnityEngine.UI.RawImage>();
            image.raycastTarget = false;
            DrawOnTop(image);
            float diameter = MarkerStyles.RingDiameterMm / 1000f / Mathf.Max(Mathf.Abs(_billboard.lossyScale.x), 1e-6f);
            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(diameter, diameter);
            rect.anchoredPosition = Vector2.zero;
            rect.localScale = Vector3.one;
            return image;
        }

        /// <summary>
        /// El aprendiz apunta al signo, pero el clic lo recibía solo la esfera del punto: 8 cm de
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
            // Antes de salir por oculto: un signo tapado no está en foco, y el anti-rebote lo sabe.
            TickStableFocus(IsVisible && State == MarkerState.Focused, Time.unscaledTime);
            TickFill(Time.unscaledDeltaTime);
            SyncEchoes();

            // Hidden sign: nothing to turn (and its click area would be moved for nothing).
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

            if (IsAnimating)
                Advance(Time.unscaledDeltaTime);
        }

        /// <summary>Lo enciende como punto de la zona en revisión, o lo apaga.</summary>
        public void SetHighlighted(bool value)
        {
            if (_highlighted == value)
                return;
            _highlighted = value;
            // Otra estación: el foco estable empieza de cero, sin cooldown heredado (T5, paso 5).
            _stableFocus.Reset();
            Repaint();
        }

        /// <summary>
        /// Otro punto tiene el foco (G8): un aro pendiente baja a <see cref="RideSafe.UI.UITokens.DimAlpha"/>
        /// y un ✓ a ×<see cref="RideSafe.UI.UITokens.DimResolvedFactor"/>. Al instante y sin animar; si
        /// algo estaba animando, termina ya, para que nunca animen dos a la vez.
        /// </summary>
        public void SetDimmed(bool value)
        {
            if (_dimmed == value)
                return;
            _dimmed = value;
            if (_dot != null && _painted)
                Settle();
        }

        /// <summary>Marca el punto como ya revisado. No se apaga: se queda visible como ✓.</summary>
        public void SetResolved(bool value)
        {
            if (_resolved == value)
                return;
            _resolved = value;
            Repaint();
        }

        /// <summary>
        /// El aprendiz lo está apuntando. Solo cuenta mientras su zona está en revisión y el punto no
        /// está revisado: un ✓ no vuelve a foco.
        /// </summary>
        public void SetFocused(bool value)
        {
            if (_focused == value)
                return;
            _focused = value;
            Repaint();
        }

        /// <summary>Avanza la transición en curso como si pasaran <paramref name="seconds"/>. Para tests.</summary>
        public void TickForTests(float seconds) => Advance(seconds);

        /// <summary>El color de reposo de un estado, con el atenuado aplicado (G8). Lo enfocado nunca se atenúa.</summary>
        private Color Rest(MarkerState state)
        {
            Color color = MarkerStyles.For(state).Ring;
            if (!_dimmed || state == MarkerState.Focused)
                return color;
            color.a = state == MarkerState.Resolved
                ? color.a * RideSafe.UI.UITokens.DimResolvedFactor
                : RideSafe.UI.UITokens.DimAlpha;
            return color;
        }

        /// <summary>
        /// Solo se ven los puntos de la zona en curso y los ya resueltos. Los de otras zonas se
        /// apagan del todo.
        /// <para>
        /// No es solo orden: es que <b>se montaban unos sobre otros</b>. Los puntos cuelgan a
        /// distintas profundidades a lo largo del vehículo, y cuando este se gira de frente para
        /// enseñar el manubrio, el de las llantas y el del sistema eléctrico se proyectan casi
        /// en el mismo punto de la pantalla. Medido en PlayMode, no supuesto.
        /// </para>
        /// </summary>
        private void Repaint()
        {
            bool visible = !_obscured && !_suppressed && (_highlighted || _resolved);
            if (_billboard != null)
                _billboard.gameObject.SetActive(visible);
            if (_dot == null)
                return;

            MarkerState state = State;
            bool wasPainted = _painted;
            if (!_painted || state != _shown)
            {
                MarkerState previous = _shown;
                bool animate = _painted && visible;
                _shown = state;
                _painted = true;

                // Solo anima lo que entra (G8): ganar el foco y revisarse. Perderlo es inmediato, y así
                // pasar el puntero de un aro a otro nunca deja dos animaciones a la vez.
                if (animate && state == MarkerState.Resolved)
                    StartSwap(previous);
                else if (animate && state == MarkerState.Focused)
                    StartTween(FeedbackTiming.StateTween);
                else
                    Settle();
            }
            RefreshCallout(visible, animate: wasPainted && visible);
        }

        private void StartTween(float seconds)
        {
            _fromColor = _color;
            _fromScale = _dot.rectTransform.localScale.x;
            _swapping = false;
            _elapsed = 0f;
            _duration = seconds;
            _dot.texture = MarkerTextures.For(MarkerStyles.For(_shown));
            Advance(0f);
        }

        /// <summary>El aro se encoge a ×0.8 y se apaga mientras el ✓ entra de ×0.8 a ×1 (ResolveSwap).</summary>
        private void StartSwap(MarkerState previous)
        {
            MarkerStyle before = MarkerStyles.For(previous);
            _outgoing.texture = _dot.texture != null ? _dot.texture : MarkerTextures.For(before);
            _fromColor = _color;
            _fromScale = _dot.rectTransform.localScale.x;
            _outgoing.gameObject.SetActive(true);
            _swapping = true;
            _elapsed = 0f;
            _duration = FeedbackTiming.ResolveSwap;
            _dot.texture = MarkerTextures.For(MarkerStyles.For(_shown));
            Advance(0f);
        }

        private void Advance(float seconds)
        {
            AdvanceCallout(seconds);
            if (_dot == null || _duration <= 0f)
                return;
            _elapsed = Mathf.Min(_elapsed + seconds, _duration);
            float e = RideSafe.UI.UITokens.Motion.EaseOut(_elapsed / _duration);
            MarkerStyle target = MarkerStyles.For(_shown);
            Color rest = Rest(_shown);
            if (_swapping)
            {
                Color gone = _fromColor;
                gone.a = Mathf.Lerp(_fromColor.a, 0f, e);
                _outgoing.color = MarkerStyles.Tint(gone);
                _outgoing.rectTransform.localScale = Vector3.one * Mathf.Lerp(_fromScale, _fromScale * MarkerStyles.ResolveScale, e);
                Color coming = rest;
                coming.a = Mathf.Lerp(0f, rest.a, e);
                SetColor(coming);
                _dot.rectTransform.localScale = Vector3.one * Mathf.Lerp(MarkerStyles.ResolveScale, target.Scale, e);
            }
            else
            {
                SetColor(Color.Lerp(_fromColor, rest, e));
                _dot.rectTransform.localScale = Vector3.one * Mathf.Lerp(_fromScale, target.Scale, e);
            }
            if (_elapsed >= _duration)
                Settle();
        }

        private void SetColor(Color color)
        {
            _color = color;
            _dot.color = MarkerStyles.Tint(color);
        }

        /// <summary>
        /// Siempre por delante de la geometría: el aro cuelga sobre la pieza y, al girar el vehículo,
        /// otra pieza lo tapaba (PO, 2026-12-04). En PC ya lo pintaba la cámara de overlay; en el Quest
        /// no hay overlay. Una sola vez por imagen: el material propio ya lleva el ZTest.
        /// </summary>
        private static void DrawOnTop(UnityEngine.UI.Graphic graphic)
        {
            if (graphic.material == null || graphic.material == graphic.defaultMaterial)
                RideSafe.UI.SubtitleView.DrawOnTop(graphic);
        }

        /// <summary>Deja el estado actual tal cual, sin transición.</summary>
        private void Settle()
        {
            _duration = 0f;
            _elapsed = 0f;
            _swapping = false;
            if (_outgoing != null)
                _outgoing.gameObject.SetActive(false);
            MarkerStyle style = MarkerStyles.For(_shown);
            _dot.texture = MarkerTextures.For(style);
            SetColor(Rest(_shown));
            _dot.rectTransform.localScale = Vector3.one * style.Scale;
            if (_billboard != null)
                _billboard.localScale = _baseScale;
        }

        /// <summary>Solo para tests y para el montador de escena.</summary>
        public void ConfigureForTests(TMP_Text glyph, Transform billboard)
        {
            _glyph = glyph;
            _billboard = billboard;
            _baseScale = billboard != null ? billboard.localScale : Vector3.one;
            _dot = null;
            _fill = null;
            _fillProgress = 0f;
            _fillFired = false;
            _painted = false;
            _callout = null;
            _diagonal = _horizontal = null;
            _pill = null;
            _label = null;
            _calloutElapsed = -1f;
            HookEntity();
            EnsureClickArea();
            EnsureDot();
            Repaint();
        }
    }
}
