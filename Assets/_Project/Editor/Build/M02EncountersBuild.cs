using RideSafe.Encounters;
using TMPro;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Monta los eventos del M2 en la escena que se está generando: el velo gris con su texto (presentador
/// provisional hasta la interfaz de Cindy) y cada evento con su actor. Nada se coloca a mano: los eventos
/// leen las marcas de Daniel por nombre al cargar la ciudad.
/// </summary>
public static class M02EncountersBuild
{
    private const string DataFolder = "Assets/_Project/Module02/Data/Encounters";
    private const string CarModelPath = "Assets/_Project/Module02/Prefabs/Traffic/PF_Car_Red.prefab";
    private const string FontPath = "Assets/_Project/UI/Fonts/Inter-SemiBold SDF.asset";
    private const float VeilDistance = 0.8f;
    private const float TextDistance = 0.7f;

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

    /// <summary>T2: el auto de frente gira a la izquierda en la T sin semáforo y cruza el ciclocarril.</summary>
    public static EncounterDirector AddTurningCar(MonoBehaviour vehicle, FreezeOverlay overlay, Transform checkpoint)
    {
        var car = new GameObject("T2_AutoQueGira").AddComponent<ScriptedCar>();
        var director = new GameObject("T2_Director").AddComponent<EncounterDirector>();
        M02InputSpikeBuild.Set(director, "_vehicleBehaviour", vehicle);
        M02InputSpikeBuild.Set(director, "_presenterBehaviour", overlay);
        M02InputSpikeBuild.Set(director, "_car", car);
        M02InputSpikeBuild.Set(director, "_carModel", AssetDatabase.LoadAssetAtPath<GameObject>(CarModelPath));
        M02InputSpikeBuild.Set(director, "_checkpoint", checkpoint);
        M02InputSpikeBuild.Set(director, "_feedback", Feedback("FB_T2_EnteredTurningPath", "M2/T2/EnteredTurningPath",
            "Seguiste hacia el cruce mientras el auto de frente empezaba a girar hacia tu carril.",
            "Al ver que sus ruedas giran y que frena, baja la velocidad y espera antes de su trayectoria hasta que pase la parte trasera.",
            "Que el auto tenga que cederte no significa que te haya visto: lo que cuenta es lo que hace."));
        return director;
    }

    private static EncounterFeedbackSO Feedback(string name, string key, string did, string todo, string why)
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
        EditorUtility.SetDirty(feedback);
        AssetDatabase.SaveAssets();
        return feedback;
    }
}
