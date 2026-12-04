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
