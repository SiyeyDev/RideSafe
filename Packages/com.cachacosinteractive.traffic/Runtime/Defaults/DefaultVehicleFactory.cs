using System.Collections.Generic;
using CachacosInteractive.Traffic.Vehicles;
using UnityEngine;

namespace CachacosInteractive.Traffic.Defaults
{
    /// <summary>Builds the procedural default car (boxes + cylinder wheels) with all traffic components wired.</summary>
    public static class DefaultVehicleFactory
    {
        public const float Length = 4.3f;
        public const float Width = 1.8f;

        /// <summary>Creates an active default car GameObject (pivot bottom-center, +Z forward).</summary>
        public static GameObject Create(string name = "Car (Default)")
        {
            var root = new GameObject(name);
            var rb = root.AddComponent<Rigidbody>();
            rb.mass = 1200f;
            rb.isKinematic = true;
            var box = root.AddComponent<BoxCollider>();
            box.size = new Vector3(Width, 1.4f, Length);
            box.center = new Vector3(0f, 0.8f, 0f);

            Color paint = PrimitiveBuilder.RandomCarColor();
            var t = root.transform;
            var body = PrimitiveBuilder.Part(PrimitiveType.Cube, "Body", t, new Vector3(0f, 0.65f, 0f), new Vector3(Width, 0.6f, Length), paint);
            var cabin = PrimitiveBuilder.Part(PrimitiveType.Cube, "Cabin", t, new Vector3(0f, 1.2f, -0.2f), new Vector3(1.6f, 0.55f, 2.2f), paint);
            PrimitiveBuilder.Part(PrimitiveType.Cube, "Windshield", t, new Vector3(0f, 1.2f, 0.92f), new Vector3(1.5f, 0.45f, 0.05f), new Color(0.15f, 0.2f, 0.25f));

            // TrafficVehicle first: VehicleVisuals requires it (RequireComponent would otherwise add it implicitly).
            var vehicle = root.AddComponent<TrafficVehicle>();
            vehicle.length = Length;
            vehicle.width = Width;

            var visuals = root.AddComponent<VehicleVisuals>();
            visuals.wheelRadius = 0.35f;
            visuals.wheelSpinAxis = Vector3.up; // cylinder axle is its local Y
            visuals.wheels = new List<VehicleVisuals.Wheel>();
            var wheelRot = Quaternion.Euler(0f, 0f, 90f);
            float x = Width * 0.5f - 0.1f, z = Length * 0.5f - 0.8f;
            foreach (var (n, pos, steer) in new[]
                     {
                         ("Wheel FL", new Vector3(-x, 0.35f, z), true), ("Wheel FR", new Vector3(x, 0.35f, z), true),
                         ("Wheel RL", new Vector3(-x, 0.35f, -z), false), ("Wheel RR", new Vector3(x, 0.35f, -z), false)
                     })
            {
                var w = PrimitiveBuilder.Part(PrimitiveType.Cylinder, n, t, pos, new Vector3(0.7f, 0.12f, 0.7f), new Color(0.08f, 0.08f, 0.08f), false, wheelRot);
                visuals.wheels.Add(new VehicleVisuals.Wheel { transform = w.transform, steer = steer });
            }

            float back = -Length * 0.5f - 0.02f, front = Length * 0.5f + 0.02f;
            visuals.brakeLights = new[]
            {
                PrimitiveBuilder.Part(PrimitiveType.Cube, "Brake L", t, new Vector3(-0.6f, 0.75f, back), new Vector3(0.35f, 0.15f, 0.05f), Color.red, true),
                PrimitiveBuilder.Part(PrimitiveType.Cube, "Brake R", t, new Vector3(0.6f, 0.75f, back), new Vector3(0.35f, 0.15f, 0.05f), Color.red, true)
            };
            var amber = new Color(1f, 0.55f, 0f);
            visuals.leftIndicators = new[]
            {
                PrimitiveBuilder.Part(PrimitiveType.Cube, "Ind FL", t, new Vector3(-0.8f, 0.7f, front), new Vector3(0.15f, 0.12f, 0.05f), amber, true),
                PrimitiveBuilder.Part(PrimitiveType.Cube, "Ind RL", t, new Vector3(-0.85f, 0.75f, back), new Vector3(0.12f, 0.12f, 0.05f), amber, true)
            };
            visuals.rightIndicators = new[]
            {
                PrimitiveBuilder.Part(PrimitiveType.Cube, "Ind FR", t, new Vector3(0.8f, 0.7f, front), new Vector3(0.15f, 0.12f, 0.05f), amber, true),
                PrimitiveBuilder.Part(PrimitiveType.Cube, "Ind RR", t, new Vector3(0.85f, 0.75f, back), new Vector3(0.12f, 0.12f, 0.05f), amber, true)
            };
            foreach (var go in visuals.brakeLights) go.SetActive(false);
            foreach (var go in visuals.leftIndicators) go.SetActive(false);
            foreach (var go in visuals.rightIndicators) go.SetActive(false);

            var tint = root.AddComponent<RandomTint>();
            tint.renderers = new[] { body.GetComponent<Renderer>(), cabin.GetComponent<Renderer>() };
            tint.palette = new[]
            {
                new Color(0.8f, 0.1f, 0.1f), new Color(0.1f, 0.3f, 0.8f), new Color(0.9f, 0.9f, 0.9f),
                new Color(0.15f, 0.15f, 0.15f), new Color(0.95f, 0.75f, 0.1f), new Color(0.2f, 0.6f, 0.3f)
            };

            return root;
        }

        static GameObject s_Template;

        /// <summary>Hidden inactive template used by spawners with an empty prefab list.</summary>
        public static GameObject Template
        {
            get
            {
                if (s_Template != null) return s_Template;
                s_Template = Create("Car (Default)");
                s_Template.SetActive(false);
                s_Template.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSave;
                if (Application.isPlaying) Object.DontDestroyOnLoad(s_Template);
                return s_Template;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => s_Template = null;
    }
}
