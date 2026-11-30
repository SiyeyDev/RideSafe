using NUnit.Framework;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// La chaqueta reflectiva es esencial por norma en Colombia y solo recomendada en EE. UU.
    /// (Charlie, 2026-11-24): lo esencial depende de la jurisdicción elegida en el módulo 0.
    /// </summary>
    public class JurisdictionEssentialTests : CatalogFixture
    {
        private Module01CatalogSO Mesa()
        {
            SafetyItemSO chaqueta = Item("reflective", SafetyItemCategory.Optional, 3f);
            chaqueta.ConfigureEssentialInForTests("bogota", 15f);
            return Catalog(Zone("mesa", Item("helmet_ok", SafetyItemCategory.Core, 40f), chaqueta));
        }

        private static SelectionScore Score(Module01CatalogSO catalog, string jurisdiction, params string[] chosen) =>
            SelectionScore.Of(catalog, SelectionGrader.Grade(catalog, Ledger(chosen), jurisdiction), null, jurisdiction);

        [Test]
        public void En_Bogota_dejar_la_chaqueta_es_una_falta_esencial()
        {
            SelectionScore score = Score(Mesa(), "bogota", "helmet_ok");

            Assert.AreEqual(1, score.EssentialsMissing);
            Assert.AreEqual(72.7f, score.SafetyScore, .01f, "40 de 55 de peso esencial.");
        }

        [Test]
        public void En_Bogota_llevarla_cuenta_como_esencial_y_no_como_bono()
        {
            Module01CatalogSO catalog = Mesa();
            SelectionReport report = SelectionGrader.Grade(catalog, Ledger("helmet_ok", "reflective"), "bogota");
            SelectionScore score = SelectionScore.Of(catalog, report, null, "bogota");

            CollectionAssert.Contains(report.CoreSelected, "reflective");
            Assert.AreEqual(100f, score.SafetyScore, .01f);
            Assert.AreEqual(0f, score.PreparednessBonus, .01f);
        }

        [Test]
        public void En_Florida_sigue_siendo_recomendada()
        {
            SelectionScore sin = Score(Mesa(), "florida", "helmet_ok");
            SelectionScore con = Score(Mesa(), "florida", "helmet_ok", "reflective");

            Assert.AreEqual(0, sin.EssentialsMissing);
            Assert.AreEqual(100f, sin.SafetyScore, .01f);
            Assert.AreEqual(3f, con.PreparednessBonus, .01f);
        }

        private static SelectionLedger Ledger(params string[] ids)
        {
            SelectionLedger ledger = new SelectionLedger();
            foreach (string id in ids)
                ledger.Add(id);
            return ledger;
        }
    }
}
