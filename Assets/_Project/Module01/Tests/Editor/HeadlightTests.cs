using System.Linq;
using NUnit.Framework;
using RideSafe.Module01.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// Documento 24-11 (02:12) y video 04-12: la luz delantera parecía una linterna de mano. «Usar el
    /// mismo tipo de faro en la mesa, el detalle y la revisión de luces de la bicicleta». El EPP es
    /// <c>lintarna.fbx</c> de Daniel: faro de bici con abrazadera de manubrio (Charlie, 2026-12-05).
    /// </summary>
    public class HeadlightTests
    {
        private const string ScenePath = "Assets/_Project/Scene/RideSafe_Garaje_v5.unity";
        private const string ItemPath = "Assets/_Project/Module01/Data/Items/SO_Item_light_front.asset";
        private const string LampPath = Module01Library.Essentials + "lintarna.fbx";

        private static Mesh Lamp() =>
            VehicleProfiles.LoadPodiumModel(Module01Library.All.First(e => e.ItemId == "light_front").Model).GetComponent<MeshFilter>().sharedMesh;

        [Test]
        public void E02_es_la_lintarna_de_Daniel()
        {
            Assert.AreEqual(LampPath, Module01Library.All.First(e => e.ItemId == "light_front").Model);
            Assert.AreEqual(LampPath, AssetDatabase.GetAssetPath(Lamp()));
        }

        [Test]
        public void En_el_pedestal_va_la_lintarna()
        {
            SafetyItemSO item = AssetDatabase.LoadAssetAtPath<SafetyItemSO>(ItemPath);
            Assert.IsNotNull(item.DisplayPrefab);
            CollectionAssert.Contains(item.DisplayPrefab.GetComponentsInChildren<MeshFilter>(true).Select(f => f.sharedMesh).ToArray(), Lamp());
        }

        /// <summary>
        /// La suite completa corre «Usar modelos reales» (Module01DataTests) y devolvía la linterna al
        /// pedestal: la fuente es E02 en Module01Library, no el lote (2026-12-05).
        /// </summary>
        [Test]
        public void Usar_modelos_reales_conserva_la_lintarna()
        {
            Module01RealModels.Apply();
            SafetyItemSO item = AssetDatabase.LoadAssetAtPath<SafetyItemSO>(ItemPath);
            CollectionAssert.Contains(item.DisplayPrefab.GetComponentsInChildren<MeshFilter>(true).Select(f => f.sharedMesh).ToArray(), Lamp());
        }

        /// <summary>
        /// Revisión final 2026-12-05: si «Colocar los EPP como en la escena de arte» rehace la mesa, la copia
        /// de E02 es solo el faro, no la e-bike entera de la que cuelga (E02 es «ebike.fbx#hijo»).
        /// </summary>
        [Test]
        public void La_copia_de_la_mesa_es_solo_el_faro()
        {
            SafetyItemSO item = AssetDatabase.LoadAssetAtPath<SafetyItemSO>(ItemPath);
            GameObject copy = Module01SceneEntities.InstantiateDisplay(item.DisplayPrefab);
            try
            {
                Assert.IsNotNull(copy);
                Assert.IsNull(copy.transform.parent, "la copia cuelga de otra cosa");
                CollectionAssert.AreEqual(new[] { Lamp() },
                    copy.transform.root.GetComponentsInChildren<MeshFilter>(true).Select(f => f.sharedMesh).ToArray());
            }
            finally
            {
                if (copy != null) Object.DestroyImmediate(copy.transform.root.gameObject);
            }
        }

        [Test]
        public void En_la_mesa_va_la_lintarna()
        {
            // Si v5 ya está abierta se mide esa y no se cierra: cerrarla perdería lo no guardado.
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            bool openedHere = !scene.isLoaded;
            if (openedHere) scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            try
            {
                WorldObjectTaskEntity entity = scene.GetRootGameObjects()
                    .SelectMany(r => r.GetComponentsInChildren<WorldObjectTaskEntity>(true))
                    .Single(e => e.ItemId == "light_front");
                Mesh[] meshes = entity.GetComponentsInChildren<MeshFilter>(true).Select(f => f.sharedMesh).ToArray();
                CollectionAssert.Contains(meshes, Lamp(), "la mesa sigue con otro modelo");
                Assert.AreEqual(1, meshes.Length, "queda la linterna u otra malla además del faro");
            }
            finally
            {
                if (openedHere) EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
