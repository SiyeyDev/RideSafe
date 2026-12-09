using UnityEngine;

namespace CachacosInteractive.Traffic.Defaults
{
    /// <summary>Helpers to build models out of Unity primitives without leaving their colliders behind.</summary>
    public static class PrimitiveBuilder
    {
        public static GameObject Part(PrimitiveType type, string name, Transform parent, Vector3 localPos, Vector3 localScale,
            Color color, bool emissive = false, Quaternion? localRot = null)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            var col = go.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot ?? Quaternion.identity;
            go.transform.localScale = localScale;
            go.GetComponent<Renderer>().sharedMaterial = DefaultMaterials.Get(color, emissive);
            return go;
        }

        public static Transform Pivot(string name, Transform parent, Vector3 localPos)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = localPos;
            return t;
        }

        public static Color RandomCarColor()
        {
            Color[] palette =
            {
                new Color(0.8f, 0.1f, 0.1f), new Color(0.1f, 0.3f, 0.8f), new Color(0.9f, 0.9f, 0.9f),
                new Color(0.15f, 0.15f, 0.15f), new Color(0.95f, 0.75f, 0.1f), new Color(0.2f, 0.6f, 0.3f),
                new Color(0.55f, 0.55f, 0.6f)
            };
            return palette[Random.Range(0, palette.Length)];
        }
    }
}
