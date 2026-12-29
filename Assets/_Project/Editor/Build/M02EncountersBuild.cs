using RideSafe.Encounters;
using TMPro;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Monta los eventos del M2 en la escena que se está generando: el velo gris con su texto (presentador
/// provisional hasta la interfaz de Cindy) y cada evento con su actor. Nada se coloca
/// a mano: los eventos leen las marcas de Daniel por nombre al cargar la ciudad. Los números son valores
/// iniciales de prototipo (se calibran en el visor).
/// </summary>
public static class M02EncountersBuild
{
    private const string DataFolder = "Assets/_Project/Module02/Data/Encounters";
    private const string TrafficFolder = "Assets/_Project/Module02/Prefabs/Traffic/";
    private const string Module01UiPath = "Assets/_Project/UI/Prefabs/PF_Module01_UI.prefab";
    private const string Module02UiPath = "Assets/_Project/UI/Prefabs/PF_Module02_UI.prefab";
    private const float VeilDistance = 0.8f;
    /// <summary>El canvas del M1 va a 1,8 m y escala 0,002 (Module01PresentationBuilder).</summary>
    private const float Module01CanvasDistance = 1.8f;
    private const float Module01CanvasScale = 0.002f;
    /// <summary>Delante del velo; con la escala ajustada se ve del mismo tamaño que el panel del M1.</summary>
    private const float UiDistance = 0.7f;
    /// <summary>
    /// La cámara de la bici abarca más que la del M1: a la misma escala angular la tarjeta ocupaba 1/4 del
    /// ancho del vídeo y en el del M1 ocupa 1/3. Se sube para que se vea igual que allí.
    /// </summary>
    private const float UiBoost = 1.3f;
    /// <summary>Alto extra del texto de la práctica: solo qué hiciste, dos líneas (Esteban, 15-12), en px del canvas.</summary>
    private const float BodyGrow = 40f;
    /// <summary>La tarjeta final: dos líneas de texto cuando hay que repetir el módulo.</summary>
    private const float EndBodyGrow = 40f;
    /// <summary>El resumen («Mi elección» del M1) ocupa todo el canvas: se reduce para dejar libre el manubrio.</summary>
    private const float SummaryScale = 0.78f;
    private const float SummaryLift = 70f;
    private const float HintFontSize = 14f;
    private const float HintHeight = 22f;
    private const float HintGap = 10f;
    private const float ChipTextWidth = 520f;
    /// <summary>
    /// Zona de no paso del peatón (m alrededor de su centro): el alumno no puede entrar sin obligarlo a frenar o
    /// apartarse (M2-C4). Valor inicial de prototipo.
    /// </summary>
    private const float PedestrianNoEntry = 1.5f;

    /// <summary>Ficha de un evento. Esquina y salida van en el marco de la marca de conflicto.</summary>
    public struct Spec
    {
        public string Id;
        public RunMode Mode;
        public string Wait, Conflict, Actor;
        public Vector3 Corner, Exit;
        public float TurnRadius;
        public float Speed;
        public Vector2 SpeedRange;
        public float HalfLength, ActorRadius;
        public string Model;
        public float ArmDistance, MinGoDistance, CueLead, CommitDistance, ClearDistance, StartOffset;
        public bool GoFromConflict;
        public EncounterDirector.StopLine[] StopLines;
        public bool FreezePastConflictOnly;
        /// <summary>Solo es error el contacto de verdad (P1, 18-12).</summary>
        public bool ContactOnly;
        /// <summary>Cerrado hasta que lo abre el salto a la evaluación (18-12).</summary>
        public bool StartsLocked;
        public float FreezeLineOffset;
        public string Voice;
        public EncounterFeedbackSO Feedback;
        /// <summary>Práctica: vídeo de cómo se hace (ruta del asset). Vacío o sin el archivo: aviso de vídeo provisional.</summary>
        public string Video;
        /// <summary>Otro cuerpo que va con el actor (P3: el menor) y su escala.</summary>
        public string Companion;
        public float CompanionScale;
    }

    public static Spec Car(string id, RunMode mode, string wait, string conflict, string actor, Vector3 corner, Vector3 exit,
        float turnRadius, float speed, Vector2 range, string model) => new Spec
    {
        Id = id, Mode = mode, Wait = wait, Conflict = conflict, Actor = actor, Corner = corner, Exit = exit,
        TurnRadius = turnRadius, Speed = speed, SpeedRange = range, HalfLength = 1.1f, ActorRadius = 1f, Model = model,
        ArmDistance = 50f, MinGoDistance = 12f, CueLead = 0.3f, CommitDistance = 10f, ClearDistance = 6f
    };

    public static Spec Walker(string id, RunMode mode, string wait, string conflict, string actor, Vector3 corner, Vector3 exit,
        string model) => new Spec
    {
        Id = id, Mode = mode, Wait = wait, Conflict = conflict, Actor = actor, Corner = corner, Exit = exit,
        TurnRadius = 1f, Speed = 1.4f, SpeedRange = new Vector2(1.1f, 1.8f), HalfLength = 0f, ActorRadius = PedestrianNoEntry,
        Model = model, ArmDistance = 60f, MinGoDistance = 15f, CueLead = 0.2f, CommitDistance = 3f, ClearDistance = 2.5f
    };

    /// <summary>
    /// Velo gris y, delante, un canvas en el mundo como el del M1 (1002×556 px a 0,002 y 1,8 m; aquí más cerca,
    /// a la misma escala angular, para quedar delante del velo) con copias exactas de sus piezas: la tarjeta de
    /// «Intentémoslo de nuevo» del M1 y la pastilla de confirmación del kit. Nada se redibuja: la línea gráfica es
    /// la del M1 (guía aprobada por el cliente, Charlie 09-12).
    /// </summary>
    public static FreezeOverlay AddOverlay(Camera head, MonoBehaviour vehicle)
    {
        var root = new GameObject("FreezeOverlay");
        root.transform.SetParent(head.transform, false);

        GameObject veil = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Object.DestroyImmediate(veil.GetComponent<Collider>());
        veil.name = "Veil";
        veil.transform.SetParent(root.transform, false);
        veil.transform.localPosition = new Vector3(0f, 0f, VeilDistance);
        veil.transform.localScale = new Vector3(4f, 4f, 1f);
        var veilRenderer = veil.GetComponent<MeshRenderer>();
        veilRenderer.sharedMaterial = M02InputSpikeBuild.LoadOrCreateMaterial("M_FreezeGray", "Sprites/Default", Color.white);
        veilRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        GameObject module01 = AssetDatabase.LoadAssetAtPath<GameObject>(Module01UiPath);
        GameObject module02 = AssetDatabase.LoadAssetAtPath<GameObject>(Module02UiPath);
        var canvasRect = (RectTransform)new GameObject("EncounterUI", typeof(RectTransform), typeof(Canvas)).transform;
        // Sin GraphicRaycaster: las manos van en el manubrio y sus punteros caían sobre el botón (estado «hover», coral
        // desvaído). Se confirma con los frenos o Enter, como pide el GDD (controles montados).
        canvasRect.SetParent(root.transform, false);
        canvasRect.localPosition = new Vector3(0f, 0f, UiDistance);
        canvasRect.localScale = Vector3.one * (Module01CanvasScale * UiDistance / Module01CanvasDistance * UiBoost);
        canvasRect.sizeDelta = ((RectTransform)module01.transform).sizeDelta;
        var canvas = canvasRect.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = head;

        FreezeOverlay.Card feedback = CopyCard(module01, canvasRect, "Feedback", BodyGrow);
        FreezeOverlay.Card accident = CopyCard(module01, canvasRect, "Accident", null);
        FreezeOverlay.Card end = CopyCard(module01, canvasRect, "End", EndBodyGrow, keepAward: true);

        // Resumen de la evaluación: el panel «Mi elección» del M1 (barra de título, nota y una lista con el estado de
        // cada fila). Su botón dice «Continuar» y debajo va la indicación de los frenos, como en las tarjetas.
        GameObject summary = Object.Instantiate(module01.transform.Find("Comparison").gameObject, canvasRect, false);
        summary.name = "Summary";
        summary.SetActive(false);
        // Es un panel de pantalla completa: un poco más pequeño y centrado, para que el botón no quede tras el manubrio.
        var summaryRect = (RectTransform)summary.transform;
        summaryRect.localScale = Vector3.one * SummaryScale;
        summaryRect.anchoredPosition += new Vector2(0f, SummaryLift); // se escala sobre su centro; sube para que botón e indicación libren el manubrio
        var summaryButton = summary.transform.Find("ExplainButton").GetComponent<UnityEngine.UI.Button>();
        TMP_Text summaryHint = Object.Instantiate(feedback.Hint.gameObject, summaryButton.transform, false).GetComponent<TMP_Text>();
        summaryHint.name = "Hint";
        summaryHint.color = new Color(1f, 1f, 1f, 0.9f); // fuera de la tarjeta, sobre el velo gris
        RectTransform hintRect = summaryHint.rectTransform;
        hintRect.anchorMin = hintRect.anchorMax = new Vector2(0.5f, 0f);
        hintRect.pivot = new Vector2(0.5f, 1f);
        hintRect.anchoredPosition = new Vector2(0f, -HintGap);

        // Vídeo de cómo se hace: el panel de explicación del M1 (pantalla, barra de avance, «reproduciendo»), el mismo de
        // los EPP (Charlie, 15-12). Sin lo que es de los elementos del M1 (fila, contador, texto) ni los botones de puntero:
        // se continúa con los frenos, como en las tarjetas.
        GameObject videoPanel = Object.Instantiate(module01.transform.Find("Explanation").gameObject, canvasRect, false);
        videoPanel.name = "Video";
        videoPanel.SetActive(false);
        var videoRect = (RectTransform)videoPanel.transform;
        videoRect.localScale = Vector3.one * SummaryScale;
        videoRect.anchoredPosition += new Vector2(0f, SummaryLift);
        var videoView = videoPanel.GetComponent<RideSafe.UI.ExplanationView>();
        var viewData = new SerializedObject(videoView);
        // Solo la pantalla: fuera la tarjeta del elemento, su explicación y el subtítulo del M1. La pantalla y su
        // etiqueta (que lleva el título) quedan centradas.
        foreach (string part in new[] { "ItemCard", "Explanation", "Subtitle" })
            videoPanel.transform.Find(part).gameObject.SetActive(false);
        var videoCard = (RectTransform)videoPanel.transform.Find("VideoCard");
        var videoBadge = (RectTransform)videoPanel.transform.Find("Badge");
        float center = (canvasRect.sizeDelta.x - videoCard.rect.width) * 0.5f - videoCard.anchoredPosition.x;
        videoCard.anchoredPosition += new Vector2(center, 0f);
        videoBadge.anchoredPosition += new Vector2(center, 0f);
        UnityEngine.UI.Button videoContinue = null;
        foreach (UnityEngine.UI.Button button in videoPanel.GetComponentsInChildren<UnityEngine.UI.Button>(true))
            if (button.name == "PauseButton" || button.name == "ReplayButton")
                button.gameObject.SetActive(false);
            else if (button.name == "ContinueButton")
                videoContinue = button;
        videoContinue.GetComponentInChildren<TMP_Text>(true).text = "Continuar";
        TMP_Text videoHint = Object.Instantiate(summaryHint.gameObject, videoCard, false).GetComponent<TMP_Text>();
        videoHint.name = "Hint"; // centrada bajo la tarjeta del vídeo
        RectTransform videoHintRect = videoHint.rectTransform;
        videoHintRect.anchorMin = videoHintRect.anchorMax = new Vector2(0.5f, 0f);
        videoHintRect.pivot = new Vector2(0.5f, 1f);
        videoHintRect.anchoredPosition = new Vector2(0f, -HintGap);
        var player = root.AddComponent<UnityEngine.Video.VideoPlayer>();
        player.playOnAwake = false;
        player.isLooping = false;
        player.renderMode = UnityEngine.Video.VideoRenderMode.RenderTexture;
        player.timeUpdateMode = UnityEngine.Video.VideoTimeUpdateMode.UnscaledGameTime; // la escena está congelada
        player.waitForFirstFrame = false;

        GameObject chip = Object.Instantiate(module02.transform.Find("Familiarization/CompletionChip").gameObject, canvasRect, false);
        chip.name = "Confirmation";
        var chipText = chip.transform.Find("Text").GetComponent<TMP_Text>();
        chipText.textWrappingMode = TextWrappingModes.Normal; // «Bien: …» es una frase: dos líneas, no una tira
        chipText.gameObject.AddComponent<UnityEngine.UI.LayoutElement>().preferredWidth = ChipTextWidth;
        SetLayer(canvasRect, head.gameObject.layer);

        var overlay = root.AddComponent<FreezeOverlay>();
        M02InputSpikeBuild.Set(overlay, "_veil", veilRenderer);
        M02InputSpikeBuild.Set(overlay, "_vehicleBehaviour", vehicle);
        M02InputSpikeBuild.Set(overlay, "_confirmation", chip);
        M02InputSpikeBuild.Set(overlay, "_confirmationText", chipText);
        M02InputSpikeBuild.Set(overlay, "_summary", summary);
        M02InputSpikeBuild.Set(overlay, "_summaryView", summary.GetComponent<RideSafe.UI.ComparisonView>());
        M02InputSpikeBuild.Set(overlay, "_summaryButton", summaryButton);
        M02InputSpikeBuild.Set(overlay, "_summaryButtonLabel", summaryButton.GetComponentInChildren<TMP_Text>(true));
        M02InputSpikeBuild.Set(overlay, "_summaryHint", summaryHint);
        M02InputSpikeBuild.Set(overlay, "_endAward", end.Root.transform.Find("EndCard/Award").gameObject);
        M02InputSpikeBuild.Set(overlay, "_videoPanel", videoPanel);
        M02InputSpikeBuild.Set(overlay, "_videoView", videoView);
        M02InputSpikeBuild.Set(overlay, "_videoTag", viewData.FindProperty("_badge").objectReferenceValue);
        M02InputSpikeBuild.Set(overlay, "_videoCaption", viewData.FindProperty("_caption").objectReferenceValue);
        M02InputSpikeBuild.Set(overlay, "_videoHint", videoHint);
        M02InputSpikeBuild.Set(overlay, "_videoPlayer", player);
        // La locución de las tarjetas (M02VoiceBatch): una fuente 2D que también suena con la escena congelada.
        var voice = root.AddComponent<AudioSource>();
        voice.playOnAwake = false;
        voice.spatialBlend = 0f;
        M02InputSpikeBuild.Set(overlay, "_voice", voice);
        var data = new SerializedObject(overlay);
        SerializedProperty voices = data.FindProperty("_voices");
        voices.arraySize = M02VoiceBatch.Lines.Length;
        for (int i = 0; i < M02VoiceBatch.Lines.Length; i++)
        {
            string name = M02VoiceBatch.Lines[i].Name;
            SerializedProperty item = voices.GetArrayElementAtIndex(i);
            item.FindPropertyRelative("Name").stringValue = name;
            item.FindPropertyRelative("Spanish").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(M02VoiceBatch.Folder + "/Español/" + name + ".mp3");
            item.FindPropertyRelative("English").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(M02VoiceBatch.Folder + "/English/" + name + ".mp3");
        }
        WriteCard(data.FindProperty("_feedback"), feedback);
        WriteCard(data.FindProperty("_accident"), accident);
        WriteCard(data.FindProperty("_end"), end);
        data.ApplyModifiedPropertiesWithoutUndo();
        return overlay;
    }

    /// <summary>
    /// Copia el panel de logro/reintento del M1 (<c>Achievement</c>: punto coral + etiqueta del módulo, marca,
    /// título, texto y botón coral) sin la insignia ni el subtítulo. Debajo del botón, con el estilo del texto,
    /// la indicación de los frenos: en el visor las manos no sueltan el manubrio. La explicación del M2 es más
    /// larga que la del M1, así que su caja crece hacia abajo; el accidente no lleva texto y la caja se acorta.
    /// </summary>
    private static FreezeOverlay.Card CopyCard(GameObject module01, RectTransform canvas, string name, float? bodyGrow, bool keepAward = false)
    {
        bool withBody = bodyGrow.HasValue;
        GameObject panel = Object.Instantiate(module01.transform.Find("Achievement").gameObject, canvas, false);
        panel.name = name;
        panel.SetActive(false);
        Object.DestroyImmediate(panel.transform.Find("Subtitle").gameObject);
        var box = (RectTransform)panel.transform.Find("AchievementPanel");
        box.name = name + "Card";
        if (!keepAward)
            Object.DestroyImmediate(box.Find("Award").gameObject);

        var body = box.Find("Body").GetComponent<TMP_Text>();
        var button = (RectTransform)box.Find("ContinueButton");
        float grow = withBody ? bodyGrow.Value : -button.rect.height; // sin texto, el botón sube a donde estaba el texto
        if (withBody)
            body.rectTransform.sizeDelta += new Vector2(0f, grow);
        else
            body.gameObject.SetActive(false);
        button.anchoredPosition -= new Vector2(0f, grow);

        TMP_Text hint = Object.Instantiate(body.gameObject, box, false).GetComponent<TMP_Text>();
        hint.name = "Hint";
        hint.gameObject.SetActive(true);
        hint.fontSize = HintFontSize;
        hint.alignment = TextAlignmentOptions.Top;
        hint.color = new Color(body.color.r, body.color.g, body.color.b, 0.75f);
        RectTransform hintRect = hint.rectTransform;
        hintRect.anchorMin = hintRect.anchorMax = hintRect.pivot = new Vector2(0.5f, 1f);
        hintRect.sizeDelta = new Vector2(body.rectTransform.sizeDelta.x, HintHeight);
        hintRect.anchoredPosition = new Vector2(0f, button.anchoredPosition.y - button.rect.height - HintGap);

        box.sizeDelta += new Vector2(0f, grow + HintHeight + HintGap);
        box.anchoredPosition = new Vector2(box.anchoredPosition.x, -(canvas.sizeDelta.y - box.sizeDelta.y) * 0.5f); // centrada en la vista

        return new FreezeOverlay.Card
        {
            Root = panel,
            Tag = box.Find("ModuleTag").GetComponent<TMP_Text>(),
            Title = box.Find("Title").GetComponent<TMP_Text>(),
            Body = body,
            Hint = hint,
            ButtonLabel = button.Find("Label").GetComponent<TMP_Text>(),
            Button = button.GetComponent<UnityEngine.UI.Button>()
        };
    }

    private static void WriteCard(SerializedProperty property, FreezeOverlay.Card card)
    {
        property.FindPropertyRelative("Root").objectReferenceValue = card.Root;
        property.FindPropertyRelative("Tag").objectReferenceValue = card.Tag;
        property.FindPropertyRelative("Title").objectReferenceValue = card.Title;
        property.FindPropertyRelative("Body").objectReferenceValue = card.Body;
        property.FindPropertyRelative("Hint").objectReferenceValue = card.Hint;
        property.FindPropertyRelative("ButtonLabel").objectReferenceValue = card.ButtonLabel;
        property.FindPropertyRelative("Button").objectReferenceValue = card.Button;
    }

    private static void SetLayer(Transform root, int layer)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            t.gameObject.layer = layer;
    }

    public static EncounterDirector Add(Spec spec, MonoBehaviour vehicle, FreezeOverlay overlay, Transform checkpoint)
    {
        var actor = new GameObject(spec.Id + "_Actor").AddComponent<ScriptedActor>();
        var actorData = new SerializedObject(actor);
        actorData.FindProperty("_halfLength").floatValue = spec.HalfLength;
        actorData.FindProperty("_radius").floatValue = spec.ActorRadius;
        actorData.ApplyModifiedPropertiesWithoutUndo();

        var director = new GameObject(spec.Id + "_Director").AddComponent<EncounterDirector>();
        M02InputSpikeBuild.Set(director, "_vehicleBehaviour", vehicle);
        M02InputSpikeBuild.Set(director, "_presenterBehaviour", overlay);
        M02InputSpikeBuild.Set(director, "_actor", actor);
        M02InputSpikeBuild.Set(director, "_actorModel", AssetDatabase.LoadAssetAtPath<GameObject>(TrafficFolder + spec.Model + ".prefab"));
        M02InputSpikeBuild.Set(director, "_checkpoint", checkpoint);
        if (spec.Feedback != null) // la evaluación no explica: solo dice que hubo un accidente
            M02InputSpikeBuild.Set(director, "_feedback", spec.Feedback);
        var data = new SerializedObject(director);
        data.FindProperty("_waitMark").stringValue = spec.Wait;
        data.FindProperty("_conflictMark").stringValue = spec.Conflict;
        data.FindProperty("_actorMark").stringValue = spec.Actor;
        data.FindProperty("_mode").enumValueIndex = (int)spec.Mode;
        data.FindProperty("_actorSpeed").floatValue = spec.Speed;
        data.FindProperty("_actorSpeedRange").vector2Value = spec.SpeedRange;
        data.FindProperty("_cornerOffset").vector3Value = spec.Corner;
        data.FindProperty("_exitOffset").vector3Value = spec.Exit;
        data.FindProperty("_turnRadius").floatValue = spec.TurnRadius;
        data.FindProperty("_armDistance").floatValue = spec.ArmDistance;
        data.FindProperty("_minGoDistance").floatValue = spec.MinGoDistance;
        data.FindProperty("_goFromConflict").boolValue = spec.GoFromConflict;
        data.FindProperty("_cueLead").floatValue = spec.CueLead;
        data.FindProperty("_commitDistance").floatValue = spec.CommitDistance;
        data.FindProperty("_clearDistance").floatValue = spec.ClearDistance;
        data.FindProperty("_startOffset").floatValue = spec.StartOffset;
        data.FindProperty("_freezePastConflictOnly").boolValue = spec.FreezePastConflictOnly;
        data.FindProperty("_contactOnly").boolValue = spec.ContactOnly;
        data.FindProperty("_startsLocked").boolValue = spec.StartsLocked;
        data.FindProperty("_freezeLineOffset").floatValue = spec.FreezeLineOffset;
        data.FindProperty("_voice").stringValue = spec.Voice ?? string.Empty;
        if (!string.IsNullOrEmpty(spec.Video))
            data.FindProperty("_video").objectReferenceValue = AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>(spec.Video);
        if (!string.IsNullOrEmpty(spec.Companion))
        {
            data.FindProperty("_companionModel").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(TrafficFolder + spec.Companion + ".prefab");
            data.FindProperty("_companionScale").floatValue = spec.CompanionScale;
        }
        data.ApplyModifiedPropertiesWithoutUndo();
        if (spec.StopLines != null)
            SetStopLines(director, spec.StopLines);
        return director;
    }

    private static void SetStopLines(EncounterDirector director, EncounterDirector.StopLine[] lines)
    {
        var data = new SerializedObject(director);
        SerializedProperty array = data.FindProperty("_stopLines");
        array.arraySize = lines.Length;
        for (int i = 0; i < lines.Length; i++)
        {
            SerializedProperty line = array.GetArrayElementAtIndex(i);
            line.FindPropertyRelative("Mark").stringValue = lines[i].Mark;
            line.FindPropertyRelative("Feedback").objectReferenceValue = lines[i].Feedback;
        }
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    public static EncounterFeedbackSO Feedback(string name, string key, string did, string wellDone = "")
    {
        if (!AssetDatabase.IsValidFolder(DataFolder))
            AssetDatabase.CreateFolder("Assets/_Project/Module02/Data", "Encounters");
        string path = DataFolder + "/" + name + ".asset";
        var feedback = AssetDatabase.LoadAssetAtPath<EncounterFeedbackSO>(path);
        if (feedback == null)
        {
            feedback = ScriptableObject.CreateInstance<EncounterFeedbackSO>();
            AssetDatabase.CreateAsset(feedback, path);
        }
        feedback.Key = key;
        feedback.WhatYouDid = did;
        feedback.WellDone = wellDone;
        EditorUtility.SetDirty(feedback);
        AssetDatabase.SaveAssets();
        return feedback;
    }
}
