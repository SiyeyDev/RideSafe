using UnityEngine;
using UnityEngine.UI;

namespace RideSafe.Module01
{
    /// <summary>
    /// Apuntar para abrir (Charlie, 2026-12-05): en VR se apunta con el rayo, como en los paneles. Mientras
    /// el rayo está sobre el aro su centro se llena como un reloj en <see cref="FeedbackTiming.SelectDwell"/>;
    /// lleno, el punto se confirma igual que con un clic y sale el podio. Apartar el rayo lo vacía.
    /// </summary>
    public partial class InspectionMarker
    {
        /// <summary>Hijo del aro con el relleno.</summary>
        public const string FillName = "Fill";

        private Image _fill;
        private float _fillProgress;
        // Ya se abrió con este apuntado: hasta que el rayo salga no se vuelve a llenar.
        private bool _fillFired;

        /// <summary>Cuánto lleva lleno, de 0 a 1.</summary>
        public float FillProgress => _fillProgress;

        /// <summary>El relleno, o null si el signo no tiene dónde colgarlo.</summary>
        public Image Fill => _fill;

        /// <summary>Avanza el llenado como si pasaran <paramref name="seconds"/>. Para tests.</summary>
        public void TickFillForTests(float seconds) => TickFill(seconds);

        private void EnsureFill()
        {
            if (_dot == null || _fill != null)
                return;
            Transform existing = _dot.transform.Find(FillName);
            GameObject go = existing != null ? existing.gameObject : new GameObject(FillName, typeof(RectTransform));
            go.transform.SetParent(_dot.transform, false);
            go.layer = _dot.gameObject.layer;
            _fill = go.GetComponent<Image>();
            if (_fill == null)
                _fill = go.AddComponent<Image>();
            Texture2D disc = MarkerTextures.Disc();
            _fill.sprite = Sprite.Create(disc, new Rect(0f, 0f, disc.width, disc.height), new Vector2(.5f, .5f));
            _fill.type = Image.Type.Filled;
            _fill.fillMethod = Image.FillMethod.Radial360;
            _fill.fillOrigin = (int)Image.Origin360.Top;
            _fill.fillClockwise = true;
            _fill.color = MarkerStyles.FillBlue;
            _fill.raycastTarget = false;
            DrawOnTop(_fill);
            // Del tamaño del aro y con su escala: el disco de la textura ya cabe dentro del trazo.
            RectTransform rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
            ShowFill(0f);
        }

        private void TickFill(float seconds)
        {
            if (State != MarkerState.Focused || !IsVisible)
            {
                // Sin rayo encima (o revisado, o tapado por el popup): vacío y listo para otro apuntado.
                if (!_focused)
                    _fillFired = false;
                ShowFill(0f);
                return;
            }
            if (_fillFired)
                return;
            ShowFill(_fillProgress + seconds / FeedbackTiming.SelectDwell);
            if (_fillProgress < 1f)
                return;
            _fillFired = true;
            ShowFill(0f);
            if (_entity != null)
                _entity.Confirm();
        }

        private void ShowFill(float progress)
        {
            _fillProgress = Mathf.Clamp01(progress);
            if (_fill == null)
                return;
            _fill.fillAmount = _fillProgress;
            _fill.gameObject.SetActive(_fillProgress > 0f);
        }
    }
}
