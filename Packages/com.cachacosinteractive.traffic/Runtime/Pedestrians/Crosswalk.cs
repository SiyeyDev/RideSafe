using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic.Pedestrians
{
    /// <summary>
    /// Turns a <see cref="WalkPath"/> into a street crossing. Pedestrians wait at its ends until the pedestrian signal
    /// shows Walk (or, without signal, until approaching vehicles leave a safe gap). While anyone is crossing, vehicles on
    /// <see cref="crossedLanes"/> stop before it. The driver monitor uses it to detect failure to yield.
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Crosswalk")]
    [RequireComponent(typeof(WalkPath))]
    [DisallowMultipleComponent]
    public class Crosswalk : MonoBehaviour, ILaneBlocker
    {
        [Tooltip("Semáforo peatonal (opcional). Sin semáforo los peatones cruzan cuando hay un hueco seguro.")]
        public SignalController signal;

        [Tooltip("Grupo peatonal del plan del semáforo (en el plan por defecto: 2 = paralelo al grupo 0, 3 = paralelo al grupo 1).")]
        [Min(0)] public int pedestrianGroup = 2;

        [Tooltip("Carriles vehiculares que atraviesa este cruce (los autos de estos carriles ceden el paso).")]
        public List<TrafficLane> crossedLanes = new List<TrafficLane>();

        [Tooltip("Metros antes del cruce en que se detienen los autos.")]
        [Min(0f)] public float vehicleStopOffset = 1.5f;

        static readonly List<Crosswalk> s_All = new List<Crosswalk>();
        public static IReadOnlyList<Crosswalk> All => s_All;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => s_All.Clear();

        WalkPath _walk;
        readonly Dictionary<TrafficLane, float> _crossDistance = new Dictionary<TrafficLane, float>();
        readonly Dictionary<TrafficLane, List<TrafficLane>> _predecessors = new Dictionary<TrafficLane, List<TrafficLane>>();
        readonly List<Pedestrian> _crossing = new List<Pedestrian>();
        int _predecessorsVersion = -1;

        public WalkPath Walk => _walk != null ? _walk : (_walk = GetComponent<WalkPath>());

        /// <summary>Pedestrians currently on the crossing.</summary>
        public int CrossingCount
        {
            get
            {
                for (int i = _crossing.Count - 1; i >= 0; i--)
                    if (_crossing[i] == null || !_crossing[i].isActiveAndEnabled || _crossing[i].State != PedestrianState.Crossing)
                        _crossing.RemoveAt(i);
                return _crossing.Count;
            }
        }

        public SignalState PedestrianSignalState => signal != null ? signal.GetState(pedestrianGroup) : SignalState.PedWalk;

        void OnEnable()
        {
            if (!s_All.Contains(this)) s_All.Add(this);
            RefreshLanes();
        }

        void OnDisable()
        {
            s_All.Remove(this);
            foreach (var lane in crossedLanes) if (lane != null) lane.RemoveBlocker(this);
            _crossing.Clear();
        }

        /// <summary>Fills <see cref="crossedLanes"/> with every lane whose path intersects this crossing.</summary>
        public int AutoDetectLanes(IEnumerable<TrafficLane> candidates)
        {
            crossedLanes.Clear();
            Walk.NotifyPointsChanged();
            foreach (var lane in candidates)
            {
                if (lane == null) continue;
                lane.RebuildPath();
                if (lane.Path.Intersects2D(Walk.Path, out _, out _)) crossedLanes.Add(lane);
            }
            if (isActiveAndEnabled) RefreshLanes();
            return crossedLanes.Count;
        }

        /// <summary>Recomputes where each crossed lane intersects this crossing. Call after editing lanes at runtime.</summary>
        public void RefreshLanes()
        {
            foreach (var kv in _crossDistance) if (kv.Key != null) kv.Key.RemoveBlocker(this);
            _crossDistance.Clear();
            _predecessors.Clear();
            Walk.NotifyPointsChanged();
            foreach (var lane in crossedLanes)
            {
                if (lane == null) continue;
                lane.RebuildPath();
                if (!lane.Path.Intersects2D(Walk.Path, out float d, out _))
                {
                    Debug.LogWarning($"[Cachacos Traffic] Crosswalk '{name}' does not intersect lane '{lane.name}'.", this);
                    continue;
                }
                _crossDistance[lane] = d;
                lane.AddBlocker(this);
            }
            _predecessorsVersion = -1;
        }

        /// <summary>Lanes feeding each crossed lane; rebuilt lazily when the lane topology changes (load order safe).</summary>
        void EnsurePredecessors()
        {
            if (_predecessorsVersion == TrafficLane.TopologyVersion) return;
            _predecessorsVersion = TrafficLane.TopologyVersion;
            _predecessors.Clear();
            foreach (var lane in _crossDistance.Keys)
            {
                if (lane == null) continue;
                var preds = new List<TrafficLane>();
                foreach (var other in TrafficLane.All)
                    if (other != null && other != lane && other.next.Contains(lane)) preds.Add(other);
                _predecessors[lane] = preds;
            }
        }

        public bool TryGetStopDistance(TrafficLane lane, out float stopDistance)
        {
            stopDistance = 0f;
            if (CrossingCount == 0 || !_crossDistance.TryGetValue(lane, out float d)) return false;
            stopDistance = Mathf.Max(0f, d - Walk.width * 0.5f - vehicleStopOffset);
            return true;
        }

        /// <summary>True when a pedestrian may start crossing now. <paramref name="hurry"/> is set during flashing.</summary>
        public bool CanStartCrossing(float safeTime, out bool hurry)
        {
            hurry = false;
            if (signal != null)
            {
                var s = PedestrianSignalState;
                return s == SignalState.PedWalk || s == SignalState.Green;
            }

            EnsurePredecessors();
            foreach (var kv in _crossDistance)
            {
                var lane = kv.Key;
                if (lane == null) continue;
                float d = kv.Value;
                if (!LaneIsSafe(lane, d, safeTime)) return false;
                if (_predecessors.TryGetValue(lane, out var preds))
                    foreach (var pre in preds)
                        if (pre != null && !LaneIsSafe(pre, d + pre.Length, safeTime)) return false;
            }
            return true;
        }

        static bool LaneIsSafe(TrafficLane lane, float crossingDistance, float safeTime)
        {
            var occ = lane.Occupants;
            for (int i = 0; i < occ.Count; i++)
            {
                var o = occ[i];
                if (o == null || (o is Object uo && uo == null)) continue;
                if (!CrossingRules.IsGapSafe(crossingDistance - o.DistanceOnLane, o.Speed, safeTime, o.Length * 0.5f)) return false;
            }
            return true;
        }

        /// <summary>Is the pedestrian signal flashing (pedestrians should hurry)?</summary>
        public bool IsFlashing => signal != null && PedestrianSignalState == SignalState.PedFlashing;

        public void BeginCrossing(Pedestrian p) { if (p != null && !_crossing.Contains(p)) _crossing.Add(p); }

        public void EndCrossing(Pedestrian p) => _crossing.Remove(p);

        /// <summary>True when <paramref name="point"/> is on the crossing area (path width + margin).</summary>
        public bool ContainsPoint(Vector3 point, float margin = 0f)
        {
            var path = Walk.Path;
            if (path.Count < 2) return false;
            float along = path.ClosestDistance(point, out float sq);
            if (along <= 0.01f || along >= path.Length - 0.01f)
            {
                // Outside the ends: only accept within the half width box, not a round cap.
                path.Sample(along, out var p, out var t);
                Vector3 delta = point - p;
                delta.y = 0f;
                if (Vector3.Dot(delta, t) * (along <= 0.01f ? -1f : 1f) > margin) return false;
            }
            float half = Walk.width * 0.5f + margin;
            return sq <= half * half + 4f && FlatSqr(point, path, along) <= half * half;
        }

        static float FlatSqr(Vector3 point, Polyline path, float along)
        {
            path.Sample(along, out var p, out _);
            float dx = point.x - p.x, dz = point.z - p.z;
            return dx * dx + dz * dz;
        }

        void OnDrawGizmos()
        {
            var w = GetComponent<WalkPath>();
            if (w == null || w.EditablePoints.Count < 2) return;
            var path = w.Path;
            Gizmos.color = Application.isPlaying && CrossingCount > 0 ? new Color(1f, 0.4f, 0.2f, 0.9f) : new Color(1f, 1f, 1f, 0.6f);
            for (float d = 0.5f; d < path.Length; d += 1f)
            {
                path.Sample(d, out var p, out var t);
                Vector3 right = Vector3.Cross(Vector3.up, t) * (w.width * 0.5f);
                Gizmos.DrawLine(p - right, p + right);
            }
        }
    }
}
