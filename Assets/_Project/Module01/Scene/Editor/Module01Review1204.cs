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

    /// <summary>El faro que se revisa en la bici: «el mismo tipo de faro en la mesa, el detalle y la revisión».</summary>
    internal const string BikeLamp = "ebike.fbx#marco/tenedor/luz_delantera";

    /// <summary>
    /// -executeMethod Module01Review1204.RunHeadlightOnly: T3. La luz delantera de la mesa y del pedestal
    /// pasa de la linterna (<c>luz grontal.fbx</c>) al faro de la e-bike. Ojo: <c>Module01RealModels.Apply</c>
    /// vuelve a poner el modelo de <c>Module01Library</c>; tras él, repetir esta entrada.
    /// </summary>
    public static void RunHeadlightOnly()
    {
        GameObject lamp = VehicleProfiles.LoadPodiumModel(BikeLamp)
            ?? throw new System.InvalidOperationException("No carga " + BikeLamp);

        const string itemPath = "Assets/_Project/Module01/Data/Items/SO_Item_light_front.asset";
        var item = new SerializedObject(AssetDatabase.LoadAssetAtPath<SafetyItemSO>(itemPath));
        item.FindProperty("_displayPrefab").objectReferenceValue = lamp;
        item.FindProperty("_presentation.InitialYaw").floatValue = -35f;   // tres cuartos: se ve el anclaje
        item.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(item.targetObject);
        AssetDatabase.SaveAssets();

        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        WorldObjectTaskEntity entity = Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Single(e => e.ItemId == "light_front");
        PlaceTableModel(entity, lamp);
        EditorSceneManager.SaveOpenScenes();

        EppThumbnailRenderer.RenderOnly("light_front");
        Bounds b = Module01Meeting1122.RendererBounds(entity.transform);
        Vector3 toViewer = Module01Meeting1122.ToViewer(entity, b.center);
        Shoot(b.center + toViewer * .45f + Vector3.up * .25f, b.center, "headlight-table.png");
        Debug.Log($"[M1-1204] faro de la bici en la mesa: {b.center:F3} / {b.size:F3}");
    }

    /// <summary>
    /// La entidad era una instancia de la linterna con la entidad y la caja añadidas: se desempaqueta, se
    /// le quitan sus mallas y cuelga el faro. Después, siempre (idempotente): al ancho de E02 en
    /// <see cref="Module01Library"/>, apoyado donde estaba y con la lente de tres cuartos hacia la parada.
    /// </summary>
    private static void PlaceTableModel(WorldObjectTaskEntity entity, GameObject lamp)
    {
        Transform t = entity.transform;
        Bounds before = Module01Meeting1122.RendererBounds(t);
        Transform model = t.Find(lamp.name);
        if (model == null)
        {
            if (PrefabUtility.IsPartOfPrefabInstance(t.gameObject))
                PrefabUtility.UnpackPrefabInstance(PrefabUtility.GetOutermostPrefabInstanceRoot(t.gameObject),
                    PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            foreach (Transform child in t.Cast<Transform>().ToList())
                Object.DestroyImmediate(child.gameObject);
            Object.DestroyImmediate(t.GetComponent<MeshRenderer>());
            Object.DestroyImmediate(t.GetComponent<MeshFilter>());
            model = ((GameObject)Object.Instantiate(lamp, t)).transform;
            model.name = lamp.name;
        }
        // En la bici la lente mira al morro, que es la X baja del FBX.
        Vector3 toViewer = Module01Meeting1122.ToViewer(entity, before.center);
        model.rotation = Quaternion.AngleAxis(TableYaw, Vector3.up) * Quaternion.FromToRotation(Vector3.left, toViewer) * lamp.transform.rotation;
        model.localScale = lamp.transform.localScale;
        Bounds now = Module01Meeting1122.RendererBounds(t);
        float width = Module01Library.All.First(e => e.ItemId == "light_front").TargetWidth;
        model.localScale *= width / Mathf.Max(now.size.x, now.size.z, 1e-4f);
        now = Module01Meeting1122.RendererBounds(t);
        model.position += new Vector3(before.center.x - now.center.x, before.min.y - now.min.y, before.center.z - now.center.z);
        Module01Meeting1122.FitBox(entity);
        EditorUtility.SetDirty(t.gameObject);
    }

    /// <summary>Giro de la lente respecto a la parada: de tres cuartos, para que se lea el cuerpo y la lente.</summary>
    private const float TableYaw = -35f;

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
