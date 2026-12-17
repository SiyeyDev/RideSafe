using Autohand;
using RideSafe.Demo;
using RideSafe.Module02;
using RideSafe.Module02.AutoHand;
using RideSafe.Module02.Spike;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Crea M02_InputSpike y saca su APK aparte (-executeMethod M02InputSpikeBuild.Run).
/// No usa ni modifica EditorBuildSettings. El APK lleva un id propio solo durante el build, para
/// convivir en el visor con la app RideSafe.
/// </summary>
public static class M02InputSpikeBuild
{
    public const string ScenePath = "Assets/_Project/Module02/Scenes/M02_InputSpike.unity";
    public const string Output = "Builds/Quest/RideSafe_M02Spike.apk";
    private const string DataFolder = "Assets/_Project/Module02/Data";
    private const string IdentifierSuffix = ".m02spike";
    private const string BikePath = "Assets/_Project/Models/CITY/MODELADOS 3d/ebike.fbx";
    internal const string RigPath = "Assets/_Project/Player/PF_RideSafeXRPlayer.prefab";

    /// <summary>Genera la escena entera: los cambios se hacen aquí, no a mano en la escena.</summary>
    public static void CreateScene()
    {
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ScenePath));
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.localScale = new Vector3(40f, 1f, 40f);

        var rig = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(RigPath), scene);
        rig.SetActive(true);

        AddLandmarks();

        // Hijos del rig: los paneles acompañan al usuario mientras conduce.
        TextMeshPro label = AddLabel("ProbeLabel", rig.transform, new Vector3(0f, 1.9f, 2.5f));
        TextMeshPro rideLabel = AddLabel("RideLabel", rig.transform, new Vector3(0f, 0.9f, 2.5f));

        var probe = new GameObject("XrBaselineProbe").AddComponent<XrBaselineProbe>();
        probe.Bind(label);
        AddRideSpike(rig, rideLabel, AddBike(Vector3.zero, Quaternion.identity), floor.GetComponent<Collider>());

        EditorSceneManager.SaveScene(scene, ScenePath);
    }

    internal static TextMeshPro AddLabel(string name, Transform parent, Vector3 position)
    {
        var label = new GameObject(name).AddComponent<TextMeshPro>();
        label.transform.SetParent(parent, false);
        label.transform.localPosition = position;
        label.rectTransform.sizeDelta = new Vector2(2.4f, 0.9f);
        label.fontSize = 0.6f;
        label.color = Color.black;
        return label;
    }

    /// <summary>Postes sin collider para percibir avance y giro sobre el suelo liso.</summary>
    private static void AddLandmarks()
    {
        Transform parent = new GameObject("Landmarks").transform;
        for (int x = -10; x <= 10; x += 5)
            for (int z = -20; z <= 180; z += 5)
            {
                if (x == 0)
                    continue;
                GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.DestroyImmediate(post.GetComponent<Collider>());
                post.name = "Post";
                post.transform.SetParent(parent, false);
                post.transform.localPosition = new Vector3(x, 0.5f, z);
                post.transform.localScale = new Vector3(0.1f, 1f, 0.1f);
            }
    }

    internal static RideRigSpike AddRideSpike(GameObject rig, TMP_Text label, RideBikeView bike, params Collider[] ground)
    {
        var player = rig.GetComponentInChildren<AutoHandPlayer>();
        var host = new GameObject("RideSpike");
        var mounted = host.AddComponent<AutoHandRideInput>();
        var desktop = host.AddComponent<DesktopRideInput>();
        desktop.enabled = false;
        var mode = host.AddComponent<RidingModeSwitch>();
        var spike = host.AddComponent<RideRigSpike>();

        Set(mounted, "_map", LoadOrCreate<RideInputMapSO>("SO_RideInputMap"));
        Set(mounted, "_steering", LoadOrCreate<MountedSteeringConfigSO>("SO_MountedSteering"));
        Set(mounted, "_leftController", player.trackingContainer.Find("Controller (left)"));
        Set(mounted, "_rightController", player.trackingContainer.Find("Controller (right)"));
        Set(mode, "_player", player);
        Set(spike, "_mounted", mounted);
        Set(spike, "_desktop", desktop);
        Set(spike, "_mode", mode);
        Set(spike, "_player", player);
        Set(spike, "_bike", bike);
        SetArray(spike, "_ground", ground);
        Set(spike, "_leftController", player.trackingContainer.Find("Controller (left)"));
        Set(spike, "_rightController", player.trackingContainer.Find("Controller (right)"));
        SetArray(spike, "_modes", RideMode("SO_RideNormal"), RideMode("SO_RideComfort", comfort =>
        {
            comfort.DisplayName = "Confort";
            comfort.MaxSpeedKmh = 25f;
            comfort.Acceleration = 1f;
            comfort.TurnDegreesPerSecond = 30f;
            comfort.LateralAcceleration = 2f;
            comfort.SteeringSmoothing = 0.35f;
            comfort.Vignette = 0.9f;
        }));
        AddVignette(player.headCamera, spike);
        var keyboard = host.AddComponent<DesktopRideKeyboard>();
        Set(keyboard, "_input", desktop);
        Set(keyboard, "_ride", spike);
        Set(keyboard, "_head", player.headCamera.transform);
        var panel = host.AddComponent<RideSpikePanel>();
        Set(panel, "_spike", spike);
        Set(panel, "_label", label);
        return spike;
    }

    private static RideModeSO RideMode(string name, System.Action<RideModeSO> configure = null)
    {
        bool exists = System.IO.File.Exists(DataFolder + "/" + name + ".asset");
        var mode = LoadOrCreate<RideModeSO>(name);
        if (exists || configure == null)
            return mode; // Lo calibrado a mano en el asset no se pisa.
        configure(mode);
        EditorUtility.SetDirty(mode);
        AssetDatabase.SaveAssetIfDirty(mode);
        return mode;
    }

    private static void AddVignette(Camera head, RideRigSpike spike)
    {
        var vignette = new GameObject("RideVignette").AddComponent<RideVignette>();
        vignette.transform.SetParent(head.transform, false);
        vignette.transform.localPosition = Vector3.forward;
        var renderer = vignette.GetComponent<MeshRenderer>();
        // Usa el color de los vértices para difuminar el borde.
        renderer.sharedMaterial = LoadOrCreateMaterial("M_RideVignette", "Sprites/Default", Color.black);
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        Set(vignette, "_spike", spike);
    }

    /// <summary>E-bike del garaje con el frente en +Z. El modelo mira a -X y trae horquilla y ruedas separadas.</summary>
    internal static RideBikeView AddBike(Vector3 position, Quaternion rotation)
    {
        var bike = new GameObject("EBike").AddComponent<RideBikeView>();
        var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(BikePath));
        model.transform.SetParent(bike.transform, false);
        model.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
        Transform frame = model.transform.Find("marco");
        Transform fork = frame.Find("tenedor");
        // El guardabarros delantero viene pegado al cuadro: al girar, la rueda giraba y él se quedaba mirando al
        // frente, como una segunda rueda (Charlie, 09-12). Va con el tenedor.
        // Desde f9ba0230 (Daniel, 14-12) el modelo ya lo trae bajo el tenedor.
        Transform fender = frame.Find("guarda_barro");
        if (fender != null)
            fender.SetParent(fork, true);

        // La pantalla del modelo trae un «88» dibujado que taparía la velocidad real.
        var screen = fork.Find("pantalla").GetComponent<MeshRenderer>();
        screen.sharedMaterials = new[] { screen.sharedMaterials[0], DarkMaterial() };

        TextMeshPro speed = AddLabel("Speed", fork, Vector3.zero);
        speed.transform.position = new Vector3(0f, 1.075f, 0.255f);
        speed.transform.rotation = Quaternion.Euler(50f, 0f, 0f);
        speed.rectTransform.sizeDelta = new Vector2(0.1f, 0.05f);
        speed.alignment = TextAlignmentOptions.Center;
        speed.fontSize = 0.4f;
        speed.color = Color.white;

        Set(bike, "_fork", fork);
        Set(bike, "_leftGrip", AddGrip("LeftGrip", fork, -0.27f));
        Set(bike, "_rightGrip", AddGrip("RightGrip", fork, 0.27f));
        Set(bike, "_speedLabel", speed);
        SetArray(bike, "_wheels", fork.Find("caucho"), fork.Find("llanta_delantera"),
            frame.Find("rueda_tracera"), frame.Find("rueda_tracera1"));
        bike.transform.SetPositionAndRotation(position, rotation);
        return bike;
    }

    internal static Material DarkMaterial() =>
        LoadOrCreateMaterial("M_RideDark", "Universal Render Pipeline/Unlit", new Color(0.03f, 0.04f, 0.06f));

    /// <summary>Como asset, para que el shader entre en el APK.</summary>
    internal static Material LoadOrCreateMaterial(string name, string shader, Color color)
    {
        string path = DataFolder + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null)
            return material;
        material = new Material(Shader.Find(shader)) { color = color };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private static Transform AddGrip(string name, Transform fork, float x)
    {
        Transform grip = new GameObject(name).transform;
        grip.SetParent(fork, false);
        grip.SetPositionAndRotation(new Vector3(x, 1.08f, 0.29f), Quaternion.identity);
        return grip;
    }

    internal static void SetArray(Object target, string field, params Object[] values)
    {
        var serialized = new SerializedObject(target);
        SerializedProperty array = serialized.FindProperty(field);
        array.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
            array.GetArrayElementAtIndex(i).objectReferenceValue = values[i]
                ? values[i] : throw new System.InvalidOperationException("[M02InputSpike] Falta " + field + "[" + i + "]");
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static T LoadOrCreate<T>(string name) where T : ScriptableObject
    {
        string path = DataFolder + "/" + name + ".asset";
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset != null)
            return asset;
        System.IO.Directory.CreateDirectory(DataFolder);
        asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    internal static void Set(Object target, string field, Object value)
    {
        if (value == null)
            throw new System.InvalidOperationException("[M02InputSpike] Falta la referencia " + target.GetType().Name + "." + field);
        var serialized = new SerializedObject(target);
        serialized.FindProperty(field).objectReferenceValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    public static void Run() => BuildApk(new[] { ScenePath }, Output);

    internal static void BuildApk(string[] scenes, string output)
    {
        string original = PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android);
        bool succeeded = false;
        try
        {
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, original + IdentifierSuffix);
            succeeded = QuestBuild.Build(scenes, output);
        }
        finally
        {
            // El build puede haber guardado ProjectSettings con el id temporal: se guarda otra vez ya restaurado.
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, original);
            AssetDatabase.SaveAssets();
            Debug.Log("[M02InputSpike] applicationIdentifier restaurado: "
                      + PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android));
        }
        QuestBuild.ExitIfBatch(succeeded);
    }
}
