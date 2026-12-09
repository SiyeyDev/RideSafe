using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>Links lane A → lane B when A ends where B starts and both point roughly the same way.</summary>
    public static class LaneAutoConnector
    {
        /// <returns>Number of links created.</returns>
        public static int ConnectAll(IReadOnlyList<TrafficLane> lanes, float tolerance = 1.5f, float maxAngle = 60f)
        {
            if (lanes == null) return 0;
            int created = 0;
            float tol2 = tolerance * tolerance;
            foreach (var a in lanes)
            {
                if (a == null || a.isConnector || a.EditablePoints.Count < 2) continue;
                if (a.stopLine != null && a.stopLine.intersection != null) continue; // handled by connectors
                a.RebuildPath();
                foreach (var b in lanes)
                {
                    if (b == null || b == a || b.isConnector || b.EditablePoints.Count < 2) continue;
                    if (a.next.Contains(b)) continue;
                    b.RebuildPath();
                    if ((a.Path.End - b.Path.Start).sqrMagnitude > tol2) continue;
                    if (Vector3.Angle(a.Path.EndTangent, b.Path.StartTangent) > maxAngle) continue;
                    a.next.Add(b);
                    created++;
                }
            }
            if (created > 0) TrafficLane.MarkTopologyChanged();
            return created;
        }
    }
}
