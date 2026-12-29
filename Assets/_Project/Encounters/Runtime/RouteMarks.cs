using UnityEngine;
using UnityEngine.SceneManagement;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Las marcas de Daniel son esferas con una etiqueta hija «&lt;nombre&gt;_Texto». Sirven para diseñar y para que
    /// los eventos sepan dónde ocurren, pero el alumno no las ve: se apagan sus renderers, no los objetos.
    /// </summary>
    public static class RouteMarks
    {
        private const string LabelSuffix = "_Texto";
        private const string LegendName = "Leyenda";

        public static int HideDebugMarks()
        {
            int hidden = 0;
            for (int s = 0; s < SceneManager.sceneCount; s++)
                foreach (GameObject root in SceneManager.GetSceneAt(s).GetRootGameObjects())
                    foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                    {
                        // La leyenda de colores de las esferas (para los colaboradores) flota sobre la avenida.
                        if (t.name == LegendName)
                        {
                            hidden += Hide(t);
                            continue;
                        }
                        if (!t.name.EndsWith(LabelSuffix) || t.parent == null || t.parent.name + LabelSuffix != t.name)
                            continue;
                        hidden += Hide(t) + Hide(t.parent, recursive: false);
                    }
            return hidden;
        }

        private static int Hide(Transform t, bool recursive = true)
        {
            Renderer[] renderers = recursive ? t.GetComponentsInChildren<Renderer>(true) : t.GetComponents<Renderer>();
            foreach (Renderer renderer in renderers)
                renderer.enabled = false;
            return renderers.Length;
        }
    }
}
