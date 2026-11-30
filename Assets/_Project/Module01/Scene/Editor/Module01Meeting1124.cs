using System.IO;
using RideSafe.Module01;
using RideSafe.Module01.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Los efectos de Daniel (2026-11-24): el chulito con RightExam_SFX al elegir un EPP y la X con
/// WrongExam_SFX al reprobar. Pasos sueltos e idempotentes, para -executeMethod.
/// </summary>
public static class Module01Meeting1124
{
    private const string Dir = "Assets/_Project/Module01/Art/Feedback/";
    private const string CheckPrefab = Dir + "CompleteFX.prefab";
    private const string CrossPrefab = Dir + "CrossFX.prefab";

    /// <summary>-executeMethod Module01Meeting1124.Apply</summary>
    public static void Apply()
    {
        ImportFeedbackFx();
        WireExamFeedback();
        Photo();
    }

    /// <summary>
    /// Los PNG como sprite (la animación de las partículas los pide así), las partículas escalando
    /// con el padre para poder encogerlas, y la variante con la X y el sonido de error.
    /// </summary>
    public static void ImportFeedbackFx()
    {
        foreach (string png in new[] { "check.png", "Cross.png", "Star.png" })
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(Dir + png);
            if (importer.textureType == TextureImporterType.Sprite && importer.spriteImportMode == SpriteImportMode.Single)
                continue;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        GameObject check = PrefabUtility.LoadPrefabContents(CheckPrefab);
        foreach (ParticleSystem ps in check.GetComponentsInChildren<ParticleSystem>(true))
        {
            var main = ps.main;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        }
        // 2D y al 100 %: es aviso de interfaz, no un sonido del garaje.
        foreach (AudioSource source in check.GetComponentsInChildren<AudioSource>(true))
            source.spatialBlend = 0f;
        PrefabUtility.SaveAsPrefabAsset(check, CheckPrefab);
        PrefabUtility.UnloadPrefabContents(check);

        if (!File.Exists(CrossPrefab))
            AssetDatabase.CopyAsset(CheckPrefab, CrossPrefab);
        GameObject cross = PrefabUtility.LoadPrefabContents(CrossPrefab);
        Sprite x = AssetDatabase.LoadAssetAtPath<Sprite>(Dir + "Cross.png");
        Sprite tick = AssetDatabase.LoadAssetAtPath<Sprite>(Dir + "check.png");
        int swapped = 0;
        foreach (ParticleSystem ps in cross.GetComponentsInChildren<ParticleSystem>(true))
        {
            var sheet = ps.textureSheetAnimation;
            for (int i = 0; i < sheet.spriteCount; i++)
                if (sheet.GetSprite(i) == tick) { sheet.SetSprite(i, x); swapped++; }
        }
        if (swapped == 0)
            throw new System.InvalidOperationException("CompleteFX no usa check.png: no hay chulito que cambiar por la X");
        foreach (AudioSource source in cross.GetComponentsInChildren<AudioSource>(true))
            source.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Dir + "WrongExam_SFX.mp3");
        cross.name = "CrossFX";
        PrefabUtility.SaveAsPrefabAsset(cross, CrossPrefab);
        PrefabUtility.UnloadPrefabContents(cross);
        Debug.Log("[M1-1124] efectos importados; X en " + swapped + " sistema(s)");
    }

    /// <summary>ExamFeedback junto a Module01Experience, con las mismas referencias que ella.</summary>
    public static void WireExamFeedback()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        Module01Experience experience = Object.FindAnyObjectByType<Module01Experience>(FindObjectsInactive.Include);
        var from = new SerializedObject(experience);
        ExamFeedback feedback = experience.GetComponent<ExamFeedback>() ?? experience.gameObject.AddComponent<ExamFeedback>();
        var to = new SerializedObject(feedback);
        to.FindProperty("_experience").objectReferenceValue = experience;
        foreach (string field in new[] { "_runner", "_inspector", "_camera" })
            to.FindProperty(field).objectReferenceValue = from.FindProperty(field).objectReferenceValue
                ?? throw new System.InvalidOperationException("Module01Experience sin " + field);
        to.FindProperty("_check").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(CheckPrefab);
        to.FindProperty("_cross").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(CrossPrefab);
        to.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(experience.gameObject.scene);
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[M1-1124] ExamFeedback en " + experience.name);
    }

    /// <summary>
    /// -executeMethod Module01Meeting1124.Photo: el chulito y la X a medio efecto, desde la parada
    /// de la mesa de herramientas, a la escala y distancia que usa ExamFeedback. En RIDESAFE_OUT.
    /// </summary>
    public static void Photo()
    {
        EditorSceneManager.OpenScene(Module01ClientListCleanup.ScenePath, OpenSceneMode.Single);
        string dir = System.Environment.GetEnvironmentVariable("RIDESAFE_OUT") ?? "Docs/verification";
        Directory.CreateDirectory(dir);
        Transform anchor = GameObject.Find("anchor_table_tools").transform;
        foreach ((string prefab, float scale, string file) in new[]
                 { (CheckPrefab, .3f, "fx-chulito.png"), (CrossPrefab, .5f, "fx-x.png") })
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefab));
            go.transform.SetPositionAndRotation(anchor.position + anchor.forward * 1.2f, anchor.rotation);
            go.transform.localScale = Vector3.one * scale;
            foreach (ParticleSystem ps in go.GetComponentsInChildren<ParticleSystem>())
                ps.Simulate(.5f, false, true);
            Shoot(anchor.position, anchor.rotation, Path.Combine(dir, file));
            Object.DestroyImmediate(go);
        }
    }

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
}
