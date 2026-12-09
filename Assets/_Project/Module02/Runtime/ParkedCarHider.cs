using System.Collections;
using UnityEngine;

namespace RideSafe.Module02
{
    /// <summary>
    /// Oculta los carros quietos de la escena de arte donde ahora circula el tráfico. Los del barrio se quedan
    /// parqueados. Solo actúa al jugar: no modifica la escena de arte.
    /// </summary>
    public class ParkedCarHider : MonoBehaviour
    {
        [SerializeField] private AdditiveSceneLoader _city;
        [SerializeField] private string _carName = "Car";
        [Tooltip("Zona, vista desde arriba, donde los carros sí se quedan: x, z, ancho y fondo.")]
        [SerializeField] private Rect _keepArea;

        private IEnumerator Start()
        {
            while (!_city.IsLoaded)
                yield return null;
            foreach (MeshRenderer mesh in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude))
                if (IsParkedCar(mesh) && !_keepArea.Contains(new Vector2(mesh.bounds.center.x, mesh.bounds.center.z)))
                    mesh.gameObject.SetActive(false);
        }

        private bool IsParkedCar(MeshRenderer mesh) =>
            mesh.gameObject.scene == _city.Scene && (mesh.name == _carName || mesh.name.StartsWith(_carName + " ("));
    }
}
