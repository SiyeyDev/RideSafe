using UnityEngine;

namespace RideSafe.Module02
{
    /// <summary>Muestra completa de la entrada en un instante.</summary>
    [System.Serializable]
    public struct RideInputState
    {
        public float Steering;
        public float Throttle;
        public float FrontBrake;
        public float RearBrake;
        public bool ActivationPressed;
        public bool PausePressed;
        public bool RecenterPressed;
        public bool LeftTracked;
        public bool RightTracked;
        public bool MappingValid;

        public bool BothTracked => LeftTracked && RightTracked;

        /// <summary>Misma muestra con los ejes dentro de rango. Un valor no numérico cuenta como 0.</summary>
        public RideInputState Sanitized()
        {
            RideInputState state = this;
            state.Steering = Clamp(Steering, -1f);
            state.Throttle = Clamp(Throttle, 0f);
            state.FrontBrake = Clamp(FrontBrake, 0f);
            state.RearBrake = Clamp(RearBrake, 0f);
            return state;
        }

        private static float Clamp(float value, float min) => float.IsNaN(value) ? 0f : Mathf.Clamp(value, min, 1f);
    }
}
