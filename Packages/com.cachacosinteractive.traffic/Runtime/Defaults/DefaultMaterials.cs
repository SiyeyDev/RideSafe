using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic.Defaults
{
    /// <summary>
    /// Creates simple colored materials that work in Built-in, URP and HDRP: the base is the default material of the
    /// active render pipeline (taken from a temporary primitive), so no shader lookup by name is needed.
    /// </summary>
    public static class DefaultMaterials
    {
        static readonly Dictionary<(Color32, bool), Material> s_Cache = new Dictionary<(Color32, bool), Material>();
        static Material s_Base;
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int ColorId = Shader.PropertyToID("_Color");
        static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
        static readonly int EmissiveColor = Shader.PropertyToID("_EmissiveColor");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            s_Cache.Clear();
            s_Base = null;
        }

        static Material Base
        {
            get
            {
                if (s_Base != null) return s_Base;
                var probe = GameObject.CreatePrimitive(PrimitiveType.Cube);
                var mat = probe.GetComponent<Renderer>().sharedMaterial;
                Object.DestroyImmediate(probe);
                if (mat == null)
                {
                    var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("HDRP/Lit") ??
                                 Shader.Find("Standard") ?? Shader.Find("Unlit/Color");
                    mat = new Material(shader);
                }
                s_Base = mat;
                return s_Base;
            }
        }

        /// <summary>Cached material of the given color. Emissive materials glow (used for lights).</summary>
        public static Material Get(Color color, bool emissive = false)
        {
            var key = ((Color32)color, emissive);
            if (s_Cache.TryGetValue(key, out var m) && m != null) return m;
            m = new Material(Base) { name = $"CachacosTraffic_{ColorUtility.ToHtmlStringRGB(color)}{(emissive ? "_E" : "")}" };
            if (m.HasProperty(BaseColor)) m.SetColor(BaseColor, color);
            if (m.HasProperty(ColorId)) m.SetColor(ColorId, color);
            if (emissive)
            {
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                if (m.HasProperty(EmissionColor)) m.SetColor(EmissionColor, color * 2f);
                if (m.HasProperty(EmissiveColor)) m.SetColor(EmissiveColor, color * 2f);
            }
            s_Cache[key] = m;
            return m;
        }

        /// <summary>All materials created so far (used by the editor to save them as assets).</summary>
        public static IEnumerable<Material> All => s_Cache.Values;
    }
}
