using System.Collections;
using System.Collections.Generic;
using CachacosInteractive.Traffic.Defaults;
using CachacosInteractive.Traffic.Evaluation;
using CachacosInteractive.Traffic.Pedestrians;
using CachacosInteractive.Traffic.Vehicles;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CachacosInteractive.Traffic.Tests
{
    /// <summary>Regression tests for the findings of the final code review.</summary>
    public class ReviewFixTests
    {
        readonly List<GameObject> _spawned = new List<GameObject>();

        sealed class StubOccupant : ILaneOccupant
        {
            public float DistanceOnLane { get; set; }
            public float Length { get; set; } = 4.5f;
            public float Speed { get; set; }
            public Transform Transform => null;
        }

        /// <summary>Motor that never moves (simulates a stuck NavMesh agent or custom locomotion).</summary>
        public class FrozenMotor : MonoBehaviour, IPedestrianMotor
        {
            public void Initialize(Pedestrian owner) { }
            public void MoveTowards(Vector3 target, float speed, float deltaTime) { }
            public void Halt() { }
            public void Face(Vector3 direction, float deltaTime) { }
            public void Warp(Vector3 position, Quaternion rotation) => transform.SetPositionAndRotation(position, rotation);
            public void Disable() { }
            public Vector3 Velocity => Vector3.zero;
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = 1f;
            foreach (var go in _spawned) if (go != null) Object.Destroy(go);
            _spawned.Clear();
        }

        TrafficLane Lane(string name, params Vector3[] pts)
        {
            var go = new GameObject(name);
            _spawned.Add(go);
            var l = go.AddComponent<TrafficLane>();
            l.SetWorldPoints(pts);
            return l;
        }

        TrafficVehicle Car()
        {
            var go = DefaultVehicleFactory.Create();
            _spawned.Add(go);
            return go.GetComponent<TrafficVehicle>();
        }

        /// <summary>IN (z -60..-10) -> Intersection at origin -> OUT (z 10..60), one straight connector, no signal.</summary>
        (TrafficLane inLane, TrafficLane outLane, Intersection ix) StraightIntersection()
        {
            var inLane = Lane("IN", new Vector3(0, 0, -60), new Vector3(0, 0, -10));
            var outLane = Lane("OUT", new Vector3(0, 0, 10), new Vector3(0, 0, 60));
            var ixGo = new GameObject("IX");
            _spawned.Add(ixGo);
            var ix = ixGo.AddComponent<Intersection>();
            ix.radius = 12f;
            var created = IntersectionBuilder.GenerateConnectors(ix, new List<TrafficLane> { inLane, outLane });
            foreach (var c in created) _spawned.Add(c.gameObject);
            return (inLane, outLane, ix);
        }

        // ---------------- I1

        [UnityTest]
        public IEnumerator Vehicle_DisabledAndReenabled_ResumesDriving()
        {
            var lane = Lane("L", new Vector3(0, 0, 0), new Vector3(0, 0, 200));
            var car = Car();
            car.Place(lane, 10f, 8f);
            yield return new WaitForSeconds(0.5f);
            car.gameObject.SetActive(false);
            yield return null;
            car.gameObject.SetActive(true);
            float z = car.transform.position.z;
            yield return new WaitForSeconds(1f);
            Assert.IsNotNull(car.CurrentLane, "vehicle lost its lane after re-enable");
            Assert.Greater(car.transform.position.z, z + 2f, "vehicle frozen after re-enable");
        }

        [UnityTest]
        public IEnumerator Pedestrian_DisabledWhileCrossing_StillCountsAsCrossing()
        {
            var sidewalk = MakeWalk("sidewalk", 2f, new Vector3(-10, 0, 0), new Vector3(-4, 0, 0));
            var cwPath = MakeWalk("crosswalk", 3f, new Vector3(-4, 0, 0), new Vector3(30, 0, 0));
            var cw = cwPath.gameObject.AddComponent<Crosswalk>();
            WalkPath.Link(sidewalk, cwPath);
            var pedGo = new GameObject("ped");
            _spawned.Add(pedGo);
            var ped = pedGo.AddComponent<Pedestrian>();
            ped.Place(sidewalk, 5.6f, true);
            float t = 0f;
            while (ped.State != PedestrianState.Crossing && t < 5f) { t += Time.deltaTime; yield return null; }
            Assert.AreEqual(1, cw.CrossingCount);
            pedGo.SetActive(false);
            yield return null;
            pedGo.SetActive(true);
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(PedestrianState.Crossing, ped.State);
            Assert.AreEqual(1, cw.CrossingCount, "crossing pedestrian no longer blocks vehicles after re-enable");
        }

        WalkPath MakeWalk(string name, float width, params Vector3[] pts)
        {
            var go = new GameObject(name);
            _spawned.Add(go);
            var w = go.AddComponent<WalkPath>();
            w.width = width;
            w.SetWorldPoints(pts);
            return w;
        }

        // ---------------- I2

        [UnityTest]
        public IEnumerator QueuedFollower_DoesNotReserveIntersection()
        {
            var (inLane, _, _) = StraightIntersection();
            var obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _spawned.Add(obstacle);
            obstacle.transform.position = new Vector3(0, 0.7f, -5f); // blocks the connector so the leader waits
            var leader = Car();
            leader.Place(inLane, 45f, 0f);
            var follower = Car();
            follower.Place(inLane, 37f, 0f);
            yield return new WaitForSeconds(1.5f);
            Assert.IsTrue(leader.HoldsIntersection, "leader should hold the reservation");
            Assert.IsFalse(follower.HoldsIntersection, "queued follower must not hold a reservation");
        }

        // ---------------- I3

        [UnityTest]
        public IEnumerator ChooseNext_AvoidsLaneWhoseStartIsBlocked()
        {
            var l = Lane("L", new Vector3(0, 0, 0), new Vector3(0, 0, 40));
            var free = Lane("Free", new Vector3(0, 0, 40), new Vector3(0, 0, 90));
            var blocked = Lane("Blocked", new Vector3(0, 0, 40), new Vector3(15, 0, 90));
            l.next.Add(free);
            l.next.Add(blocked);
            blocked.Register(new StubOccupant { DistanceOnLane = 2f });
            var car = Car();
            int chosenFree = 0;
            for (int i = 0; i < 12; i++)
            {
                car.Place(l, 35f, 0f);
                yield return new WaitForFixedUpdate();
                if (car.NextLane == free) chosenFree++;
            }
            Assert.AreEqual(12, chosenFree);
        }

        [UnityTest]
        public IEnumerator Vehicle_DoesNotEnterIntersection_WhenExitIsBlocked()
        {
            var (inLane, outLane, _) = StraightIntersection();
            outLane.Register(new StubOccupant { DistanceOnLane = 2f });
            var car = Car();
            car.Place(inLane, 20f, 8f);
            yield return new WaitForSeconds(5f);
            Assert.AreSame(inLane, car.CurrentLane, "vehicle entered the intersection with no room to exit");
            Assert.IsFalse(car.HoldsIntersection);
        }

        // ---------------- I4

        [UnityTest]
        public IEnumerator DynamicDriverLandingOnGround_NoCollisionEvent()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _spawned.Add(ground);
            ground.transform.position = new Vector3(0, -0.5f, 0);
            ground.transform.localScale = new Vector3(50, 1, 50);

            var car = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _spawned.Add(car);
            car.transform.localScale = new Vector3(2f, 1.4f, 4f);
            car.transform.position = new Vector3(0, 1.3f, 0); // bottom 0.6 m above the ground
            car.AddComponent<Rigidbody>();
            car.AddComponent<DriverMonitor>();

            int count = 0;
            System.Action<TrafficCollisionInfo> h = _ => count++;
            TrafficEvents.Collision += h;
            yield return new WaitForSeconds(1.5f);
            TrafficEvents.Collision -= h;
            Assert.AreEqual(0, count, "landing on the ground was reported as a collision");
        }

        // ---------------- I5

        [UnityTest]
        public IEnumerator KinematicDriver_DrivingThroughPedestrian_RaisesCollisionAndFall()
        {
            var pedGo = new GameObject("ped");
            _spawned.Add(pedGo);
            var ped = pedGo.AddComponent<Pedestrian>();

            var probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _spawned.Add(probe);
            probe.transform.position = new Vector3(0, 0.6f, -6);
            var rb = probe.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            probe.AddComponent<DriverMonitor>();

            TrafficCollisionInfo got = default;
            int count = 0;
            System.Action<TrafficCollisionInfo> h = i => { got = i; count++; };
            TrafficEvents.Collision += h;
            for (int i = 0; i < 80; i++)
            {
                rb.MovePosition(rb.position + new Vector3(0, 0, 0.1667f)); // 30 km/h
                yield return new WaitForFixedUpdate();
            }
            TrafficEvents.Collision -= h;
            Assert.GreaterOrEqual(count, 1, "kinematic player went through a pedestrian with no Collision event");
            Assert.AreEqual(TrafficTargetKind.Pedestrian, got.kind);
            Assert.AreEqual(PedestrianState.Fallen, ped.State);
        }

        // ---------------- I6

        [UnityTest]
        public IEnumerator Demo_WithExistingMainCamera_AddsFollowCamera()
        {
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            _spawned.Add(camGo);
            camGo.AddComponent<Camera>();
            var root = new GameObject("demo");
            _spawned.Add(root);
            var ctx = DemoBuilder.Build(root.transform, spawnDriver: true);
            yield return null;
            Assert.IsTrue(camGo.TryGetComponent(out DemoFollowCamera follow), "DemoFollowCamera was not added");
            Assert.AreSame(ctx.Driver.transform, follow.target);
        }

        // ---------------- I7

        [UnityTest]
        public IEnumerator PedestrianStuckWhileCrossing_IsReleasedByWatchdog()
        {
            var sidewalk = MakeWalk("sidewalk", 2f, new Vector3(-10, 0, 0), new Vector3(-4, 0, 0));
            var cwPath = MakeWalk("crosswalk", 3f, new Vector3(-4, 0, 0), new Vector3(4, 0, 0));
            var cw = cwPath.gameObject.AddComponent<Crosswalk>();
            WalkPath.Link(sidewalk, cwPath);

            var pedGo = new GameObject("ped");
            _spawned.Add(pedGo);
            pedGo.AddComponent<Rigidbody>();
            pedGo.AddComponent<FrozenMotor>();
            var ped = pedGo.AddComponent<Pedestrian>();
            ped.Place(sidewalk, sidewalk.Length - 0.2f, true);
            pedGo.transform.position = new Vector3(-30, 0, 0); // motor never moves it onto the crossing

            float t = 0f;
            while (ped.State != PedestrianState.Crossing && t < 3f) { t += Time.deltaTime; yield return null; }
            Assert.AreEqual(PedestrianState.Crossing, ped.State, "setup: pedestrian should start crossing");

            Time.timeScale = 4f;
            float end = Time.time + 40f;
            while (cw.CrossingCount > 0 && Time.time < end) yield return null;
            Assert.AreEqual(0, cw.CrossingCount, "a stuck pedestrian blocks the crossing forever");
        }
    }
}
