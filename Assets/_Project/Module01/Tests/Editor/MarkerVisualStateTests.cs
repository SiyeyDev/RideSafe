using NUnit.Framework;
using TMPro;
using UnityEngine;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// El lenguaje del marcador de inspección (plan de la revisión del 24-11, T4; doble contraste del 04-12): un aro azul fino
    /// pendiente, más grueso y algo mayor con foco, y un ✓ cyan revisado. Los tres se distinguen
    /// sin color, y en reposo nada se mueve: sin latido ni respiración (G7).
    /// </summary>
    public class MarkerVisualStateTests
    {
        private GameObject _point;
        private InspectionMarker _marker;

        [SetUp]
        public void SetUp()
        {
            _point = new GameObject("point_brakes");
            GameObject billboard = new GameObject("Marker");
            billboard.transform.SetParent(_point.transform, false);
            TMP_Text glyph = new GameObject("Glyph").AddComponent<TextMeshPro>();
            glyph.transform.SetParent(billboard.transform, false);
            _marker = _point.AddComponent<InspectionMarker>();
            _marker.ConfigureForTests(glyph, billboard.transform);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_point);

        [Test]
        public void Pending_es_aro_abierto_azul_fino_sin_relleno()
        {
            MarkerStyle s = MarkerStyles.For(MarkerState.Pending);
            Assert.AreEqual(MarkerGlyph.OpenRing, s.Glyph);
            Assert.AreEqual(MarkerStyles.PendingBlue, s.Ring);
            Assert.AreEqual(MarkerStyles.ElectricBlue, s.Glow);
            Assert.AreEqual(MarkerStyles.PendingStrokeMm, s.StrokeMm, 1e-4f);
            Assert.AreEqual(1f, s.Scale, 1e-4f);
        }

        [Test]
        public void Focused_refuerza_trazo_y_escala_en_azul_electrico()
        {
            MarkerStyle p = MarkerStyles.For(MarkerState.Pending), f = MarkerStyles.For(MarkerState.Focused);
            Assert.AreEqual(MarkerGlyph.OpenRing, f.Glyph);
            Assert.AreEqual(MarkerStyles.Highlight, f.Ring, "el enfocado se vuelve blanco");
            Assert.AreEqual(MarkerStyles.ElectricBlue, f.Glow);
            Assert.Greater(f.StrokeMm, p.StrokeMm);
            Assert.Greater(f.Scale, p.Scale);
            Assert.LessOrEqual(f.Scale, 1.2f, "refuerzo ligero, no salto");
        }

        [Test]
        public void Resolved_cambia_la_forma_y_el_color()
        {
            MarkerStyle r = MarkerStyles.For(MarkerState.Resolved);
            Assert.AreEqual(MarkerGlyph.Check, r.Glyph);
            // Charlie, 2026-12-05: el ✓ blanco no resaltaba; verde, trazo y brillo.
            Assert.AreEqual(MarkerStyles.ResolvedGreen, r.Ring, "el ✓ es verde");
            Assert.AreEqual(MarkerStyles.ResolvedGreen, r.Glow, "y brilla en verde: forma y color a la vez");
        }

        // ---- Charlie, 2026-12-05: apuntar llena el centro y, lleno, sale el podio ----------------

        private WorldObjectTaskEntity Pointable(out int[] confirmed)
        {
            Object.DestroyImmediate(_point);
            _point = new GameObject("point_brakes");
            _point.AddComponent<SphereCollider>();   // la entidad lo exige
            WorldObjectTaskEntity entity = _point.AddComponent<WorldObjectTaskEntity>();
            GameObject billboard = new GameObject("Marker");
            billboard.transform.SetParent(_point.transform, false);
            TMP_Text glyph = new GameObject("Glyph").AddComponent<TextMeshPro>();
            glyph.transform.SetParent(billboard.transform, false);
            _marker = _point.AddComponent<InspectionMarker>();
            _marker.ConfigureForTests(glyph, billboard.transform);
            _marker.SetHighlighted(true);
            int[] count = { 0 };
            entity.SelectionConfirmed += _ => count[0]++;
            confirmed = count;
            return entity;
        }

        private static UnityEngine.EventSystems.PointerEventData Pointer() =>
            new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current);

        [Test]
        public void Apuntar_llena_el_centro_y_lleno_confirma_una_vez()
        {
            WorldObjectTaskEntity entity = Pointable(out int[] confirmed);
            entity.OnPointerEnter(Pointer());
            _marker.TickFillForTests(FeedbackTiming.SelectDwell * .5f);
            Assert.AreEqual(.5f, _marker.FillProgress, .01f, "a medio camino, medio lleno");
            Assert.IsTrue(_marker.Fill.gameObject.activeInHierarchy, "el relleno se ve");
            Assert.AreEqual(.5f, _marker.Fill.fillAmount, .01f, "se llena como un reloj");
            Assert.AreEqual(0, confirmed[0], "todavía no sale el podio");

            _marker.TickFillForTests(FeedbackTiming.SelectDwell * .6f);
            Assert.AreEqual(1, confirmed[0], "lleno: sale el podio");
            _marker.TickFillForTests(FeedbackTiming.SelectDwell * 2f);
            Assert.AreEqual(1, confirmed[0], "seguir apuntando no lo vuelve a abrir");
        }

        [Test]
        public void Apartar_el_rayo_vacia_el_centro_sin_confirmar()
        {
            PointAndLeave(out int[] confirmed);
            Assert.AreEqual(0f, _marker.FillProgress, 1e-4f);
            Assert.IsFalse(_marker.Fill.gameObject.activeInHierarchy, "vacío, el centro vuelve a estar abierto");
            Assert.AreEqual(0, confirmed[0]);
        }

        private void PointAndLeave(out int[] confirmed)
        {
            WorldObjectTaskEntity entity = Pointable(out confirmed);
            var pointer = Pointer();
            entity.OnPointerEnter(pointer);
            _marker.TickFillForTests(FeedbackTiming.SelectDwell * .7f);
            entity.OnPointerExit(pointer);
            _marker.TickFillForTests(.01f);
        }

        [Test]
        public void Un_check_no_se_llena()
        {
            WorldObjectTaskEntity entity = Pointable(out int[] confirmed);
            _marker.SetResolved(true);
            entity.OnPointerEnter(Pointer());
            _marker.TickFillForTests(FeedbackTiming.SelectDwell * 2f);
            Assert.AreEqual(0f, _marker.FillProgress, 1e-4f);
            Assert.AreEqual(0, confirmed[0], "un punto revisado no vuelve al podio solo con apuntarlo");
        }

        [Test]
        public void Los_tres_estados_se_distinguen_sin_color()
        {
            // La prueba de alguien que no distingue el azul del cyan: forma, trazo o escala.
            MarkerStyle p = MarkerStyles.For(MarkerState.Pending);
            MarkerStyle f = MarkerStyles.For(MarkerState.Focused);
            MarkerStyle r = MarkerStyles.For(MarkerState.Resolved);
            Assert.IsTrue(p.Glyph != r.Glyph && f.Glyph != r.Glyph);
            Assert.IsTrue(p.StrokeMm != f.StrokeMm || p.Scale != f.Scale);
        }

        [Test]
        public void La_caja_mide_su_diametro_en_el_mundo_y_el_aro_visible_unos_72_mm()
        {
            _marker.SetHighlighted(true);
            RectTransform dot = _marker.Dot.rectTransform;
            float meters = dot.rect.width * dot.lossyScale.x;
            Assert.AreEqual(MarkerStyles.RingDiameterMm / 1000f, meters, 1e-4f);
            Assert.That(MarkerStyles.VisibleRingMm, Is.InRange(70f, 82f), "pequeño, pero mayor que los 60 mm de la v2");
            Assert.Less(MarkerStyles.VisibleRingMm + 2f * MarkerStyles.GlowMm, MarkerStyles.RingDiameterMm + 1f,
                "el brillo cabe en la caja");
        }

        /// <summary>
        /// PO, 2026-12-04: «no se ve bien con el fondo». Recorre el radio del aro pendiente desde el
        /// centro: abierto, brillo, borde navy, trazo claro.
        /// </summary>
        [Test]
        public void El_trazo_lleva_borde_navy_y_brillo_azul()
        {
            Texture2D ring = MarkerTextures.For(MarkerStyles.For(MarkerState.Pending));
            float ppm = MarkerTextures.PixelsPerMm, c = ring.width * .5f;
            float axis = MarkerStyles.RingCentreMm * .5f * ppm;
            float half = MarkerStyles.PendingStrokeMm * .5f * ppm;
            float edge = half + MarkerStyles.OutlineMm * ppm;
            Color At(float r) => ring.GetPixel(Mathf.FloorToInt(c + r), Mathf.FloorToInt(c));

            Color core = At(axis);
            Assert.AreEqual(1f, core.a, .02f, "trazo opaco");
            Assert.AreEqual(0f, Vector4.Distance((Vector3)(Vector4)MarkerStyles.PendingBlue, (Vector3)(Vector4)core), .03f, "trazo azul claro");

            Color outline = At(axis + half + (edge - half) * .5f);
            Assert.Less(Luminance(outline), .03f, "borde oscuro");
            Assert.Greater(outline.a, .8f);

            Color glow = At(axis + edge + MarkerStyles.GlowMm * ppm * .3f);
            Assert.That(glow.a, Is.InRange(.05f, MarkerStyles.GlowAlpha), "brillo suave, sin destello");
            Assert.Greater(glow.b, glow.r, "brillo azul");

            Assert.AreEqual(0f, At(0f).a, 1e-3f, "centro abierto");
            Assert.AreEqual(0f, At(c - 1f).a, 1e-3f, "el brillo se apaga dentro de la caja");
        }

        /// <summary>
        /// Contraste no textual de WCAG (3:1) contra los fondos medidos en la escena: pared blanca,
        /// piso claro, gabinete gris y negro. Alguna de sus capas tiene que contrastar con cada uno.
        /// El aro de la v2 (#3D8BFF sin borde) se quedaba en 2,6:1 sobre el gabinete.
        /// </summary>
        [TestCase(.93f, TestName = "Pared_blanca")]
        [TestCase(.72f, TestName = "Piso_claro")]
        [TestCase(.30f, TestName = "Gabinete_gris")]
        [TestCase(.02f, TestName = "Negro")]
        public void Se_lee_sobre_fondo(float grey)
        {
            Color background = new Color(grey, grey, grey, 1f);
            foreach (MarkerState state in new[] { MarkerState.Pending, MarkerState.Focused, MarkerState.Resolved })
            {
                MarkerStyle style = MarkerStyles.For(state);
                float best = Mathf.Max(Contrast(style.Ring, background),
                                       Contrast(Blend(MarkerStyles.Outline, background), background));
                Assert.GreaterOrEqual(best, 3f, state + " sobre gris " + grey);
            }
        }

        [Test]
        public void El_marcador_se_dibuja_por_delante_de_la_bici()
        {
            _marker.SetHighlighted(true);
            Assert.AreEqual((int)UnityEngine.Rendering.CompareFunction.Always,
                            _marker.Dot.material.GetInt("unity_GUIZTestMode"), "una pieza no tapa el aro");
        }

        [Test]
        public void La_imagen_no_tine_los_colores_pintados()
        {
            _marker.SetHighlighted(true);
            Color tint = _marker.Dot.color;
            Assert.AreEqual(1f, Mathf.Min(tint.r, tint.g, tint.b), 1e-4f, "solo blanco: el navy y el brillo van en la textura");
        }

        private static Color Blend(Color top, Color under) =>
            new Color(Mathf.Lerp(under.r, top.r, top.a), Mathf.Lerp(under.g, top.g, top.a), Mathf.Lerp(under.b, top.b, top.a), 1f);

        private static float Linear(float c) => c <= .04045f ? c / 12.92f : Mathf.Pow((c + .055f) / 1.055f, 2.4f);

        private static float Luminance(Color c) => .2126f * Linear(c.r) + .7152f * Linear(c.g) + .0722f * Linear(c.b);

        private static float Contrast(Color a, Color b)
        {
            float la = Luminance(a), lb = Luminance(b);
            return (Mathf.Max(la, lb) + .05f) / (Mathf.Min(la, lb) + .05f);
        }

        [Test]
        public void El_aro_pendiente_tiene_el_centro_abierto()
        {
            Texture2D ring = MarkerTextures.For(MarkerStyles.For(MarkerState.Pending));
            Assert.AreEqual(0f, ring.GetPixel(ring.width / 2, ring.height / 2).a, 1e-3f, "sin relleno");
            Assert.AreNotSame(ring, MarkerTextures.For(MarkerStyles.For(MarkerState.Focused)),
                "el trazo reforzado es otra textura, no el mismo aro reescalado");
            Assert.AreNotSame(ring, MarkerTextures.For(MarkerStyles.For(MarkerState.Resolved)));
        }

        [Test]
        public void En_reposo_ningun_aro_anima()
        {
            _marker.SetHighlighted(true);
            _marker.TickForTests(seconds: 2f);               // deja terminar el tween de entrada
            Assert.IsFalse(_marker.IsAnimating, "pendiente quieto: sin latido ni respiración");
            Assert.AreEqual(Vector3.one, _marker.Dot.rectTransform.localScale);
        }

        [Test]
        public void Al_enfocar_interpola_y_luego_se_queda_quieto()
        {
            _marker.SetHighlighted(true);
            _marker.SetFocused(true);
            Assert.AreEqual(MarkerState.Focused, _marker.State);
            Assert.IsTrue(_marker.IsAnimating, "el cambio de estado del enfocado sí anima");

            // Aro, línea y etiqueta del callout: la entrada entera (T5).
            _marker.TickForTests(FeedbackTiming.FocusEntry);
            Assert.IsFalse(_marker.IsAnimating);
            Assert.AreEqual(MarkerStyles.FocusScale, _marker.Dot.rectTransform.localScale.x, 1e-4f);
        }

        [Test]
        public void Perder_el_foco_es_inmediato()
        {
            _marker.SetHighlighted(true);
            _marker.SetFocused(true);
            _marker.TickForTests(1f);
            _marker.SetFocused(false);
            Assert.IsFalse(_marker.IsAnimating, "solo anima lo que entra (G8)");
            Assert.AreEqual(MarkerState.Pending, _marker.State);
        }

        [Test]
        public void Revisar_cambia_el_aro_por_el_check_en_el_tiempo_del_swap()
        {
            _marker.SetHighlighted(true);
            _marker.SetResolved(true);
            Assert.AreEqual(MarkerGlyph.Check, _marker.Glyph);
            Assert.IsTrue(_marker.IsAnimating);

            _marker.TickForTests(FeedbackTiming.ResolveSwap);
            Assert.IsFalse(_marker.IsAnimating);
            Assert.AreSame(MarkerTextures.For(MarkerStyles.For(MarkerState.Resolved)), _marker.Dot.texture);
        }
    }
}
