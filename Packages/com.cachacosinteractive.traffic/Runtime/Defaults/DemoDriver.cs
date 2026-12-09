using UnityEngine;
#if CACHACOS_INPUTSYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace CachacosInteractive.Traffic.Defaults
{
    /// <summary>
    /// Minimal arcade vehicle for the demo (WASD / arrows, Space = brake). Dynamic rigidbody, so it collides with traffic.
    /// It only exists to test the package; in your project the DriverMonitor goes on your own vehicle.
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Defaults/Demo Driver")]
    [RequireComponent(typeof(Rigidbody))]
    public class DemoDriver : MonoBehaviour
    {
        [Range(5f, 120f)] public float maxSpeedKmh = 60f;
        [Range(1f, 15f)] public float acceleration = 5f;
        [Range(1f, 20f)] public float brakeDecel = 10f;
        [Range(10f, 180f)] public float turnRate = 70f;

        Rigidbody _rb;
        float _speed;
        bool _warned;

        void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.mass = 1200f;
            _rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        }

        void FixedUpdate()
        {
            ReadInput(out float throttle, out float steer, out bool brake);
            float dt = Time.fixedDeltaTime;
            float max = maxSpeedKmh * TrafficMath.KmhToMs;

            // Keep the speed coherent with the real body after collisions.
            float actual = Vector3.Dot(Compat.GetVelocity(_rb), transform.forward);
            _speed = Mathf.Lerp(_speed, actual, 0.2f);

            if (brake) _speed = Mathf.MoveTowards(_speed, 0f, brakeDecel * dt);
            else if (Mathf.Abs(throttle) > 0.01f) _speed = Mathf.Clamp(_speed + throttle * acceleration * dt, -max * 0.3f, max);
            else _speed = Mathf.MoveTowards(_speed, 0f, 1.5f * dt);

            float yaw = steer * turnRate * dt * Mathf.Clamp(_speed / 5f, -1f, 1f);
            _rb.MoveRotation(_rb.rotation * Quaternion.Euler(0f, yaw, 0f));
            var v = Compat.GetVelocity(_rb);
            Compat.SetVelocity(_rb, transform.forward * _speed + Vector3.up * v.y);
        }

        void ReadInput(out float throttle, out float steer, out bool brake)
        {
            throttle = steer = 0f;
            brake = false;
#if CACHACOS_INPUTSYSTEM && ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            if (k != null)
            {
                throttle = (k.wKey.isPressed || k.upArrowKey.isPressed ? 1f : 0f) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1f : 0f);
                steer = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1f : 0f) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1f : 0f);
                brake = k.spaceKey.isPressed;
                return;
            }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            throttle = Input.GetAxisRaw("Vertical");
            steer = Input.GetAxisRaw("Horizontal");
            brake = Input.GetKey(KeyCode.Space);
#else
            if (!_warned)
            {
                _warned = true;
                Debug.LogWarning("[Cachacos Traffic] DemoDriver: no keyboard input backend available.", this);
            }
#endif
        }

        public float SpeedKmh => _speed * TrafficMath.MsToKmh;
    }
}
