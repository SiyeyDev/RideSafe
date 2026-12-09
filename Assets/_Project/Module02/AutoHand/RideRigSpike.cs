using Autohand;
using UnityEngine;

namespace RideSafe.Module02.AutoHand
{
    /// <summary>
    /// Prototipo de conducción: la e-bike se mueve y lleva encima al XRPlayer entero. No es el vehículo de F2.
    /// Mantener los dos frenos alinea al usuario con la bici, calibra el manubrio y lo deja listo; no hay Activation.
    /// </summary>
    [DefaultExecutionOrder(11000)] // Después de HandAnimator (10000), que si no abriría los dedos.
    public class RideRigSpike : MonoBehaviour
    {
        private const float MountHoldSeconds = 2f;
        private const float BrakeHeld = 0.8f;
        private const float ThrottleReleased = 0.1f;
        private const float BrakeDeceleration = 4f;
        private const float CoastDeceleration = 0.5f;
        private const float FullTurnSpeed = 3f;
        private const float TrackingSettleSeconds = 0.5f;
        private const float MinHeadHeight = 0.3f;
        private const float GroundProbeHeight = 1f;
        // Giro y cambio de velocidad a partir de los que el mareo es más probable. Prototipo, calibrar en visor.
        private const float StrongTurnDegreesPerSecond = 15f;
        private const float StrongAcceleration = 1f;

        [SerializeField] private AutoHandRideInput _mounted;
        [SerializeField] private DesktopRideInput _desktop;
        [SerializeField] private RidingModeSwitch _mode;
        [SerializeField] private AutoHandPlayer _player;
        [SerializeField] private RideBikeView _bike;
        [SerializeField] private Transform _leftController;
        [SerializeField] private Transform _rightController;
        [Tooltip("Suelos por los que rueda la bici. Donde se solapan manda el más alto.")]
        [SerializeField] private Collider[] _ground;
        [Tooltip("El usuario empieza ya sentado en la bici, y vuelve a alinearse al ponerse el visor.")]
        [SerializeField] private bool _startOnBike;
        [Tooltip("Modos que se eligen antes de empezar. El primero es el inicial.")]
        [SerializeField] private RideModeSO[] _modes;

        private float _brakesHeldFor;
        private float _boardIn = TrackingSettleSeconds;
        private bool _ready;
        private bool _throttleArmed;
        private Pose _seat;
        private int _modeIndex;
        private float _steering;

        public float Speed { get; private set; }
        public Pose Pose => new Pose(Vehicle.position, Vehicle.rotation);
        public RideModeSO Mode => _modes[_modeIndex];
        /// <summary>De 0 (recto y a velocidad constante) a 1 (giro o cambio de velocidad fuerte).</summary>
        public float MotionIntensity { get; private set; }
        public bool IsRiding => _ready && _mode.IsRiding;
        public AutoHandRideInput Mounted => _mounted;
        public RideInputState Input => _desktop.isActiveAndEnabled ? _desktop.Current : _mounted.Current;

        private Transform Vehicle => _bike.transform;
        private Transform Rig => _player.transform.parent;

        private void Update()
        {
            if (_startOnBike)
                WaitForBoarding(Time.unscaledDeltaTime);
            RideInputState input = Input;
            if (IsRiding)
                Ride(input, Time.deltaTime);
            else
            {
                MotionIntensity = 0f;
                WaitForMount(input, Time.deltaTime);
            }
        }

        private void LateUpdate()
        {
            _bike.Show(IsRiding ? Input.Steering : 0f, Speed, Time.deltaTime);
            // En modo conducción Auto Hand ya no mueve las manos: sin esto quedarían congeladas.
            if (_mode.IsRiding)
            {
                PlaceHand(_player.handLeft, _bike.LeftGrip);
                PlaceHand(_player.handRight, _bike.RightGrip);
            }
        }

        private void PlaceHand(Hand hand, Transform grip)
        {
            if (_ready)
                _bike.Hold(hand, grip);
            else
                _bike.Reach(hand, grip);
        }

        /// <summary>Al volver a ponerse el visor la bici está parada y hay que confirmar otra vez con los frenos.</summary>
        private void OnApplicationPause(bool paused)
        {
            if (paused || !_startOnBike)
                return;
            _ready = false;
            Speed = 0f;
            _boardIn = TrackingSettleSeconds;
        }

        /// <summary>Alinea al usuario con la bici, toma el manubrio actual como recto y permite conducir.</summary>
        public void Mount()
        {
            Speed = 0f;
            _steering = 0f;
            _brakesHeldFor = 0f;
            _mode.Enter();
            Align(_mounted.LeftTracked && _mounted.RightTracked);
            _mounted.CalibrateNeutral();
            // Quien agarra el manubrio apretando el grip no debe salir disparado: primero lo suelta.
            _throttleArmed = Input.Throttle < ThrottleReleased;
            _ready = true;
        }

        /// <summary>El modo solo se cambia antes de empezar a conducir.</summary>
        public void NextMode()
        {
            if (!IsRiding)
                _modeIndex = (_modeIndex + 1) % _modes.Length;
        }

        public void MoveTo(Vector3 position, float yaw)
        {
            Vehicle.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            Mount();
        }

        private void WaitForBoarding(float deltaTime)
        {
            if (_boardIn <= 0f || _player.headCamera.transform.localPosition.y < MinHeadHeight)
                return;
            _boardIn -= deltaTime;
            if (_boardIn > 0f)
                return;
            _mode.Enter();
            Align(false); // Al ponerse el visor las manos pueden estar en cualquier sitio.
        }

        private void WaitForMount(RideInputState input, float deltaTime)
        {
            bool held = input.BothTracked && input.MappingValid && input.FrontBrake >= BrakeHeld && input.RearBrake >= BrakeHeld;
            _brakesHeldFor = held ? _brakesHeldFor + deltaTime : 0f;
            if (_brakesHeldFor >= MountHoldSeconds)
                Mount();
        }

        private void Align(bool useHands)
        {
            Transform head = _player.headCamera.transform;
            Pose rig = RiderAlignment.RigPose(
                new Pose(Rig.position, Rig.rotation), new Pose(head.position, head.rotation),
                _leftController.position, _rightController.position, useHands,
                new Pose(Vehicle.position, Vehicle.rotation), _bike.StraightGrips);
            Quaternion toVehicle = Quaternion.Inverse(Vehicle.rotation);
            _seat = new Pose(toVehicle * (rig.position - Vehicle.position), toVehicle * rig.rotation);
            CarryRider();
        }

        private void CarryRider() =>
            Rig.SetPositionAndRotation(Vehicle.position + Vehicle.rotation * _seat.position, Vehicle.rotation * _seat.rotation);

        private void Ride(RideInputState input, float deltaTime)
        {
            _throttleArmed |= input.Throttle < ThrottleReleased;
            float throttle = _throttleArmed && input.BothTracked && input.MappingValid ? input.Throttle : 0f;
            // Cada apertura del acelerador tiende a su propia velocidad: así se puede graduar y mantener.
            float target = throttle * Mode.MaxSpeedKmh / 3.6f;
            float rate = Speed < target ? throttle * Mode.Acceleration : CoastDeceleration;
            float previousSpeed = Speed;
            float brake = Mathf.Max(input.FrontBrake, input.RearBrake) * BrakeDeceleration;
            Speed = Mathf.Max(0f, Mathf.MoveTowards(Speed, target, rate * deltaTime) - brake * deltaTime);

            _steering = Mode.SteeringSmoothing > 0f
                ? Mathf.Lerp(_steering, input.Steering, 1f - Mathf.Exp(-deltaTime / Mode.SteeringSmoothing))
                : input.Steering;
            float turn = _steering * TurnRate();
            if (deltaTime > 0f)
                MotionIntensity = Mathf.Clamp01(Mathf.Max(Mathf.Abs(turn) / StrongTurnDegreesPerSecond,
                    Mathf.Abs(Speed - previousSpeed) / deltaTime / StrongAcceleration));

            Vehicle.Rotate(0f, turn * deltaTime, 0f, Space.World);
            Vehicle.position = OnGround(Vehicle.position + Vehicle.forward * (Speed * deltaTime));
            CarryRider();
        }

        private Vector3 OnGround(Vector3 position)
        {
            var down = new Ray(position + Vector3.up * GroundProbeHeight, Vector3.down);
            float nearest = float.MaxValue;
            foreach (Collider ground in _ground)
                if (ground.Raycast(down, out RaycastHit hit, GroundProbeHeight * 2f) && hit.distance < nearest)
                    nearest = hit.distance;
            return nearest < float.MaxValue ? down.GetPoint(nearest) : position;
        }

        /// <summary>Grados por segundo con el manubrio a tope: crece al arrancar y se abre a alta velocidad.</summary>
        private float TurnRate()
        {
            float rate = Mode.TurnDegreesPerSecond * Mathf.Min(1f, Speed / FullTurnSpeed);
            return Speed > FullTurnSpeed ? Mathf.Min(rate, Mode.LateralAcceleration / Speed * Mathf.Rad2Deg) : rate;
        }
    }
}
