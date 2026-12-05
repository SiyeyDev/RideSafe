using RideSafe.Module01;
using RideSafe.Module01.Editor;
using RideSafe.UI;
using RideSafe.UI.EditorTools;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Cambios de escena de la revisión de diseño del cliente del 24-11 (plan
/// <c>Docs/superpowers/plans/2026-11-30-m1-revision-diseno-ebike.md</c>). Pasos sueltos e
/// idempotentes, como los lotes de las reuniones, para el menú y para <c>-executeMethod</c>.
/// <para>
/// Todo se hace <b>en sitio</b> sobre lo aprobado (gramática G16): no se rehace ningún panel. Se
/// localizan los objetos por las referencias serializadas de <see cref="Module01Experience"/> y
/// <see cref="ItemInspector"/>, no por rutas, para no tocar nada que el artista haya movido.
/// </para>
/// </summary>
public static class Module01Review1130
{
    private const string Module01UiPrefab = "Assets/_Project/UI/Prefabs/PF_Module01_UI.prefab";

    /// <summary>Alto de la barra de progreso y su distancia al borde de abajo del texto, en unidades del kit.</summary>
    private const float ProgressHeight = 4f, ProgressBottom = 2f;

    /// <summary>Caja del contador «02 / 06», en unidades del kit.</summary>
    private static readonly Vector2 CounterSize = new Vector2(96f, 30f);

    /// <summary>-executeMethod Module01Review1130.RunPhase1: textos en I2 y escena de la Fase 1.</summary>
    public static void RunPhase1()
    {
        Module01MeetingTerms.Apply();
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        ApplyPhase1ToOpenScene();
        EditorSceneManager.SaveOpenScenes();
        AnimateModule01Panels();
        AssetDatabase.SaveAssets();
        Debug.Log("[M1-1130] Fase 1 aplicada");
    }

    [MenuItem("RideSafe/Módulo 1/Revisión 11-30/Fase 1: encabezado, botones neutrales y motion")]
    public static void ApplyPhase1FromMenu()
    {
        if (Application.isPlaying)
            throw new System.InvalidOperationException("Sal de Play primero.");
        ApplyPhase1ToOpenScene();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AnimateModule01Panels();
    }

    /// <summary>-executeMethod Module01Review1130.RunPhase2: escena de la Fase 2 (marcadores, contornos, SFX).</summary>
    public static void RunPhase2()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        ApplyPhase2ToOpenScene();
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
        Debug.Log("[M1-1130] Fase 2 aplicada");
    }

    [MenuItem("RideSafe/Módulo 1/Revisión 11-30/Fase 2: callouts, contornos, SFX y háptica")]
    public static void ApplyPhase2FromMenu()
    {
        if (Application.isPlaying)
            throw new System.InvalidOperationException("Sal de Play primero.");
        ApplyPhase2ToOpenScene();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
    }

    /// <summary>-executeMethod Module01Review1130.RunPhase3: logo de la felicitación (T10) y prenda a escala (T11).</summary>
    public static void RunPhase3()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        ApplyPhase3ToOpenScene();
        ApplyItemPresentations();
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
        Debug.Log("[M1-1130] Fase 3 aplicada");
    }

    /// <summary>El logo de la pared del taller, bajo el que se centra la primera felicitación (T10).</summary>
    internal const string WallLogoPath = "--- ESCENARIO ---/House04/ridesafe-horizontal-reverse (1)";

    /// <summary>
    /// T11: prendas que no se leen al tamaño común. Tamaño y giro del plan; la distancia extra (.45) se
    /// quitó tras la captura real: alejada, la chaqueta quedaba detrás del disco, sobre el mostrador.
    /// </summary>
    internal static readonly (string itemId, ItemPresentation presentation)[] Presentations =
    {
        ("hiviz_day", new ItemPresentation(.70f, -30f, 0f)),
        // PO, 2026-12-04: «los elementos en el podio se ven pequeños». Prendas y bolsos a su tamaño
        // aproximado de adulto, con tope de 70 cm; lo demás ya está cerca del suyo con los 32 cm comunes.
        ("rain_jacket", new ItemPresentation(.70f, -30f, 0f)),
        // El poncho es la más ancha: al girar, a .70 su caja bajaba 13 px sobre el popup (slice, 2026-12-04).
        ("poncho", new ItemPresentation(.50f, -30f, 0f)),
        ("reflective", new ItemPresentation(.60f, -30f, 0f)),
        ("jeans", new ItemPresentation(.70f, 0f, 0f)),
        ("low_rise_trousers", new ItemPresentation(.70f, 0f, 0f)),
        ("trousers_fitted", new ItemPresentation(.70f, 0f, 0f)),
        ("trousers_standing", new ItemPresentation(.70f, 0f, 0f)),
        ("wide_trousers", new ItemPresentation(.70f, 0f, 0f)),
        ("backpack", new ItemPresentation(.45f, -30f, 0f)),
        ("pannier", new ItemPresentation(.45f, -30f, 0f)),
    };

    /// <summary>Las voces que explican cada sección: mientras suenan, la navegación de estación se retiene.</summary>
    internal static readonly string[] ExplanationVoices = { "Narration_SelectionInstruction", "Narration_VehicleIntro" };

    /// <summary>onStarted retiene la navegación y onFinished la suelta. Idempotente.</summary>
    internal static void WireExplanationGate(Module01Experience experience)
    {
        foreach (string voice in ExplanationVoices)
        {
            RideSafe.Narration.NarrationPlayer player = System.Linq.Enumerable.FirstOrDefault(
                Object.FindObjectsByType<RideSafe.Narration.NarrationPlayer>(FindObjectsInactive.Include, FindObjectsSortMode.None),
                n => n.name == voice);
            Required(player, "la voz " + voice);
            AddOnce(player.onStarted, experience.HoldNavigation);
            AddOnce(player.onFinished, experience.ReleaseNavigation);
            EditorUtility.SetDirty(player);
        }
    }

    private static void AddOnce(UnityEngine.Events.UnityEvent evt, UnityEngine.Events.UnityAction action)
    {
        for (int i = 0; i < evt.GetPersistentEventCount(); i++)
            if (evt.GetPersistentTarget(i) == (Object)action.Target && evt.GetPersistentMethodName(i) == action.Method.Name)
                return;
        UnityEditor.Events.UnityEventTools.AddPersistentListener(evt, action);
    }

    /// <summary>Lo de la Fase 3 que vive en la escena. Idempotente.</summary>
    internal static void ApplyPhase3ToOpenScene()
    {
        Module01Experience experience = Required(Object.FindAnyObjectByType<Module01Experience>(FindObjectsInactive.Include), "Module01Experience");
        Renderer logo = Required(FindByPath(WallLogoPath), "el logo de la pared (" + WallLogoPath + ")").GetComponent<Renderer>();
        var so = new SerializedObject(experience);
        so.FindProperty("_wallLogo").objectReferenceValue = Required(logo, "el Renderer del logo de la pared");
        so.ApplyModifiedPropertiesWithoutUndo();
        WireExplanationGate(experience);
        EditorSceneManager.MarkSceneDirty(experience.gameObject.scene);
    }

    /// <summary>Escribe la presentación en el SO de cada prenda de <see cref="Presentations"/>.</summary>
    internal static void ApplyItemPresentations()
    {
        foreach (var (itemId, presentation) in Presentations)
        {
            string path = "Assets/_Project/Module01/Data/Items/SO_Item_" + itemId + ".asset";
            SafetyItemSO item = Required(AssetDatabase.LoadAssetAtPath<SafetyItemSO>(path), path);
            var so = new SerializedObject(item);
            SerializedProperty p = so.FindProperty("_presentation");
            p.FindPropertyRelative("DisplaySize").floatValue = presentation.DisplaySize;
            p.FindPropertyRelative("InitialYaw").floatValue = presentation.InitialYaw;
            p.FindPropertyRelative("ExtraDistance").floatValue = presentation.ExtraDistance;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(item);
        }
    }

    private static Transform FindByPath(string path)
    {
        string[] names = path.Split('/');
        foreach (GameObject root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (root.name != names[0]) continue;
            Transform t = root.transform;
            for (int i = 1; i < names.Length && t != null; i++) t = t.Find(names[i]);
            if (t != null) return t;
        }
        return null;
    }

    /// <summary>Lo de la Fase 2 que vive en la escena. Idempotente.</summary>
    internal static void ApplyPhase2ToOpenScene()
    {
        UIBuilderKit kit = RideSafeUIPrefabBuilder.CreateKit();
        ConfigureMarkerCallouts(kit);
        // T7: piezas, podio y contorno del podio en los perfiles; y los seis aros de la e-bike.
        Module01VehicleStaging.WireOutlines(System.Linq.Enumerable.ToArray(VehicleProfiles.LoadAll()));
        MoveEbikePoints();
        Module01Experience experience = Required(Object.FindAnyObjectByType<Module01Experience>(FindObjectsInactive.Include), "Module01Experience");
        WireSoundAndHaptics(experience);
        if (kit.MissingSprites.Count > 0)
            throw new System.InvalidOperationException("Sprites que no están en los atlas: " + string.Join(", ", kit.MissingSprites));
    }

    /// <summary>
    /// G3/G11: la etiqueta del callout va en Inter SemiBold (rol Label) sobre la píldora del kit. El
    /// callout lo monta el marcador en runtime; aquí solo se le dan la fuente y el sprite.
    /// </summary>
    internal static void ConfigureMarkerCallouts(UIBuilderKit kit)
    {
        TMP_FontAsset font = Required(kit.Subtitle.Font, "Inter SemiBold (kit.Subtitle)");
        Sprite pill = kit.S(CalloutPillSprite);
        foreach (InspectionMarker marker in Object.FindObjectsByType<InspectionMarker>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            marker.ConfigureCallout(font, pill);
            EditorUtility.SetDirty(marker);
        }
    }

    private const string CalloutPillSprite = "Status_Pill_Default";

    [MenuItem("RideSafe/Módulo 1/Revisión 11-30/Mover los puntos de la e-bike")]
    public static void MoveEbikePointsFromMenu()
    {
        if (Application.isPlaying)
            throw new System.InvalidOperationException("Sal de Play primero.");
        MoveEbikePoints();
    }

    /// <summary>
    /// T7: primero un diagnóstico de solo lectura —cada <c>mount_*</c> de la e-bike y su pieza—, y
    /// luego cada punto a su fracción de la caja de su primera pieza (<c>MountOverrides</c>), solo en la
    /// e-bike: la patineta no cambia. Reescribe los mounts existentes, con Undo.
    /// </summary>
    internal static void MoveEbikePoints()
    {
        if (!VehicleProfiles.TryGet("ebike", out VehicleProfiles.Definition bike))
            throw new System.InvalidOperationException("[M1-1130] Sin definición de la e-bike.");
        VehicleProfileSO profile = Required(VehicleProfiles.Load(bike), "SO_VehicleProfile_Ebike");
        GameObject model = Required(profile.Model, "modelo de la e-bike");
        GameObject instance = null;
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == model.name && t.Find("mount_point_steering") != null)
            {
                instance = t.gameObject;
                break;
            }
        Required(instance, "la e-bike en la escena");
        foreach (Transform mount in instance.transform)
            if (mount.name.StartsWith("mount_"))
                Debug.Log($"[M1-1130] antes: {mount.name} en {mount.position:F3}, pieza '{profile.PartNameFor(mount.name.Substring(6))}'");
        foreach (var entry in bike.MountOverrides)
            Module01VehicleStaging.MountOnPart(profile, entry.Key, entry.Value);
        EditorSceneManager.MarkSceneDirty(instance.scene);
    }

    /// <summary>
    /// T6c y T6d: el <see cref="SoundEnviorementManager"/> del proyecto —sin manager nuevo— con sus dos
    /// fuentes 2D, solo si la escena no lo tiene; y junto a <see cref="Module01Experience"/> los cues de
    /// sonido y de háptica, enlazados a los eventos que ya existen. La voz y la música no cambian.
    /// </summary>
    internal static void WireSoundAndHaptics(Module01Experience experience)
    {
        EnsureSoundManager();
        SceneHierarchyLayout.Apply(UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        var fields = new SerializedObject(experience);
        ZoneRunner runner = Required(fields.FindProperty("_runner").objectReferenceValue as ZoneRunner, "_runner");
        ItemInspector inspector = Required(fields.FindProperty("_inspector").objectReferenceValue as ItemInspector, "_inspector");
        Module01Binding binding = Required(fields.FindProperty("_binding").objectReferenceValue as Module01Binding, "_binding");
        UnityEngine.UI.Button accept = new SerializedObject(inspector).FindProperty("_acceptButton").objectReferenceValue as UnityEngine.UI.Button;

        // Botones neutros: todos los de los paneles del módulo menos el «Sí»/«Confirmar» del pedestal,
        // cuyo sonido es el del resultado (añadido, registrado o quitado).
        ModuleUI module = Required(binding.Module, "ModuleUI del binding");
        var buttons = new System.Collections.Generic.List<UnityEngine.UI.Button>();
        foreach (UnityEngine.UI.Button button in module.GetComponentsInChildren<UnityEngine.UI.Button>(true))
            if (button != accept)
                buttons.Add(button);
        if (inspector.transform.IsChildOf(module.transform) == false)
            foreach (UnityEngine.UI.Button button in inspector.GetComponentsInChildren<UnityEngine.UI.Button>(true))
                if (button != accept && !buttons.Contains(button))
                    buttons.Add(button);

        InspectionMarker[] markers = Object.FindObjectsByType<InspectionMarker>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Module01SoundCues cues = Ensure<Module01SoundCues>(experience.gameObject);
        cues.Configure(runner, inspector, experience, binding, markers, buttons.ToArray());
        EditorUtility.SetDirty(cues);

        MonoBehaviour haptics = null;
        foreach (MonoBehaviour candidate in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (candidate is RideSafe.Tutorial.IHapticFeedback)
            {
                haptics = candidate;
                break;
            }
        // La v5 no tiene AutoHandTutorialInputService (vive en las escenas del módulo 0): se vibra por
        // el adaptador que solo vibra, sin registrarse como entrada del tutorial.
        if (haptics == null)
            haptics = Ensure<RideSafe.Tutorial.AutoHand.AutoHandHapticFeedback>(experience.gameObject);
        Module01HapticCues hapticCues = Ensure<Module01HapticCues>(experience.gameObject);
        if (!hapticCues.Configure(cues, haptics))
            Debug.LogWarning("[M1-1130] Sin IHapticFeedback en la escena: el módulo 1 no vibrará.");
        EditorUtility.SetDirty(hapticCues);
        Debug.Log($"[M1-1130] Sonido: {buttons.Count} botones, {markers.Length} aros; háptica: {(haptics != null ? haptics.GetType().Name : "ninguna")}");
    }

    private static void EnsureSoundManager()
    {
        if (Object.FindAnyObjectByType<SoundEnviorementManager>(FindObjectsInactive.Include) != null)
            return;
        // Va a la carpeta de lógica (SceneHierarchyLayout); en Play se suelta a la raíz para DontDestroyOnLoad.
        var go = new GameObject("SoundEnviorementManager");
        SoundEnviorementManager manager = go.AddComponent<SoundEnviorementManager>();
        var fields = new SerializedObject(manager);
        fields.FindProperty("_audioSource").objectReferenceValue = Source(go);
        fields.FindProperty("_audioSourceAmbiental").objectReferenceValue = Source(go);
        fields.ApplyModifiedPropertiesWithoutUndo();
        Undo.RegisterCreatedObjectUndo(go, "SoundEnviorementManager");
    }

    private static AudioSource Source(GameObject go)
    {
        AudioSource source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;   // 2D: un SFX de interfaz no viene de un lugar
        source.loop = false;
        return source;
    }

    private static T Ensure<T>(GameObject go) where T : Component
    {
        T component = go.GetComponent<T>();
        return component != null ? component : go.AddComponent<T>();
    }

    /// <summary>Lo de la Fase 1 que vive en la escena. También lo llama la composición de paneles.</summary>
    internal static void ApplyPhase1ToOpenScene()
    {
        UIBuilderKit kit = RideSafeUIPrefabBuilder.CreateKit();
        var ui = new UIElements(kit);
        Module01Experience experience = Required(Object.FindAnyObjectByType<Module01Experience>(FindObjectsInactive.Include), "Module01Experience");
        ComposeInspectionHeader(kit, experience);
        NeutralizeDecisions(ui, experience);
        if (kit.MissingSprites.Count > 0)
            throw new System.InvalidOperationException("Sprites que no están en los atlas: " + string.Join(", ", kit.MissingSprites));
    }

    /// <summary>
    /// G4: el cartel aprobado de la parada lleva, en la inspección, el contador «02 / 06» a la derecha
    /// del título y la barra segmentada abajo. El cartel no se rehace: se le añaden dos hijos.
    /// </summary>
    internal static void ComposeInspectionHeader(UIBuilderKit kit, Module01Experience experience)
    {
        var fields = new SerializedObject(experience);
        GameObject sign = Required(fields.FindProperty("_instruction").objectReferenceValue as GameObject, "_instruction");
        TMP_Text instruction = Required(fields.FindProperty("_instructionText").objectReferenceValue as TMP_Text, "_instructionText");

        TMP_Text counter = Child<TextMeshProUGUI>(instruction.transform, Module01Experience.InspectionCounterName);
        RectTransform counterRect = counter.rectTransform;
        counterRect.anchorMin = counterRect.anchorMax = counterRect.pivot = new Vector2(1f, 1f);
        counterRect.anchoredPosition = Vector2.zero;
        counterRect.sizeDelta = CounterSize;
        counter.font = kit.H1.Font;               // Manrope Bold: números (manual §08, rol Numeral)
        counter.fontSize = UITokens.Type.NumeralSize;
        counter.color = UITokens.ClearWhite;
        counter.alignment = TextAlignmentOptions.TopRight;
        counter.textWrappingMode = TextWrappingModes.NoWrap;
        counter.raycastTarget = false;
        counter.text = Module01Experience.InspectionProgress(0, 6);
        counter.gameObject.SetActive(false);       // solo en la inspección; lo enciende Module01Experience
        EditorUtility.SetDirty(counter);

        // Dentro del texto, en el margen de abajo que Module01Experience le reserva en la inspección:
        // así el cartel (HugText) crece con ella y la barra nunca toca su borde.
        Transform stale = sign.transform.Find("InspectionProgress");
        if (stale != null && stale.parent != instruction.transform)
            Object.DestroyImmediate(stale.gameObject);
        RectTransform barRect = Child<RectTransform>(instruction.transform, "InspectionProgress");
        barRect.anchorMin = new Vector2(0f, 0f);
        barRect.anchorMax = new Vector2(1f, 0f);
        barRect.pivot = new Vector2(.5f, 0f);
        barRect.offsetMin = new Vector2(0f, ProgressBottom);
        barRect.offsetMax = new Vector2(0f, ProgressBottom + ProgressHeight);
        InspectionProgressBar bar = barRect.GetComponent<InspectionProgressBar>();
        if (bar == null)
            bar = barRect.gameObject.AddComponent<InspectionProgressBar>();
        barRect.gameObject.SetActive(false);
        EditorUtility.SetDirty(bar);

        fields.FindProperty("_inspectionCounter").objectReferenceValue = counter;
        fields.FindProperty("_progressBar").objectReferenceValue = bar;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>
    /// G2: una decisión evaluada no sugiere la respuesta. El ✓ del pedestal arranca neutral, igual que
    /// ✕, y solo es primario cuando confirma una revisión del vehículo (lo cambia la sección en
    /// runtime). «Siguiente estación» pasa a navegación secundaria, como «Estación anterior».
    /// Solo cambia el estilo: posición, tamaño e icono son los aprobados.
    /// </summary>
    internal static void NeutralizeDecisions(UIElements ui, Module01Experience experience)
    {
        ItemInspector inspector = Required(Object.FindAnyObjectByType<ItemInspector>(FindObjectsInactive.Include), "ItemInspector");
        var accept = Required(new SerializedObject(inspector).FindProperty("_acceptButton").objectReferenceValue as UnityEngine.UI.Button, "_acceptButton");
        ui.MakeEmphasizable(accept, startPrimary: false);

        GameObject navigation = Required(new SerializedObject(experience).FindProperty("_navigation").objectReferenceValue as GameObject, "_navigation");
        foreach (UnityEngine.UI.Button button in navigation.GetComponentsInChildren<UnityEngine.UI.Button>(true))
            if (button.name == "NextZoneButton")
                ui.ApplyPill(button, primary: false);
    }

    /// <summary>G7: los paneles del módulo 1 entran y salen con motion. No cambia su diseño.</summary>
    internal static void AnimateModule01Panels()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(Module01UiPrefab);
        try
        {
            ModuleUI module = Required(root.GetComponent<ModuleUI>(), "ModuleUI en PF_Module01_UI");
            if (module.AnimateTransitions)
                return;
            module.AnimateTransitions = true;
            PrefabUtility.SaveAsPrefabAsset(root, Module01UiPrefab);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static T Child<T>(Transform parent, string name) where T : Component
    {
        Transform existing = parent.Find(name);
        GameObject go = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform));
        if (existing == null)
        {
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
        }
        T component = go.GetComponent<T>();
        return component != null ? component : go.AddComponent<T>();
    }

    private static T Required<T>(T value, string what) where T : class
    {
        if (value == null || (value is Object unityObject && unityObject == null))
            throw new System.InvalidOperationException("[M1-1130] No se encontró " + what + " en la escena.");
        return value;
    }
}
