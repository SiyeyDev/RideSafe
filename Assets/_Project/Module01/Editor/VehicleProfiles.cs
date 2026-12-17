using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace RideSafe.Module01.Editor
{
    /// <summary>
    /// Los vehículos del módulo 1, declarados una sola vez: perfil, modelo, escala en la escena,
    /// zonas que recorre con el giro de cada una, piezas que delinea, video de la revisión, y
    /// dónde cuelga cada punto de inspección.
    /// <para>
    /// <b>Por qué existe.</b> Antes cada herramienta cargaba sus perfiles a mano y guardaba su
    /// parte del vehículo en tablas propias —los giros y las piezas en
    /// <c>Module01VehicleStaging</c>, las zonas en <c>Module01Greybox</c>—, y dos de ellas solo
    /// cargaban el de la e-bike. Aquí está todo lo que distingue a un vehículo de otro: la bici y
    /// la patineta comparten la manera de revisar, pero son vehículos distintos.
    /// </para>
    /// </summary>
    /// <summary>
    /// El encuadre propio de la miniatura de un punto (revisión 24-11, T8): frenos y eléctrico salían
    /// iguales. <c>Yaw</c> en grados alrededor de la vertical, con 0 = la cámara delante del morro y 180 =
    /// detrás, donde va el ciclista; <c>Elevation</c> en radianes sobre la horizontal; <c>OrthoSize</c>
    /// en metros; <c>FocusParts</c>, las piezas en las que se centra.
    /// </summary>
    public readonly struct PartShot
    {
        public PartShot(float yaw, float elevation, float orthoSize, params string[] focusParts)
        {
            Yaw = yaw;
            Elevation = elevation;
            OrthoSize = orthoSize;
            FocusParts = focusParts ?? new string[0];
        }

        public float Yaw { get; }
        public float Elevation { get; }
        public float OrthoSize { get; }
        public string[] FocusParts { get; }
    }

    public static class VehicleProfiles
    {
        public const string DataFolder = "Assets/_Project/Module01/Data";

        /// <summary>Modelo del podio de la transmisión de la bici, armado de dos FBX.</summary>
        public const string DrivetrainPodiumPath = "Assets/_Project/Module01/Art/Podium/PF_Podium_Drivetrain_Ebike.prefab";

        /// <summary>Modelo del podio de los frenos de la patineta: el manubrio de arriba con las manetas.</summary>
        public const string ScooterBrakesPodiumPath = "Assets/_Project/Module01/Art/Podium/PF_Podium_Brakes_Escooter.prefab";

        /// <summary>
        /// Piezas que llegan en su propio FBX, exportado en el sitio respecto a la raíz del vehículo. Cuelgan de
        /// <c>Parent</c> sin moverlas y apagan la pieza que sustituyen. El display de la patineta (Daniel,
        /// f9ba0230): la pieza «display» de E_Scooter.fbx era una caja de botones (reunión 09-12).
        /// </summary>
        public static readonly (string Vehicle, string Fbx, string Parent, string Replaces)[] LooseParts =
        {
            ("escooter", "Assets/_Project/Models/CITY/MODELADOS 3d/Display_scooter.fbx", "Manubrio", "display"),
        };

        /// <summary>Cuelga de <paramref name="model"/> las piezas sueltas de ese vehículo. Idempotente.</summary>
        public static void AttachLooseParts(string vehicle, Transform model)
        {
            foreach (var loose in LooseParts.Where(p => p.Vehicle == vehicle))
            {
                GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>(loose.Fbx)
                    ?? throw new System.InvalidOperationException("No carga " + loose.Fbx);
                Transform[] all = model.GetComponentsInChildren<Transform>(true);
                foreach (Transform old in all.Where(t => t.name == loose.Replaces))
                    old.gameObject.SetActive(false);
                if (all.Any(t => t.name == fbx.name))
                    continue;
                var part = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
                part.transform.SetParent(model, false);   // la pose del FBX es relativa a la raíz del vehículo
                part.transform.SetParent(all.First(t => t.name == loose.Parent), true);
            }
        }

        /// <summary>
        /// Un modelo del podio: un FBX de <see cref="Module01Library.Models"/> o una ruta «Assets/…»,
        /// y tras «#» la ruta de un hijo, para llevar solo esa parte.
        /// </summary>
        public static GameObject LoadPodiumModel(string spec)
        {
            string[] file = spec.Split('#');
            string path = file[0].StartsWith("Assets/") ? file[0] : Module01Library.Models + file[0];
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (model != null && file.Length > 1)
                model = model.transform.Find(file[1])?.gameObject;
            return model;
        }

        /// <summary>El video de prueba, hasta que lleguen los de cada vehículo.</summary>
        private const string PlaceholderVideo = "Assets/_Project/Video/VideoTest.mp4";

        public readonly struct Definition
        {
            public Definition(string assetSuffix, string contextValue, string modelFile, float sceneScale,
                              string videoPath, (string Id, float Yaw)[] zones, (string Item, string Part)[] parts,
                              (string Item, string ModelFile)[] podiumModels = null,
                              IReadOnlyDictionary<string, Vector3> mountOverrides = null,
                              (string Item, string Part)[] podiumOutlineParts = null,
                              (string Item, PartShot Shot)[] shots = null,
                              (string Item, float Yaw, float Size, float Tilt)[] podiumPoses = null)
            {
                PodiumPoses = podiumPoses ?? new (string Item, float Yaw, float Size, float Tilt)[0];
                AssetSuffix = assetSuffix;
                ContextValue = contextValue;
                ModelFile = modelFile;
                SceneScale = sceneScale;
                VideoPath = videoPath;
                Zones = zones;
                Parts = parts;
                PodiumModels = podiumModels ?? new (string Item, string ModelFile)[0];
                MountOverrides = mountOverrides ?? new Dictionary<string, Vector3>();
                PodiumOutlineParts = podiumOutlineParts ?? new (string Item, string Part)[0];
                Shots = shots ?? new (string Item, PartShot Shot)[0];
            }

            /// <summary>
            /// Giro extra y lado mayor de cada punto en el podio de este vehículo; sin entrada, como siempre
            /// (reunión 09-12: la pantalla salía de canto, «de espaldas»).
            /// </summary>
            public IReadOnlyList<(string Item, float Yaw, float Size, float Tilt)> PodiumPoses { get; }

            /// <summary>Encuadres propios de la miniatura; los puntos sin entrada usan el de siempre.</summary>
            public IReadOnlyList<(string Item, PartShot Shot)> Shots { get; }

            /// <summary>El encuadre propio de ese punto, o null para el encuadre de siempre.</summary>
            public PartShot? ShotFor(string pointId)
            {
                foreach ((string item, PartShot shot) in Shots)
                    if (item == pointId)
                        return shot;
                return null;
            }

            /// <summary>
            /// Dónde va el aro de cada punto en <b>este</b> vehículo, en fracciones de la caja de su
            /// <b>primera pieza</b> (<c>u</c> a lo largo del vehículo, <c>v</c> en altura, <c>w</c> a lo
            /// ancho). Manda sobre <see cref="Mounts"/>, que son fracciones del vehículo entero y ya no
            /// cuadran con los mounts guardados (memoria del 22-11). Revisión 24-11, T7; los valores
            /// son el punto de partida del plan, a ajustar con capturas y en Quest.
            /// </summary>
            public IReadOnlyDictionary<string, Vector3> MountOverrides { get; }

            /// <summary>
            /// Qué piezas se delinean en el modelo del podio de un punto. Sin entrada, nada: lo del
            /// podio ya se mueve (PO, 2026-11-19). Las manetas de los frenos y el kit de arrastre de la
            /// transmisión (revisión 24-11, T7).
            /// </summary>
            public IReadOnlyList<(string Item, string Part)> PodiumOutlineParts { get; }

            /// <summary>Sufijo del asset: <c>SO_VehicleProfile_{AssetSuffix}</c>.</summary>
            public string AssetSuffix { get; }

            /// <summary>Valor de la clave <c>vehicle</c> que elige este perfil.</summary>
            public string ContextValue { get; }

            /// <summary>FBX dentro de <see cref="Module01Library.Models"/>.</summary>
            public string ModelFile { get; }

            /// <summary>
            /// Escala de la instancia en la escena. Es la que dejó el artista en <c>Garage</c>: la
            /// patineta llega a 1,00 m de largo y él la puso a ×1.4 (1,40 m). Va en la instancia y
            /// no en el importador para no cambiar la escena de arte.
            /// </summary>
            public float SceneScale { get; }

            /// <summary>El video que explica la revisión de este vehículo.</summary>
            public string VideoPath { get; }

            /// <summary>
            /// Zonas del vehículo en el orden en que se recorren, con el giro del vehículo en cada
            /// una: grados <b>absolutos</b>, porque <c>VehicleStage</c> asigna la rotación local.
            /// <para>
            /// Por vehículo, y no hay forma de evitarlo: cada FBX viene orientado a su manera. La
            /// bici trae el eje largo en la X local y el morro en la X baja —a 0° se ve de costado
            /// y a 90° de frente—; la patineta, el eje largo en la Z y el morro en la Z alta —a 0°
            /// ya mira al aprendiz—. Desde que el aviso es el contorno de la pieza real, el giro
            /// decide si esa pieza se ve o queda detrás. Lo guarda <c>VehiclePartsTests</c>,
            /// derivándolo de la geometría del FBX en vez de repetir estos números.
            /// </para>
            /// </summary>
            public IReadOnlyList<(string Id, float Yaw)> Zones { get; }

            /// <summary>
            /// Qué pieza de la malla delinea cada punto. Un punto se declara una vez por pieza; la
            /// primera lleva la esfera del punto. Se busca por nombre en toda la jerarquía del
            /// modelo (<c>VehicleStage.FindPart</c>), así que los nombres van como vienen en el FBX
            /// —'tracera', con la falta, incluida—.
            /// </summary>
            public IReadOnlyList<(string Item, string Part)> Parts { get; }

            /// <summary>
            /// Modelo propio del podio para un punto, cuando en el podio va otra cosa que lo que se
            /// delinea en el vehículo: delinea en él las piezas del mismo nombre. FBX dentro de
            /// <see cref="Module01Library.Models"/>. Lo usan los frenos de la bici (<c>frenos.fbx</c>, el
            /// manubrio con las manetas, de Daniel).
            /// </summary>
            public IReadOnlyList<(string Item, string ModelFile)> PodiumModels { get; }

            public IEnumerable<string> ZoneIds => Zones.Select(z => z.Id);

            public string ModelPath => Module01Library.Models + ModelFile;
        }

        public static readonly Definition[] Definitions =
        {
            // La e-bike llegó el 2026-10-21 con las piezas para revisar anidadas: 'marco' con
            // 'pedales', 'rueda_tracera', 'luz_tracera' y el 'tenedor'; del tenedor 'freno_de',
            // 'freno_iz', 'llanta_delantera', 'luz_delantera' y 'pantalla'. Los cinco puntos tienen
            // pieza y frenos, ruedas y luces tienen dos: se delinean las dos (Cindy). La dirección
            // es el tenedor. En las ruedas va primero la trasera, la que el giro deja fuera del
            // checklist.
            new Definition("Ebike", "ebike", "ebike.fbx", 1f, PlaceholderVideo,
                new[]
                {
                    // De costado desde el principio, como las llantas: de frente no se ve bien
                    // (cliente, 2026-11-19, 33:34).
                    ("cockpit", 0f),
                    // De costado. A 180 la rueda trasera quedaba detrás del checklist, que vive a
                    // la derecha; el test pasaba igual y lo cazó una captura.
                    ("wheels", 0f),
                    // La transmisión, de costado: solo la bici la tiene (cliente, 2026-11-11). El FBX
                    // no separa cadena ni corona; 'pedales' es lo más cercano hasta que 3D las separe.
                    ("drivetrain", 0f),
                    // Luces y reflectivos, de costado como las llantas (PO, 2026-11-06): por detrás
                    // solo se veía la trasera, y se revisan las dos.
                    ("visibility", 0f),
                },
                new[]
                {
                    ("point_steering", "tenedor"),
                    ("point_brakes", "freno_de"),
                    ("point_brakes", "freno_iz"),
                    // Solo las llantas, no rines ni radios (cliente, 2026-11-11, 24:52; Excel 11-13):
                    // 'caucho' es la delantera y 'rueda_tracera1' la trasera, las dos más anchas que
                    // la rueda de la que cuelgan (0,74 m frente a 0,62).
                    // La trasera primero: la delantera cae bajo el checklist. El aro va en el lateral
                    // de su cubierta (revisión 24-11, T7).
                    ("point_wheels", "rueda_tracera1"),
                    ("point_wheels", "caucho"),
                    ("point_lights", "luz_delantera"),
                    ("point_lights", "luz_tracera"),
                    // El display que Daniel añadió el 2026-11-17 (reunión, 36:27), y la pantalla de antes.
                    // La pantalla primero (revisión 24-11, T7): el aro va en ella, detrás de la potencia;
                    // en el display quedaba a 8 cm de la maneta y las áreas de clic se pisaban.
                    ("point_electrics", "pantalla"),
                    ("point_electrics", "display"),
                    ("point_drivetrain", "pedales"),
                },
                // Los frenos van al podio con el manubrio entero y solo las manetas delineadas: solas
                // son dos palitos de 11 cm que el borde del podio tapa (captura 2026-11-18; cliente,
                // 2026-11-11, 21:32; Excel 11-13, «en conjunto con el manubrio»).
                new[]
                {
                    ("point_brakes", "frenos.fbx"),
                    // El kit de arrastre (cliente, 2026-11-19): la cadena, la corona y los piñones que
                    // trajo Daniel en ef550e3 más los pedales de la bici, sin el disco de freno ni la
                    // manzana. Lo arma Module01Meeting1119.BuildDrivetrainPodium.
                    ("point_drivetrain", DrivetrainPodiumPath),
                    // La dirección gira en el podio con el manubrio, el tenedor y la rueda delantera
                    // (Excel 11-13): el 'tenedor' con lo que cuelga de él, no solo su malla.
                    ("point_steering", "ebike.fbx#marco/tenedor"),
                },
                // Revisión 24-11, T7: el aro sobre lo que se revisa, no entre los radios.
                new Dictionary<string, Vector3>
                {
                    // tenedor, en la horquilla bajo la corona, delante (reunión 09-12): en la corona quedaba a 3 cm del aro del faro
                    { "point_steering",   new Vector3(.33f, .38f, .5f) },
                    { "point_brakes",     new Vector3(.5f, .5f, .9f) },  // freno_de, en la punta de la maneta
                    { "point_electrics",  new Vector3(.85f, .5f, .5f) }, // pantalla, su extremo trasero: lejos de la maneta
                    { "point_wheels",     new Vector3(.95f, .4f, 1f) },  // rueda_tracera1, lateral trasero-bajo de la cubierta, lejos del cuadro y del portaequipaje (video 04-12)
                    { "point_drivetrain", new Vector3(.5f, .5f, 1f) },   // pedales, en el plato, del lado de la cadena
                    { "point_lights",     new Vector3(.5f, .5f, .5f) },  // luz_delantera, en el faro
                },
                new[]
                {
                    ("point_brakes", "freno_de"),
                    ("point_brakes", "freno_iz"),
                    ("point_drivetrain", "cadena"),
                    ("point_drivetrain", "plato_grande"),
                    ("point_drivetrain", "plato_pequeño"),
                },
                // Revisión 24-11, T8: miniaturas que se leen como lo que son.
                new[]
                {
                    // Una maneta, de frente y desde arriba, como la ve el ciclista.
                    ("point_brakes", new PartShot(160f, .5f, .12f, "freno_de")),
                    // El mando de encendido, desde atrás y arriba.
                    ("point_electrics", new PartShot(180f, .7f, .10f, "display")),
                    // Video 04-12: estas tres salían con la bici entera en el resumen.
                    // La horquilla con el manubrio, de tres cuartos por delante.
                    ("point_steering", new PartShot(60f, .3f, .58f, "tenedor")),
                    // La cubierta delantera de costado.
                    ("point_wheels", new PartShot(90f, .1f, .42f, "caucho")),
                    // El faro, de tres cuartos para que se vea el anclaje.
                    ("point_lights", new PartShot(45f, .2f, .17f, "luz_delantera")),
                },
                // La pantalla, como la ve el ciclista: de costado salía de canto (reunión 09-12).
                podiumPoses: new[] { ("point_electrics", -90f, 0f, 0f) }),
            // La patineta viene en dos piezas anidadas: 'Manubrio' (con 'freno_iz', 'freno_de' y
            // 'llanta_delantera') y 'cuerpo' (con 'llanta_tracera' y 'soporte'). La plataforma
            // —solo la revisa la patineta, narrativa §4.8.2— es el 'cuerpo'. Desde 826c9a2 el
            // Manubrio trae además 'luz_freontal' (así, con esa errata) y las dos direccionales,
            // las únicas piezas separadas para esos dos puntos (PO, 2026-11-06): no hay luz trasera,
            // pantalla ni batería como pieza, y lo eléctrico se ve en los controles del manubrio.
            new Definition("Escooter", "escooter", "E_Scooter.fbx", 1.4f, PlaceholderVideo,
                new[]
                {
                    ("cockpit", -90f),     // de costado, como la bici (cliente, 2026-11-19)
                    ("wheels", -90f),      // de costado, con la llanta de atras a la izquierda
                    // Sin plataforma desde el 2026-11-11: la patineta revisa lo mismo que la bici
                    // menos la transmisión (cliente).
                    ("visibility", -90f),  // de costado, como las llantas (PO, 2026-11-06)
                },
                new[]
                {
                    ("point_steering", "Manubrio"),
                    // freno_de primero: el signo va a la primera maneta, y la izquierda está pegada al
                    // display que trajo ef550e3; con ella los dos signos se pisaban (PlayMode 2026-11-18).
                    ("point_brakes", "freno_de"),
                    ("point_brakes", "freno_iz"),
                    // Desde ef550e3 (Daniel, 2026-11-18) la rueda delantera trae el 'neumatico' aparte.
                    // La trasera va entera, con el motor; así que la delantera va con su rin, o en el podio
                    // se ven de tamaños distintos (reunión 09-12; antes, solo la llanta: cliente, 2026-11-11).
                    ("point_wheels", "llanta_tracera"),
                    ("point_wheels", "neumatico"),
                    ("point_wheels", "aro"),
                    // Y ya trae luz trasera y display: lo eléctrico es el display, no las direccionales.
                    ("point_lights", "luz_freontal"),
                    ("point_lights", "luz_trasera"),
                    ("point_electrics", "Display_scooter"),   // el FBX suelto de Daniel (LooseParts)
                },
                // Como en la bici: manubrio, poste, tenedor y rueda delantera girando (Excel 11-13).
                new[]
                {
                    ("point_steering", "E_Scooter.fbx#cuerpo/Manubrio"),
                    // Los frenos con el manubrio de arriba que separó Daniel, como en la bici (cliente,
                    // 2026-11-19). Lo arma Module01Meeting1119.BuildScooterBrakesPodium.
                    ("point_brakes", ScooterBrakesPodiumPath),
                },
                // Los mismos puntos que la bici (Charlie, 2026-12-05; documento 24-11): la dirección en la
                // abrazadera donde el poste se une al tubo de dirección, no a media altura del poste; la
                // presión en el lateral trasero-bajo de la cubierta trasera, del lado del aprendiz, no
                // encima de la rueda junto al guardabarros. Medido con Module01Review1205.PhotoMountCandidates.
                new Dictionary<string, Vector3>
                {
                    { "point_steering", new Vector3(.8f, .28f, .5f) },  // Manubrio, en la abrazadera del tubo de dirección
                    { "point_wheels",   new Vector3(.2f, .25f, 1f) },   // llanta_tracera, lateral trasero-bajo, bajo el basculante
                    // Con todos los aros a la vez (reunión 09-12), los tres del manubrio se separan: estaban en
                    // el aire o en la plataforma («puntos al azar»). Maneta por delante, display por arriba,
                    // faro por detrás y abajo.
                    { "point_brakes",    new Vector3(1f, .5f, .5f) },    // freno_de, su punta delantera
                    { "point_electrics", new Vector3(.5f, 1f, .33f) },   // Display_scooter, sobre la pantalla (a su derecha va el mando del puño)
                    { "point_lights",    new Vector3(0f, 0f, .5f) },     // luz_freontal, atrás y abajo
                },
                // Como hasta ahora: en el podio de los frenos, solo las manetas.
                new[] { ("point_brakes", "freno_de"), ("point_brakes", "freno_iz") },
                // Miniaturas del resumen (video de la patineta, 2026-12-05): como en la bici, una maneta,
                // el mando de encendido, la dirección, una cubierta y el faro, cada una de cerca.
                shots: new[]
                {
                    ("point_steering", new PartShot(60f, .3f, .5f, "Manubrio")),
                    ("point_brakes", new PartShot(60f, .6f, .1f, "freno_de")),   // de delante: la maneta va delante del puño
                    ("point_electrics", new PartShot(180f, .7f, .2f, "Display_scooter")),
                    ("point_wheels", new PartShot(90f, .1f, .16f, "neumatico")),
                    ("point_lights", new PartShot(20f, .25f, .13f, "luz_freontal")),
                },
                // El display, como lo ve el piloto. El de Daniel (f9ba0230) es una pieza de verdad, pantalla y mando del
                // puño: al tamaño de siempre; los 15 cm eran para la caja de botones de antes (reunión 09-12).
                podiumPoses: new[]
                {
                    ("point_electrics", -90f, 0f, 50f),   // la pantalla mira casi al cielo: 50° hacia quien mira
                    // El manubrio de los frenos salía visto desde el piloto, de canto: una línea (reunión 09-12,
                    // «los manillares comienzan de espalda»). De tres cuartos por delante, como el de la bici.
                    ("point_brakes", 145f, 0f, 0f),
                }),
        };

        /// <summary>
        /// Dónde cuelga cada punto, en fracciones de la caja del vehículo: <c>u</c> a lo largo,
        /// <c>v</c> en altura, <c>w</c> en anchura. Una sola tabla para los dos: el eje largo es el
        /// horizontal mayor de la caja (ver <c>Module01VehicleStaging.MountPosition</c>), y el punto
        /// que tiene pieza se muda luego encima de ella, al sitio más cercano
        /// (<c>VehicleStage.MoveToPart</c>).
        /// </summary>
        public static readonly IReadOnlyDictionary<string, Vector3> Mounts = new Dictionary<string, Vector3>
        {
            // Los tres de la zona 'cockpit' van separados EN ANCHURA, no solo en altura: con los
            // tres centrados, al girar el vehiculo de frente la profundidad deja de separar en
            // pantalla y los signos se montan. La dirección va a un puño y el freno al lado de su
            // maneta: quedan puño, pantalla y maneta, de izquierda a derecha.
            // En la escena ya no está aquí: Module01Meeting1119.RemountSteering lo pasó al centro de su pieza.
            { "point_steering",  new Vector3(.86f, .94f, .15f) }, // manubrio, en un puño
            { "point_brakes",    new Vector3(.79f, .78f, .97f) }, // maneta de freno, en su punta, al otro lado
            { "point_lights",    new Vector3(.95f, .62f, .50f) }, // faro delantero
            // Por encima de la rueda: dentro, el signo naranja caía sobre los radios naranjas del
            // contorno y no se veía.
            { "point_wheels",    new Vector3(.10f, .80f, .50f) }, // sobre la rueda
            // Arriba y al centro, sobre el display, que ya tienen los dos (ef550e3). Del lado de la
            // maneta, como cuando era la batería, el signo caía encima del de los frenos.
            { "point_electrics", new Vector3(.86f, .94f, .42f) }, // display, en el centro del manubrio
            { "point_deck",      new Vector3(.35f, .15f, .50f) }, // sobre la plataforma, atras
            { "point_drivetrain", new Vector3(.45f, .30f, .82f) }, // bielas y corona, del lado de la cadena
        };

        public static string AssetPath(Definition definition) =>
            $"{DataFolder}/SO_VehicleProfile_{definition.AssetSuffix}.asset";

        public static VehicleProfileSO Load(Definition definition) =>
            AssetDatabase.LoadAssetAtPath<VehicleProfileSO>(AssetPath(definition));

        /// <summary>La definición del vehículo que elige ese valor de contexto.</summary>
        public static bool TryGet(string contextValue, out Definition definition)
        {
            foreach (Definition candidate in Definitions)
            {
                if (candidate.ContextValue == contextValue)
                {
                    definition = candidate;
                    return true;
                }
            }
            definition = default;
            return false;
        }

        /// <summary>Los perfiles que existen en disco, en el orden de <see cref="Definitions"/>.</summary>
        public static IEnumerable<VehicleProfileSO> LoadAll()
        {
            foreach (Definition definition in Definitions)
            {
                VehicleProfileSO profile = Load(definition);
                if (profile != null)
                    yield return profile;
            }
        }

        /// <summary>
        /// Las zonas de todos los vehículos, cada una una vez: las tres comunes y la plataforma,
        /// que solo es del scooter. Quien la arme solo con la e-bike deja la plataforma sin
        /// entidad, sin nombre en el reporte o sin colocar.
        /// </summary>
        public static IEnumerable<ZoneSO> AllInspectionZones()
        {
            HashSet<ZoneSO> seen = new HashSet<ZoneSO>();
            foreach (VehicleProfileSO profile in LoadAll())
                foreach (ZoneSO zone in profile.InspectionZones)
                    if (zone != null && seen.Add(zone))
                        yield return zone;
        }
    }
}
