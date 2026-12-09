using System.Collections.Generic;
using CachacosInteractive.Traffic.Evaluation;
using CachacosInteractive.Traffic.Pedestrians;
using CachacosInteractive.Traffic.Vehicles;
using UnityEngine;

namespace CachacosInteractive.Traffic.Defaults
{
    /// <summary>Everything created by <see cref="DemoBuilder.Build"/>.</summary>
    public class DemoContext
    {
        public readonly List<TrafficLane> Lanes = new List<TrafficLane>();
        public readonly List<WalkPath> WalkPaths = new List<WalkPath>();
        public readonly List<Crosswalk> Crosswalks = new List<Crosswalk>();
        public Intersection Intersection;
        public SignalController Signal;
        public VehicleSpawner VehicleSpawner;
        public PedestrianSpawner PedestrianSpawner;
        public GameObject Driver;
    }

    /// <summary>
    /// Builds a complete, self-contained demo: a 4-way signalized intersection with two-way roads, sidewalks,
    /// crosswalks, pedestrian signals, spawners and (optionally) a drivable test car with DriverMonitor + camera.
    /// Add this component to an empty scene (buildOnStart) or call <see cref="Build"/> from code.
    /// Right-hand traffic. Arms are 80 m long and loop back at their ends.
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Defaults/Demo Builder")]
    public class DemoBuilder : MonoBehaviour
    {
        public bool buildOnStart = true;
        public bool spawnDriver = true;

        const float ArmLength = 80f;
        const float StopDistance = 12f;     // lane end / stop line distance from center
        const float LaneOffset = 1.75f;
        const float RoadHalfWidth = 3.5f;
        const float SidewalkOffset = 6f;
        const float SidewalkWidth = 3f;
        const float CrosswalkDistance = 8.5f;

        void Start()
        {
            if (buildOnStart) Build(transform, spawnDriver);
        }

        public static DemoContext Build(Transform root, bool spawnDriver = true)
        {
            var ctx = new DemoContext();
            Vector3 c = root.position;

            var visuals = new GameObject("Visuals").transform;
            visuals.SetParent(root, false);
            BuildGround(visuals, c);

            var networkGo = new GameObject("Traffic Network");
            networkGo.transform.SetParent(root, false);
            networkGo.AddComponent<TrafficNetwork>();
            var net = networkGo.transform;

            var signalGo = new GameObject("Signal Controller");
            signalGo.transform.SetParent(net, false);
            signalGo.transform.position = c;
            ctx.Signal = signalGo.AddComponent<SignalController>();

            var ixGo = new GameObject("Intersection");
            ixGo.transform.SetParent(net, false);
            ixGo.transform.position = c;
            ctx.Intersection = ixGo.AddComponent<Intersection>();
            ctx.Intersection.radius = 14f;

            Vector3[] dirs = { Vector3.forward, Vector3.right, Vector3.back, Vector3.left }; // N, E, S, W
            string[] names = { "N", "E", "S", "W" };
            var incoming = new TrafficLane[4];
            var outgoing = new TrafficLane[4];

            for (int i = 0; i < 4; i++)
            {
                Vector3 d = dirs[i];
                Vector3 r = Vector3.Cross(Vector3.up, d);
                incoming[i] = Lane(net, $"Lane {names[i]} in", ctx,
                    c + d * ArmLength - r * LaneOffset, c + d * StopDistance - r * LaneOffset);
                outgoing[i] = Lane(net, $"Lane {names[i]} out", ctx,
                    c + d * StopDistance + r * LaneOffset, c + d * ArmLength + r * LaneOffset);

                // Turnaround at the far end so traffic circulates forever.
                Vector3 p0 = c + d * ArmLength + r * LaneOffset, p3 = c + d * ArmLength - r * LaneOffset;
                var turnPts = new List<Vector3>();
                for (int k = 0; k <= 8; k++) turnPts.Add(TrafficMath.Bezier(p0, p0 + d * 7f, p3 + d * 7f, p3, k / 8f));
                var turn = Lane(net, $"Lane {names[i]} turnaround", ctx, turnPts.ToArray());
                turn.speedLimitKmh = 20f;
                outgoing[i].next.Add(turn);
                turn.next.Add(incoming[i]);

                BuildRoadVisual(visuals, c, d, names[i]);
            }

            // Dead-end spur (a valid authoring case): vehicles that choose it stop at its end and despawn when unseen.
            {
                Vector3 d = Vector3.right, r = Vector3.Cross(Vector3.up, d);
                var spur = Lane(net, "Lane E spur (dead end)", ctx,
                    c + d * (ArmLength - 30f) + r * LaneOffset + r * 0.01f, c + d * (ArmLength - 30f) + r * 12f);
                spur.routeWeight = 0.15f;
                outgoing[1].SetWorldPoints(new[] { c + d * StopDistance + r * LaneOffset, c + d * (ArmLength - 30f) + r * LaneOffset });
                var outRest = Lane(net, "Lane E out (far)", ctx, c + d * (ArmLength - 30f) + r * LaneOffset, c + d * ArmLength + r * LaneOffset);
                var turnE = outgoing[1].next[0];
                outgoing[1].next.Clear();
                outgoing[1].next.Add(outRest);
                outgoing[1].next.Add(spur);
                outRest.next.Add(turnE);
            }

            IntersectionBuilder.GenerateConnectors(ctx.Intersection, ctx.Lanes);
            ctx.Lanes.AddRange(ctx.Intersection.Connectors);

            for (int i = 0; i < 4; i++)
            {
                var sl = incoming[i].stopLine;
                sl.enabled = true;
                sl.signal = ctx.Signal;
                sl.signalGroup = (i % 2 == 0) ? 0 : 1; // N/S = group 0, E/W = group 1
                sl.width = 3.5f;
            }

            BuildPedestrianNetwork(net, c, dirs, names, ctx);
            BuildSignalHeads(visuals, c, dirs, ctx);

            var spawners = new GameObject("Spawners").transform;
            spawners.SetParent(root, false);
            ctx.VehicleSpawner = new GameObject("Vehicle Spawner").AddComponent<VehicleSpawner>();
            ctx.VehicleSpawner.transform.SetParent(spawners, false);
            ctx.VehicleSpawner.maxVehicles = 18;
            ctx.VehicleSpawner.initialVehicles = 12;
            ctx.VehicleSpawner.minSpawnRadius = 30f;
            ctx.VehicleSpawner.maxSpawnRadius = 140f;
            ctx.VehicleSpawner.despawnRadius = 170f;

            ctx.PedestrianSpawner = new GameObject("Pedestrian Spawner").AddComponent<PedestrianSpawner>();
            ctx.PedestrianSpawner.transform.SetParent(spawners, false);
            ctx.PedestrianSpawner.maxPedestrians = 24;
            ctx.PedestrianSpawner.initialPedestrians = 18;
            ctx.PedestrianSpawner.minSpawnRadius = 20f;
            ctx.PedestrianSpawner.maxSpawnRadius = 100f;
            ctx.PedestrianSpawner.despawnRadius = 120f;

            var logger = new GameObject("Traffic Event Logger").AddComponent<TrafficEventLogger>();
            logger.transform.SetParent(root, false);
            logger.showOnScreen = spawnDriver;
            root.gameObject.AddComponent<TrafficEventRelay>();

            if (spawnDriver)
            {
                ctx.Driver = BuildDriver(root, c);
                logger.monitor = ctx.Driver.GetComponent<DriverMonitor>();
            }
            return ctx;
        }

        static TrafficLane Lane(Transform parent, string name, DemoContext ctx, params Vector3[] worldPoints)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = worldPoints[0];
            var lane = go.AddComponent<TrafficLane>();
            lane.speedLimitKmh = 40f;
            lane.SetWorldPoints(worldPoints);
            ctx.Lanes.Add(lane);
            return lane;
        }

        static WalkPath Walk(Transform parent, string name, DemoContext ctx, float width, params Vector3[] worldPoints)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = worldPoints[0];
            var w = go.AddComponent<WalkPath>();
            w.width = width;
            w.SetWorldPoints(worldPoints);
            ctx.WalkPaths.Add(w);
            return w;
        }

        static void BuildPedestrianNetwork(Transform net, Vector3 c, Vector3[] dirs, string[] names, DemoContext ctx)
        {
            var peds = new GameObject("Pedestrian Network").transform;
            peds.SetParent(net, false);
            float y = 0.05f;
            for (int i = 0; i < 4; i++)
            {
                Vector3 d = dirs[i];
                Vector3 r = Vector3.Cross(Vector3.up, d);
                Vector3 up = Vector3.up * y;
                Walk(peds, $"Sidewalk {names[i]} right", ctx, SidewalkWidth, c + d * CrosswalkDistance + r * SidewalkOffset + up, c + d * ArmLength + r * SidewalkOffset + up);
                Walk(peds, $"Sidewalk {names[i]} left", ctx, SidewalkWidth, c + d * CrosswalkDistance - r * SidewalkOffset + up, c + d * ArmLength - r * SidewalkOffset + up);

                // Corner to the next arm clockwise (its direction equals this arm's right vector).
                Walk(peds, $"Corner {names[i]}", ctx, SidewalkWidth, c + d * CrosswalkDistance + r * SidewalkOffset + up, c + r * CrosswalkDistance + d * SidewalkOffset + up);

                var cwPath = Walk(peds, $"Crosswalk {names[i]}", ctx, 3f, c + d * CrosswalkDistance - r * SidewalkOffset + up, c + d * CrosswalkDistance + r * SidewalkOffset + up);
                var cw = cwPath.gameObject.AddComponent<Crosswalk>();
                cw.signal = ctx.Signal;
                // A crosswalk across a N/S arm is parallel to E/W traffic (group 1) => pedestrian group 3, and vice versa.
                cw.pedestrianGroup = (i % 2 == 0) ? 3 : 2;
                cw.AutoDetectLanes(ctx.Lanes);
                ctx.Crosswalks.Add(cw);
                BuildCrosswalkVisual(net.parent.Find("Visuals"), c, d, r, names[i]);
            }
            WalkPathAutoConnector.ConnectAll(ctx.WalkPaths, 0.5f);
        }

        static void BuildSignalHeads(Transform visuals, Vector3 c, Vector3[] dirs, DemoContext ctx)
        {
            for (int i = 0; i < 4; i++)
            {
                Vector3 d = dirs[i];
                Vector3 r = Vector3.Cross(Vector3.up, d);
                // Pole at the right side of the incoming lane, before the stop line, facing the incoming drivers.
                Vector3 pos = c + d * (StopDistance + 0.5f) - r * (RoadHalfWidth + 1f);
                int group = (i % 2 == 0) ? 0 : 1;
                int pedGroup = (i % 2 == 0) ? 3 : 2;
                DefaultSignalFactory.Create(ctx.Signal, group, pedGroup, pos, Quaternion.LookRotation(d, Vector3.up), visuals);
            }
        }

        static void BuildGround(Transform visuals, Vector3 c)
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.SetParent(visuals, false);
            ground.transform.position = c + new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(2f * ArmLength + 60f, 1f, 2f * ArmLength + 60f);
            ground.GetComponent<Renderer>().sharedMaterial = DefaultMaterials.Get(new Color(0.35f, 0.5f, 0.3f));

            var pad = PrimitiveBuilder.Part(PrimitiveType.Cube, "Intersection Pad", visuals, Vector3.zero, new Vector3(2f * StopDistance, 0.02f, 2f * StopDistance), new Color(0.22f, 0.22f, 0.24f));
            pad.transform.position = c + Vector3.up * 0.005f;
        }

        static void BuildRoadVisual(Transform visuals, Vector3 c, Vector3 d, string name)
        {
            Vector3 r = Vector3.Cross(Vector3.up, d);
            var rot = Quaternion.LookRotation(d, Vector3.up);
            float len = ArmLength - StopDistance + 8f;
            Vector3 mid = c + d * (StopDistance + len * 0.5f);
            var road = PrimitiveBuilder.Part(PrimitiveType.Cube, $"Road {name}", visuals, Vector3.zero, new Vector3(2f * RoadHalfWidth, 0.02f, len), new Color(0.22f, 0.22f, 0.24f));
            road.transform.SetPositionAndRotation(mid + Vector3.up * 0.005f, rot);
            var line = PrimitiveBuilder.Part(PrimitiveType.Cube, $"Center Line {name}", visuals, Vector3.zero, new Vector3(0.15f, 0.02f, len), new Color(0.95f, 0.8f, 0.2f));
            line.transform.SetPositionAndRotation(mid + Vector3.up * 0.012f, rot);
            var stop = PrimitiveBuilder.Part(PrimitiveType.Cube, $"Stop Line {name}", visuals, Vector3.zero, new Vector3(RoadHalfWidth, 0.02f, 0.4f), Color.white);
            stop.transform.SetPositionAndRotation(c + d * StopDistance - r * LaneOffset + Vector3.up * 0.014f, rot);
            foreach (float side in new[] { -1f, 1f })
            {
                var walk = PrimitiveBuilder.Part(PrimitiveType.Cube, $"Sidewalk {name}", visuals, Vector3.zero, new Vector3(SidewalkWidth, 0.1f, ArmLength - CrosswalkDistance + 8f), new Color(0.6f, 0.6f, 0.6f));
                walk.transform.SetPositionAndRotation(c + d * ((ArmLength + CrosswalkDistance) * 0.5f) + r * side * SidewalkOffset + Vector3.up * 0.02f, rot);
            }
        }

        static void BuildCrosswalkVisual(Transform visuals, Vector3 c, Vector3 d, Vector3 r, string name)
        {
            if (visuals == null) return;
            var rot = Quaternion.LookRotation(d, Vector3.up);
            for (float x = -RoadHalfWidth + 0.4f; x < RoadHalfWidth; x += 0.9f)
            {
                var s = PrimitiveBuilder.Part(PrimitiveType.Cube, $"Zebra {name}", visuals, Vector3.zero, new Vector3(0.5f, 0.02f, 3f), Color.white);
                s.transform.SetPositionAndRotation(c + d * CrosswalkDistance + r * x + Vector3.up * 0.013f, rot);
            }
        }

        static GameObject BuildDriver(Transform root, Vector3 c)
        {
            var car = DefaultVehicleFactory.Create("Player Car (Demo)");
            Object.DestroyImmediate(car.GetComponent<VehicleVisuals>());
            Object.DestroyImmediate(car.GetComponent<TrafficVehicle>());
            Object.DestroyImmediate(car.GetComponent<RandomTint>());
            car.transform.SetParent(root, false);
            // South arm, incoming lane (driving north toward the intersection).
            car.transform.SetPositionAndRotation(c + new Vector3(LaneOffset, -0.05f, -45f), Quaternion.LookRotation(Vector3.forward));
            foreach (var rend in car.GetComponentsInChildren<Renderer>())
                if (rend.name == "Body" || rend.name == "Cabin") rend.sharedMaterial = DefaultMaterials.Get(new Color(0.1f, 0.8f, 0.9f));
            var rb = car.GetComponent<Rigidbody>();
            rb.isKinematic = false;
            car.AddComponent<DemoDriver>();
            car.AddComponent<TrafficObserver>();
            car.AddComponent<DriverMonitor>();

            var cam = Camera.main;
            if (cam == null)
            {
                // Child of the demo root so it is cleaned up together with the demo.
                var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
                camGo.transform.SetParent(root, false);
                cam = camGo.AddComponent<Camera>();
            }
            if (!cam.TryGetComponent(out DemoFollowCamera follow)) follow = cam.gameObject.AddComponent<DemoFollowCamera>();
            follow.target = car.transform;
            cam.transform.position = car.transform.TransformPoint(follow.offset);
            car.GetComponent<TrafficObserver>().viewCamera = cam;
            return car;
        }
    }
}
