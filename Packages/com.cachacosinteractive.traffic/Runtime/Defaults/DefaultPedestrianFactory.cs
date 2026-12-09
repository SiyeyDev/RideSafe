using CachacosInteractive.Traffic.Pedestrians;
using UnityEngine;

namespace CachacosInteractive.Traffic.Defaults
{
    /// <summary>Builds the procedural default pedestrian (mannequin of primitives with procedural walk).</summary>
    public static class DefaultPedestrianFactory
    {
        /// <summary>Creates an active default pedestrian (pivot at the feet, +Z forward).</summary>
        public static GameObject Create(string name = "Pedestrian (Default)")
        {
            var root = new GameObject(name);
            var rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.mass = 70f;
            var cap = root.AddComponent<CapsuleCollider>();
            cap.height = 1.8f;
            cap.radius = 0.28f;
            cap.center = new Vector3(0f, 0.9f, 0f);

            var t = root.transform;
            var skin = new Color(0.85f, 0.68f, 0.55f);
            var shirt = new Color(0.2f, 0.45f, 0.8f);
            var pants = new Color(0.2f, 0.2f, 0.25f);

            var torso = PrimitiveBuilder.Part(PrimitiveType.Cube, "Torso", t, new Vector3(0f, 1.18f, 0f), new Vector3(0.42f, 0.6f, 0.24f), shirt);
            PrimitiveBuilder.Part(PrimitiveType.Sphere, "Head", t, new Vector3(0f, 1.62f, 0f), new Vector3(0.24f, 0.26f, 0.24f), skin);

            var legL = PrimitiveBuilder.Pivot("Leg L", t, new Vector3(-0.11f, 0.88f, 0f));
            var legR = PrimitiveBuilder.Pivot("Leg R", t, new Vector3(0.11f, 0.88f, 0f));
            var legLMesh = PrimitiveBuilder.Part(PrimitiveType.Cube, "Mesh", legL, new Vector3(0f, -0.44f, 0f), new Vector3(0.15f, 0.88f, 0.16f), pants);
            var legRMesh = PrimitiveBuilder.Part(PrimitiveType.Cube, "Mesh", legR, new Vector3(0f, -0.44f, 0f), new Vector3(0.15f, 0.88f, 0.16f), pants);

            var armL = PrimitiveBuilder.Pivot("Arm L", t, new Vector3(-0.28f, 1.44f, 0f));
            var armR = PrimitiveBuilder.Pivot("Arm R", t, new Vector3(0.28f, 1.44f, 0f));
            var armLMesh = PrimitiveBuilder.Part(PrimitiveType.Cube, "Mesh", armL, new Vector3(0f, -0.3f, 0f), new Vector3(0.11f, 0.6f, 0.11f), shirt);
            var armRMesh = PrimitiveBuilder.Part(PrimitiveType.Cube, "Mesh", armR, new Vector3(0f, -0.3f, 0f), new Vector3(0.11f, 0.6f, 0.11f), shirt);

            root.AddComponent<PathMotor>();
            root.AddComponent<Pedestrian>();
            var anim = root.AddComponent<ProceduralWalkAnimator>();
            anim.leftLeg = legL; anim.rightLeg = legR; anim.leftArm = armL; anim.rightArm = armR;

            var shirtTint = root.AddComponent<RandomTint>();
            shirtTint.renderers = new[] { torso.GetComponent<Renderer>(), armLMesh.GetComponent<Renderer>(), armRMesh.GetComponent<Renderer>() };
            shirtTint.palette = new[]
            {
                new Color(0.2f, 0.45f, 0.8f), new Color(0.8f, 0.2f, 0.2f), new Color(0.95f, 0.95f, 0.95f),
                new Color(0.2f, 0.6f, 0.3f), new Color(0.95f, 0.7f, 0.1f), new Color(0.5f, 0.3f, 0.6f)
            };
            var pantsTint = root.AddComponent<RandomTint>();
            pantsTint.renderers = new[] { legLMesh.GetComponent<Renderer>(), legRMesh.GetComponent<Renderer>() };
            pantsTint.palette = new[] { new Color(0.2f, 0.2f, 0.25f), new Color(0.15f, 0.25f, 0.45f), new Color(0.45f, 0.35f, 0.25f) };
            return root;
        }

        static GameObject s_Template;

        public static GameObject Template
        {
            get
            {
                if (s_Template != null) return s_Template;
                s_Template = Create();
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
