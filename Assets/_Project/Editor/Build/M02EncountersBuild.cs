using RideSafe.Encounters;
using TMPro;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Monta los eventos del M2 en la escena que se está generando: el velo gris con su texto (presentador
/// provisional hasta la interfaz de Cindy), la sesión de dos pasadas y cada evento con su actor. Nada se coloca
/// a mano: los eventos leen las marcas de Daniel por nombre al cargar la ciudad. Los números son valores
/// iniciales de prototipo (se calibran en el visor).
/// </summary>
public static class M02EncountersBuild
{
    private const string DataFolder = "Assets/_Project/Module02/Data/Encounters";
    private const string TrafficFolder = "Assets/_Project/Module02/Prefabs/Traffic/";
    private const string FontPath = "Assets/_Project/UI/Fonts/Inter-SemiBold SDF.asset";
    private const float VeilDistance = 0.8f;
    private const float TextDistance = 0.7f;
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
        public EncounterDirector.StopLine[] StopLines;
        public EncounterFeedbackSO Feedback;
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

        var text = new GameObject("Text").AddComponent<TextMeshPro>();
        text.transform.SetParent(root.transform, false);
        text.transform.localPosition = new Vector3(0f, 0f, TextDistance);
        text.rectTransform.sizeDelta = new Vector2(0.8f, 0.6f);
        text.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        text.fontSize = 0.3f;
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.color = Color.white;

        var overlay = root.AddComponent<FreezeOverlay>();
        M02InputSpikeBuild.Set(overlay, "_veil", veilRenderer);
        M02InputSpikeBuild.Set(overlay, "_text", text);
        M02InputSpikeBuild.Set(overlay, "_vehicleBehaviour", vehicle);
        return overlay;
    }

    public static RunSession AddSession(MonoBehaviour vehicle, Transform evaluationStart, params EncounterDirector[] training)
    {
        var session = new GameObject("RunSession").AddComponent<RunSession>();
        M02InputSpikeBuild.Set(session, "_vehicleBehaviour", vehicle);
        M02InputSpikeBuild.Set(session, "_evaluationStart", evaluationStart);
        M02InputSpikeBuild.SetArray(session, "_training", training);
        return session;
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
        data.FindProperty("_cueLead").floatValue = spec.CueLead;
        data.FindProperty("_commitDistance").floatValue = spec.CommitDistance;
        data.FindProperty("_clearDistance").floatValue = spec.ClearDistance;
        data.FindProperty("_startOffset").floatValue = spec.StartOffset;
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

    public static void Join(RunSession session, params EncounterDirector[] directors)
    {
        foreach (EncounterDirector director in directors)
            M02InputSpikeBuild.Set(director, "_session", session);
    }

    public static EncounterFeedbackSO Feedback(string name, string key, string did, string todo, string why, string wellDone = "")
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
        feedback.WhatToDo = todo;
        feedback.Why = why;
        feedback.WellDone = wellDone;
        EditorUtility.SetDirty(feedback);
        AssetDatabase.SaveAssets();
        return feedback;
    }
}
