using System.IO;
using System.Linq;
using System.Text;
using I2.Loc;
using RideSafe.Module01;
using RideSafe.Module01.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Reunión del 09-12 (módulo 1). Pasos sueltos e idempotentes para -executeMethod; las fotos y las
/// sondas van a RIDESAFE_OUT. Plan y estado: Docs/Plan_Reunion_2026-12-09.md.
/// </summary>
public static class Module01Meeting1209
{
    private static string Out => System.Environment.GetEnvironmentVariable("RIDESAFE_OUT") ?? "Docs/verification";

    /// <summary>-executeMethod Module01Meeting1209.TermsAndProbe</summary>
    public static void TermsAndProbe()
    {
        Terms();
        Probe();
    }

    /// <summary>-executeMethod Module01Meeting1209.Terms: solo los textos nuevos de esta reunión.</summary>
    public static void Terms()
    {
        var asset = AssetDatabase.LoadAssetAtPath<LanguageSourceAsset>("Assets/Resources/I2Languages.asset");
        LanguageSourceData data = asset.SourceData;
        int es = data.GetLanguageIndexFromCode("es-CO"), en = data.GetLanguageIndexFromCode("en");
        if (es < 0 || en < 0)
            throw new System.InvalidOperationException("I2Languages sin es-CO o en.");
        // «EE. UU.» → «USA» en la selección de país.
        Set(data, es, en, "M0/Location_Florida", "USA", "United States");
        // El «enviar» del vehículo: antes la sección saltaba directo a su revisión.
        Set(data, es, en, "M1/VehicleReviewChoices_Title", "Revisa los puntos inspeccionados", "Review the inspected points");
        Set(data, es, en, "M1/VehicleReviewChoices_Subtitle",
            "Verifica los puntos del vehículo que revisaste antes de continuar.",
            "Check the vehicle points you inspected before continuing.");
        Set(data, es, en, "M1/KeepInspecting", "Seguir revisando", "Keep inspecting");
        // Bajo «¡Felicitaciones!»: lo obtenido frente al total de la hoja, en porcentaje. {0} puntos, {1} total, {2} %.
        Set(data, es, en, "M1/Congrats_ScoreBody", "Tu puntaje: {2} % ({0} de {1} puntos)", "Your score: {2}% ({0} of {1} points)");
        // La voz de la felicitación (M01_EppPassed = Congrats_Title + Congrats_Body): ya no promete acierto total, presenta el puntaje.
        Set(data, es, en, "M1/Congrats_Body", "Este es tu puntaje.", "Here is your score.");
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        Debug.Log("[M1-1209] textos");
    }

    private static void Set(LanguageSourceData data, int es, int en, string key, string spanish, string english)
    {
        TermData term = data.GetTermData(key) ?? data.AddTerm(key);
        term.Languages[es] = spanish;
        term.Languages[en] = english;
    }

    /// <summary>
    /// -executeMethod Module01Meeting1209.Probe: solo lectura. (1) Los EPP tumbados: eje fino de su caja
    /// casi vertical. (2) Las piezas de los dos vehículos con su caja. (3) Los mounts. → probe-1209.txt
    /// </summary>
    public static void Probe()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        var log = new StringBuilder();
        log.AppendLine("=== EPP (eje fino respecto a la vertical; tumbado si < 30°)");
        foreach (WorldObjectTaskEntity e in Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                     .Where(e => !e.ItemId.StartsWith("point_")).OrderBy(e => e.ItemId))
        {
            if (e.GetComponentsInChildren<Renderer>(false).Length == 0)
                continue;
            Bounds local = LocalBounds(e.transform);
            Vector3 s = Vector3.Scale(local.size, Abs(e.transform.lossyScale));
            int thin = s.x <= s.y && s.x <= s.z ? 0 : s.y <= s.z ? 1 : 2;
            Vector3 axis = e.transform.TransformDirection(thin == 0 ? Vector3.right : thin == 1 ? Vector3.up : Vector3.forward);
            float tilt = Vector3.Angle(axis, Vector3.up);
            tilt = Mathf.Min(tilt, 180f - tilt);
            float[] sorted = new[] { s.x, s.y, s.z }.OrderBy(v => v).ToArray();
            Bounds world = Module01Meeting1122.RendererBounds(e.transform);
            log.AppendLine($"{e.ItemId,-22} {(tilt < 30f ? "TUMBADO" : "de pie ")} tilt={tilt:F0} size={s.x:F3}x{s.y:F3}x{s.z:F3} plano={sorted[0] / sorted[1]:F2} alto={world.size.y:F3} active={e.gameObject.activeInHierarchy} {e.name}");
        }

        foreach (string id in new[] { "ebike", "escooter" })
        {
            VehicleProfiles.TryGet(id, out var def);
            VehicleProfileSO profile = VehicleProfiles.Load(def);
            Transform root = VehicleRoot(profile);
            log.AppendLine($"=== {id}: {root.name} pos={root.position:F3} rot={root.eulerAngles:F1} scale={root.lossyScale:F2}");
            foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
                log.AppendLine($"  {Path(r.transform, root),-50} c={r.bounds.center:F3} s={r.bounds.size:F3}");
            foreach (Transform m in root.Cast<Transform>().Where(t => t.name.StartsWith("mount_")))
                log.AppendLine($"  {m.name,-24} {m.position:F3} pieza={string.Join(",", profile.PartNamesFor(m.name.Substring(6)))}");
        }
        File.WriteAllText(System.IO.Path.Combine(Out, "probe-1209.txt"), log.ToString());
        Debug.Log("[M1-1209] sonda escrita");
    }

    /// <summary>Los anclajes que cambian en esta reunión (VehicleProfiles.MountOverrides), y nada más.</summary>
    private static readonly (string Vehicle, string Point)[] MovedMounts =
    {
        ("ebike", "point_steering"),
        ("escooter", "point_brakes"),
        ("escooter", "point_electrics"),
        ("escooter", "point_lights"),
    };

    /// <summary>-executeMethod Module01Meeting1209.MountsAndPhoto: mueve los anclajes, guarda v5 y fotografía.</summary>
    public static void MountsAndPhoto()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        MoveMounts();
        EditorSceneManager.SaveOpenScenes();
        PhotoRingsOpenScene();
    }

    /// <summary>-executeMethod Module01Meeting1209.PhotoRings: solo lectura; prueba los anclajes nuevos sin guardar.</summary>
    public static void PhotoRings()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        MoveMounts();
        PhotoRingsOpenScene();
    }

    private static void MoveMounts()
    {
        foreach ((string vehicle, string point) in MovedMounts)
        {
            VehicleProfiles.TryGet(vehicle, out var def);
            Module01VehicleStaging.MountOnPart(VehicleProfiles.Load(def), point, def.MountOverrides[point]);
        }
    }

    /// <summary>
    /// Cada vehículo desde el punto de exhibición, girado como en la inspección, con un disco del tamaño
    /// del aro donde cae cada uno —también los ecos— → rings-*.png. Los discos se acercan a la cámara a
    /// la mitad de camino para que no los tape el vehículo, como no lo tapa el aro de verdad (DrawOnTop).
    /// </summary>
    private static void PhotoRingsOpenScene()
    {
        Transform eye = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .First(t => t.name == "anchor_" + Module01Director.VehicleAnchorId);
        var unlit = Shader.Find("Universal Render Pipeline/Unlit");
        Color[] colors = { Color.magenta, Color.cyan, Color.yellow, Color.green, new Color(1f, .5f, 0f), Color.red };
        var report = new StringBuilder();
        foreach (string id in new[] { "ebike", "escooter" })
        {
            VehicleProfiles.TryGet(id, out var def);
            VehicleProfileSO profile = VehicleProfiles.Load(def);
            Transform root = VehicleRoot(profile);
            var roots = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(t => t.Find("mount_point_steering") != null).ToArray();
            var wasActive = roots.ToDictionary(t => t, t => t.gameObject.activeSelf);
            foreach (Transform other in roots)
                other.gameObject.SetActive(other == root);
            Quaternion rest = root.localRotation;
            root.localRotation = Quaternion.Euler(0f, profile.YawFor(profile.InspectionZones[0]), 0f);
            var discs = new System.Collections.Generic.List<GameObject>();
            int i = 0;
            report.AppendLine("=== " + id);
            foreach (SafetyItemSO item in profile.InspectionZones.SelectMany(z => z.Items))
            {
                Transform mount = root.Find("mount_" + item.ItemId);
                var parts = profile.PartNamesFor(item.ItemId)
                    .Select(n => root.GetComponentsInChildren<Renderer>(true).FirstOrDefault(r => r.name == n)).ToList();
                Vector3 point = parts.Count > 0 && parts[0] != null ? parts[0].bounds.ClosestPoint(mount.position) : mount.position;
                var rings = new System.Collections.Generic.List<Vector3> { point };
                rings.AddRange(VehicleStage.EchoPositions(item.ItemId, point, parts));
                Color color = colors[i++ % colors.Length];
                foreach (Vector3 ring in rings)
                {
                    Vector3 at = ring + Vector3.up * InspectionMarker.DotLift;
                    Vector3 near = eye.position + (at - eye.position) * .5f;
                    GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Quad);
                    Object.DestroyImmediate(disc.GetComponent<Collider>());
                    disc.transform.position = near;
                    disc.transform.rotation = Quaternion.LookRotation(near - eye.position);
                    disc.transform.localScale = Vector3.one * MarkerStyles.RingDiameterMm / 1000f * .5f;
                    var m = new Material(unlit);
                    m.SetColor("_BaseColor", color);
                    disc.GetComponent<Renderer>().sharedMaterial = m;
                    discs.Add(disc);
                    report.AppendLine($"{item.ItemId,-18} {ColorUtility.ToHtmlStringRGB(color)} {at:F3}");
                }
            }
            Bounds all = root.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((a, c) => { a.Encapsulate(c); return a; });
            Module01Review1204.Shoot(eye.position, all.center, "rings-" + id + ".png");
            foreach (GameObject disc in discs)
                Object.DestroyImmediate(disc);
            root.localRotation = rest;
            foreach (var pair in wasActive)
                pair.Key.gameObject.SetActive(pair.Value);
        }
        File.WriteAllText(System.IO.Path.Combine(Out, "rings.txt"), report.ToString());
        Debug.Log("[M1-1209] fotos de los aros");
    }

    /// <summary>
    /// -executeMethod Module01Meeting1209.Step2: anclajes, teléfono de pie con soporte, kit de despinche de
    /// pie; guarda v5 y deja fotos y sondas (aros, mesas, apoyo).
    /// </summary>
    public static void Step2()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        MoveMounts();
        StandPhone();
        // El otro objeto plano que no se lee tumbado (sonda: 4,8 cm de alto). Gafas, guantes y ropa doblada
        // se apoyan así en una mesa de verdad.
        Module01Meeting1122.StandUpright("flat_kit");
        EditorSceneManager.SaveOpenScenes();
        PhotoRingsOpenScene();
        PhotoPhone();
        Module01Meeting1122.ProbeTables();
        Module01Meeting1125.ProbeRest();
    }

    private const string PhoneStandName = "N01_phone_stand";
    private const string PhoneStandMaterial = "Assets/_Project/Module01/Art/M_PhoneStand.mat";

    /// <summary>Inclinación del teléfono hacia atrás en el soporte.</summary>
    private const float PhoneTilt = 15f;

    /// <summary>
    /// «Colocar el teléfono en vertical con un soporte» (reunión 09-12): tumbado medía 7 mm de alto y no se
    /// leía. De pie con la pantalla hacia su parada, inclinado 15°, sobre un soporte de escritorio de dos
    /// placas y un tope (primitivas, sin collider: el clic sigue siendo del teléfono). Idempotente: rehace
    /// el soporte y calcula la pose desde la mesa.
    /// </summary>
    public static void StandPhone()
    {
        WorldObjectTaskEntity phone = Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .First(e => e.ItemId == "cargo_handheld");
        Transform t = phone.transform;
        Bounds before = Module01Meeting1122.RendererBounds(t);
        // La mesa: la cara de abajo del teléfono cuando estaba tumbado, o la base del soporte si ya está de pie.
        Transform oldStand = t.parent.Find(PhoneStandName);
        float table = oldStand != null ? Module01Meeting1122.RendererBounds(oldStand).min.y : before.min.y;
        Vector3 spot = oldStand != null ? oldStand.position : before.center;
        if (oldStand != null)
            Object.DestroyImmediate(oldStand.gameObject);

        Vector3 toViewer = Module01Meeting1122.ToViewer(phone, before.center);
        Quaternion tilt = Quaternion.AngleAxis(-PhoneTilt, Vector3.Cross(Vector3.up, toViewer));
        Vector3 face = tilt * toViewer, up = tilt * Vector3.up;
        // Ejes del teléfono en su espacio: el largo, y la normal de la pantalla (la malla emisiva).
        (Vector3 screen, Vector3 length) = PhoneAxes(t);
        t.rotation = Quaternion.LookRotation(face, up) * Quaternion.Inverse(Quaternion.LookRotation(screen, length));

        const float plate = .006f, lip = .014f;
        Bounds after = Module01Meeting1122.RendererBounds(t);
        t.position += new Vector3(spot.x - after.center.x, table + plate - after.min.y, spot.z - after.center.z);
        after = Module01Meeting1122.RendererBounds(t);
        Module01Meeting1122.FitBox(phone);

        float width = Vector3.Dot(after.size, Abs(Vector3.Cross(Vector3.up, toViewer))) + .012f;
        float half = .0045f; // medio grosor del teléfono
        Vector3 bottom = new Vector3(after.center.x, table + plate, after.center.z);
        var stand = new GameObject(PhoneStandName).transform;
        stand.SetParent(t.parent, false);
        stand.position = bottom;
        stand.rotation = Quaternion.LookRotation(toViewer, Vector3.up);
        Material material = StandMaterial();
        Box(stand, "Base", bottom + Vector3.up * (-plate / 2f) - toViewer * .015f, Quaternion.LookRotation(toViewer), new Vector3(width, plate, .085f), material);
        Box(stand, "Back", bottom - face * (half + plate / 2f) + up * .05f, Quaternion.LookRotation(face, up), new Vector3(width, .1f, plate), material);
        Box(stand, "Lip", bottom + toViewer * (half + .005f) + Vector3.up * (lip / 2f), Quaternion.LookRotation(toViewer), new Vector3(width, lip, .008f), material);
        EditorUtility.SetDirty(t.gameObject);
        Debug.Log($"[M1-1209] teléfono de pie: {before.size:F3} -> {after.size:F3}, soporte en {bottom:F3}");
    }

    /// <summary>La normal media de la pantalla (submalla con material emisivo) y el eje largo, en el espacio del teléfono.</summary>
    private static (Vector3 Screen, Vector3 Length) PhoneAxes(Transform phone)
    {
        Vector3 normal = Vector3.zero;
        Bounds local = LocalBounds(phone);
        foreach (Renderer r in phone.GetComponentsInChildren<Renderer>(false))
        {
            Mesh mesh = r.GetComponent<MeshFilter>()?.sharedMesh;
            if (mesh == null)
                continue;
            Vector3[] normals = mesh.normals;
            for (int s = 0; s < mesh.subMeshCount && s < r.sharedMaterials.Length; s++)
                if (r.sharedMaterials[s] != null && r.sharedMaterials[s].name.Contains("Emission"))
                    foreach (int v in mesh.GetTriangles(s))
                        normal += phone.InverseTransformDirection(r.transform.TransformDirection(normals[v]));
        }
        Vector3 s3 = local.size;
        Vector3 length = s3.x >= s3.y && s3.x >= s3.z ? Vector3.right : s3.y >= s3.z ? Vector3.up : Vector3.forward;
        Vector3 thin = s3.x <= s3.y && s3.x <= s3.z ? Vector3.right : s3.y <= s3.z ? Vector3.up : Vector3.forward;
        // Sin malla emisiva, la cara del eje fino que dé; la foto lo dice.
        Vector3 screen = normal.sqrMagnitude > 1e-6f ? thin * Mathf.Sign(Vector3.Dot(normal, thin)) : thin;
        Debug.Log($"[M1-1209] teléfono: pantalla {screen}, largo {length}, normal media {normal:F2}");
        return (screen, length);
    }

    private static void Box(Transform parent, string name, Vector3 center, Quaternion rotation, Vector3 size, Material material)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Object.DestroyImmediate(box.GetComponent<Collider>());
        box.name = name;
        box.transform.SetParent(parent, true);
        box.transform.SetPositionAndRotation(center, rotation);
        box.transform.localScale = size;
        box.GetComponent<Renderer>().sharedMaterial = material;
    }

    /// <summary>Plástico negro mate, como los soportes de escritorio.</summary>
    private static Material StandMaterial()
    {
        var material = AssetDatabase.LoadAssetAtPath<Material>(PhoneStandMaterial);
        if (material != null)
            return material;
        material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        material.SetColor("_BaseColor", new Color(.09f, .09f, .1f));
        material.SetFloat("_Smoothness", .35f);
        AssetDatabase.CreateAsset(material, PhoneStandMaterial);
        return material;
    }

    private static void PhotoPhone()
    {
        Transform phone = Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .First(e => e.ItemId == "cargo_handheld").transform;
        Bounds b = Module01Meeting1122.RendererBounds(phone);
        Transform anchor = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(x => x.name.StartsWith("anchor_")).OrderBy(x => Vector3.Distance(x.position, b.center)).First();
        Vector3 dir = (anchor.position - b.center).normalized;
        Module01Review1204.Shoot(b.center + dir * .45f, b.center, "phone-close.png");
        Module01Review1204.Shoot(b.center + Quaternion.Euler(0f, 60f, 0f) * dir * .45f, b.center, "phone-side.png");
        Module01Review1204.Shoot(anchor.position, b.center, "phone-from-stop.png");
    }

    /// <summary>
    /// -executeMethod Module01Meeting1209.CompareEpps: solo lectura. Centro y caja de cada EPP en
    /// Assets/_OldGarage.unity (una versión vieja de v5 sacada de git) frente a v5 → compare-epps.txt.
    /// </summary>
    public static void CompareEpps()
    {
        var log = new StringBuilder();
        var then = Boxes("Assets/_OldGarage.unity");
        var now = Boxes(Module01ClientListCleanup.ScenePath);
        foreach (var pair in now.OrderBy(p => p.Key))
        {
            if (!then.TryGetValue(pair.Key, out Bounds old)) { log.AppendLine($"{pair.Key,-18} nuevo"); continue; }
            float moved = Vector3.Distance(old.center, pair.Value.center);
            log.AppendLine($"{pair.Key,-18} {(moved > .02f ? "MOVIDO " : "       ")} {moved * 100f:F1} cm  {old.center:F3} -> {pair.Value.center:F3}  size {old.size:F3} -> {pair.Value.size:F3}");
        }
        File.WriteAllText(System.IO.Path.Combine(Out, "compare-epps.txt"), log.ToString());
    }

    private static System.Collections.Generic.Dictionary<string, Bounds> Boxes(string scene)
    {
        EditorSceneManager.OpenScene(scene, OpenSceneMode.Single);
        return Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(e => !e.ItemId.StartsWith("point_") && e.GetComponentsInChildren<Renderer>(false).Length > 0)
            .GroupBy(e => e.ItemId).ToDictionary(g => g.Key, g => Module01Meeting1122.RendererBounds(g.First().transform));
    }

    /// <summary>
    /// -executeMethod Module01Meeting1209.PodiumViews: solo lectura. Lo que enseña el podio al aparecer,
    /// sin montar el podio: las copias de piezas conservan la pose del vehículo, así que el podio las
    /// enseña como se ven desde el punto de exhibición. Para la cara de la pantalla y la dirección, fotos
    /// desde ese lado y girando de 90 en 90 (podium-{vehículo}-{punto}-{giro}.png), y la normal de la
    /// pantalla frente a la cámara → podium-views.txt.
    /// </summary>
    public static void PodiumViews()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        Transform eye = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .First(t => t.name == "anchor_" + Module01Director.VehicleAnchorId);
        var log = new StringBuilder();
        foreach (string id in new[] { "ebike", "escooter" })
        {
            VehicleProfiles.TryGet(id, out var def);
            VehicleProfileSO profile = VehicleProfiles.Load(def);
            Transform root = VehicleRoot(profile);
            foreach (Transform other in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                         .Where(t => t.Find("mount_point_steering") != null))
                other.gameObject.SetActive(other == root);
            root.localRotation = Quaternion.Euler(0f, profile.YawFor(profile.InspectionZones[0]), 0f);
            Renderer Part(string n) => root.GetComponentsInChildren<Renderer>(true).First(r => r.name == n);
            Vector3 front = Flat(Part(id == "ebike" ? "caucho" : "neumatico").bounds.center - Part(id == "ebike" ? "rueda_tracera1" : "llanta_tracera").bounds.center);
            log.AppendLine($"=== {id}: frente del vehículo {front:F2}");

            // La pantalla: normal media de su submalla «pantalla/display» (o de toda la malla).
            foreach (string screen in profile.PartNamesFor("point_electrics"))
            {
                Renderer r = Part(screen);
                Mesh mesh = r.GetComponent<MeshFilter>().sharedMesh;
                Vector3 n = Vector3.zero;
                for (int s = 0; s < mesh.subMeshCount; s++)
                {
                    string mat = s < r.sharedMaterials.Length && r.sharedMaterials[s] != null ? r.sharedMaterials[s].name.ToLowerInvariant() : "";
                    if (mesh.subMeshCount > 1 && !mat.Contains("display") && !mat.Contains("pantalla"))
                        continue;
                    foreach (int v in mesh.GetTriangles(s))
                        n += r.transform.TransformDirection(mesh.normals[v]);
                }
                Vector3 toEye = Flat(eye.position - r.bounds.center);
                log.AppendLine($"  {screen}: normal {n.normalized:F2}, hacia el ojo {Vector3.SignedAngle(Flat(n), toEye, Vector3.up):F0}° " +
                               $"(0 = de frente), frente del vehículo {Vector3.SignedAngle(Flat(n), front, Vector3.up):F0}°");
            }

            // La dirección: SetUpSteering pone hacia la cámara, a 35°, el vector del pivote del modelo del podio a la rueda.
            Transform steer = root.GetComponentsInChildren<Transform>(true).First(t => t.name == (id == "ebike" ? "tenedor" : "Manubrio"));
            Transform wheel = steer.GetComponentsInChildren<Transform>(true).First(t => t.name == "llanta_delantera");
            Vector3 podiumFront = Flat(wheel.position - steer.position);
            log.AppendLine($"  dirección: pivote→rueda {podiumFront:F2}, contra el frente del vehículo {Vector3.SignedAngle(podiumFront, front, Vector3.up):F0}°");

            foreach (string point in new[] { "point_electrics", "point_steering", "point_brakes" })
            {
                Bounds b = profile.PartNamesFor(point).Select(Part).Select(x => x.bounds).Aggregate((a, c) => { a.Encapsulate(c); return a; });
                if (point == "point_steering") b = steer.GetComponentsInChildren<Renderer>().Select(x => x.bounds).Aggregate((a, c) => { a.Encapsulate(c); return a; });
                float distance = Mathf.Max(b.size.x, b.size.y, b.size.z) * 1.6f + .15f;
                Vector3 start = point == "point_steering"
                    ? Quaternion.AngleAxis(-35f, Vector3.up) * podiumFront.normalized
                    : Flat(eye.position - b.center).normalized;
                foreach (int turn in new[] { 0, 90, 180, 270 })
                {
                    Vector3 from = Quaternion.AngleAxis(-turn, Vector3.up) * start;
                    Module01Review1204.Shoot(b.center + from * distance + Vector3.up * distance * .35f, b.center, $"podium-{id}-{point}-{turn}.png");
                }
            }
        }
        File.WriteAllText(System.IO.Path.Combine(Out, "podium-views.txt"), log.ToString());
    }

    private static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

    /// <summary>-executeMethod Module01Meeting1209.PodiumPoses: el giro y el tamaño del podio de VehicleProfiles a los perfiles.</summary>
    public static void PodiumPoses()
    {
        foreach (string id in new[] { "ebike", "escooter" })
        {
            VehicleProfiles.TryGet(id, out var def);
            VehicleProfileSO profile = VehicleProfiles.Load(def);
            profile.ConfigurePodiumPoses(def.PodiumPoses);
            EditorUtility.SetDirty(profile);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("[M1-1209] poses del podio");
    }

    /// <summary>La instancia del vehículo con sus mounts (no la copia de exhibición del módulo 0).</summary>
    internal static Transform VehicleRoot(VehicleProfileSO profile) =>
        Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .First(t => t.name == profile.Model.name && t.Find("mount_point_steering") != null);

    /// <summary>
    /// -executeMethod Module01Meeting1209.ProbeEntrance: solo lectura. «En la mesa de la izquierda, la de la
    /// puerta, con la chaqueta grande, queda un espacio vacío» (Charlie, 2026-12-14). La caja de cada EPP de
    /// la entrada, la del mueble «mesa» y fotos desde la parada → entrance-table.txt, entrance-*.png.
    /// </summary>
    public static void ProbeEntrance()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        Transform anchor = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .First(t => t.name == "anchor_table_entrance");
        var log = new StringBuilder($"anchor {anchor.position:F3} yaw {anchor.eulerAngles.y:F1} right {anchor.right:F2}\n");
        foreach (Renderer m in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                     .Where(r => r.name == "mesa"))
            log.AppendLine($"mueble {AnimationUtility.CalculateTransformPath(m.transform, null)} min {m.bounds.min:F3} max {m.bounds.max:F3} active {m.gameObject.activeInHierarchy}");
        foreach (string id in Module01Library.Stops.First(s => s.Id == "table_entrance").ItemIds)
            foreach (WorldObjectTaskEntity e in Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                         .Where(e => e.ItemId == id))
            {
                Renderer[] rs = e.GetComponentsInChildren<Renderer>(true);
                string box = rs.Length == 0 ? "sin malla" : $"min {Module01Meeting1122.RendererBounds(e.transform).min:F3} max {Module01Meeting1122.RendererBounds(e.transform).max:F3}";
                log.AppendLine($"{id,-12} {AnimationUtility.CalculateTransformPath(e.transform, null)} active {e.gameObject.activeInHierarchy} {box} rot {e.transform.eulerAngles:F0}");
            }
        File.WriteAllText(System.IO.Path.Combine(Out, "entrance-table.txt"), log.ToString());
        Vector3 eye = new Vector3(anchor.position.x, 1.6f, anchor.position.z);
        foreach (int yaw in new[] { -30, 0, 30 })
            Module01Review1204.Shoot(eye, eye + Quaternion.Euler(12f, anchor.eulerAngles.y + yaw, 0f) * Vector3.forward, $"entrance-stop-yaw{yaw}.png");
        // De más lejos y más alto, para ver la mesa entera con sus dos niveles.
        Vector3 back = eye - Flat(anchor.forward) * 1.2f + Vector3.up * .3f;
        Module01Review1204.Shoot(back, back + Quaternion.Euler(18f, anchor.eulerAngles.y, 0f) * Vector3.forward, "entrance-wide.png");
    }

    /// <summary>
    /// -executeMethod Module01Meeting1209.FillEntrance. «En la mesa de la puerta, la de la chaqueta grande, queda
    /// un espacio vacío» (Charlie, 2026-12-14). La mochila solo sale con la patineta y la alforja solo con la
    /// bici (<c>onlyForVehicle</c>): cada una dejaba su sitio vacío con el otro vehículo. Ahora comparten un
    /// sitio y, con la chaqueta, se reparten con hueco igual desde la punta de la mesa hasta el poncho, que
    /// se queda como lo dejó el arte. Solo se mueven a lo largo de la mesa (z: la mesa va de 2,30 a 6,02).
    /// Idempotente; fotos con cada vehículo en RIDESAFE_OUT.
    /// </summary>
    public static void FillEntrance()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        Transform Item(string id) => Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .First(e => e.ItemId == id).transform;
        Transform jacket = Item("rain_jacket"), pannier = Item("pannier"), backpack = Item("backpack");
        Renderer table = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(r => r.name == "mesa");
        float from = table.bounds.min.z + StationLayout.EdgeInset;
        float to = Module01Meeting1122.RendererBounds(Item("poncho")).min.z;

        // Fotos como las ve cada vehículo (lo que hace Module01Director.ShowOnlyItemsFor), sin guardar el apagado.
        Transform anchor = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .First(t => t.name == "anchor_table_entrance");
        Vector3 eye = new Vector3(anchor.position.x, 1.6f, anchor.position.z);
        void Photos(string when)
        {
            foreach ((string vehicle, Transform hidden) in new[] { ("ebike", backpack), ("escooter", pannier) })
            {
                hidden.gameObject.SetActive(false);
                Module01Review1204.Shoot(eye, eye + Quaternion.Euler(12f, anchor.eulerAngles.y, 0f) * Vector3.forward, $"entrance-{when}-{vehicle}.png");
                hidden.gameObject.SetActive(true);
            }
        }
        Photos("before");

        Bounds J() => Module01Meeting1122.RendererBounds(jacket);
        float slot = Mathf.Max(Module01Meeting1122.RendererBounds(pannier).size.z, Module01Meeting1122.RendererBounds(backpack).size.z);
        float gap = (to - from - J().size.z - slot) / 3f;
        if (gap < .04f)
            throw new System.InvalidOperationException($"La entrada no cabe con aire: {J().size.z + slot:F2} m en {to - from:F2}.");
        // De la punta de la mesa al poncho: la chaqueta y, junto al poncho, el sitio de la bolsa.
        jacket.position += Vector3.forward * (from + gap - J().min.z);
        float slotCenter = from + 2f * gap + J().size.z + slot / 2f;
        foreach (Transform bag in new[] { pannier, backpack })
        {
            bag.position += Vector3.forward * (slotCenter - Module01Meeting1122.RendererBounds(bag).center.z);
            EditorUtility.SetDirty(bag);
        }
        EditorUtility.SetDirty(jacket);
        Debug.Log($"[M1-1209] entrada: hueco {gap:F3} m; chaqueta z {J().min.z:F3}..{J().max.z:F3}, bolsa centrada en {slotCenter:F3}, poncho desde {to:F3}");

        Photos("after");
        EditorSceneManager.SaveOpenScenes();
    }

    internal const string ScooterDisplayFbx = "Assets/_Project/Models/CITY/MODELADOS 3d/Display_scooter.fbx";

    /// <summary>
    /// -executeMethod Module01Meeting1209.ProbeScooterDisplay: solo lectura. El display nuevo de Daniel
    /// (f9ba0230): sus nodos, cajas y la normal de la pantalla; las piezas de la patineta de la escena; y
    /// dónde cae el FBX colgado de la raíz de la patineta sin mover → scooter-display.txt y fotos.
    /// </summary>
    public static void ProbeScooterDisplay()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        var log = new StringBuilder();
        GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>(ScooterDisplayFbx);
        foreach (Transform t in fbx.GetComponentsInChildren<Transform>(true))
        {
            Mesh mesh = t.GetComponent<MeshFilter>()?.sharedMesh;
            Renderer r = t.GetComponent<Renderer>();
            log.AppendLine($"fbx {Path(t, fbx.transform)} local pos {t.localPosition:F4} rot {t.localEulerAngles:F1} scale {t.localScale:F3}" +
                           (mesh != null ? $" mesh {mesh.name} bounds c {mesh.bounds.center:F4} s {mesh.bounds.size:F4} mats {string.Join(",", r.sharedMaterials.Select(m => m == null ? "null" : m.name))}" : ""));
            if (mesh == null) continue;
            Vector3[] normals = mesh.normals;
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                Vector3 n = Vector3.zero;
                foreach (int v in mesh.GetTriangles(s)) n += normals[v];
                log.AppendLine($"    submesh {s} ({(s < r.sharedMaterials.Length ? r.sharedMaterials[s]?.name : "-")}): normal media (malla) {n.normalized:F2}, en la raíz del fbx {fbx.transform.InverseTransformDirection(t.TransformDirection(n)).normalized:F2}");
            }
        }

        VehicleProfiles.TryGet("escooter", out var def);
        Transform root = VehicleRoot(VehicleProfiles.Load(def));
        bool wasActive = root.gameObject.activeSelf;
        root.gameObject.SetActive(true);
        log.AppendLine($"patineta {AnimationUtility.CalculateTransformPath(root, null)} pos {root.position:F3} rot {root.eulerAngles:F1} scale {root.lossyScale:F3}");
        foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
            log.AppendLine($"  pieza {Path(r.transform, root)} c {r.bounds.center:F3} s {r.bounds.size:F3} rot {r.transform.eulerAngles:F0} on {r.enabled && r.gameObject.activeInHierarchy} mats {string.Join(",", r.sharedMaterials.Select(m => m == null ? "null" : m.name))}");

        // El FBX colgado de la raíz, sin mover: si Daniel lo exportó en el sitio, cae sobre el manubrio.
        var probe = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
        probe.transform.SetParent(root, false);
        Bounds pb = Module01Meeting1122.RendererBounds(probe.transform);
        log.AppendLine($"display en la raíz: c {pb.center:F3} s {pb.size:F3}");
        Renderer old = root.GetComponentsInChildren<Renderer>(true).FirstOrDefault(r => r.name == "display");
        if (old != null) log.AppendLine($"display viejo: c {old.bounds.center:F3} s {old.bounds.size:F3}");
        File.WriteAllText(System.IO.Path.Combine(Out, "scooter-display.txt"), log.ToString());

        Bounds look = old != null ? old.bounds : pb;
        Vector3 c = look.center;
        Module01Review1204.Shoot(c + new Vector3(0f, .5f, 0f) + Flat(root.right) * .01f, c, "display-top.png");
        foreach (int yaw in new[] { 0, 90, 180, 270 })
            Module01Review1204.Shoot(c + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * .6f + Vector3.up * .25f, c, $"display-yaw{yaw}.png");
        // El FBX solo, delante de la cámara, de cada lado.
        probe.transform.SetParent(null, false);
        probe.transform.SetPositionAndRotation(new Vector3(0f, 50f, 0f), Quaternion.identity);
        Bounds sb = Module01Meeting1122.RendererBounds(probe.transform);
        float dist = sb.size.magnitude * 1.6f + .1f;
        foreach (var (name, dir) in new[] { ("+x", Vector3.right), ("-x", Vector3.left), ("+y", Vector3.up + Vector3.forward * .01f), ("+z", Vector3.forward), ("-z", Vector3.back) })
            Module01Review1204.Shoot(sb.center + dir.normalized * dist, sb.center, $"display-alone{name}.png");
        Object.DestroyImmediate(probe);
        root.gameObject.SetActive(wasActive);
    }

    /// <summary>
    /// -executeMethod Module01Meeting1209.ScooterDisplay. El display de Daniel (f9ba0230, Display_scooter.fbx) en
    /// la patineta de la escena, colgado del manubrio sin mover (lo exportó en el sitio), en lugar de la caja de
    /// botones; el punto eléctrico pasa a él (piezas, pose del podio, aro) y se rehacen las miniaturas.
    /// Idempotente. Fotos de los aros en RIDESAFE_OUT.
    /// </summary>
    public static void ScooterDisplay()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        VehicleProfiles.TryGet("escooter", out var def);
        VehicleProfileSO profile = VehicleProfiles.Load(def);
        VehicleProfiles.AttachLooseParts(def.ContextValue, VehicleRoot(profile));
        profile.ConfigurePartBindings(def.Parts.ToArray());
        profile.ConfigurePodiumPoses(def.PodiumPoses);
        EditorUtility.SetDirty(profile);
        Module01VehicleStaging.MountOnPart(profile, "point_electrics", def.MountOverrides["point_electrics"]);
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
        VehiclePartRenderer.RenderAll();
        PhotoRingsOpenScene();
    }

    /// <summary>
    /// -executeMethod Module01Meeting1209.AfterDaniel1214. Lo que movió la entrega de Daniel del 14-12 (f9ba0230):
    /// el volumen de sondas del horneado a su carpeta, y la dirección y los frenos de la e-bike otra vez sobre su
    /// malla (retocó ebike.fbx y quedaron a 1,4 y 1,5 cm). Idempotente; fotos de los aros en RIDESAFE_OUT.
    /// </summary>
    public static void AfterDaniel1214()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        SceneHierarchyLayout.Apply(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        VehicleProfiles.TryGet("ebike", out var def);
        foreach (string point in new[] { "point_steering", "point_brakes" })
            Module01VehicleStaging.MountOnPart(VehicleProfiles.Load(def), point, def.MountOverrides[point]);
        EditorSceneManager.SaveOpenScenes();
        PhotoRingsOpenScene();
    }

    /// <summary>-executeMethod Module01Meeting1209.PhotoScooterDisplayInPlace: solo lectura. El FBX colgado de la raíz sin mover, sin la bici, de varios lados.</summary>
    public static void PhotoScooterDisplayInPlace()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        VehicleProfiles.TryGet("escooter", out var def);
        Transform root = VehicleRoot(VehicleProfiles.Load(def));
        foreach (Transform v in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                     .Where(t => t.Find("mount_point_steering") != null))
            v.gameObject.SetActive(v == root);
        var probe = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(ScooterDisplayFbx));
        probe.transform.SetParent(root, false);
        Renderer old = root.GetComponentsInChildren<Renderer>(true).First(r => r.name == "display");
        Bounds bar = root.GetComponentsInChildren<Renderer>(true).First(r => r.name == "Manubrio").bounds;
        Vector3 c = Module01Meeting1122.RendererBounds(probe.transform).center;
        Vector3 fwd = Flat(root.forward).normalized, right = Flat(root.right).normalized;
        void Set(string tag)
        {
            Module01Review1204.Shoot(c - fwd * .55f + Vector3.up * .35f, c, $"inplace-{tag}-piloto.png");
            Module01Review1204.Shoot(c + fwd * .6f + Vector3.up * .15f, c, $"inplace-{tag}-frente.png");
            Module01Review1204.Shoot(c + right * .7f + Vector3.up * .1f, c, $"inplace-{tag}-lado.png");
            Module01Review1204.Shoot(c - fwd * 1.6f + right * .9f + Vector3.up * .3f, new Vector3(c.x, bar.center.y + .2f, c.z), $"inplace-{tag}-lejos.png");
        }
        probe.SetActive(false);
        Set("viejo");
        probe.SetActive(true);
        old.enabled = false;
        Set("nuevo");
    }

    private static string Path(Transform t, Transform root) => t == root ? t.name : Path(t.parent, root) + "/" + t.name;

    private static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

    /// <summary>La caja de las mallas en el espacio de <paramref name="t"/>, sin escala.</summary>
    private static Bounds LocalBounds(Transform t)
    {
        Bounds local = new Bounds();
        bool first = true;
        foreach (Renderer r in t.GetComponentsInChildren<Renderer>(false))
        {
            Mesh mesh = r.GetComponent<MeshFilter>()?.sharedMesh;
            if (mesh == null)
                continue;
            for (int i = 0; i < 8; i++)
            {
                Bounds b = mesh.bounds;
                Vector3 corner = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                Vector3 p = t.InverseTransformPoint(r.transform.TransformPoint(corner));
                if (first) { local = new Bounds(p, Vector3.zero); first = false; }
                else local.Encapsulate(p);
            }
        }
        return local;
    }
}
