using UnityEngine;

namespace CachacosInteractive.Traffic.Vehicles
{
    /// <summary>Driving style of an AI vehicle. Create via Assets/Create/Cachacos Traffic/Vehicle Profile.</summary>
    [CreateAssetMenu(fileName = "VehicleProfile", menuName = "Cachacos Traffic/Vehicle Profile", order = 20)]
    public class VehicleProfile : ScriptableObject
    {
        [Header("Velocidad")]
        [Tooltip("Multiplicador del límite de velocidad del carril (1 = respeta el límite).")]
        [Range(0.3f, 1.5f)] public float speedFactor = 1f;

        [Tooltip("Variación aleatoria por vehículo (± fracción) para que no todos vayan igual.")]
        [Range(0f, 0.3f)] public float speedVariation = 0.1f;

        [Header("Modelo de seguimiento (IDM)")]
        [Tooltip("Aceleración máxima en m/s².")]
        [Range(0.5f, 6f)] public float acceleration = 2f;

        [Tooltip("Frenado cómodo en m/s².")]
        [Range(1f, 6f)] public float comfortableDecel = 3f;

        [Tooltip("Frenado máximo de emergencia en m/s².")]
        [Range(4f, 12f)] public float maxDecel = 9f;

        [Tooltip("Distancia mínima detenido detrás de otro vehículo (m).")]
        [Range(0.5f, 6f)] public float minGap = 2.5f;

        [Tooltip("Separación temporal deseada con el vehículo de adelante (s).")]
        [Range(0.5f, 3f)] public float timeHeadway = 1.2f;

        [Header("Intersecciones y semáforos")]
        [Tooltip("Distancia a la línea de detención desde la que se pide paso a la intersección (m).")]
        [Range(5f, 60f)] public float reserveDistance = 20f;

        [Tooltip("Metros antes de la línea de detención en los que se detiene.")]
        [Range(0f, 4f)] public float stopLineMargin = 1f;

        [Header("Choques y atascos")]
        [Tooltip("Velocidad relativa mínima (km/h) de un golpe para que el auto pase a física real.")]
        [Range(1f, 60f)] public float crashSpeedKmh = 8f;

        [Tooltip("Segundos tras un choque antes de desaparecer (cuando nadie lo ve).")]
        [Range(1f, 120f)] public float despawnAfterCrash = 20f;

        [Tooltip("Segundos detenido (no en semáforo) antes de desaparecer cuando nadie lo ve.")]
        [Range(5f, 300f)] public float stuckTimeout = 30f;

        public static VehicleProfile CreateDefault()
        {
            var p = CreateInstance<VehicleProfile>();
            p.name = "DefaultVehicleProfile";
            p.hideFlags = HideFlags.DontSave;
            return p;
        }
    }
}
