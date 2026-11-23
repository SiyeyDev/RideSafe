using System.IO;
using System.Linq;
using System.Text;
using RideSafe.Module01;
using RideSafe.Module01.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Lo de la reunión del 2026-11-19 que toca prefabs, perfiles y escena, por pasos sueltos para no
/// rehacer lo que no cambió (ver la nota «RunBatch completo ensucia»). Para -executeMethod.
/// </summary>
public static class Module01Meeting1119
{
    /// <summary>-executeMethod Module01Meeting1119.RunBatch</summary>
    public static void RunBatch()
    {
        Module01MeetingTerms.Apply();
        RideSafe.UI.EditorTools.UIComposition.ApplyBeginBelowLogo();
        RideSafe.UI.EditorTools.UIAchievementPanel.ApplyAwardHeight();
        BuildDrivetrainPodium();
        BuildScooterBrakesPodium();
        AssetDatabase.SaveAssets();

        // Perfiles (giros y modelos del podio): StageOpenScene también mueve cosas en la escena, así
        // que esa escena no se guarda; solo los assets de los perfiles.
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        Module01VehicleStaging.StageOpenScene();
        AssetDatabase.SaveAssets();

        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        Module01PresentationBuilder.ApplyStationInstructionSize();
        OnePairOfShoes();
        EditorSceneManager.SaveOpenScenes();
        Probe();
    }

    /// <summary>
    /// -executeMethod Module01Meeting1119.RemountSteering. De costado (tarea 11) la anchura ya no
    /// separa los puntos del manubrio: el de la dirección, en un puño, caía encima del de los frenos
    /// y este le tapaba el clic (PlayMode, 2026-11-19). Baja al centro de su pieza (el tenedor de la
    /// bici, el tren delantero de la patineta) y se guarda la escena.
    /// </summary>
    public static void RemountSteering()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        Module01VehicleStaging.MountOnPartCenter("point_steering");
        EditorSceneManager.SaveOpenScenes();
    }

    /// <summary>-executeMethod Module01Meeting1119.ProbeDoors: la puerta que abre el módulo y todo lo que se le parece.</summary>
    public static void ProbeDoors()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        StringBuilder log = new StringBuilder();
        Module01Experience exp = Object.FindAnyObjectByType<Module01Experience>(FindObjectsInactive.Include);
        Transform door = new SerializedObject(exp).FindProperty("_door").objectReferenceValue as Transform;
        log.AppendLine($"_door = {(door == null ? "null" : Path(door))} pos={door?.position.ToString("F3")} rot={door?.eulerAngles.ToString("F1")} prefab={(door == null ? "" : PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(door.gameObject))}");
        Bounds near = new Bounds(door.position, new Vector3(8f, 8f, 8f));
        foreach (Renderer r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            string n = r.name.ToLowerInvariant();
            bool doorish = n.Contains("door") || n.Contains("puerta") || n.Contains("porton") || n.Contains("portón") || n.Contains("garage") || n.Contains("gate") || r is SpriteRenderer;
            if (doorish && near.Contains(r.bounds.center))
                log.AppendLine($"{Path(r.transform)} {r.GetType().Name} active={r.gameObject.activeInHierarchy} enabled={r.enabled} center={r.bounds.center.ToString("F3")} size={r.bounds.size.ToString("F3")} prefab={PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(r.gameObject)}");
        }
        log.AppendLine("=== mismo nombre que _door");
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == door.name)
                log.AppendLine($"{Path(t)} pos={t.position.ToString("F3")} active={t.gameObject.activeInHierarchy}");
        File.WriteAllText(OutPath("probe-doors.txt"), log.ToString());
    }

    /// <summary>-executeMethod Module01Meeting1119.ProbeItems: cómo están montados los EPP que se van a tocar.</summary>
    public static void ProbeItems()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        StringBuilder log = new StringBuilder();
        var ids = new[] { "sandals", "headphones", "multitool", "cargo_secured" };
        foreach (WorldObjectTaskEntity e in Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!ids.Contains(e.ItemId)) continue;
            log.AppendLine($"=== {e.ItemId}: {Path(e.transform)} active={e.gameObject.activeInHierarchy} pos={e.transform.position.ToString("F3")} rot={e.transform.eulerAngles.ToString("F1")} scale={e.transform.lossyScale.ToString("F3")} prefab={PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(e.gameObject)}");
            foreach (Collider c in e.GetComponentsInChildren<Collider>(true))
                log.AppendLine($"   collider {Path(c.transform)} {c.GetType().Name} bounds={c.bounds.center.ToString("F3")}/{c.bounds.size.ToString("F3")}");
            foreach (Transform t in e.GetComponentsInChildren<Transform>(true))
            {
                Renderer r = t.GetComponent<Renderer>();
                MeshFilter mf = t.GetComponent<MeshFilter>();
                string mats = r == null ? "" : string.Join(",", r.sharedMaterials.Select(m => m == null ? "null" : $"{m.name}[{AssetDatabase.GetAssetPath(m)}] normal={(m.HasProperty("_BumpMap") && m.GetTexture("_BumpMap") != null ? m.GetTexture("_BumpMap").name + " x" + m.GetFloat("_BumpScale") : "-")} smooth={(m.HasProperty("_Smoothness") ? m.GetFloat("_Smoothness").ToString("F2") : "-")}"));
                log.AppendLine($"   {Path(t)} lp={t.localPosition.ToString("F3")} lr={t.localEulerAngles.ToString("F1")} ls={t.localScale.ToString("F3")} active={t.gameObject.activeSelf}"
                    + (mf != null && mf.sharedMesh != null ? $" mesh={mf.sharedMesh.name}[{AssetDatabase.GetAssetPath(mf.sharedMesh)}]" : "")
                    + (r != null ? $" bounds={r.bounds.center.ToString("F3")}/{r.bounds.size.ToString("F3")} mats={mats}" : ""));
            }
        }
        log.AppendLine("=== Slippers.fbx en la escena");
        foreach (MeshFilter mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (mf.sharedMesh != null && AssetDatabase.GetAssetPath(mf.sharedMesh).Contains("Slippers"))
                log.AppendLine($"{Path(mf.transform)} active={mf.gameObject.activeInHierarchy}");
        log.AppendLine("=== Slippers.fbx");
        GameObject slippers = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Models/CITY/MODELADOS 3d/Slippers.fbx");
        foreach (Renderer r in slippers.GetComponentsInChildren<Renderer>(true))
            log.AppendLine($"{Path(r.transform)} bounds={r.bounds.size.ToString("F3")} mats={string.Join(",", r.sharedMaterials.Select(m => m == null ? "null" : m.name + "[" + AssetDatabase.GetAssetPath(m) + "]"))}");
        File.WriteAllText(OutPath("probe-items.txt"), log.ToString());
    }

    /// <summary>
    /// El kit de arrastre de la bici para el podio (cliente, 2026-11-19, 50:10): la cadena, la corona y
    /// los piñones de <c>piezas ebike.fbx</c> más los <c>pedales</c> de <c>ebike.fbx</c>, que están en el
    /// mismo espacio. Fuera el disco de freno, que no es de la transmisión, y la manzana.
    /// </summary>
    public static void BuildDrivetrainPodium()
    {
        GameObject root = Unpacked("piezas ebike.fbx", "freno_de_disco", "manzana");
        GameObject bike = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Module01Library.Models + "ebike.fbx"));
        try
        {
            Transform pedals = bike.transform.Find("marco/pedales");
            if (pedals == null)
                throw new System.InvalidOperationException("ebike.fbx no tiene marco/pedales.");
            GameObject copy = Object.Instantiate(pedals.gameObject, pedals.position, pedals.rotation);
            copy.name = "pedales";
            copy.transform.localScale = pedals.lossyScale;
            copy.transform.SetParent(root.transform, true);
        }
        finally
        {
            Object.DestroyImmediate(bike);
        }
        Save(root, VehicleProfiles.DrivetrainPodiumPath);
    }

    /// <summary>
    /// Los frenos de la patineta van al podio con el manubrio entero, como los de la bici (cliente,
    /// 2026-11-19, 41:23): la parte de arriba que Daniel separó en <c>piezas e scooter.fbx</c> (ef550e3),
    /// sin ruedas ni luz trasera. Las manetas se llaman igual que en la patineta, así que se delinean.
    /// </summary>
    public static void BuildScooterBrakesPodium() =>
        Save(Unpacked("piezas e scooter.fbx", "llanta_delantera1", "llanta_tracera1", "luz_trasera1"), VehicleProfiles.ScooterBrakesPodiumPath);

    private static GameObject Unpacked(string fbx, params string[] without)
    {
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(Module01Library.Models + fbx);
        if (asset == null)
            throw new System.InvalidOperationException("No carga " + fbx);
        GameObject root = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        PrefabUtility.UnpackPrefabInstance(root, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        foreach (string name in without)
        {
            Transform part = root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name);
            // Daniel ya sacó el disco de piezas ebike.fbx (dd507b51): lo que no está, no hay que quitarlo.
            if (part == null)
            {
                Debug.Log($"[M1-1119] {fbx} ya no trae {name}");
                continue;
            }
            Object.DestroyImmediate(part.gameObject);
        }
        return root;
    }

    private static void Save(GameObject root, string path)
    {
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
        root.name = System.IO.Path.GetFileNameWithoutExtension(path);
        PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        Debug.Log("[M1-1119] " + path);
    }

    /// <summary>
    /// «Calzado cerrado» traía dos pares en la misma entidad y al elegirlo se encendían los dos
    /// (cliente, 2026-11-19, 24:10). Se queda el primero (el objeto y «(1)»); los otros dos zapatos se
    /// apagan. La caja de clic, si la hay, se ajusta a lo que queda.
    /// </summary>
    public static void OnePairOfShoes()
    {
        WorldObjectTaskEntity shoes = Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .FirstOrDefault(e => e.ItemId == "shoes_ok");
        if (shoes == null)
            throw new System.InvalidOperationException("La escena no tiene shoes_ok.");
        foreach (string extra in new[] { "zapatos de seguridad (2)", "zapatos de seguridad (3)" })
        {
            Transform t = shoes.transform.Find(extra);
            if (t != null)
                t.gameObject.SetActive(false);
        }
        foreach (Collider c in shoes.GetComponents<Collider>())
            Debug.Log($"[M1-1119] Colisionador del calzado: {c.GetType().Name} bounds={c.bounds.size.ToString("F2")}");
        if (shoes.GetComponent<Collider>() is BoxCollider box)
        {
            Bounds local = new Bounds();
            bool first = true;
            foreach (Renderer r in shoes.GetComponentsInChildren<Renderer>(false))
                foreach (Vector3 corner in Corners(r.bounds))
                {
                    Vector3 p = shoes.transform.InverseTransformPoint(corner);
                    if (first) { local = new Bounds(p, Vector3.zero); first = false; }
                    else local.Encapsulate(p);
                }
            box.center = local.center;
            box.size = local.size;
        }
        EditorUtility.SetDirty(shoes.gameObject);
        EditorSceneManager.MarkSceneDirty(shoes.gameObject.scene);
    }

    private static System.Collections.Generic.IEnumerable<Vector3> Corners(Bounds b)
    {
        for (int i = 0; i < 8; i++)
            yield return b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
    }

    /// <summary>Volcado de lo que hay que medir antes de tocar nada. -executeMethod Module01Meeting1119.Probe</summary>
    public static void Probe()
    {
        StringBuilder log = new StringBuilder();
        foreach (string fbx in new[] { "piezas ebike.fbx", "piezas e scooter.fbx", "frenos.fbx", "ebike.fbx" })
        {
            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(Module01Library.Models + fbx);
            log.AppendLine("=== " + fbx);
            if (asset != null)
                Dump(asset.transform, "", log);
        }

        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        log.AppendLine("=== cámaras");
        foreach (Camera c in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var data = c.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            log.AppendLine($"{Path(c.transform)} active={c.isActiveAndEnabled} mask={Layers(c.cullingMask)} type={data?.renderType} stack={(data?.cameraStack == null ? "" : string.Join(",", data.cameraStack.Select(s => s == null ? "null" : s.name)))} depth={c.depth}");
        }
        log.AppendLine("=== subtítulos");
        foreach (Transform t in Object.FindObjectsByType<RideSafe.UI.SubtitleView>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                     .SelectMany(s => s.GetComponentsInChildren<Transform>(true)))
            log.AppendLine($"{Path(t)} layer={LayerMask.LayerToName(t.gameObject.layer)} pos={t.position.ToString("F2")}");
        log.AppendLine("=== calzado cerrado");
        foreach (WorldObjectTaskEntity e in Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                     .Where(e => e.ItemId.Contains("shoes") || e.ItemId.Contains("Shoes") || e.ItemId == "E04"))
        {
            log.AppendLine($"{Path(e.transform)} item={e.ItemId}");
            foreach (Renderer r in e.GetComponentsInChildren<Renderer>(true))
                log.AppendLine($"   {Path(r.transform)} bounds={r.bounds.center.ToString("F2")} size={r.bounds.size.ToString("F2")} enabled={r.enabled}");
        }
        log.AppendLine("=== logos (material o textura)");
        foreach (Renderer r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            foreach (Material m in r.sharedMaterials)
            {
                if (m == null) continue;
                Texture tex = m.HasProperty("_BaseMap") ? m.GetTexture("_BaseMap") : m.mainTexture;
                string n = (m.name + " " + (tex != null ? tex.name : "")).ToLowerInvariant();
                if (n.Contains("logo") || n.Contains("ridesafe") || n.Contains("marca"))
                    log.AppendLine($"{Path(r.transform)} mat={m.name} tex={(tex != null ? tex.name : "-")} center={r.bounds.center.ToString("F2")} size={r.bounds.size.ToString("F2")} prefab={PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(r.gameObject)}");
            }
        foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            foreach (UnityEngine.UI.Image img in c.GetComponentsInChildren<UnityEngine.UI.Image>(true))
                if (img.sprite != null && img.sprite.name.ToLowerInvariant().Contains("logo"))
                    log.AppendLine($"IMG {Path(img.transform)} sprite={img.sprite.name} pos={img.transform.position.ToString("F2")}");
        log.AppendLine("=== entidades (id)");
        log.AppendLine(string.Join(", ", Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None).Select(e => e.ItemId).OrderBy(s => s)));
        File.WriteAllText(OutPath("probe-1119.txt"), log.ToString());
    }

    private static string OutPath(string file) =>
        System.Environment.GetEnvironmentVariable("RIDESAFE_OUT") is string dir && dir.Length > 0
            ? System.IO.Path.Combine(dir, file)
            : "Docs/verification/" + file;

    private static void Dump(Transform t, string indent, StringBuilder log)
    {
        MeshFilter mf = t.GetComponent<MeshFilter>();
        Renderer r = t.GetComponent<Renderer>();
        log.AppendLine($"{indent}{t.name} lp={t.localPosition.ToString("F3")} mesh={(mf != null && mf.sharedMesh != null ? mf.sharedMesh.bounds.center.ToString("F3") + "/" + mf.sharedMesh.bounds.size.ToString("F3") : "-")}"
                       + (r != null ? $" world={r.bounds.center.ToString("F3")}" : ""));
        foreach (Transform child in t)
            Dump(child, indent + "  ", log);
    }

    private static string Path(Transform t) => t.parent == null ? t.name : Path(t.parent) + "/" + t.name;

    private static string Layers(int mask) =>
        string.Join("|", Enumerable.Range(0, 32).Where(i => (mask & (1 << i)) != 0).Select(LayerMask.LayerToName).Where(n => n.Length > 0));
}
