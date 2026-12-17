using NUnit.Framework;
using UnityEngine;

namespace RideSafe.Module01.Tests
{
    /// <summary>Reunión 09-12: todos los aros del vehículo a la vez y un aro por llanta y por luz.</summary>
    public class Meeting1209Tests
    {
        [Test]
        public void Las_zonas_del_vehiculo_se_funden_y_cada_elemento_conserva_su_entidad()
        {
            var a = ScriptableObject.CreateInstance<ZoneSO>();
            var b = ScriptableObject.CreateInstance<ZoneSO>();
            var steering = ScriptableObject.CreateInstance<SafetyItemSO>();
            var wheels = ScriptableObject.CreateInstance<SafetyItemSO>();
            a.ConfigureForTests("cockpit", "M1/Zone_Cockpit", new[] { steering });
            b.ConfigureForTests("wheels", "M1/Zone_Wheels", new[] { wheels });

            ZoneSO merged = ZoneSO.Merge(new[] { a, b });

            Assert.AreEqual("cockpit", merged.ZoneId);
            CollectionAssert.AreEqual(new[] { steering, wheels }, merged.Items);
            Assert.AreEqual("cockpit", merged.EntityZoneId(0));
            Assert.AreEqual("wheels", merged.EntityZoneId(1), "La entidad de la escena se llama por su zona de origen");
            Assert.AreSame(a, merged.Primary, "El giro del vehículo sale de la primera zona");
            Assert.AreSame(a, ZoneSO.Merge(new[] { a }), "Con una sola zona no se crea otra");
            Assert.AreSame(a, a.Primary);
            Object.DestroyImmediate(merged);
        }

        [Test]
        public void El_eco_va_en_espejo_en_la_otra_pieza_y_el_rin_no_suma_otro()
        {
            Renderer Part(Vector3 at)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.transform.position = at;
                go.transform.localScale = Vector3.one * .6f;
                return go.GetComponent<Renderer>();
            }
            Renderer rear = Part(Vector3.zero), front = Part(new Vector3(0f, 0f, 1.2f)), rim = Part(new Vector3(0f, .02f, 1.2f));
            try
            {
                var echoes = VehicleStage.EchoPositions("point_wheels", new Vector3(0f, -.1f, -.3f), new[] { rear, front, rim });
                Assert.AreEqual(1, echoes.Count, "El rin está dentro de su llanta: un solo eco");
                Assert.That(Vector3.Distance(new Vector3(0f, -.1f, 1.5f), echoes[0]), Is.LessThan(.001f),
                    "Detrás en la llanta de atrás, delante en la de delante");
                CollectionAssert.IsEmpty(VehicleStage.EchoPositions("point_brakes", Vector3.zero, new[] { rear, front }),
                    "Las dos manetas llevan un solo aro");
            }
            finally
            {
                Object.DestroyImmediate(rear.gameObject);
                Object.DestroyImmediate(front.gameObject);
                Object.DestroyImmediate(rim.gameObject);
            }
        }
    }
}
