using System.Collections.Generic;
using System.IO;
using System.Linq;
using CachacosInteractive.Traffic;
using CachacosInteractive.Traffic.Pedestrians;
using CachacosInteractive.Traffic.Vehicles;
using RideSafe.Module02;
using RideSafe.Module02.AutoHand;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering;
using Layout = M02TrafficLayout;

/// <summary>
/// Añade a M02_Core el tráfico de ambiente: carros, peatones y el semáforo. No evalúa al usuario; las situaciones
/// evaluadas van aparte y son deterministas.
/// </summary>
internal static class M02TrafficBuild
{
    private const string PrefabFolder = "Assets/_Project/Module02/Prefabs/Traffic";
    private const string ArtFolder = "Assets/_Project/Module02/Art/Traffic/";
    private const string CityCarFolder = "Assets/_Project/Models/CITY/MODELADOS 3d/";
    private const float CityCarLength = 4.4f;
    private const float MaxCarWidth = 2f; // Sin contar los espejos.
    private const float WalkClipSpeed = 1.42f; // m/s de los clips de caminar: a esa velocidad no patinan los pies.
    private const int MaxCars = 8;
    // Solo aparecen fuera de la vista o más allá de esta distancia; si no, la avenida recta quedaría vacía.
    private const float PopInDistance = 110f;
    // Toda la ruta: la gente ya está repartida al llegar a cada zona. Lejos no se dibuja ni se anima.
    private const float PedestrianRadius = 1000f;

    public static void Add(RideBikeView bike, Camera head, RidingModeSwitch mode, AdditiveSceneLoader city)
    {
        Directory.CreateDirectory(PrefabFolder);
        AssetDatabase.Refresh();

        var network = new GameObject("Traffic").AddComponent<TrafficNetwork>();
        Transform root = network.transform;
        List<TrafficLane> lanes = Layout.Lanes.Select(lane => AddLane(root, lane)).ToList();
        network.AutoConnect();
        foreach (Layout.Junction junction in Layout.Junctions)
            lanes.AddRange(AddJunction(root, junction, lanes));
        SignalController signal = AddSignal(root, lanes.Single(lane => lane.name == Layout.North.Name));

        List<WalkPath> walks = Layout.Crossings.Select(crossing => AddCrossing(root, crossing, signal, lanes)).ToList();
        GameObject[] people = CreatePeople();
        foreach (Layout.Crowd crowd in Layout.Crowds)
            walks.AddRange(AddPedestrians(root, crowd, people));
        WalkPathAutoConnector.ConnectAll(walks);

        AddCars(root);

        var observer = bike.gameObject.AddComponent<TrafficObserver>();
        observer.viewCamera = head;
        observer.maxViewDistance = PopInDistance;
        AddObstacle(bike, mode);
        HideParkedCars(root, city);
    }

    private static TrafficLane AddLane(Transform root, Layout.Lane data)
    {
        var lane = AddChild<TrafficLane>(root, data.Name);
        lane.speedLimitKmh = data.SpeedKmh;
        lane.SetWorldPoints(data.Points);
        return lane;
    }

    private static List<TrafficLane> AddJunction(Transform root, Layout.Junction data, List<TrafficLane> lanes)
    {
        var junction = AddChild<Intersection>(root, data.Name);
        junction.transform.position = data.Center;
        junction.radius = data.Radius;
        return IntersectionBuilder.GenerateConnectors(junction, lanes);
    }

    private static SignalController AddSignal(Transform root, TrafficLane north)
    {
        var signal = AddChild<SignalController>(root, "Signal");
        north.stopLine.signal = signal;
        north.stopLine.signalGroup = Layout.NorthSouthCars;

        Material red = LampMaterial("Red", new Color(1f, 0.1f, 0.05f));
        Material yellow = LampMaterial("Yellow", new Color(1f, 0.7f, 0f));
        Material green = LampMaterial("Green", new Color(0.1f, 1f, 0.35f));
        foreach (Layout.Lamp lamp in Layout.CarLamps)
        {
            SignalHead head = AddHead(signal, lamp);
            head.red = AddLamp(head, 0f, Layout.LampSize, red);
            head.yellow = AddLamp(head, Layout.LampSpacing, Layout.LampSize, yellow);
            head.green = AddLamp(head, Layout.LampSpacing * 2f, Layout.LampSize, green);
        }
        foreach (Layout.Lamp lamp in Layout.PedestrianLamps)
        {
            SignalHead head = AddHead(signal, lamp);
            head.dontWalk = AddLamp(head, 0f, Layout.PedestrianLampSize, red);
            head.walk = AddLamp(head, 0f, Layout.PedestrianLampSize, green);
        }
        return signal;
    }

    private static SignalHead AddHead(SignalController signal, Layout.Lamp lamp)
    {
        var head = AddChild<SignalHead>(signal.transform, "SignalHead");
        head.transform.SetPositionAndRotation(lamp.Position, Quaternion.LookRotation(lamp.Facing));
        head.controller = signal;
        head.group = lamp.Group;
        return head;
    }

    /// <summary>El arte trae las lámparas siempre encendidas: un disco oscuro las tapa y delante se enciende el de color.</summary>
    private static GameObject AddLamp(SignalHead head, float below, float size, Material lit)
    {
        AddDisc(head.transform, "Off", new Vector3(0f, -below, 0.02f), size, M02InputSpikeBuild.DarkMaterial());
        return AddDisc(head.transform, lit.name, new Vector3(0f, -below, 0.035f), size * 0.95f, lit);
    }

    private static GameObject AddDisc(Transform parent, string name, Vector3 position, float size, Material material)
    {
        GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Object.DestroyImmediate(disc.GetComponent<Collider>());
        disc.name = name;
        disc.transform.SetParent(parent, false);
        disc.transform.localPosition = position;
        disc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        disc.transform.localScale = new Vector3(size, 0.004f, size);
        Paint(disc, material);
        return disc;
    }

    private static Material LampMaterial(string color, Color value) =>
        M02InputSpikeBuild.LoadOrCreateMaterial("M_Signal" + color, "Universal Render Pipeline/Unlit", value);

    private static WalkPath AddWalk(Transform root, string name, Vector3[] points)
    {
        var walk = AddChild<WalkPath>(root, name);
        walk.width = Layout.SidewalkWidth;
        walk.SetWorldPoints(points);
        return walk;
    }

    private static WalkPath AddCrossing(Transform root, Layout.Crossing data, SignalController signal, List<TrafficLane> lanes)
    {
        WalkPath walk = AddWalk(root, data.Name, data.Points);
        var crossing = walk.gameObject.AddComponent<Crosswalk>();
        crossing.signal = signal;
        crossing.pedestrianGroup = data.Group;
        crossing.AutoDetectLanes(lanes);
        return walk;
    }

    private static void AddCars(Transform root)
    {
        var spawner = AddChild<VehicleSpawner>(root, "Cars");
        spawner.maxVehicles = MaxCars;
        spawner.initialVehicles = MaxCars;
        foreach ((string model, float scale) in CarModels)
            AddPrefab(spawner, CreateCar(model, scale));
        foreach (string material in new[] { "Car_Red", "Car_Red 1" })
            AddPrefab(spawner, CreateCityCar(material));
    }

    private static void AddPrefab(VehicleSpawner spawner, GameObject car) =>
        spawner.prefabs.Add(new VehicleSpawner.WeightedPrefab { prefab = car });

    // Escala sobre el modelo original. Sin buses: no caben en los giros del circuito.
    private static readonly (string model, float scale)[] CarModels =
    {
        ("Car_06", 1f), ("Fiat 147", 1f), ("Fiat 147-b", 1f), ("Furgao", 1f), ("GranFury", 0.88f), ("GranFury-2", 0.88f),
        ("Soul", 1.07f), ("Tempra", 1f), ("Tempra-2", 1f), ("Truck-01", 1f), ("Vesta", 1f)
    };

    private static GameObject CreateCar(string name, float scale)
    {
        var car = new GameObject("PF_Car_" + name.Replace(" ", ""));
        GameObject model = AddModel(car, ArtFolder + "Cars/" + name + ".fbx");
        model.transform.localScale *= scale;
        Material paint = TextureMaterial("M_Cars", "T_Cars"), tires = TextureMaterial("M_Tires", "T_Tires");
        MeshRenderer[] parts = model.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer part in parts)
        {
            part.sharedMaterials = part.sharedMaterials.Select(m => m.name.StartsWith("Ti") ? tires : paint).ToArray();
            part.shadowCastingMode = ShadowCastingMode.Off; // Coste en Quest 2.
        }
        FinishCar(car, model, parts);

        MeshRenderer[] wheels = parts.Where(part => part.name.Length == 2).ToArray(); // FL, FR, BL, BR (RL en el camión).
        var visuals = car.AddComponent<VehicleVisuals>();
        visuals.wheelRadius = wheels[0].bounds.extents.y;
        visuals.wheelSpinAxis = wheels[0].transform.InverseTransformDirection(Vector3.right);
        visuals.wheels = wheels.Select(w => new VehicleVisuals.Wheel { transform = w.transform, steer = w.name[0] == 'F' }).ToList();
        return SavePrefab(car);
    }

    /// <summary>El carro de la escena de arte, girado para que el frente quede en +Z.</summary>
    private static GameObject CreateCityCar(string material)
    {
        var car = new GameObject("PF_" + material.Replace(" ", ""));
        GameObject model = AddModel(car, CityCarFolder + "Car.FBX");
        model.transform.localRotation = Quaternion.Euler(270f, 0f, 0f);
        var mesh = model.GetComponentInChildren<MeshRenderer>();
        mesh.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(CityCarFolder + material + ".mat");
        model.transform.localScale *= CityCarLength / mesh.bounds.size.z;
        FinishCar(car, model, new[] { mesh });
        return SavePrefab(car);
    }

    private static GameObject AddModel(GameObject parent, string path)
    {
        var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));
        model.transform.SetParent(parent.transform, false);
        return model;
    }

    /// <summary>Apoya el modelo en el suelo, centrado, y le da cuerpo y medidas reales para frenar y girar.</summary>
    private static void FinishCar(GameObject car, GameObject model, MeshRenderer[] parts)
    {
        Bounds bounds = parts[0].bounds;
        foreach (MeshRenderer part in parts)
            bounds.Encapsulate(part.bounds);
        model.transform.position -= new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);

        const float clearance = 0.2f;
        float width = Mathf.Min(bounds.size.x, MaxCarWidth);
        car.AddComponent<Rigidbody>().isKinematic = true;
        var body = car.AddComponent<BoxCollider>();
        body.center = new Vector3(0f, (bounds.size.y + clearance) * 0.5f, 0f);
        body.size = new Vector3(width, bounds.size.y - clearance, bounds.size.z);
        var vehicle = car.AddComponent<TrafficVehicle>();
        vehicle.length = bounds.size.z;
        vehicle.width = width;
    }

    private static List<WalkPath> AddPedestrians(Transform root, Layout.Crowd crowd, GameObject[] people)
    {
        var spawner = AddChild<PedestrianSpawner>(root, crowd.Name);
        spawner.paths = crowd.Walks.Select(walk => AddWalk(root, walk.Name, walk.Points)).ToList();
        spawner.maxPedestrians = crowd.Count;
        spawner.initialPedestrians = crowd.Count;
        spawner.maxSpawnRadius = PedestrianRadius;
        spawner.despawnRadius = PedestrianRadius;
        foreach (GameObject person in people)
            spawner.prefabs.Add(new PedestrianSpawner.WeightedPrefab { prefab = person });
        return spawner.paths;
    }

    // Personaje, clip con el que camina y escala. Remy viene al doble de tamaño.
    private static readonly (string model, string walk, float scale)[] People =
    {
        ("Ch01", "Ch31", 1f), ("Ch02", "Ch22", 0.95f), ("Ch06", "Ch08", 1f), ("Ch07", "Ch07", 0.95f), ("Ch08", "Ch08", 1f),
        ("Ch17", "Ch31", 1f), ("Ch22", "Ch22", 0.95f), ("Ch31", "Ch31", 1f), ("Ch33", "Ch33", 1.02f), ("Ch37", "Ch22", 0.94f),
        ("Remy", "Remy", 0.47f)
    };

    private static GameObject[] CreatePeople()
    {
        AnimatorController controller = CreateController();
        return People.Select(person => CreatePerson(person.model, AnimatorFor(controller, person.walk), person.scale)).ToArray();
    }

    /// <summary>Personaje animado, con los parámetros que escribe PedestrianAnimatorBridge.</summary>
    private static GameObject CreatePerson(string name, RuntimeAnimatorController animator, float scale)
    {
        var person = new GameObject("PF_Person_" + name);
        GameObject model = AddModel(person, ArtFolder + "Models/" + name + ".prefab");
        model.transform.localScale = Vector3.one * scale;
        model.GetComponent<Animator>().runtimeAnimatorController = animator;
        person.AddComponent<Rigidbody>().isKinematic = true;
        var body = person.AddComponent<CapsuleCollider>();
        body.center = Vector3.up * 0.9f;
        body.height = 1.8f;
        body.radius = 0.3f;
        person.AddComponent<Pedestrian>();
        person.AddComponent<PedestrianAnimatorBridge>().animator = model.GetComponent<Animator>();
        return SavePrefab(person);
    }

    private static AnimatorController CreateController()
    {
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(PrefabFolder + "/AC_Pedestrian.controller");
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Fall", AnimatorControllerParameterType.Trigger);
        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState idle = AddState(machine, "Idle"), walk = AddState(machine, "Walk_Ch31"), fall = AddState(machine, "KnockedDown");
        walk.speed = 1f / WalkClipSpeed;
        walk.speedParameter = "Speed";
        walk.speedParameterActive = true;
        AddTransition(idle.AddTransition(walk), AnimatorConditionMode.Greater, 0.1f, "Speed");
        AddTransition(walk.AddTransition(idle), AnimatorConditionMode.Less, 0.1f, "Speed");
        AnimatorStateTransition hit = machine.AddAnyStateTransition(fall);
        hit.canTransitionToSelf = false;
        AddTransition(hit, AnimatorConditionMode.If, 0f, "Fall");
        return controller;
    }

    private static AnimatorState AddState(AnimatorStateMachine machine, string clip)
    {
        AnimatorState state = machine.AddState(clip);
        state.motion = LoadClip(clip);
        return state;
    }

    private static void AddTransition(AnimatorStateTransition transition, AnimatorConditionMode mode, float value, string parameter)
    {
        transition.hasExitTime = false;
        transition.hasFixedDuration = true;
        transition.duration = 0.15f;
        transition.AddCondition(mode, value, parameter);
    }

    private static RuntimeAnimatorController AnimatorFor(AnimatorController controller, string walk)
    {
        if (walk == "Ch31")
            return controller;
        string path = PrefabFolder + "/AC_Pedestrian_" + walk + ".overrideController";
        var existing = AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(path);
        AnimatorOverrideController animator = existing != null ? existing : new AnimatorOverrideController();
        animator.runtimeAnimatorController = controller;
        animator["Walk_Ch31"] = LoadClip("Walk_" + walk);
        if (existing == null)
            AssetDatabase.CreateAsset(animator, path);
        EditorUtility.SetDirty(animator);
        return animator;
    }

    private static AnimationClip LoadClip(string name) =>
        AssetDatabase.LoadAssetAtPath<AnimationClip>(ArtFolder + "Animations/" + name + ".anim");

    private static Material TextureMaterial(string name, string texture)
    {
        Material material = M02InputSpikeBuild.LoadOrCreateMaterial(name, "Universal Render Pipeline/Simple Lit", Color.white * 0.85f);
        material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(ArtFolder + "Textures/" + texture + ".png");
        return material;
    }

    private static void Paint(GameObject part, Material material)
    {
        var renderer = part.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = ShadowCastingMode.Off; // Coste en Quest 2.
    }

    private static void AddObstacle(RideBikeView bike, RidingModeSwitch mode)
    {
        var obstacle = AddChild<RiderObstacle>(bike.transform, "RiderObstacle");
        obstacle.gameObject.AddComponent<Rigidbody>().isKinematic = true;
        var body = obstacle.gameObject.AddComponent<BoxCollider>();
        body.center = new Vector3(0f, 0.9f, 0f);
        body.size = new Vector3(0.6f, 1.6f, 1.8f);
        body.enabled = false;
        M02InputSpikeBuild.Set(obstacle, "_mode", mode);
        M02InputSpikeBuild.Set(obstacle, "_body", body);
        var hitter = obstacle.gameObject.AddComponent<PedestrianHitter>();
        M02InputSpikeBuild.Set(hitter, "_ride", mode.GetComponent<RideRigSpike>());
        M02InputSpikeBuild.Set(hitter, "_body", body);
    }

    private static void HideParkedCars(Transform root, AdditiveSceneLoader city)
    {
        var hider = AddChild<ParkedCarHider>(root, "ParkedCarHider");
        M02InputSpikeBuild.Set(hider, "_city", city);
        var serialized = new SerializedObject(hider);
        serialized.FindProperty("_keepArea").rectValue = Layout.ParkedCarsArea;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static T AddChild<T>(Transform parent, string name) where T : Component
    {
        var child = new GameObject(name);
        child.transform.SetParent(parent, false);
        return child.AddComponent<T>();
    }

    private static GameObject SavePrefab(GameObject instance)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, PrefabFolder + "/" + instance.name + ".prefab");
        Object.DestroyImmediate(instance);
        return prefab;
    }
}
