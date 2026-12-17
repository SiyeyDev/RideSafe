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

    /// <summary>
    /// -executeMethod Module01Review1204.RunHeadlightOnly: T3. La luz delantera de la mesa y del pedestal
    /// pasa de la linterna (<c>luz grontal.fbx</c>) a la <c>lintarna.fbx</c> de Daniel que declara E02 en
    /// <see cref="Module01Library"/>: «el mismo tipo de faro en la mesa, el detalle y la revisión».
    /// </summary>
    public static void RunHeadlightOnly()
    {
        string spec = Module01Library.All.First(e => e.ItemId == "light_front").Model;
        GameObject lamp = VehicleProfiles.LoadPodiumModel(spec)
            ?? throw new System.InvalidOperationException("No carga " + spec);

        const string itemPath = "Assets/_Project/Module01/Data/Items/SO_Item_light_front.asset";
        var item = new SerializedObject(AssetDatabase.LoadAssetAtPath<SafetyItemSO>(itemPath));
        item.FindProperty("_displayPrefab").objectReferenceValue = lamp;
        // Abre en tres cuartos y el giro del pedestal (mismo sentido) lleva la lente al frente: con 145
        // abría de perfil y a los 90° enseñaba la parte de atrás (video del 2026-12-05).
        item.FindProperty("_presentation.InitialYaw").floatValue = 10f;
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
        Debug.Log($"[M1-1204] faro en la mesa: {b.center:F3} / {b.size:F3}");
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
            model = Module01SceneEntities.InstantiateDisplay(lamp).transform;
            model.SetParent(t, false);
            model.name = lamp.name;
        }
        // La lente de lintarna.fbx mira a +X.
        Vector3 toViewer = Module01Meeting1122.ToViewer(entity, before.center);
        model.rotation = Quaternion.AngleAxis(TableYaw, Vector3.up) * Quaternion.FromToRotation(Vector3.right, toViewer) * lamp.transform.rotation;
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

    /// <summary>
    /// -executeMethod Module01Review1204.ProbeEntrance: T5, solo lectura. Desde la primera mesa, fotos en
    /// abanico y en RIDESAFE_OUT/probe-entrance.txt lo que hay en el hueco de la puerta: qué renderer y
    /// material es el piso y cuál la pared, por rayos.
    /// </summary>
    public static void ProbeEntrance()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        Transform anchor = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .First(t => t.name == "anchor_table_entrance");
        Vector3 eye = new Vector3(anchor.position.x, 1.6f, anchor.position.z);
        var log = new System.Text.StringBuilder($"anchor {anchor.position:F3} yaw {anchor.eulerAngles.y:F0}\n");
        // Colliders de malla temporales: la escena casi no tiene colliders.
        var temp = Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)
            .Where(r => r.GetComponent<Collider>() == null && r.GetComponent<MeshFilter>()?.sharedMesh != null)
            .Select(r => (Component)r.gameObject.AddComponent<MeshCollider>()).ToList();
        for (int yaw = -150; yaw <= 150; yaw += 30)
        {
            Quaternion look = Quaternion.Euler(10f, anchor.eulerAngles.y + yaw, 0f);
            Shoot(eye, eye + look * Vector3.forward, $"entrance-yaw{yaw}.png");
            for (float pitch = -40f; pitch <= 10f; pitch += 10f)
            {
                Vector3 dir = Quaternion.Euler(-pitch, anchor.eulerAngles.y + yaw, 0f) * Vector3.forward;
                if (Physics.Raycast(eye, dir, out RaycastHit h, 15f))
                {
                    Renderer r = h.collider.GetComponent<Renderer>();
                    log.AppendLine($"yaw {yaw,4} pitch {pitch,4}: {AnimationUtility.CalculateTransformPath(h.collider.transform, null)} " +
                                   $"@{h.point:F2} dist {h.distance:F2} mat {(r != null ? string.Join(",", r.sharedMaterials.Select(m => m == null ? "null" : m.name)) : "-")}");
                }
            }
        }
        // El piso a ambos lados del portón, de arriba abajo: dentro (z < 6,6) y fuera.
        foreach (Collider c in Object.FindObjectsByType<Collider>(FindObjectsSortMode.None).Where(c => c.name == "Garage Floor Collider" || c.name.StartsWith("Door_Garage")))
            c.enabled = false;
        for (float z = 5.9f; z <= 9.5f; z += .3f)
            foreach (float x in new[] { 0f, 1.9f, 3.5f })
                if (Physics.Raycast(new Vector3(x, 2.5f, z), Vector3.down, out RaycastHit h, 4f))
                {
                    Renderer r = h.collider.GetComponent<Renderer>();
                    Material m = r != null ? r.sharedMaterials.FirstOrDefault() : null;
                    Color col = m != null && m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : Color.clear;
                    log.AppendLine($"floor x {x:F1} z {z:F1}: {AnimationUtility.CalculateTransformPath(h.collider.transform, null)} y {h.point.y:F3} " +
                                   $"mat {(m != null ? m.name + " " + AssetDatabase.GetAssetPath(m) : "-")} base {col} tex {(m != null && m.HasProperty("_BaseMap") ? m.GetTexture("_BaseMap")?.name : "-")}");
                }
        foreach (Renderer w in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.name.StartsWith("paredes_internas")).Take(1))
            log.AppendLine($"pared: {w.sharedMaterial.name} {AssetDatabase.GetAssetPath(w.sharedMaterial)} base {w.sharedMaterial.GetColor("_BaseColor")}");
        temp.ForEach(Object.DestroyImmediate);
        File.WriteAllText(Path.Combine(OutDir(), "probe-entrance.txt"), log.ToString());
    }

    /// <summary>Variante oscura del concreto de fuera, solo para la entrada del garaje (el del barrio no cambia).</summary>
    internal const string EntranceMaterialPath = "Assets/_Project/Module01/Art/Materials/M_Garage_EntranceConcrete.mat";
    private const string SourceConcrete = "Assets/_Project/Models/CITY/MODELADOS 3d/casas/Materiales/Floor_ConcretePlates.mat";
    /// <summary>El valor del concreto de fuera: 0,88 se leía como la pared (0,80); el terrazo de dentro es 0,70.</summary>
    internal const float EntranceValue = .5f;

    /// <summary>
    /// -executeMethod Module01Review1204.RunEntranceOnly: T5 (documento 24-11, 01:13). El concreto de fuera
    /// del portón, que se ve por el hueco desde la primera mesa, pasa a una variante más oscura; fotos antes
    /// y después con el portón oculto, como queda abierto en runtime. Idempotente.
    /// </summary>
    public static void RunEntranceOnly()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        PhotoEntrance("entrance-before");
        Material dark = AssetDatabase.LoadAssetAtPath<Material>(EntranceMaterialPath);
        if (dark == null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(EntranceMaterialPath));
            dark = new Material(AssetDatabase.LoadAssetAtPath<Material>(SourceConcrete));
            dark.SetColor("_BaseColor", new Color(EntranceValue, EntranceValue, EntranceValue, 1f));
            AssetDatabase.CreateAsset(dark, EntranceMaterialPath);
        }
        Renderer concrete = EntranceConcrete();
        Material[] mats = concrete.sharedMaterials;
        for (int i = 0; i < mats.Length; i++)
            if (mats[i] != null && AssetDatabase.GetAssetPath(mats[i]) == SourceConcrete) mats[i] = dark;
        concrete.sharedMaterials = mats;
        EditorUtility.SetDirty(concrete);
        Debug.Log($"[M1-1204] entrada: {concrete.name} {concrete.bounds.center:F2} {concrete.bounds.size:F2} -> {dark.name}");
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
        PhotoEntrance("entrance-after");
    }

    /// <summary>El concreto de fuera, justo delante del portón del garaje.</summary>
    internal static Renderer EntranceConcrete() =>
        Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Single(r => r.name == "concreto" && r.transform.parent != null && r.transform.parent.name == "barrio_exterior");

    internal static void PhotoEntrance(string name)
    {
        var doors = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.name.StartsWith("Door_Garage")).ToList();
        doors.ForEach(d => d.enabled = false);
        Transform anchor = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .First(t => t.name == "anchor_table_entrance");
        Vector3 eye = new Vector3(anchor.position.x, 1.6f, anchor.position.z);
        foreach (int yaw in new[] { -90, -60 })
            Shoot(eye, eye + Quaternion.Euler(15f, anchor.eulerAngles.y + yaw, 0f) * Vector3.forward, $"{name}-yaw{yaw}.png");
        doors.ForEach(d => d.enabled = true);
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
