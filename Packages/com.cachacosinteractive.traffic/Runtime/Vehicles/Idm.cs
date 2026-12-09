using UnityEngine;

namespace CachacosInteractive.Traffic.Vehicles
{
    /// <summary>
    /// Intelligent Driver Model (Treiber et al.). Produces smooth, collision-free car-following accelerations.
    /// </summary>
    public static class Idm
    {
        /// <param name="v">Own speed (m/s).</param>
        /// <param name="v0">Desired speed (m/s).</param>
        /// <param name="gap">Bumper-to-bumper gap to the leader (m). Infinity = free road.</param>
        /// <param name="leaderSpeed">Leader speed (m/s).</param>
        /// <param name="a">Max acceleration (m/s²).</param>
        /// <param name="b">Comfortable deceleration (m/s², positive).</param>
        /// <param name="s0">Minimum standstill gap (m).</param>
        /// <param name="timeHeadway">Desired time headway (s).</param>
        public static float Acceleration(float v, float v0, float gap, float leaderSpeed,
            float a, float b, float s0, float timeHeadway, float delta = 4f)
        {
            v = Mathf.Max(0f, v);
            a = Mathf.Max(0.01f, a);
            b = Mathf.Max(0.01f, b);
            if (v0 <= 0.01f) return v > 0f ? -b : 0f;

            float free = 1f - Mathf.Pow(v / v0, delta);
            if (float.IsPositiveInfinity(gap)) return a * free;

            float dv = v - leaderSpeed;
            float sStar = s0 + Mathf.Max(0f, v * timeHeadway + v * dv / (2f * Mathf.Sqrt(a * b)));
            float s = Mathf.Max(gap, 0.1f);
            float ratio = sStar / s;
            return a * (free - ratio * ratio);
        }

        /// <summary>Distance needed to stop from speed v with deceleration b.</summary>
        public static float StoppingDistance(float v, float b) => v * v / (2f * Mathf.Max(0.01f, b));
    }
}
