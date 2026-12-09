using System.Collections.Generic;
using System.IO;
using CachacosInteractive.Traffic.Defaults;
using CachacosInteractive.Traffic.Pedestrians;
using CachacosInteractive.Traffic.Vehicles;
using UnityEditor;
using UnityEngine;

namespace CachacosInteractive.Traffic.Editor
{
    /// <summary>Saves the procedural default content as editable assets (prefabs, materials, profiles).</summary>
    public static class DefaultAssetPersistence
    {
        public const string DefaultFolder = "Assets/CachacosTraffic/Generated";

        public struct Result
        {
            public string VehiclePrefabPath;
            public string PedestrianPrefabPath;
            public string TrafficLightPrefabPath;
            public string VehicleProfilePath;
            public string PedestrianProfilePath;
            public string SignalPlanPath;
            public string SettingsPath;
        }

        public static Result CreateDefaultPrefabs(string folder = DefaultFolder)
        {
            EnsureFolder(folder);
            EnsureFolder(folder + "/Materials");
            var result = new Result();

            result.VehicleProfilePath = SaveAsset(VehicleProfileAsset(), folder + "/VehicleProfile.asset");
            result.PedestrianProfilePath = SaveAsset(PedestrianProfileAsset(), folder + "/PedestrianProfile.asset");
            result.SignalPlanPath = SaveAsset(SignalPlan.CreateDefault(), folder + "/SignalPlan_4Way.asset");
            result.SettingsPath = SaveAsset(ScriptableObject.CreateInstance<TrafficSettings>(), folder + "/TrafficSettings.asset");

            var car = DefaultVehicleFactory.Create("Car (Default)");
            car.GetComponent<TrafficVehicle>().Profile = AssetDatabase.LoadAssetAtPath<VehicleProfile>(result.VehicleProfilePath);
            result.VehiclePrefabPath = SavePrefab(car, folder);

            var ped = DefaultPedestrianFactory.Create("Pedestrian (Default)");
            ped.GetComponent<Pedestrian>().Profile = AssetDatabase.LoadAssetAtPath<PedestrianProfile>(result.PedestrianProfilePath);
            result.PedestrianPrefabPath = SavePrefab(ped, folder);

            var light = DefaultSignalFactory.Create(null, 0, 2, Vector3.zero, Quaternion.identity, null);
            light.name = "Traffic Light (Default)";
            result.TrafficLightPrefabPath = SavePrefab(light, folder);

            AssetDatabase.SaveAssets();
            return result;
        }

        static VehicleProfile VehicleProfileAsset()
        {
            var p = VehicleProfile.CreateDefault();
            p.hideFlags = HideFlags.None;
            return p;
        }

        static PedestrianProfile PedestrianProfileAsset()
        {
            var p = PedestrianProfile.CreateDefault();
            p.hideFlags = HideFlags.None;
            return p;
        }

        static string SaveAsset(Object asset, string path)
        {
            path = AssetDatabase.GenerateUniqueAssetPath(path);
            AssetDatabase.CreateAsset(asset, path);
            return path;
        }

        static string SavePrefab(GameObject go, string folder)
        {
            PersistMaterials(go, folder + "/Materials");
            string path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{go.name}.prefab");
            PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return path;
        }

        /// <summary>Saves every in-memory material used under <paramref name="root"/> as an asset (shared by name).</summary>
        public static void PersistMaterials(GameObject root, string folder)
        {
            EnsureFolder(folder);
            var saved = new Dictionary<string, Material>();
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                var mats = r.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < mats.Length; i++)
                {
                    var m = mats[i];
                    if (m == null || AssetDatabase.Contains(m)) continue;
                    if (!saved.TryGetValue(m.name, out var asset))
                    {
                        string path = $"{folder}/{m.name}.mat";
                        asset = AssetDatabase.LoadAssetAtPath<Material>(path);
                        if (asset == null)
                        {
                            asset = new Material(m);
                            AssetDatabase.CreateAsset(asset, path);
                        }
                        saved[m.name] = asset;
                    }
                    mats[i] = asset;
                    changed = true;
                }
                if (changed) r.sharedMaterials = mats;
            }
        }

        public static void EnsureFolder(string folder)
        {
            folder = folder.Replace('\\', '/').TrimEnd('/');
            if (AssetDatabase.IsValidFolder(folder)) return;
            string parent = Path.GetDirectoryName(folder)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }
    }
}
