using UnityEngine;

namespace CachacosInteractive.Traffic.Pedestrians
{
    /// <summary>Gap-acceptance rules for unsignalized crossings.</summary>
    public static class CrossingRules
    {
        /// <param name="distanceToConflict">Distance (m) from the vehicle center to the crossing point along its lane.
        /// Negative = the vehicle center is already past the crossing.</param>
        /// <param name="vehicleSpeed">Vehicle speed (m/s).</param>
        /// <param name="safeTime">Minimum time (s) the vehicle must need to reach the crossing.</param>
        /// <param name="vehicleHalfLength">Half the vehicle length (m).</param>
        public static bool IsGapSafe(float distanceToConflict, float vehicleSpeed, float safeTime, float vehicleHalfLength = 0f)
        {
            if (distanceToConflict + vehicleHalfLength < 0f) return true; // whole vehicle already past
            if (Mathf.Abs(distanceToConflict) <= vehicleHalfLength + 2f) return false; // on/at the crossing
            if (vehicleSpeed < 0.3f) return true; // stopped before the crossing
            return (distanceToConflict - vehicleHalfLength) / vehicleSpeed >= safeTime;
        }
    }
}
