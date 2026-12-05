using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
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

        // ---- Video del 04-12: los aros de dirección y presión flotaban fuera de su pieza ----------

        private const string ScenePath = "Assets/_Project/Scene/RideSafe_Garaje_v5.unity";

        private static Transform VehicleIn(Scene scene, VehicleProfileSO profile) =>
            scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true))
                .First(t => t.name == profile.Model.name && t.Find("mount_point_steering") != null);

        /// <summary>Distancia de cada mount del vehículo al vértice más cercano de su pieza, en m.</summary>
        private static (string point, float distance)[] MountGaps(Scene scene, string vehicle)
        {
            VehicleProfiles.TryGet(vehicle, out VehicleProfiles.Definition bike);
            VehicleProfileSO profile = VehicleProfiles.Load(bike);
            Transform root = VehicleIn(scene, profile);
            return bike.MountOverrides.Keys.Select(point =>
            {
                Vector3 mount = root.Find("mount_" + point).position;
                Transform part = root.GetComponentsInChildren<Transform>(true).First(t => t.name == profile.PartNameFor(point));
                float best = float.MaxValue;
                foreach (MeshFilter mf in Module01VehicleStaging.PartFilters(part))
                    foreach (Vector3 v in mf.sharedMesh.vertices)
                        best = Mathf.Min(best, Vector3.Distance(mount, mf.transform.TransformPoint(v)));
                return (point, best);
            }).ToArray();
        }

        /// <summary>
        /// Documento 24-11 y video 04-12: «mantenerlo anclado a la pieza». El aro de la dirección
        /// flotaba delante de la horquilla y el de presión sobre el portaequipaje.
        /// </summary>
        [TestCase("ebike")]
        [TestCase("escooter")]
        public void Mount_queda_sobre_la_malla_de_su_pieza(string vehicle)
        {
            // Si v5 ya está abierta se mide esa y no se cierra: cerrarla perdería lo no guardado.
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            bool openedHere = !scene.isLoaded;
            if (openedHere) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            try
            {
                var gaps = MountGaps(scene, vehicle);
                string report = string.Join(", ", gaps.Select(g => $"{g.point} {g.distance * 100f:F1} cm"));
                foreach (var g in gaps)
                    Assert.Less(g.distance, .01f, report);
            }
            finally
            {
                if (openedHere) EditorSceneManager.CloseScene(scene, true);
            }
        }

        /// <summary>Pasar dos veces el lote no mueve más los aros y los deja sobre su pieza.</summary>
        [TestCase("ebike")]
        [TestCase("escooter")]
        public void MoveEbikePoints_es_idempotente(string vehicle)
        {
            // Si v5 ya está abierta se mide esa y no se cierra: cerrarla perdería lo no guardado.
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            bool openedHere = !scene.isLoaded;
            if (!openedHere)
                Assert.Ignore("v5 está abierta: este test reescribe sus mounts y no debe tocar la del Editor.");
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            try
            {
                VehicleProfiles.TryGet(vehicle, out VehicleProfiles.Definition bike);
                VehicleProfileSO profile = VehicleProfiles.Load(bike);
                Transform root = VehicleIn(scene, profile);
                Vector3[] Run()
                {
                    foreach (var e in bike.MountOverrides) Module01VehicleStaging.MountOnPart(profile, e.Key, e.Value);
                    return bike.MountOverrides.Keys.Select(p => root.Find("mount_" + p).position).ToArray();
                }
                Vector3[] first = Run(), second = Run();
                for (int i = 0; i < first.Length; i++)
                    Assert.Less(Vector3.Distance(first[i], second[i]), .001f);
                foreach (var g in MountGaps(scene, vehicle))
                    Assert.Less(g.distance, .01f, g.point);
            }
            finally
            {
                if (openedHere) EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
