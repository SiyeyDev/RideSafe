using UnityEngine;

namespace CachacosInteractive.Traffic.Defaults
{
    /// <summary>Gives each spawned default car/pedestrian a random color (MaterialPropertyBlock, no new materials).</summary>
    [AddComponentMenu("Cachacos Traffic/Defaults/Random Tint")]
    public class RandomTint : MonoBehaviour
    {
        public Renderer[] renderers = new Renderer[0];
        public Color[] palette = new Color[0];

        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly int ColorId = Shader.PropertyToID("_Color");
        MaterialPropertyBlock _block;

        void OnEnable()
        {
            if (palette == null || palette.Length == 0) return;
            _block ??= new MaterialPropertyBlock();
            var c = palette[Random.Range(0, palette.Length)];
            foreach (var r in renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(_block);
                _block.SetColor(BaseColor, c);
                _block.SetColor(ColorId, c);
                r.SetPropertyBlock(_block);
            }
        }
    }
}
