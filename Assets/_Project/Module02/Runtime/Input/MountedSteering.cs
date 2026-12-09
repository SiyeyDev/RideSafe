using UnityEngine;

namespace RideSafe.Module02
{
    /// <summary>
    /// Convierte los dos mandos montados en giro de -1 (izquierda) a 1 (derecha), respecto a un neutral
    /// calibrado. Las poses van en el espacio de tracking: ni la cabeza ni el avance del rig influyen.
    /// </summary>
    public class MountedSteering
    {
        private readonly SteeringMethod _method;
        private readonly MountedSteeringConfigSO _config;
        private Pose _neutralLeft;
        private Pose _neutralRight;

        public MountedSteering(SteeringMethod method, MountedSteeringConfigSO config)
        {
            _method = method;
            _config = config;
        }

        public bool IsCalibrated { get; private set; }
        public float Value { get; private set; }

        /// <summary>Toma la posición actual del manubrio como recto.</summary>
        public void Calibrate(Pose left, Pose right)
        {
            _neutralLeft = left;
            _neutralRight = right;
            Value = 0f;
            IsCalibrated = true;
        }

        /// <summary>Sin calibrar, sin tracking o con poses inválidas conserva el último valor.</summary>
        public float Tick(Pose left, Pose right, bool tracked, float deltaTime)
        {
            if (!IsCalibrated || !tracked)
                return Value;

            float angle = _method == SteeringMethod.ControllerLine ? LineAngle(left, right) : MeanAngle(left, right);
            if (float.IsNaN(angle))
                return Value;

            // Exponencial con el paso real: igual respuesta a 72, 90 o 120 Hz.
            float blend = _config.SmoothingSeconds > 0f ? 1f - Mathf.Exp(-deltaTime / _config.SmoothingSeconds) : 1f;
            Value = Mathf.Lerp(Value, Normalize(angle), blend);
            return Value;
        }

        private float Normalize(float angle) =>
            Mathf.Sign(angle) * Mathf.InverseLerp(_config.DeadZoneDegrees, _config.MaxAngleDegrees, Mathf.Abs(angle));

        private float LineAngle(Pose left, Pose right) =>
            Mathf.DeltaAngle(Heading(_neutralRight.position - _neutralLeft.position), Heading(right.position - left.position));

        private static float Heading(Vector3 line) => Mathf.Atan2(line.x, line.z) * Mathf.Rad2Deg;

        private float MeanAngle(Pose left, Pose right) =>
            (YawFrom(_neutralLeft.rotation, left.rotation) + YawFrom(_neutralRight.rotation, right.rotation)) * 0.5f;

        /// <summary>Parte del giro alrededor de la vertical, sin la inclinación del soporte.</summary>
        private static float YawFrom(Quaternion neutral, Quaternion current)
        {
            Quaternion delta = current * Quaternion.Inverse(neutral);
            return Mathf.DeltaAngle(0f, 2f * Mathf.Atan2(delta.y, delta.w) * Mathf.Rad2Deg);
        }
    }
}
