using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>
    /// Immutable world-space polyline with cumulative lengths. Used by lanes, walk paths and connectors.
    /// Distances are measured along the line starting at point 0.
    /// </summary>
    public sealed class Polyline
    {
        readonly Vector3[] _points;
        readonly float[] _cumulative;

        public Polyline(IReadOnlyList<Vector3> worldPoints)
        {
            int n = worldPoints == null ? 0 : worldPoints.Count;
            _points = new Vector3[n];
            _cumulative = new float[n];
            for (int i = 0; i < n; i++)
            {
                _points[i] = worldPoints[i];
                _cumulative[i] = i == 0 ? 0f : _cumulative[i - 1] + Vector3.Distance(_points[i - 1], _points[i]);
            }
            Length = n > 0 ? _cumulative[n - 1] : 0f;
        }

        public int Count => _points.Length;
        public float Length { get; }
        public Vector3 this[int index] => _points[index];
        public Vector3 Start => _points.Length > 0 ? _points[0] : Vector3.zero;
        public Vector3 End => _points.Length > 0 ? _points[_points.Length - 1] : Vector3.zero;

        /// <summary>Tangent (unit) at the start of the polyline.</summary>
        public Vector3 StartTangent { get { Sample(0f, out _, out var t); return t; } }

        /// <summary>Tangent (unit) at the end of the polyline.</summary>
        public Vector3 EndTangent { get { Sample(Length, out _, out var t); return t; } }

        /// <summary>Position and unit tangent at a distance along the line. Distance is clamped to [0, Length].</summary>
        public void Sample(float distance, out Vector3 position, out Vector3 tangent)
        {
            int n = _points.Length;
            if (n == 0) { position = Vector3.zero; tangent = Vector3.forward; return; }
            if (n == 1 || Length <= 1e-6f) { position = _points[0]; tangent = Vector3.forward; return; }

            distance = Mathf.Clamp(distance, 0f, Length);
            int seg = FindSegment(distance);
            float segLen = _cumulative[seg + 1] - _cumulative[seg];
            float t = segLen > 1e-6f ? (distance - _cumulative[seg]) / segLen : 0f;
            position = Vector3.LerpUnclamped(_points[seg], _points[seg + 1], t);
            Vector3 d = _points[seg + 1] - _points[seg];
            tangent = d.sqrMagnitude > 1e-12f ? d.normalized : Vector3.forward;
        }

        /// <summary>Distance along the line of the closest point to <paramref name="point"/>.</summary>
        public float ClosestDistance(Vector3 point, out float sqrDistance)
        {
            int n = _points.Length;
            sqrDistance = float.PositiveInfinity;
            if (n == 0) return 0f;
            if (n == 1) { sqrDistance = (point - _points[0]).sqrMagnitude; return 0f; }

            float best = 0f;
            for (int i = 0; i < n - 1; i++)
            {
                Vector3 a = _points[i];
                Vector3 ab = _points[i + 1] - a;
                float len2 = ab.sqrMagnitude;
                float t = len2 > 1e-12f ? Mathf.Clamp01(Vector3.Dot(point - a, ab) / len2) : 0f;
                Vector3 c = a + ab * t;
                float d2 = (point - c).sqrMagnitude;
                if (d2 < sqrDistance)
                {
                    sqrDistance = d2;
                    best = _cumulative[i] + Mathf.Sqrt(len2) * t;
                }
            }
            return best;
        }

        /// <summary>
        /// First intersection (along this line) with another polyline, projected onto the XZ plane.
        /// </summary>
        public bool Intersects2D(Polyline other, out float distanceOnThis, out float distanceOnOther)
        {
            distanceOnThis = 0f;
            distanceOnOther = 0f;
            if (other == null || Count < 2 || other.Count < 2) return false;

            bool found = false;
            float bestThis = float.PositiveInfinity;
            for (int i = 0; i < Count - 1; i++)
            {
                for (int j = 0; j < other.Count - 1; j++)
                {
                    if (!TrafficMath.SegmentIntersect2D(_points[i], _points[i + 1], other._points[j], other._points[j + 1],
                            out float t, out float u))
                        continue;

                    float dThis = _cumulative[i] + (_cumulative[i + 1] - _cumulative[i]) * t;
                    if (dThis < bestThis)
                    {
                        bestThis = dThis;
                        distanceOnThis = dThis;
                        distanceOnOther = other._cumulative[j] + (other._cumulative[j + 1] - other._cumulative[j]) * u;
                        found = true;
                    }
                }
            }
            return found;
        }

        int FindSegment(float distance)
        {
            int lo = 0, hi = _cumulative.Length - 2;
            while (lo < hi)
            {
                int mid = (lo + hi + 1) >> 1;
                if (_cumulative[mid] <= distance) lo = mid; else hi = mid - 1;
            }
            return lo;
        }
    }
}
