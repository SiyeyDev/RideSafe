
namespace RideSafe.Module01.Editor
{
    /// <summary>
    /// La biblioteca de EPP del cliente, transcrita.
    /// <para>
    /// Fuente: <c>Docs/RideSafe_VR_equipment_image_reference_library_2026-10-19.xlsx</c>, pestañas
    /// «Biblioteca» y «Sistema de puntuación». <b>Esa hoja manda</b> (Charlie, 2026-10-22): lo
    /// que no esté aquí no va a la escena, por mucho que exista el modelo.
    /// </para>
    /// <para>
    /// <b>Por qué existe este archivo.</b> Antes el catálogo vivía repartido en tres tablas
    /// —<c>Module01Greybox.Items</c> la categoría, <c>Module01SceneEntities</c> el objeto de
    /// arte y <c>Module01RealModels</c> el FBX— y nada ataba las tres al documento del cliente.
    /// Así es como la escena acabó con cinco elementos que Daniel modeló para adelantar trabajo
    /// —la bufanda, el jean ancho, el pantalón deportivo, las coderas y las rodilleras— y que la
    /// hoja no pide. Aquí cada fila lleva su <see cref="Entry.LibraryId"/>, así que un elemento
    /// sin ID de la hoja no se puede colar sin que se note.
    /// </para>
    /// <para>
    /// <b>Los ids del motor se conservan</b> donde ya existían (<c>helmet_ok</c>,
    /// <c>shoes_ok</c>…). No es cosmética: el id es la clave de I2 y el nombre del mp3 de la
    /// locución, así que renombrarlos tiraría ocho términos traducidos y sus veinte audios.
    /// </para>
    /// </summary>
    public static class Module01Library
    {
        /// <summary>
        /// Las tres mesas de exhibición de la hoja (columna «Mesa / grupo»). Desde el 2026-10-27
        /// son solo trazabilidad con el cliente: las zonas del catálogo son las paradas
        /// (<see cref="Stops"/>), una por mueble.
        /// <para>
        /// <b>La Mesa 2 se llama <c>control</c> y no <c>visibility</c> a propósito:</b> la zona
        /// de «Luces y visibilidad» del vehículo ya ocupa ese id, y dos zonas con el mismo
        /// nombre colisionarían en los ids de entidad sin que nada avisara hasta que una de las
        /// dos dejara de recibir clics.
        /// </para>
        /// </summary>
        public const string Mesa1 = "protection";
        public const string Mesa2 = "control";
        public const string Mesa3 = "readiness";

        /// <summary>(id de la mesa, clave del título, nombre en la hoja).</summary>
        public static readonly (string Id, string TitleKey, string SheetName)[] Tables =
        {
            (Mesa1, "M1/Zone_Protection", "Mesa 1 — Protección personal"),
            (Mesa2, "M1/Zone_Control",    "Mesa 2 — Visibilidad y control"),
            (Mesa3, "M1/Zone_Readiness",  "Mesa 3 — Preparación del trayecto"),
        };

        /// <summary>
        /// Una parada del recorrido: un mueble del garaje, mirado de frente, con lo que hay encima.
        /// </summary>
        public readonly struct Stop
        {
            public Stop(string id, string titleKey, params string[] itemIds)
            {
                Id = id;
                TitleKey = titleKey;
                ItemIds = itemIds;
            }

            /// <summary>El <c>zoneId</c> del catálogo y el nombre de su ancla (<c>anchor_{id}</c>).</summary>
            public string Id { get; }

            public string TitleKey { get; }

            public System.Collections.Generic.IReadOnlyList<string> ItemIds { get; }
        }

        /// <summary>
        /// Las paradas, en el orden del recorrido desde la puerta: una por mueble (PO, 2026-10-27).
        /// <para>
        /// <b>Por qué no son las tres mesas de la hoja.</b> La «Mesa 1/2/3» de la columna P del
        /// Excel es un grupo temático, no un mueble: «Protección personal» quedaba repartida en
        /// tres muebles y el aprendiz miraba en diagonal media pared sin ver bien nada. Cada
        /// parada es un mueble mirado de frente. El grupo del Excel se conserva en
        /// <see cref="Entry.Table"/> para la trazabilidad con el cliente.
        /// </para>
        /// <para>
        /// <b>Por qué el reparto ya no es el del artista</b> (PO, 2026-10-29). Él agrupó por tipo,
        /// y eso dejaba dos mesas que delataban la respuesta: los <b>cinco</b> esenciales de la
        /// hoja (E01–E05) caían en la mesa de la entrada, y el mostrador de la ropa no tenía ni
        /// un elemento que sumara —diez neutros y siete peligros—. El aprendiz aprendía la
        /// ubicación, no el criterio. Ahora <b>cada parada lleva exactamente un esencial, al
        /// menos dos elementos con bono y al menos dos peligros</b>, y ninguna pasa de ~60 % de
        /// tapa ocupada. Lo comprueba <c>Module01DataTests</c>.
        /// </para>
        /// <para>
        /// <b>Dos peligros por parada y no tres</b>, porque desde que los peligros son solo los
        /// doce del Excel ya no hay para más: 12 entre 5 paradas. Los seis que repartían antes
        /// —ropa suelta, mascada, cordones sueltos, jean ancho, audífonos viejos, chanclas de
        /// baño— los habíamos declarado peligro por cuenta propia y volvieron a neutros.
        /// </para>
        /// <para>
        /// <b>Las chanclas y la gorra están en el mostrador de la ropa</b> y no donde las dejó el
        /// reparto anterior: al volver neutros esos seis, el mostrador se quedó con un esencial y
        /// doce neutros, o sea una parada entera donde no se puede fallar. Entran por intercambio
        /// —salen los tenis a la entrada y el tapabocas al centro— y no sumando, porque ese
        /// mueble ya va al límite de ancho. Las chanclas encajan ahí de todas formas: el calzado
        /// neutro (tenis, botas, cordones sueltos) ya estaba en ese mostrador.
        /// </para>
        /// <para>
        /// <b>El mostrador de la ropa va a diez elementos y no a trece.</b> Medido: sus dos
        /// cuerpos dan 4,89 m de tapa útil y los trece pedían 6,96 m. El reparto no deja hueco
        /// vacío, así que el exceso no se ve como desorden sino como filas que se estorban: la
        /// gorra quedaba detrás de la mascada y el pantalón técnico detrás del rompevientos, y
        /// desde el ancla el rayo del puntero no llegaba a ninguno de los dos. La bufanda, la
        /// mascada y las botas se van a la mesa del fondo, que es la que más holgura tiene
        /// (2,83 m pedidos). Lo comprueba <c>ArtEppPlacementSceneTests</c>.
        /// </para>
        /// <para>
        /// Las dos luces son esenciales en la nota desde el 2026-10-29 (columna D de la hoja),
        /// así que cuentan como esencial también para repartir.
        /// </para>
        /// <para>
        /// Lo que cambia de mueble respecto a la pose del artista lo recoloca
        /// <c>Module01EppLayout</c> en un hueco libre de su parada; lo que está en el suelo
        /// delante de su mesa —la mochila, la alforja, la bolsa, las Crocs y el poncho— no se
        /// toca, porque no descansa sobre ningún mueble.
        /// </para>
        /// </summary>
        public static readonly Stop[] Stops =
        {
            // Desde el 2026-10-29 (commit «epps») cada elemento va en la parada del mueble donde
            // el artista lo dejó en RideSafe_Garaje_v5: él repartió los EPP por las mesas en la
            // escena de trabajo, y una parada solo deja pulsar lo de su lista, así que 33
            // elementos que cambiaron de mesa no respondían (PO: «no todos los elementos son
            // clickeables»). El reparto de antes —un esencial por parada— ya no se cumple: la
            // entrada, el centro y las herramientas no tienen esencial, el fondo tiene las dos
            // luces y el mostrador el casco, el calzado y el pantalón.
            // mesa: la de la pared derecha junto a la puerta.
            // Desde el 2026-11-11 solo los 32 de la hoja «Sistema de puntuación» (cliente: «solo
            // cuentan los EPP del documento; el resto sobra»). Los P se fueron de aquí y de la escena.
            // La chaqueta impermeable vino aquí el 2026-11-17: sin los P la entrada quedó al 27 % y el
            // mostrador de la ropa pasó a dos cuerpos. Las gafas de sol y las rayadas no caben: el
            // poncho cuelga de una punta (StationLayout recorta la tapa a z ≤ 4,90).
            new Stop("table_entrance", "M1/Stop_Entrance",
                     "poncho", "backpack", "pannier", "rain_jacket"),
            // otra mesa: la del centro. Las gafas vienen de la entrada (2026-11-17): alli no cabian
            // en una fila y quedaban delante de la alforja.
            new Stop("table_middle", "M1/Stop_Middle",
                     "umbrella", "mittens", "tote", "drink", "glasses"),
            // mesa nueva: la del fondo. Esenciales: las dos luces.
            // Los audífonos grandes y el timbre pasaron al banco el 2026-11-17: con nueve piezas iban en
            // dos bandas, una delante de otra. Los AirPods se quedan: cada parada lleva un peligro.
            new Stop("table_back", "M1/Stop_Back",
                     "light_front", "light_rear", "gloves", "phone_mount", "reflective", "cargo_handheld", "airpods"),
            // cabinetmid 1 + cabinet: el mostrador del fondo (sin el cuerpo del armario alto desde
            // el 2026-11-17). Esenciales: el casco, el calzado y el pantalón ceñido.
            new Stop("counter_clothes", "M1/Stop_Clothes",
                     "helmet_ok", "shoes_ok", "trousers_fitted", "helmet_damaged", "cap",
                     "sunglasses", "glasses_damaged", "sandals", "hiviz_day"),
            // metal table: el banco bajo el logo.
            new Stop("table_tools", "M1/Stop_Tools",
                     "cargo_secured", "flat_kit", "helmet_strap", "multitool", "bottle",
                     "headphones", "bell"),
        };

        /// <summary>La parada de un elemento, o <c>null</c> si no está en ninguna.</summary>
        public static string StopOf(string itemId)
        {
            foreach (Stop stop in Stops)
                foreach (string id in stop.ItemIds)
                    if (id == itemId)
                        return stop.Id;
            return null;
        }

        /// <summary>Los elementos de una mesa, en el orden de la hoja.</summary>
        public static System.Collections.Generic.List<Entry> Of(string table)
        {
            var list = new System.Collections.Generic.List<Entry>();
            foreach (Entry e in All)
                if (e.Table == table)
                    list.Add(e);
            return list;
        }

        /// <summary>Carpeta de los modelos; vacío en <see cref="Entry.Model"/> = todavía sin 3D.</summary>
        public const string Models = "Assets/_Project/Models/CITY/MODELADOS 3d/";

        /// <summary>La carpeta que Daniel entregó con los esenciales buenos.</summary>
        public const string Essentials = Models + "EPPS ESCENCIALES/";

        /// <summary>Donde el artista dejó la gorra y el poncho (2026-10-28), junto a las texturas.</summary>
        public const string ArtMaterials = "Assets/_Project/Models/CITY/Materials/";

        public readonly struct Entry
        {
            public Entry(string libraryId, string itemId, SafetyItemCategory category,
                         float weight, string table,
                         string model = null, string hazardGroup = null,
                         string exclusiveBonusWith = null, float targetWidth = 0f,
                         string onlyForVehicle = null, string substitutesFor = null,
                         string[] extraModels = null, string inspectModel = null,
                         string sameNameAs = null)
            {
                SameNameAs = sameNameAs;
                ExtraModels = extraModels ?? new string[0];
                InspectModel = inspectModel;
                LibraryId = libraryId;
                ItemId = itemId;
                Category = category;
                Weight = weight;
                Table = table;
                Model = model;
                HazardGroup = hazardGroup;
                ExclusiveBonusWith = exclusiveBonusWith;
                TargetWidth = targetWidth;
                OnlyForVehicle = onlyForVehicle;
                SubstitutesFor = substitutesFor;
            }

            /// <summary>
            /// El modelo que sale en el pedestal cuando el de la mesa no sirve. Los pantalones
            /// van doblados sobre el mueble y se exhiben abiertos: así se ve si son ceñidos o
            /// anchos, que es lo que la hoja evalúa, y el garaje no necesita la prenda de pie
            /// ocupando suelo (PO, 2026-10-29).
            /// </summary>
            public string InspectModel { get; }

            /// <summary>
            /// Valor de contexto del único vehículo con el que aparece (<c>ebike</c>,
            /// <c>escooter</c>), o <c>null</c> si aparece con todos. Columna «Aplicabilidad».
            /// </summary>
            public string OnlyForVehicle { get; }

            /// <summary>Id del elemento al que sustituye: solo es peligro si se elige en su lugar.</summary>
            public string SubstitutesFor { get; }

            /// <summary>
            /// Otros FBX que son parte del mismo elemento: el portabotella que el artista puso
            /// rodeando el termo. Se pulsan como una sola cosa con el modelo principal.
            /// </summary>
            public string[] ExtraModels { get; }

            /// <summary>
            /// El ID de la hoja: E01, O04, H13… Es la trazabilidad con el cliente. Lo que añadió la PO
            /// y la hoja no tiene lleva P (P01, P02).
            /// </summary>
            public string LibraryId { get; }

            /// <summary>El id del catálogo, que es también la clave de I2 y el nombre del mp3.</summary>
            public string ItemId { get; }

            public SafetyItemCategory Category { get; }

            /// <summary>Columna «Peso / puntos» de la hoja.</summary>
            public float Weight { get; }

            /// <summary>Mesa de exhibición: <see cref="Mesa1"/>, <see cref="Mesa2"/> o <see cref="Mesa3"/>.</summary>
            public string Table { get; }

            /// <summary>Ruta del FBX, o <c>null</c> si 3D todavía no lo ha entregado.</summary>
            public string Model { get; }

            /// <summary>Columna «Grupo / regla»; solo para los peligros.</summary>
            public string HazardGroup { get; }

            /// <summary><c>exclusive_bonus_with</c> de la hoja.</summary>
            public string ExclusiveBonusWith { get; }

            /// <summary>
            /// Cuánto debe medir el objeto <b>de ancho, en metros de mundo</b>: su dimensión
            /// horizontal mayor. 0 = dejarlo como venga.
            /// <para>
            /// <b>Solo para lo que el artista no colocó.</b> Desde el 2026-10-27 un elemento que
            /// el artista dejó en <c>Garage.unity</c> se pulsa sobre ese mismo objeto, con su
            /// tamaño (PO: «exactamente igual»; ver <see cref="Module01ArtEpp"/>). Este ancho
            /// queda para el que haya que instanciar desde el FBX porque el arte no lo trae.
            /// </para>
            /// <para>
            /// <b>Por qué existe.</b> Los modelos de la carpeta de esenciales llegan a escalas
            /// disparatadas: el casco mide 1,02 m de ancho, el kit de pinchazos 2,06 y la
            /// chaqueta impermeable 5 cm. Medido en la escena el 2026-10-22, y con eso
            /// «Protección personal» pedía 4,61 m sobre una tapa de 3,34.
            /// </para>
            /// <para>
            /// <b>Se declara el tamaño, no un factor de escala</b>, y eso importa: el montador
            /// calcula <c>escala = objetivo / lo que mide</c>, así que el día que 3D reexporte
            /// a escala real el factor sale 1 solo y esta tabla no hay que deshacerla. Un factor
            /// fijo habría que quitarlo a mano y nadie se acordaría.
            /// </para>
            /// <para>
            /// De dónde salen los números: los cinco que tienen equivalente viejo se midieron
            /// contra él —el casco contra <c>casco 1</c> (0,35), el calzado contra <c>botas</c>
            /// (0,35), las gafas contra <c>gafas</c> (0,17), el chaleco contra <c>chaleco
            /// refectivo</c> (0,45)—. Los demás son el tamaño real del objeto físico, puesto por
            /// Claude y pendiente de que 3D lo confirme.
            /// </para>
            /// </summary>
            public float TargetWidth { get; }

            /// <summary>Todavía no hay modelo: va con el signo «!».</summary>
            public bool NeedsMarker => string.IsNullOrEmpty(Model);

            /// <summary>
            /// Id del elemento cuyo nombre (y locución) lleva este: las copias idénticas que el
            /// artista repartió por otras mesas se llaman como su original (PO, 2026-10-29).
            /// </summary>
            public string SameNameAs { get; }

            public string NameKey => "M1/Item_" + ToPascal(SameNameAs ?? ItemId);

            /// <summary>La explicación es siempre la propia: una copia neutral no vale lo que su original.</summary>
            public string RiskKey => "M1/Item_" + ToPascal(ItemId) + "_Risk";

            private static string ToPascal(string id)
            {
                var sb = new System.Text.StringBuilder(id.Length);
                bool up = true;
                foreach (char c in id)
                {
                    if (c == '_') { up = true; continue; }
                    sb.Append(up ? char.ToUpperInvariant(c) : c);
                    up = false;
                }
                return sb.ToString();
            }
        }

        private const SafetyItemCategory Core = SafetyItemCategory.Core;
        private const SafetyItemCategory Opt = SafetyItemCategory.Optional;
        private const SafetyItemCategory Bad = SafetyItemCategory.Inappropriate;

        /// <summary>
        /// Los 32 elementos de la hoja, más los dos que añadió la PO (P01, P02). El orden es el del documento, para poder cotejarlos
        /// de un vistazo.
        /// <para>
        /// <b>E02 y E03 son esenciales con peso 15, como la columna D de la hoja</b> (PO,
        /// 2026-10-29). Estuvieron como bono de 1 por la decisión de «hoy es día claro»
        /// (2026-10-22), que es lo que dice la hoja para ese escenario; la PO cerró que la nota
        /// sea la de la columna D sin matizar por escenario, así que las dos luces vuelven a
        /// esencial y el pool aplicable pasa de 65 a 95. <b>Consecuencia que hay que saber:</b>
        /// olvidar las dos luces son dos faltas esenciales, y eso solo manda a repetir la
        /// sección de EPP.
        /// </para>
        /// <para>
        /// <b>N01, el teléfono, es neutral.</b> La hoja lo saca de la evaluación —«no cambia el
        /// resultado»— y lo manda al video de feedback. Va como recomendado con peso 0: sigue en
        /// la mesa y en el reporte, no penaliza, no da bono y no cuenta para el contador de
        /// peligros. Ojo: <b>hasta hoy sí penalizaba</b>, era <c>cargo_handheld</c> inapropiado.
        /// </para>
        /// </summary>
        public static readonly Entry[] All =
        {
            // ---- Esenciales ------------------------------------------------------------
            new Entry("E01", "helmet_ok", Core, 40f, Mesa1,
                      model: Essentials + "Casco certificado.fbx",
                      targetWidth: 0.30f),  // medido contra casco 1 (0,35) y df_g_helmet_01 (0,285)
            new Entry("E04", "shoes_ok", Core, 20f, Mesa1,
                      model: Essentials + "zapatos de seguridad.fbx",
                      targetWidth: 0.35f),  // medido contra botas (0,349)
            new Entry("E05", "trousers_fitted", Core, 5f, Mesa3,
                      model: Essentials + "Slim_fit_pants_doblado.fbx",
                      targetWidth: 0.36f,
                      inspectModel: Essentials + "Slim_fit_pants.fbx"),
                      // Doblado en el mostrador, abierto en el pedestal. El de pie era P04 y
                      // valía cero: la misma prenda contada dos veces (PO, 2026-10-29).  // ya llega bien; igual que jean_ajustado_doblado (0,317)

            // ---- Esenciales condicionales (E02, E03) -------------------------------------
            // Peso 15 cada una, como la columna D de «Sistema de puntuación». Estuvieron en 1
            // como bono por la decisión de «hoy es día claro» (2026-10-22); la PO cerró el
            // 2026-10-29 que la nota sea la de la hoja, así que vuelven a esencial. El pool
            // aplicable pasa de 65 a 95, y olvidar una luz deja de costar 1 punto.
            new Entry("E02", "light_front", Core, 15f, Mesa2,
                      model: Models + "ebike.fbx#marco/tenedor/luz_delantera",
                      targetWidth: 0.10f),
                      // El faro de la propia e-bike (revisión 24-11, 02:12): `luz grontal` «parece una
                      // linterna de mano», y el cliente pide el mismo faro en la mesa, el detalle y la
                      // bici. Lo coloca en la mesa Module01Review1204.RunHeadlightOnly. El faro compacto
                      // con abrazadera (Knog) es modelo nuevo: Docs/Pendientes_Daniel_2026-12-04.md.
            new Entry("E03", "light_rear", Core, 15f, Mesa2,
                      model: Essentials + "luz_tracera.fbx",
                      targetWidth: 0.09f),  // luz de bici real; hoy mide 0,98

            // ---- Recomendados ----------------------------------------------------------
            new Entry("O01", "hiviz_day", Opt, 2f, Mesa2,
                      model: Models + "rompe veintos.fbx",
                      exclusiveBonusWith: "reflective",
                      targetWidth: 0.45f),
                      // `rompe veintos` NO es «otro rompevientos»: renderizado se ve que es una
                      // chaqueta amarillo fluor con bandas reflectivas, que es literalmente O01.
                      // El de la capucha (`rompe vientos_capucha`) se queda para O16.
            new Entry("O02", "reflective", Opt, 3f, Mesa2,
                      model: Essentials + "chaleco reflectivo.fbx",
                      exclusiveBonusWith: "hiviz_day",
                      targetWidth: 0.36f),  // el chaleco nuevo es mas esbelto que el viejo (relacion alto/ancho
                      // 1,61 frente a 1,33): con 0,36 de ancho mide 0,58 de alto, lo del viejo.
            new Entry("O04", "gloves", Opt, 2f, Mesa1,
                      model: Essentials + "gloves.fbx",
                      targetWidth: 0.26f),  // ya llega bien
            new Entry("O07", "glasses", Opt, 1f, Mesa1,
                      model: Models + "gafdas de seguridad.fbx",
                      targetWidth: 0.17f),  // medido contra gafas (0,174)
            new Entry("O08", "sunglasses", Opt, 1f, Mesa1,
                      model: Essentials + "gafas de sol.fbx", targetWidth: 0.17f),
                      // Montura negra tipo Holbrook, la que pide la hoja: llegó el 2026-10-26 y
                      // reemplaza a las `gafas` oscuras de siempre, que se apagan. El ancho es el
                      // de aquellas (0,17). Las transparentes siguen siendo O07 (PO: las
                      // `gafas_deportivas` no la reemplazan).
            new Entry("O09", "backpack", Opt, 2f, Mesa3,
                      model: Essentials + "mochila.fbx", targetWidth: 0.32f,
                      onlyForVehicle: "escooter"),
                      // Mochila de diario real, ~32 cm de ancho. La textura trae un logo que arte
                      // cambia después (PO, 2026-10-26): no afecta al modelo.
                      // Solo con el scooter: la hoja la da para «E-scooter o bicicleta sin
                      // portaequipajes», y nuestra e-bike lleva la alforja, o sea portaequipajes.
            new Entry("O11", "cargo_secured", Opt, 2f, Mesa3,
                      model: Essentials + "candado.fbx", targetWidth: 0.22f),
                      // La hoja pide «Candado con soporte o ubicación de transporte segura»:
                      // un candado, no una guaya. `guaya candado` es una guaya enrollada y se
                      // queda fuera, igual que `guayya dañado`, su pareja deteriorada: ninguna
                      // de las dos tiene fila en el Excel. Desde el 2026-10-27 es el candado con
                      // textura de la carpeta de esenciales, al ancho que tenía el viejo de la
                      // escena (0,22), que se apaga.
            new Entry("O12", "flat_kit", Opt, 2f, Mesa3,
                      model: Essentials + "kit compacto.fbx", targetWidth: 0.18f,
                      onlyForVehicle: "ebike"),
                      // El kit que el artista entregó el 2026-10-27 («faltan 10»): estuche con los
                      // parches a la vista, que es lo que pide la hoja («contenido identificable»).
                      // Sustituye a `cartuchera_low`, que queda de decorado. Solo con la e-bike:
                      // «E-bike propia; trayectos largos o con poca asistencia».
            new Entry("O13", "multitool", Opt, 1f, Mesa3,
                      model: Essentials + "herramienta.fbx", targetWidth: 0.18f),
                      // La multiherramienta que entregó el artista el 2026-10-28, junto al kit. La
                      // `Tool_Tajima` de antes se queda en el banco de herramientas, como las pinzas.
            new Entry("O14", "phone_mount", Opt, 1f, Mesa2,
                      model: Essentials + "soporte celular.fbx", targetWidth: 0.17f),
            new Entry("O15", "bell", Opt, 2f, Mesa2,
                      model: Essentials + "timbre bici.fbx", targetWidth: 0.14f),
                      // Con los dos vehículos: la hoja lo premia si el vehículo no tiene timbre, y
                      // ni la e-bike ni el scooter traen uno modelado.
            new Entry("O16", "rain_jacket", Opt, 2f, Mesa3,
                      model: Essentials + "rompe vientos_capucha.fbx",
                      targetWidth: 0.40f),  // chaqueta doblada; hoy mide 0,05, es la unica demasiado PEQUENA
            new Entry("O18", "bottle", Opt, 1f, Mesa3,
                      model: Essentials + "termo.fbx", targetWidth: 0.09f,
                      extraModels: new[] { Essentials + "soporte botella bici.fbx" }),
                      // Termo de bici con tapa, en su portabotella (2026-10-28): lo que pide la
                      // hoja, «botella sellada en portabotella compatible».
            new Entry("O19", "pannier", Opt, 3f, Mesa3,
                      model: Essentials + "alforja.fbx", targetWidth: 0.71f,
                      onlyForVehicle: "ebike"),
                      // «Solo se muestra para e-bike con portaequipajes compatible».

            // ---- Peligrosos ------------------------------------------------------------
            new Entry("H01", "helmet_strap", Bad, 30f, Mesa1,
                      model: Models + "df_g_helmet_01.fbx", hazardGroup: "helmet_integrity",
                      targetWidth: 0.29f),
                      // No hay casco con la correa cortada. El más parecido es este casco retro, que
                      // no trae correa de barbilla: «correa ... faltante», dice la hoja. Vive en el
                      // decorado del garaje, fuera de toda parada; Module01ArtEpp.Moves lo trae al
                      // mostrador de la ropa (2026-10-28). Pendiente de que el artista haga el bueno.
            new Entry("H02", "helmet_damaged", Bad, 30f, Mesa1,
                      model: Models + "casco 1.fbx", hazardGroup: "helmet_integrity"),
            new Entry("H03", "headphones", Bad, 20f, Mesa2,
                      model: Essentials + "diadema.fbx", hazardGroup: "auditory_occlusion",
                      targetWidth: 0.24f),
                      // Los audífonos de diadema que el artista entregó el 2026-10-27, tipo AirPods
                      // Max como pide la hoja. Los `audifonos` de antes quedan de decorado.
            new Entry("H13", "airpods", Bad, 20f, Mesa2,
                      model: Essentials + "audifonos ipod.fbx", hazardGroup: "auditory_occlusion",
                      targetWidth: 0.11f),
            new Entry("H04", "sandals", Bad, 15f, Mesa1,
                      model: Models + "Slippers.fbx", hazardGroup: "footwear_control",
                      targetWidth: 0.34f),
                      // Chanclas, no Crocs (cliente, 2026-11-19, 24:51): las `Slippers` azules del
                      // artista. Las colocó Daniel (f7a995dc) y Module01Meeting1122.AdoptDanielSlippers las hace EPP; `Crocs.fbx` sobra.
            new Entry("H06", "poncho", Bad, 20f, Mesa3,
                      model: ArtMaterials + "poncho h.fbx", hazardGroup: "loose_rainwear",
                      targetWidth: 1.00f),
            new Entry("H07", "glasses_damaged", Bad, 20f, Mesa1,
                      model: Module01DamagedGlasses.PrefabPath, hazardGroup: "visual_obstruction",
                      targetWidth: 0.17f),  // el ancho de las de O07
                      // Las gafas de seguridad de O07 con el material rayado (artista, 2026-10-28:
                      // «es un material»). El artista no las colocó: van a un hueco libre de su mesa.
            new Entry("H08", "mittens", Bad, 15f, Mesa2,
                      model: Essentials + "guante voluminoso.fbx", hazardGroup: "control_access",
                      targetWidth: 0.35f),
            new Entry("H09", "tote", Bad, 15f, Mesa3,
                      model: Models + "bolsa.fbx", hazardGroup: "unstable_carry", targetWidth: 0.22f),
                      // El artista la dejó el 2026-10-28 (c71f243) en el suelo delante de la mesa
                      // de la entrada, que es su parada. Hay otra copia idéntica en Materials/; se
                      // usa la de MODELADOS 3d, que es la que conserva el GUID que usa Garage.
            new Entry("H10", "umbrella", Bad, 30f, Mesa3,
                      model: Models + "sombrilla.fbx", hazardGroup: "one_hand_wind",
                      targetWidth: 0.67f),
            new Entry("H11", "drink", Bad, 20f, Mesa2,
                      model: Models + "Cafe.fbx", hazardGroup: "one_hand_drink",
                      targetWidth: 0.09f),
            new Entry("H12", "cap", Bad, 20f, Mesa1,
                      model: ArtMaterials + "gorra_.fbx", targetWidth: 0.30f,
                      hazardGroup: "helmet_substitution", substitutesFor: "helmet_ok"),
                      // «Peligrosa condicional»: «si se elige en lugar del casco». Junto al casco
                      // no resta.

            // ---- Neutral ---------------------------------------------------------------
            new Entry("N01", "cargo_handheld", Opt, 0f, Mesa2,
                      model: Models + "MobilePhone_01.fbx"),

            // Los 31 «P» (coderas, rodilleras, pantalones y zapatos de más, copias…) se fueron el
            // 2026-11-17: el cliente pidió en la reunión del 11-11 dejar solo los EPP del documento.
            // Sus ids siguen en Retired para limpiar la escena.
        };

        /// <summary>Los elementos que salieron del catálogo el 2026-11-17 (no están en la hoja del cliente).</summary>
        public static readonly string[] Retired =
        {
            "elbow_pads", "knee_pads", "flashlight", "snorkel", "sport_glasses", "work_vest", "work_goggles",
            "spare_red_light", "loose_padlock", "cable_lock", "damaged_cable_lock", "work_gloves", "latex_gloves",
            "fabric_gloves", "face_mask", "folded_jeans", "trousers_tech", "sneakers", "boots", "clothing_loose",
            "neck_scarf", "trousers_loose", "loose_laces", "old_headphones", "shower_slippers", "helmet_cracked",
            "vest_grey", "gloves_spare", "gloves_spare_2", "shoes_spare", "reflective_spare",
        };
    }
}
