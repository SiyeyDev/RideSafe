using UnityEngine;

namespace CachacosInteractive.Traffic.Defaults
{
    /// <summary>Builds a procedural traffic-light pole with a vehicle head and an optional pedestrian head.</summary>
    public static class DefaultSignalFactory
    {
        /// <param name="facing">Rotation whose +Z points TOWARD the drivers that must see the light.</param>
        /// <param name="pedestrianGroup">-1 = no pedestrian head.</param>
        public static GameObject Create(SignalController controller, int vehicleGroup, int pedestrianGroup,
            Vector3 position, Quaternion facing, Transform parent)
        {
            var root = new GameObject($"Traffic Light (group {vehicleGroup})");
            root.transform.SetParent(parent, false);
            root.transform.SetPositionAndRotation(position, facing);
            var t = root.transform;
            var dark = new Color(0.12f, 0.12f, 0.12f);

            var pole = PrimitiveBuilder.Part(PrimitiveType.Cylinder, "Pole", t, new Vector3(0f, 1.75f, 0f), new Vector3(0.15f, 1.75f, 0.15f), new Color(0.3f, 0.3f, 0.32f));
            var col = pole.AddComponent<CapsuleCollider>();
            col.radius = 0.5f;

            var housing = PrimitiveBuilder.Part(PrimitiveType.Cube, "Housing", t, new Vector3(0f, 3.4f, 0.1f), new Vector3(0.4f, 1.1f, 0.3f), dark);
            _ = housing;
            var head = root.AddComponent<SignalHead>();
            head.controller = controller;
            head.group = vehicleGroup;
            head.red = Lamp(t, "Red", new Vector3(0f, 3.75f, 0.26f), Color.red);
            head.yellow = Lamp(t, "Yellow", new Vector3(0f, 3.4f, 0.26f), new Color(1f, 0.75f, 0f));
            head.green = Lamp(t, "Green", new Vector3(0f, 3.05f, 0.26f), new Color(0.1f, 1f, 0.3f));

            if (pedestrianGroup >= 0)
            {
                var pedRoot = new GameObject("Pedestrian Head").transform;
                pedRoot.SetParent(t, false);
                pedRoot.localPosition = new Vector3(0f, 2.3f, 0f);
                pedRoot.localRotation = Quaternion.Euler(0f, 90f, 0f);
                PrimitiveBuilder.Part(PrimitiveType.Cube, "Housing", pedRoot, Vector3.zero, new Vector3(0.3f, 0.5f, 0.2f), dark);
                var ped = pedRoot.gameObject.AddComponent<SignalHead>();
                ped.controller = controller;
                ped.group = pedestrianGroup;
                ped.walk = Lamp(pedRoot, "Walk", new Vector3(0f, -0.1f, 0.11f), new Color(0.9f, 0.95f, 1f), 0.16f);
                ped.dontWalk = Lamp(pedRoot, "DontWalk", new Vector3(0f, 0.12f, 0.11f), new Color(1f, 0.4f, 0f), 0.16f);
            }
            return root;
        }

        static GameObject Lamp(Transform parent, string name, Vector3 pos, Color c, float size = 0.26f)
        {
            var go = PrimitiveBuilder.Part(PrimitiveType.Sphere, name, parent, pos, new Vector3(size, size, 0.1f), c, true);
            go.SetActive(false);
            return go;
        }
    }
}
