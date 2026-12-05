using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// Documento 24-11 (01:13): «el piso de la entrada del garaje se ve del mismo color que la pared».
    /// Medido el 04-12: el concreto de fuera del portón tenía valor 0,88 y la pared 0,80.
    /// </summary>
    public class GarageEntranceTests
    {
        private const string ScenePath = "Assets/_Project/Scene/RideSafe_Garaje_v5.unity";

        private static float Value(Material m) => m.GetColor("_BaseColor").grayscale;

        [Test]
        public void El_piso_de_la_entrada_es_mas_oscuro_que_la_pared()
        {
            // Si v5 ya está abierta se mide esa y no se cierra: cerrarla perdería lo no guardado.
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            bool openedHere = !scene.isLoaded;
            if (openedHere) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            try
            {
                Renderer[] all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Renderer>(true)).ToArray();
                Renderer concrete = all.Single(r => r.name == "concreto" && r.transform.parent?.name == "barrio_exterior");
                Renderer wall = all.First(r => r.name.StartsWith("paredes_internas"));
                float floor = concrete.sharedMaterials.Max(Value), walls = Value(wall.sharedMaterial);
                Assert.Less(floor, walls - .2f, $"piso {floor:F2} frente a pared {walls:F2}");
            }
            finally
            {
                if (openedHere) EditorSceneManager.CloseScene(scene, true);
            }
        }

        /// <summary>
        /// Documento 24-11 (01:13): «una sombra de contacto», para que desde la primera mesa la puerta se
        /// lea como algo que llega al suelo. Una franja oscura en el piso de fuera, pegada al umbral y a lo
        /// ancho del hueco del portón (Charlie, 2026-12-05: la hacemos nosotros).
        /// </summary>
        [Test]
        public void El_umbral_tiene_sombra_de_contacto()
        {
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            bool openedHere = !scene.isLoaded;
            if (openedHere) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            try
            {
                Renderer[] all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Renderer>(true)).ToArray();
                Bounds door = all.Single(r => r.name == "Door_Garage_Brown_5x" && r.transform.parent?.name == "House04").bounds;
                Renderer shadow = all.SingleOrDefault(r => r.name == "Entrance_ContactShadow");
                Assert.IsNotNull(shadow, "no hay sombra de contacto en la entrada");
                Bounds b = shadow.bounds;
                Assert.GreaterOrEqual(b.size.x, door.size.x, "no cubre el ancho del hueco");
                Assert.That(b.min.z, Is.InRange(door.center.z - .05f, door.max.z + .1f), "no empieza en el umbral");
                Assert.That(b.size.z, Is.InRange(.2f, .8f), "franja de contacto, no un charco");
                Assert.Less(b.max.y, door.min.y + .05f, "no está en el piso");
                Assert.AreEqual(UnityEngine.Rendering.ShadowCastingMode.Off, shadow.shadowCastingMode);
                Assert.GreaterOrEqual(shadow.sharedMaterial.renderQueue, 3000, "tiene que fundirse con el piso (transparente)");
            }
            finally
            {
                if (openedHere) EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
