using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>
    /// One directed lane: an ordered list of points (local space) that vehicles follow from first to last point.
    /// Lanes connect to <see cref="next"/> lanes. Intersection turning paths are lanes flagged as connectors.
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Traffic Lane")]
    [DisallowMultipleComponent]
    public class TrafficLane : MonoBehaviour, IEditablePolyline
    {
        [Tooltip("Puntos del carril en espacio local, en el sentido de circulación.")]
        [SerializeField] List<Vector3> points = new List<Vector3> { Vector3.zero, new Vector3(0f, 0f, 20f) };

        [Tooltip("Velocidad máxima en km/h.")]
        [Range(5f, 130f)] public float speedLimitKmh = 50f;

        [Tooltip("Prioridad en intersecciones sin semáforo (mayor = calle principal).")]
        public int priority;

        [Tooltip("Marcado automáticamente para los tramos de giro dentro de una intersección.")]
        public bool isConnector;

        [Tooltip("Peso relativo al elegir este carril como siguiente (0 = nunca, salvo que sea la única opción).")]
        [Min(0f)] public float routeWeight = 1f;

        [Tooltip("Carriles a los que se puede continuar al llegar al final.")]
        public List<TrafficLane> next = new List<TrafficLane>();

        [Tooltip("Línea de detención al final del carril (semáforo / intersección).")]
        public StopLine stopLine = new StopLine();

        static readonly List<TrafficLane> s_All = new List<TrafficLane>();

        /// <summary>All enabled lanes (runtime registry, filled in OnEnable). Check <c>stopLine.enabled</c> to find stop lines.</summary>
        public static IReadOnlyList<TrafficLane> All => s_All;

        /// <summary>Incremented whenever lanes are enabled/disabled or <see cref="MarkTopologyChanged"/> is called.</summary>
        public static int TopologyVersion { get; private set; }

        /// <summary>Call after changing <see cref="next"/> links at runtime so dependents (crosswalks) refresh caches.</summary>
        public static void MarkTopologyChanged() => TopologyVersion++;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            s_All.Clear();
            TopologyVersion = 0;
        }

        Polyline _path;
        readonly List<ILaneOccupant> _occupants = new List<ILaneOccupant>();
        readonly List<ILaneBlocker> _blockers = new List<ILaneBlocker>();

        public List<Vector3> EditablePoints => points;
        public Transform Transform => transform;
        public IReadOnlyList<ILaneOccupant> Occupants => _occupants;
        public IReadOnlyList<ILaneBlocker> Blockers => _blockers;

        /// <summary>World-space path (cached; call <see cref="RebuildPath"/> after moving the lane).</summary>
        public Polyline Path => _path ??= BuildPath();

        public float Length => Path.Length;
        public float SpeedLimitMs => speedLimitKmh * TrafficMath.KmhToMs;

        public void SetPoints(IEnumerable<Vector3> localPoints)
        {
            points = new List<Vector3>(localPoints);
            NotifyPointsChanged();
        }

        /// <summary>Sets points from world-space positions.</summary>
        public void SetWorldPoints(IEnumerable<Vector3> worldPoints)
        {
            points = new List<Vector3>();
            foreach (var p in worldPoints) points.Add(transform.InverseTransformPoint(p));
            NotifyPointsChanged();
        }

        public void NotifyPointsChanged() => _path = null;

        public void RebuildPath() => _path = BuildPath();

        Polyline BuildPath()
        {
            var world = new Vector3[points.Count];
            for (int i = 0; i < points.Count; i++) world[i] = transform.TransformPoint(points[i]);
            return new Polyline(world);
        }

        /// <summary>World-space stop line segment at the end of the lane.</summary>
        public void GetStopLineSegment(out Vector3 a, out Vector3 b)
        {
            Path.Sample(Path.Length, out var end, out var tan);
            Vector3 right = Vector3.Cross(Vector3.up, tan).normalized;
            float half = stopLine.width * 0.5f;
            a = end - right * half;
            b = end + right * half;
        }

        // ---------------- Occupants (vehicles) ----------------

        public void Register(ILaneOccupant occupant)
        {
            if (occupant != null && !_occupants.Contains(occupant)) _occupants.Add(occupant);
        }

        public void Unregister(ILaneOccupant occupant) => _occupants.Remove(occupant);

        /// <summary>Closest occupant strictly ahead of <paramref name="fromDistance"/> (excluding <paramref name="self"/>).</summary>
        public bool FindLeader(float fromDistance, ILaneOccupant self, out ILaneOccupant leader, out float leaderDistance)
        {
            leader = null;
            leaderDistance = float.PositiveInfinity;
            for (int i = _occupants.Count - 1; i >= 0; i--)
            {
                var o = _occupants[i];
                if (o == null || (o is Object uo && uo == null)) { _occupants.RemoveAt(i); continue; }
                if (ReferenceEquals(o, self)) continue;
                float d = o.DistanceOnLane;
                if (d < fromDistance || d >= leaderDistance) continue;
                if (Mathf.Approximately(d, fromDistance) && self != null && o.GetHashCode() < self.GetHashCode()) continue;
                leader = o;
                leaderDistance = d;
            }
            return leader != null;
        }

        /// <summary>Closest occupant at or before <paramref name="beforeDistance"/> (used for gap acceptance).</summary>
        public bool FindFollower(float beforeDistance, out ILaneOccupant follower, out float followerDistance)
        {
            follower = null;
            followerDistance = float.NegativeInfinity;
            for (int i = 0; i < _occupants.Count; i++)
            {
                var o = _occupants[i];
                if (o == null || (o is Object uo && uo == null)) continue;
                float d = o.DistanceOnLane;
                if (d > beforeDistance || d <= followerDistance) continue;
                follower = o;
                followerDistance = d;
            }
            return follower != null;
        }

        /// <summary>True when no occupant body overlaps the range [from, to] along the lane.</summary>
        public bool IsSpaceFree(float from, float to)
        {
            for (int i = 0; i < _occupants.Count; i++)
            {
                var o = _occupants[i];
                if (o == null || (o is Object uo && uo == null)) continue;
                float half = o.Length * 0.5f;
                if (o.DistanceOnLane + half >= from && o.DistanceOnLane - half <= to) return false;
            }
            return true;
        }

        // ---------------- Blockers (crosswalks) ----------------

        public void AddBlocker(ILaneBlocker blocker)
        {
            if (blocker != null && !_blockers.Contains(blocker)) _blockers.Add(blocker);
        }

        public void RemoveBlocker(ILaneBlocker blocker) => _blockers.Remove(blocker);

        /// <summary>Nearest blocker stop distance ahead of <paramref name="fromDistance"/>.</summary>
        public bool TryGetBlockerStop(float fromDistance, out float stopDistance)
        {
            stopDistance = float.PositiveInfinity;
            for (int i = 0; i < _blockers.Count; i++)
            {
                if (!_blockers[i].TryGetStopDistance(this, out float d)) continue;
                if (d >= fromDistance - 0.5f && d < stopDistance) stopDistance = d;
            }
            return !float.IsPositiveInfinity(stopDistance);
        }

        // ---------------- Lifecycle ----------------

        void OnEnable()
        {
            _path = null;
            if (!s_All.Contains(this)) s_All.Add(this);
            TopologyVersion++;
        }

        void OnDisable()
        {
            s_All.Remove(this);
            TopologyVersion++;
        }

        void OnValidate()
        {
            _path = null;
            if (next != null) next.RemoveAll(l => l == this);
        }

        void OnDrawGizmos()
        {
            if (points == null || points.Count < 2) return;
            var path = BuildPath();
            Gizmos.color = isConnector ? new Color(0.2f, 0.9f, 1f, 0.8f) : new Color(1f, 0.85f, 0.1f, 0.9f);
            for (int i = 0; i < path.Count - 1; i++) Gizmos.DrawLine(path[i], path[i + 1]);

            // Direction arrows every 6 m.
            for (float d = 3f; d < path.Length; d += 6f)
            {
                path.Sample(d, out var p, out var t);
                Vector3 right = Vector3.Cross(Vector3.up, t).normalized;
                Gizmos.DrawLine(p, p - t * 1.2f + right * 0.6f);
                Gizmos.DrawLine(p, p - t * 1.2f - right * 0.6f);
            }

            if (stopLine != null && stopLine.enabled)
            {
                path.Sample(path.Length, out var end, out var tan);
                Vector3 right = Vector3.Cross(Vector3.up, tan).normalized * (stopLine.width * 0.5f);
                var s = Application.isPlaying ? stopLine.State : SignalState.Red;
                Gizmos.color = s == SignalState.Green ? Color.green : s == SignalState.Yellow ? Color.yellow : Color.red;
                Gizmos.DrawLine(end - right, end + right);
            }
        }
    }
}
