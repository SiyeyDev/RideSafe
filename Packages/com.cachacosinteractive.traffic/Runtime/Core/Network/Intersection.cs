using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>
    /// Intersection: owns the connector lanes (turning paths) and grants them to vehicles so that conflicting
    /// movements never enter at the same time. Works with or without traffic signals.
    /// Use the inspector button "Generate Connectors" (or <see cref="IntersectionBuilder"/>) to build connectors.
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Intersection")]
    [DisallowMultipleComponent]
    public class Intersection : MonoBehaviour
    {
        [Tooltip("Radio de captura: carriles que terminan/empiezan dentro de este radio se conectan al generar conectores.")]
        [Min(1f)] public float radius = 14f;

        [Tooltip("Segundos máximos de espera antes de forzar el paso (evita bloqueos mutuos).")]
        [Min(1f)] public float deadlockTimeout = 8f;

        [Tooltip("Conectores (tramos de giro). Se rellenan con 'Generate Connectors'.")]
        [SerializeField] List<TrafficLane> connectors = new List<TrafficLane>();

        [Tooltip("Pares de conectores en conflicto (índices). Se calculan con 'Recompute Conflicts'.")]
        [SerializeField] List<Vector2Int> conflicts = new List<Vector2Int>();

        IntersectionReservations _reservations;

        public IReadOnlyList<TrafficLane> Connectors => connectors;
        public IReadOnlyList<Vector2Int> Conflicts => conflicts;

        IntersectionReservations Reservations =>
            _reservations ??= new IntersectionReservations(connectors.Count, conflicts, deadlockTimeout);

        public void SetConnectors(IEnumerable<TrafficLane> lanes)
        {
            connectors = new List<TrafficLane>(lanes);
            _reservations = null;
        }

        /// <summary>Recomputes the conflict matrix from the connector geometry.</summary>
        public void RecomputeConflicts()
        {
            connectors.RemoveAll(c => c == null);
            var paths = new List<Polyline>(connectors.Count);
            foreach (var c in connectors)
            {
                c.RebuildPath();
                paths.Add(c.Path);
            }
            conflicts = ConflictSolver.Compute(paths);
            _reservations = null;
        }

        public int IndexOf(TrafficLane connector) => connectors.IndexOf(connector);

        /// <summary>Asks to enter <paramref name="connector"/>. Call every tick while waiting; returns true when granted.</summary>
        public bool TryReserve(object who, TrafficLane connector, int priority)
        {
            int idx = connectors.IndexOf(connector);
            if (idx < 0) return true; // not managed by this intersection
            return Reservations.TryReserve(who, idx, priority, Time.time);
        }

        public void Release(object who) => _reservations?.Release(who);

        public void Cancel(object who) => _reservations?.Cancel(who);

        public bool IsConnectorOccupied(TrafficLane connector)
        {
            int idx = connectors.IndexOf(connector);
            return idx >= 0 && _reservations != null && _reservations.IsOccupied(idx);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.3f, 0.8f, 1f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
