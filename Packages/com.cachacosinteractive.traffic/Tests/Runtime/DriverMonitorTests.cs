using System.Collections;
using System.Collections.Generic;
using CachacosInteractive.Traffic.Evaluation;
using CachacosInteractive.Traffic.Pedestrians;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CachacosInteractive.Traffic.Tests
{
    public class DriverMonitorTests
    {
        readonly List<GameObject> _spawned = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (var go in _spawned) if (go != null) Object.Destroy(go);
            _spawned.Clear();
        }

        T Make<T>(string name) where T : Component
        {
            var go = new GameObject(name);
            _spawned.Add(go);
            return go.AddComponent<T>();
        }

        TrafficLane LaneWithSignal(SignalState state)
        {
            var lane = Make<TrafficLane>("lane");
            lane.SetWorldPoints(new[] { new Vector3(0, 0, -20), new Vector3(0, 0, 0) });
            var sig = Make<SignalController>("signal");
            sig.RandomizeOffset = false;
            sig.Plan = SignalPlan.CreateFixed(state);
            lane.stopLine.enabled = true;
            lane.stopLine.signal = sig;
            lane.stopLine.signalGroup = 0;
            return lane;
        }

        Rigidbody KinematicProbe(Vector3 position)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "probe";
            _spawned.Add(go);
            go.transform.position = position;
            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            go.AddComponent<DriverMonitor>();
            return rb;
        }

        static IEnumerator Drive(Rigidbody rb, Vector3 stepPerTick, int ticks)
        {
            for (int i = 0; i < ticks; i++)
            {
                rb.MovePosition(rb.position + stepPerTick);
                yield return new WaitForFixedUpdate();
            }
        }

        [UnityTest]
        public IEnumerator RunningRed_RaisesOneViolation()
        {
            LaneWithSignal(SignalState.Red);
            var rb = KinematicProbe(new Vector3(0, 0.5f, -6));
            int count = 0;
            System.Action<RedLightViolationInfo> h = _ => count++;
            TrafficEvents.RedLightViolation += h;
            yield return Drive(rb, new Vector3(0, 0, 0.25f), 50);
            TrafficEvents.RedLightViolation -= h;
            Assert.AreEqual(1, count);
        }

        [UnityTest]
        public IEnumerator TeleportAcrossRedLine_NoViolation()
        {
            LaneWithSignal(SignalState.Red);
            var rb = KinematicProbe(new Vector3(0, 0.5f, -6));
            int count = 0;
            System.Action<RedLightViolationInfo> h = _ => count++;
            TrafficEvents.RedLightViolation += h;
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            rb.position = new Vector3(0, 0.5f, 20f); // e.g. checkpoint reset
            rb.transform.position = rb.position;
            for (int i = 0; i < 5; i++) yield return new WaitForFixedUpdate();
            TrafficEvents.RedLightViolation -= h;
            Assert.AreEqual(0, count);
        }

        [UnityTest]
        public IEnumerator CrossingOnGreen_NoViolation()
        {
            LaneWithSignal(SignalState.Green);
            var rb = KinematicProbe(new Vector3(0, 0.5f, -6));
            int count = 0;
            System.Action<RedLightViolationInfo> h = _ => count++;
            TrafficEvents.RedLightViolation += h;
            yield return Drive(rb, new Vector3(0, 0, 0.25f), 50);
            TrafficEvents.RedLightViolation -= h;
            Assert.AreEqual(0, count);
        }

        [UnityTest]
        public IEnumerator CrossingRedInOppositeDirection_NoViolation()
        {
            LaneWithSignal(SignalState.Red);
            var rb = KinematicProbe(new Vector3(0, 0.5f, 6));
            int count = 0;
            System.Action<RedLightViolationInfo> h = _ => count++;
            TrafficEvents.RedLightViolation += h;
            yield return Drive(rb, new Vector3(0, 0, -0.25f), 50);
            TrafficEvents.RedLightViolation -= h;
            Assert.AreEqual(0, count);
        }

        [UnityTest]
        public IEnumerator EnteringCrosswalkWithPedestrianCrossing_RaisesFailedToYield()
        {
            // Sidewalk ending at x=-4 feeds a crosswalk from x=-4 to x=4 along z=0 (no signal, no vehicles => crosses at once).
            var sidewalk = Make<WalkPath>("sidewalk");
            sidewalk.SetWorldPoints(new[] { new Vector3(-10, 0, 0), new Vector3(-4, 0, 0) });
            var cwPath = Make<WalkPath>("crosswalk");
            cwPath.width = 3f;
            cwPath.SetWorldPoints(new[] { new Vector3(-4, 0, 0), new Vector3(4, 0, 0) });
            cwPath.gameObject.AddComponent<Crosswalk>();
            WalkPath.Link(sidewalk, cwPath);

            var ped = Make<Pedestrian>("ped");
            ped.Place(sidewalk, 5.6f, true);

            float t = 0f;
            while (ped.State != PedestrianState.Crossing && t < 5f) { t += Time.deltaTime; yield return null; }
            Assert.AreEqual(PedestrianState.Crossing, ped.State, "pedestrian never started crossing");

            var rb = KinematicProbe(new Vector3(2.5f, 0.5f, -8));
            int count = 0;
            System.Action<FailedToYieldInfo> h = _ => count++;
            TrafficEvents.FailedToYield += h;
            yield return Drive(rb, new Vector3(0, 0, 0.3f), 30);
            TrafficEvents.FailedToYield -= h;
            Assert.AreEqual(1, count);
        }

        [UnityTest]
        public IEnumerator UnsignalizedCrosswalk_SeesVehicleOnPredecessorLane_EvenIfLaneEnabledLater()
        {
            var crossed = Make<TrafficLane>("crossed");
            crossed.SetWorldPoints(new[] { new Vector3(0, 0, -5), new Vector3(0, 0, 5) });

            var cwPath = Make<WalkPath>("crosswalk");
            cwPath.width = 3f;
            cwPath.SetWorldPoints(new[] { new Vector3(-4, 0, 0), new Vector3(4, 0, 0) });
            var cw = cwPath.gameObject.AddComponent<Crosswalk>();
            cw.crossedLanes.Add(crossed);
            cw.RefreshLanes();

            // Predecessor lane created AFTER the crosswalk was enabled (scene load order is not guaranteed).
            var pred = Make<TrafficLane>("predecessor");
            pred.SetWorldPoints(new[] { new Vector3(0, 0, -60), new Vector3(0, 0, -5) });
            pred.next.Add(crossed);

            var car = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _spawned.Add(car);
            car.AddComponent<Rigidbody>();
            var v = car.AddComponent<Vehicles.TrafficVehicle>();
            v.length = 4.5f; v.width = 1.8f;
            v.Place(pred, 30f, 14f); // 30 m before the crossing at 50 km/h
            yield return null;

            Assert.IsFalse(cw.CanStartCrossing(6f, out _), "pedestrian would cross in front of an approaching car");
        }

        [UnityTest]
        public IEnumerator HittingPedestrian_RaisesCollisionAndPedestrianFalls()
        {
            var ped = Make<Pedestrian>("ped");
            ped.transform.position = Vector3.zero;

            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            _spawned.Add(go);
            go.transform.position = new Vector3(0, 0.9f, -3);
            var rb = go.AddComponent<Rigidbody>();
            rb.useGravity = false;
            go.AddComponent<DriverMonitor>();
            yield return new WaitForFixedUpdate();
            Compat.SetVelocity(rb, new Vector3(0, 0, 10f));

            TrafficCollisionInfo got = default;
            int count = 0;
            System.Action<TrafficCollisionInfo> h = i => { got = i; count++; };
            TrafficEvents.Collision += h;
            for (int i = 0; i < 40; i++) yield return new WaitForFixedUpdate();
            TrafficEvents.Collision -= h;

            Assert.GreaterOrEqual(count, 1,
                $"sphere at {go.transform.position}, vel {Compat.GetVelocity(rb)}, ped state {ped.State}, ped pos {ped.transform.position}, ped colliders {ped.GetComponentsInChildren<Collider>().Length}");
            Assert.AreEqual(TrafficTargetKind.Pedestrian, got.kind);
            Assert.AreEqual(PedestrianState.Fallen, ped.State);
        }

        [UnityTest]
        public IEnumerator PassingCloseToPedestrianFast_RaisesNearMiss()
        {
            var ped = Make<Pedestrian>("ped");
            ped.transform.position = Vector3.zero;
            var rb = KinematicProbe(new Vector3(1.3f, 0.5f, -10));
            int count = 0;
            System.Action<NearMissInfo> h = _ => count++;
            TrafficEvents.NearMiss += h;
            // 8.33 m/s (30 km/h) at 50 Hz = 0.1667 m per tick, 120 ticks = 20 m.
            yield return Drive(rb, new Vector3(0, 0, 0.1667f), 120);
            TrafficEvents.NearMiss -= h;
            Assert.AreEqual(1, count);
        }

        [UnityTest]
        public IEnumerator PassingCloseToPedestrianSlowly_NoNearMiss()
        {
            var ped = Make<Pedestrian>("ped");
            ped.transform.position = Vector3.zero;
            var rb = KinematicProbe(new Vector3(1.3f, 0.5f, -3));
            int count = 0;
            System.Action<NearMissInfo> h = _ => count++;
            TrafficEvents.NearMiss += h;
            yield return Drive(rb, new Vector3(0, 0, 0.02f), 300); // 1 m/s
            TrafficEvents.NearMiss -= h;
            Assert.AreEqual(0, count);
        }
    }
}
