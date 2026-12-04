#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace RideSafe.UI.Tests
{
    /// <summary>
    /// El movimiento de paneles de la gramática G7: entrada en fade + escala .96 → 1, salida en
    /// fade, sin rebotes. La lógica no espera a la animación (<see cref="ModuleUI.Current"/>
    /// cambia al instante) y un panel que sale no recibe clics.
    /// </summary>
    public class ModuleUIMotionTests
    {
        private GameObject _root;
        private ModuleUI _module;
        private GameObject _a;
        private GameObject _b;

        [SetUp]
        public void SetUp()
        {
            ModuleUI.InstantTransitions = false;
            _root = new GameObject("Module", typeof(RectTransform), typeof(Canvas));
            _root.SetActive(false);
            _a = Panel("A");
            _b = Panel("B");
            _module = _root.AddComponent<ModuleUI>();
            var so = new SerializedObject(_module);
            SerializedProperty panels = so.FindProperty("_panels");
            panels.arraySize = 2;
            Fill(panels.GetArrayElementAtIndex(0), "A", _a);
            Fill(panels.GetArrayElementAtIndex(1), "B", _b);
            so.ApplyModifiedPropertiesWithoutUndo();
            _module.AnimateTransitions = true;
            _root.SetActive(true);
        }

        [TearDown]
        public void TearDown()
        {
            ModuleUI.InstantTransitions = false;
            Object.Destroy(_root);
        }

        private GameObject Panel(string id)
        {
            var go = new GameObject(id, typeof(RectTransform));
            go.transform.SetParent(_root.transform, false);
            go.SetActive(false);
            return go;
        }

        private static void Fill(SerializedProperty element, string id, GameObject root)
        {
            element.FindPropertyRelative("Id").stringValue = id;
            element.FindPropertyRelative("Root").objectReferenceValue = root;
        }

        private static float Alpha(GameObject panel) => panel.GetComponent<CanvasGroup>().alpha;

        [UnityTest]
        public IEnumerator Show_entra_con_fade_y_escala_y_Current_cambia_al_instante()
        {
            _module.Show("A");
            Assert.AreEqual("A", _module.Current, "la lógica no espera a la animación");
            Assert.IsTrue(_a.activeSelf);
            yield return null;
            Assert.Less(Alpha(_a), 1f, "entra con fade");
            Assert.Less(_a.transform.localScale.x, 1f, "entra desde .96");
            Assert.GreaterOrEqual(_a.transform.localScale.x, UITokens.Motion.PanelEnterScale - 1e-4f, "sin rebote hacia abajo");
            yield return new WaitForSecondsRealtime(UITokens.Motion.PanelEnter + .1f);
            Assert.AreEqual(1f, Alpha(_a), 1e-3f);
            Assert.AreEqual(1f, _a.transform.localScale.x, 1e-4f, "sin overshoot");
        }

        [UnityTest]
        public IEnumerator Durante_la_salida_no_recibe_clics_y_luego_se_apaga()
        {
            _module.Show("A");
            yield return new WaitForSecondsRealtime(UITokens.Motion.PanelEnter + .1f);
            _module.HideAll();
            Assert.IsNull(_module.Current);
            Assert.IsFalse(_a.GetComponent<CanvasGroup>().blocksRaycasts, "un panel que sale no se pulsa");
            yield return new WaitForSecondsRealtime(UITokens.Motion.PanelExit + .1f);
            Assert.IsFalse(_a.activeSelf);
        }

        [UnityTest]
        public IEnumerator Show_durante_una_salida_la_cancela()
        {
            _module.Show("A");
            yield return new WaitForSecondsRealtime(UITokens.Motion.PanelEnter + .1f);
            _module.HideAll();
            yield return null;
            _module.Show("A");
            yield return new WaitForSecondsRealtime(UITokens.Motion.PanelExit + UITokens.Motion.PanelEnter + .1f);
            Assert.IsTrue(_a.activeSelf, "la salida cancelada no apaga el panel");
            Assert.IsTrue(_a.GetComponent<CanvasGroup>().blocksRaycasts);
            Assert.AreEqual(1f, Alpha(_a), 1e-3f);
        }

        [UnityTest]
        public IEnumerator Cambiar_de_panel_apaga_el_anterior_al_instante()
        {
            _module.Show("A");
            yield return null;
            _module.Show("B");
            Assert.IsFalse(_a.activeSelf, "dos paneles no animan a la vez");
            Assert.IsTrue(_b.activeSelf);
        }

        [Test]
        public void Con_transiciones_instantaneas_todo_cambia_en_el_acto()
        {
            ModuleUI.InstantTransitions = true;
            _module.Show("A");
            _module.HideAll();
            Assert.IsFalse(_a.activeSelf);
        }
    }
}
#endif
