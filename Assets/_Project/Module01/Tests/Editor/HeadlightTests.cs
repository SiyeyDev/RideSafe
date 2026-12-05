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
    /// mismo tipo de faro en la mesa, el detalle y la revisión de luces de la bicicleta».
    /// </summary>
    public class HeadlightTests
    {
        private const string ScenePath = "Assets/_Project/Scene/RideSafe_Garaje_v5.unity";
        private const string ItemPath = "Assets/_Project/Module01/Data/Items/SO_Item_light_front.asset";

        private static Mesh BikeLamp() =>
            VehicleProfiles.LoadPodiumModel(Module01Library.All.First(e => e.ItemId == "light_front").Model).GetComponent<MeshFilter>().sharedMesh;

        [Test]
        public void En_el_pedestal_va_el_faro_de_la_bici()
        {
            SafetyItemSO item = AssetDatabase.LoadAssetAtPath<SafetyItemSO>(ItemPath);
            Assert.IsNotNull(item.DisplayPrefab);
            CollectionAssert.Contains(item.DisplayPrefab.GetComponentsInChildren<MeshFilter>(true).Select(f => f.sharedMesh).ToArray(), BikeLamp());
        }

        /// <summary>
        /// La suite completa corre «Usar modelos reales» (Module01DataTests) y devolvía la linterna al
        /// pedestal: la fuente es E02 en Module01Library, no el lote (2026-12-05).
        /// </summary>
        [Test]
        public void Usar_modelos_reales_conserva_el_faro_de_la_bici()
        {
            Module01RealModels.Apply();
            SafetyItemSO item = AssetDatabase.LoadAssetAtPath<SafetyItemSO>(ItemPath);
            CollectionAssert.Contains(item.DisplayPrefab.GetComponentsInChildren<MeshFilter>(true).Select(f => f.sharedMesh).ToArray(), BikeLamp());
        }

        [Test]
        public void En_la_mesa_va_el_faro_de_la_bici()
        {
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            try
            {
                WorldObjectTaskEntity entity = scene.GetRootGameObjects()
                    .SelectMany(r => r.GetComponentsInChildren<WorldObjectTaskEntity>(true))
                    .Single(e => e.ItemId == "light_front");
                Mesh[] meshes = entity.GetComponentsInChildren<MeshFilter>(true).Select(f => f.sharedMesh).ToArray();
                CollectionAssert.Contains(meshes, BikeLamp(), "la mesa sigue con otro modelo");
                Assert.AreEqual(1, meshes.Length, "queda la linterna u otra malla además del faro");
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
