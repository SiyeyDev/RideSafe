using System.Collections.Generic;
using System.IO;
using System.Linq;
using RideSafe.Module01;
using RideSafe.Module01.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// «Unos EPP están como en el aire y no tanto sobre la mesa» (Charlie, 2026-11-25). Mide cada EPP contra la
/// malla real del mueble que tiene debajo (no contra la tapa declarada en <c>Module01Stations</c>) y lo
/// asienta: lo baja o sube hasta tocarla y, si una esquina se sale de la tapa, lo mete hacia dentro.
/// </summary>
public static class Module01Meeting1125
{
    // Tolerancias: por debajo de esto se ve apoyado.
    private const float Touch = .005f;

    /// <summary>-executeMethod Module01Meeting1125.ProbeRest: informe en RIDESAFE_OUT/probe-rest.txt.</summary>
    public static void ProbeRest()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        var temp = AddFurnitureColliders();
        var log = new System.Text.StringBuilder();
        foreach (WorldObjectTaskEntity e in Epps())
        {
            Rest r = Measure(e);
            log.AppendLine(Describe(e, r));
            Bounds b = RendererBounds(e.transform);
            log.AppendLine($"     box min={b.min:F3} max={b.max:F3}");
            if (r.Top != null && r.Top.name != "Garage Floor Collider") continue;
            // Sin mueble medido debajo: qué renderers hay bajo su centro, por caja.
            foreach (Renderer x in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (x.GetComponentInParent<WorldObjectTaskEntity>() == null && x.bounds.min.x < b.center.x && x.bounds.max.x > b.center.x
                    && x.bounds.min.z < b.center.z && x.bounds.max.z > b.center.z && x.bounds.min.y < b.min.y + .1f && x.bounds.max.y > b.min.y - .3f)
                    log.AppendLine($"     bajo: {AnimationUtility.CalculateTransformPath(x.transform, null)} y={x.bounds.min.y:F3}..{x.bounds.max.y:F3} active={x.gameObject.activeInHierarchy} enabled={x.enabled} col={x.GetComponent<Collider>()?.GetType().Name}");
        }
        // El mostrador de la ropa por franjas: dónde hay tapa y a qué cota.
        for (float x = -1.5f; x <= 4.6f; x += .1f)
            foreach (float z in new[] { -4.65f, -4.45f, -4.25f })
                if (Physics.Raycast(new Vector3(x, 1.3f, z), Vector3.down, out RaycastHit h, 2f))
                    log.AppendLine($"strip x={x:F2} z={z:F2} {h.collider.name}@{h.point.y:F3}");
        temp.ForEach(Object.DestroyImmediate);
        File.WriteAllText(Path.Combine(OutDir(), "probe-rest.txt"), log.ToString());
        foreach (string id in new[] { "cap", "trousers_fitted", "glasses_damaged", "shoes_ok" })
        {
            Bounds b = RendererBounds(Epps().First(e => e.ItemId == id).transform);
            Vector3 eye = b.center + new Vector3(-.6f, .35f, .9f);
            Shoot(eye, Quaternion.LookRotation(b.center - eye), Path.Combine(OutDir(), $"rest-item-{id}.png"));
        }
        foreach (Transform a in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(t => t.name.StartsWith("anchor_")))
            Shoot(a.position, Quaternion.Euler(25f, a.eulerAngles.y, 0f), Path.Combine(OutDir(), $"rest-{a.name}.png"));
    }

    private static void Shoot(Vector3 position, Quaternion rotation, string file)
    {
        var cam = new GameObject("shot").AddComponent<Camera>();
        cam.transform.SetPositionAndRotation(position, rotation);
        cam.fieldOfView = 60f;
        cam.nearClipPlane = .05f;
        var rt = new RenderTexture(1280, 720, 24);
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        File.WriteAllBytes(file, tex.EncodeToPNG());
        RenderTexture.active = null;
        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(cam.gameObject);
        rt.Release();
    }

    /// <summary>
    /// -executeMethod Module01Meeting1125.SeatOnTables. Dos cosas, medidas el 2026-11-25:
    /// <list type="bullet">
    /// <item>El mostrador de la ropa (<c>cabinet (1)</c>, <c>cabinetmid 1</c>, <c>cabinet</c>) tiene la tapa a
    /// 1,045 y no a 1,08: todo lo de esa parada flotaba 3,5 cm. Y el armario alto de la esquina empieza en
    /// x 3,35: la gorra, el pantalón ajustado y las gafas rayadas estaban <b>dentro</b>, sin verse. Se
    /// reparten los nueve de punta a punta del tramo con tapa, con hueco igual, en el orden de hoy.</item>
    /// <item>En el resto, lo que flota más de 3 mm baja hasta tocar la malla del mueble. Lo que se hunde
    /// (la correa de la sombrilla, el impermeable del maniquí) o cuelga (el poncho) no se toca.</item>
    /// </list>
    /// Solo mueve; no gira ni escala. Informe en RIDESAFE_OUT/seat-tables.txt.
    /// </summary>
    public static void SeatOnTables()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        var log = new System.Text.StringBuilder();
        SpreadCounter(log);
        var temp = AddFurnitureColliders();
        foreach (WorldObjectTaskEntity e in Epps())
        {
            Rest r = Measure(e);
            if (r.Top == null || r.Top.name == "Garage Floor Collider" || r.Gap <= Touch || r.Gap > .15f) continue;
            e.transform.position += Vector3.down * r.Gap;
            EditorUtility.SetDirty(e.transform);
            Physics.SyncTransforms();
            log.AppendLine($"baja {r.Gap * 100f:F1} cm  {Describe(e, Measure(e))}");
        }
        temp.ForEach(Object.DestroyImmediate);
        File.WriteAllText(Path.Combine(OutDir(), "seat-tables.txt"), log.ToString());
        EditorSceneManager.SaveOpenScenes();
    }

    // Tramo del mostrador con tapa, en x: a la derecha empieza el armario alto (3,35); a la izquierda se
    // alarga 0,65 m sobre «cabinet (1)» para que quepan los nueve con aire (suman 3,70 m de ancho).
    private const float CounterFrom = -1.30f, CounterTo = 3.30f, CounterTop = 1.045f;
    private static readonly string[] CounterItems =
        { "helmet_ok", "shoes_ok", "trousers_fitted", "helmet_damaged", "cap", "sunglasses", "glasses_damaged", "sandals", "hiviz_day" };

    private static void SpreadCounter(System.Text.StringBuilder log)
    {
        var row = Epps().Where(e => CounterItems.Contains(e.ItemId))
            .OrderBy(e => RendererBounds(e.transform).center.x).ToList();
        if (row.Count != CounterItems.Length)
            throw new System.InvalidOperationException("El mostrador no tiene sus nueve EPP: " + string.Join(", ", row.Select(e => e.ItemId)));
        float from = CounterFrom + StationLayout.EdgeInset, to = CounterTo - StationLayout.EdgeInset;
        float sum = row.Sum(e => RendererBounds(e.transform).size.x);
        float gap = (to - from - sum) / (row.Count + 1);
        if (gap < .04f) throw new System.InvalidOperationException($"No caben con aire: {sum:F2} m en {to - from:F2}.");
        float cursor = from + gap;
        foreach (WorldObjectTaskEntity e in row)
        {
            Bounds b = RendererBounds(e.transform);
            e.transform.position += new Vector3(cursor - b.min.x, CounterTop - b.min.y, 0f);
            EditorUtility.SetDirty(e.transform);
            cursor += b.size.x + gap;
        }
        log.AppendLine($"mostrador: {row.Count} con {gap:F3} m entre cada uno: {string.Join(", ", row.Select(e => e.ItemId))}");
    }

    private struct Rest
    {
        public Collider Top;            // lo que hay bajo el centro
        public float Gap;               // base del EPP − tapa: + flota, − se hunde
        public List<string> Outside;    // esquinas sin tapa debajo (asoman o caen a otro nivel)
    }

    private static Rest Measure(WorldObjectTaskEntity e)
    {
        Bounds b = RendererBounds(e.transform);
        var rest = new Rest { Outside = new List<string>() };
        RaycastHit? center = Down(e, b.center.x, b.center.z, b.max.y);
        if (center == null) return rest;
        rest.Top = center.Value.collider;
        rest.Gap = b.min.y - center.Value.point.y;
        // Esquinas de la huella, un poco hacia dentro: lo fino que asoma no cuenta.
        float ix = Mathf.Min(.02f, b.extents.x * .5f), iz = Mathf.Min(.02f, b.extents.z * .5f);
        foreach (var (x, z, name) in new[] { (b.min.x + ix, b.min.z + iz, "−x−z"), (b.max.x - ix, b.min.z + iz, "+x−z"),
                                             (b.min.x + ix, b.max.z - iz, "−x+z"), (b.max.x - ix, b.max.z - iz, "+x+z") })
        {
            RaycastHit? h = Down(e, x, z, b.max.y);
            if (h == null || h.Value.collider != rest.Top || Mathf.Abs(h.Value.point.y - center.Value.point.y) > .02f)
                rest.Outside.Add(name);
        }
        return rest;
    }

    /// <summary>El primer mueble bajo el punto, desde dentro del EPP: así no cuenta un estante de encima.</summary>
    private static RaycastHit? Down(WorldObjectTaskEntity e, float x, float z, float fromY)
    {
        var hits = Physics.RaycastAll(new Vector3(x, fromY, z), Vector3.down, 3f)
            .Where(h => h.collider.GetComponentInParent<WorldObjectTaskEntity>() == null && !h.collider.isTrigger)
            .OrderBy(h => h.distance);
        foreach (RaycastHit h in hits) return h;
        return null;
    }

    private static string Describe(WorldObjectTaskEntity e, Rest r) =>
        $"{e.ItemId,-16} " + (r.Top == null ? "sin nada debajo" :
            $"gap={r.Gap * 100f:+0.0;-0.0} cm sobre {r.Top.name}" + (r.Outside.Count > 0 ? "  FUERA: " + string.Join(" ", r.Outside) : ""));

    /// <summary>Los EPP de mesa: fuera los puntos del vehículo y lo que no se ve.</summary>
    private static List<WorldObjectTaskEntity> Epps() =>
        Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
            .Where(e => e.GetComponentInParent<VehicleStage>() == null && e.GetComponentsInChildren<Renderer>(false).Any(r => r.enabled))
            .OrderBy(e => e.ItemId).ToList();

    /// <summary>
    /// Los muebles no tienen collider (solo el suelo). Para medir se les pone uno de malla, solo en memoria:
    /// se borran antes de guardar.
    /// </summary>
    private static List<Object> AddFurnitureColliders()
    {
        var added = new List<Object>();
        foreach (MeshFilter mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            if (mf.sharedMesh == null || mf.GetComponent<Collider>() != null) continue;
            if (mf.GetComponentInParent<WorldObjectTaskEntity>() != null || mf.GetComponentInParent<VehicleStage>() != null) continue;
            if (mf.GetComponent<Renderer>() is not Renderer r || !r.enabled) continue;
            MeshCollider c = mf.gameObject.AddComponent<MeshCollider>();
            c.sharedMesh = mf.sharedMesh;
            added.Add(c);
        }
        Physics.SyncTransforms();
        return added;
    }

    private static Bounds RendererBounds(Transform t)
    {
        Renderer[] rs = t.GetComponentsInChildren<Renderer>(false).Where(r => r.enabled).ToArray();
        Bounds b = rs[0].bounds;
        foreach (Renderer r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    private static string OutDir() => System.Environment.GetEnvironmentVariable("RIDESAFE_OUT") ?? "Docs/verification";
}
