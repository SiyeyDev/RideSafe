using RideSafe.Module02.AutoHand;
using TMPro;
using UnityEngine;

namespace RideSafe.Module02.Spike
{
    /// <summary>Muestra en el visor y en logcat la entrada de conducción y los dos candidatos de giro.</summary>
    public class RideSpikePanel : MonoBehaviour
    {
        private const float LogInterval = 0.5f;
        private const string Instructions = "Pon las manos en el manubrio\ny mantén los dos gatillos 2 segundos";

        [SerializeField] private RideRigSpike _spike;
        [SerializeField] private TMP_Text _label;
        [Tooltip("Conduciendo solo se ve la velocidad de la bici; los datos siguen en el log.")]
        [SerializeField] private bool _instructionsOnly;

        private float _nextLog;
        private float _lastLog;
        private int _frames;
        private float _fps;

        private void Update()
        {
            RideInputState input = _spike.Input;
            _frames++;
            string text = (_spike.IsRiding ? "CONDUCIENDO" : "Manubrio recto: mantén los dos gatillos 2 s")
                + "\nvelocidad " + (_spike.Speed * 3.6f).ToString("F1") + " km/h  giro aplicado " + input.Steering.ToString("F2")
                + "\ngiro A (línea) " + _spike.Mounted.LineSteering.ToString("F2")
                + "  giro B (orientación) " + _spike.Mounted.MeanSteering.ToString("F2")
                + "\nacelerador " + input.Throttle.ToString("F2") + "  freno del. " + input.FrontBrake.ToString("F2")
                + "  freno tras. " + input.RearBrake.ToString("F2")
                + "\ntracking izq " + (input.LeftTracked ? "sí" : "NO") + "  der " + (input.RightTracked ? "sí" : "NO")
                + "  FPS " + _fps.ToString("F0");
            string mode = "\n\nModo " + _spike.Mode.DisplayName + ": hasta " + _spike.Mode.MaxSpeedKmh.ToString("F0")
                + " km/h\nX (o C en el teclado) para cambiar";
            _label.SetText(_instructionsOnly ? Instructions + mode : text);
            _label.gameObject.SetActive(!_instructionsOnly || !_spike.IsRiding);

            if (Time.unscaledTime < _nextLog)
                return;
            _fps = _frames / Mathf.Max(0.001f, Time.unscaledTime - _lastLog);
            _frames = 0;
            _lastLog = Time.unscaledTime;
            _nextLog = Time.unscaledTime + LogInterval;
            Debug.Log("[RideSpike] modo " + _spike.Mode.DisplayName + " " + text.Replace('\n', ' '));
        }
    }
}
