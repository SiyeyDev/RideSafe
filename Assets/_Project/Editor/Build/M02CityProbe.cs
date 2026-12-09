using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Mide la ciudad del M2 de Daniel sin abrir el Editor: posición mundial de cada marca, el suelo bajo
/// ella (y si tiene collider), cámaras y oclusión. -executeMethod M02CityProbe.Run; escribe en
/// RIDESAFE_PROBE_OUT o en Logs/city-probe.txt.
/// </summary>
public static class M02CityProbe
{
    public const string CityPath = "Assets/_Project/Scene/Prueba city/prueba modulo 2 ciudad 1.unity";
    private static readonly string[] Prefixes = { "P1_", "P2_", "P3_", "T1_", "T2_", "Salto_", "C1_", "C3_", "G_" };

    public static void Run()
    {
        Scene scene = EditorSceneManager.OpenScene(CityPath, OpenSceneMode.Single);
        var report = new StringBuilder();
        Transform[] all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();

        report.AppendLine("== Marcas (mundo) y suelo debajo");
        foreach (Transform t in all.Where(t => Prefixes.Any(p => t.name.StartsWith(p)) && !t.name.EndsWith("_Texto"))
                     .OrderBy(t => t.name))
        {
            Vector3 p = t.position;
            string ground = Physics.Raycast(p + Vector3.up * 5f, Vector3.down, out RaycastHit hit, 20f)
                ? "suelo y=" + hit.point.y.ToString("F3") + " collider=" + hit.collider.name + " (" + hit.collider.GetType().Name + ")"
                : "SIN collider debajo";
            report.AppendLine(t.name + " | pos " + p.ToString("F2") + " | yaw " + t.eulerAngles.y.ToString("F0") + " | " + ground);
        }

        report.AppendLine("== Colliders: " + all.Count(t => t.GetComponent<Collider>() != null)
                          + " (MeshCollider " + all.Count(t => t.GetComponent<MeshCollider>() != null) + ")");
        report.AppendLine("== Cámaras: " + string.Join(", ", all.Where(t => t.GetComponent<Camera>() != null).Select(t => t.name)));
        report.AppendLine("== AudioListeners: " + all.Count(t => t.GetComponent<AudioListener>() != null));
        string occlusion = Path.Combine(Path.GetDirectoryName(CityPath), Path.GetFileNameWithoutExtension(CityPath), "OcclusionCullingData.asset");
        report.AppendLine("== Oclusión: " + (File.Exists(occlusion) ? occlusion : "no hay"));
        report.AppendLine("== Raíces: " + string.Join(", ", scene.GetRootGameObjects().Select(r => r.name)));

        string output = System.Environment.GetEnvironmentVariable("RIDESAFE_PROBE_OUT") ?? "Logs/city-probe.txt";
        File.WriteAllText(output, report.ToString());
        Debug.Log("[M02CityProbe] " + output);
    }
}
