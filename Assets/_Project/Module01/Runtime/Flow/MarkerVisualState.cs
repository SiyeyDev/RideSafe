using RideSafe.UI;
using UnityEngine;

namespace RideSafe.Module01
{
    /// <summary>Los tres estados de un punto de inspección del vehículo (plan de la revisión del 24-11, T4).</summary>
    public enum MarkerState
    {
        /// <summary>Por revisar: aro azul fino y quieto.</summary>
        Pending,
        /// <summary>El aprendiz lo está apuntando: aro más grueso y algo mayor, en azul eléctrico.</summary>
        Focused,
        /// <summary>Ya revisado: otra forma, un ✓ verde (Charlie, 2026-12-05; antes blanco con brillo cyan).</summary>
        Resolved,
    }

    /// <summary>La forma del marcador: lo que lo distingue sin depender del color (G5).</summary>
    public enum MarkerGlyph
    {
        OpenRing,
        Check,
    }

    /// <summary>
    /// Cómo se ve el marcador en un estado: color del trazo, color del brillo, trazo aparente, escala
    /// y forma. El borde navy de contraste es el mismo en todos (<see cref="MarkerStyles.Outline"/>).
    /// </summary>
    public readonly struct MarkerStyle
    {
        /// <summary>El trazo claro del aro o del ✓.</summary>
        public readonly Color Ring;

        /// <summary>El brillo suave que lo rodea: hace que se vea sobre fondo oscuro.</summary>
        public readonly Color Glow;

        /// <summary>Grosor del trazo tal como se ve, ya con la escala aplicada, en milímetros.</summary>
        public readonly float StrokeMm;

        public readonly float Scale;
        public readonly MarkerGlyph Glyph;

        public MarkerStyle(Color ring, Color glow, float strokeMm, float scale, MarkerGlyph glyph)
        {
            Ring = ring;
            Glow = glow;
            StrokeMm = strokeMm;
            Scale = scale;
            Glyph = glyph;
        }
    }

    /// <summary>
    /// Los valores del marcador. Es la única fuente de las medidas y los colores; si el Quest pide
    /// otro grosor, se cambia aquí y en ningún otro sitio.
    /// <para>
    /// <b>Doble contraste (PO, 2026-12-04, maqueta aprobada «propuesta_marcadores»).</b> El aro azul de
    /// 3 mm de la v2 se perdía: sobre el gabinete gris no contrastaba y a 2 m el trazo medía menos de un
    /// píxel. Sigue siendo lo que pide el cliente —aro pequeño, trazo fino, centro abierto, ✓ al
    /// revisar, sin destellos—, pero cada trazo lleva tres capas: un trazo claro, un borde navy a
    /// ambos lados y un brillo suave del color del estado. El claro se lee sobre el piso y la pared
    /// oscura, el navy sobre la pared blanca y el piso claro; el brillo lo despega del fondo.
    /// </para>
    /// </summary>
    public static class MarkerStyles
    {
        /// <summary>Trazo del aro pendiente: un azul claro, más luminoso que el #3D8BFF de la v2.</summary>
        public static readonly Color PendingBlue = new Color(110f / 255f, 178f / 255f, 1f, 1f);

        /// <summary>Brillo del pendiente y del enfocado.</summary>
        public static readonly Color ElectricBlue = UITokens.ElectricBlue;

        /// <summary>Brillo del ✓: el cambio de color que acompaña al cambio de forma.</summary>
        public static readonly Color ResolvedCyan = UITokens.ResolvedCyan;

        /// <summary>Trazo y brillo del ✓: un verde vivo. El blanco no resaltaba (Charlie, 2026-12-05).</summary>
        public static readonly Color ResolvedGreen = new Color(46f / 255f, 230f / 255f, 107f / 255f, 1f);

        /// <summary>El relleno que sube dentro del aro mientras se apunta (<see cref="FeedbackTiming.SelectDwell"/>).</summary>
        public static readonly Color FillBlue = new Color(ElectricBlue.r, ElectricBlue.g, ElectricBlue.b, .85f);

        /// <summary>Radio del relleno: cabe dentro del borde navy del aro con foco.</summary>
        public const float FillRadiusMm = 25f;

        /// <summary>Trazo del enfocado y del ✓: blanco, lo más claro que hay en la escena.</summary>
        public static readonly Color Highlight = Color.white;

        /// <summary>El borde de contraste a ambos lados de cada trazo.</summary>
        public static readonly Color Outline = new Color(2f / 255f, 27f / 255f, 58f / 255f, .92f);

        public static readonly Color LabelPill = UITokens.LabelPill;

        /// <summary>
        /// Lado de la caja del marcador, con su brillo. Es lo que mide la imagen en el mundo; el aro
        /// que se ve, de borde navy a borde navy, es <see cref="VisibleRingMm"/>.
        /// </summary>
        public const float RingDiameterMm = 92f;

        /// <summary>El aro pendiente que se ve, de borde a borde: 72 mm de eje (la v2 medía 60).</summary>
        public const float VisibleRingMm = RingCentreMm + PendingStrokeMm + 2f * OutlineMm;

        /// <summary>Diámetro del eje del trazo.</summary>
        public const float RingCentreMm = 66f;

        /// <summary>Borde navy a cada lado del trazo claro.</summary>
        public const float OutlineMm = 2.5f;

        /// <summary>Lo que se extiende el brillo más allá del borde navy.</summary>
        public const float GlowMm = 6.5f;

        /// <summary>Opacidad máxima del brillo, junto al borde: suave, sin destello.</summary>
        public const float GlowAlpha = .55f;

        /// <summary>Trazo claro del aro pendiente: centro abierto, sin relleno.</summary>
        public const float PendingStrokeMm = 6f;

        /// <summary>Trazo aparente del aro con foco (con la escala ya aplicada).</summary>
        public const float FocusStrokeMm = 8f;

        /// <summary>Refuerzo ligero del aro con foco: crece, no salta.</summary>
        public const float FocusScale = 1.15f;

        /// <summary>Ancho del ✓ revisado, dentro de la caja del aro.</summary>
        public const float CheckWidthMm = 46f;

        public const float CheckStrokeMm = 6.5f;

        /// <summary>El aro se encoge hasta aquí al revisarse, y el ✓ entra desde aquí (ResolveSwap).</summary>
        public const float ResolveScale = .8f;

        public static MarkerStyle For(MarkerState state)
        {
            switch (state)
            {
                case MarkerState.Focused:
                    return new MarkerStyle(Highlight, ElectricBlue, FocusStrokeMm, FocusScale, MarkerGlyph.OpenRing);
                case MarkerState.Resolved:
                    return new MarkerStyle(ResolvedGreen, ResolvedGreen, CheckStrokeMm, 1f, MarkerGlyph.Check);
                default:
                    return new MarkerStyle(PendingBlue, ElectricBlue, PendingStrokeMm, 1f, MarkerGlyph.OpenRing);
            }
        }

        /// <summary>
        /// El tinte de la imagen: blanco con la opacidad del estado. Los colores ya van pintados en la
        /// textura (<see cref="MarkerTextures"/>); teñirlos oscurecería el borde y el brillo.
        /// </summary>
        public static Color Tint(Color state) => new Color(1f, 1f, 1f, state.a);
    }
}
