using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>
    /// Generates connector lanes (cubic Bézier turning paths) inside an intersection, wires lane.next links,
    /// enables stop lines on incoming lanes and computes conflicts. Usable at runtime and from the editor.
    /// </summary>
    public static class IntersectionBuilder
    {
        /// <summary>
        /// Incoming lanes = non-connector lanes whose END is inside the radius; outgoing = START inside the radius.
        /// U-turns (turn angle above <paramref name="uTurnAngle"/>) are skipped. Existing connectors are destroyed.
        /// </summary>
        public static List<TrafficLane> GenerateConnectors(Intersection ix, IReadOnlyList<TrafficLane> lanes,
            float uTurnAngle = 150f, int segments = 10, float turnSpeedKmh = 25f)
        {
            var created = new List<TrafficLane>();
            if (ix == null || lanes == null) return created;

            ClearConnectors(ix, lanes);

            Vector3 center = ix.transform.position;
            float r2 = ix.radius * ix.radius;
            var incoming = new List<TrafficLane>();
            var outgoing = new List<TrafficLane>();
            foreach (var lane in lanes)
            {
                if (lane == null || lane.isConnector || lane.EditablePoints.Count < 2) continue;
                lane.RebuildPath();
                if (FlatSqr(lane.Path.End - center) <= r2 && FlatSqr(lane.Path.Start - center) > r2) incoming.Add(lane);
                else if (FlatSqr(lane.Path.Start - center) <= r2 && FlatSqr(lane.Path.End - center) > r2) outgoing.Add(lane);
            }

            foreach (var inLane in incoming)
            {
                Vector3 p0 = inLane.Path.End;
                Vector3 inTan = inLane.Path.EndTangent;
                foreach (var outLane in outgoing)
                {
                    Vector3 p3 = outLane.Path.Start;
                    Vector3 outTan = outLane.Path.StartTangent;
                    float angle = TrafficMath.SignedAngleXZ(inTan, outTan);
                    if (Mathf.Abs(angle) > uTurnAngle) continue;

                    float h = Vector3.Distance(p0, p3) * 0.45f;
                    Vector3 p1 = p0 + inTan * h;
                    Vector3 p2 = p3 - outTan * h;

                    var go = new GameObject($"Connector {inLane.name} -> {outLane.name}");
                    go.transform.SetParent(ix.transform, false);
                    go.transform.position = center;
                    var c = go.AddComponent<TrafficLane>();
                    c.isConnector = true;
                    c.priority = inLane.priority;
                    bool straight = Mathf.Abs(angle) < 20f;
                    c.speedLimitKmh = straight ? Mathf.Min(inLane.speedLimitKmh, outLane.speedLimitKmh) : Mathf.Min(turnSpeedKmh, inLane.speedLimitKmh);
                    var pts = new List<Vector3>(segments + 1);
                    for (int i = 0; i <= segments; i++) pts.Add(TrafficMath.Bezier(p0, p1, p2, p3, i / (float)segments));
                    c.SetWorldPoints(pts);
                    c.next = new List<TrafficLane> { outLane };

                    if (!inLane.next.Contains(c)) inLane.next.Add(c);
                    created.Add(c);
                }
                inLane.stopLine.enabled = true;
                inLane.stopLine.intersection = ix;
            }

            ix.SetConnectors(created);
            ix.RecomputeConflicts();
            TrafficLane.MarkTopologyChanged();
            return created;
        }

        /// <summary>Destroys the intersection's connectors and removes links to them.</summary>
        public static void ClearConnectors(Intersection ix, IReadOnlyList<TrafficLane> lanes)
        {
            var old = new List<TrafficLane>(ix.Connectors);
            if (lanes != null)
                foreach (var lane in lanes)
                    if (lane != null) lane.next.RemoveAll(n => n == null || old.Contains(n));
            foreach (var c in old)
            {
                if (c == null) continue;
                if (Application.isPlaying) Object.Destroy(c.gameObject);
                else Object.DestroyImmediate(c.gameObject);
            }
            ix.SetConnectors(new List<TrafficLane>());
        }

        static float FlatSqr(Vector3 v) => v.x * v.x + v.z * v.z;
    }
}
