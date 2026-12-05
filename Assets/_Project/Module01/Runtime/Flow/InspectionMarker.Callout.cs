using System;
using Cachacos;
using RideSafe.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RideSafe.Module01
{
    /// <summary>
    /// El callout técnico del punto enfocado (plan de la revisión del 24-11, G3 y T5): aro → línea
    /// conectora → etiqueta con el nombre exacto de la comprobación.
    /// <para>
    /// Va en el canvas del propio signo, sin malla nueva: dos <see cref="Image"/> de 1,5 mm para la
    /// línea —un quiebre como máximo: 30 mm a 45° y 20 mm en horizontal— y una píldora Beam Navy con
    /// la TMP. Sale <b>hacia fuera del centro del vehículo</b>, para no tapar la pieza ni el centro de
    /// la vista. Nada de esto recibe rayos: taparía el clic del punto de al lado.
    /// </para>
    /// <para>
    /// Entra en orden —la línea se alarga en <c>CalloutLine</c> y la etiqueta aparece a los 100 ms en
    /// <c>LabelIn</c>— y se va <b>de golpe</b> al perder el foco (G8: solo anima lo que entra).
    /// </para>
    /// </summary>
    public partial class InspectionMarker : IInspectionLabel
    {
        /// <summary>Hijo del signo con la línea y la etiqueta.</summary>
        public const string CalloutName = "Callout";

        /// <summary>Medidas del callout en milímetros de mundo (G3).</summary>
        public const float CalloutStrokeMm = 1.5f, CalloutDiagonalMm = 30f, CalloutHorizontalMm = 20f;

        /// <summary>Holgura de la píldora alrededor del texto, en fracciones del padding del kit.</summary>
        private const float PillPadX = .5f, PillPadY = .25f;

        [Tooltip("Fuente de la etiqueta del callout: Inter SemiBold (rol Label). La pone el montador; sin ella, la de TMP.")]
        [SerializeField] private TMP_FontAsset _labelFont;

        [Tooltip("Sprite de píldora de la etiqueta (Status_Pill_Default). La pone el montador; sin él, un rectángulo.")]
        [SerializeField] private Sprite _pillSprite;

        private RectTransform _callout;
        private RectTransform _diagonal;
        private RectTransform _horizontal;
        private Image _pill;
        private TMP_Text _label;
        private string _labelKey;
        private string _labelText = string.Empty;
        private ILocalizationProvider _localization;
        private Transform _vehicleCenter;
        private float _side = 1f;
        private float _calloutElapsed = -1f;

        /// <summary>Lo avisa una vez por entrada sostenida en foco (<see cref="StableFocus"/>): lo escucha el SFX.</summary>
        public event Action<InspectionMarker> FocusStabilized;

        /// <summary>El término de I2 del nombre del punto.</summary>
        public string LabelKey => _labelKey;

        /// <summary>El nombre tal como se lee ahora, en el idioma activo.</summary>
        public string LabelText => _labelText;

        /// <summary>¿Se ve el callout? Solo con foco y con el signo a la vista.</summary>
        public bool IsCalloutVisible => _callout != null && _callout.gameObject.activeSelf;

        /// <summary>La etiqueta va dentro del callout: se ve cuando se ve él.</summary>
        public bool IsLabelVisible => IsCalloutVisible;

        /// <summary>Tramos de la línea conectora: dos, un quiebre.</summary>
        public int CalloutSegments => _diagonal != null && _horizontal != null ? 2 : 0;

        /// <summary>Hacia dónde sale el callout en el mundo, del aro al final de la línea.</summary>
        public Vector3 CalloutDirection
        {
            get
            {
                Transform frame = _billboard != null ? _billboard : transform;
                Vector3 local = new Vector3(_side * (Diagonal.x + CalloutHorizontalMm), Diagonal.y, 0f);
                return frame.TransformDirection(local).normalized;
            }
        }

        /// <summary>
        /// Del centro del vehículo al punto, en horizontal. Sin centro, hacia la derecha del signo:
        /// sin vehículo no hay nada que tapar.
        /// </summary>
        public Vector3 OutwardFromVehicleCenter
        {
            get
            {
                Transform frame = _billboard != null ? _billboard : transform;
                if (_vehicleCenter == null)
                    return frame.right;
                Vector3 outward = Vector3.ProjectOnPlane(frame.position - _vehicleCenter.position, Vector3.up);
                return outward.sqrMagnitude > 1e-8f ? outward.normalized : frame.right;
            }
        }

        /// <summary>El tramo a 45°, en mm, hacia la derecha y arriba (el lado lo pone <c>_side</c>).</summary>
        private static Vector2 Diagonal => new Vector2(1f, 1f) * (CalloutDiagonalMm * .70710678f);

        /// <summary>Lo llama <see cref="VehicleStage"/> con el modelo activo: de él sale «hacia fuera».</summary>
        public void SetVehicleCenter(Transform center) => _vehicleCenter = center;

        public void SetLabel(string nameKey)
        {
            _labelKey = nameKey;
            ResolveLabel();
        }

        /// <summary>
        /// Por el <see cref="ServiceLocator"/> y no por <c>UIText</c>: este guarda el proveedor en un
        /// estático y no vería uno registrado después.
        /// </summary>
        private void ResolveLabel()
        {
            ILocalizationProvider provider = ServiceLocator.Instance.RequestService<ILocalizationProvider>();
            if (!ReferenceEquals(provider, _localization))
            {
                if (_localization != null)
                    _localization.LanguageChanged -= HandleLanguageChanged;
                _localization = provider;
                if (_localization != null)
                    _localization.LanguageChanged += HandleLanguageChanged;
            }
            string translated = string.IsNullOrEmpty(_labelKey) || _localization == null
                ? null
                : _localization.GetTranslation(_labelKey);
            _labelText = string.IsNullOrEmpty(translated) ? _labelKey ?? string.Empty : translated;
            if (_label != null)
            {
                _label.text = _labelText;
                LayoutCallout();
            }
        }

        private void HandleLanguageChanged()
        {
            if (this == null)
                return;
            ResolveLabel();
        }

        private void ReleaseLocalization()
        {
            if (_localization != null)
                _localization.LanguageChanged -= HandleLanguageChanged;
            _localization = null;
        }

        /// <summary>Lo enseña al entrar en foco, con su animación, y lo quita de golpe al salir.</summary>
        private void RefreshCallout(bool signVisible, bool animate)
        {
            bool show = signVisible && State == MarkerState.Focused;
            if (show == IsCalloutVisible)
                return;
            if (!show)
            {
                _callout.gameObject.SetActive(false);
                _calloutElapsed = -1f;
                return;
            }
            if (!EnsureCallout())
                return;
            _side = Vector3.Dot(OutwardFromVehicleCenter, _billboard.right) < 0f ? -1f : 1f;
            LayoutCallout();
            _callout.gameObject.SetActive(true);
            _calloutElapsed = animate ? 0f : -1f;
            RevealCallout(animate ? 0f : 1f);
        }

        /// <summary>Avanza la entrada del callout.</summary>
        private void AdvanceCallout(float seconds)
        {
            if (_calloutElapsed < 0f)
                return;
            _calloutElapsed += seconds;
            RevealCallout(_calloutElapsed);
            if (_calloutElapsed >= FeedbackTiming.FocusEntry)
                _calloutElapsed = -1f;
        }

        private bool IsCalloutAnimating => _calloutElapsed >= 0f;

        /// <summary>
        /// A los <paramref name="t"/> segundos de entrar: la línea crece de la punta del aro hacia
        /// fuera —primero la diagonal, luego la horizontal, al mismo ritmo— y la etiqueta funde.
        /// </summary>
        private void RevealCallout(float t)
        {
            float line = UITokens.Motion.EaseOut(t / FeedbackTiming.CalloutLine);
            float split = CalloutDiagonalMm / (CalloutDiagonalMm + CalloutHorizontalMm);
            SetLength(_diagonal, CalloutDiagonalMm * Mathf.Clamp01(line / split));
            SetLength(_horizontal, CalloutHorizontalMm * Mathf.Clamp01((line - split) / (1f - split)));
            float label = UITokens.Motion.EaseOut((t - FeedbackTiming.LabelInDelay) / FeedbackTiming.LabelIn);
            SetAlpha(_pill, MarkerStyles.LabelPill.a * label);
            SetAlpha(_label, UITokens.LabelText.a * label);
        }

        private bool EnsureCallout()
        {
            if (_callout != null)
                return true;
            if (_billboard == null)
                return false;
            _callout = Rect(CalloutName, _billboard);
            _diagonal = Line("Diagonal");
            _horizontal = Line("Horizontal");

            RectTransform pill = Rect("Pill", _callout);
            _pill = Ensure<Image>(pill.gameObject);
            _pill.raycastTarget = false;
            _pill.color = MarkerStyles.LabelPill;
            if (_pillSprite != null)
            {
                _pill.sprite = _pillSprite;
                _pill.type = Image.Type.Sliced;
            }

            RectTransform text = Rect("Label", pill);
            text.anchorMin = Vector2.zero;
            text.anchorMax = Vector2.one;
            text.offsetMin = text.offsetMax = Vector2.zero;
            TextMeshProUGUI label = Ensure<TextMeshProUGUI>(text.gameObject);
            if (_labelFont != null)
                label.font = _labelFont;
            label.color = UITokens.LabelText;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.raycastTarget = false;
            _label = label;
            _label.text = _labelText;
            RideSafe.UI.SubtitleView.DrawOnTop(_callout);
            _callout.gameObject.SetActive(false);
            return true;
        }

        private RectTransform Line(string name)
        {
            RectTransform line = Rect(name, _callout);
            Image image = Ensure<Image>(line.gameObject);
            image.raycastTarget = false;
            // Blanca, como el trazo enfocado: el azul eléctrico fino no se veía sobre el gabinete gris.
            image.color = MarkerStyles.Highlight;
            line.pivot = new Vector2(0f, .5f);
            return line;
        }

        // Con == y no con ??: en el editor GetComponent devuelve un nulo falso que ?? no ve.
        private static T Ensure<T>(GameObject go) where T : Component
        {
            T component = go.GetComponent<T>();
            return component != null ? component : go.AddComponent<T>();
        }

        private RectTransform Rect(string name, Transform parent)
        {
            Transform existing = parent.Find(name);
            GameObject go = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.layer = _billboard.gameObject.layer;
            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.anchoredPosition = Vector2.zero;
            rect.localRotation = Quaternion.identity;
            rect.localScale = Vector3.one;
            return rect;
        }

        /// <summary>
        /// Coloca los tramos y la píldora en milímetros de mundo, divididos por la escala del signo
        /// para que midan lo mismo cuelgue de donde cuelgue. Arranca en el borde del aro enfocado.
        /// </summary>
        private void LayoutCallout()
        {
            if (_callout == null)
                return;
            float mm = .001f / Mathf.Max(Mathf.Abs(_billboard.lossyScale.x), 1e-6f);
            float radius = MarkerStyles.VisibleRingMm * .5f * MarkerStyles.FocusScale;
            Vector2 start = new Vector2(_side, 1f) * (radius * .70710678f);
            Vector2 bend = start + new Vector2(_side * Diagonal.x, Diagonal.y);
            Vector2 end = bend + new Vector2(_side * CalloutHorizontalMm, 0f);

            Place(_diagonal, start * mm, _side > 0f ? 45f : 135f, CalloutStrokeMm * mm);
            Place(_horizontal, bend * mm, _side > 0f ? 0f : 180f, CalloutStrokeMm * mm);

            // Rol Label (G11): Inter SemiBold 16 unidades del kit, pasadas a mm de mundo.
            float fontMm = UITokens.Type.LabelSize * UITokens.WorldUnitMeters * 1000f;
            _label.fontSize = fontMm * mm;
            Vector2 preferred = _label.font != null ? _label.GetPreferredValues(_labelText) : Vector2.zero;
            float padX = UITokens.Pad * PillPadX * UITokens.WorldUnitMeters * 1000f * mm;
            float padY = UITokens.Pad * PillPadY * UITokens.WorldUnitMeters * 1000f * mm;
            Vector2 size = new Vector2(preferred.x + 2f * padX, Mathf.Max(preferred.y, fontMm * mm) + 2f * padY);
            RectTransform pill = _pill.rectTransform;
            pill.pivot = new Vector2(_side > 0f ? 0f : 1f, .5f);
            pill.sizeDelta = size;
            pill.anchoredPosition = end * mm;
            if (_pill.sprite != null)
                _pill.pixelsPerUnitMultiplier = _pill.sprite.rect.height / Mathf.Max(size.y, 1e-6f);
        }

        private static void Place(RectTransform line, Vector2 from, float degrees, float stroke)
        {
            line.anchoredPosition = from;
            line.localRotation = Quaternion.Euler(0f, 0f, degrees);
            line.sizeDelta = new Vector2(line.sizeDelta.x, stroke);
        }

        private void SetLength(RectTransform line, float lengthMm)
        {
            float mm = .001f / Mathf.Max(Mathf.Abs(_billboard.lossyScale.x), 1e-6f);
            line.sizeDelta = new Vector2(lengthMm * mm, line.sizeDelta.y);
        }

        private static void SetAlpha(Graphic graphic, float alpha)
        {
            Color color = graphic.color;
            color.a = alpha;
            graphic.color = color;
        }

        /// <summary>
        /// Pasa el foco por el anti-rebote y avisa una sola vez por entrada sostenida. En
        /// <c>LateUpdate</c> con el foco real; los tests le dan el tiempo.
        /// </summary>
        private void TickStableFocus(bool pointerInside, float now)
        {
            if (_stableFocus.Tick(pointerInside, now))
                FocusStabilized?.Invoke(this);
        }

        /// <summary>Un paso del foco estable con el puntero y el reloj que diga el test.</summary>
        public void TickForTests(bool pointerInside, float now) => TickStableFocus(pointerInside, now);

        /// <summary>Lo pone el montador de escena: fuente de la etiqueta y píldora del kit.</summary>
        public void ConfigureCallout(TMP_FontAsset labelFont, Sprite pillSprite)
        {
            _labelFont = labelFont;
            _pillSprite = pillSprite;
        }
    }
}
