using System.IO;
using CachacosInteractive.Traffic.Editor;
using CachacosInteractive.Traffic.Evaluation;
using CachacosInteractive.Traffic.Vehicles;
using CachacosInteractive.Traffic.Pedestrians;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CachacosInteractive.Traffic.Tests
{
    public class EditorToolsTests
    {
        const string Root = "Assets/CachacosTrafficTest";

        [TearDown]
        public void TearDown()
        {
            if (AssetDatabase.IsValidFolder(Root)) AssetDatabase.DeleteAsset(Root);
        }

        [Test]
        public void BuildDemoSceneAsset_SavesSceneWithDemoBuilder()
        {
            string path = Root + "/Demo/Demo.unity";
            ToolsMenu.BuildDemoSceneAsset(path);
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(path), "scene asset not created");
            string text = File.ReadAllText(path);
            StringAssert.Contains("buildOnStart: 1", text);
        }

        [Test]
        public void CreateDefaultPrefabs_SavesPrefabsWithPersistentMaterials()
        {
            var result = DefaultAssetPersistence.CreateDefaultPrefabs(Root + "/Generated");
            var car = AssetDatabase.LoadAssetAtPath<GameObject>(result.VehiclePrefabPath);
            var ped = AssetDatabase.LoadAssetAtPath<GameObject>(result.PedestrianPrefabPath);
            Assert.IsNotNull(car);
            Assert.IsNotNull(ped);
            Assert.IsNotNull(car.GetComponent<TrafficVehicle>());
            Assert.IsNotNull(ped.GetComponent<Pedestrian>());
            foreach (var r in car.GetComponentsInChildren<Renderer>(true))
                Assert.IsTrue(AssetDatabase.Contains(r.sharedMaterial), $"material of {r.name} not saved as asset");
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<VehicleProfile>(result.VehicleProfilePath));
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SignalPlan>(result.SignalPlanPath));
        }

        [Test]
        public void SetupPlayerVehicle_AddsObserverAndMonitor_Idempotent()
        {
            var go = new GameObject("player");
            try
            {
                go.AddComponent<Rigidbody>();
                ToolsMenu.SetupPlayerVehicle(go);
                ToolsMenu.SetupPlayerVehicle(go);
                Assert.AreEqual(1, go.GetComponents<TrafficObserver>().Length);
                Assert.AreEqual(1, go.GetComponents<DriverMonitor>().Length);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void SetupPlayerVehicle_ChildOfRigidbody_PlacesComponentsOnRigidbody()
        {
            var root = new GameObject("player");
            var child = new GameObject("model");
            try
            {
                root.AddComponent<Rigidbody>();
                child.transform.SetParent(root.transform);
                ToolsMenu.SetupPlayerVehicle(child);
                Assert.IsNotNull(root.GetComponent<DriverMonitor>());
                Assert.IsNull(child.GetComponent<DriverMonitor>());
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
