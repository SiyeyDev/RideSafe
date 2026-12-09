using System.IO;
using Autohand;
using RideSafe.Demo;
using RideSafe.Module02;
using RideSafe.Module02.AutoHand;
using RideSafe.Module02.Spike;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Crea M02_Core, la escena del Módulo 2 que carga CITY PARTE 1 encima, y saca su APK
/// (-executeMethod M02CoreBuild.Run). No modifica la escena de arte ni EditorBuildSettings.
/// </summary>
public static class M02CoreBuild
{
    public const string ScenePath = "Assets/_Project/Module02/Scenes/M02_Core.unity";
    public const string CityPath = "Assets/_Project/Scene/Prueba city/CITY PARTE 1.unity";
    public const string Output = "Builds/Quest/RideSafe_M02City.apk";
    private const string CityOcclusionPath = "Assets/_Project/Scene/Prueba city/CITY PARTE 1/OcclusionCullingData.asset";
    private const float RoadHeight = M02TrafficLayout.RoadHeight;
    private const float DrivewayHeight = 0.12f;
    private const float DrivewayX = 177f;
    private const float DrivewayWidth = 5f;

    /// <summary>Genera la escena entera: los cambios se hacen aquí, no a mano en la escena.</summary>
    public static void CreateScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Sostiene al jugador mientras carga la ciudad, al nivel de su carretera.
        var ground = new GameObject("Ground").AddComponent<BoxCollider>();
        ground.size = new Vector3(2000f, 1f, 2000f);
        ground.transform.position = Vector3.up * (RoadHeight - 0.5f);

        // La entrada de la casa no tiene collider en la escena de arte.
        var curb = new Vector3(DrivewayX, DrivewayHeight, -183.1f);
        BoxCollider driveway = AddSlab("Driveway", new Vector3(DrivewayX, DrivewayHeight, -189f), curb);
        BoxCollider ramp = AddSlab("DrivewayRamp", curb, new Vector3(DrivewayX, RoadHeight, -180.8f));

        // Todos miran en el sentido de las flechas verdes de la ruta.
        Transform[] points =
        {
            AddPoint("Start_Barrio", 176.5f, -187f, 0f, DrivewayHeight),
            AddPoint("Start_Avenida", 85f, -78.5f, 270f),
            AddPoint("Start_Ciclovia", -97f, -55f, 0f),
            AddPoint("Start_Colegio", -97f, 115f, 0f)
        };

        var rig = (GameObject)PrefabUtility.InstantiatePrefab(
            AssetDatabase.LoadAssetAtPath<GameObject>(M02InputSpikeBuild.RigPath), scene);
        rig.SetActive(true);
        rig.transform.SetPositionAndRotation(points[0].position, points[0].rotation);

        RideBikeView bike = M02InputSpikeBuild.AddBike(points[0].position, points[0].rotation);
        TextMeshPro label = M02InputSpikeBuild.AddLabel("Instructions", bike.transform, new Vector3(0f, 1.45f, 1.8f));
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.fontSize = 1f;
        GameObject background = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Object.DestroyImmediate(background.GetComponent<Collider>());
        background.GetComponent<MeshRenderer>().sharedMaterial = M02InputSpikeBuild.DarkMaterial();
        background.transform.SetParent(label.transform, false);
        background.transform.localPosition = new Vector3(0f, 0f, 0.02f);
        background.transform.localScale = new Vector3(2f, 0.75f, 1f);

        RideRigSpike spike = M02InputSpikeBuild.AddRideSpike(rig, label, bike, ground, driveway, ramp);
        Configure(spike);
        AddStartPoints(spike, points);

        var city = new GameObject("CityLoader").AddComponent<AdditiveSceneLoader>();
        M02TrafficBuild.Add(bike, rig.GetComponentInChildren<AutoHandPlayer>().headCamera, spike.GetComponent<RidingModeSwitch>(), city);
        var loader = new SerializedObject(city);
        loader.FindProperty("_scenePath").stringValue = CityPath;
        loader.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(scene, ScenePath);
        UseCityOcclusion();
    }

    public static void Run() => M02InputSpikeBuild.BuildApk(new[] { ScenePath, CityPath }, Output);

    /// <summary>
    /// Unity solo usa la oclusión de una escena aditiva si la primera escena apunta a los mismos datos.
    /// No hay API para asignarlos, así que se escriben en el archivo de M02_Core.
    /// </summary>
    private static void UseCityOcclusion()
    {
        const string Empty = "m_OcclusionCullingData: {fileID: 0}";
        string text = File.ReadAllText(ScenePath);
        if (!text.Contains(Empty))
            throw new System.InvalidOperationException("[M02Core] No se encontró " + Empty);
        File.WriteAllText(ScenePath, text.Replace(Empty, "m_OcclusionCullingData: {fileID: 36300000, guid: "
            + AssetDatabase.AssetPathToGUID(CityOcclusionPath) + ", type: 2}"));
        AssetDatabase.ImportAsset(ScenePath);
    }

    /// <summary>Suelo invisible cuya cara superior va de un punto a otro.</summary>
    internal static BoxCollider AddSlab(string name, Vector3 from, Vector3 to)
    {
        const float Thickness = 0.2f;
        var slab = new GameObject(name).AddComponent<BoxCollider>();
        slab.transform.SetPositionAndRotation((from + to) * 0.5f, Quaternion.LookRotation(to - from));
        slab.center = Vector3.down * (Thickness * 0.5f);
        slab.size = new Vector3(DrivewayWidth, Thickness, Vector3.Distance(from, to));
        return slab;
    }

    private static Transform AddPoint(string name, float x, float z, float yaw, float height = RoadHeight)
    {
        Transform point = new GameObject(name).transform;
        point.SetPositionAndRotation(new Vector3(x, height, z), Quaternion.Euler(0f, yaw, 0f));
        return point;
    }

    internal static void Configure(RideRigSpike spike)
    {
        var serialized = new SerializedObject(spike);
        serialized.FindProperty("_startOnBike").boolValue = true;
        serialized.ApplyModifiedPropertiesWithoutUndo();

        var panel = new SerializedObject(spike.GetComponent<RideSpikePanel>());
        panel.FindProperty("_instructionsOnly").boolValue = true;
        panel.ApplyModifiedPropertiesWithoutUndo();
    }

    internal static void AddStartPoints(RideRigSpike spike, Transform[] points)
    {
        var component = spike.gameObject.AddComponent<RideStartPoints>();
        M02InputSpikeBuild.Set(component, "_spike", spike);
        M02InputSpikeBuild.SetArray(component, "_points", points);
        M02InputSpikeBuild.Set(spike.GetComponent<DesktopRideKeyboard>(), "_points", component);
    }
}
