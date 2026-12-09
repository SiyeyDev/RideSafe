using RideSafe.Riding;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Presentador provisional hasta que llegue la interfaz de Cindy: tiñe de gris la vista con un velo delante
    /// de la cámara (el manubrio queda por delante, como referencia fija) y escribe el texto encima.
    /// Se confirma manteniendo los dos frenos o con Enter.
    /// </summary>
    public class FreezeOverlay : MonoBehaviour, IEncounterPresenter
    {
        private const float FadeSeconds = 0.25f;
        private const float GrayAlpha = 0.6f;
        private const float BrakeHeld = 0.8f;
        private const float HoldSeconds = 1f;
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        [SerializeField] private Renderer _veil;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private MonoBehaviour _vehicleBehaviour;

        private MaterialPropertyBlock _properties;
        private IRideVehicle _vehicle;
        private float _shown;
        private float _held;

        public bool Visible { get; private set; }
        public bool ConfirmPressed { get; private set; }

        private void Awake()
        {
            _properties = new MaterialPropertyBlock();
            _vehicle = _vehicleBehaviour as IRideVehicle;
            Apply(0f);
        }

        public void ShowTrainingFeedback(string whatYouDid, string whatToDo, string why) =>
            Show("<b>Qué hiciste</b>\n" + whatYouDid + "\n\n<b>Qué debías hacer</b>\n" + whatToDo + "\n\n<i>" + why
                 + "</i>\n\n<size=70%>Mantén los dos frenos para volver a intentarlo</size>");

        public void ShowAccident(string message) =>
            Show("<b>" + message + "</b>\n\n<size=70%>Mantén los dos frenos para continuar</size>");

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

        private void Show(string text)
        {
            _text.text = text;
            Visible = true;
            ConfirmPressed = false;
            _held = 0f;
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            _shown = Mathf.MoveTowards(_shown, Visible ? 1f : 0f, dt / FadeSeconds);
            Apply(_shown);
            if (!Visible || _shown < 1f)
                return;
            bool brakes = _vehicle != null && _vehicle.FrontBrake >= BrakeHeld && _vehicle.RearBrake >= BrakeHeld;
            _held = brakes ? _held + dt : 0f;
            bool enter = Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame;
            ConfirmPressed |= enter || _held >= HoldSeconds;
        }

        private void Apply(float amount)
        {
            _veil.enabled = amount > 0f;
            _text.enabled = amount >= 1f;
            _veil.GetPropertyBlock(_properties);
            _properties.SetColor(ColorId, new Color(0.45f, 0.45f, 0.45f, GrayAlpha * amount));
            _veil.SetPropertyBlock(_properties);
        }
    }
}
