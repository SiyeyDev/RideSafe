using System.Collections.Generic;
using Autohand;
using RideSafe.Encounters;
using RideSafe.Module02;
using RideSafe.Module02.AutoHand;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using RunMode = RideSafe.Encounters.RunMode;

/// <summary>
/// Crea M02_Ruta: el montaje de M02_Core (equipo de VR, bici, cargador) sobre la ciudad del recorrido de Daniel,
/// con los cinco eventos del M2 en una sola pasada, en el orden de la calle: T1, T2, E1, E2, T3 (Charlie, 09-12).
/// Las poses salen de las marcas de la ciudad al generar; nada se coloca a mano. M02_Core sigue intacta con su
/// ciudad y su tráfico. -executeMethod M02RouteBuild.CreateScene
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
    public const string E2WaitMark = "T2_Espera_AntesDeLaCebra";
    public const string E2ConflictMark = "T2_Conflicto_CebraParque";
    public const string T3JumpMark = "Salto_4_AntesZonaEscolar";
    public const string E1JumpMark = "Salto_2_AntesDeT1";
    /// <summary>Metros antes de la espera donde se reaparece si el evento no tiene salto propio.</summary>
    public const float CheckpointBack = 60f;

    public static void CreateScene()
    {
        Dictionary<string, Vector3> marks = ReadMarksOnGround(StartMark, SidewalkMark, ObservationMark, T2WaitMark,
            T2ConflictMark, E2WaitMark, E2ConflictMark, T3JumpMark, E1JumpMark);
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Vector3 garage = marks[StartMark];
        Vector3 sidewalk = marks[SidewalkMark];
        Vector3 observation = marks[ObservationMark];
        float road = marks[T2WaitMark].y;

        // La bici solo rueda sobre colliders de esta escena: un plano a la altura de la calzada y el acceso del
        // garaje, que baja hasta ella pasando por el punto de observación.
        var ground = new GameObject("Ground").AddComponent<BoxCollider>();
        ground.size = new Vector3(4000f, 1f, 4000f);
        ground.transform.position = Vector3.up * (road - 0.5f);
        Vector3 street = new Vector3(observation.x, road, observation.z) + (observation - garage).normalized * 1.5f;
        BoxCollider driveway = M02CoreBuild.AddSlab("Driveway", garage - (sidewalk - garage).normalized * 3f, sidewalk);
        BoxCollider ramp = M02CoreBuild.AddSlab("DrivewayRamp", sidewalk, street);

        Transform start = AddPoint("Start_Garaje", garage, Quaternion.LookRotation(Flat(sidewalk - garage)));
        Transform t2Start = Before("Start_T2", marks[T2WaitMark], marks[T2ConflictMark]);
        Transform t3Start = AddPoint("Start_T3", marks[T3JumpMark], Quaternion.Euler(0f, 90f, 0f));
        Transform e1Start = AddPoint("Start_E1", marks[E1JumpMark], Quaternion.identity);
        Transform e2Start = Before("Start_E2", marks[E2WaitMark], marks[E2ConflictMark]);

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
        M02CoreBuild.AddStartPoints(spike, new[] { start, t2Start, t3Start, e1Start, e2Start });
        var vehicle = spike.gameObject.AddComponent<RideRigVehicle>();

        var city = new GameObject("CityLoader").AddComponent<AdditiveSceneLoader>();
        var loader = new SerializedObject(city);
        loader.FindProperty("_scenePath").stringValue = CityPath;
        loader.ApplyModifiedPropertiesWithoutUndo();

        Camera head = rig.GetComponentInChildren<AutoHandPlayer>().headCamera;
        FreezeOverlay overlay = M02EncountersBuild.AddOverlay(head, vehicle);
        AddEncounters(vehicle, overlay, start, t2Start, t3Start, e1Start, e2Start);

        AddMusic();
        EditorSceneManager.SaveScene(scene, ScenePath);
    }

    /// <summary>
    /// La misma música de fondo del M1, con sus mismos ajustes (Module01Meeting1111.WireNarrationAndMusic): en bucle,
    /// muy suave, y baja con las voces (Charlie, 09-12: «que no se escuche tan vacío»).
    /// </summary>
    private static void AddMusic()
    {
        var music = new GameObject("BackgroundMusic");
        var source = music.AddComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = true;
        source.spatialBlend = 0f;
        source.volume = 0.08f;
        source.priority = 200;
        source.clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Module01Meeting1111.MusicClip);
        if (source.clip == null)
            throw new System.InvalidOperationException("[M02Route] Falta la música " + Module01Meeting1111.MusicClip);
        music.AddComponent<RideSafe.Module01.BackgroundMusic>();
    }

    /// <summary>
    /// Los cinco eventos. Esquina y salida de cada actor en el marco de su marca de conflicto: en el tramo A
    /// coincide con el mundo; en el B (girado 90°) la x local apunta a −z y la z local a +x.
    /// </summary>
    private static void AddEncounters(MonoBehaviour vehicle, FreezeOverlay overlay, Transform garage, Transform t2Start,
        Transform t3Start, Transform e1Start, Transform e2Start)
    {
        // T1: auto por el carril más cercano, viniendo por la izquierda de quien sale del garaje. El evento es la
        // salida a la calle (GDD P1, paso 2): se congela si entra sin hueco, no antes (Charlie, 09-12: la acera no
        // se juzga). El auto sale cuando el alumno llega a la acera y arranca a ~28 m del cruce.
        M02EncountersBuild.Spec t1 = M02EncountersBuild.Car("T1", RunMode.Training, SidewalkMark, ObservationMark,
            "P1_Actor_TraficoPorIzquierda", new Vector3(-3.3f, 0f, 0f), new Vector3(0f, 0f, 100f), 0.1f, 9f,
            new Vector2(7f, 13f), "PF_Car_Vesta");
        t1.MinGoDistance = 4f; // en la acera o en el punto de observación (3,4 m), no dentro del garaje (4,3 m)
        t1.StartOffset = 17f;
        t1.Feedback = M02EncountersBuild.Feedback("FB_T1_EnteredWithTraffic", "M2/T1/EnteredWithTraffic",
            "Saliste a la calle sin esperar a que pasara el auto que venía por la izquierda.",
            "Desde el punto de observación, mira a la izquierda y espera un hueco antes de girar a la derecha al carril más cercano.",
            "Desde el garaje la vista es incompleta: hasta que no ves la calle, no sabes quién viene.",
            "Bien: te asomaste y esperaste a que pasara el auto antes de salir a la calle.");

        // T2: auto de frente que gira a la izquierda en la T sin semáforo y cruza el ciclocarril.
        M02EncountersBuild.Spec t2 = M02EncountersBuild.Car("T2", RunMode.Training, T2WaitMark, T2ConflictMark,
            "P2_Actor_AutoDeFrente", new Vector3(-6.4f, 0f, 0f), new Vector3(30f, 0f, 0f), 6f, 7f, new Vector2(4f, 12f), "PF_Car_Red");
        t2.Feedback = M02EncountersBuild.Feedback("FB_T2_EnteredTurningPath", "M2/T2/EnteredTurningPath",
            "Seguiste hacia el cruce mientras el auto de frente empezaba a girar hacia tu carril.",
            "Al ver que sus ruedas giran y que frena, baja la velocidad y espera antes de su trayectoria hasta que pase la parte trasera.",
            "Que el auto tenga que cederte no significa que te haya visto: lo que cuenta es lo que hace.",
            "Bien: viste que el auto iba a girar y esperaste antes de su trayectoria hasta que pasó la parte trasera.");

        // T3: adulto tras el seto que cruza el paso escolar elevado. El menor llega con los NPC niños de Daniel.
        M02EncountersBuild.Spec t3 = M02EncountersBuild.Walker("T3", RunMode.Training, "P3_Espera_AntesDeLaMeseta",
            "P3_Conflicto_CruceEscolarElevado", "P3_Actor_AdultoYMenorTrasSeto", new Vector3(9.25f, 0f, 0f),
            new Vector3(-24f, 0f, 0f), "PF_Person_Ch07");
        t3.Feedback = M02EncountersBuild.Feedback("FB_T3_DidNotYield", "M2/T3/DidNotYieldToPedestrians",
            "Seguiste hacia el cruce escolar cuando una persona ya iba a cruzar: habría tenido que frenar o apartarse por ti.",
            "Baja la velocidad antes de la meseta, mira los dos accesos y detente antes de la cebra si alguien va a cruzar.",
            "El seto tapa a quien se acerca: lo poco que se ve, un movimiento o una cabeza, es la pista para frenar a tiempo.",
            "Bien: bajaste la velocidad y te detuviste antes de la cebra para que la persona cruzara tranquila.");

        // E1: compacto tras el muro que sale del comercio, cruza el ciclocarril y gira a su derecha.
        M02EncountersBuild.Spec e1 = M02EncountersBuild.Car("E1", RunMode.Evaluation, "T1_Espera_AntesDelAcceso",
            "T1_Conflicto_SalidaComercial", "T1_Actor_AutoTrasElMuro", new Vector3(-3f, 0f, -1.8f), new Vector3(0f, 0f, 40f),
            4f, 4.5f, new Vector2(3f, 7f), "PF_Car_Fiat147");

        // E2: adulto tras el quiosco que cruza la cebra del parque.
        M02EncountersBuild.Spec e2 = M02EncountersBuild.Walker("E2", RunMode.Evaluation, E2WaitMark, E2ConflictMark,
            "T2_Actor_AdultoTrasQuiosco", new Vector3(9.75f, 0f, 0f), new Vector3(-24f, 0f, 0f), "PF_Person_Ch22");

        // Una sola pasada: cada evento actúa cuando el alumno llega a él. Su modo decide si explica o solo avisa.
        EncounterDirector[] all =
        {
            M02EncountersBuild.Add(t1, vehicle, overlay, garage),
            M02EncountersBuild.Add(t2, vehicle, overlay, t2Start),
            M02EncountersBuild.Add(e1, vehicle, overlay, e1Start),
            M02EncountersBuild.Add(e2, vehicle, overlay, e2Start),
            M02EncountersBuild.Add(t3, vehicle, overlay, t3Start)
        };
        AddModuleClose(vehicle, overlay, all, garage, e1: all[2], e2: all[3], last: all[4]);
    }

    /// <summary>
    /// Cierre del módulo tras el último evento (T3): resumen de la evaluación por conducta crítica (narrativa v2.5
    /// §5.11: E1 demuestra M2-C1…C3 y E2 M2-C4; cuenta el primer intento) y, si no aprueba, repetir el módulo.
    /// </summary>
    private static void AddModuleClose(MonoBehaviour vehicle, FreezeOverlay overlay, EncounterDirector[] all, Transform restart,
        EncounterDirector e1, EncounterDirector e2, EncounterDirector last)
    {
        var close = new GameObject("ModuleClose").AddComponent<ModuleClose>();
        M02InputSpikeBuild.Set(close, "_vehicleBehaviour", vehicle);
        M02InputSpikeBuild.Set(close, "_presenter", overlay);
        M02InputSpikeBuild.Set(close, "_last", last);
        M02InputSpikeBuild.Set(close, "_restart", restart);
        M02InputSpikeBuild.SetArray(close, "_all", all);
        const string missedE1 = "en la salida comercial no esperaste a que el auto saliera del acceso";
        const string missedE2 = "en la cebra del parque no le cediste el paso al peatón";
        (string name, EncounterDirector source, string missed)[] criteria =
        {
            ("Margen para frenar · salida comercial", e1, missedE1),
            ("Ver lo que tapa el muro · salida comercial", e1, missedE1),
            ("Prever la trayectoria del auto · salida comercial", e1, missedE1),
            ("Ceder al peatón · cebra del parque", e2, missedE2)
        };
        var data = new SerializedObject(close);
        SerializedProperty list = data.FindProperty("_criteria");
        list.arraySize = criteria.Length;
        for (int i = 0; i < criteria.Length; i++)
        {
            SerializedProperty item = list.GetArrayElementAtIndex(i);
            item.FindPropertyRelative("Name").stringValue = criteria[i].name;
            item.FindPropertyRelative("Source").objectReferenceValue = criteria[i].source;
            item.FindPropertyRelative("Missed").stringValue = criteria[i].missed;
        }
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>Abre la ciudad un momento para leer dónde tocan el suelo las marcas pedidas.</summary>
    private static Dictionary<string, Vector3> ReadMarksOnGround(params string[] names)
    {
        Scene city = EditorSceneManager.OpenScene(CityPath, OpenSceneMode.Single);
        Physics.SyncTransforms();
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

    private static Vector3 Flat(Vector3 v) => Vector3.ProjectOnPlane(v, Vector3.up);

    /// <summary>Checkpoint a <see cref="CheckpointBack"/> m antes de la espera, mirando hacia el conflicto.</summary>
    private static Transform Before(string name, Vector3 wait, Vector3 conflict)
    {
        Vector3 along = Flat(conflict - wait).normalized;
        return AddPoint(name, wait - along * CheckpointBack, Quaternion.LookRotation(along));
    }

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
