using NUnit.Framework;
using UnityEngine;

namespace RideSafe.Module01.Tests
{
    /// <summary>Revisión 24-11, T10: la primera «¡Felicitaciones!» centrada bajo el logo de la pared.</summary>
    public class AlignBelowMarkTests
    {
        [Test]
        public void Centra_la_tarjeta_en_x_del_logo()
        {
            Vector2 o = AlignBelowMark.OffsetFor(new Vector3(130f, 300f, 0f), 250f, 120f, 20f);
            Assert.AreEqual(130f, o.x, 1e-3f);
        }

        [Test]
        public void Deja_aire_visible_bajo_el_logo()
        {
            Vector2 o = AlignBelowMark.OffsetFor(new Vector3(0f, 300f, 0f), 250f, 120f, 20f);
            Assert.AreEqual(250f - 20f - 120f, o.y, 1e-3f); // borde superior 20 por debajo del borde inferior del logo
        }

        [Test]
        public void Limita_el_desplazamiento_no_la_posicion()
        {
            // Medido en escena: la caja del logro cuelga de su esquina y su centro ya estaba en x=500.
            Vector2 close = AlignBelowMark.StepFor(new Vector2(500f, 0f), new Vector2(520f, -30f), new Vector2(400f, 400f));
            Assert.AreEqual(new Vector2(20f, -30f), close);
            Vector2 far = AlignBelowMark.StepFor(new Vector2(500f, 0f), new Vector2(1500f, 0f), new Vector2(400f, 400f));
            Assert.AreEqual(400f, far.x, 1e-3f);
        }
    }
}
