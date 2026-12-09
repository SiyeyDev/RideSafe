using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>
    /// Computes which intersection connectors conflict with each other.
    /// Two connectors conflict when their paths cross, or when they merge into the same end point.
    /// Connectors that only share their start point (diverging from the same lane) do not conflict.
    /// </summary>
    public static class ConflictSolver
    {
        public static List<Vector2Int> Compute(IReadOnlyList<Polyline> paths, float sharedEndpointTolerance = 0.75f)
        {
            var result = new List<Vector2Int>();
            if (paths == null) return result;
            float tol2 = sharedEndpointTolerance * sharedEndpointTolerance;

            for (int i = 0; i < paths.Count; i++)
            {
                var a = paths[i];
                if (a == null || a.Count < 2) continue;
                for (int j = i + 1; j < paths.Count; j++)
                {
                    var b = paths[j];
                    if (b == null || b.Count < 2) continue;

                    bool sharedStart = (a.Start - b.Start).sqrMagnitude <= tol2;
                    bool sharedEnd = (a.End - b.End).sqrMagnitude <= tol2;

                    if (sharedEnd && !sharedStart)
                    {
                        result.Add(new Vector2Int(i, j));
                        continue;
                    }
                    if (sharedStart && sharedEnd) continue; // duplicate paths

                    if (a.Intersects2D(b, out float da, out float db))
                    {
                        // Ignore the intersection caused by a common origin.
                        if (sharedStart && da <= sharedEndpointTolerance * 2f && db <= sharedEndpointTolerance * 2f)
                        {
                            if (!IntersectsBeyond(a, b, sharedEndpointTolerance * 2f)) continue;
                        }
                        result.Add(new Vector2Int(i, j));
                    }
                }
            }
            return result;
        }

        static bool IntersectsBeyond(Polyline a, Polyline b, float skip)
        {
            for (int i = 0; i < a.Count - 1; i++)
            {
                for (int j = 0; j < b.Count - 1; j++)
                {
                    if (!TrafficMath.SegmentIntersect2D(a[i], a[i + 1], b[j], b[j + 1], out float t, out _)) continue;
                    Vector3 p = Vector3.Lerp(a[i], a[i + 1], t);
                    if ((p - a.Start).magnitude > skip) return true;
                }
            }
            return false;
        }
    }
}
