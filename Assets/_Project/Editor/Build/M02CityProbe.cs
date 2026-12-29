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
    public const string CityPath = "Assets/_Project/Scene/Prueba city/Modulo 2 prueba.unity"; // Daniel la renombró (10484c21)
    private static readonly string[] Prefixes = { "P1_", "P2_", "P3_", "T1_", "T2_", "Salto_", "C1_", "C3_", "G_", "Inicio_", "Fin_" };

    public static void Run()
    {
        // RIDESAFE_CITY: medir otra ciudad (p. ej. la renombrada por Daniel) sin tocar CityPath.
        string city = System.Environment.GetEnvironmentVariable("RIDESAFE_CITY") ?? CityPath;
        Scene scene = EditorSceneManager.OpenScene(city, OpenSceneMode.Single);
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

        // Las flechas guía marcan la ruta del alumno entre eventos: con ellas se traza el piloto de la demo.
        report.AppendLine("== Flechas guía (mundo, yaw)");
        foreach (Transform t in all.Where(t => t.GetComponent<Renderer>() != null && t.GetComponentsInParent<Transform>(true)
                     .Any(a => a.name.StartsWith("FLECHAS GUIA") || a.name.StartsWith("arrow suelo"))))
            report.AppendLine(t.name + " | " + t.position.ToString("F1") + " | " + t.eulerAngles.y.ToString("F0"));

        report.AppendLine("== Colliders: " + all.Count(t => t.GetComponent<Collider>() != null)
                          + " (MeshCollider " + all.Count(t => t.GetComponent<MeshCollider>() != null) + ")");
        report.AppendLine("== Cámaras: " + string.Join(", ", all.Where(t => t.GetComponent<Camera>() != null).Select(t => t.name)));
        report.AppendLine("== AudioListeners: " + all.Count(t => t.GetComponent<AudioListener>() != null));
        string occlusion = Path.Combine(Path.GetDirectoryName(city), Path.GetFileNameWithoutExtension(city), "OcclusionCullingData.asset");
        report.AppendLine("== Oclusión: " + (File.Exists(occlusion) ? occlusion : "no hay"));
        report.AppendLine("== Raíces: " + string.Join(", ", scene.GetRootGameObjects().Select(r => r.name)));

        string output = System.Environment.GetEnvironmentVariable("RIDESAFE_PROBE_OUT") ?? "Logs/city-probe.txt";
        File.WriteAllText(output, report.ToString());
        Debug.Log("[M02CityProbe] " + output);
    }

    /// <summary>
    /// Foto cenital de un trozo de la ciudad para trazar recorridos sin adivinar bordillos. Centro y lado en
    /// RIDESAFE_TOP="x,z,lado" (m); PNG en RIDESAFE_PROBE_OUT. 10 px por metro, con rejilla cada metro y
    /// líneas gruesas cada 5. -executeMethod M02CityProbe.TopDown
    /// </summary>
    public static void TopDown()
    {
        string[] arg = (System.Environment.GetEnvironmentVariable("RIDESAFE_TOP") ?? "5,555,40").Split(',');
        float x = float.Parse(arg[0], System.Globalization.CultureInfo.InvariantCulture);
        float z = float.Parse(arg[1], System.Globalization.CultureInfo.InvariantCulture);
        float side = float.Parse(arg[2], System.Globalization.CultureInfo.InvariantCulture);
        EditorSceneManager.OpenScene(CityPath, OpenSceneMode.Single);

        var camera = new GameObject("TopDown").AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = side / 2f;
        camera.transform.SetPositionAndRotation(new Vector3(x, 80f, z), Quaternion.Euler(90f, 0f, 0f)); // +z arriba, +x a la derecha
        camera.farClipPlane = 200f;
        int pixels = Mathf.RoundToInt(side * 10f);
        var target = new RenderTexture(pixels, pixels, 24);
        camera.targetTexture = target;
        camera.Render();
        RenderTexture.active = target;
        var image = new Texture2D(pixels, pixels, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, pixels, pixels), 0, 0);
        for (int m = 0; m <= Mathf.FloorToInt(side); m++)
        {
            int p = m * 10;
            float wx = x - side / 2f + m, wz = z - side / 2f + m;
            Color line = Mathf.Approximately(Mathf.Repeat(wx, 5f), 0f) ? Color.red : new Color(1f, 1f, 0f, 1f);
            Color lineZ = Mathf.Approximately(Mathf.Repeat(wz, 5f), 0f) ? Color.red : new Color(1f, 1f, 0f, 1f);
            for (int i = 0; i < pixels; i++)
            {
                if (p < pixels) image.SetPixel(p, i, Color.Lerp(image.GetPixel(p, i), line, 0.5f));
                if (p < pixels) image.SetPixel(i, p, Color.Lerp(image.GetPixel(i, p), lineZ, 0.5f));
            }
        }
        string output = System.Environment.GetEnvironmentVariable("RIDESAFE_PROBE_OUT") ?? "Logs/top-down.png";
        File.WriteAllBytes(output, image.EncodeToPNG());
        RenderTexture.active = null;
        Debug.Log("[M02CityProbe] " + output + " esquina inferior izquierda = (" + (x - side / 2f) + ", " + (z - side / 2f) + ")");
    }
}
