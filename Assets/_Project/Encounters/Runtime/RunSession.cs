using RideSafe.Riding;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Las dos pasadas del módulo: primero el entrenamiento entero y, cuando todos sus eventos están superados,
    /// el único salto al inicio de la evaluación. Cada evento solo actúa en su pasada.
    /// La tecla E salta ya a la evaluación (facilitador y demostraciones).
    /// </summary>
    public class RunSession : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour _vehicleBehaviour;
        [SerializeField] private Transform _evaluationStart;
        [SerializeField] private EncounterDirector[] _training = System.Array.Empty<EncounterDirector>();
        [Tooltip("Segundos tras superar el último evento de entrenamiento antes del salto.")]
        [SerializeField] private float _jumpDelay = 3f;

        private IRideVehicle _vehicle;
        private float _allPassedAt = -1f;

        public RunMode Mode { get; private set; } = RunMode.Training;

        private void Awake() => _vehicle = _vehicleBehaviour as IRideVehicle;

        private void Update()
        {
            if (Mode != RunMode.Training)
                return;
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                StartEvaluation();
                return;
            }
            if (_training.Length == 0 || !AllPassed())
                return;
            if (_allPassedAt < 0f)
                _allPassedAt = Time.time;
            else if (Time.time - _allPassedAt >= _jumpDelay)
                StartEvaluation();
        }

        /// <summary>
        /// Salta al inicio de la evaluación. Con un evento de entrenamiento congelado no se salta: ese evento es el
        /// único que puede reanudar, y al cambiar de pasada quedaría la pantalla gris para siempre.
        /// </summary>
        public void StartEvaluation()
        {
            if (Mode != RunMode.Training || AnyFrozen())
                return;
            Mode = RunMode.Evaluation;
            _vehicle.PlaceAt(new Pose(_evaluationStart.position, _evaluationStart.rotation));
        }

        private bool AnyFrozen()
        {
            foreach (EncounterDirector director in _training)
                if (director.Run != null && director.Run.Phase == EncounterPhase.Frozen)
                    return true;
            return false;
        }

        private bool AllPassed()
        {
            foreach (EncounterDirector director in _training)
                if (director.Run == null || director.Run.Phase != EncounterPhase.Passed)
                    return false;
            return true;
        }
    }
}
