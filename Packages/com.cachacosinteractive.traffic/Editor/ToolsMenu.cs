using System.Collections.Generic;
using CachacosInteractive.Traffic.Defaults;
using CachacosInteractive.Traffic.Evaluation;
using CachacosInteractive.Traffic.Pedestrians;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CachacosInteractive.Traffic.Editor
{
    /// <summary>Menu Tools/Cachacos Traffic/... — one-click actions for setup, authoring and validation.</summary>
    public static class ToolsMenu
    {
        public const string DemoScenePath = "Assets/CachacosTraffic/Demo/CachacosTrafficDemo.unity";
        const string Menu = "Tools/Cachacos Traffic/";

        // ---------------------------------------------------------------- Demo

        [MenuItem(Menu + "Create Demo Scene", false, 0)]
        public static void CreateDemoScene()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            BuildDemoSceneAsset(DemoScenePath);
            Debug.Log($"[Cachacos Traffic] Escena demo creada en {DemoScenePath}. Pulsa Play.");
        }

        /// <summary>Batch-mode entry point: Unity -batchmode -executeMethod CachacosInteractive.Traffic.Editor.ToolsMenu.CreateDemoSceneBatch -quit</summary>
        public static void CreateDemoSceneBatch() => BuildDemoSceneAsset(DemoScenePath);

        /// <summary>
        /// Creates a new scene (replacing the open one, which must be saved first) with camera, light and a
        /// DemoBuilder that builds the demo on Play, saves it at <paramref name="path"/> and leaves it open.
        /// </summary>
        public static void BuildDemoSceneAsset(string path)
        {
            DefaultAssetPersistence.EnsureFolder(System.IO.Path.GetDirectoryName(path)?.Replace('\\', '/'));
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cam = new GameObject("Main Camera") { tag = "MainCamera" };
            cam.AddComponent<Camera>();
            cam.transform.SetPositionAndRotation(new Vector3(0f, 25f, -45f), Quaternion.Euler(30f, 0f, 0f));
            var light = new GameObject("Directional Light");
            var l = light.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = 1.1f;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var demo = new GameObject("Cachacos Traffic Demo");
            var builder = demo.AddComponent<DemoBuilder>();
            builder.buildOnStart = true;
            builder.spawnDriver = true;

            EditorSceneManager.SaveScene(scene, path);
            AssetDatabase.Refresh();
        }

        [MenuItem(Menu + "Create Default Prefabs", false, 1)]
        public static void CreateDefaultPrefabs()
        {
            var r = DefaultAssetPersistence.CreateDefaultPrefabs();
            Debug.Log($"[Cachacos Traffic] Prefabs y perfiles creados en {DefaultAssetPersistence.DefaultFolder}.");
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(r.VehiclePrefabPath);
        }

        // ---------------------------------------------------------------- Player

        [MenuItem(Menu + "Setup Player Vehicle (Selected)", false, 20)]
        static void SetupSelected()
        {
            if (Selection.activeGameObject == null)
            {
                EditorUtility.DisplayDialog("Cachacos Traffic", "Selecciona el GameObject del vehículo del jugador.", "OK");
                return;
            }
            SetupPlayerVehicle(Selection.activeGameObject);
        }

        [MenuItem(Menu + "Setup Player Vehicle (Selected)", true)]
        static bool SetupSelectedValidate() => Selection.activeGameObject != null;

        /// <summary>
        /// Adds TrafficObserver + DriverMonitor to the object that holds the player's Rigidbody (the selected object or its
        /// nearest parent with a Rigidbody). Idempotent.
        /// </summary>
        public static GameObject SetupPlayerVehicle(GameObject selected)
        {
            var rb = selected.GetComponentInParent<Rigidbody>();
            var target = rb != null ? rb.gameObject : selected;
            if (rb == null)
                Debug.LogWarning("[Cachacos Traffic] El vehículo del jugador no tiene Rigidbody: DriverMonitor no podrá detectar colisiones.", selected);
            if (target.GetComponent<TrafficObserver>() == null) Undo.AddComponent<TrafficObserver>(target);
            if (target.GetComponent<DriverMonitor>() == null) Undo.AddComponent<DriverMonitor>(target);
            EditorGUIUtility.PingObject(target);
            return target;
        }

        // ---------------------------------------------------------------- Network

        [MenuItem(Menu + "Network/Auto-connect Lanes", false, 40)]
        public static void AutoConnectLanes()
        {
            var lanes = SceneQueries.AllLanes();
            foreach (var l in lanes) Undo.RecordObject(l, "Auto Connect Lanes");
            Debug.Log($"[Cachacos Traffic] {LaneAutoConnector.ConnectAll(lanes)} conexiones nuevas entre carriles.");
        }

        [MenuItem(Menu + "Network/Generate All Intersections", false, 41)]
        public static void GenerateAllIntersections()
        {
            foreach (var ix in SceneQueries.AllIntersections()) IntersectionEditor.Generate(ix);
        }

        [MenuItem(Menu + "Network/Connect Pedestrian Network", false, 42)]
        public static void ConnectPedestrianNetwork()
        {
            var paths = SceneQueries.AllWalkPaths();
            foreach (var p in paths) Undo.RecordObject(p, "Connect Pedestrian Network");
            int links = WalkPathAutoConnector.ConnectAll(paths);
            var lanes = SceneQueries.AllLanes();
            foreach (var cw in SceneQueries.AllCrosswalks())
            {
                Undo.RecordObject(cw, "Detect Crossed Lanes");
                cw.AutoDetectLanes(lanes);
            }
            Debug.Log($"[Cachacos Traffic] {links} conexiones nuevas entre veredas; carriles de cruces detectados.");
        }

        [MenuItem(Menu + "Validate Open Scene", false, 60)]
        static void ValidateMenu() => ValidateOpenScene(true);

        /// <summary>Validates lanes, crosswalks, spawners and the player setup in the open scenes.</summary>
        public static List<string> ValidateOpenScene(bool logToConsole)
        {
            var report = NetworkValidator.Validate(SceneQueries.AllLanes());
            foreach (var cw in SceneQueries.AllCrosswalks())
                if (cw.crossedLanes.Count == 0) report.Add($"WARNING: crosswalk '{cw.name}' has no crossed lanes (vehicles will not yield).");
            foreach (var w in SceneQueries.AllWalkPaths())
                if (w.connections.Count == 0) report.Add($"WARNING: walk path '{w.name}' has no connections (pedestrians will turn around at its ends).");
            if (Object.FindObjectsByType<TrafficObserver>(FindObjectsSortMode.None).Length == 0)
                report.Add("WARNING: no TrafficObserver in the scene: spawners will fill the whole network and never despawn by distance.");
            if (Object.FindObjectsByType<DriverMonitor>(FindObjectsSortMode.None).Length == 0)
                report.Add("WARNING: no DriverMonitor in the scene: no driver evaluation events will be raised.");
            if (SceneQueries.AllLanes().Count == 0)
                report.Add("ERROR: the scene has no TrafficLane.");

            if (logToConsole)
            {
                if (report.Count == 0) Debug.Log("[Cachacos Traffic] Validación OK: sin errores ni advertencias.");
                foreach (var line in report)
                    if (line.StartsWith("ERROR")) Debug.LogError("[Cachacos Traffic] " + line);
                    else Debug.LogWarning("[Cachacos Traffic] " + line);
            }
            return report;
        }
    }
}
