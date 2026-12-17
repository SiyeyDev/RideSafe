using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using RideSafe.Module01.Editor;
using UnityEditor;
using UnityEngine;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// Afirma, contra los FBX de verdad, que cada perfil delinea piezas que existen y que el
    /// giro de cada zona las pone donde el aprendiz puede verlas.
    /// <para>
    /// <b>Cada FBX viene orientado a su manera</b>: la e-bike con el eje largo en X y el morro
    /// en la X baja, la patineta con el eje largo en Z y el morro en la Z alta. Desde que el aviso
    /// es el contorno de la pieza real, el giro decide si esa pieza se ve o queda de espaldas, y
    /// una tabla de giros compartida presentaba uno de los dos de espaldas.
    /// </para>
    /// <para>
    /// Por eso el invariante no se escribe como «el giro del patinete vale −90»: eso solo
    /// repetiría el número. Se escribe como lo que tiene que pasar —la pieza queda de cara al
    /// aprendiz— y se deriva de la geometría del FBX, así que una entrega que reexporte una
    /// malla girada lo rompe y avisa en vez de pasar en silencio.
    /// </para>
    /// </summary>
    public class VehiclePartsTests
    {
        private const string EbikePath = "Assets/_Project/Module01/Data/SO_VehicleProfile_Ebike.asset";
        private const string ScooterPath = "Assets/_Project/Module01/Data/SO_VehicleProfile_Escooter.asset";

        private const string Missing =
            "Corre el menu RideSafe > Modulo 1 > Montar el punto de exhibicion del vehiculo.";

        /// <summary>
        /// El aprendiz se planta en +Z y mira hacia −Z, así que lo que tiene delante es lo que
        /// cae en +Z. Y su derecha es −X —<c>LookRotation(-Z)</c> deja <c>right</c> en −X—, que
        /// es por donde vive el checklist: media pantalla a la derecha.
        /// </summary>
        private const float TowardLearner = 1f;

        private static VehicleProfileSO Profile(string path)
        {
            VehicleProfileSO profile = AssetDatabase.LoadAssetAtPath<VehicleProfileSO>(path);
            Assert.IsNotNull(profile, Missing);
            Assert.IsNotNull(profile.Model, "El perfil tiene que apuntar a su FBX.");
            return profile;
        }

        /// <summary>Caja de toda la malla en el espacio local de su raíz, como la calcula el montador.</summary>
        private static Bounds LocalBounds(GameObject model)
        {
            Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
            Assert.IsNotEmpty(renderers, $"'{model.name}' no tiene ningun renderer.");

            bool first = true;
            Bounds local = default;
            foreach (Renderer r in renderers)
            {
                Vector3 p = model.transform.InverseTransformPoint(r.bounds.center);
                if (first) { local = new Bounds(p, Vector3.zero); first = false; }
                else local.Encapsulate(p);
            }
            return local;
        }

        private static Transform Part(GameObject model, string partName)
        {
            Transform part = model.GetComponentsInChildren<Transform>(true)
                .FirstOrDefault(t => t != model.transform && t.name == partName);
            Assert.IsNotNull(part,
                $"'{model.name}' no tiene la pieza '{partName}' que declara su perfil. " +
                "Si una entrega de arte la renombro, hay que actualizar VehicleProfiles.");
            return part;
        }

        /// <summary>
        /// Dónde queda la pieza respecto al centro del vehículo, ya girado para esa zona. Es
        /// exactamente la cuenta que hace <c>VehicleStage.FaceYaw</c>: rotación local absoluta
        /// en Y, sin tocar al aprendiz.
        /// </summary>
        private static Vector3 OffsetAfterYaw(VehicleProfileSO profile, string partName, float yaw)
        {
            GameObject model = profile.Model;
            Bounds local = LocalBounds(model);
            Vector3 part = model.transform.InverseTransformPoint(
                Part(model, partName).GetComponent<Renderer>().bounds.center);

            return Quaternion.Euler(0f, yaw, 0f) * (part - local.center);
        }

        private static ZoneSO Zone(VehicleProfileSO profile, string zoneId)
        {
            ZoneSO zone = profile.InspectionZones.FirstOrDefault(z => z != null && z.ZoneId == zoneId);
            Assert.IsNotNull(zone, $"El perfil '{profile.name}' no recorre la zona '{zoneId}'.");
            return zone;
        }

        /// <summary>
        /// Lo primero que se rompe cuando llega un FBX nuevo: Daniel reexporta y una pieza
        /// cambia de nombre. El perfil se queda apuntando al nombre viejo, <c>FindPart</c> no la
        /// encuentra y ese punto cae al signo <b>sin que falle nada</b>: solo un warning en una
        /// consola que nadie lee. Esto lo convierte en rojo.
        /// </summary>
        [Test]
        public void Cada_pieza_que_declara_un_perfil_existe_en_su_malla_y_se_puede_delinear()
        {
            foreach (string path in new[] { EbikePath, ScooterPath })
            {
                VehicleProfileSO profile = Profile(path);
                // Con las piezas que llegan en su propio FBX (el display de la patineta), como en la escena.
                GameObject model = Object.Instantiate(profile.Model);
                try
                {
                    VehicleProfiles.AttachLooseParts(profile.VehicleContextValue, model.transform);
                    foreach (string itemId in PointIds)
                    foreach (string partName in profile.PartNamesFor(itemId))
                    {
                        Transform part = Part(model, partName);
                        Assert.IsTrue(part.gameObject.activeInHierarchy, $"'{partName}' está apagada: la sustituye una pieza suelta.");
                        MeshFilter filter = part.GetComponent<MeshFilter>();
                        Assert.IsNotNull(filter?.sharedMesh,
                            $"'{partName}' no tiene malla, asi que InspectionHighlight.Bind devolveria false " +
                            "y el punto se quedaria con el signo sin que nadie lo note.");
                    }
                }
                finally
                {
                    Object.DestroyImmediate(model);
                }
            }
        }

        private static readonly string[] PointIds =
        {
            "point_steering", "point_brakes", "point_lights", "point_wheels", "point_electrics",
            "point_deck",
        };

        /// <summary>
        /// La patineta llega despiezada en dos piezas anidadas: <c>Manubrio</c>
        /// (con <c>freno_iz</c>, <c>freno_de</c> y <c>llanta_delantera</c> dentro) y
        /// <c>cuerpo</c> (con <c>llanta_tracera</c> y <c>soporte</c>). Frenos y ruedas tienen
        /// dos piezas y se delinean las dos, como en la bici; la plataforma es el <c>cuerpo</c>.
        /// </summary>
        [Test]
        public void El_patinete_delinea_sus_piezas()
        {
            VehicleProfileSO scooter = Profile(ScooterPath);

            CollectionAssert.AreEqual(new[] { "Manubrio" }, scooter.PartNamesFor("point_steering"));
            CollectionAssert.AreEqual(new[] { "freno_de", "freno_iz" }, scooter.PartNamesFor("point_brakes"));
            // La trasera va entera, con su motor; la delantera, neumático y rin (reunión 09-12).
            CollectionAssert.AreEqual(new[] { "llanta_tracera", "neumatico", "aro" }, scooter.PartNamesFor("point_wheels"));
            CollectionAssert.IsEmpty(scooter.PartNamesFor("point_deck"), "La plataforma ya no se revisa (cliente, 2026-11-11).");
        }

        /// <summary>
        /// En la bici la transmisión se delinea en 'pedales', que es lo que trae su FBX, y al podio va
        /// la transmisión separada de Daniel (ef550e3, platos renombrados en dd507b51): cadena, platos y piñón.
        /// </summary>
        [Test]
        public void La_bici_delinea_su_transmision()
        {
            CollectionAssert.AreEqual(new[] { "pedales" }, Profile(EbikePath).PartNamesFor("point_drivetrain"));
            GameObject podium = Profile(EbikePath).PodiumModelFor("point_drivetrain");
            Assert.IsNotNull(podium, "La transmisión no lleva su modelo al podio.");
            string[] names = podium.GetComponentsInChildren<MeshFilter>(true).Select(f => f.name).ToArray();
            // El kit de arrastre entero: pedales y bielas, corona, cadena y piñón; sin el disco de
            // freno, que no es de la transmisión (cliente, 2026-11-19, 50:10-50:56).
            CollectionAssert.IsSubsetOf(new[] { "pedales", "cadena", "anilli_de_cadena", "plato_grande", "plato_pequeño" }, names);
            CollectionAssert.DoesNotContain(names, "freno_de_disco");
        }

        // ---- Revisión 24-11, T7: seis puntos, anclajes por pieza y contorno del podio ---------------

        private static VehicleProfiles.Definition Def(string suffix) =>
            VehicleProfiles.Definitions.First(d => d.AssetSuffix == suffix);

        [Test]
        public void La_transmision_delinea_en_el_podio_cadena_y_platos_sin_pedales()
        {
            IReadOnlyList<string> podium = Profile(EbikePath).PodiumOutlinePartsFor("point_drivetrain");
            CollectionAssert.IsSubsetOf(new[] { "cadena", "plato_grande", "plato_pequeño" }, podium);
            CollectionAssert.DoesNotContain(podium, "pedales", "en el podio se delinea el kit de arrastre, no las bielas");
            string[] names = Profile(EbikePath).PodiumModelFor("point_drivetrain")
                .GetComponentsInChildren<MeshFilter>(true).Select(f => f.name).ToArray();
            CollectionAssert.IsSubsetOf(podium, names, "el modelo del podio trae lo que se delinea");
        }

        [TestCase("point_brakes", true)]
        [TestCase("point_drivetrain", true)]
        [TestCase("point_steering", false)]
        [TestCase("point_electrics", false)]
        public void En_el_podio_se_delinea_solo_lo_declarado(string itemId, bool outlined) =>
            Assert.AreEqual(outlined, Profile(EbikePath).PodiumOutlinePartsFor(itemId).Count > 0);

        [Test]
        public void Los_frenos_de_la_patineta_siguen_delineando_sus_manetas_en_el_podio() =>
            CollectionAssert.AreEquivalent(new[] { "freno_de", "freno_iz" }, Profile(ScooterPath).PodiumOutlinePartsFor("point_brakes"));

        [Test]
        public void La_bici_tiene_anclajes_por_pieza()
        {
            IReadOnlyDictionary<string, Vector3> bike = Def("Ebike").MountOverrides;
            foreach (string point in new[] { "point_steering", "point_brakes", "point_electrics", "point_wheels", "point_drivetrain", "point_lights" })
            {
                Assert.IsTrue(bike.ContainsKey(point), point);
                Vector3 f = bike[point];
                Assert.That(f.x, Is.InRange(0f, 1f), point);
                Assert.That(f.y, Is.InRange(0f, 1f), point);
                Assert.That(f.z, Is.InRange(0f, 1f), point);
            }
        }

        /// <summary>
        /// Los mismos puntos en los dos vehículos (Charlie, 2026-12-05): la dirección en la unión del poste
        /// con el tubo de dirección y la presión en el lateral de la cubierta, como pide el documento 24-11.
        /// </summary>
        [Test]
        public void La_patineta_ancla_direccion_y_llantas_a_su_pieza()
        {
            IReadOnlyDictionary<string, Vector3> scooter = Def("Escooter").MountOverrides;
            foreach (string point in new[] { "point_steering", "point_wheels" })
                Assert.IsTrue(scooter.ContainsKey(point), point);
        }

        /// <summary>
        /// La caja de una pieza es la de su propia malla: el 'tenedor' lleva colgando la rueda, la luz y
        /// la pantalla, y con ellas el aro de la dirección flotaba en el aire sobre la rueda (captura de
        /// la Fase 2, 2026-12-04).
        /// </summary>
        [Test]
        public void La_caja_del_tenedor_no_incluye_la_rueda_que_cuelga_de_el()
        {
            Transform root = Profile(EbikePath).Model.transform;
            Transform fork = root.GetComponentsInChildren<Transform>(true).First(t => t.name == "tenedor");
            Transform wheel = root.GetComponentsInChildren<Transform>(true).First(t => t.name == "llanta_delantera");
            Assert.IsTrue(wheel.IsChildOf(fork), "el FBX cambió: la rueda ya no cuelga del tenedor");
            Bounds forkBox = Module01VehicleStaging.PartBounds(root, fork);
            Bounds wheelBox = Module01VehicleStaging.PartBounds(root, wheel);
            Assert.Less(forkBox.size.x, wheelBox.size.x * .8f, "la caja del tenedor abarca la rueda");
        }

        /// <summary>
        /// El aro de las ruedas va en el lateral de la cubierta, no entre los radios (captura de la Fase 2)
        /// ni arriba, bajo el portaequipaje (video 04-12). Que caiga sobre la goma lo pina
        /// <c>VehicleMountTests.Mount_queda_sobre_la_malla_de_su_pieza</c>.
        /// </summary>
        [TestCase("Ebike")]
        [TestCase("Escooter")]
        public void El_aro_de_las_ruedas_va_en_el_lateral_de_la_cubierta(string vehicle)
        {
            Vector3 f = Def(vehicle).MountOverrides["point_wheels"];
            Assert.Less(f.y, .9f, "arriba queda bajo el portaequipaje");
            Assert.AreEqual(1f, f.z, "del lado del aprendiz");
        }

        /// <summary>Revisión 24-11, T8 (05:04-06:28): frenos y eléctrico tenían la misma miniatura.</summary>
        [Test]
        public void Frenos_y_electrico_no_comparten_encuadre()
        {
            VehicleProfiles.Definition bike = Def("Ebike");
            PartShot? brakes = bike.ShotFor("point_brakes"), electrics = bike.ShotFor("point_electrics");
            Assert.IsTrue(brakes.HasValue && electrics.HasValue);
            CollectionAssert.AreNotEquivalent(brakes.Value.FocusParts, electrics.Value.FocusParts);
            Assert.AreNotEqual(brakes.Value.Yaw, electrics.Value.Yaw);
        }

        /// <summary>
        /// Video 04-12: dirección, llantas y luces seguían con la bici entera en el resumen. Cada
        /// comprobación con vista propia; la transmisión ya sale de cerca por tamaño.
        /// </summary>
        [Test]
        public void Cada_punto_de_la_ebike_tiene_encuadre_propio()
        {
            VehicleProfiles.Definition bike = Def("Ebike");
            string[] points = { "point_steering", "point_brakes", "point_electrics", "point_wheels", "point_lights" };
            foreach (string point in points)
                Assert.IsTrue(bike.ShotFor(point).HasValue, point);
            var keys = points.Select(p => { PartShot s = bike.ShotFor(p).Value; return $"{s.Yaw}|{string.Join(",", s.FocusParts)}"; }).ToArray();
            CollectionAssert.AllItemsAreUnique(keys, "dos miniaturas iguales");
            Assert.IsFalse(bike.ShotFor("point_drivetrain").HasValue, "la transmisión conserva su encuadre");
        }

        /// <summary>
        /// Video de la patineta del 2026-12-05: frenos y eléctrico salían con el mismo manubrio, y
        /// llantas y luces con la patineta entera. «Una maneta y un mando de encendido».
        /// </summary>
        [Test]
        public void Cada_punto_de_la_patineta_tiene_encuadre_propio()
        {
            VehicleProfiles.Definition scooter = Def("Escooter");
            string[] points = { "point_steering", "point_brakes", "point_electrics", "point_wheels", "point_lights" };
            foreach (string point in points)
                Assert.IsTrue(scooter.ShotFor(point).HasValue, point);
            var keys = points.Select(p => { PartShot s = scooter.ShotFor(p).Value; return $"{s.Yaw}|{string.Join(",", s.FocusParts)}"; }).ToArray();
            CollectionAssert.AllItemsAreUnique(keys, "dos miniaturas iguales");
        }

        /// <summary>
        /// Los frenos de la patineta van al podio con el manubrio de arriba, como los de la bici
        /// (cliente, 2026-11-19): sin ruedas, y con las manetas que se delinean.
        /// </summary>
        [Test]
        public void Los_frenos_de_la_patineta_van_al_podio_con_el_manubrio()
        {
            GameObject podium = Profile(ScooterPath).PodiumModelFor("point_brakes");
            Assert.IsNotNull(podium, "La patineta no declara modelo del podio para los frenos.");
            string[] names = podium.GetComponentsInChildren<MeshFilter>(true).Select(f => f.name).ToArray();
            CollectionAssert.IsSubsetOf(new[] { "manubrio", "freno_de", "freno_iz" }, names);
            CollectionAssert.DoesNotContain(names, "neumatico", "Al podio de los frenos no van las ruedas.");
        }

        /// <summary>
        /// Luces y eléctrico: desde ef550e3 (Daniel, 2026-11-18) el FBX trae luz trasera y display, y
        /// lo eléctrico es el display, no las direccionales.
        /// </summary>
        [Test]
        public void El_patinete_ensena_sus_piezas_de_luces_y_electrico()
        {
            VehicleProfileSO scooter = Profile(ScooterPath);

            CollectionAssert.AreEqual(new[] { "luz_freontal", "luz_trasera" }, scooter.PartNamesFor("point_lights"));
            // El display suelto de Daniel (f9ba0230); el «display» del FBX era una caja de botones.
            CollectionAssert.AreEqual(new[] { "Display_scooter" }, scooter.PartNamesFor("point_electrics"));
        }

        /// <summary>
        /// Las luces se revisan de costado, como las llantas: desde atrás no se ve la delantera
        /// (PO, 2026-11-06).
        /// </summary>
        [TestCase(EbikePath)]
        [TestCase(ScooterPath)]
        public void Las_luces_se_revisan_desde_donde_se_revisan_las_llantas(string path)
        {
            VehicleProfileSO profile = Profile(path);
            Assert.AreEqual(profile.YawFor(Zone(profile, "wheels")), profile.YawFor(Zone(profile, "visibility")));
        }

        /// <summary>
        /// La e-bike nueva (2026-10-21) llega con las piezas que faltaban para revisar: los cinco
        /// puntos tienen pieza, y frenos, ruedas y luces tienen dos (Cindy: delinear las dos).
        /// Ya no hay <c>manubrio</c>: la dirección es el <c>tenedor</c>, horquilla y manubrio.
        /// La rueda de atrás va primera porque es la que lleva la esfera y la que el giro de la
        /// zona de llantas deja fuera del checklist.
        /// </summary>
        [Test]
        public void La_bici_delinea_los_cinco_puntos_con_sus_piezas()
        {
            VehicleProfileSO ebike = Profile(EbikePath);

            CollectionAssert.AreEqual(new[] { "tenedor" }, ebike.PartNamesFor("point_steering"));
            CollectionAssert.AreEqual(new[] { "freno_de", "freno_iz" }, ebike.PartNamesFor("point_brakes"));
            // Solo las llantas, sin rines ni radios (cliente, 2026-11-11). La trasera primero: es la que
            // el giro deja fuera del checklist, y el aro va en su lateral (revisión 24-11, T7).
            CollectionAssert.AreEqual(new[] { "rueda_tracera1", "caucho" }, ebike.PartNamesFor("point_wheels"));
            CollectionAssert.AreEqual(new[] { "luz_delantera", "luz_tracera" }, ebike.PartNamesFor("point_lights"));
            CollectionAssert.AreEqual(new[] { "pantalla", "display" }, ebike.PartNamesFor("point_electrics"));
        }

        /// <summary>
        /// Las llantas de la bici son más grandes que la rueda de la que cuelgan: si un FBX nuevo
        /// cambia los nombres, se delinearía el rin y no la llanta sin que nada fallara.
        /// </summary>
        [Test]
        public void Las_llantas_de_la_bici_rodean_a_su_rueda()
        {
            GameObject model = Profile(EbikePath).Model;
            foreach ((string tire, string wheel) in new[] { ("caucho", "llanta_delantera"), ("rueda_tracera1", "rueda_tracera") })
            {
                Mesh tireMesh = model.GetComponentsInChildren<MeshFilter>(true).Single(f => f.name == tire).sharedMesh;
                Mesh wheelMesh = model.GetComponentsInChildren<MeshFilter>(true).Single(f => f.name == wheel).sharedMesh;
                Assert.Greater(tireMesh.bounds.size.y, wheelMesh.bounds.size.y, $"{tire} no rodea a {wheel}");
            }
        }

        /// <summary>
        /// Los frenos de la bici van al podio con el manubrio entero (frenos.fbx) y en él se delinean
        /// solo las manetas, que se llaman igual que en la bici: solas, el borde del podio las tapa
        /// (captura 2026-11-18). Las manetas están separadas en los dos vehículos.
        /// </summary>
        [Test]
        public void Los_frenos_de_la_bici_van_al_podio_con_el_manubrio()
        {
            GameObject podium = Profile(EbikePath).PodiumModelFor("point_brakes");
            Assert.IsNotNull(podium, "La bici no declara modelo del podio para los frenos.");
            string[] names = podium.GetComponentsInChildren<MeshFilter>(true).Select(f => f.name).ToArray();
            foreach (string lever in Profile(EbikePath).PartNamesFor("point_brakes"))
                CollectionAssert.Contains(names, lever, "El modelo del podio no trae la maneta " + lever);
            Assert.IsTrue(podium.GetComponentsInChildren<MeshRenderer>(true).All(r => r.sharedMaterials.All(m => m != null && m.name == "e_bike")),
                "frenos.fbx sin el material de la bici: sale gris en el podio.");
            foreach (string path in new[] { EbikePath, ScooterPath })
            {
                string[] meshes = Profile(path).Model.GetComponentsInChildren<MeshFilter>(true).Select(f => f.name).ToArray();
                CollectionAssert.IsSubsetOf(new[] { "freno_de", "freno_iz" }, meshes, path + ": las manetas no están separadas.");
            }
        }

        /// <summary>
        /// El vehículo arranca de costado, no de frente: de frente no se ve bien (cliente,
        /// 2026-11-19, 33:34). Es el mismo giro de las llantas, así que el vehículo ya no gira
        /// entre zonas.
        /// </summary>
        [TestCase(EbikePath)]
        [TestCase(ScooterPath)]
        public void El_manubrio_se_revisa_de_costado_como_las_llantas(string path)
        {
            VehicleProfileSO profile = Profile(path);
            Assert.AreEqual(profile.YawFor(Zone(profile, "wheels")), profile.YawFor(Zone(profile, "cockpit")));
        }

        /// <summary>
        /// Y en la zona de llantas, la rueda que se delinea tiene que caer a la <b>izquierda</b>
        /// del aprendiz —X positiva del mundo—, porque su derecha se la come el checklist.
        /// <para>
        /// Esto ya pasó con la bici: a 180° la rueda trasera quedaba detrás de la lista y el
        /// clic chocaba con la fila «Frenos» en vez de llegar a la rueda. El test pasaba igual
        /// —el clic iba bien antes del contorno— y lo cazó una captura. Ahora es rojo.
        /// </para>
        /// </summary>
        [Test]
        public void El_giro_de_la_zona_de_llantas_deja_la_rueda_fuera_del_checklist()
        {
            foreach (string path in new[] { EbikePath, ScooterPath })
            {
                VehicleProfileSO profile = Profile(path);
                float yaw = profile.YawFor(Zone(profile, "wheels"));
                Vector3 offset = OffsetAfterYaw(profile, profile.PartNameFor("point_wheels"), yaw);

                Assert.Greater(offset.x, 0f,
                    $"'{profile.name}' gira {yaw:F0}° en la zona de llantas y deja la rueda a " +
                    $"x={offset.x:F2}: cae por la derecha, debajo del checklist.");
            }
        }

        /// <summary>
        /// Cada FBX viene orientado a su manera —la bici con el eje largo en X y el morro en la
        /// X baja, el scooter de 2026-10-26 con el eje largo en <b>Z</b> y el morro en la Z alta—,
        /// así que la tabla de giros es por vehículo. Si alguien la unifica, alguno de los
        /// invariantes de arriba deja de cumplirse; esto lo dice con el motivo delante.
        /// </summary>
        [Test]
        public void Cada_vehiculo_tiene_su_tabla_de_giros()
        {
            VehicleProfileSO ebike = Profile(EbikePath);
            VehicleProfileSO scooter = Profile(ScooterPath);

            List<string> iguales = new List<string>();
            foreach (string zoneId in new[] { "cockpit", "wheels", "visibility" })
            {
                float a = ebike.YawFor(Zone(ebike, zoneId));
                float b = scooter.YawFor(Zone(scooter, zoneId));
                if (Mathf.Approximately(a, b))
                    iguales.Add($"{zoneId}={a:F0}°");
            }

            CollectionAssert.IsEmpty(iguales,
                "Los dos FBX no estan orientados igual: cada zona necesita su giro por vehiculo. " +
                "Zonas con el giro compartido: " + string.Join(", ", iguales));
        }

    }
}
