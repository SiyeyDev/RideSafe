using CachacosInteractive.Traffic.Defaults;
using CachacosInteractive.Traffic.Pedestrians;
using CachacosInteractive.Traffic.Vehicles;
using UnityEditor;
using UnityEngine;

namespace CachacosInteractive.Traffic.Editor
{
    /// <summary>GameObject/Cachacos Traffic/... creation menu (also in the Hierarchy right-click menu).</summary>
    public static class CreateMenu
    {
        const string Menu = "GameObject/Cachacos Traffic/";

        static GameObject Create(string name, MenuCommand cmd)
        {
            var go = new GameObject(name);
            GameObjectUtility.SetParentAndAlign(go, cmd.context as GameObject);
            if (cmd.context == null && SceneView.lastActiveSceneView != null)
                go.transform.position = SceneView.lastActiveSceneView.pivot;
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            Selection.activeGameObject = go;
            return go;
        }

        [MenuItem(Menu + "Traffic Network", false, 10)]
        static void Network(MenuCommand c) => Create("Traffic Network", c).AddComponent<TrafficNetwork>();

        [MenuItem(Menu + "Traffic Lane", false, 11)]
        static void Lane(MenuCommand c) => Create("Traffic Lane", c).AddComponent<TrafficLane>();

        [MenuItem(Menu + "Intersection", false, 12)]
        static void Intersection(MenuCommand c) => Create("Intersection", c).AddComponent<Intersection>();

        [MenuItem(Menu + "Signal Controller", false, 13)]
        static void Signal(MenuCommand c) => Create("Signal Controller", c).AddComponent<SignalController>();

        [MenuItem(Menu + "Traffic Light (Default Model)", false, 14)]
        static void TrafficLight(MenuCommand c)
        {
            var parent = cmdParent(c);
            var ctrl = parent != null ? parent.GetComponentInParent<SignalController>() : Object.FindFirstObjectByType<SignalController>();
            var pos = SceneView.lastActiveSceneView != null ? SceneView.lastActiveSceneView.pivot : Vector3.zero;
            var go = DefaultSignalFactory.Create(ctrl, 0, 2, pos, Quaternion.identity, parent != null ? parent.transform : null);
            Undo.RegisterCreatedObjectUndo(go, "Create Traffic Light");
            Selection.activeGameObject = go;
        }

        static GameObject cmdParent(MenuCommand c) => c.context as GameObject;

        [MenuItem(Menu + "Walk Path (Sidewalk)", false, 30)]
        static void Walk(MenuCommand c) => Create("Walk Path", c).AddComponent<WalkPath>();

        [MenuItem(Menu + "Crosswalk", false, 31)]
        static void Crosswalk(MenuCommand c)
        {
            var go = Create("Crosswalk", c);
            var w = go.AddComponent<WalkPath>();
            w.width = 3f;
            w.SetWorldPoints(new[] { go.transform.position - go.transform.right * 6f, go.transform.position + go.transform.right * 6f });
            go.AddComponent<Crosswalk>();
        }

        [MenuItem(Menu + "Vehicle Spawner", false, 50)]
        static void VehicleSpawner(MenuCommand c) => Create("Vehicle Spawner", c).AddComponent<VehicleSpawner>();

        [MenuItem(Menu + "Pedestrian Spawner", false, 51)]
        static void PedestrianSpawner(MenuCommand c) => Create("Pedestrian Spawner", c).AddComponent<PedestrianSpawner>();

        [MenuItem(Menu + "Traffic Event Relay", false, 70)]
        static void Relay(MenuCommand c) => Create("Traffic Event Relay", c).AddComponent<TrafficEventRelay>();

        [MenuItem(Menu + "Traffic Event Logger (debug)", false, 71)]
        static void Logger(MenuCommand c) => Create("Traffic Event Logger", c).AddComponent<TrafficEventLogger>();
    }
}
