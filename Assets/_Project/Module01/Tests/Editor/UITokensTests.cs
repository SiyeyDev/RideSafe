using NUnit.Framework;
using RideSafe.UI;
using UnityEngine;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// <see cref="UITokens"/> es la única fuente de colores, tiempos y tamaños de lo nuevo (gramática
    /// G14). La paleta de marca tiene que ser la del manual «Florida Dusk» v2.0 al dígito: el kit
    /// aprobado lee de aquí y un hex movido cambiaría pantallas ya aprobadas por el cliente.
    /// </summary>
    public class UITokensTests
    {
        private static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out Color c) ? c : Color.magenta;

        [Test]
        public void La_paleta_de_marca_es_la_del_manual()
        {
            Assert.AreEqual(Hex("#002554"), UITokens.BeamNavy);
            Assert.AreEqual(Hex("#07335F"), UITokens.WordNavy);
            Assert.AreEqual(Hex("#FF6042"), UITokens.DuskCoral);
            Assert.AreEqual(Hex("#F8FAFC"), UITokens.ClearWhite);
            Assert.AreEqual(Hex("#E7EEF4"), UITokens.CoastalMist);
            Assert.AreEqual(Hex("#000000"), UITokens.NightInk);
        }

        [Test]
        public void La_capa_tecnica_no_reutiliza_el_coral_de_marca()
        {
            // El coral dirige la atención; nunca es un estado (manual, §06 y §07).
            foreach (Color technical in new[] { UITokens.PendingBlue, UITokens.ElectricBlue, UITokens.ResolvedCyan })
                Assert.AreNotEqual(UITokens.DuskCoral, technical);
        }

        [Test]
        public void Los_roles_nuevos_cumplen_el_minimo_de_16()
        {
            Assert.GreaterOrEqual(UITokens.Type.MetaSize, 16f);
            Assert.GreaterOrEqual(UITokens.Type.LabelSize, 16f);
            Assert.GreaterOrEqual(UITokens.Type.NumeralSize, 16f);
        }

        [Test]
        public void Los_tiempos_estan_en_los_rangos_de_la_gramatica()
        {
            Assert.That(UITokens.Motion.PanelEnter, Is.InRange(.30f, .40f), "pantallas suaves (PO, 2026-12-04)");
            Assert.That(UITokens.Motion.PanelExit, Is.InRange(.25f, .35f));
            Assert.That(UITokens.Motion.CalloutLine, Is.InRange(.15f, .20f));
            Assert.That(UITokens.Motion.OutlineFade, Is.InRange(.12f, .18f));
            Assert.AreEqual(.96f, UITokens.Motion.PanelEnterScale, 1e-4f);
        }
    }
}
