using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic.Pedestrians
{
    /// <summary>
    /// A sidewalk segment pedestrians walk along (both directions). Connect segments end-to-end through
    /// <see cref="connections"/> (links are made symmetric automatically). Add a <see cref="Crosswalk"/> component to
    /// turn a segment into a street crossing.
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Walk Path")]
    [DisallowMultipleComponent]
    public class WalkPath : MonoBehaviour, IEditablePolyline
    {
        public const float ConnectTolerance = 1.5f;

        [Tooltip("Puntos de la vereda en espacio local.")]
        [SerializeField] List<Vector3> points = new List<Vector3> { Vector3.zero, new Vector3(0f, 0f, 20f) };

        [Tooltip("Ancho caminable en metros (los peatones se reparten dentro de este ancho).")]
        [Min(0.5f)] public float width = 2f;

        [Tooltip("Tramos conectados en cualquiera de los dos extremos.")]
        public List<WalkPath> connections = new List<WalkPath>();

        static readonly List<WalkPath> s_All = new List<WalkPath>();
        public static IReadOnlyList<WalkPath> All => s_All;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => s_All.Clear();

        Polyline _path;
        Crosswalk _crosswalk;
        bool _crosswalkResolved;
        readonly List<Pedestrian> _occupants = new List<Pedestrian>();

        public List<Vector3> EditablePoints => points;
        public Transform Transform => transform;
        public Polyline Path => _path ??= BuildPath();
        public float Length => Path.Length;
        public IReadOnlyList<Pedestrian> Occupants => _occupants;

        public Crosswalk Crosswalk
        {
            get
            {
                if (!_crosswalkResolved) { _crosswalk = GetComponent<Crosswalk>(); _crosswalkResolved = true; }
                return _crosswalk;
            }
        }

        public bool IsCrosswalk => Crosswalk != null && Crosswalk.enabled;

        public void SetWorldPoints(IEnumerable<Vector3> worldPoints)
        {
            points = new List<Vector3>();
            foreach (var p in worldPoints) points.Add(transform.InverseTransformPoint(p));
            NotifyPointsChanged();
        }

        public void NotifyPointsChanged() => _path = null;

        Polyline BuildPath()
        {
            var world = new Vector3[points.Count];
            for (int i = 0; i < points.Count; i++) world[i] = transform.TransformPoint(points[i]);
            return new Polyline(world);
        }

        /// <summary>Links two paths in both directions.</summary>
        public static void Link(WalkPath a, WalkPath b)
        {
            if (a == null || b == null || a == b) return;
            if (!a.connections.Contains(b)) a.connections.Add(b);
            if (!b.connections.Contains(a)) b.connections.Add(a);
        }

        /// <summary>Connected paths that touch the given end of this path.</summary>
        public void GetConnectionsAt(bool atEnd, List<WalkPath> results)
        {
            results.Clear();
            Vector3 p = atEnd ? Path.End : Path.Start;
            float tol2 = ConnectTolerance * ConnectTolerance;
            foreach (var c in connections)
            {
                if (c == null || !c.isActiveAndEnabled || c == this) continue;
                if ((c.Path.Start - p).sqrMagnitude <= tol2 || (c.Path.End - p).sqrMagnitude <= tol2) results.Add(c);
            }
        }

        /// <summary>True when the START of this path is the end closest to <paramref name="point"/>.</summary>
        public bool StartIsCloser(Vector3 point) => (Path.Start - point).sqrMagnitude <= (Path.End - point).sqrMagnitude;

        internal void AddOccupant(Pedestrian p) { if (!_occupants.Contains(p)) _occupants.Add(p); }
        internal void RemoveOccupant(Pedestrian p) => _occupants.Remove(p);

        void OnEnable()
        {
            _path = null;
            if (!s_All.Contains(this)) s_All.Add(this);
            for (int i = 0; i < connections.Count; i++)
                if (connections[i] != null && !connections[i].connections.Contains(this)) connections[i].connections.Add(this);
        }

        void OnDisable() => s_All.Remove(this);

        void OnValidate()
        {
            _path = null;
            _crosswalkResolved = false;
            connections?.RemoveAll(c => c == this);
        }

        void OnDrawGizmos()
        {
            if (points == null || points.Count < 2) return;
            var path = BuildPath();
            bool cross = GetComponent<Crosswalk>() != null;
            Gizmos.color = cross ? new Color(1f, 1f, 1f, 0.9f) : new Color(0.3f, 1f, 0.4f, 0.9f);
            for (int i = 0; i < path.Count - 1; i++)
            {
                Vector3 a = path[i], b = path[i + 1];
                Vector3 right = Vector3.Cross(Vector3.up, (b - a).normalized) * (width * 0.5f);
                Gizmos.DrawLine(a, b);
                Gizmos.DrawLine(a + right, b + right);
                Gizmos.DrawLine(a - right, b - right);
            }
        }
    }
}
