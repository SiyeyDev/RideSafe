using NUnit.Framework;
using UnityEngine;

namespace RideSafe.Module01.Tests
{
    /// <summary>T11: el tamaño en el pedestal sale de la presentación del elemento, si la tiene.</summary>
    public class ItemPresentationTests
    {
        private SafetyItemSO _item;

        [TearDown]
        public void TearDown()
        {
            if (_item != null) Object.DestroyImmediate(_item);
        }

        private SafetyItemSO Item(float size)
        {
            _item = ScriptableObject.CreateInstance<SafetyItemSO>();
            _item.ConfigurePresentationForTests(new ItemPresentation(size, 0f, 0f));
            return _item;
        }

        [Test]
        public void Sin_presentacion_usa_el_tamano_de_siempre() =>
            Assert.AreEqual(ItemInspector.DisplaySize, ItemInspector.SizeFor(Item(0f)), 1e-5f);

        [Test]
        public void La_prenda_usa_su_tamano_adulto() =>
            Assert.AreEqual(.70f, ItemInspector.SizeFor(Item(.70f)), 1e-5f);

        /// <summary>PO, 2026-12-04: en el podio, prendas y bolsos a su tamaño aproximado de adulto.</summary>
        [TestCase("hiviz_day", .70f)]
        [TestCase("rain_jacket", .70f)]
        [TestCase("poncho", .50f)]
        [TestCase("reflective", .60f)]
        [TestCase("jeans", .70f)]
        [TestCase("trousers_fitted", .70f)]
        [TestCase("backpack", .45f)]
        [TestCase("pannier", .45f)]
        public void La_prenda_o_el_bolso_llega_al_podio_a_su_tamano(string itemId, float size)
        {
            var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<SafetyItemSO>(
                "Assets/_Project/Module01/Data/Items/SO_Item_" + itemId + ".asset");
            Assert.IsNotNull(asset, itemId);
            Assert.AreEqual(size, ItemInspector.SizeFor(asset), 1e-4f, itemId + " sale con el tamaño común en el podio.");
        }

        [Test]
        public void Sin_elemento_usa_el_tamano_de_siempre() =>
            Assert.AreEqual(ItemInspector.DisplaySize, ItemInspector.SizeFor(null), 1e-5f);
    }
}
