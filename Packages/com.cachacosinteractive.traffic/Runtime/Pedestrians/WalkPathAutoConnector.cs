using System.Collections.Generic;

namespace CachacosInteractive.Traffic.Pedestrians
{
    /// <summary>Links walk paths whose endpoints touch (both directions).</summary>
    public static class WalkPathAutoConnector
    {
        /// <returns>Number of new links.</returns>
        public static int ConnectAll(IReadOnlyList<WalkPath> paths, float tolerance = 1f)
        {
            if (paths == null) return 0;
            int created = 0;
            float tol2 = tolerance * tolerance;
            for (int i = 0; i < paths.Count; i++)
            {
                var a = paths[i];
                if (a == null || a.EditablePoints.Count < 2) continue;
                a.NotifyPointsChanged();
                for (int j = i + 1; j < paths.Count; j++)
                {
                    var b = paths[j];
                    if (b == null || b.EditablePoints.Count < 2 || a.connections.Contains(b)) continue;
                    b.NotifyPointsChanged();
                    var pa = a.Path; var pb = b.Path;
                    bool touch = (pa.Start - pb.Start).sqrMagnitude <= tol2 || (pa.Start - pb.End).sqrMagnitude <= tol2 ||
                                 (pa.End - pb.Start).sqrMagnitude <= tol2 || (pa.End - pb.End).sqrMagnitude <= tol2;
                    if (!touch) continue;
                    WalkPath.Link(a, b);
                    created++;
                }
            }
            return created;
        }
    }
}
