using UnityEngine;

namespace RideSafe.Module02
{
    /// <summary>Cómo se siente la conducción. El tope es por confort, no el límite legal. Valores de prototipo.</summary>
    [CreateAssetMenu(menuName = "RideSafe/Module 02/Ride Mode")]
    public class RideModeSO : ScriptableObject
    {
        public string DisplayName = "Normal";
        [Min(1f)] public float MaxSpeedKmh = 30f;
        [Min(0.1f)] public float Acceleration = 1.5f;
        [Tooltip("Grados por segundo con el manubrio a tope.")]
        [Min(1f)] public float TurnDegreesPerSecond = 45f;
        [Tooltip("Límite de aceleración lateral en m/s²: abre las curvas a alta velocidad.")]
        [Min(0.1f)] public float LateralAcceleration = 3f;
        [Tooltip("Segundos que tarda la bici en seguir al manubrio. 0 = inmediato.")]
        [Min(0f)] public float SteeringSmoothing;
        [Tooltip("Oscuridad de los bordes de la vista al girar o cambiar de velocidad. 0 = sin viñeta.")]
        [Range(0f, 1f)] public float Vignette;
    }
}
