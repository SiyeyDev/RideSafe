using NUnit.Framework;
using RideSafe.Tutorial;
using UnityEngine;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// Háptica ligera solo en acciones confirmadas (plan de la revisión del 24-11, T6d; G12): nunca en
    /// el foco ni el hover, «Sí» y «No» vibran igual, y una acción vibra una vez, en la mano del puntero.
    /// </summary>
    public class Module01HapticCuesTests
    {
        private sealed class FakeHaptics : IHapticFeedback
        {
            public int Pulses;
            public float LastAmplitude;
            public float LastSeconds;
            public XRNodeRole LastHand;

            public bool TryPulse(XRNodeRole hand, float amplitude, float seconds)
            {
                Pulses++;
                LastHand = hand;
                LastAmplitude = amplitude;
                LastSeconds = seconds;
                return true;
            }
        }

        private GameObject _go;
        private Module01HapticCues _haptics;
        private FakeHaptics _fake;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject("haptics");
            _haptics = _go.AddComponent<Module01HapticCues>();
            _fake = new FakeHaptics();
            _haptics.ConfigureForTests(_fake);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_go);

        [Test]
        public void El_hover_nunca_vibra()
        {
            for (int i = 0; i < 100; i++)
                _haptics.Handle(Module01Cue.FocusStable);
            Assert.AreEqual(0, _fake.Pulses);
        }

        [TestCase(Module01Cue.SectionTransition)]
        [TestCase(Module01Cue.ModuleComplete)]
        public void Las_transiciones_y_el_cierre_no_vibran(Module01Cue cue)
        {
            _haptics.Handle(cue);
            Assert.AreEqual(0, _fake.Pulses);
        }

        [Test]
        public void Si_y_No_vibran_igual()
        {
            _haptics.Handle(Module01Cue.ItemAdded);
            float yes = _fake.LastAmplitude, yesSeconds = _fake.LastSeconds;
            _haptics.Handle(Module01Cue.UiSelect);
            Assert.AreEqual(yes, _fake.LastAmplitude, 1e-4f, "la vibración no delata la opción correcta");
            Assert.AreEqual(yesSeconds, _fake.LastSeconds, 1e-4f);
        }

        [TestCase(Module01Cue.UiSelect)]
        [TestCase(Module01Cue.InspectionOpen)]
        [TestCase(Module01Cue.ItemAdded)]
        [TestCase(Module01Cue.ItemRemoved)]
        public void Una_accion_confirmada_vibra_una_vez_y_ligero(Module01Cue cue)
        {
            _haptics.Handle(cue);
            Assert.AreEqual(1, _fake.Pulses);
            Assert.AreEqual(XRNodeRole.RightHand, _fake.LastHand, "la mano del puntero");
            Assert.LessOrEqual(_fake.LastAmplitude, FeedbackTiming.HapticAmplitude);
            Assert.LessOrEqual(_fake.LastSeconds, FeedbackTiming.HapticSeconds);
        }

        [Test]
        public void Registrar_un_punto_vibra_algo_mas_pero_sigue_siendo_ligero()
        {
            _haptics.Handle(Module01Cue.Registered);
            Assert.AreEqual(1, _fake.Pulses);
            Assert.AreEqual(FeedbackTiming.HapticRegisteredAmplitude, _fake.LastAmplitude, 1e-4f);
            Assert.AreEqual(FeedbackTiming.HapticRegisteredSeconds, _fake.LastSeconds, 1e-4f);
        }

        [Test]
        public void Sin_implementacion_no_hace_nada()
        {
            _haptics.ConfigureForTests(null);
            Assert.DoesNotThrow(() => _haptics.Handle(Module01Cue.ItemAdded));
        }

        [Test]
        public void Escucha_los_cues_emitidos_por_el_sonido()
        {
            var cues = _go.AddComponent<Module01SoundCues>();
            cues.ConfigureForTests(null, new InspectionMarker[0]);
            _haptics.ConfigureForTests(_fake, cues);
            cues.HandleSelected(ScriptableObject.CreateInstance<SafetyItemSO>());
            Assert.AreEqual(1, _fake.Pulses, "un EPP añadido vibra una vez");
        }
    }
}
