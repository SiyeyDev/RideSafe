using System.Linq;
using NUnit.Framework;
using RideSafe.UI;
using UnityEngine;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// El progreso de la inspección del vehículo: «02 / 06» y una barra de un segmento por punto
    /// (gramática G4 y G10 del plan de la revisión del 24-11). Sustituye a la lista completa
    /// durante la inspección.
    /// </summary>
    public class InspectionProgressTests
    {
        [TestCase(2, 6, "02 / 06")]
        [TestCase(0, 5, "00 / 05")]
        [TestCase(6, 6, "06 / 06")]
        public void El_progreso_es_compacto(int done, int total, string expected)
        {
            Assert.AreEqual(expected, Module01Experience.InspectionProgress(done, total));
        }

        [Test]
        public void El_progreso_no_pasa_del_total_ni_baja_de_cero()
        {
            Assert.AreEqual("06 / 06", Module01Experience.InspectionProgress(9, 6));
            Assert.AreEqual("00 / 06", Module01Experience.InspectionProgress(-1, 6));
        }

        private GameObject _root;
        private InspectionProgressBar _bar;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("ProgressBar", typeof(RectTransform));
            _bar = _root.AddComponent<InspectionProgressBar>();
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_root);

        [Test]
        public void La_barra_tiene_un_segmento_por_punto()
        {
            _bar.Set(2, 6);
            Assert.AreEqual(6, _bar.SegmentCount);
            Assert.AreEqual(2, _bar.FilledSegments);
        }

        [Test]
        public void Los_revisados_van_en_cyan_y_los_pendientes_en_azul_tenue()
        {
            _bar.Set(1, 5);
            UnityEngine.UI.Image[] segments = _root.GetComponentsInChildren<UnityEngine.UI.Image>(true);
            Assert.AreEqual(UITokens.ResolvedCyan, segments[0].color);
            Assert.AreEqual(UITokens.PendingSegment, segments[1].color);
        }

        [Test]
        public void Cambiar_de_vehiculo_rehace_los_segmentos()
        {
            _bar.Set(3, 6);
            _bar.Set(0, 5);
            Assert.AreEqual(5, _bar.SegmentCount);
            Assert.AreEqual(0, _bar.FilledSegments);
            Assert.AreEqual(5, _root.GetComponentsInChildren<UnityEngine.UI.Image>(true).Count(i => i.gameObject.activeSelf));
        }

        [Test]
        public void Los_segmentos_no_reciben_clics()
        {
            _bar.Set(2, 6);
            Assert.IsTrue(_root.GetComponentsInChildren<UnityEngine.UI.Image>(true).All(i => !i.raycastTarget));
        }
    }
}
