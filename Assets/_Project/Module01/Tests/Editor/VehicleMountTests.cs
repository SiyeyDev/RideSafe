using NUnit.Framework;
using RideSafe.Module01.Editor;
using UnityEngine;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// Las fracciones de los mounts se escribieron con el eje largo en X. El scooter de
    /// 2026-10-26 lo trae en Z: sin esto, «0,95 a lo largo» caía a un costado.
    /// </summary>
    public class VehicleMountTests
    {
        /// <summary>
        /// Revisión 24-11, T7: el anclaje va en una fracción de la caja de la <b>pieza</b>, con el eje
        /// largo del <b>vehículo</b>: una maneta es más ancha que larga y no por eso cambia la «u».
        /// </summary>
        [Test]
        public void En_la_pieza_la_u_sigue_el_eje_largo_del_vehiculo()
        {
            Bounds vehicle = new Bounds(Vector3.zero, new Vector3(2f, 1f, .5f));      // largo en X
            Bounds lever = new Bounds(new Vector3(.5f, .8f, 0f), new Vector3(.05f, .02f, .2f)); // más ancha que larga
            Vector3 p = Module01VehicleStaging.MountPositionInPart(lever, vehicle, new Vector3(.5f, .5f, .9f));
            Assert.AreEqual(.5f, p.x, 1e-5f, "u en el centro del largo de la pieza");
            Assert.AreEqual(.8f, p.y, 1e-5f);
            Assert.AreEqual(lever.min.z + .9f * lever.size.z, p.z, 1e-5f, "w hacia la punta de la maneta");
        }

        [Test]
        public void Con_el_eje_largo_en_X_la_u_va_a_lo_largo_de_X()
        {
            Bounds local = new Bounds(Vector3.zero, new Vector3(2f, 1f, .4f));
            Vector3 p = Module01VehicleStaging.MountPosition(local, new Vector3(1f, .5f, .5f));
            Assert.AreEqual(1f, p.x, 1e-4f);
            Assert.AreEqual(0f, p.z, 1e-4f);
        }

        [Test]
        public void Con_el_eje_largo_en_Z_la_u_va_a_lo_largo_de_Z()
        {
            Bounds local = new Bounds(Vector3.zero, new Vector3(.4f, 1f, 2f));
            Vector3 p = Module01VehicleStaging.MountPosition(local, new Vector3(1f, .5f, .5f));
            Assert.AreEqual(1f, p.z, 1e-4f, "u = 1 es el extremo alto del eje largo, que es Z.");
            Assert.AreEqual(0f, p.x, 1e-4f, "w = .5 es el centro del ancho, que ahora es X.");
        }
    }
}
