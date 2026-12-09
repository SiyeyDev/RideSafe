using CachacosInteractive.Traffic.Defaults;
using CachacosInteractive.Traffic.Pedestrians;
using NUnit.Framework;
using UnityEngine;

namespace CachacosInteractive.Traffic.Tests
{
    public class DemoBuildTests
    {
        [Test]
        public void Demo_Builds_ValidNetwork()
        {
            var root = new GameObject("demo");
            try
            {
                var ctx = DemoBuilder.Build(root.transform, spawnDriver: false);
                Assert.GreaterOrEqual(ctx.Lanes.Count, 8);
                Assert.Greater(ctx.Intersection.Connectors.Count, 0);
                var errors = NetworkValidator.Validate(ctx.Lanes).FindAll(s => s.StartsWith("ERROR"));
                Assert.IsEmpty(errors, string.Join("\n", errors));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void Demo_Crosswalks_CrossLanesAndHaveSignals()
        {
            var root = new GameObject("demo");
            try
            {
                var ctx = DemoBuilder.Build(root.transform, spawnDriver: false);
                Assert.AreEqual(4, ctx.Crosswalks.Count);
                foreach (var cw in ctx.Crosswalks)
                {
                    Assert.Greater(cw.crossedLanes.Count, 0, cw.name);
                    Assert.IsNotNull(cw.signal, cw.name);
                    Assert.Greater(cw.Walk.connections.Count, 0, cw.name);
                }
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void Demo_IncomingLanesHaveSignalStopLines()
        {
            var root = new GameObject("demo");
            try
            {
                var ctx = DemoBuilder.Build(root.transform, spawnDriver: false);
                int signalled = 0;
                foreach (var l in ctx.Lanes) if (l.stopLine.enabled && l.stopLine.signal != null) signalled++;
                Assert.AreEqual(4, signalled);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void DefaultFactories_CreateWorkingTemplates()
        {
            var car = DefaultVehicleFactory.Create();
            var ped = DefaultPedestrianFactory.Create();
            try
            {
                Assert.IsNotNull(car.GetComponent<Vehicles.TrafficVehicle>());
                Assert.IsNotNull(car.GetComponent<Collider>());
                Assert.AreEqual(1, car.GetComponentsInChildren<Collider>(true).Length, "only the root collider should remain");
                Assert.IsNotNull(ped.GetComponent<Pedestrian>());
                Assert.AreEqual(1, ped.GetComponentsInChildren<Collider>(true).Length, "only the root collider should remain");
                foreach (var r in car.GetComponentsInChildren<Renderer>()) Assert.IsNotNull(r.sharedMaterial, r.name);
            }
            finally
            {
                Object.DestroyImmediate(car);
                Object.DestroyImmediate(ped);
            }
        }
    }
}
