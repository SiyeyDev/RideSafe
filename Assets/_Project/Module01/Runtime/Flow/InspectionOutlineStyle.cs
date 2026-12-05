using RideSafe.UI;
using UnityEngine;

namespace RideSafe.Module01
{
    /// <summary>Cómo se dibuja el contorno de una pieza en un estado. Anchos en metros, como el shader.</summary>
    public readonly struct OutlineLook
    {
        public readonly bool Visible;
        public readonly Color Core;
        public readonly Color Glow;
        public readonly float Width;
        public readonly float GlowWidth;

        public OutlineLook(bool visible, Color core, Color glow, float width, float glowWidth)
        {
            Visible = visible;
            Core = core;
            Glow = glow;
            Width = width;
            GlowWidth = glowWidth;
        }
    }

    /// <summary>
    /// El contorno de las piezas del vehículo (plan de la revisión del 24-11, T6): ninguno en lo
    /// pendiente sin apuntar, azul fino solo en la pieza apuntada, y cyan fino y translúcido en lo
    /// revisado, se apunte o no. Los colores son la capa técnica de <see cref="UITokens"/>; los
    /// anchos, de la especificación visual v2. El podio no cambia: sigue con
    /// <see cref="InspectionHighlight.PodiumOutlineWidth"/>.
    /// </summary>
    public static class InspectionOutlineStyle
    {
        public static readonly Color FocusCore = UITokens.OutlineFocusCore;
        public static readonly Color FocusGlow = UITokens.OutlineFocusGlow;
        public static readonly Color ResolvedCore = UITokens.OutlineResolvedCore;
        public static readonly Color ResolvedGlow = UITokens.OutlineResolvedGlow;

        /// <summary>Contorno de la pieza apuntada: núcleo 2,5 mm, halo 6 mm.</summary>
        public const float FocusWidth = .0025f, FocusGlowWidth = .006f;

        /// <summary>Contorno de una pieza revisada: núcleo 1,5 mm, halo 3 mm, para que seis no tapen la bici.</summary>
        public const float ResolvedWidth = .0015f, ResolvedGlowWidth = .003f;

        /// <summary>
        /// El contorno de una pieza. Revisado manda: apuntar algo revisado no lo vuelve azul.
        /// </summary>
        public static OutlineLook For(bool focused, bool resolved)
        {
            if (resolved)
                return new OutlineLook(true, ResolvedCore, ResolvedGlow, ResolvedWidth, ResolvedGlowWidth);
            if (focused)
                return new OutlineLook(true, FocusCore, FocusGlow, FocusWidth, FocusGlowWidth);
            return new OutlineLook(false, Color.clear, Color.clear, 0f, 0f);
        }
    }
}
