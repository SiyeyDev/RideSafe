using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>Small, allocation-free math helpers shared by the traffic modules.</summary>
    public static class TrafficMath
    {
        public const float KmhToMs = 1f / 3.6f;
        public const float MsToKmh = 3.6f;

        /// <summary>
        /// True if the movement prev→curr crosses the stop line segment A–B (on the XZ plane)
        /// while moving in the lane direction (dot of movement and lane direction above <paramref name="minDot"/>).
        /// </summary>
        public static bool CrossesStopLine(Vector3 prev, Vector3 curr, Vector3 lineA, Vector3 lineB, Vector3 laneDir, float minDot = 0.5f)
        {
            Vector3 move = curr - prev;
            move.y = 0f;
            float moveLen = move.magnitude;
            if (moveLen < 1e-5f) return false;

            Vector3 dir = laneDir;
            dir.y = 0f;
            if (dir.sqrMagnitude < 1e-8f) return false;
            dir.Normalize();
            if (Vector3.Dot(move / moveLen, dir) < minDot) return false;

            // Half-open crossing: strictly before the line → on/after it. A step that lands exactly on the line
            // counts once (the next step starts "on" the line, which is not "before").
            Vector3 lineMid = (lineA + lineB) * 0.5f;
            float sPrev = Vector3.Dot(Flat(prev - lineMid), dir);
            float sCurr = Vector3.Dot(Flat(curr - lineMid), dir);
            if (!(sPrev < 0f && sCurr >= 0f)) return false;

            // Lateral check: the crossing point must lie within the line segment.
            float t = sPrev / (sPrev - sCurr);
            Vector3 hit = Vector3.Lerp(prev, curr, t);
            Vector3 along = Flat(lineB - lineA);
            float len = along.magnitude;
            if (len < 1e-5f) return false;
            float u = Vector3.Dot(Flat(hit - lineA), along / len);
            return u >= -1e-4f && u <= len + 1e-4f;
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        /// <summary>Segment–segment intersection on the XZ plane. t and u are the parameters on each segment.</summary>
        public static bool SegmentIntersect2D(Vector3 p0, Vector3 p1, Vector3 q0, Vector3 q1, out float t, out float u)
        {
            t = u = 0f;
            float rx = p1.x - p0.x, rz = p1.z - p0.z;
            float sx = q1.x - q0.x, sz = q1.z - q0.z;
            float denom = rx * sz - rz * sx;
            if (Mathf.Abs(denom) < 1e-9f) return false; // parallel or degenerate

            float qpx = q0.x - p0.x, qpz = q0.z - p0.z;
            t = (qpx * sz - qpz * sx) / denom;
            u = (qpx * rz - qpz * rx) / denom;
            const float eps = 1e-6f;
            return t >= -eps && t <= 1f + eps && u >= -eps && u <= 1f + eps;
        }

        /// <summary>Cubic Bézier point.</summary>
        public static Vector3 Bezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float it = 1f - t;
            return it * it * it * p0 + 3f * it * it * t * p1 + 3f * it * t * t * p2 + t * t * t * p3;
        }

        /// <summary>Signed angle in degrees on the XZ plane from <paramref name="from"/> to <paramref name="to"/> (positive = right turn).</summary>
        public static float SignedAngleXZ(Vector3 from, Vector3 to)
        {
            from.y = 0f;
            to.y = 0f;
            return Vector3.SignedAngle(from, to, Vector3.up);
        }
    }
}
