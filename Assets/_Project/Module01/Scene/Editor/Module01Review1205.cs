using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Ajustes del 2026-12-05 tras el video de la patineta. Entradas parciales; las fotos van a RIDESAFE_OUT.
/// </summary>
public static class Module01Review1205
{
    private const string Lamp = "Assets/_Project/Models/CITY/MODELADOS 3d/EPPS ESCENCIALES/lintarna.fbx";

    /// <summary>
    /// -executeMethod Module01Review1205.ProbeLamp: solo lectura. La jerarquía, medidas y materiales de
    /// <c>lintarna.fbx</c>, y fotos desde seis lados, para saber hacia dónde mira la lente.
    /// </summary>
    public static void ProbeLamp()
    {
        EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Lamp);
        var log = new System.Text.StringBuilder($"prefab {prefab.name} rot {prefab.transform.rotation.eulerAngles:F1} scale {prefab.transform.localScale:F3}\n");
        GameObject lamp = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        foreach (Transform t in lamp.GetComponentsInChildren<Transform>(true))
        {
            var r = t.GetComponent<Renderer>();
            log.AppendLine($"{AnimationUtility.CalculateTransformPath(t, lamp.transform),-40} local {t.localPosition:F3} rot {t.localEulerAngles:F0} scale {t.localScale:F3}"
                           + (r != null ? $" bounds {r.bounds.center:F3}/{r.bounds.size:F3} mats {string.Join(",", r.sharedMaterials.Select(m => m == null ? "null" : m.name))}" : ""));
        }
        Bounds b = lamp.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((a, c) => { a.Encapsulate(c); return a; });
        log.AppendLine($"total {b.center:F3} / {b.size:F3}");
        File.WriteAllText(Path.Combine(OutDir(), "probe-lamp.txt"), log.ToString());

        float d = b.extents.magnitude * 2.6f;
        foreach (var (name, dir) in new[] { ("+x", Vector3.right), ("-x", Vector3.left), ("+z", Vector3.forward), ("-z", Vector3.back),
                                            ("top", Vector3.up + Vector3.forward * .01f), ("34", new Vector3(-1f, .6f, -1f)) })
            Module01Review1204.Shoot(b.center + dir.normalized * d, b.center, $"lamp-{name}.png");
        Debug.Log("[M1-1205] " + log);
    }

    /// <summary>-executeMethod Module01Review1205.ProbeArtLamp: solo lectura. Dónde dejó el artista la lintarna y dónde está E02 en v5.</summary>
    public static void ProbeArtLamp()
    {
        var log = new System.Text.StringBuilder();
        UnityEngine.SceneManagement.Scene work = EditorSceneManager.OpenScene(RideSafe.Module01.Editor.Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        UnityEngine.SceneManagement.Scene art = EditorSceneManager.OpenScene(RideSafe.Module01.Editor.Module01ArtEpp.ArtScene, OpenSceneMode.Additive);
        foreach (GameObject g in art.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject)
                     .Where(g => RideSafe.Module01.Editor.Module01ArtEpp.SourceOf(g) == Lamp && PrefabUtility.IsAnyPrefabInstanceRoot(g)))
            log.AppendLine($"art {AnimationUtility.CalculateTransformPath(g.transform, null)} active {g.activeInHierarchy} pos {g.transform.position:F3} rot {g.transform.eulerAngles:F0} lossy {g.transform.lossyScale:F3} collected {RideSafe.Module01.Editor.Module01ArtEpp.Collect(art).Contains(g)}");
        foreach (var e in Object.FindObjectsByType<RideSafe.Module01.WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(e => e.ItemId == "light_front"))
            log.AppendLine($"v5 entity {AnimationUtility.CalculateTransformPath(e.transform, null)} scene {e.gameObject.scene.name} pos {e.transform.position:F3}");
        Transform anchor = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(t => t.name == "anchor_" + RideSafe.Module01.Editor.Module01Library.StopOf("light_front") && t.gameObject.scene == work);
        log.AppendLine($"anchor {anchor?.name} {anchor?.position:F3}");
        File.WriteAllText(Path.Combine(OutDir(), "probe-art-lamp.txt"), log.ToString());
    }

    /// <summary>
    /// -executeMethod Module01Review1205.PhotoMarkers: solo lectura. Aro pendiente, aro con el rayo encima y
    /// el centro a medio llenar, y ✓ revisado, sobre pared clara y fondo oscuro → markers-states.png.
    /// </summary>
    public static void PhotoMarkers()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Vector3 eye = new Vector3(0f, 0f, -.6f);
        var unlit = Shader.Find("Universal Render Pipeline/Unlit");
        foreach (var (y, grey) in new[] { (.09f, .93f), (-.09f, .05f) })
        {
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.transform.position = new Vector3(0f, y, .05f);
            quad.transform.localScale = new Vector3(.6f, .18f, 1f);
            var m = new Material(unlit);
            m.SetColor("_BaseColor", new Color(grey, grey, grey));
            quad.GetComponent<Renderer>().sharedMaterial = m;
        }
        var canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        int i = 0;
        foreach (float y in new[] { .09f, -.09f })
            for (int state = 0; state < 3; state++, i++)
            {
                var point = new GameObject("point_" + i);
                point.transform.SetParent(canvas.transform, false);
                point.transform.position = new Vector3((state - 1) * .15f, y - RideSafe.Module01.InspectionMarker.DotLift, 0f);
                point.AddComponent<SphereCollider>();
                var entity = point.AddComponent<RideSafe.Module01.WorldObjectTaskEntity>();
                var billboard = new GameObject("Marker", typeof(RectTransform));
                billboard.transform.SetParent(point.transform, false);
                var glyph = new GameObject("Glyph").AddComponent<TMPro.TextMeshPro>();
                glyph.transform.SetParent(billboard.transform, false);
                var marker = point.AddComponent<RideSafe.Module01.InspectionMarker>();
                marker.ConfigureForTests(glyph, billboard.transform);
                marker.SetHighlighted(true);
                if (state == 1)
                {
                    entity.OnPointerEnter(new UnityEngine.EventSystems.PointerEventData(null));
                    marker.TickForTests(1f);
                    marker.TickFillForTests(RideSafe.Module01.FeedbackTiming.SelectDwell * .6f);
                }
                if (state == 2)
                {
                    marker.SetResolved(true);
                    marker.TickForTests(1f);
                }
                billboard.transform.rotation = Quaternion.LookRotation(billboard.transform.position - eye, Vector3.up);
            }
        Canvas.ForceUpdateCanvases();
        Module01Review1204.Shoot(eye, Vector3.zero, "markers-states.png");
    }

    /// <summary>-executeMethod Module01Review1205.ProbeScooterParts: solo lectura. Caja de cada pieza de la patineta, en el prefab.</summary>
    public static void ProbeScooterParts()
    {
        RideSafe.Module01.Editor.VehicleProfiles.TryGet("escooter", out var def);
        GameObject model = (GameObject)Object.Instantiate(RideSafe.Module01.Editor.VehicleProfiles.Load(def).Model);
        var log = new System.Text.StringBuilder();
        Bounds all = model.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((a, c) => { a.Encapsulate(c); return a; });
        log.AppendLine($"vehiculo {all.center:F3} / {all.size:F3}");
        foreach (string name in new[] { "Manubrio", "freno_de", "freno_iz", "display", "neumatico", "llanta_tracera", "luz_freontal", "luz_trasera" })
            foreach (Transform t in model.GetComponentsInChildren<Transform>(true).Where(t => t.name == name))
            {
                var r = t.GetComponent<Renderer>();
                log.AppendLine($"{name,-15} {(r != null ? $"{r.bounds.center:F3} / {r.bounds.size:F3}" : "sin renderer")}");
            }
        Object.DestroyImmediate(model);
        File.WriteAllText(Path.Combine(OutDir(), "probe-scooter.txt"), log.ToString());
    }

    private static string OutDir() => System.Environment.GetEnvironmentVariable("RIDESAFE_OUT") ?? "Docs/verification";
}
