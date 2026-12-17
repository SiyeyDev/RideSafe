using System.IO;
using System.Linq;
using RideSafe.Module01;
using RideSafe.Module01.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Lo de la reunión del 2026-11-19 que antes se esperaba de Daniel y no es diseño nuevo (Charlie,
/// 2026-11-22): la puerta doble del garaje, las chanclas y los tres EPP en vertical. Pasos sueltos e
/// idempotentes, para -executeMethod.
/// </summary>
public static class Module01Meeting1122
{
    private const string SlippersFbx = "Assets/_Project/Models/CITY/MODELADOS 3d/Slippers.fbx";

    /// <summary>-executeMethod Module01Meeting1122.Apply</summary>
    public static void Apply()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        HideDuplicateGarageDoor();
        AdoptDanielSlippers();
        StandUpright("cargo_secured", "multitool", "headphones");
        EditorSceneManager.SaveOpenScenes();
        // El material de las chanclas no se toca: Daniel rehízo su normal map y su brillo (dd507b51).
        EppThumbnailRenderer.RenderOnly("sandals", "cargo_secured", "multitool", "headphones");
        ShrinkWallLogo();
    }

    /// <summary>-executeMethod Module01Meeting1122.SandalsOnly: solo las chanclas, y su foto.</summary>
    public static void SandalsOnly()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        AdoptDanielSlippers();
        EditorSceneManager.SaveOpenScenes();
        EppThumbnailRenderer.RenderOnly("sandals");
    }

    /// <summary>
    /// «Hay dos puertas abiertas» (patineta [0:27]): la escena tiene dos <c>House04</c>, la del garaje
    /// y la copia que trajo el barrio de Daniel, 12 cm desplazada. El módulo levanta el portón de la
    /// primera y el de la copia se queda cerrado detrás, con su logo. Se apaga el de la copia.
    /// </summary>
    public static void HideDuplicateGarageDoor()
    {
        GameObject copy = GameObject.Find("--- ESCENARIO ---/barrio_exterior/House04/Door_Garage_Brown_5x");
        if (copy == null)
        {
            // Daniel lo quitó del barrio (2026-11-23): no hay nada que apagar.
            Debug.Log("[M1-1122] el barrio ya no trae portón duplicado");
            return;
        }
        Transform moved = new SerializedObject(Object.FindAnyObjectByType<Module01Experience>(FindObjectsInactive.Include))
            .FindProperty("_door").objectReferenceValue as Transform;
        if (moved == copy.transform)
            throw new System.InvalidOperationException("El portón del barrio es el que abre el módulo: no se apaga.");
        copy.SetActive(false);
        EditorUtility.SetDirty(copy);
    }

    /// <summary>
    /// Crocs → chanclas (cliente, 2026-11-19, 24:51). Las colocó Daniel (f7a995dc): sustituyó la
    /// entidad <c>H04_sandals</c> por dos <c>Slippers.fbx</c> sueltos en la raíz, sin entidad ni caja
    /// de clic, así que el EPP dejó de poder elegirse. Se adoptan tal cual los dejó él —sitio, tamaño
    /// y giro—: van a <c>epps</c> con el nombre de antes, su entidad y su caja ajustada a la malla.
    /// Antes de f7a995dc esto lo hacía <c>SandalsToSlippers</c> (rama <c>respaldo/reunion-19-11-nuestro</c>).
    /// </summary>
    public static void AdoptDanielSlippers()
    {
        if (Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Any(e => e.ItemId == "sandals"))
        {
            Debug.Log("[M1-1122] las chanclas ya son el EPP");
            return;
        }
        GameObject slippers = AssetDatabase.LoadAssetAtPath<GameObject>(SlippersFbx);
        Transform root = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(t => PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject)
                        && PrefabUtility.GetCorrespondingObjectFromSource(t.gameObject) == slippers
                        && (t.parent == null || PrefabUtility.GetCorrespondingObjectFromSource(t.parent.gameObject) != slippers))
            .OrderBy(t => t.GetComponentsInChildren<Renderer>(true).Length)
            .LastOrDefault()
            ?? throw new System.InvalidOperationException("No están las chanclas de Daniel ni la entidad sandals.");
        Transform epps = GameObject.Find("--- EPP ---/epps")?.transform
            ?? throw new System.InvalidOperationException("No está --- EPP ---/epps.");

        root.SetParent(epps, true);
        root.name = "H04_sandals";
        GameObject go = root.gameObject;
        bool wasActive = go.activeSelf;
        go.SetActive(false);   // como pide WorldObjectTaskEntity.Configure (Module01Greybox.ConfigureEntity)
        go.AddComponent<BoxCollider>();   // WorldObjectTaskEntity lo exige (RequireComponent)
        WorldObjectTaskEntity entity = go.AddComponent<WorldObjectTaskEntity>();
        SerializedObject so = new SerializedObject(entity);
        // Sin id no se registra y no abre el inspector: el de la entidad que borró f7a995dc.
        so.FindProperty("_entityId._value").stringValue = "module01.counter_clothes.sandals";
        so.FindProperty("_itemId").stringValue = "sandals";
        so.FindProperty("_availableOnStart").boolValue = true;
        so.ApplyModifiedPropertiesWithoutUndo();
        go.SetActive(wasActive);
        FitBox(entity);
        EditorUtility.SetDirty(go);
        Debug.Log($"[M1-1122] chanclas de Daniel adoptadas: {RendererBounds(root).center:F3} / {RendererBounds(root).size:F3}");
    }

    /// <summary>
    /// «Audífonos, multiherramienta y candado, en vertical» (cliente, 2026-11-19, 28:00): tumbados no
    /// se leían desde donde está el aprendiz. Se pone de pie la cara grande mirando a la parada, sin
    /// moverlo de su sitio en la mesa, y apoyado a la misma altura.
    /// </summary>
    public static void StandUpright(params string[] ids)
    {
        foreach (string id in ids)
        {
            WorldObjectTaskEntity entity = Entity(id);
            Transform t = entity.transform;
            Bounds before = RendererBounds(t);
            Vector3 toViewer = ToViewer(entity, before.center);
            // La cara grande es la perpendicular al eje más fino de la caja local; se gira de ese eje a la parada.
            Vector3 thin = ThinAxis(t);
            Quaternion turn = Quaternion.FromToRotation(thin, Vector3.Dot(thin, toViewer) < 0 ? -toViewer : toViewer);
            if (Vector3.Angle(thin, toViewer) is float a && (a < 10f || a > 170f))
            {
                Debug.Log($"[M1-1122] {id} ya está de pie");
                continue;
            }
            t.rotation = turn * t.rotation;
            Bounds after = RendererBounds(t);
            t.position += new Vector3(before.center.x - after.center.x, before.min.y - after.min.y, before.center.z - after.center.z);
            FitBox(entity);
            EditorUtility.SetDirty(t.gameObject);
            Debug.Log($"[M1-1122] {id}: {before.size:F3} -> {RendererBounds(t).size:F3}, rot {t.eulerAngles:F1}");
        }
    }

    /// <summary>
    /// -executeMethod Module01Meeting1122.FixLock. El candado es el plegable abierto, el cerrado y la
    /// llave juntos: de pie en bloque, la llave flotaba en medio del hexágono y el hexágono sobre el
    /// cerrado. Va el hexágono de pie sobre la mesa, y el cerrado y la llave tumbados delante.
    /// </summary>
    public static void FixLock()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        WorldObjectTaskEntity entity = Entity("cargo_secured");
        Transform t = entity.transform;
        float table = RendererBounds(t).min.y;
        Transform open = t.Find("candado_abierto"), closed = t.Find("candado_cerrado"), key = t.Find("llave_candado");
        t.position += Vector3.up * (table - open.GetComponent<Renderer>().bounds.min.y);

        Bounds hex = open.GetComponent<Renderer>().bounds;
        Vector3 toViewer = ToViewer(entity, hex.center);
        Vector3 along = Vector3.Cross(Vector3.up, toViewer);
        // Tumbados como estaban antes de ponerlo de pie (la raíz estaba en 0, 90, 270).
        Quaternion flat = Quaternion.Euler(0f, 90f, 270f);
        Place(closed, flat * Quaternion.Euler(0f, 270f, 0f), hex.center + toViewer * .12f - along * .1f, table);
        Place(key, flat * Quaternion.Euler(0f, 90f, 0f), hex.center + toViewer * .12f + along * .12f, table);
        FitBox(entity);
        EditorUtility.SetDirty(t.gameObject);
        EditorSceneManager.SaveOpenScenes();
        EppThumbnailRenderer.RenderOnly("cargo_secured");
    }

    private static void Place(Transform part, Quaternion rotation, Vector3 at, float table)
    {
        part.rotation = rotation;
        Bounds b = part.GetComponent<Renderer>().bounds;
        part.position += new Vector3(at.x - b.center.x, table - b.min.y, at.z - b.center.z);
    }

    /// <summary>
    /// -executeMethod Module01Meeting1122.Shots: una foto desde cada parada y otra del portón abierto
    /// desde fuera, en RIDESAFE_OUT. No guarda nada.
    /// </summary>
    public static void Shots()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        string dir = System.Environment.GetEnvironmentVariable("RIDESAFE_OUT") ?? "Docs/verification";
        string tag = System.Environment.GetEnvironmentVariable("RIDESAFE_TAG") ?? "shot";
        foreach (GameObject anchor in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                     .Where(t => t.name.StartsWith("anchor_")).Select(t => t.gameObject))
        {
            Vector3 eye = anchor.transform.position + (anchor.transform.position.y < .5f ? Vector3.up * 1.45f : Vector3.zero);
            Shoot(eye, Quaternion.Euler(22f, anchor.transform.eulerAngles.y, 0f), Path.Combine(dir, $"{tag}-{anchor.name}.png"));
        }
        // El portón del módulo levantado, visto desde donde empieza el aprendiz.
        Transform door = new SerializedObject(Object.FindAnyObjectByType<Module01Experience>(FindObjectsInactive.Include))
            .FindProperty("_door").objectReferenceValue as Transform;
        door.position += Vector3.up * 2.4f;
        Vector3 center = door.position - Vector3.up * 2.4f;
        Shoot(new Vector3(center.x, 1.6f, center.z + 4.5f), Quaternion.Euler(5f, 180f, 0f), Path.Combine(dir, $"{tag}-porton.png"));
    }

    /// <summary>
    /// -executeMethod Module01Meeting1122.SpreadTables. «EPP sobre la mesa con el mismo espacio entre uno
    /// y otro, y realistas» (cliente, 2026-11-19, 17:01): el paraguas flotaba, el vaso estaba pegado a la
    /// bolsa y las luces a los audífonos. El reparto de <c>Module01EppLayout</c> mide por caja de clic, que
    /// en el paraguas era el doble de lo que se ve, y pone lo estrecho junto en las puntas. Aquí, en las
    /// tres mesas que nombró: hueco igual entre lo que se ve, de punta a punta de la tapa, alternando
    /// ancho y estrecho. Solo se mueven a lo largo de la mesa.
    /// </summary>
    public static void SpreadTables()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        // La sombrilla y el tote son los modelos nuevos de Daniel (dd507b51), ya tumbada ella: no se
        // gira (LayFlat era para la vieja, medio abierta), solo se le ajusta la caja de clic.
        foreach (string id in new[] { "cargo_secured", "multitool", "headphones", "sandals", "umbrella", "tote" })
            FitBox(Entity(id));
        foreach (string zone in new[] { "table_middle", "table_back", "table_tools" })
            Spread(zone);
        EditorSceneManager.SaveOpenScenes();
        EppThumbnailRenderer.RenderOnly("umbrella", "tote");
    }

    private static void Spread(string zoneId)
    {
        Transform anchor = Stations().Select(g => g.Key).First(a => a.name == "anchor_" + zoneId);
        if (!Module01Stations.TryGet(zoneId, out Station station))
            throw new System.InvalidOperationException("Sin mueble declarado: " + zoneId);
        Surface surface = station.Surfaces[0];
        GameObject furniture = Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
            .First(x => x.name == surface.Name && Vector3.Distance(x.position, anchor.position) < 4f).gameObject;
        Bounds top = surface.Clip(RendererBounds(furniture.transform));

        Vector3 right = Flat(anchor.right);
        float a = Vector3.Dot(top.min, right), b = Vector3.Dot(top.max, right);
        float from = Mathf.Min(a, b) + StationLayout.EdgeInset, to = Mathf.Max(a, b) - StationLayout.EdgeInset;

        // Lo que descansa en esta tapa: fuera los puntos del vehículo y lo de otros niveles.
        var bySize = Stations()[anchor]
            // Hasta 8 cm por debajo (la correa de la sombrilla de Daniel cuelga 6) y 3 por encima: el
            // mostrador de la ropa, junto a la mesa del fondo, está 6 cm más alto.
            .Where(e => RendererBounds(e.transform).min.y - surface.WorktopHeight is float dy && dy > -.08f && dy < .03f)
            .OrderByDescending(e => Extent(RendererBounds(e.transform), right)).ToList();
        // Ancho, estrecho, el siguiente ancho, el siguiente estrecho…
        var row = new System.Collections.Generic.List<WorldObjectTaskEntity>();
        for (int i = 0, j = bySize.Count - 1; i <= j; i++, j--)
        {
            row.Add(bySize[i]);
            if (i != j) row.Add(bySize[j]);
        }

        float sum = row.Sum(e => 2f * Extent(RendererBounds(e.transform), right));
        float gap = (to - from - sum) / (row.Count + 1);
        if (gap < .04f)
            throw new System.InvalidOperationException($"{zoneId}: no caben con aire ({sum:F2} m en {to - from:F2}).");
        float cursor = from + gap;
        foreach (WorldObjectTaskEntity e in row)
        {
            Bounds eb = RendererBounds(e.transform);
            float half = Extent(eb, right);
            e.transform.position += right * (cursor + half - Vector3.Dot(eb.center, right));
            EditorUtility.SetDirty(e.transform);
            cursor += 2f * half + gap;
        }
        Debug.Log($"[M1-1122] {zoneId}: {row.Count} con {gap:F3} m entre cada uno: {string.Join(", ", row.Select(e => e.ItemId))}");
    }

    /// <summary>
    /// -executeMethod Module01Meeting1122.ProbeTables: por parada, los EPP de su mesa en orden de
    /// izquierda a derecha, con su ancho, el hueco con el siguiente y lo que hay debajo. En RIDESAFE_OUT.
    /// </summary>
    public static void ProbeTables()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        Physics.SyncTransforms();
        var log = new System.Text.StringBuilder();
        foreach (var station in Stations())
        {
            Transform a = station.Key;
            Vector3 right = Flat(a.right), fwd = Flat(a.forward);
            log.AppendLine($"=== {a.name} pos={a.position:F3} yaw={a.eulerAngles.y:F1}");
            float prevMax = float.NaN;
            foreach (WorldObjectTaskEntity e in station.OrderBy(e => Vector3.Dot(RendererBounds(e.transform).center, right)))
            {
                Bounds b = RendererBounds(e.transform);
                float c = Vector3.Dot(b.center, right), w = Extent(b, right), d = Vector3.Dot(b.center - a.position, fwd);
                string below = Physics.RaycastAll(b.center + Vector3.up, Vector3.down, 3f)
                    .Where(h => !h.transform.IsChildOf(e.transform)).OrderBy(h => h.distance)
                    .Select(h => $"{h.collider.name}@{h.point.y:F3}").FirstOrDefault() ?? "-";
                log.AppendLine($"{e.ItemId,-16} x={c:F3} w={2 * w:F3} gap={(float.IsNaN(prevMax) ? 0 : c - w - prevMax):F3} depth={d:F3} minY={b.min.y:F3} below={below} path={e.transform.parent?.name}/{e.name}");
                foreach (Collider col in e.GetComponentsInChildren<Collider>(true))
                    log.AppendLine($"     collider {col.name} {col.GetType().Name} x={Vector3.Dot(col.bounds.center, right):F3} w={2 * Extent(col.bounds, right):F3} y={col.bounds.min.y:F3}..{col.bounds.max.y:F3}");
                foreach (Renderer r in e.GetComponentsInChildren<Renderer>(false))
                    log.AppendLine($"     renderer {r.name} x={Vector3.Dot(r.bounds.center, right):F3} w={2 * Extent(r.bounds, right):F3} y={r.bounds.min.y:F3}..{r.bounds.max.y:F3} enabled={r.enabled}");
                prevMax = c + w;
            }
        }
        string dir = System.Environment.GetEnvironmentVariable("RIDESAFE_OUT") ?? "Docs/verification";
        File.WriteAllText(Path.Combine(dir, "probe-tables.txt"), log.ToString());
    }

    private const string WallLogo = "--- ESCENARIO ---/House04/ridesafe-horizontal-reverse (1)";
    private const float WallLogoScale = .2f * .7f;

    /// <summary>
    /// -executeMethod Module01Meeting1122.ShrinkWallLogo. «Ridesafe, el logo de la pared, ~30 % más pequeño
    /// y más arriba: que no choque con los EPP» (cliente, 2026-11-19, patineta [4:29]). Es el de la pared
    /// detrás de la mesa de herramientas; se encoge dejando su borde de arriba donde estaba, así sube
    /// el de abajo. Foto antes y después desde esa parada, en RIDESAFE_OUT.
    /// </summary>
    public static void ShrinkWallLogo()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        string dir = System.Environment.GetEnvironmentVariable("RIDESAFE_OUT") ?? "Docs/verification";
        Transform anchor = GameObject.Find("anchor_table_tools").transform;
        Quaternion look = Quaternion.Euler(8f, anchor.eulerAngles.y, 0f);
        SpriteRenderer logo = GameObject.Find(WallLogo).GetComponent<SpriteRenderer>();
        Shoot(anchor.position, look, Path.Combine(dir, "logo-antes.png"));
        if (Mathf.Approximately(logo.transform.localScale.x, WallLogoScale))
        {
            Debug.Log("[M1-1122] el logo de la pared ya está encogido");
            return;
        }
        float top = logo.bounds.max.y;
        logo.transform.localScale = new Vector3(WallLogoScale, WallLogoScale, logo.transform.localScale.z);
        logo.transform.position += Vector3.up * (top - logo.bounds.max.y);
        EditorUtility.SetDirty(logo.transform);
        Debug.Log($"[M1-1122] logo de la pared: {logo.bounds.size.y:F2} m de alto, de {logo.bounds.min.y:F2} a {logo.bounds.max.y:F2}");
        Shoot(anchor.position, look, Path.Combine(dir, "logo-despues.png"));
        EditorSceneManager.SaveOpenScenes();
    }

    /// <summary>-executeMethod Module01Meeting1122.ProbeLogos: cada logo de la escena, su tamaño y la parada más cercana.</summary>
    public static void ProbeLogos()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        Transform[] anchors = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(t => t.name.StartsWith("anchor_")).ToArray();
        var log = new System.Text.StringBuilder();
        foreach (SpriteRenderer s in Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (s.sprite == null) continue;
            Transform near = anchors.OrderBy(a => Vector3.Distance(a.position, s.bounds.center)).First();
            log.AppendLine($"{AnimationUtility.CalculateTransformPath(s.transform, null)} sprite={s.sprite.name} active={s.gameObject.activeInHierarchy} " +
                           $"center={s.bounds.center:F2} size={s.bounds.size:F2} scale={s.transform.localScale:F3} near={near.name} d={Vector3.Distance(near.position, s.bounds.center):F2}");
        }
        foreach (Transform a in anchors)
            log.AppendLine($"anchor {a.name} pos={a.position:F2} yaw={a.eulerAngles.y:F0}");
        string dir = System.Environment.GetEnvironmentVariable("RIDESAFE_OUT") ?? "Docs/verification";
        File.WriteAllText(Path.Combine(dir, "probe-logos.txt"), log.ToString());
    }

    /// <summary>Los EPP activos agrupados por la parada más cercana.</summary>
    private static ILookup<Transform, WorldObjectTaskEntity> Stations()
    {
        Transform[] anchors = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(t => t.name.StartsWith("anchor_")).ToArray();
        return Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
            .Where(e => e.GetComponentInParent<VehicleStage>() == null && e.GetComponentInChildren<Renderer>() != null)
            .ToLookup(e => anchors.OrderBy(t => Vector3.Distance(t.position, RendererBounds(e.transform).center)).First());
    }

    private static Vector3 Flat(Vector3 v) { v.y = 0f; return v.normalized; }

    /// <summary>Media anchura de la caja de mundo a lo largo de un eje horizontal.</summary>
    private static float Extent(Bounds b, Vector3 axis) => Mathf.Abs(axis.x) * b.extents.x + Mathf.Abs(axis.z) * b.extents.z;

    private static void Shoot(Vector3 position, Quaternion rotation, string file)
    {
        GameObject go = new GameObject("shot");
        Camera cam = go.AddComponent<Camera>();
        cam.transform.SetPositionAndRotation(position, rotation);
        cam.fieldOfView = 60f;
        cam.nearClipPlane = .05f;
        RenderTexture rt = new RenderTexture(1280, 720, 24);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        File.WriteAllBytes(file, tex.EncodeToPNG());
        RenderTexture.active = null;
        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(go);
        rt.Release();
    }

    private static WorldObjectTaskEntity Entity(string id) =>
        Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .FirstOrDefault(e => e.ItemId == id)
        ?? throw new System.InvalidOperationException("La escena no tiene " + id);

    /// <summary>De la pieza hacia la parada de su mesa, en horizontal.</summary>
    internal static Vector3 ToViewer(WorldObjectTaskEntity entity, Vector3 from)
    {
        Transform anchor = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(t => t.name.StartsWith("anchor_"))
            .OrderBy(t => Vector3.Distance(t.position, from)).First();
        Vector3 d = anchor.position - from;
        d.y = 0f;
        return d.normalized;
    }

    /// <summary>El eje, en mundo, en el que la caja de las mallas es más fina.</summary>
    private static Vector3 ThinAxis(Transform t)
    {
        Bounds local = LocalBounds(t);
        Vector3 s = local.size;
        Vector3 axis = s.x <= s.y && s.x <= s.z ? Vector3.right : s.y <= s.z ? Vector3.up : Vector3.forward;
        return t.TransformDirection(axis).normalized;
    }

    internal static Bounds RendererBounds(Transform t)
    {
        Renderer[] rs = t.GetComponentsInChildren<Renderer>(false);
        Bounds b = rs[0].bounds;
        foreach (Renderer r in rs)
            b.Encapsulate(r.bounds);
        return b;
    }

    /// <summary>
    /// La caja de las mallas en el espacio de <paramref name="t"/>. Sale de la caja de cada malla y no de
    /// <c>Renderer.bounds</c>: la de mundo de algo girado es más gorda, y así salieron los cascos de clic de
    /// los audífonos y la multiherramienta al doble de ancho, tapando la botella.
    /// </summary>
    private static Bounds LocalBounds(Transform t)
    {
        Bounds local = new Bounds();
        bool first = true;
        foreach (Renderer r in t.GetComponentsInChildren<Renderer>(false))
            for (int i = 0; i < 8; i++)
            {
                Mesh mesh = r.GetComponent<MeshFilter>()?.sharedMesh;
                Bounds b = mesh != null ? mesh.bounds : r.bounds;
                Vector3 corner = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                Vector3 p = t.InverseTransformPoint(mesh != null ? r.transform.TransformPoint(corner) : corner);
                if (first) { local = new Bounds(p, Vector3.zero); first = false; }
                else local.Encapsulate(p);
            }
        return local;
    }

    /// <summary>La caja de clic de la raíz, ajustada a lo que se ve.</summary>
    internal static void FitBox(WorldObjectTaskEntity entity)
    {
        if (entity.GetComponent<Collider>() is BoxCollider box)
        {
            Bounds local = LocalBounds(entity.transform);
            box.center = local.center;
            box.size = local.size;
        }
    }
}
