using System.Collections.Generic;
using Autohand;
using RideSafe.Module02;
using RideSafe.Module02.AutoHand;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Crea M02_Ruta: el montaje de M02_Core (equipo de VR, bici, cargador) sobre la ciudad del recorrido de Daniel,
/// con los eventos del M2. Las poses salen de las marcas de la ciudad al generar; nada se coloca a mano.
/// M02_Core sigue intacta con su ciudad y su tráfico. -executeMethod M02RouteBuild.CreateScene
/// </summary>
public static class M02RouteBuild
{
    public const string ScenePath = "Assets/_Project/Module02/Scenes/M02_Ruta.unity";
    public const string CityPath = M02CityProbe.CityPath;
    public const string StartMark = "P1_Inicio_SalidaGaraje";
    public const string SidewalkMark = "P1_Espera_AntesDeLaAcera";
    public const string ObservationMark = "P1_Espera_PuntoObservacion";
    public const string T2WaitMark = "P2_Espera_AntesDeLaT";
    public const string T2ConflictMark = "P2_Conflicto_GiroIzquierda_T";
    /// <summary>Metros antes de la espera de T2 donde se reaparece: antes de que el auto sea visible.</summary>
    public const float T2CheckpointBack = 60f;

    public static void CreateScene()
    {
        Dictionary<string, Vector3> marks = ReadMarksOnGround(StartMark, SidewalkMark, ObservationMark, T2WaitMark, T2ConflictMark);
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Vector3 garage = marks[StartMark];
        Vector3 sidewalk = marks[SidewalkMark];
        Vector3 observation = marks[ObservationMark];
        Vector3 wait = marks[T2WaitMark];
        Vector3 along = Vector3.ProjectOnPlane(marks[T2ConflictMark] - wait, Vector3.up).normalized;

        // La bici solo rueda sobre colliders de esta escena: un plano a la altura de la calzada (medida bajo
        // la espera de T2) y el acceso del garaje, que baja hasta ella pasando por el punto de observación.
        var ground = new GameObject("Ground").AddComponent<BoxCollider>();
        ground.size = new Vector3(4000f, 1f, 4000f);
        ground.transform.position = Vector3.up * (wait.y - 0.5f);
        Vector3 street = new Vector3(observation.x, wait.y, observation.z) + (observation - garage).normalized * 1.5f;
        BoxCollider driveway = M02CoreBuild.AddSlab("Driveway", garage - (sidewalk - garage).normalized * 3f, sidewalk);
        BoxCollider ramp = M02CoreBuild.AddSlab("DrivewayRamp", sidewalk, street);

        Transform start = AddPoint("Start_Garaje", garage, Quaternion.LookRotation(Vector3.ProjectOnPlane(sidewalk - garage, Vector3.up)));
        Transform checkpoint = AddPoint("Start_T2", wait - along * T2CheckpointBack, Quaternion.LookRotation(along));

        var rig = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(M02InputSpikeBuild.RigPath), scene);
        rig.SetActive(true);
        rig.transform.SetPositionAndRotation(start.position, start.rotation);

        RideBikeView bike = M02InputSpikeBuild.AddBike(start.position, start.rotation);
        HideSpeed(bike);
        TextMeshPro label = M02InputSpikeBuild.AddLabel("Instructions", bike.transform, new Vector3(0f, 1.45f, 1.8f));
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.fontSize = 1f;

        RideRigSpike spike = M02InputSpikeBuild.AddRideSpike(rig, label, bike, ground, driveway, ramp);
        M02CoreBuild.Configure(spike);
        M02CoreBuild.AddStartPoints(spike, new[] { start, checkpoint });
        var vehicle = spike.gameObject.AddComponent<RideRigVehicle>();

        var city = new GameObject("CityLoader").AddComponent<AdditiveSceneLoader>();
        var loader = new SerializedObject(city);
        loader.FindProperty("_scenePath").stringValue = CityPath;
        loader.ApplyModifiedPropertiesWithoutUndo();

        Camera head = rig.GetComponentInChildren<AutoHandPlayer>().headCamera;
        var overlay = M02EncountersBuild.AddOverlay(head, vehicle);
        M02EncountersBuild.AddTurningCar(vehicle, overlay, checkpoint);

        EditorSceneManager.SaveScene(scene, ScenePath);
    }

    /// <summary>Abre la ciudad un momento para leer dónde tocan el suelo las marcas pedidas.</summary>
    private static Dictionary<string, Vector3> ReadMarksOnGround(params string[] names)
    {
        Scene city = EditorSceneManager.OpenScene(CityPath, OpenSceneMode.Single);
        var found = new Dictionary<string, Vector3>();
        foreach (GameObject root in city.GetRootGameObjects())
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                if (System.Array.IndexOf(names, t.name) >= 0 && !found.ContainsKey(t.name))
                    found[t.name] = OnGround(t.position);
        foreach (string name in names)
            if (!found.ContainsKey(name))
                throw new System.InvalidOperationException("[M02Route] Falta la marca " + name + " en " + CityPath);
        return found;
    }

    private static Vector3 OnGround(Vector3 mark) =>
        Physics.Raycast(mark + Vector3.up * 5f, Vector3.down, out RaycastHit hit, 20f) ? hit.point : new Vector3(mark.x, 0f, mark.z);

    private static void HideSpeed(RideBikeView bike)
    {
        var label = (Component)new SerializedObject(bike).FindProperty("_speedLabel").objectReferenceValue;
        if (label != null)
            label.gameObject.SetActive(false); // El M2 no muestra velocímetro (narrativa §5.2).
    }

    private static Transform AddPoint(string name, Vector3 position, Quaternion rotation)
    {
        Transform point = new GameObject(name).transform;
        point.SetPositionAndRotation(position, rotation);
        return point;
    }
}
