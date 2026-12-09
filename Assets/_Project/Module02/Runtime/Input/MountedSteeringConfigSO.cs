using UnityEngine;

namespace RideSafe.Module02
{
    public enum SteeringMethod
    {
        /// <summary>A: giro de la línea que une los dos mandos.</summary>
        ControllerLine,
        /// <summary>B: giro medio de los dos mandos.</summary>
        MeanOrientation
    }

    /// <summary>Calibración del manubrio. Valores de prototipo: se ajustan en el visor.</summary>
    [CreateAssetMenu(menuName = "RideSafe/Module 02/Mounted Steering")]
    public class MountedSteeringConfigSO : ScriptableObject
    {
        public SteeringMethod Method = SteeringMethod.ControllerLine;
        [Min(0f)] public float DeadZoneDegrees = 2f;
        [Min(1f)] public float MaxAngleDegrees = 35f;
        [Min(0f)] public float SmoothingSeconds = 0.08f;
    }
}
