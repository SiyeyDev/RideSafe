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

    /// <summary>
    /// -executeMethod Module01Review1205.ProbeMountCandidates: solo lectura (no guarda). Para cada vehículo,
    /// dónde caerían los aros de dirección, frenos y llantas con varias fracciones, y cuánto se separan en
    /// pantalla desde el punto de exhibición (como HandlebarMarkerSpacingTests) → probe-mounts.txt.
    /// </summary>
    public static void ProbeMountCandidates()
    {
        EditorSceneManager.OpenScene(RideSafe.Module01.Editor.Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        var log = new System.Text.StringBuilder();
        Transform eye = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .First(t => t.name == "anchor_" + RideSafe.Module01.Module01Director.VehicleAnchorId);
        var candidates = new System.Collections.Generic.Dictionary<string, (string Point, Vector3[] Fractions)[]>
        {
            ["ebike"] = new[]
            {
                ("point_steering", new[] { new Vector3(.6f, .7f, .5f), new Vector3(.78f, .72f, .5f), new Vector3(.72f, .78f, .5f), new Vector3(.8f, .66f, .5f), new Vector3(.75f, .74f, 0f), new Vector3(.75f, .74f, 1f) }),
                ("point_brakes", new[] { new Vector3(.5f, .5f, .9f), new Vector3(0f, 0f, .9f), new Vector3(1f, 0f, .9f), new Vector3(0f, 1f, .9f), new Vector3(1f, 1f, .9f), new Vector3(.5f, 0f, .9f), new Vector3(.5f, 1f, .9f) }),
                ("point_electrics", new[] { new Vector3(.85f, .5f, .5f) }),
                ("point_wheels", new[] { new Vector3(.95f, .4f, 1f) }),
            },
            ["escooter"] = new[]
            {
                ("point_steering", new[] { new Vector3(.5f, .2f, .5f), new Vector3(.8f, .2f, .5f), new Vector3(.8f, .28f, .5f), new Vector3(.9f, .25f, .5f), new Vector3(.5f, .5f, .5f) }),
                ("point_brakes", new[] { new Vector3(.5f, .5f, .9f) }),
                ("point_electrics", new[] { new Vector3(.5f, .5f, .5f) }),
                ("point_wheels", new[] { new Vector3(.5f, .5f, 0f), new Vector3(.5f, .5f, 1f), new Vector3(.3f, .4f, 0f), new Vector3(.3f, .4f, 1f), new Vector3(.7f, .4f, 0f), new Vector3(.7f, .4f, 1f) }),
            },
        };
        foreach (var vehicle in candidates)
        {
            RideSafe.Module01.Editor.VehicleProfiles.TryGet(vehicle.Key, out var def);
            var profile = RideSafe.Module01.Editor.VehicleProfiles.Load(def);
            Transform root = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .First(t => t.name == profile.Model.name && t.Find("mount_point_steering") != null);
            Bounds vehicleLocal = RideSafe.Module01.Editor.Module01VehicleStaging.PartBounds(root, root);
            log.AppendLine($"== {vehicle.Key}");
            foreach (string zoneId in new[] { "cockpit", "wheels" })
            {
                RideSafe.Module01.ZoneSO zone = profile.InspectionZones.First(z => z.ZoneId == zoneId);
                root.localRotation = Quaternion.Euler(0f, profile.YawFor(zone), 0f);
                log.AppendLine($"-- zona {zoneId} (yaw {profile.YawFor(zone)})");
                var screen = new System.Collections.Generic.List<(string Label, string Point, Vector2 S, float Dist)>();
                foreach (var (point, fractions) in vehicle.Value)
                {
                    Transform part = root.GetComponentsInChildren<Transform>(true).First(t => t.name == profile.PartNameFor(point));
                    Bounds partLocal = RideSafe.Module01.Editor.Module01VehicleStaging.PartBounds(root, part);
                    foreach (Vector3 f in fractions)
                    {
                        Vector3 local = RideSafe.Module01.Editor.Module01VehicleStaging.SnapToMesh(root, part,
                            RideSafe.Module01.Editor.Module01VehicleStaging.MountPositionInPart(partLocal, vehicleLocal, f));
                        Vector3 world = root.TransformPoint(local);
                        Vector3 e = eye.InverseTransformPoint(world);
                        screen.Add(($"{point}{f}", point, new Vector2(e.x, e.y) / Mathf.Max(e.z, .01f), Vector3.Distance(world, eye.position)));
                    }
                }
                float depth = 2f;
                foreach (var a in screen)
                    log.AppendLine($"   {a.Label,-36} dist {a.Dist:F2}  pantalla ({a.S.x * depth * 100:F1}, {a.S.y * depth * 100:F1}) cm@2m");
                foreach (var a in screen.Where(s => s.Point == "point_steering"))
                    foreach (var b in screen.Where(s => s.Point == "point_brakes" || s.Point == "point_electrics"))
                    {
                        Vector2 d = (a.S - b.S) * ((a.Dist + b.Dist) * .5f);
                        log.AppendLine($"   gap {a.Label} ~ {b.Label}: {Mathf.Max(Mathf.Abs(d.x), Mathf.Abs(d.y)) * 100:F1} cm");
                    }
                foreach (var a in screen.Where(s => s.Point == "point_brakes"))
                    foreach (var b in screen.Where(s => s.Point == "point_electrics"))
                    {
                        Vector2 d = (a.S - b.S) * ((a.Dist + b.Dist) * .5f);
                        log.AppendLine($"   gap {a.Label} ~ {b.Label}: {Mathf.Max(Mathf.Abs(d.x), Mathf.Abs(d.y)) * 100:F1} cm");
                    }
            }
        }
        File.WriteAllText(Path.Combine(OutDir(), "probe-mounts.txt"), log.ToString());
    }

    /// <summary>
    /// -executeMethod Module01Review1205.PhotoMountCandidates: solo lectura. Una foto de cerca por candidato
    /// (bolita magenta), mirando desde el punto de exhibición con el vehículo girado a su zona, y la
    /// separación en pantalla de cada candidato de dirección con frenos y pantalla → probe-mounts2.txt.
    /// </summary>
    public static void PhotoMountCandidates()
    {
        EditorSceneManager.OpenScene(RideSafe.Module01.Editor.Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        Transform eye = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .First(t => t.name == "anchor_" + RideSafe.Module01.Module01Director.VehicleAnchorId);
        var log = new System.Text.StringBuilder();
        var shots = new (string Vehicle, string Zone, string Point, Vector3 F)[]
        {
            ("ebike", "cockpit", "point_steering", new Vector3(.6f, .7f, .5f)),
            ("ebike", "cockpit", "point_steering", new Vector3(.78f, .72f, .5f)),
            ("ebike", "cockpit", "point_steering", new Vector3(.68f, .72f, .5f)),
            ("ebike", "cockpit", "point_steering", new Vector3(.7f, .7f, .5f)),
            ("ebike", "cockpit", "point_steering", new Vector3(.65f, .73f, .5f)),
            ("ebike", "cockpit", "point_electrics", new Vector3(.85f, .5f, .5f)),
            ("ebike", "cockpit", "point_electrics", new Vector3(.15f, .5f, .5f)),
            ("ebike", "cockpit", "point_electrics", new Vector3(.5f, .5f, .5f)),
            ("ebike", "cockpit", "point_brakes", new Vector3(.5f, .5f, .9f)),
            ("escooter", "cockpit", "point_steering", new Vector3(.5f, .5f, .5f)),
            ("escooter", "cockpit", "point_steering", new Vector3(.8f, .28f, .5f)),
            ("escooter", "cockpit", "point_steering", new Vector3(.8f, .2f, .5f)),
            ("escooter", "cockpit", "point_steering", new Vector3(.9f, .12f, .5f)),
            ("escooter", "wheels", "point_wheels", new Vector3(.25f, .4f, 1f)),
            ("escooter", "wheels", "point_wheels", new Vector3(.5f, .5f, 1f)),
        };
        var screen = new System.Collections.Generic.List<(string Label, string Point, Vector2 S, float Dist)>();
        int i = 0;
        foreach (var s in shots)
        {
            RideSafe.Module01.Editor.VehicleProfiles.TryGet(s.Vehicle, out var def);
            var profile = RideSafe.Module01.Editor.VehicleProfiles.Load(def);
            Transform root = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .First(t => t.name == profile.Model.name && t.Find("mount_point_steering") != null);
            foreach (Transform other in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                         .Where(t => t.Find("mount_point_steering") != null))
                other.gameObject.SetActive(other == root);
            root.localRotation = Quaternion.Euler(0f, profile.YawFor(profile.InspectionZones.First(z => z.ZoneId == s.Zone)), 0f);
            Transform part = root.GetComponentsInChildren<Transform>(true).First(t => t.name == profile.PartNameFor(s.Point));
            Vector3 world = root.TransformPoint(RideSafe.Module01.Editor.Module01VehicleStaging.SnapToMesh(root, part,
                RideSafe.Module01.Editor.Module01VehicleStaging.MountPositionInPart(
                    RideSafe.Module01.Editor.Module01VehicleStaging.PartBounds(root, part),
                    RideSafe.Module01.Editor.Module01VehicleStaging.PartBounds(root, root), s.F)));
            GameObject dot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(dot.GetComponent<Collider>());
            dot.transform.position = world;
            dot.transform.localScale = Vector3.one * .025f;
            var m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            m.SetColor("_BaseColor", Color.magenta);
            dot.GetComponent<Renderer>().sharedMaterial = m;
            Vector3 toEye = (eye.position - world).normalized;
            string file = $"cand{i:D2}-{s.Vehicle}-{s.Point}-{s.F.x:F2}_{s.F.y:F2}_{s.F.z:F2}.png";
            Module01Review1204.Shoot(world + toEye * .7f, world, file);
            Object.DestroyImmediate(dot);
            if (s.Vehicle == "ebike")
            {
                Vector3 e = eye.InverseTransformPoint(world);
                screen.Add(($"{s.Point}{s.F}", s.Point, new Vector2(e.x, e.y) / e.z, Vector3.Distance(world, eye.position)));
            }
            log.AppendLine($"{file}: {world:F3}");
            i++;
        }
        foreach (var a in screen.Where(x => x.Point == "point_steering"))
            foreach (var b in screen.Where(x => x.Point != "point_steering"))
            {
                Vector2 d = (a.S - b.S) * ((a.Dist + b.Dist) * .5f);
                log.AppendLine($"gap {a.Label} ~ {b.Label}: {Mathf.Max(Mathf.Abs(d.x), Mathf.Abs(d.y)) * 100:F1} cm");
            }
        foreach (var a in screen.Where(x => x.Point == "point_electrics"))
            foreach (var b in screen.Where(x => x.Point == "point_brakes"))
            {
                Vector2 d = (a.S - b.S) * ((a.Dist + b.Dist) * .5f);
                log.AppendLine($"gap {a.Label} ~ {b.Label}: {Mathf.Max(Mathf.Abs(d.x), Mathf.Abs(d.y)) * 100:F1} cm");
            }
        File.WriteAllText(Path.Combine(OutDir(), "probe-mounts2.txt"), log.ToString());
    }

    /// <summary>
    /// -executeMethod Module01Review1205.RunScooterMountsOnly: los anclajes de la patineta
    /// (<c>MountOverrides</c>) sobre su pieza, como los de la bici; guarda v5 y fotografía dirección y
    /// llantas desde el punto de exhibición → scooter-mount-*.png.
    /// </summary>
    public static void RunScooterMountsOnly()
    {
        EditorSceneManager.OpenScene(RideSafe.Module01.Editor.Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        RideSafe.Module01.Editor.VehicleProfiles.TryGet("escooter", out var def);
        var profile = RideSafe.Module01.Editor.VehicleProfiles.Load(def);
        foreach (var entry in def.MountOverrides)
            RideSafe.Module01.Editor.Module01VehicleStaging.MountOnPart(profile, entry.Key, entry.Value);
        EditorSceneManager.SaveOpenScenes();

        Transform eye = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .First(t => t.name == "anchor_" + RideSafe.Module01.Module01Director.VehicleAnchorId);
        Transform root = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .First(t => t.name == profile.Model.name && t.Find("mount_point_steering") != null);
        foreach (Transform other in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                     .Where(t => t.Find("mount_point_steering") != null))
            other.gameObject.SetActive(other == root);
        foreach (var (point, zone) in new[] { ("point_steering", "cockpit"), ("point_wheels", "wheels") })
        {
            root.localRotation = Quaternion.Euler(0f, profile.YawFor(profile.InspectionZones.First(z => z.ZoneId == zone)), 0f);
            Vector3 at = root.Find("mount_" + point).position;
            GameObject dot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Object.DestroyImmediate(dot.GetComponent<Collider>());
            dot.transform.position = at;
            dot.transform.localScale = Vector3.one * .025f;
            var m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            m.SetColor("_BaseColor", Color.magenta);
            dot.GetComponent<Renderer>().sharedMaterial = m;
            Module01Review1204.Shoot(at + (eye.position - at).normalized * .8f, at, $"scooter-mount-{point}.png");
            Object.DestroyImmediate(dot);
        }
        Debug.Log("[M1-1205] aros de la patineta sobre su pieza");
    }

    /// <summary>-executeMethod Module01Review1205.ProbeEntranceGeometry: solo lectura. Cajas del portón, el marco y el piso a cada lado.</summary>
    public static void ProbeEntranceGeometry()
    {
        EditorSceneManager.OpenScene(RideSafe.Module01.Editor.Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        var log = new System.Text.StringBuilder();
        foreach (Renderer r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                     .Where(r => r.name.StartsWith("Door_Garage") || r.name == "marco" || r.name == "concreto" || r.transform.parent?.name == "marco"
                                 || r.name.ToLower().Contains("umbral") || r.name.ToLower().Contains("jamb")))
            log.AppendLine($"{AnimationUtility.CalculateTransformPath(r.transform, null),-60} {r.bounds.center:F3} / {r.bounds.size:F3} mats {string.Join(",", r.sharedMaterials.Select(m => m == null ? "null" : m.name))}");
        foreach (Collider c in Object.FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                     .Where(c => c.name == "Garage Floor Collider" || c.name.StartsWith("Door_Garage")))
            log.AppendLine($"collider {c.name} {c.bounds.center:F3} / {c.bounds.size:F3}");
        File.WriteAllText(Path.Combine(OutDir(), "probe-entrance-geo.txt"), log.ToString());
    }

    private const string ShadowTexturePath = "Assets/_Project/Module01/Art/Materials/T_Entrance_ContactShadow.png";
    private const string ShadowMaterialPath = "Assets/_Project/Module01/Art/Materials/M_Entrance_ContactShadow.mat";
    public const string ShadowName = "Entrance_ContactShadow";

    /// <summary>
    /// -executeMethod Module01Review1205.RunEntranceShadowOnly: documento 24-11 (01:13), «una sombra de
    /// contacto». Franja negra transparente en el piso de fuera, pegada al umbral del portón y a lo ancho
    /// del hueco, más oscura junto al umbral. Sin luz horneada: no hay que rehornear. Idempotente; fotos
    /// desde la primera mesa → entrance-shadow-*.png.
    /// </summary>
    public static void RunEntranceShadowOnly()
    {
        EditorSceneManager.OpenScene(RideSafe.Module01.Editor.Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        Renderer door = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Single(r => r.name == "Door_Garage_Brown_5x" && r.transform.parent?.name == "House04");
        Bounds d = door.bounds;

        // El piso de fuera, medido: la escena casi no tiene colliders.
        Renderer concrete = Module01Review1204.EntranceConcrete();
        var probe = concrete.gameObject.AddComponent<MeshCollider>();
        float floorY = Physics.Raycast(new Vector3(d.center.x, 3f, d.max.z + .2f), Vector3.down, out RaycastHit hit, 6f) && hit.collider == probe
            ? hit.point.y : concrete.bounds.max.y;
        Object.DestroyImmediate(probe);

        // Siempre se reescribe (mismo GUID): así ajustar la caída es volver a correr el lote.
        {
            const int w = 4, h = 128;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                float t = y / (h - 1f);
                float a = .85f * Mathf.Pow(1f - t, 1.6f);   // oscura en el umbral, se apaga hacia fuera
                for (int x = 0; x < w; x++) tex.SetPixel(x, y, new Color(0f, 0f, 0f, a));
            }
            File.WriteAllBytes(ShadowTexturePath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(ShadowTexturePath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(ShadowTexturePath);
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(ShadowMaterialPath);
        if (mat == null)
        {
            mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            mat.SetColor("_BaseColor", Color.white);
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(ShadowTexturePath));
            AssetDatabase.CreateAsset(mat, ShadowMaterialPath);
        }

        Transform parent = door.transform.root;   // la raíz «--- ESCENARIO ---»: sin giros ni escalas de la casa
        Transform existing = parent.Find(ShadowName);
        GameObject strip = existing != null ? existing.gameObject : GameObject.CreatePrimitive(PrimitiveType.Quad);
        if (existing == null)
        {
            Object.DestroyImmediate(strip.GetComponent<Collider>());
            strip.name = ShadowName;
            strip.transform.SetParent(parent, true);
        }
        const float depth = .35f;
        // La cara del quad mira a +Y y la v de la textura crece hacia fuera (+Z).
        strip.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        Vector3 lossy = parent.lossyScale;
        strip.transform.localScale = new Vector3((d.size.x + .1f) / lossy.x, depth / lossy.z, 1f / lossy.y);
        strip.transform.position = new Vector3(d.center.x, floorY + .004f, d.center.z + depth * .5f);
        var renderer = strip.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = mat;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        renderer.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
        GameObjectUtility.SetStaticEditorFlags(strip, 0);
        EditorUtility.SetDirty(strip);
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
        Debug.Log($"[M1-1205] sombra de contacto: piso {floorY:F3}, {renderer.bounds.center:F3} / {renderer.bounds.size:F3}");
        Module01Review1204.PhotoEntrance("entrance-shadow");
    }

    /// <summary>-executeMethod Module01Review1205.ProbeThreshold: solo lectura. Qué renderers hay en el suelo del hueco del portón.</summary>
    public static void ProbeThreshold()
    {
        EditorSceneManager.OpenScene(RideSafe.Module01.Editor.Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        var zone = new Bounds(new Vector3(-.05f, .1f, 6.9f), new Vector3(6f, .5f, 1.6f));
        var log = new System.Text.StringBuilder();
        foreach (Renderer r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(r => r.bounds.Intersects(zone)))
            log.AppendLine($"{AnimationUtility.CalculateTransformPath(r.transform, null),-70} act {r.gameObject.activeInHierarchy} {r.bounds.min:F3} .. {r.bounds.max:F3} mats {string.Join(",", r.sharedMaterials.Select(m => m == null ? "null" : m.name))}");
        File.WriteAllText(Path.Combine(OutDir(), "probe-threshold.txt"), log.ToString());
    }

    /// <summary>-executeMethod Module01Review1205.PhotoShadowOnOff: el umbral desde dentro, con y sin la sombra de contacto.</summary>
    public static void PhotoShadowOnOff()
    {
        EditorSceneManager.OpenScene(RideSafe.Module01.Editor.Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        foreach (Renderer door in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.name.StartsWith("Door_Garage")))
            door.enabled = false;
        Renderer shadow = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None).Single(r => r.name == ShadowName);
        Vector3 eye = new Vector3(-1.2f, 1.6f, 4.6f), at = new Vector3(0f, 0f, 6.9f);
        Module01Review1204.Shoot(eye, at, "shadow-warmup.png");   // el primer render en batch sale sin luz
        shadow.enabled = false;
        Module01Review1204.Shoot(eye, at, "shadow-off.png");
        shadow.enabled = true;
        Module01Review1204.Shoot(eye, at, "shadow-on.png");
    }

    /// <summary>-executeMethod Module01Review1205.PhotoEntranceOnly: solo fotos de la entrada desde la primera mesa.</summary>
    public static void PhotoEntranceOnly()
    {
        EditorSceneManager.OpenScene(RideSafe.Module01.Editor.Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        Module01Review1204.PhotoEntrance("entrance-check");
    }

    private static string OutDir() => System.Environment.GetEnvironmentVariable("RIDESAFE_OUT") ?? "Docs/verification";
}
