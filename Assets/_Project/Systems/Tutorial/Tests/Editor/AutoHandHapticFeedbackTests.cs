using Autohand;
using NUnit.Framework;
using RideSafe.Tutorial.AutoHand;
using UnityEngine;

namespace RideSafe.Tutorial.Tests
{
    /// <summary>
    /// La vibración sin el servicio de entrada del tutorial (revisión 24-11, T6d): el módulo 1 corre
    /// en una escena sin AutoHandTutorialInputService y solo necesita <see cref="IHapticFeedback"/>.
    /// </summary>
    public class AutoHandHapticFeedbackTests
    {
        private GameObject _go;

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_go);

        [Test]
        public void La_cabeza_no_tiene_link_de_mano() =>
            Assert.IsNull(AutoHandControlMap.LinkFor(XRNodeRole.Head));

        [Test]
        public void Sin_mandos_conectados_no_vibra_y_lo_dice()
        {
            Assume.That(HandControllerLink.handRight == null, "Hay un mando de AutoHand vivo en el editor.");
            _go = new GameObject("haptics");
            IHapticFeedback haptics = _go.AddComponent<AutoHandHapticFeedback>();
            Assert.IsFalse(haptics.TryPulse(XRNodeRole.RightHand, .2f, .025f));
        }

        [Test]
        public void No_es_un_servicio_de_entrada_del_tutorial()
        {
            _go = new GameObject("haptics");
            Assert.IsNotInstanceOf<ITutorialInputService>(_go.AddComponent<AutoHandHapticFeedback>(),
                "solo vibra: registrarse como entrada cambiaría los validadores de la escena");
        }
    }
}
