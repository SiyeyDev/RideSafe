using RideSafe.Riding;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Presentador provisional hasta que llegue la interfaz de Cindy: tiñe de gris la vista con un velo delante
    /// de la cámara (el manubrio queda por delante, como referencia fija) y escribe el texto encima.
    /// Se confirma manteniendo los dos frenos o con Enter. Las confirmaciones de acierto no congelan: se leen
    /// unos segundos sobre un velo tenue, más arriba, y se van solas.
    /// </summary>
    public class FreezeOverlay : MonoBehaviour, IEncounterPresenter
    {
        private const float FadeSeconds = 0.25f;
        private const float GrayAlpha = 0.6f;
        private const float ConfirmationAlpha = 0.2f;
        private const float ConfirmationSeconds = 4f;
        private const float ConfirmationLift = 0.12f;
        private const float BrakeHeld = 0.8f;
        private const float HoldSeconds = 1f;
        /// <summary>Segundos mínimos de lectura antes de aceptar la confirmación (explicación / accidente).</summary>
        private const float MinReadFeedback = 3f;
        private const float MinReadAccident = 1f;
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        [SerializeField] private Renderer _veil;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private MonoBehaviour _vehicleBehaviour;

        private MaterialPropertyBlock _properties;
        private IRideVehicle _vehicle;
        private Vector3 _textHome;
        private float _shown;
        private float _held;
        private float _confirmUntil;
        private float _readUntil;
        private bool _brakesArmed;

        public bool Visible { get; private set; }
        public bool ConfirmPressed { get; private set; }
        /// <summary>Hay una confirmación de acierto en pantalla.</summary>
        public bool Confirming { get; private set; }

        private void Awake()
        {
            _properties = new MaterialPropertyBlock();
            _vehicle = _vehicleBehaviour as IRideVehicle;
            _textHome = _text.transform.localPosition;
            Apply(0f, GrayAlpha);
        }

        public void ShowTrainingFeedback(string whatYouDid, string whatToDo, string why) =>
            Show(MinReadFeedback, "<b>Qué hiciste</b>\n" + whatYouDid + "\n\n<b>Qué debías hacer</b>\n" + whatToDo
                 + "\n\n<i>" + why + "</i>\n\n<size=70%>Suelta y mantén los dos frenos para volver a intentarlo</size>");

        public void ShowAccident(string message) =>
            Show(MinReadAccident, "<b>" + message + "</b>\n\n<size=70%>Suelta y mantén los dos frenos para continuar</size>");

        public void ShowConfirmation(string message)
        {
            if (Visible)
                return;
            _text.text = message;
            _text.transform.localPosition = _textHome + Vector3.up * ConfirmationLift;
            Confirming = true;
            _confirmUntil = Time.unscaledTime + ConfirmationSeconds;
        }

        public void Hide()
        {
            Visible = false;
            ConfirmPressed = false;
        }

        /// <summary>Para pruebas y para el facilitador: confirma sin frenos ni teclado.</summary>
        public void Confirm()
        {
            if (Visible)
                ConfirmPressed = true;
        }

        private void Show(float minRead, string text)
        {
            Confirming = false;
            _text.text = text;
            _text.transform.localPosition = _textHome;
            Visible = true;
            ConfirmPressed = false;
            _held = 0f;
            _readUntil = Time.unscaledTime + minRead;
            _brakesArmed = false; // quien frenó al ver el peligro tiene que soltar antes: si no, se saltaría la explicación
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (Confirming && Time.unscaledTime >= _confirmUntil)
                Confirming = false;
            bool on = Visible || Confirming;
            _shown = Mathf.MoveTowards(_shown, on ? 1f : 0f, dt / FadeSeconds);
            Apply(_shown, Visible ? GrayAlpha : ConfirmationAlpha);
            if (!Visible || _shown < 1f)
                return;
            bool brakes = _vehicle != null && _vehicle.FrontBrake >= BrakeHeld && _vehicle.RearBrake >= BrakeHeld;
            _brakesArmed |= !brakes;
            brakes &= _brakesArmed && Time.unscaledTime >= _readUntil;
            _held = brakes ? _held + dt : 0f;
            bool enter = Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame && Time.unscaledTime >= _readUntil;
            ConfirmPressed |= enter || _held >= HoldSeconds;
        }

        private void Apply(float amount, float alpha)
        {
            _veil.enabled = amount > 0f;
            _text.enabled = amount >= 1f;
            _veil.GetPropertyBlock(_properties);
            float gray = Visible ? 0.45f : 0.05f; // gris al congelar; casi negro y tenue para leer una confirmación
            _properties.SetColor(ColorId, new Color(gray, gray, gray, alpha * amount));
            _veil.SetPropertyBlock(_properties);
        }
    }
}
