using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using RideSafe.UI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// Una decisión evaluada nunca sugiere cuál es la correcta (gramática G2 y G12 del plan de la
    /// revisión del 24-11). En el pedestal de EPP, «Sí» (✓) y «No» (✕) pesan lo mismo: mismo
    /// sprite, color y tamaño, y ninguno es la pastilla coral. En la inspección del vehículo
    /// «Confirmar revisión» sí es primaria: ahí no hay alternativa incorrecta que esconder.
    /// La navegación entre estaciones de EPP es secundaria: el coral no invita a saltarse objetos.
    /// <para>Se mide contra la escena: lo que ve el aprendiz es lo que quedó guardado en v5.</para>
    /// </summary>
    public class DecisionNeutralityTests
    {
        private const string V5Path = "Assets/_Project/Scene/RideSafe_Garaje_v5.unity";

        private Scene _v5;
        private bool _openedHere;

        [OneTimeSetUp]
        public void Open()
        {
            _v5 = SceneManager.GetSceneByPath(V5Path);
            _openedHere = !_v5.isLoaded;
            if (_openedHere)
                _v5 = EditorSceneManager.OpenScene(V5Path, OpenSceneMode.Additive);
        }

        [OneTimeTearDown]
        public void Close()
        {
            if (_openedHere)
                EditorSceneManager.CloseScene(_v5, true);
        }

        private IEnumerable<GameObject> All() => _v5.GetRootGameObjects()
            .SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject);

        private Button ButtonNamed(string name)
        {
            GameObject go = All().FirstOrDefault(g => g.name == name && g.GetComponent<Button>() != null);
            Assert.IsNotNull(go, name + " no está en la escena");
            return go.GetComponent<Button>();
        }

        private static Image Pill(Button b) => b.GetComponent<Image>();

        private static Graphic Glyph(Button b)
        {
            Transform icon = b.transform.Find("Icon");
            return icon != null ? icon.GetComponent<Graphic>() : b.GetComponentInChildren<TMPro.TMP_Text>(true);
        }

        [Test]
        public void Si_y_No_del_pedestal_tienen_el_mismo_peso_visual()
        {
            Button yes = ButtonNamed("AcceptButton"), no = ButtonNamed("DeclineButton");
            Assert.AreEqual(Pill(no).sprite, Pill(yes).sprite, "mismo sprite");
            Assert.AreEqual(Pill(no).color, Pill(yes).color, "mismo tinte");
            Assert.AreEqual(((RectTransform)no.transform).sizeDelta, ((RectTransform)yes.transform).sizeDelta, "mismo tamaño");
            Assert.AreEqual(Glyph(no).color, Glyph(yes).color, "mismo color de icono");
            Assert.AreEqual(no.spriteState.highlightedSprite, yes.spriteState.highlightedSprite, "misma respuesta al apuntar");
        }

        [Test]
        public void Ninguna_respuesta_del_pedestal_usa_la_pastilla_primaria_por_defecto()
        {
            Assert.IsFalse(Pill(ButtonNamed("AcceptButton")).sprite.name.StartsWith("Button_Primary"));
            Assert.IsFalse(Pill(ButtonNamed("DeclineButton")).sprite.name.StartsWith("Button_Primary"));
        }

        [Test]
        public void En_el_vehiculo_confirmar_la_revision_es_primaria_y_en_EPP_vuelve_a_neutral()
        {
            Button yes = ButtonNamed("AcceptButton");
            SelectableStyle style = yes.GetComponent<SelectableStyle>();
            Sprite neutral = Pill(ButtonNamed("DeclineButton")).sprite;
            try
            {
                style.SetEmphasis(true);
                StringAssert.StartsWith("Button_Primary", Pill(yes).sprite.name, "Confirmar revisión = Primary");
                style.SetEmphasis(false);
                Assert.AreEqual(neutral, Pill(yes).sprite, "en EPP, igual que «No»");
            }
            finally
            {
                style.SetEmphasis(false);
            }
        }

        [Test]
        public void La_navegacion_de_EPP_no_usa_la_pastilla_primaria()
        {
            Button next = ButtonNamed("NextZoneButton"), previous = ButtonNamed("PreviousZoneButton");
            Assert.IsFalse(Pill(next).sprite.name.StartsWith("Button_Primary"), "sin coral para saltarse la estación");
            Assert.AreEqual(Pill(previous).sprite, Pill(next).sprite, "las dos flechas pesan lo mismo");
        }
    }
}
