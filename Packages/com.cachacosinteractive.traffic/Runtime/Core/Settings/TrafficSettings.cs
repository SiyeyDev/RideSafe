using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>
    /// Global tuning shared by all traffic agents. Create via Assets/Create/Cachacos Traffic/Traffic Settings and assign
    /// it to a TrafficNetwork; otherwise defaults are used.
    /// </summary>
    [CreateAssetMenu(fileName = "TrafficSettings", menuName = "Cachacos Traffic/Traffic Settings", order = 0)]
    public class TrafficSettings : ScriptableObject
    {
        [Header("Física")]
        [Tooltip("Capas que los autos IA detectan como obstáculo delante (jugador, peatones, otros autos, objetos). Excluye el suelo si está en su propia capa.")]
        public LayerMask vehicleObstacleMask = ~0;

        [Header("Nivel de detalle (rendimiento)")]
        [Tooltip("Más allá de esta distancia al observador los autos perciben (sensor frontal) cada 'farUpdateDivisor' ticks.")]
        [Min(10f)] public float lodFarDistance = 180f;

        [Tooltip("Divisor de frecuencia de percepción para agentes lejanos.")]
        [Range(1, 10)] public int farUpdateDivisor = 4;

        static TrafficSettings s_Active;
        static TrafficSettings s_Default;

        /// <summary>Settings in use. Never null (falls back to an in-memory default).</summary>
        public static TrafficSettings Active
        {
            get
            {
                if (s_Active != null) return s_Active;
                if (s_Default == null)
                {
                    s_Default = CreateInstance<TrafficSettings>();
                    s_Default.name = "DefaultTrafficSettings";
                    s_Default.hideFlags = HideFlags.DontSave;
                }
                return s_Default;
            }
            set => s_Active = value;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => s_Active = null;
    }
}
