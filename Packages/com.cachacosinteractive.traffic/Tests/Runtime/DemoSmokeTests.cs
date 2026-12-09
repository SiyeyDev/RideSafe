using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CachacosInteractive.Traffic.Defaults;
using CachacosInteractive.Traffic.Pedestrians;
using CachacosInteractive.Traffic.Vehicles;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CachacosInteractive.Traffic.Tests
{
    public class DemoSmokeTests
    {
        GameObject _root;

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            if (_root != null) Object.Destroy(_root);
        }

        [UnityTest]
        public IEnumerator Demo_VehiclesAndPedestriansMove()
        {
            _root = new GameObject("demo");
            DemoBuilder.Build(_root.transform, spawnDriver: false);
            yield return new WaitForSeconds(1f);

            var vehicles = Object.FindObjectsByType<TrafficVehicle>(FindObjectsSortMode.None);
            Assert.Greater(vehicles.Length, 0, "no vehicles spawned (no observer => spawner must still spawn)");
            var start = vehicles.ToDictionary(v => v, v => v.transform.position);
            var peds = Object.FindObjectsByType<Pedestrian>(FindObjectsSortMode.None);
            Assert.Greater(peds.Length, 0, "no pedestrians spawned");
            var pstart = peds.ToDictionary(p => p, p => p.transform.position);

            yield return new WaitForSeconds(6f);

            Assert.IsTrue(start.Any(kv => kv.Key != null && Vector3.Distance(kv.Key.transform.position, kv.Value) > 5f), "no vehicle moved");
            Assert.IsTrue(pstart.Any(kv => kv.Key != null && Vector3.Distance(kv.Key.transform.position, kv.Value) > 1f), "no pedestrian moved");
        }

        [UnityTest]
        public IEnumerator Demo_AiVehiclesNeitherOverlapNorRunRedLights([Values(1, 7, 42)] int seed)
        {
            Random.InitState(seed * 7919);
            _root = new GameObject("demo");
            DemoBuilder.Build(_root.transform, spawnDriver: false);
            Time.timeScale = 4f;

            var prevPos = new Dictionary<TrafficVehicle, Vector3>();
            int redRuns = 0;
            var redDetails = new List<string>();
            int overlaps = 0;
            var overlapPairs = new List<string>();
            float end = Time.time + 40f;
            int tick = 0;
            while (Time.time < end)
            {
                yield return new WaitForFixedUpdate();
                tick++;
                var vehicles = Object.FindObjectsByType<TrafficVehicle>(FindObjectsSortMode.None)
                    .Where(v => v.isActiveAndEnabled && v.State != VehicleState.Crashed).ToArray();

                foreach (var v in vehicles)
                {
                    Vector3 front = v.transform.position + v.transform.forward * (v.Length * 0.5f);
                    // Pooled vehicles reappear elsewhere: ignore jumps (> 3 m in one tick).
                    if (prevPos.TryGetValue(v, out var prev) && (front - prev).sqrMagnitude < 9f)
                    {
                        foreach (var lane in TrafficLane.All)
                        {
                            if (!lane.stopLine.HasSignal) continue;
                            lane.GetStopLineSegment(out var a, out var b);
                            if (TrafficMath.CrossesStopLine(prev, front, a, b, lane.Path.EndTangent, 0.7f) &&
                                lane.stopLine.State == SignalState.Red)
                            {
                                redRuns++;
                                if (redDetails.Count < 5)
                                    redDetails.Add($"t={Time.time:0.00} lane={lane.name} vLane={v.CurrentLane?.name} next={v.NextLane?.name} " +
                                                   $"state={v.State} speed={v.Speed:0.0} acc={v.Acceleration:0.0} timeToChange={lane.stopLine.signal.TimeUntilChange(lane.stopLine.signalGroup):0.0}");
                            }
                        }
                    }
                    prevPos[v] = front;
                }

                if (tick % 10 != 0) continue;
                for (int i = 0; i < vehicles.Length; i++)
                {
                    var ca = vehicles[i].GetComponent<BoxCollider>();
                    for (int j = i + 1; j < vehicles.Length; j++)
                    {
                        var cb = vehicles[j].GetComponent<BoxCollider>();
                        if (Physics.ComputePenetration(ca, ca.transform.position, ca.transform.rotation,
                                cb, cb.transform.position, cb.transform.rotation, out _, out float depth) && depth > 0.15f)
                        {
                            overlaps++;
                            if (overlapPairs.Count < 5)
                                overlapPairs.Add($"{vehicles[i].CurrentLane?.name}/{vehicles[j].CurrentLane?.name} depth {depth:0.00}");
                        }
                    }
                }
            }

            Assert.AreEqual(0, redRuns, "AI vehicles ran red lights: " + string.Join(" | ", redDetails));
            Assert.AreEqual(0, overlaps, "AI vehicles overlapped: " + string.Join("; ", overlapPairs));
        }

        [UnityTest]
        public IEnumerator Demo_WithDriver_RunsWithoutErrors()
        {
            _root = new GameObject("demo");
            var ctx = DemoBuilder.Build(_root.transform, spawnDriver: true);
            Assert.IsNotNull(ctx.Driver);
            Assert.IsNotNull(ctx.Driver.GetComponent<Evaluation.DriverMonitor>());
            Assert.AreEqual(1, TrafficObserver.All.Count);
            yield return new WaitForSeconds(3f);
            Assert.IsNotNull(ctx.Driver);
        }
    }
}
