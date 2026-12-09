using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RideSafe.Module02
{
    /// <summary>
    /// Carga la escena de arte sobre M02_Core sin modificarla: usa su cielo, niebla y luz, y apaga su
    /// cámara y su AudioListener porque mandan los del XRPlayer.
    /// </summary>
    public class AdditiveSceneLoader : MonoBehaviour
    {
        [SerializeField] private string _scenePath;

        public bool IsLoaded { get; private set; }
        public Scene Scene { get; private set; }

        private IEnumerator Start()
        {
            yield return Load();
            Scene = SceneManager.GetSceneByPath(_scenePath);
            foreach (GameObject root in Scene.GetRootGameObjects())
            {
                foreach (Camera cameraInArt in root.GetComponentsInChildren<Camera>(true))
                    cameraInArt.enabled = false;
                foreach (AudioListener listener in root.GetComponentsInChildren<AudioListener>(true))
                    listener.enabled = false;
            }
            SceneManager.SetActiveScene(Scene);
            IsLoaded = true;
        }

        private AsyncOperation Load()
        {
            var parameters = new LoadSceneParameters(LoadSceneMode.Additive);
#if UNITY_EDITOR
            // Permite darle Play sin añadir la ciudad a Build Settings.
            return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(_scenePath, parameters);
#else
            return SceneManager.LoadSceneAsync(_scenePath, parameters);
#endif
        }
    }
}
