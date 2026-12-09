using System.Collections.Generic;

namespace CachacosInteractive.Traffic
{
    /// <summary>
    /// Checks a lane network for authoring mistakes. Messages start with "ERROR:" (traffic will misbehave)
    /// or "WARNING:" (allowed, but probably unintended).
    /// </summary>
    public static class NetworkValidator
    {
        public static List<string> Validate(IEnumerable<TrafficLane> lanes)
        {
            var report = new List<string>();
            if (lanes == null) return report;
            foreach (var lane in lanes)
            {
                if (lane == null) continue;
                string n = lane.name;
                if (lane.EditablePoints.Count < 2)
                    report.Add($"ERROR: lane '{n}' has fewer than 2 points.");

                if (lane.next.Exists(x => x == null))
                    report.Add($"WARNING: lane '{n}' has empty entries in 'next'.");

                bool hasNext = lane.next.Exists(x => x != null);
                if (!hasNext)
                    report.Add(lane.isConnector
                        ? $"ERROR: connector '{n}' has no next lane."
                        : $"WARNING: lane '{n}' is a dead end (no next lane). Vehicles will stop and despawn there.");

                var sl = lane.stopLine;
                if (sl != null && sl.enabled)
                {
                    if (sl.signal != null)
                    {
                        int groups = sl.signal.Plan.GroupCount;
                        if (sl.signalGroup >= groups)
                            report.Add($"ERROR: lane '{n}' uses signal group {sl.signalGroup} but the plan has {groups} groups.");
                    }
                    if (sl.intersection != null && !lane.next.Exists(x => x != null && x.isConnector))
                        report.Add($"ERROR: lane '{n}' enters intersection '{sl.intersection.name}' but has no connectors. Use 'Generate Connectors'.");
                }
            }
            return report;
        }
    }
}
