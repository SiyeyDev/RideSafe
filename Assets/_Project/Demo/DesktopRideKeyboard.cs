using RideSafe.Module02;
using RideSafe.Module02.AutoHand;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

namespace RideSafe.Demo
{
    /// <summary>
    /// Conduce con teclado cuando no hay visor: W acelera, S freno delantero, Espacio freno trasero,
    /// A y D giran, T simula perder el tracking, N pasa al siguiente punto del recorrido,
    /// C cambia el modo antes de empezar.
    /// </summary>
    public class DesktopRideKeyboard : MonoBehaviour
    {
        private const float EyeHeight = 1.6f;
        // Para que el manubrio se vea en pantalla sin mover la cabeza.
        private const float LookDown = 22f;
        private const float FieldOfView = 75f;

        [SerializeField] private DesktopRideInput _input;
        [SerializeField] private Transform _head;
        [Tooltip("Opcional: solo en M02_Core.")]
        [SerializeField] private RideStartPoints _points;
        [SerializeField] private RideRigSpike _ride;

        private void Start()
        {
            if (XRSettings.isDeviceActive)
                return;
            _head.SetLocalPositionAndRotation(Vector3.up * EyeHeight, Quaternion.Euler(LookDown, 0f, 0f));
            _head.GetComponent<Camera>().fieldOfView = FieldOfView;
        }

        private void Update()
        {
            Keyboard keys = Keyboard.current;
            _input.enabled = !XRSettings.isDeviceActive;
            if (!_input.enabled || keys == null)
                return;

            if (_points != null && keys.nKey.wasPressedThisFrame)
                _points.Next();
            if (keys.cKey.wasPressedThisFrame)
                _ride.NextMode();

            bool tracked = !keys.tKey.isPressed;
            _input.Values = new RideInputState
            {
                Steering = (keys.dKey.isPressed ? 1f : 0f) - (keys.aKey.isPressed ? 1f : 0f),
                Throttle = keys.wKey.isPressed ? 1f : 0f,
                FrontBrake = keys.sKey.isPressed ? 1f : 0f,
                RearBrake = keys.spaceKey.isPressed ? 1f : 0f,
                LeftTracked = tracked,
                RightTracked = tracked,
                MappingValid = true
            };
        }
    }
}
