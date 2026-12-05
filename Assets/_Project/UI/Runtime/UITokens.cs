using UnityEngine;

namespace RideSafe.UI
{
    /// <summary>
    /// The single source of the values every RideSafe screen shares: brand palette, the technical
    /// inspection layer, motion timings, the new type roles and the dimming of the focus hierarchy
    /// (plan «Visual System &amp; Interaction Grammar — RideSafe M1», G6, G7, G8, G11 and G14).
    /// <para>
    /// The brand palette is the manual's «Florida Dusk» v2.0, exactly: the approved UI kit
    /// (<c>UIBuilderKit</c>) reads it from here, so a moved hex would repaint screens the client
    /// already approved. The blue/cyan is the <b>technical inspection layer</b> only — rings,
    /// outlines, callouts, connector lines, the ✓ and the inspection progress — never CTAs, logos,
    /// backgrounds, standard cards, navigation or long text.
    /// </para>
    /// </summary>
    public static class UITokens
    {
        // ---- Brand palette (manual §06) ------------------------------------------------------
        public static readonly Color BeamNavy = Hex("#002554");
        public static readonly Color WordNavy = Hex("#07335F");
        /// <summary>Directs attention and marks the primary action. Never a state («correct», «done»).</summary>
        public static readonly Color DuskCoral = Hex("#FF6042");
        public static readonly Color NightInk = Hex("#000000");
        public static readonly Color ClearWhite = Hex("#F8FAFC");
        public static readonly Color CoastalMist = Hex("#E7EEF4");

        // ---- Technical inspection layer (spec v2) --------------------------------------------
        public static readonly Color PendingBlue = Hex("#3D8BFF", .90f);
        public static readonly Color ElectricBlue = Hex("#2F7BFF");
        public static readonly Color ResolvedCyan = Hex("#3FE0FF");
        /// <summary>A pending segment of the inspection progress bar: the pending blue, quieter.</summary>
        public static readonly Color PendingSegment = Hex("#3D8BFF", .35f);
        /// <summary>The callout's pill and new elements on navy: brand Beam Navy, semi-transparent.</summary>
        public static readonly Color LabelPill = Hex("#002554", .88f);
        public static readonly Color LabelText = ClearWhite;
        /// <summary>1 px halo outside the ring and the ✓ so they read on the red bike and the grey garage.</summary>
        public static readonly Color RingHalo = Hex("#000000", .50f);

        // ---- Part outline (spec v2, T6): thin blue on the aimed part, thin translucent cyan once reviewed.
        public static readonly Color OutlineFocusCore = Hex("#9CCBFF", .95f);
        public static readonly Color OutlineFocusGlow = Hex("#2F7BFF", .35f);
        public static readonly Color OutlineResolvedCore = Hex("#3FE0FF", .45f);
        public static readonly Color OutlineResolvedGlow = Hex("#3FE0FF", .12f);

        // ---- Focus hierarchy (G8) ------------------------------------------------------------
        public const float DimAlpha = .45f;
        public const float DimResolvedFactor = .5f;

        // ---- Spacing --------------------------------------------------------------------------
        /// <summary>The kit's inner padding, in kit units.</summary>
        public const float Pad = 16f;

        /// <summary>Metres per kit unit of a world-space panel (the approved kit's canvas scale).</summary>
        public const float WorldUnitMeters = .002f;

        /// <summary>Motion grammar (G7): fade and scale only, no flashes, no bounce, no overshoot.</summary>
        public static class Motion
        {
            // Pantallas más suaves (PO, 2026-12-04): sale una entera y después entra la otra.
            public const float PanelEnter = .35f;
            public const float PanelEnterScale = .96f;
            public const float PanelExit = .30f;
            public const float StateTween = .15f;
            public const float OutlineFade = .15f;
            public const float CalloutLine = .18f;
            public const float LabelInDelay = .10f;
            public const float LabelIn = .12f;
            public const float LabelOut = .12f;
            public const float ResolveSwap = .18f;

            /// <summary>Ease-out cubic: fast start, gentle settle, never past 1.</summary>
            public static float EaseOut(float t)
            {
                t = Mathf.Clamp01(t);
                float u = 1f - t;
                return 1f - u * u * u;
            }
        }

        /// <summary>The roles of new elements (G11). Approved kit styles keep their own values.</summary>
        public static class Type
        {
            /// <summary>Section meta and the inspection header title: Inter SemiBold, upper case.</summary>
            public const float MetaSize = 16f;
            /// <summary>TMP character spacing for the meta role: +8 %.</summary>
            public const float MetaTracking = 8f;
            /// <summary>The «02 / 06» counter: Manrope Bold.</summary>
            public const float NumeralSize = 22f;
            /// <summary>The callout's label: Inter SemiBold.</summary>
            public const float LabelSize = 16f;
        }

        private static Color Hex(string hex) =>
            ColorUtility.TryParseHtmlString(hex, out Color color) ? color : Color.magenta;

        private static Color Hex(string hex, float alpha)
        {
            Color color = Hex(hex);
            color.a = alpha;
            return color;
        }
    }
}
