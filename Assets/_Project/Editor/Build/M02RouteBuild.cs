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
/// con los cinco eventos del M2 en dos recorridos (Esteban, 15-12): práctica P1, P2, P3 y, tras un salto, evaluación
/// T1, T2. En el código, T1–T3 son las prácticas y E1–E2 las evaluaciones.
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
    public const string P1ActorMark = "P1_Actor_TraficoPorIzquierda";
    public const string T2WaitMark = "P2_Espera_AntesDeLaT";
    public const string T2ConflictMark = "P2_Conflicto_GiroIzquierda_T";
    public const string E2WaitMark = "T2_Espera_AntesDeLaCebra";
    public const string E2ConflictMark = "T2_Conflicto_CebraParque";
    public const string T3JumpMark = "Salto_4_AntesZonaEscolar";
    public const string E1JumpMark = "Salto_2_AntesDeT1";
    /// <summary>Metros antes de la espera donde se reaparece si el evento no tiene salto propio.</summary>
    public const float CheckpointBack = 60f;
    /// <summary>Vídeos de cómo se hace (M2_P1…P3) y de la evaluación (M2_Evaluacion), cuando lleguen: con el nombre, se conectan solos.</summary>
    public const string VideoFolder = "Assets/_Project/Module02/Art/Videos/";
    /// <summary>Imagen provisional de las insignias: la roseta del M1.</summary>
    public const string BadgePlaceholder = "Assets/_Project/UI/Icons/Award_Rosette.png";
    /// <summary>
    /// Las insignias de Cindy (PNG importado como Sprite, a color y llena): con el nombre, se conectan solas al regenerar.
    /// Su versión en gris va al lado con «_Gris» (16-12); <see cref="BadgeFill"/> pone la de color encima por mitades.
    /// </summary>
    public const string BadgeFolder = "Assets/_Project/Module02/Art/Badges/";

    public static void CreateScene()
    {
        Dictionary<string, Vector3> marks = ReadMarksOnGround(StartMark, SidewalkMark, ObservationMark, P1ActorMark, T2WaitMark,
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
        AddEncounters(vehicle, overlay, start, t2Start, t3Start, e1Start, e2Start, P1Car(marks));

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
    /// Los cinco eventos en dos recorridos (Esteban, 15-12; Charlie, 18-12): la práctica P1 → P2 → P3 de corrido,
    /// con toda la retroalimentación, y la evaluación tras el único salto (2), T1 → T2, solo con «Has chocado». Esquina y salida
    /// de cada actor en el marco de su marca de conflicto: en el tramo A coincide con el mundo; en el B (girado 90°)
    /// la x local apunta a −z y la z local a +x. En el código, T1–T3 son P1–P3 del documento y E1–E2 son T1–T2.
    /// </summary>
    /// <summary>
    /// El auto de P1, sacado de las marcas para valer en cualquier casa de Daniel (el 16-12 la movió de (13; 30) a
    /// (64; −215) y la salida pasó de −x a +z): la esquina, frente al punto de observación en el carril de la marca del
    /// auto; la salida, 48 m más en el sentido en que viene (antes de la curva del óvalo, que ahora sigue el alumno). Y la distancia a la que sale: el alumno ya en el andén o
    /// asomado, medida desde el punto de observación (el garaje queda más lejos).
    /// shortcut: la marca de observación tiene giro 0 (su marco es el del mundo); si Daniel la gira, rotar corner y exit.
    /// </summary>
    private static (Vector3 corner, Vector3 exit, float go) P1Car(Dictionary<string, Vector3> marks)
    {
        Vector3 observation = marks[ObservationMark];
        Vector3 forward = Flat(observation - marks[StartMark]).normalized;
        Vector3 corner = forward * Vector3.Dot(Flat(marks[P1ActorMark] - observation), forward);
        Vector3 travel = Flat(observation + corner - marks[P1ActorMark]).normalized;
        float go = Vector3.Distance(Flat(marks[SidewalkMark]), Flat(observation)) + 0.7f;
        if (go >= Vector3.Distance(Flat(marks[StartMark]), Flat(observation)))
            throw new System.InvalidOperationException("[M02Route] P1: el garaje queda tan cerca que el auto saldría al empezar");
        return (corner, travel * 48f, go);
    }

    private static void AddEncounters(MonoBehaviour vehicle, FreezeOverlay overlay, Transform garage, Transform t2Start,
        Transform t3Start, Transform e1Start, Transform e2Start, (Vector3 corner, Vector3 exit, float go) p1Car)
    {
        // P1: auto por el carril más cercano, viniendo por la izquierda de quien sale del garaje. Dos esperas (GDD §7.2 y
        // revisión del 14-12): parar antes del andén y, desde el punto de observación, esperar el hueco. El auto sale
        // cuando el alumno llega a la acera y arranca a ~28 m del cruce.
        M02EncountersBuild.Spec t1 = M02EncountersBuild.Car("T1", RunMode.Training, SidewalkMark, ObservationMark,
            P1ActorMark, p1Car.corner, p1Car.exit, 0.1f, 9f, new Vector2(7f, 13f), "PF_Car_Vesta");
        t1.MinGoDistance = p1Car.go;
        t1.GoFromConflict = true;
        t1.StartOffset = 17f;
        t1.Voice = "T1";
        t1.Video = VideoFolder + "M2_P1.mp4";
        t1.FreezePastConflictOnly = true;
        // El punto de observación de Daniel está sobre el andén; el asfalto empieza 1 m después (x≈4,3, foto cenital):
        // el auto solo congela con la bici ya en la calle, no en el cemento (Charlie, 09-12).
        t1.FreezeLineOffset = 1f;
        // Solo está mal si el auto lo choca de verdad o si no para antes del andén (Charlie, 18-12).
        t1.ContactOnly = true;
        t1.Feedback = M02EncountersBuild.Feedback("FB_T1_EnteredWithTraffic", "M2/T1/EnteredWithTraffic",
            "Saliste a la calle sin esperar a que pasara el auto que venía por la izquierda.",
            "Bien: paraste antes del andén, te asomaste y esperaste a que pasara el auto antes de salir.");
        t1.StopLines = new[]
        {
            new EncounterDirector.StopLine
            {
                Mark = SidewalkMark,
                Feedback = M02EncountersBuild.Feedback("FB_T1_DidNotStopBeforeSidewalk", "M2/T1/DidNotStopBeforeSidewalk",
                    "Cruzaste el andén sin detenerte.")
            }
        };

        // P2: auto de frente que gira a la izquierda en la T sin semáforo y cruza el ciclocarril.
        M02EncountersBuild.Spec t2 = M02EncountersBuild.Car("T2", RunMode.Training, T2WaitMark, T2ConflictMark,
            "P2_Actor_AutoDeFrente", new Vector3(-6.4f, 0f, 0f), new Vector3(30f, 0f, 0f), 6f, 7f, new Vector2(4f, 12f), "PF_Car_Red");
        t2.Voice = "T2";
        t2.Video = VideoFolder + "M2_P2.mp4";
        t2.Feedback = M02EncountersBuild.Feedback("FB_T2_EnteredTurningPath", "M2/T2/EnteredTurningPath",
            "Seguiste hacia el cruce mientras el auto de frente empezaba a girar hacia tu carril.",
            "Bien: viste que el auto iba a girar y esperaste antes de su trayectoria hasta que pasó la parte trasera.");

        // P3: adulto y menor tras el seto que cruzan el paso escolar elevado (GDD §7.2). shortcut: el menor es un peatón
        // a escala hasta que Daniel tenga el modelo de niño; cambiar Companion y CompanionScale.
        M02EncountersBuild.Spec t3 = M02EncountersBuild.Walker("T3", RunMode.Training, "P3_Espera_AntesDeLaMeseta",
            "P3_Conflicto_CruceEscolarElevado", "P3_Actor_AdultoYMenorTrasSeto", new Vector3(9.25f, 0f, 0f),
            new Vector3(-24f, 0f, 0f), "PF_Person_Ch07");
        t3.Companion = "PF_Person_Ch08";
        t3.CompanionScale = 0.62f;
        t3.Voice = "T3";
        t3.Video = VideoFolder + "M2_P3.mp4";
        t3.Feedback = M02EncountersBuild.Feedback("FB_T3_DidNotYield", "M2/T3/DidNotYieldToPedestrians",
            "Seguiste hacia el cruce escolar cuando una persona ya iba a cruzar.",
            "Bien: bajaste la velocidad y te detuviste antes de la cebra para que la persona cruzara tranquila.");

        // Evaluación T1: compacto tras el muro que sale del comercio, cruza el ciclocarril y gira a su derecha.
        M02EncountersBuild.Spec e1 = M02EncountersBuild.Car("E1", RunMode.Evaluation, "T1_Espera_AntesDelAcceso",
            "T1_Conflicto_SalidaComercial", "T1_Actor_AutoTrasElMuro", new Vector3(-3f, 0f, -1.8f), new Vector3(0f, 0f, 40f),
            4f, 4.5f, new Vector2(3f, 7f), "PF_Car_Fiat147");
        e1.StartsLocked = true; // la práctica pasa por aquí: se abre con el salto a la evaluación

        // Evaluación T2: adulto tras el quiosco que cruza la cebra del parque.
        M02EncountersBuild.Spec e2 = M02EncountersBuild.Walker("E2", RunMode.Evaluation, E2WaitMark, E2ConflictMark,
            "T2_Actor_AdultoTrasQuiosco", new Vector3(9.75f, 0f, 0f), new Vector3(-24f, 0f, 0f), "PF_Person_Ch22");
        e2.StartsLocked = true;

        EncounterDirector p1 = M02EncountersBuild.Add(t1, vehicle, overlay, garage);
        EncounterDirector p2 = M02EncountersBuild.Add(t2, vehicle, overlay, t2Start);
        EncounterDirector p3 = M02EncountersBuild.Add(t3, vehicle, overlay, t3Start);
        EncounterDirector eval1 = M02EncountersBuild.Add(e1, vehicle, overlay, e1Start);
        EncounterDirector eval2 = M02EncountersBuild.Add(e2, vehicle, overlay, e2Start);
        EncounterDirector[] all = { p1, p2, p3, eval1, eval2 };

        // Un solo salto (Charlie, 18-12): la práctica se recorre entera de P1 a P3, rodeando el óvalo y subiendo por la
        // avenida (pasa por las calles de la evaluación, que sigue cerrada), y tras P3, solo el fundido al salto 2 (antes
        // de T1), que abre la evaluación. Sin aviso: el cliente pidió nada más el fundido.
        var jumps = new GameObject("RouteJumps").AddComponent<RouteJumps>();
        M02InputSpikeBuild.Set(jumps, "_vehicleBehaviour", vehicle);
        M02InputSpikeBuild.Set(jumps, "_presenter", overlay);
        var jumpData = new SerializedObject(jumps);
        SerializedProperty list = jumpData.FindProperty("_jumps");
        list.arraySize = 1;
        SerializedProperty toEvaluation = list.GetArrayElementAtIndex(0);
        SetJump(toEvaluation, p3, e1Start, null, null, null, null);
        SerializedProperty unlock = toEvaluation.FindPropertyRelative("Unlock");
        unlock.arraySize = 2;
        unlock.GetArrayElementAtIndex(0).objectReferenceValue = eval1;
        unlock.GetArrayElementAtIndex(1).objectReferenceValue = eval2;
        jumpData.ApplyModifiedPropertiesWithoutUndo();

        var arrows = new GameObject("RouteArrows").AddComponent<RouteArrows>();
        M02InputSpikeBuild.SetArray(arrows, "_events", all);

        AddModuleClose(vehicle, overlay, all, garage, jumps, new[] { eval1, eval2 }, new[]
        {
            ("Mirar antes de cruzar una salida", "M2_Insignia_MirarSalida", p1, eval1),
            ("Prever al auto que gira", "M2_Insignia_AutoQueGira", p2, eval1),
            ("Ceder al peatón", "M2_Insignia_CederPeaton", p3, eval2)
        });
    }

    private static void SetJump(SerializedProperty jump, EncounterDirector after, Transform to, string tag, string title,
        string body, string button)
    {
        jump.FindPropertyRelative("After").objectReferenceValue = after;
        jump.FindPropertyRelative("To").objectReferenceValue = to;
        jump.FindPropertyRelative("NoticeTag").stringValue = tag ?? string.Empty;
        jump.FindPropertyRelative("NoticeTitle").stringValue = title ?? string.Empty;
        jump.FindPropertyRelative("NoticeBody").stringValue = body ?? string.Empty;
        jump.FindPropertyRelative("NoticeButton").stringValue = button ?? string.Empty;
    }

    /// <summary>
    /// Cierre tras el último evento de la evaluación, como el M1 (Charlie, 15-12): insignias → vídeo de T1 y T2 →
    /// aprobó o no. Aprueba si T1 y T2 salen bien al primer intento (GDD §7.2). Tres insignias, cada una con una
    /// práctica y la evaluación parecida (Esteban, 15-12).
    /// </summary>
    private static void AddModuleClose(MonoBehaviour vehicle, FreezeOverlay overlay, EncounterDirector[] all, Transform restart,
        RouteJumps jumps, EncounterDirector[] evaluation,
        (string name, string image, EncounterDirector practice, EncounterDirector eval)[] badges)
    {
        var close = new GameObject("ModuleClose").AddComponent<ModuleClose>();
        M02InputSpikeBuild.Set(close, "_vehicleBehaviour", vehicle);
        M02InputSpikeBuild.Set(close, "_presenter", overlay);
        M02InputSpikeBuild.Set(close, "_last", evaluation[evaluation.Length - 1]);
        M02InputSpikeBuild.Set(close, "_restart", restart);
        M02InputSpikeBuild.Set(close, "_jumps", jumps);
        M02InputSpikeBuild.SetArray(close, "_all", all);
        M02InputSpikeBuild.SetArray(close, "_evaluation", evaluation);
        var data = new SerializedObject(close);
        var video = AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>(VideoFolder + "M2_Evaluacion.mp4");
        if (video != null)
            data.FindProperty("_evaluationVideo").objectReferenceValue = video;
        // Mientras no llegue la de Cindy (BadgeFolder + nombre + .png), la roseta del M1.
        var placeholder = AssetDatabase.LoadAssetAtPath<Sprite>(BadgePlaceholder);
        SerializedProperty list = data.FindProperty("_badges");
        list.arraySize = badges.Length;
        for (int i = 0; i < badges.Length; i++)
        {
            SerializedProperty item = list.GetArrayElementAtIndex(i);
            item.FindPropertyRelative("Name").stringValue = badges[i].name;
            item.FindPropertyRelative("Image").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<Sprite>(BadgeFolder + badges[i].image + ".png") ?? placeholder;
            item.FindPropertyRelative("Gray").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<Sprite>(BadgeFolder + badges[i].image + "_Gris.png");
            item.FindPropertyRelative("Practice").objectReferenceValue = badges[i].practice;
            item.FindPropertyRelative("Evaluation").objectReferenceValue = badges[i].eval;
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

    private static Transform AddPoint(string name, Vector3 position, Quaternion rotation)
    {
        Transform point = new GameObject(name).transform;
        point.SetPositionAndRotation(position, rotation);
        return point;
    }
}
