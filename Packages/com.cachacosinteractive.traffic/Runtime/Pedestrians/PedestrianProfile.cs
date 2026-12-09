using UnityEngine;

namespace CachacosInteractive.Traffic.Pedestrians
{
    /// <summary>Walking style of a pedestrian. Create via Assets/Create/Cachacos Traffic/Pedestrian Profile.</summary>
    [CreateAssetMenu(fileName = "PedestrianProfile", menuName = "Cachacos Traffic/Pedestrian Profile", order = 30)]
    public class PedestrianProfile : ScriptableObject
    {
        [Header("Caminar")]
        [Tooltip("Velocidad mínima al caminar (m/s).")]
        [Range(0.3f, 3f)] public float walkSpeedMin = 1.1f;
        [Tooltip("Velocidad máxima al caminar (m/s).")]
        [Range(0.3f, 3f)] public float walkSpeedMax = 1.5f;
        [Tooltip("Multiplicador de velocidad cuando el semáforo peatonal parpadea.")]
        [Range(1f, 3f)] public float hurryMultiplier = 1.6f;
        [Tooltip("Fracción del medio ancho de la vereda usada como desplazamiento lateral aleatorio.")]
        [Range(0f, 1f)] public float lateralSpread = 0.7f;
        [Tooltip("Distancia mínima con el peatón de adelante (m).")]
        [Range(0.3f, 3f)] public float personalSpace = 0.9f;

        [Header("Pausas")]
        [Tooltip("Probabilidad de detenerse un rato al terminar un tramo.")]
        [Range(0f, 1f)] public float idleChance = 0.15f;
        [Range(0f, 30f)] public float idleMin = 2f;
        [Range(0f, 60f)] public float idleMax = 6f;

        [Header("Cruces")]
        [Tooltip("En cruces sin semáforo: segundos mínimos que debe tardar un auto en llegar para cruzar.")]
        [Range(1f, 15f)] public float safeCrossingTime = 6f;

        [Header("Atropello")]
        [Tooltip("Velocidad relativa mínima (km/h) para que un golpe lo derribe.")]
        [Range(1f, 40f)] public float hitSpeedKmh = 5f;
        [Tooltip("Segundos en el suelo antes de desaparecer (cuando nadie lo ve).")]
        [Range(1f, 120f)] public float despawnAfterFall = 20f;

        public static PedestrianProfile CreateDefault()
        {
            var p = CreateInstance<PedestrianProfile>();
            p.name = "DefaultPedestrianProfile";
            p.hideFlags = HideFlags.DontSave;
            return p;
        }
    }
}
