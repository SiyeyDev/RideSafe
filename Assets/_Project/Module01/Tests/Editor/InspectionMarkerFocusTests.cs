using System;
using System.Collections.Generic;
using Cachacos;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// El foco del marcador (plan de la revisión del 24-11, T5): solo el apuntado se refuerza y
    /// enseña su nombre exacto en un callout técnico que sale hacia fuera del vehículo; lo revisado
    /// no vuelve a foco, y la etiqueta sigue al idioma.
    /// </summary>
    public class InspectionMarkerFocusTests
    {
        private GameObject _vehicle;
        private InspectionMarker _a;
        private InspectionMarker _b;
        private FakeLocalization _localization;
        private ILocalizationProvider _previous;

        [SetUp]
        public void SetUp()
        {
            _previous = ServiceLocator.Instance.RequestService<ILocalizationProvider>();
            _localization = new FakeLocalization();
            ServiceLocator.Instance.RegisterService<ILocalizationProvider>(_localization);

            _vehicle = new GameObject("vehicle");
            _a = Marker("point_brakes", new Vector3(.4f, 1f, 0f));
            _b = Marker("point_electrics", new Vector3(-.4f, 1f, 0f));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_vehicle);
            ServiceLocator.Instance.TryDeregisterService<ILocalizationProvider>(_localization);
            if (_previous != null)
                ServiceLocator.Instance.RegisterService(_previous);
        }

        private InspectionMarker Marker(string name, Vector3 position)
        {
            var point = new GameObject(name);
            point.transform.SetParent(_vehicle.transform, false);
            point.transform.localPosition = position;
            var billboard = new GameObject("Marker");
            billboard.transform.SetParent(point.transform, false);
            InspectionMarker marker = point.AddComponent<InspectionMarker>();
            marker.ConfigureForTests(null, billboard.transform);
            marker.SetVehicleCenter(_vehicle.transform);
            return marker;
        }

        [Test]
        public void Solo_el_enfocado_se_refuerza_y_muestra_su_nombre()
        {
            _a.SetHighlighted(true); _b.SetHighlighted(true);
            _a.SetLabel("M1/Point_Brakes"); _b.SetLabel("M1/Point_Electrics");
            _a.SetFocused(true);
            Assert.AreEqual(MarkerState.Focused, _a.State);
            Assert.AreEqual(MarkerState.Pending, _b.State);
            Assert.IsTrue(_a.IsLabelVisible);
            Assert.IsFalse(_b.IsLabelVisible);
            Assert.AreEqual("Ajuste de frenos", _a.LabelText, "el nombre exacto del punto");
        }

        [Test]
        public void Solo_el_enfocado_muestra_callout_y_desaparece_al_perder_foco()
        {
            _a.SetHighlighted(true); _b.SetHighlighted(true);
            _a.SetFocused(true);
            Assert.IsTrue(_a.IsCalloutVisible);
            Assert.IsFalse(_b.IsCalloutVisible);
            _a.SetFocused(false);
            Assert.IsFalse(_a.IsCalloutVisible, "la salida es inmediata (G8)");
        }

        [Test]
        public void El_callout_tiene_como_maximo_un_quiebre_y_apunta_hacia_fuera()
        {
            foreach (InspectionMarker marker in new[] { _a, _b })
            {
                marker.SetHighlighted(true);
                marker.SetFocused(true);
                Assert.LessOrEqual(marker.CalloutSegments, 2);
                Assert.Greater(Vector3.Dot(marker.CalloutDirection, marker.OutwardFromVehicleCenter), 0f, marker.name);
            }
        }

        [Test]
        public void El_callout_y_la_etiqueta_no_reciben_rayos()
        {
            _a.SetHighlighted(true);
            _a.SetFocused(true);
            foreach (UnityEngine.UI.Graphic graphic in _a.GetComponentsInChildren<UnityEngine.UI.Graphic>(true))
                Assert.IsFalse(graphic.raycastTarget, graphic.name + " taparía el clic de otro punto");
        }

        [Test]
        public void Revisado_no_muestra_callout_solo_el_check()
        {
            _a.SetHighlighted(true); _a.SetResolved(true); _a.SetFocused(true);
            Assert.IsFalse(_a.IsCalloutVisible);
            Assert.AreEqual(MarkerGlyph.Check, _a.Glyph);
        }

        [Test]
        public void Revisado_no_vuelve_a_foco_al_apuntar()
        {
            _a.SetHighlighted(true); _a.SetResolved(true); _a.SetFocused(true);
            Assert.AreEqual(MarkerState.Resolved, _a.State);
        }

        [TestCase("en", "Brake adjustment")]
        [TestCase("es-CO", "Ajuste de frenos")]
        public void La_etiqueta_cambia_con_el_idioma(string code, string expected)
        {
            _a.SetLabel("M1/Point_Brakes"); _a.SetHighlighted(true); _a.SetFocused(true);
            _localization.SetLanguage(code);   // dispara LanguageChanged
            Assert.AreEqual(expected, _a.LabelText);
        }

        [Test]
        public void Atenuado_baja_al_alfa_del_token_al_instante()
        {
            _b.SetHighlighted(true);
            _b.SetDimmed(true);
            Assert.AreEqual(RideSafe.UI.UITokens.DimAlpha, _b.CurrentColor.a, 1e-3f);
            Assert.IsFalse(_b.IsAnimating, "el atenuado no anima");
            _b.SetDimmed(false);
            Assert.AreEqual(MarkerStyles.PendingBlue.a, _b.CurrentColor.a, 1e-3f);
        }

        [Test]
        public void El_foco_estable_se_anuncia_una_sola_vez()
        {
            int heard = 0;
            _a.FocusStabilized += _ => heard++;
            _a.SetHighlighted(true);
            for (int frame = 0; frame < 300; frame++)
                _a.TickForTests(pointerInside: true, now: frame / 72f);
            Assert.AreEqual(1, heard);
        }

        private sealed class FakeLocalization : ILocalizationProvider
        {
            private static readonly Dictionary<string, string[]> Terms = new Dictionary<string, string[]>
            {
                ["M1/Point_Brakes"] = new[] { "Brake adjustment", "Ajuste de frenos" },
                ["M1/Point_Electrics"] = new[] { "Power and electrical system", "Encendido y sistema eléctrico" },
            };

            private int _language = 1;

            public event Action LanguageChanged;

            public string CurrentLanguage => _language == 0 ? "English" : "Español";

            public string GetTranslation(string key) => Terms.TryGetValue(key, out string[] t) ? t[_language] : null;

            public IEnumerable<string> GetTerms() => Terms.Keys;

            public bool SetLanguage(string languageCode)
            {
                _language = languageCode.StartsWith("en") ? 0 : 1;
                LanguageChanged?.Invoke();
                return true;
            }
        }
    }
}
