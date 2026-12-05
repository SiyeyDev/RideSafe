using NUnit.Framework;
using TMPro;
using UnityEngine;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// El punto en revisión es un aro azul, y el ya revisado se queda a la vista como ✓ cyan,
    /// también cuando el recorrido pasa a otra zona: Cindy (2026-10-21) pidió ver de un vistazo
    /// cuáles van. Desde la revisión del 24-11 (plan T4) el naranja y el verde salen de la
    /// inspección, y el latido se va con ellos: lo sustituye <c>En_reposo_ningun_aro_anima</c>.
    /// </summary>
    public class InspectionMarkerColorTests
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
            glyph.text = "!";
            _marker = _point.AddComponent<InspectionMarker>();
            _marker.ConfigureForTests(glyph, billboard.transform);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_point);

        private static void AssertColor(Color expected, Color actual, string message) =>
            Assert.AreEqual(0f, Vector4.Distance(expected, actual), 1e-3f, message);

        [Test]
        public void El_punto_en_revision_lleva_el_aro_azul()
        {
            _marker.SetHighlighted(true);

            Assert.IsTrue(_marker.IsVisible);
            AssertColor(MarkerStyles.PendingBlue, _marker.CurrentColor, "pendiente");
        }

        /// <summary>Cliente, 2026-11-19: fuera la «!». Revisión del 24-11: un aro, no un disco.</summary>
        [Test]
        public void El_signo_es_un_aro_y_no_una_exclamacion()
        {
            _marker.SetHighlighted(true);

            Assert.IsNotNull(_marker.Dot, "Sin aro.");
            Assert.IsTrue(_marker.Dot.enabled);
            Assert.AreSame(MarkerTextures.For(MarkerStyles.For(MarkerState.Pending)), _marker.Dot.texture);
            Assert.IsFalse(_point.GetComponentInChildren<TMP_Text>(true).enabled, "La «!» sigue encendida.");
        }

        [Test]
        public void Revisado_el_signo_queda_como_check_cyan_y_a_la_vista_aunque_cambie_la_zona()
        {
            Texture2D check = MarkerTextures.For(MarkerStyles.For(MarkerState.Resolved));
            _marker.SetHighlighted(true);
            _marker.SetResolved(true);
            _marker.TickForTests(FeedbackTiming.ResolveSwap);
            AssertColor(MarkerStyles.For(MarkerState.Resolved).Ring, _marker.CurrentColor, "revisado");
            Assert.AreSame(check, _marker.Dot.texture, "el ✓ con brillo cyan");

            _marker.SetHighlighted(false);

            Assert.IsTrue(_marker.IsVisible, "lo revisado sigue marcado al pasar a otra zona");
            Assert.AreSame(check, _marker.Dot.texture, "y sigue siendo el ✓ cyan");
        }
    }
}
