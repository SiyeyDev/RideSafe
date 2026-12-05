using System.IO;
using System.Linq;
using RideSafe.Module01;
using RideSafe.Module01.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Lo que el video del 04-12 dejó a medias (plan 2026-12-04-m1-pendientes-video-04-12). Entradas
/// parciales e idempotentes, como <see cref="Module01Review1130"/>; las fotos van a RIDESAFE_OUT.
/// </summary>
public static class Module01Review1204
{
    /// <summary>-executeMethod Module01Review1204.RunMountsOnly: T1, aros de la e-bike sobre su pieza.</summary>
    public static void RunMountsOnly()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        Module01Review1130.MoveEbikePoints();
        EditorSceneManager.SaveOpenScenes();
        PhotoMounts();
        Debug.Log("[M1-1204] aros movidos");
    }

    /// <summary>-executeMethod Module01Review1204.RunThumbnailsOnly: T2, miniaturas de los puntos del vehículo.</summary>
    public static void RunThumbnailsOnly()
    {
        VehiclePartRenderer.RenderAll();
        Debug.Log("[M1-1204] miniaturas del vehículo");
    }

    /// <summary>-executeMethod Module01Review1204.PhotoMountsOnly: solo las fotos, sin guardar.</summary>
    public static void PhotoMountsOnly()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        PhotoMounts();
    }

    /// <summary>La e-bike de costado y de cerca, con una bolita en cada mount (el aro es UI de runtime).</summary>
    private static void PhotoMounts()
    {
        Transform bike = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .First(t => t.name == "ebike" && t.Find("mount_point_steering") != null);
        bool wasActive = bike.gameObject.activeSelf;
        bike.gameObject.SetActive(true);
        var dots = bike.Cast<Transform>().Where(t => t.name.StartsWith("mount_")).Select(m =>
        {
            GameObject dot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(dot.GetComponent<Collider>());
            dot.transform.position = m.position;
            dot.transform.localScale = Vector3.one * .035f;
            dot.GetComponent<Renderer>().sharedMaterial = Magenta();
            return dot;
        }).ToList();
        Bounds b = bike.GetComponentsInChildren<Renderer>().Aggregate(new Bounds(bike.position, Vector3.zero), (acc, r) => { acc.Encapsulate(r.bounds); return acc; });
        Vector3 side = bike.TransformDirection(Vector3.forward).normalized;
        Shoot(b.center + side * 1.6f + Vector3.up * .25f, b.center, "mounts-side.png");
        Vector3 steer = bike.Find("mount_point_steering").position;
        Shoot(steer + side * .55f + Vector3.up * .1f, steer, "mounts-cockpit.png");
        Vector3 wheels = bike.Find("mount_point_wheels").position;
        Shoot(wheels + side * .7f + Vector3.up * .1f, wheels, "mounts-wheels.png");
        dots.ForEach(Object.DestroyImmediate);
        bike.gameObject.SetActive(wasActive);
    }

    private static Material Magenta()
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        m.SetColor("_BaseColor", Color.magenta);
        return m;
    }

    internal static void Shoot(Vector3 eye, Vector3 target, string file)
    {
        var cam = new GameObject("shot").AddComponent<Camera>();
        cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(target - eye));
        cam.fieldOfView = 50f;
        cam.nearClipPlane = .02f;
        var rt = new RenderTexture(1280, 720, 24);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        File.WriteAllBytes(Path.Combine(OutDir(), file), tex.EncodeToPNG());
        RenderTexture.active = null;
        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(cam.gameObject);
        rt.Release();
    }

    private static string OutDir() => System.Environment.GetEnvironmentVariable("RIDESAFE_OUT") ?? "Docs/verification";
}
