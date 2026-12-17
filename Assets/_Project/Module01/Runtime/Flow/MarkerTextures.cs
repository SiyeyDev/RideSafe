using System;
using System.Collections.Generic;
using UnityEngine;

namespace RideSafe.Module01
{
    /// <summary>
    /// Las texturas del marcador, dibujadas por código porque este ensamblado no alcanza el atlas del
    /// kit (era <c>InspectionMarker.DotTexture</c>).
    /// <para>
    /// Cada trazo lleva tres capas pintadas ya con su color (<see cref="MarkerStyles"/>): el brillo
    /// suave del estado, el borde navy a ambos lados y el trazo claro. Van pintadas y no teñidas
    /// porque un tinte multiplica: aclararía el navy o apagaría el brillo. La imagen se tiñe solo de
    /// blanco con la opacidad del estado (<see cref="MarkerStyles.Tint"/>).
    /// </para>
    /// <para>
    /// La caja de la textura es <see cref="MarkerStyles.RingDiameterMm"/>, brillo incluido. Cada
    /// estado es su propia textura, cacheada: el aro con foco no engorda reescalando, que también
    /// agrandaría el borde.
    /// </para>
    /// </summary>
    public static class MarkerTextures
    {
        /// <summary>Lado de la textura, en píxeles.</summary>
        public const int Size = 192;

        /// <summary>Píxeles de textura por milímetro de marcador.</summary>
        public const float PixelsPerMm = Size / MarkerStyles.RingDiameterMm;

        private static readonly Dictionary<(MarkerGlyph, int, Color, Color), Texture2D> s_Cache =
            new Dictionary<(MarkerGlyph, int, Color, Color), Texture2D>();

        /// <summary>
        /// La textura de un estado. El trazo de la textura es el aparente dividido por la escala, que
        /// el marcador aplica aparte: con foco se ven <see cref="MarkerStyles.FocusStrokeMm"/> a
        /// ×<see cref="MarkerStyles.FocusScale"/>.
        /// </summary>
        public static Texture2D For(MarkerStyle style)
        {
            float strokePx = style.StrokeMm / Mathf.Max(style.Scale, 1e-3f) * PixelsPerMm;
            return style.Glyph == MarkerGlyph.Check
                ? Check(strokePx, style.Ring, style.Glow)
                : Ring(strokePx, style.Ring, style.Glow);
        }

        /// <summary>Aro abierto con el eje en <see cref="MarkerStyles.RingCentreMm"/>.</summary>
        public static Texture2D Ring(float strokePx, Color core, Color glow)
        {
            float radius = MarkerStyles.RingCentreMm * .5f * PixelsPerMm;
            return Cached(MarkerGlyph.OpenRing, strokePx, core, glow, () =>
                Paint("InspectionRing", strokePx * .5f, core, glow, p => Mathf.Abs(p.magnitude - radius)));
        }

        /// <summary>✓ de <see cref="MarkerStyles.CheckWidthMm"/> de ancho, centrado.</summary>
        public static Texture2D Check(float strokePx, Color core, Color glow)
        {
            float w = MarkerStyles.CheckWidthMm * PixelsPerMm;
            // Un trazo corto que baja y uno largo que sube, en la proporción de un ✓ tipográfico.
            Vector2 a = new Vector2(-.50f, .02f) * w, b = new Vector2(-.14f, -.32f) * w, c = new Vector2(.50f, .36f) * w;
            return Cached(MarkerGlyph.Check, strokePx, core, glow, () =>
                Paint("InspectionCheck", strokePx * .5f, core, glow, p => Mathf.Min(ToSegment(p, a, b), ToSegment(p, b, c))));
        }

        private static Texture2D s_Disc;

        /// <summary>Disco blanco y liso de <see cref="MarkerStyles.FillRadiusMm"/>: el relleno lo tiñe y lo recorta.</summary>
        public static Texture2D Disc()
        {
            if (s_Disc != null)
                return s_Disc;
            float radius = MarkerStyles.FillRadiusMm * PixelsPerMm;
            s_Disc = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
            {
                name = "InspectionFill", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave,
            };
            Color[] pixels = new Color[Size * Size];
            Vector2 centre = new Vector2(Size * .5f, Size * .5f);
            for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
                pixels[y * Size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(radius - (new Vector2(x + .5f, y + .5f) - centre).magnitude + .5f));
            s_Disc.SetPixels(pixels);
            s_Disc.Apply();
            return s_Disc;
        }

        private static Texture2D Cached(MarkerGlyph glyph, float strokePx, Color core, Color glow, Func<Texture2D> draw)
        {
            var key = (glyph, Mathf.RoundToInt(strokePx * 100f), core, glow);
            if (!s_Cache.TryGetValue(key, out Texture2D texture) || texture == null)
                s_Cache[key] = texture = draw();
            return texture;
        }

        /// <summary>
        /// El único bucle de píxeles. De fuera hacia dentro: brillo que se apaga en
        /// <see cref="MarkerStyles.GlowMm"/>, borde navy de <see cref="MarkerStyles.OutlineMm"/> y el
        /// trazo claro; todo antialiasado por la distancia al eje del trazo.
        /// </summary>
        private static Texture2D Paint(string name, float halfStroke, Color core, Color glow, Func<Vector2, float> distanceToStroke)
        {
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
            {
                name = name, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave,
            };
            float outlineEdge = halfStroke + MarkerStyles.OutlineMm * PixelsPerMm;
            float glowPx = MarkerStyles.GlowMm * PixelsPerMm;
            Color[] pixels = new Color[Size * Size];
            Vector2 centre = new Vector2(Size * .5f, Size * .5f);
            for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                float d = distanceToStroke(new Vector2(x + .5f, y + .5f) - centre);
                pixels[y * Size + x] = Layered(d, halfStroke, outlineEdge, glowPx, core, glow);
            }
            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        /// <summary>El color de un píxel a <paramref name="d"/> píxeles del eje: capas compuestas con «over».</summary>
        public static Color Layered(float d, float halfStroke, float outlineEdge, float glowPx, Color core, Color glow)
        {
            float coreA = Mathf.Clamp01(halfStroke - d + .5f) * core.a;
            float outlineA = Mathf.Clamp01(outlineEdge - d + .5f) * MarkerStyles.Outline.a;
            float beyond = Mathf.Max(0f, d - outlineEdge);
            float falloff = 1f - Mathf.Clamp01(beyond / Mathf.Max(glowPx, 1e-3f));
            float glowA = falloff * falloff * MarkerStyles.GlowAlpha * glow.a;

            Color result = Over(new Color(glow.r, glow.g, glow.b, glowA), Color.clear);
            result = Over(new Color(MarkerStyles.Outline.r, MarkerStyles.Outline.g, MarkerStyles.Outline.b, outlineA), result);
            return Over(new Color(core.r, core.g, core.b, coreA), result);
        }

        /// <summary>«Over» de Porter-Duff con alfa recto.</summary>
        private static Color Over(Color top, Color under)
        {
            float a = top.a + under.a * (1f - top.a);
            if (a <= 1e-5f)
                return Color.clear;
            Color rgb = (top * top.a + under * under.a * (1f - top.a)) / a;
            return new Color(rgb.r, rgb.g, rgb.b, a);
        }

        private static float ToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            return Vector2.Distance(p, a + ab * t);
        }
    }
}
