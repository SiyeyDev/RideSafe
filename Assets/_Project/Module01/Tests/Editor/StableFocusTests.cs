using NUnit.Framework;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// El anti-rebote del foco (plan de la revisión del 24-11, T5): el SFX de foco suena una vez por
    /// entrada sostenida, no por fotograma, ni por un roce, ni al salir y volver enseguida (G12).
    /// </summary>
    public class StableFocusTests
    {
        [Test]
        public void Dispara_una_vez_tras_el_dwell_aunque_el_foco_siga()
        {
            var f = new StableFocus(FeedbackTiming.FocusDwell, FeedbackTiming.FocusCooldown);
            int n = 0;
            for (float t = 0; t < 2f; t += 1f / 72f)   // 2 s a 72 fps, puntero quieto
                if (f.Tick(true, t))
                    n++;
            Assert.AreEqual(1, n, "nada de un SFX por fotograma");
        }

        [Test]
        public void Un_roce_mas_corto_que_el_dwell_no_dispara()
        {
            var f = new StableFocus(FeedbackTiming.FocusDwell, FeedbackTiming.FocusCooldown);
            Assert.IsFalse(f.Tick(true, 0f));
            Assert.IsFalse(f.Tick(true, FeedbackTiming.FocusDwell * .5f));
            Assert.IsFalse(f.Tick(false, FeedbackTiming.FocusDwell * .6f));
        }

        [Test]
        public void Salir_y_volver_dentro_del_cooldown_no_repite()
        {
            var f = new StableFocus(.15f, .4f);
            f.Tick(true, 0f);
            Assert.IsTrue(f.Tick(true, .16f));
            f.Tick(false, .2f);
            f.Tick(true, .25f);
            Assert.IsFalse(f.Tick(true, .45f), "aún en cooldown");
        }

        [Test]
        public void Salir_y_volver_pasado_el_cooldown_vuelve_a_disparar()
        {
            var f = new StableFocus(.15f, .4f);
            f.Tick(true, 0f);
            Assert.IsTrue(f.Tick(true, .16f));
            f.Tick(false, .3f);
            f.Tick(true, .6f);
            Assert.IsTrue(f.Tick(true, .76f), "otra entrada sostenida, ya sin cooldown");
        }

        [Test]
        public void Reset_olvida_la_entrada_en_curso()
        {
            var f = new StableFocus(.15f, .4f);
            f.Tick(true, 0f);
            f.Reset();
            Assert.IsFalse(f.Tick(true, .16f), "tras limpiar, la entrada vuelve a empezar");
        }
    }
}
