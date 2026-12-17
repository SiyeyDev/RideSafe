using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using RideSafe.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace RideSafe.Module01.Tests
{
    // Exercise the saved scene through screen-space raycasts, never Accept/StartWithDefaults/onClick.Invoke.
    public class Module01SliceTests
    {
        private const string ResultPath = "Temp/ridesafe-playmode.txt";
        private readonly List<string> _problems = new List<string>();

        /// <summary>
        /// Sufijo de las capturas, para que la corrida del patinete no sobrescriba la evidencia
        /// de la bici. Las dos recorren las mismas seis zonas y capturan con los mismos
        /// nombres: sin esto, la ultima en correr se queda con los PNG y la otra queda sin
        /// revisar aunque su test diga verde.
        /// </summary>
        private string _captureTag = string.Empty;

        /// <summary>El nombre que dijo la ficha de cada elemento, para comparar con su tarjeta en la revisión.</summary>
        private readonly Dictionary<string, string> _fichaNames = new Dictionary<string, string>();

        private Module01Director _director;
        private ItemInspector _inspector;
        private Module01Binding _binding;
        private Camera _camera;

        [OneTimeSetUp] public void StartReport() => System.IO.File.WriteAllText(ResultPath, "PLAYMODE RUNNING\n");
        [OneTimeTearDown] public void EndReport() => System.IO.File.AppendAllText(ResultPath, "PLAYMODE DONE\n");
        [UnitySetUp] public IEnumerator SetUp()
        {
            LogAssert.ignoreFailingMessages = true;
            // El recorrido mide paneles en el mismo fotograma en que se abren o cierran: sin las
            // transiciones de la gramática G7, que tienen sus propios tests (ModuleUIMotionTests).
            ModuleUI.InstantTransitions = true;
            _problems.Clear();
            _captureTag = string.Empty;
            Application.logMessageReceived += Collect;
            SceneManager.LoadScene("RideSafe_Garaje_v5");
            yield return null; yield return null;

            _director = Object.FindAnyObjectByType<Module01Director>();
            _inspector = Object.FindAnyObjectByType<ItemInspector>();
            _binding = Object.FindAnyObjectByType<Module01Binding>();
            _camera = GameObject.Find("Desktop Camera").GetComponent<Camera>();
        }
        [UnityTearDown] public IEnumerator TearDown()
        {
            Application.logMessageReceived -= Collect;
            LogAssert.ignoreFailingMessages = false;
            ModuleUI.InstantTransitions = false;
            var r = TestContext.CurrentContext.Result;
            // La traza va al archivo porque la recarga de dominio al salir de PlayMode se lleva
            // los callbacks del TestRunnerApi: sin esto solo queda el mensaje, sin linea culpable.
            System.IO.File.AppendAllText(ResultPath, $"{r.Outcome.Status}  {TestContext.CurrentContext.Test.Name}\n{r.Message}\n{r.StackTrace}\n");
            // Aquí y no en el finally de Demo: si la demostración falla, el runner no lo ejecuta y
            // la grabadora seguía guardando un JPG por frame en los tests siguientes (timeouts, 2026-11-19).
            _demo = false;
            var recorder = GameObject.Find("DemoRecorder");
            if (recorder != null) Object.Destroy(recorder);
            yield return null;
        }
        [UnityTest] public IEnumerator El_modulo_recorre_de_la_primera_zona_al_reporte_final()
        { yield return RunFlow(false, true); }
        [UnityTest] public IEnumerator Rechazar_el_casco_correcto_lo_reporta_como_omision_critica()
        { yield return RunFlow(true, false); }

        /// <summary>
        /// El patinete recorre sus seis zonas enteras, no solo se enciende.
        /// <para>
        /// Hasta el 2026-10-14 el unico test del patinete se quedaba justo despues del
        /// onboarding: afirmaba que el director usaba su perfil y que la bici quedaba apagada, y
        /// ahi terminaba. Con el patinete en malla unica eso bastaba, porque no habia nada mas
        /// que comprobar: sus cinco puntos caian todos al signo. Desde que llega despiezado y
        /// delinea tres piezas, lo que hay que afirmar es el recorrido: que el contorno cuelga
        /// de la pieza correcta, que el signo se calla donde hay contorno, que la esfera
        /// clicable se muda encima de lo que brilla, y que el giro de cada zona deja eso
        /// mirando al aprendiz. Todo eso lo hace ya <see cref="AssertInspectionCues"/> leyendo
        /// el perfil, asi que el patinete solo necesitaba que alguien lo recorriera.
        /// </para>
        /// </summary>
        [UnityTest] public IEnumerator El_patinete_recorre_sus_zonas_y_delinea_sus_piezas()
        { yield return RunFlow(false, true, "escooter"); }

        /// <summary>
        /// No es un test: graba el recorrido completo con la patineta para enseñarlo (Charlie,
        /// 2026-11-18). Va al ritmo de una persona —espera a que acabe cada voz y deja leer antes de
        /// cada clic— y deja un fotograma por frame con su instante real, y cuándo suena cada audio,
        /// en <see cref="DemoFolder"/>. El mp4 lo arma ffmpeg. Solo corre si se pide por su nombre.
        /// </summary>
        [UnityTest, Explicit, Timeout(1800000)] public IEnumerator Demo_video_patinete_completo()
        { yield return Demo("escooter"); }

        /// <summary>Igual con la bici: frenos con el manubrio, transmisión y display en el podio (2026-11-19).</summary>
        [UnityTest, Explicit, Timeout(1800000)] public IEnumerator Demo_video_bici_completo()
        { yield return Demo("ebike"); }

        /// <summary>
        /// El camino del fallo (cliente, 2026-11-19, 53:16): sin el casco, «Intentémoslo de nuevo» y
        /// vuelta a la primera parada de EPP. Va en <c>demo/fallo</c>.
        /// </summary>
        [UnityTest, Explicit, Timeout(1800000)] public IEnumerator Demo_video_fallo_sin_casco()
        { yield return Demo("escooter", omitHelmet: true, folder: "fallo"); }

        private IEnumerator Demo(string vehicle, bool omitHelmet = false, string folder = null)
        {
            _demo = true;
            // El video muestra lo que ve el aprendiz: con los fundidos entre pantallas (PO,
            // 2026-12-04). El SetUp los apagó para las pruebas que miden en el mismo fotograma.
            ModuleUI.InstantTransitions = false;
            _demoVehicle = folder ?? vehicle;
            var recorder = new GameObject("DemoRecorder").AddComponent<DemoRecorder>();
            try
            {
                yield return RunFlow(omitHelmet, true, vehicle);
                yield return DemoPause();
                float until = Time.realtimeSinceStartup + 3f;
                while (Time.realtimeSinceStartup < until) yield return null;
            }
            finally
            {
                _demo = false;
                Object.Destroy(recorder.gameObject);
            }
        }

        /// <summary>Docs/verification no va a git. Una carpeta por vehículo.</summary>
        private static string DemoFolder => System.IO.Path.GetFullPath("Docs/verification/demo/" + _demoVehicle);
        private static string _demoVehicle = "escooter";
        private static bool _demo;

        /// <summary>Antes de cada clic de la demostración: que acabe la voz y un respiro para leer.</summary>
        private static IEnumerator DemoPause()
        {
            // 1,2 s seguidos sin ningún audio, no solo uno: entre dos líneas de una misma voz hay
            // 0,4 s de silencio, y con eso el clic cortaba la segunda (la mecánica con el control).
            float limit = Time.realtimeSinceStartup + 40f, quiet = 0f, last = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup < limit && quiet < 1.2f)
            {
                yield return null;
                float now = Time.realtimeSinceStartup;
                bool sounding = Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None)
                    .Any(a => a.isPlaying && a.clip != null && !a.loop);
                quiet = sounding ? 0f : quiet + (now - last);
                last = now;
            }
            // Una pieza del vehículo en el podio: que se vea moverse (Excel 11-13) antes de seguir.
            var inspector = Object.FindAnyObjectByType<ItemInspector>();
            bool part = inspector != null && inspector.Current != null && inspector.Current.ItemId.StartsWith("point_");
            float until = Time.realtimeSinceStartup + (part ? 4f : .6f);
            while (Time.realtimeSinceStartup < until) yield return null;
        }

        /// <summary>Un JPG por frame con su instante real, y el principio y el fin de cada audio.</summary>
        private class DemoRecorder : MonoBehaviour
        {
            private float _t0;
            private int _n;
            private System.IO.StreamWriter _frames, _audio;
            private readonly Dictionary<AudioSource, (AudioClip Clip, bool Playing)> _seen = new Dictionary<AudioSource, (AudioClip, bool)>();

            private void Start()
            {
                if (System.IO.Directory.Exists(DemoFolder)) System.IO.Directory.Delete(DemoFolder, true);
                System.IO.Directory.CreateDirectory(DemoFolder);
                _frames = new System.IO.StreamWriter(DemoFolder + "/frames.txt");
                _audio = new System.IO.StreamWriter(DemoFolder + "/audio.txt");
                _t0 = Time.realtimeSinceStartup;
                StartCoroutine(Loop());
            }

            private IEnumerator Loop()
            {
                while (true)
                {
                    yield return null;
                    float t = Time.realtimeSinceStartup - _t0;
                    CaptureCamera($"{DemoFolder}/f{_n:D6}.jpg", 1280, 720);
                    _frames.WriteLine($"{_n} {t:F3}");
                    _n++;
                    foreach (AudioSource a in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
                    {
                        bool playing = a.isPlaying && a.clip != null;
                        _seen.TryGetValue(a, out var before);
                        if (before.Playing && (!playing || before.Clip != a.clip))
                            _audio.WriteLine($"stop\t{t:F3}\t{before.Clip.name}");
                        if (playing && (!before.Playing || before.Clip != a.clip))
                            _audio.WriteLine($"start\t{t:F3}\t{a.clip.name}\t{a.volume:F2}\t{ClipPath(a.clip)}");
                        _seen[a] = (a.clip, playing);
                    }
                }
            }

            /// <summary>
            /// La ruta real del clip que sonó: el mismo nombre existe en English/ y Español/, y antes de
            /// elegir idioma suena el inglés. El montaje (Docs/tools/make_demo_video.sh) usa esta ruta y no adivina.
            /// </summary>
            private static string ClipPath(AudioClip clip)
            {
#if UNITY_EDITOR
                return UnityEditor.AssetDatabase.GetAssetPath(clip);
#else
                return string.Empty;
#endif
            }

            private void OnDestroy()
            {
                _frames?.Close();
                _audio?.Close();
            }
        }

        /// <summary>
        /// Elegir patinete en el módulo 0 tiene que llegar hasta el perfil que usa el
        /// director y hasta la malla que se ve en el garaje. Con un solo perfil
        /// serializado esto pasaba en silencio: el aprendiz elegía patinete y revisaba
        /// la bici.
        /// </summary>
        [UnityTest] public IEnumerator Elegir_patinete_usa_su_perfil_y_deja_la_bici_apagada()
        {
            var experience = Object.FindAnyObjectByType<Module01Experience>();
            Assert.IsNotNull(experience, "La escena cargada no tiene Module01Experience. Escena activa: "
                + SceneManager.GetActiveScene().name + ", raices="
                + string.Join(", ", SceneManager.GetActiveScene().GetRootGameObjects().Select(g => g.name)));

            // Se pulsa la tarjeta del patinete en el panel de verdad, no se inyecta el valor.
            yield return Onboarding("escooter", subtitles: true);

            yield return WaitFor(() => _binding.Module.gameObject.activeInHierarchy
                                    && _binding.Module.Current == "Orientation", "Entrada al garaje", 8);
            yield return Press(_binding.Module.Get<RectTransform>("Orientation"), "StartButton");

            Assert.IsNotNull(_director.SelectedVehicle, "El director se quedo sin perfil de vehiculo.");
            Assert.AreEqual("escooter", _director.SelectedVehicle.VehicleContextValue,
                "Elegir patinete dejo al director con el perfil de la bici.");

            GameObject bike = FindIncludingInactive("ebike");
            GameObject scooter = FindIncludingInactive("E_Scooter");
            Assert.IsNotNull(scooter, "La escena no tiene una malla llamada 'E_Scooter'.");
            Assert.IsNotNull(bike, "La escena no tiene una malla llamada 'ebike'.");
            Assert.IsTrue(scooter.activeInHierarchy, "El patinete elegido tiene que verse.");
            Assert.IsFalse(bike.activeInHierarchy, "La bici tiene que quedar apagada al elegir patinete.");

            CollectionAssert.IsEmpty(_problems, string.Join("\n", _problems));
        }

        /// <summary>
        /// Un canvas de world space se ordena por profundidad con la geometria, asi que
        /// cualquier malla mas cercana lo atraviesa: el video salia detras de un objeto y las
        /// esferas del vehiculo perforaban el reporte. La UI va en su propia camara de overlay.
        /// </summary>
        [UnityTest] public IEnumerator La_interfaz_se_dibuja_por_encima_del_mundo()
        {
            int uiMask = 1 << LayerMask.NameToLayer("UI");
            var main = _camera;
            Assert.AreEqual(CameraRenderType.Base, main.GetUniversalAdditionalCameraData().renderType);
            Assert.AreEqual(0, main.cullingMask & uiMask,
                "La camara principal sigue dibujando la capa UI: la geometria la va a atravesar.");

            var stack = main.GetUniversalAdditionalCameraData().cameraStack;
            Assert.AreEqual(1, stack.Count, "Falta la camara de overlay de la UI en el stack.");
            var uiCam = stack[0];
            Assert.AreEqual(CameraRenderType.Overlay, uiCam.GetUniversalAdditionalCameraData().renderType);
            Assert.AreEqual(uiMask, uiCam.cullingMask, "La camara de UI debe dibujar solo la capa UI.");
            Assert.AreEqual(main.transform, uiCam.transform.parent,
                "Comparten transform: si no, la UI se despega de donde mira el jugador.");

            // El reporte y el video son los que tienen que quedar siempre delante.
            foreach (string panel in new[] { "Comparison", "Explanation" })
                Assert.AreEqual(LayerMask.NameToLayer("UI"),
                    _binding.Module.Get<RectTransform>(panel).gameObject.layer,
                    $"El panel {panel} no esta en la capa UI.");

            // El inspector se queda fuera a proposito: su popup va detras del modelo que gira.
            var inspectorCanvas = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .First(c => c.name == "ItemInspectorCanvas");
            Assert.AreNotEqual(LayerMask.NameToLayer("UI"), inspectorCanvas.gameObject.layer,
                "El canvas del inspector no debe ir en la capa UI: taparia el objeto.");
            yield return null;
        }


        /// <summary>
        /// La lista de «Mi Elección» crece con lo que el aprendiz haya aceptado, y la sección
        /// personal tiene 11 elementos: todos son aceptables, aunque aceptar los equivocados
        /// reste. Con el botón clavado en un sitio fijo, medido, <b>a partir de 7 filas la
        /// lista se le echaba encima</b>. Este test llena la lista a tope y exige que siga
        /// quedando por debajo.
        /// </summary>
        [UnityTest] public IEnumerator El_panel_de_seleccion_no_se_come_el_boton_con_la_lista_llena()
        {
            var comparison = _binding.Comparison;
            Assert.IsNotNull(comparison, "La escena no tiene ComparisonView.");
            // El modulo 0 sigue en pantalla en este test aislado -no se ha recorrido nada- y su
            // boton Comenzar se cruzaria con las filas. En el juego nunca coinciden.
            foreach (var otro in Object.FindObjectsByType<ModuleUI>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                if (otro != _binding.Module) otro.gameObject.SetActive(false);

            var panel = _binding.Module.Get<RectTransform>("Comparison");
            _binding.Module.gameObject.SetActive(true);
            panel.gameObject.SetActive(true);

            var boton = Module01Experience.Find<Button>(panel, "ExplainButton");
            Assert.IsNotNull(boton, "Sin ExplainButton no hay nada que comprobar.");
            comparison.KeepBelow((RectTransform)boton.transform, 24f);

            var filas = Enumerable.Range(0, 11)
                .Select(i => new ComparisonEntry(ItemStatus.Selected, "Elemento de prueba numero " + i))
                .ToList();

            comparison.SetSingleList("Mi Elección", "nota", filas);
            yield return null;
            Canvas.ForceUpdateCanvases();
            yield return null;

            var columna = (RectTransform)comparison.transform.Find("LeftColumn");
            Assert.IsNotNull(columna);
            float abajoDeLaLista = columna.anchoredPosition.y - columna.rect.height;
            float arribaDelBoton = ((RectTransform)boton.transform).anchoredPosition.y;

            Assert.LessOrEqual(arribaDelBoton, abajoDeLaLista + .01f,
                "Con " + filas.Count + " filas la lista llega a y=" + abajoDeLaLista.ToString("F0")
                + " y el boton esta en y=" + arribaDelBoton.ToString("F0") + ": se solapan.");

            yield return Capture("panel-seleccion-lleno");
            AssertTextIsLegible("panel de seleccion lleno");
            DumpTexts("panel de seleccion lleno");
        }

        private IEnumerator RunFlow(bool omitHelmet, bool subtitles, string vehicleId = "ebike")
        {
            _captureTag = vehicleId == "ebike" ? string.Empty : "-" + vehicleId;
            // Solo las Base: la del stack de URP que dibuja la capa UI por encima no es un
            // rig aparte, y lo que este assert vigila es que no haya dos rigs encendidos.
            var gameCameras = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)
                .Where(c => c.enabled && c.cameraType == CameraType.Game)
                .Where(c => c.GetUniversalAdditionalCameraData().renderType
                            == UnityEngine.Rendering.Universal.CameraRenderType.Base).ToArray();
            Assert.AreEqual(1, gameCameras.Length,
                "Debe haber una sola camara de juego en modo PC. Activas: "
                + string.Join(", ", gameCameras.Select(c => Path(c.transform) + " [escena " + c.gameObject.scene.name + "]")));
            Assert.Greater(_camera.transform.position.z, 6.6f, "El jugador debe empezar fuera del garaje.");
            // La que mueve el módulo: por nombre hay dos, la del garaje y la de la misma casa en el
            // barrio de Daniel, y GameObject.Find devolvía una u otra según la corrida.
            var door = Field<Transform>(Object.FindAnyObjectByType<Module01Experience>(), "_door");
            var tourForFade = Object.FindAnyObjectByType<GuidedTour>();
            var fade = Field<CanvasGroup>(tourForFade, "_fade");
            Assert.IsNotNull(fade);
            int blackTeleports = 0;
            tourForFade.ZoneReached += _ => { Assert.GreaterOrEqual(fade.alpha, .99f, "La camara salto sin pantalla negra"); blackTeleports++; };
            Vector3 closed = door.position;
            Vector3 outside = _camera.transform.position;
            yield return Onboarding(vehicleId, subtitles);
            yield return WaitFor(() => _binding.Module.gameObject.activeInHierarchy && _binding.Module.Current == "Orientation", "Entrada al garaje", 8);
            Assert.Greater(Vector3.Distance(door.position, closed), 1, "La puerta no se abrio.");
            Assert.Greater(Vector3.Distance(_camera.transform.position, outside), 2, "No hubo teletransporte al interior.");
            foreach (var renderer in door.GetComponentsInChildren<Renderer>())
                Assert.Greater(renderer.bounds.min.y, 2.1f, "La puerta aun bloquea la altura de paso");
            Assert.IsFalse(fade.blocksRaycasts, "El fade sigue interceptando clics");
            yield return Press(_binding.Module.Get<RectTransform>("Orientation"), "StartButton");

            // El recorrido tiene que ser el del vehiculo elegido, sea cual sea.
            Assert.IsNotNull(_director.SelectedVehicle, "El director se quedo sin perfil de vehiculo.");
            Assert.AreEqual(Object.FindAnyObjectByType<Module01Experience>().Context.Get(Module01Context.VehicleKey),
                _director.SelectedVehicle.VehicleContextValue, "El director no usa el vehiculo elegido.");

            SelectionReport personal = null, vehicle = null;
            _director.PersonalSectionCompleted += r => personal = r;
            _director.VehicleSectionCompleted += r => vehicle = r;
            // Las zonas NO se escriben a mano: se derivan de lo que el director va a recorrer
            // -el catalogo primero, el perfil del vehiculo despues-. Escritas a mano, el dia que
            // se anadio la estacion de pantalones el test se quedo esperando 'load' mientras el
            // recorrido estaba en 'trousers', y el fallo apuntaba a un sitio que no era.
            Module01CatalogSO catalogo = Field<Module01CatalogSO>(_director, "_catalog");
            Assert.IsNotNull(catalogo, "El director se quedo sin catalogo.");
            // El vehículo es una sola parada con todos sus puntos (reunión 09-12: todos los aros de una
            // vez); lleva el id de su primera zona.
            string[] zones = catalogo.Zones.Select(z => z.ZoneId)
                .Concat(new[] { _director.SelectedVehicle.InspectionZones[0].ZoneId })
                .ToArray();
            Assert.That(zones, Is.EquivalentTo(zones.Distinct()), "Hay zonas repetidas en el recorrido.");
            string[] vehicleZones = _director.SelectedVehicle.InspectionZones.Select(z => z.ZoneId).ToArray();
            // Cliente, 2026-11-11: la patineta revisa lo mismo que la bici menos el kit de arrastre.
            if (vehicleId == "escooter")
                CollectionAssert.AreEqual(new[] { "cockpit", "wheels", "visibility" }, vehicleZones,
                    "La patineta: lo de la bici menos la transmisión, y sin plataforma.");
            else
                CollectionAssert.AreEqual(new[] { "cockpit", "wheels", "drivetrain", "visibility" }, vehicleZones,
                    "La bici suma la transmisión.");
            // Revisión 24-11, Fase 2: capturas del checkpoint en el recorrido real de la bici.
            bool phase2Shots = !omitHelmet && vehicleId == "ebike";
            int vehiclePoints = _director.SelectedVehicle.InspectionZones.Sum(z => z.Items.Count);
            int vehicleAnswered = 0;
            bool partialShot = false;
            foreach (string zoneId in zones)
            {
                yield return WaitFor(() => _director.CurrentZone != null && _director.CurrentZone.ZoneId == zoneId && Object.FindAnyObjectByType<Module01Experience>().Phase == "Choosing" && Field<CanvasGroup>(Object.FindAnyObjectByType<GuidedTour>(), "_fade").alpha == 0, "Llegada a " + zoneId);
                var tour = Object.FindAnyObjectByType<GuidedTour>();
                // En las zonas del vehiculo el aprendiz NO viaja: se queda en el punto unico de
                // exhibicion y es el vehiculo el que gira, que es lo que pidio la reunion. Antes
                // este test exigia una ancla por zona tambien ahi, que es justo el recorrido
                // alrededor de la moto que se quiso quitar.
                bool singleViewpoint = _director.InVehicleSection && tour.HasAnchor(Module01Director.VehicleAnchorId);
                string expected = singleViewpoint ? "anchor_" + Module01Director.VehicleAnchorId : "anchor_" + zoneId;
                var anchor = GameObject.Find(expected).transform;
                Assert.Less(Vector3.Distance(_camera.transform.position, anchor.position), .05f,
                    "La camara no alcanzo " + expected + " en la zona " + zoneId);
                Assert.Less(Quaternion.Angle(_camera.transform.rotation, anchor.rotation), 1);
                if (_director.InVehicleSection)
                    AssertInspectionHeader(zoneId);
                else
                    AssertVisible(_binding.Sidebar.GetComponentsInChildren<TMP_Text>().First(t => t.name == "Title").rectTransform);
                // «Estación anterior» solo donde hay a dónde volver (Cindy, 2026-10-21): no en la
                // primera estación de los EPP —no se vuelve al módulo 0— ni en la primera del
                // vehículo —los EPP ya se enviaron—. Ahí no hacía nada.
                bool firstOfSection = zoneId == zones[0] || zoneId == _director.SelectedVehicle.InspectionZones[0].ZoneId;
                var previous = _binding.Module.GetComponentsInChildren<Button>(true).First(b => b.name == "PreviousZoneButton");
                Assert.AreEqual(!firstOfSection, previous.gameObject.activeInHierarchy, "Estacion anterior visible en " + zoneId);
                if (zoneId == zones[1])
                {
                    string here = zoneId;
                    yield return Press(_binding.Module.transform, "PreviousZoneButton");
                    yield return WaitFor(() => _director.CurrentZone.ZoneId == zones[0] && Object.FindAnyObjectByType<Module01Experience>().Phase == "Choosing", "Estacion anterior vuelve a " + zones[0]);
                    // Revisión 24-11, T9: la instrucción de EPP no vuelve al regresar a la primera parada.
                    Assert.IsFalse(Field<GameObject>(Object.FindAnyObjectByType<Module01Experience>(), "_instruction").activeInHierarchy,
                        "La instrucción de EPP volvió al regresar a " + zones[0]);
                    yield return Press(_binding.Module.transform, "NextZoneButton");
                    yield return WaitFor(() => _director.CurrentZone.ZoneId == here && Object.FindAnyObjectByType<Module01Experience>().Phase == "Choosing" && Field<CanvasGroup>(Object.FindAnyObjectByType<GuidedTour>(), "_fade").alpha == 0, "De vuelta en " + here);
                }
                // El checklist con filas ya dentro: es donde el texto largo en espanol se
                // apretaba contra la nota al pie, y eso hay que mirarlo, no solo medirlo.
                // Abierto: la franja de cada fila tiene que envolver su nombre, también los de dos
                // líneas (PO, 2026-10-28).
                if (zoneId == catalogo.Zones.Last().ZoneId)
                {
                    _binding.PreparationList.SetCollapsed(false);
                    yield return null; yield return null;
                    AssertRowsHoldTheirText(_binding.Sidebar.transform);
                    yield return Capture("checklist");
                    _binding.PreparationList.SetCollapsed(true);
                    yield return null;
                }
                // Una captura por estacion personal: desde el 2026-10-14 cada una vive en un
                // mueble distinto del garaje, y que se vean despejadas no lo dice ningun
                // assert -el arte llega sin colliders, asi que el raycast miente-.
                if (!_director.InVehicleSection) yield return Capture("estacion-" + zoneId);
                AssertTextIsLegible("zona " + zoneId);
                DumpTexts("zona " + zoneId);
                if (_director.InVehicleSection)
                {
                    // El vehiculo gira al entrar en la zona; el contorno cuelga de su malla, asi
                    // que medir antes de que pare es medir un fotograma a medio camino.
                    var stage = Object.FindAnyObjectByType<VehicleStage>();
                    if (stage != null) yield return WaitFor(() => !stage.IsTurning, "El vehiculo deja de girar en " + zoneId);
                    AssertInspectionCues(zoneId, vehicleId);
                    AssertSubtitlesClearVehicle(stage);
                    if (phase2Shots && zoneId == vehicleZones[0])
                        yield return CapturePhase2Focus();
                    // Las dos piezas que hoy se delinean: el tren delantero en cockpit y la
                    // rueda en wheels. El casco invertido se abre en las aristas duras y eso no
                    // lo dice ningun assert, hay que mirarlo.
                    yield return Capture("vehiculo-todos-los-aros");
                    // Todos los puntos a la vez, y un aro en cada llanta y en cada luz (reunión 09-12).
                    Assert.AreEqual(vehiclePoints, _director.CurrentZone.Items.Count, "El vehículo no enseña todos sus puntos a la vez");
                    foreach (string twin in VehicleStage.RingPerPart)
                    {
                        var marker = Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsSortMode.None)
                            .Single(e => e.ItemId == twin).GetComponent<InspectionMarker>();
                        Assert.AreEqual(1, marker.Echoes.Count, twin + ": un aro por pieza");
                        Assert.IsTrue(marker.Echoes[0].gameObject.activeInHierarchy, twin + ": el segundo aro no se ve");
                        Assert.Greater(Vector3.Distance(marker.Echoes[0].position, marker.SignPosition), .3f, twin + ": los dos aros en la misma pieza");
                    }
                }
                var experience = Object.FindAnyObjectByType<Module01Experience>();
                AssertStationNavigation(experience, zoneId);
                // El encabezado del vehículo es sección + progreso (G4): se ve con o sin subtítulos.
                // La instrucción de los EPP sigue la preferencia de subtítulos.
                // Revisión 24-11, T9: en los EPP la instrucción sale una sola vez, en la primera parada.
                bool instructionHere = _director.InVehicleSection || (subtitles && zoneId == zones[0]);
                Assert.AreEqual(instructionHere, Field<GameObject>(experience, "_instruction").activeInHierarchy,
                    _director.InVehicleSection ? "El encabezado de inspección no se ve"
                    : zoneId == zones[0] ? "La instrucción de EPP no sale en la primera parada" : "Cartel persistente en " + zoneId);
                // One extra per table so the report shows every status: an optional item («No
                // necesario») in the clean run, a hazard («Incorrecto») in the one that is already
                // critical for the missing helmet.
                SafetyItemCategory extraCategory = omitHelmet ? SafetyItemCategory.Inappropriate : SafetyItemCategory.Optional;
                SafetyItemSO extra = _director.InVehicleSection ? null
                    : _director.CurrentZone.Items.FirstOrDefault(i => i.Category == extraCategory);
                foreach (var item in _director.CurrentZone.Items)
                {
                    var entity = Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsSortMode.None).Single(e => e.ItemId == item.ItemId);
                    yield return ClickWorld(entity);
                    Assert.IsTrue(_inspector.IsPresenting, "No abre el inspector: " + item.ItemId);
                    var label = Field<TMP_Text>(_inspector, "_nameLabel");
                    AssertVisible(label.rectTransform);
                    Assert.IsFalse(string.IsNullOrWhiteSpace(label.text));
                    Assert.IsFalse(label.text.StartsWith("M1/") && !PendienteDeTraducir(item.ItemId),
                        "Nombre sin traducir: " + label.text);
                    _fichaNames[item.ItemId] = label.text;
                    var stage = Field<Transform>(_inspector, "_stage");
                    Assert.Greater(stage.childCount, 0, "No aparece el modelo");
                    var model = stage.GetChild(0);
                    // Lo que aparece es un objeto con volumen, o el aro pendiente de los puntos
                    // del vehiculo que no tienen pieza (T4). Lo que NO puede aparecer es una
                    // esfera blanca, ni el pedestal vacio.
                    bool solido = model.GetComponentsInChildren<Renderer>().Any(r => r.enabled);
                    Texture aroPendiente = MarkerTextures.For(MarkerStyles.For(MarkerState.Pending));
                    bool signo = model.GetComponentsInChildren<UnityEngine.UI.RawImage>().Any(i => i.enabled && i.texture == aroPendiente);
                    Assert.IsTrue(solido || signo, "El pedestal no ensena nada para " + item.ItemId);
                    Assert.IsFalse(model.GetComponentsInChildren<MeshFilter>()
                        .Any(mf => mf.sharedMesh != null && mf.sharedMesh.name.StartsWith("Sphere")),
                        "Esfera blanca en el pedestal: " + item.ItemId);
                    // Gira el conjunto, salvo la dirección: esa va y vuelve sobre su eje (Excel 11-13).
                    Transform moving = item.ItemId == "point_steering" && model.childCount > 0 ? model.GetChild(0) : model;
                    Quaternion before = moving.rotation;
                    yield return new WaitForSeconds(.15f);
                    if (solido)
                        Assert.Greater(Quaternion.Angle(before, moving.rotation), 1, "El EPP no gira: " + item.ItemId);
                    else
                        Assert.AreEqual(0f, Quaternion.Angle(before, model.rotation), .01f,
                            "El signo no debe girar: es texto plano y se quedaria de canto.");
                    AssertPedestalClearsPopup();
                    AssertModelClearsName();
                    AssertHudDoesNotOverlap();
                    AssertTextIsLegible("inspeccionando " + item.ItemId);
                    DumpTexts("inspeccionando " + item.ItemId);
                    var asked = Field<TMP_Text>(_inspector, "_questionLabel");
                    Assert.IsNotEmpty(asked.text, "El popup pregunta en blanco en " + item.ItemId);
                    Assert.IsFalse(asked.text.StartsWith("M1/"), "Pregunta sin traducir: " + asked.text);
                    if (PendienteDeTraducir(item.ItemId))
                        Assert.IsTrue(label.text.StartsWith("M1/"),
                            item.ItemId + " ya esta traducido: quitalo de PendienteDeTraducir.");
                    if (!omitHelmet && item.ItemId == "helmet_ok") yield return Capture("inspector");
                    // La prueba de que el pedestal ya no fabrica esferas blancas: un punto con
                    // pieza real y otro sin ella. Ningun assert ensena como queda.
                    // Cada pieza del vehículo en el podio: si sale de frente, de qué tamaño (reunión 09-12).
                    if (!omitHelmet && _director.InVehicleSection) yield return Capture("pedestal-" + item.ItemId);
                    SafetyItemCategory category = item.CategoryIn(_director.Jurisdiction);
                    bool take = category == SafetyItemCategory.Core || category == SafetyItemCategory.ConditionDependent;
                    if (item.ItemId == "helmet_ok" && omitHelmet) take = false;
                    if (item == extra) take = true;
                    // Foco (Cindy, 2026-10-23): con un punto abierto todo se oscurece menos el popup y
                    // el pedestal. Desde el 2026-10-26 también en las mesas de EPP. Al responder se apaga.
                    var focus = Object.FindAnyObjectByType<FocusDome>();
                    Assert.IsNotNull(focus, "La escena no tiene la burbuja de foco");
                    Assert.IsTrue(focus.IsOn, "Foco con " + item.ItemId + ": deberia oscurecer");
                    var button = Field<Button>(_inspector, take ? "_acceptButton" : "_declineButton");
                    AssertOnBrand(button);
                    var fx = Object.FindAnyObjectByType<ExamFeedback>();
                    Assert.IsNotNull(fx, "La escena no tiene ExamFeedback");
                    GameObject fxBefore = fx.LastSpawned;
                    yield return ClickGraphic(button.GetComponent<RectTransform>());
                    Assert.IsFalse(_inspector.IsPresenting, "El boton no cerro el inspector");
                    Assert.IsFalse(focus.IsOn, "Al responder, el foco se apaga");
                    Assert.AreEqual(take, _binding.PreparationList.Contains(item.ItemId));
                    // Elegir no juzga (revision 24-11, T6b): ni chulito ni particulas, elija o no. La X
                    // de reprobar sigue; la confirmacion es el SFX neutro y la haptica.
                    Assert.AreSame(fxBefore, fx.LastSpawned, "Salio un efecto al responder " + item.ItemId);
                    Assert.AreEqual(zoneId, _director.CurrentZone.ZoneId, "La zona avanzo antes de pulsar continuar");
                    if (_director.InVehicleSection)
                        vehicleAnswered++;
                }
                if (phase2Shots && _director.InVehicleSection)
                {
                    // Al responder, la burbuja de foco se apaga con fundido: se espera a que acabe.
                    var dome = Object.FindAnyObjectByType<FocusDome>();
                    yield return WaitFor(() => dome.CurrentAlpha < .001f, "La burbuja de foco se apaga");
                    if (!partialShot && vehicleAnswered >= 2 && vehicleAnswered < vehiclePoints)
                    {
                        partialShot = true;
                        yield return Capture("f2-3-revisados-" + vehicleAnswered);
                    }
                    if (vehicleAnswered == vehiclePoints)
                        yield return Capture("f2-4-todos-revisados");
                }
                AssertHudDoesNotOverlap();   // ahora sin presentar: vuelven navegacion e instruccion
                yield return Press(_binding.Module.transform, "NextZoneButton");
                // Las ultimas de cada seccion, derivadas como las zonas: escritas a mano ('load',
                // 'visibility') quedaron viejas con las tres mesas del Excel y el test dejo de
                // llegar a la revision.
                if (zoneId == catalogo.Zones.Last().ZoneId)
                {
                    Assert.AreEqual("ReviewChoices", _binding.Module.Current);
                    Assert.IsNull(personal, "Feedback antes del envio");
                    // Una tarjeta por lo elegido, sin icono: la revisión no adelanta la respuesta.
                    CardGrid review = _binding.Module.Get<CardGrid>("ReviewChoices");
                    Assert.AreEqual(_binding.PreparationList.Count, review.Cards.Count, "Una tarjeta por elemento elegido");
                    Assert.IsFalse(review.Cards.Any(c => c.ShowsStatus), "La revisión no califica");
                    // Revisión 24-11 (03:10): «Pantalones ceñidos al cuerpo» en la ficha y en la lista. Cada
                    // tarjeta dice lo mismo que dijo la ficha de su elemento, y los pantalones están.
                    Assert.IsTrue(review.Cards.Any(c => c.ItemId == "trousers_fitted"), "Los pantalones ceñidos no salen en la revisión");
                    foreach (ItemCard card in review.Cards.Where(c => _fichaNames.ContainsKey(c.ItemId)))
                        Assert.AreEqual(_fichaNames[card.ItemId], card.Name, "La tarjeta de " + card.ItemId + " no dice lo de su ficha");
                    if (_demo)
                    {
                        // En el video se recorre la lista entera, para que se lean todas las tarjetas.
                        ScrollRect scroll = _binding.Module.Get<RectTransform>("ReviewChoices").GetComponentInChildren<ScrollRect>();
                        if (scroll != null)
                        {
                            yield return DemoPause();
                            for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / 4f)
                            {
                                scroll.verticalNormalizedPosition = 1f - t;
                                yield return null;
                            }
                            scroll.verticalNormalizedPosition = 0f;
                            float until = Time.realtimeSinceStartup + 1.5f;
                            while (Time.realtimeSinceStartup < until) yield return null;
                        }
                    }
                    yield return Press(_binding.Module.Get<RectTransform>("ReviewChoices"), "ConfirmButton");
                    Assert.IsNotNull(personal);
                    Assert.AreEqual(omitHelmet, personal.HasCriticalProblem);
                    yield return ReviewAndVideo();
                    if (omitHelmet)
                    {
                        // Sin el casco se reprueba (2026-11-04): tras el video no hay felicitación,
                        // se vuelve a la primera parada de EPP, y ahí acaba este caso.
                        var flow = Object.FindAnyObjectByType<Module01Experience>();
                        Assert.AreNotEqual("Congrats", flow.Phase, "Reprobado no se felicita.");
                        // Se dice que no pasó y por qué, y se repite al pulsar (2026-11-18).
                        Assert.AreEqual("Retry", flow.Phase, "Reprobado sin mensaje.");
                        RectTransform retry = _binding.Module.Get<RectTransform>(Module01Experience.AchievementPanel);
                        Assert.IsFalse(retry.GetComponentsInChildren<Image>(true).First(i => i.name == "Award").gameObject.activeSelf,
                            "El premio no va en el panel de reprobado.");
                        AssertFeedback(Object.FindAnyObjectByType<ExamFeedback>(), null, "CrossFX", "WrongExam_SFX", "reprobado");
                        yield return Capture("reprobado-epp");
                        AssertTextIsLegible("reprobado");
                        yield return Press(retry, "ContinueButton");
                        yield return WaitFor(() => flow.Phase == "Choosing" && !_director.InVehicleSection,
                            "Vuelta a la primera parada de EPP", 15);
                        Assert.AreEqual(catalogo.Zones.First().ZoneId, _director.CurrentZone.ZoneId);
                        yield break;
                    }
                }
                if (_director.InVehicleSection && zoneId == zones.Last())
                {
                    // Reunión 09-12: el vehículo también pasa por «enviar», con una tarjeta por punto revisado.
                    Assert.AreEqual("ReviewChoices", _binding.Module.Current, "El vehículo no pide enviar");
                    Assert.IsNull(vehicle, "Feedback del vehículo antes del envío");
                    CardGrid review = _binding.Module.Get<CardGrid>("ReviewChoices");
                    Assert.AreEqual(Object.FindAnyObjectByType<ZoneRunner>().Ledger.Selected.Count, review.Cards.Count, "Una tarjeta por punto revisado");
                    Assert.IsTrue(review.Cards.All(c => c.Picture != null), "Cada punto lleva el render del vehículo");
                    TMP_Text reviewTitle = _binding.Module.Get<RectTransform>("ReviewChoices").GetComponentsInChildren<TMP_Text>(true).First(t => t.name == "Title");
                    Assert.AreEqual(UIText.Resolve("M1/VehicleReviewChoices_Title"), reviewTitle.text);
                    Button keepInspecting = Module01Experience.Find<Button>(_binding.Module.Get<RectTransform>("ReviewChoices"), "KeepChoosingButton");
                    Assert.AreEqual(UIText.Resolve("M1/KeepInspecting"), keepInspecting.GetComponentInChildren<TMP_Text>(true).text);
                    yield return Capture("enviar-vehiculo");
                    // «Seguir revisando» vuelve al vehículo con los ✓ puestos: se quedan siempre (reunión 09-12).
                    yield return Press(_binding.Module.Get<RectTransform>("ReviewChoices"), "KeepChoosingButton");
                    yield return WaitFor(() => Object.FindAnyObjectByType<Module01Experience>().Phase == "Choosing", "De vuelta al vehículo");
                    foreach (SafetyItemSO point in _director.CurrentZone.Items)
                    {
                        var marker = Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsSortMode.None)
                            .Single(e => e.ItemId == point.ItemId).GetComponent<InspectionMarker>();
                        Assert.IsTrue(marker.IsResolved && marker.IsVisible, point.ItemId + ": el ✓ se borró al volver");
                        foreach (Transform echo in marker.Echoes)
                            Assert.IsTrue(echo.gameObject.activeInHierarchy, point.ItemId + ": el ✓ de la otra pieza no se ve");
                    }
                    yield return Capture("vehiculo-todos-revisados");
                    yield return Press(_binding.Module.transform, "NextZoneButton");
                    Assert.AreEqual("ReviewChoices", _binding.Module.Current);
                    yield return Press(_binding.Module.Get<RectTransform>("ReviewChoices"), "ConfirmButton");
                    // Desde el 2026-11-11: la revisión del vehículo en tarjetas con su render, el video y el
                    // cierre del módulo. Ni decisión ni resumen general.
                    Assert.IsNotNull(vehicle);
                    bool drivetrainGraded = vehicle.CoreSelected.Concat(vehicle.CoreOmitted).Contains("point_drivetrain");
                    Assert.AreEqual(vehicleId == "ebike", drivetrainGraded,
                        "La transmisión se revisa en la bici y en la patineta no existe.");
                    yield return ReviewAndVideo();
                }
            }
            yield return WaitFor(() => _director.IsFinished, "Cierre del módulo");
            Assert.AreEqual(Module01Experience.AchievementPanel, _binding.Module.Current);
            RectTransform achievement = _binding.Module.Get<RectTransform>(Module01Experience.AchievementPanel);
            AssertVisible(achievement.GetComponentsInChildren<Image>().First(i => i.name == "Award").rectTransform);
            // La tarjeta final solo dice el estado (revisión 24-11, 06:48); el repaso sigue en la voz.
            TMP_Text finalBody = achievement.GetComponentsInChildren<TMP_Text>(true).First(t => t.name == "Body");
            Assert.AreEqual(UIText.Resolve("M1/Complete_Status"), finalBody.text, "La tarjeta final repite el repaso.");
            Assert.IsFalse(achievement.GetComponentsInChildren<TMP_Text>(true).First(t => t.name == "ModuleTag").gameObject.activeSelf,
                "«Módulo 1» repetido en la etiqueta de la tarjeta final.");
            Assert.IsFalse(achievement.GetComponentsInChildren<RectTransform>(true).First(t => t.name == Module01Experience.ModuleDotName).gameObject.activeSelf,
                "El punto coral de la etiqueta se queda suelto sobre el título.");
            yield return null;
            yield return Capture(omitHelmet ? "cierre-modulo-sin-casco" : "cierre-modulo");
            AssertTextIsLegible("cierre del módulo");
            Button toModule2 = achievement.GetComponentsInChildren<Button>().Single(b => b.name == "ContinueButton");
            AssertWhollyOnScreen(toModule2.GetComponent<RectTransform>());
            bool continued = false;
            Object.FindAnyObjectByType<Module01Experience>().onContinueToModule2.AddListener(() => continued = true);
            yield return Press(achievement, "ContinueButton");
            Assert.IsTrue(continued, "«Continuar al módulo 2» no llegó al evento");
            // 4 y no 6: tres saltos a las estaciones de protección personal y UNO al punto de
            // exhibición del vehículo. Las otras dos zonas del vehículo ya no mueven al
            // aprendiz —gira el vehículo, que es lo que pidió la reunión—, así que exigir seis
            // saltos sería exigir justamente el recorrido alrededor de la moto que se quitó.
            // Lo que sigue guardado, y es lo que importa, es que CADA salto que sí ocurre pasa
            // con la pantalla en negro; eso se comprueba arriba, en ZoneReached.
            Assert.GreaterOrEqual(blackTeleports, 4, "No se probaron todos los cambios de zona con fade");
            CollectionAssert.IsEmpty(_problems, string.Join("\n", _problems));
        }
        /// <summary>
        /// En la inspección del vehículo no hay checklist completo: el encabezado «INSPECCIÓN
        /// PREOPERACIONAL · nn / NN» y su barra (gramática G4 y G10; revisión 24-11, 05:04–06:28).
        /// </summary>
        private void AssertInspectionHeader(string zoneId)
        {
            Assert.IsFalse(_binding.Sidebar.activeInHierarchy, "Checklist completo durante la inspección en " + zoneId);
            var experience = Object.FindAnyObjectByType<Module01Experience>();
            GameObject header = Field<GameObject>(experience, "_instruction");
            Assert.IsTrue(header.activeInHierarchy, "Sin encabezado de inspección en " + zoneId);
            StringAssert.Contains(UIText.Resolve(Module01Experience.VehicleSectionTitleKey), Field<TMP_Text>(experience, "_instructionText").text);
            int total = _director.SelectedVehicle.InspectionZones.Sum(z => z.Items.Count);
            TMP_Text counter = header.GetComponentsInChildren<TMP_Text>(true).First(t => t.name == Module01Experience.InspectionCounterName);
            StringAssert.EndsWith(" / " + total.ToString("00"), counter.text, "El total del contador es el del vehículo");
            InspectionProgressBar bar = header.GetComponentInChildren<InspectionProgressBar>(true);
            Assert.IsNotNull(bar, "Sin barra de progreso en el encabezado");
            Assert.AreEqual(total, bar.SegmentCount);
            Assert.AreEqual(int.Parse(counter.text.Substring(0, 2)), bar.FilledSegments, "Contador y barra cuentan lo mismo");
        }

        /// <summary>
        /// Tras «enviar», el puntaje de la sección y luego el veredicto (reunión 09-12: enviar → video →
        /// puntaje → aprobó o no). El botón del puntaje ya no abre el video: lleva al veredicto.
        /// </summary>
        private IEnumerator ScoreThenVerdict()
        {
            yield return WaitFor(() => _binding.Module.Current == "Comparison", "Tras el video, el puntaje", 5);
            yield return null;   // the frame (Enclose) and the note follow the list in LateUpdate
            AssertTextIsLegible("reporte de seccion");
            AssertReportLayout("reporte de seccion");
            DumpTexts("reporte de seccion");
            if (_director.InVehicleSection)
                Assert.IsTrue(_binding.Comparison.Entries.All(e => e.Image != null),
                    "Cada punto del vehículo lleva su render en la tarjeta.");
            Button next = Module01Experience.Find<Button>(_binding.Comparison.transform, "ExplainButton");
            Assert.AreEqual(UIText.Resolve("M1/Continue"), next.GetComponentInChildren<TMP_Text>(true).text, "El botón del puntaje lleva al veredicto");
            // Lo tapaba la mesa (reunión 09-12): se dibuja por encima de la geometría.
            Assert.AreEqual((int)UnityEngine.Rendering.CompareFunction.Always,
                next.targetGraphic.materialForRendering.GetInt("unity_GUIZTestMode"), "El botón del puntaje se esconde tras la mesa");
            yield return Capture(_director.InVehicleSection ? "reporte-vehiculo" : "reporte-epp");
            yield return Press(_binding.Comparison.transform, "ExplainButton");
            yield return PassCongrats();
        }

        private IEnumerator ReviewAndVideo()
        {
            // Reunión 09-12: tras «enviar» va directo el video.
            Assert.AreEqual("Explanation", _binding.Module.Current, "Tras enviar va el video");
            var video = _binding.Module.GetComponentInChildren<UnityEngine.Video.VideoPlayer>();
            Assert.IsNotNull(video);
            // Cada vehículo tiene su video de revisión (PO, 2026-10-27).
            if (_director.InVehicleSection)
                Assert.AreSame(_director.SelectedVehicle.ExplanationVideo, video.clip,
                    "La revisión del vehículo tiene que ser la de " + _director.SelectedVehicle.name);
            // O arranca, o el propio modulo se rinde y abre la puerta. Las dos salidas son
            // legitimas y las dos dejan seguir el recorrido.
            yield return WaitFor(() => (video.isPlaying && video.frame > 0) || _binding.Explanation.CanContinue,
                () => $"Ni arranco el video ni se desbloqueo Continuar: clip={(video.clip == null ? "null" : video.clip.name)} "
                    + $"prepared={video.isPrepared} playing={video.isPlaying} paused={video.isPaused} frame={video.frame} "
                    + $"foco={Application.isFocused}", 25);

            AssertVisible(_binding.Explanation.VideoSurface.rectTransform);
            Assert.IsNotNull(_binding.Explanation.VideoSurface.texture);
            // Despues de que el video arranque, no antes: esta comprobacion fuerza la
            // reconstruccion de todos los canvas y la malla de cada texto.
            AssertTextIsLegible("pantalla de video");
            DumpTexts("pantalla de video");
            // Con sus colores, sin el azul del RawImage encima (PO, 2026-10-28).
            if (video.isPlaying)
            {
                yield return new WaitForSeconds(1f);
                yield return Capture(_director.InVehicleSection ? "video-vehiculo" : "video-epp");
                // Con el video la música se pausa (Charlie, 2026-11-19).
                var music = Object.FindAnyObjectByType<BackgroundMusic>().GetComponent<AudioSource>();
                Assert.IsFalse(music.isPlaying, "La música sigue sonando durante el video.");
            }

            if (!video.isPlaying)
            {
                // El VideoPlayer de este equipo devuelve playing=false y paused=true en el mismo
                // fotograma de Play(), sin error ni excepcion, con el clip preparado y la
                // RenderTexture creada. Medido y descartado: la salida de audio, el modo de
                // render, Run In Background, y el estado de pausa previo. Es del entorno —una
                // corrida de PlayMode sin el Editor en primer plano— y no del modulo.
                //
                // Lo que SI se puede afirmar aqui, y es lo que importa, es que el modulo abre la
                // puerta solo cuando el video no arranca. Sin eso el aprendiz se quedaria
                // encerrado, y eso si seria un fallo del producto.
                Assert.IsTrue(_binding.Explanation.CanContinue,
                    "El video no arranco Y Continuar siguio bloqueado: el aprendiz se queda encerrado.");
                Debug.LogWarning("[test] El video no arranco en este entorno, asi que no se comprueba ni la "
                                 + "reproduccion ni el candado. La valvula de seguridad si se comprobo. "
                                 + "Hay que mirar el video a mano o en el visor.");
                yield return Press(_binding.Explanation.transform, "ContinueButton");
                yield return ScoreThenVerdict();
                yield break;
            }

            yield return Press(_binding.Explanation.transform, "PauseButton");
            Assert.IsFalse(video.isPlaying);
            yield return Press(_binding.Explanation.transform, "ReplayButton");
            yield return WaitFor(() => video.isPlaying, "Repetir video");

            // La reunion pidio que no se pueda saltar el video. Antes este test pulsaba
            // Continuar a mitad y seguia, que es justo lo que ya no debe poder hacerse.
            //
            // No se intenta pulsarlo: Press() exige que el boton este habilitado, y aqui lo
            // que se afirma es precisamente que NO lo esta. Se comprueba sobre el propio
            // Selectable, que es lo que decide si el clic llega a alguna parte.
            Assert.IsFalse(_binding.Explanation.CanContinue,
                "Se puede continuar con el video a medias: el boton deberia estar apagado.");
            var continueButton = _binding.Explanation.GetComponentsInChildren<Button>(true)
                .First(b => b.name == "ContinueButton");
            Assert.IsFalse(continueButton.IsInteractable(),
                "ContinueButton sigue activo con el video a medias.");
            Assert.AreEqual("Explanation", _binding.Module.Current);

            // Se salta al final en vez de esperar el clip entero: lo que se comprueba es que
            // la puerta se abre al terminar, no cuanto dura el archivo de prueba.
            if (!_demo) video.time = System.Math.Max(0d, video.length - .25d);
            yield return WaitFor(() => _binding.Explanation.CanContinue,
                () => $"El video acabo y Continuar sigue apagado: time={video.time:F2} length={video.length:F2} playing={video.isPlaying}",
                20);
            // Acabado el video, la música vuelve.
            var musicAfter = Object.FindAnyObjectByType<BackgroundMusic>().GetComponent<AudioSource>();
            yield return WaitFor(() => musicAfter.isPlaying, "La música no vuelve después del video", 2);
            yield return Press(_binding.Explanation.transform, "ContinueButton");
            yield return ScoreThenVerdict();
        }

        /// <summary>
        /// Aprobada la sección, tras el video sale la felicitación en vez del cuadro (cliente,
        /// 2026-11-11); reprobada, se repite sin ella. Se pulsa su botón como lo haría el aprendiz.
        /// </summary>
        private IEnumerator PassCongrats()
        {
            var experience = Object.FindAnyObjectByType<Module01Experience>();
            // Aprobada la inspección, el cierre del módulo es la única felicitación (8:57).
            if (_director.IsFinished)
                Assert.AreEqual("Finished", experience.Phase, "Tras el video del vehículo va directo el cierre del módulo.");
            if (experience.Phase != "Congrats")
                yield break;
            Assert.AreEqual(Module01Experience.AchievementPanel, _binding.Module.Current);
            RectTransform panel = _binding.Module.Get<RectTransform>(Module01Experience.AchievementPanel);
            // Bajo «¡Felicitaciones!», el puntaje frente al total de la hoja, en porcentaje (reunión 09-12).
            TMP_Text body = panel.GetComponentsInChildren<TMP_Text>(true).First(t => t.name == "Body");
            StringAssert.Contains(_director.PersonalScore.Percent.ToString(), body.text, "Sin el porcentaje bajo la felicitación");
            StringAssert.Contains(Mathf.RoundToInt(_director.PersonalScore.EssentialApplicable).ToString(), body.text, "Sin el total de la hoja");
            Assert.IsFalse(body.text.Contains("{"), "Formato sin rellenar: " + body.text);
            Assert.IsFalse(panel.GetComponentsInChildren<Image>(true).First(i => i.name == "Award").gameObject.activeSelf,
                "La insignia es del cierre del módulo, no de cada sección.");
            yield return Capture(_director.InVehicleSection ? "felicitacion-vehiculo" : "felicitacion-epp");
            AssertTextIsLegible("felicitación");
            AssertCardBelowLogo(experience, panel);
            yield return Press(panel, "ContinueButton");
        }
        /// <summary>
        /// Entra al módulo 1 pulsando Begin, nunca llamando a StartWithDefaults: ese atajo apagaba
        /// todos los ModuleUI y por eso la escena pudo tener dos PF_Module00_UI superpuestos sin
        /// que ningún test se enterara.
        /// <para>
        /// Recorre siempre las cinco pantallas de verdad, que es como está configurada la escena
        /// (<c>_quickStart</c> vacío). Ningún test escribe en la escena: inyectar un asset de
        /// parámetros la dejaba sucia y la tarea previa del propio Test Framework reventaba con
        /// "cannot be used during play mode" en la corrida siguiente.
        /// </para>
        /// </summary>
        private IEnumerator Onboarding(string vehicle, bool subtitles)
        {
            var experience = Object.FindAnyObjectByType<Module01Experience>();
            var onboardings = Object.FindObjectsByType<ModuleUI>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(m => m != _binding.Module).ToArray();
            Assert.AreEqual(1, onboardings.Length,
                "La escena tiene " + onboardings.Length + " UI de onboarding. Dos copias superpuestas dejan el Welcome encendido al pulsar Begin.");
            var onboarding = onboardings[0];
            Assert.IsTrue(onboarding.gameObject.activeInHierarchy, "El UI del modulo 0 esta apagado; Begin no se puede pulsar.");

            // El interruptor es el propio campo de la escena: asignado = atajo con parametros,
            // vacio = las cinco pantallas del modulo 0. El test lo LEE, nunca lo escribe: inyectar
            // un asset dejaba la escena sucia y la tarea previa del Test Framework reventaba con
            // "cannot be used during play mode" en la corrida siguiente.
            var quickStart = Field<Module00SettingsSO>(experience, "_quickStart");
            if (quickStart != null)
                Assert.Ignore($"La escena entra por el atajo ('{quickStart.Vehicle}'), asi que no se "
                    + $"puede elegir '{vehicle}' ni los subtitulos. Vacia _quickStart en "
                    + "Module01Experience para correr el recorrido completo.");

            var welcome = onboarding.Get<RectTransform>("Welcome");
            yield return WaitFor(() => onboarding.Current == "Welcome", "Welcome visible");
            Transform hint = GameObject.Find("--- UI ---").transform.Find("Bienvenida_Mando");
            Assert.IsNotNull(hint, "Falta el mando de la bienvenida en la escena.");
            // Begin debajo del logo del portón, no entre el símbolo y la palabra (cliente, 2026-11-19).
            yield return Capture("bienvenida-begin");
            yield return Press(welcome, "BeginButton");
            Assert.IsFalse(welcome.gameObject.activeInHierarchy, "El panel Welcome sigue encendido despues de Begin.");
            // Tras Iniciar: la bienvenida hablada y el mando derecho con el gatillo (2026-11-18).
            yield return WaitFor(() => hint.GetComponentsInChildren<Renderer>().Any(r => r.enabled), "El mando se ve tras Iniciar", 3);
            yield return null;
            yield return Capture("bienvenida-gatillo");
            // Y se anima: el gatillo brilla (bloque de propiedades) y se aprieta (alguna pieza gira).
            Transform[] parts = hint.GetComponentsInChildren<Transform>();
            Quaternion[] before = parts.Select(p => p.localRotation).ToArray();
            float waited = 0f;
            bool moved = false;
            // En la demostración no: grabar cada fotograma baja el ritmo y esto ya lo cubre el test normal.
            while (!_demo && !moved && waited < 2f)
            {
                yield return null;
                waited += Time.unscaledDeltaTime;
                moved = parts.Where((p, i) => p != null && Quaternion.Angle(p.localRotation, before[i]) > 1f).Any();
            }
            Assert.IsTrue(_demo || moved, "El mando de la bienvenida está quieto: no se ve apretar el gatillo.");
            Assert.IsTrue(hint.GetComponentsInChildren<Renderer>().Any(r => r.HasPropertyBlock()), "El gatillo no brilla.");
            // La música sigue sonando, pero baja mientras habla la bienvenida (Charlie, 2026-11-19).
            var music = Object.FindAnyObjectByType<BackgroundMusic>();
            Assert.IsNotNull(music, "Falta la música de fondo en la escena.");
            var musicSource = music.GetComponent<AudioSource>();
            Assert.IsNotNull(musicSource.clip, "La música de fondo no tiene pista.");
            Assert.IsTrue(musicSource.isPlaying, "La música de fondo no suena.");
            yield return WaitFor(() => musicSource.volume <= music.DuckedVolume + .001f,
                () => $"La música no baja con la voz de bienvenida: volumen={musicSource.volume:F3}", 3);

            Assert.AreEqual("Language", onboarding.Current, "Begin sin parametros deberia abrir Language.");
            // Atrás vuelve a la pantalla anterior. Cindy, 2026-10-21: lo pulsaba y no pasaba nada,
            // porque ninguna pantalla escuchaba su evento.
            var language = onboarding.Get<ChoicePanel>("Language");
            if (!_demo)
            {
                yield return GoBack(onboarding, language.transform, "Welcome");
                yield return Press(welcome, "BeginButton");
            }
            yield return Choose(language, "Option_es");
            if (!_demo)
            {
                yield return GoBack(onboarding, onboarding.Get<ChoicePanel>("Jurisdiction").transform, "Language");
                yield return ContinueAgain(language);
            }
            yield return Choose(onboarding.Get<ChoicePanel>("Jurisdiction"), "Option_bogota");
            yield return Choose(onboarding.Get<ChoicePanel>("Vehicle"), "Option_" + vehicle);
            // Lo que el aprendiz eligió tiene que llegar al contexto, no solo pasar de pantalla.
            Assert.AreEqual(vehicle, experience.Context.Get(Module01Context.VehicleKey), "El vehiculo elegido no llego al contexto.");
            Assert.AreEqual("bogota", experience.Context.Get(Module01Context.JurisdictionKey), "La jurisdiccion elegida no llego al contexto.");

            var comfort = onboarding.Get<ComfortSettingsPanel>("Comfort");
            yield return WaitFor(() => comfort.gameObject.activeInHierarchy, "Comfort visible");
            if (!_demo)
            {
                yield return GoBack(onboarding, comfort.transform, "Vehicle");
                yield return ContinueAgain(onboarding.Get<ChoicePanel>("Vehicle"));
                yield return WaitFor(() => comfort.gameObject.activeInHierarchy, "Comfort visible otra vez");
            }
            if (comfort.Current.Subtitles != subtitles)
                yield return PressControl<Toggle>(comfort.transform, "SubtitlesSwitch");
            Assert.AreEqual(subtitles, comfort.Current.Subtitles, "El interruptor de subtitulos no cambio.");
            yield return Press(comfort.transform, "StartButton");
            Assert.AreEqual(subtitles, experience.SubtitlesEnabled, "El modulo 1 no recibio la preferencia de subtitulos.");
        }
        /// <summary>Pulsa el Atrás de la pantalla, con un clic de verdad, y espera la anterior.</summary>
        private IEnumerator GoBack(ModuleUI onboarding, Transform screen, string previous)
        {
            yield return Press(screen, "BackButton");
            yield return WaitFor(() => onboarding.Current == previous, "Atras en " + screen.name + " vuelve a " + previous);
        }

        /// <summary>De vuelta en una pantalla ya elegida: la elección sigue, se continúa sin tocarla.</summary>
        private IEnumerator ContinueAgain(ChoicePanel panel)
        {
            var confirm = Field<Button>(panel, "_continueButton");
            yield return WaitFor(() => confirm.gameObject.activeInHierarchy && confirm.IsInteractable(),
                "Al volver, " + panel.name + " conserva la eleccion y deja continuar");
            yield return ClickGraphic(confirm.GetComponent<RectTransform>());
        }

        private IEnumerator Choose(ChoicePanel panel, string optionName)
        {
            yield return WaitFor(() => panel.gameObject.activeInHierarchy, "Panel visible " + panel.name);
            yield return PressControl<Toggle>(panel.transform, optionName);
            // Vehicle no confirma con "ContinueButton" sino con "ConfirmButton", en una barra que
            // nace apagada. Se pulsa el que el ChoicePanel tiene cableado, no uno buscado por nombre.
            var confirm = Field<Button>(panel, "_continueButton");
            Assert.IsNotNull(confirm, "ChoicePanel sin boton de continuar: " + panel.name);
            yield return WaitFor(() => confirm.gameObject.activeInHierarchy && confirm.IsInteractable(),
                "Continuar habilitado en " + panel.name);
            yield return ClickGraphic(confirm.GetComponent<RectTransform>());
        }
        /// <summary>Como Press, pero para cualquier Selectable y no solo Button.</summary>
        private IEnumerator PressControl<T>(Transform root, string name) where T : Selectable
        {
            var target = root.GetComponentsInChildren<T>(true).FirstOrDefault(x => x.name == name);
            Assert.IsNotNull(target, "No hay " + typeof(T).Name + " llamado " + name);
            Assert.IsTrue(target.IsInteractable(), "Deshabilitado: " + name);
            yield return ClickGraphic(target.GetComponent<RectTransform>());
        }
        private IEnumerator ChooseFirst(Transform root)
        {
            var toggle = root.GetComponentsInChildren<Toggle>().First(t => t.IsInteractable());
            if (!toggle.isOn) yield return ClickGraphic(toggle.GetComponent<RectTransform>());
        }
        private IEnumerator Press(Transform root, string name)
        {
            var b = root.GetComponentsInChildren<Button>().FirstOrDefault(x => x.name == name);
            Assert.IsNotNull(b, "No hay boton visible " + name);
            Assert.IsTrue(b.IsInteractable(), "Boton deshabilitado: " + name);
            AssertOnBrand(b);
            yield return ClickGraphic(b.GetComponent<RectTransform>());
        }

        /// <summary>
        /// El pedestal es un disco: su borde cercano se adelanta hacia la camara, asi que en
        /// pantalla cuelga bastante mas abajo que su centro y puede comerse el techo del popup.
        /// Comparar alturas en el mundo NO lo detecta; hay que proyectar la silueta.
        /// </summary>
        private void AssertPedestalClearsPopup()
        {
            Transform disc = Field<GameObject>(_inspector, "_pedestal").transform;
            var confirm = (RectTransform)Field<GameObject>(_inspector, "_confirmRoot").transform;
            var corners = new Vector3[4];
            confirm.GetWorldCorners(corners);
            float lowest = LowestRim(disc);
            Assert.Less(corners.Max(c => _camera.WorldToScreenPoint(c).y), lowest, string.Format(
                "El pedestal se monta sobre el popup (disco baja a y={0:0})", lowest));
        }

        /// <summary>
        /// Lo más bajo que llega en pantalla el borde del disco. Se proyecta el canto de verdad y
        /// no la caja del mundo: con el ancla girada a 107° (las mesas del artista, 2026-10-27) la
        /// caja alineada con los ejes de un disco girado es mucho mayor que el disco.
        /// </summary>
        private float LowestRim(Transform disc)
        {
            // El podio del artista (2026-11-06), con las medidas de su malla.
            MeshFilter podium = disc.GetComponentInChildren<MeshFilter>(true);
            Bounds mesh = podium.sharedMesh.bounds;
            float lowest = float.MaxValue;
            for (int i = 0; i < 64; i++)
            {
                float a = i * Mathf.PI * 2f / 64f;
                foreach (float y in new[] { mesh.min.y, mesh.max.y })
                {
                    Vector3 rim = podium.transform.TransformPoint(mesh.center.x + Mathf.Cos(a) * mesh.extents.x, y,
                                                                  mesh.center.z + Mathf.Sin(a) * mesh.extents.z);
                    lowest = Mathf.Min(lowest, _camera.WorldToScreenPoint(rim).y);
                }
            }
            return lowest;
        }

        /// <summary>
        /// Ningún texto encendido se sale de su caja ni se pisa con otro.
        /// <para>
        /// Esto se comprueba <b>midiendo</b>, no mirando capturas. El texto que se desborda y el
        /// que se solapa es el fallo que más veces ha llegado hasta el visor en este proyecto, y
        /// a ojo no se ve hasta que alguien se pone el casco: el español es más largo que el
        /// inglés con el que se diseñó el kit, así que una etiqueta que cabe en la pantalla de
        /// diseño se sale al traducirla.
        /// </para>
        /// <para>
        /// Tres cosas por texto: que lo que TMP necesita para pintarlo quepa en su rect (alto y,
        /// si no envuelve, ancho); que si se autoajusta no haya tenido que bajar hasta su suelo
        /// —eso significa que ya no puede encoger más y lo siguiente es cortar—; y que su
        /// rectángulo en pantalla no se cruce con el de otro texto que no sea pariente suyo.
        /// </para>
        /// </summary>
        private const string TextDumpPath = "Temp/ridesafe-textos.txt";

        /// <summary>
        /// Vuelca cada texto visible con sus medidas, para poder revisarlo renglon a renglon en
        /// vez de a ojo sobre una captura. Lo pidio Charlie el 2026-10-14: «revisa texto por
        /// texto, que nada se solape ni quede encima de nada».
        /// <para>
        /// Mide en unidades de canvas, no en pixeles de pantalla: los pixeles dependen de la
        /// distancia y de la escala del canvas, asi que no sirven para comparar. Esa confusion
        /// ya costo revertir un arreglo que era correcto.
        /// </para>
        /// </summary>
        private void DumpTexts(string momento)
        {
            Canvas.ForceUpdateCanvases();
            var textos = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .Where(t => t.enabled && !string.IsNullOrWhiteSpace(t.text)) // la «!» apagada no se pinta
                .Where(t => t.canvas != null && t.canvas.enabled)
                .Where(t => t.GetComponentsInParent<CanvasGroup>().All(g => g.alpha > .9f))
                .OrderBy(t => Ruta(t.transform))
                .ToArray();

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("=== " + momento + " (" + textos.Length + " textos) ===");
            foreach (TMP_Text t in textos)
            {
                t.ForceMeshUpdate();
                Rect caja = t.rectTransform.rect;
                Vector2 pide = t.GetPreferredValues(t.text, caja.width, 0f);
                var p = _camera.WorldToScreenPoint(t.rectTransform.TransformPoint(caja.center));
                sb.AppendLine(string.Format(
                    "  {0,-52} caja={1,6:0.0}x{2,-6:0.0} pide={3,6:0.0}x{4,-6:0.0} holgura={5,6:0.0} " +
                    "pt={6,5:0.0}{7} pantalla=({8:0.00},{9:0.00}) [{10}]",
                    Ruta(t.transform), caja.width, caja.height, pide.x, pide.y,
                    caja.height - pide.y, t.fontSize,
                    t.enableAutoSizing ? "auto" : "    ",
                    p.x / Mathf.Max(1, Screen.width), p.y / Mathf.Max(1, Screen.height),
                    Recorta(t.text)));
            }

            // Y la distancia real entre letras de textos distintos, que es lo que se solapa.
            for (int i = 0; i < textos.Length; i++)
                for (int j = i + 1; j < textos.Length; j++)
                {
                    if (EsPariente(textos[i].transform, textos[j].transform)) continue;
                    float d = SeparacionEntreLetras(textos[i], textos[j]);
                    if (d < .06f)
                        sb.AppendLine(string.Format("  CERCA ({0:0.000} m): {1}  <->  {2}",
                            d, Ruta(textos[i].transform), Ruta(textos[j].transform)));
                }

            System.IO.File.AppendAllText(TextDumpPath, sb.ToString());
        }

        /// <summary>Distancia minima entre los poligonos de letras de dos textos, en metros.</summary>
        private static float SeparacionEntreLetras(TMP_Text a, TMP_Text b)
        {
            Vector3[] ca = Esquinas(a), cb = Esquinas(b);
            float best = float.MaxValue;
            foreach (Vector3 p in ca)
                foreach (Vector3 q in cb)
                    best = Mathf.Min(best, Vector3.Distance(p, q));
            return best;
        }

        private static Vector3[] Esquinas(TMP_Text t)
        {
            Bounds b = t.textBounds;
            Transform tr = t.rectTransform;
            return new[]
            {
                tr.TransformPoint(new Vector3(b.min.x, b.min.y, 0f)),
                tr.TransformPoint(new Vector3(b.max.x, b.min.y, 0f)),
                tr.TransformPoint(new Vector3(b.min.x, b.max.y, 0f)),
                tr.TransformPoint(new Vector3(b.max.x, b.max.y, 0f)),
            };
        }

        private void AssertTextIsLegible(string momento)
        {
            // Los grupos de layout no recolocan a sus hijos hasta el final del fotograma, asi
            // que medir sin esto compara posiciones viejas y acusa de solaparse a cosas que
            // todavia no se habian movido.
            Canvas.ForceUpdateCanvases();

            var textos = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .Where(t => t.enabled && !string.IsNullOrWhiteSpace(t.text)) // la «!» apagada no se pinta
                .Where(t => t.canvas != null && t.canvas.enabled)
                .Where(t => t.GetComponentsInParent<CanvasGroup>().All(g => g.alpha > .9f))
                .ToArray();

            foreach (TMP_Text t in textos)
            {
                t.ForceMeshUpdate();
                Rect caja = t.rectTransform.rect;

                // Alto: lo que necesita con el ancho que tiene. Con autoajuste se mide lo que
                // pinta: GetPreferredValues de TMP calcula al tamaño MAXIMO, y el nombre del
                // popup (dos lineas que encogen, PO 2026-10-26) salia «no cabe» cabiendo. Que
                // no haya tenido que encoger hasta el suelo lo vigila el assert de abajo.
                float altoNecesario = t.enableAutoSizing
                    ? t.GetRenderedValues(true).y
                    : t.GetPreferredValues(t.text, caja.width, 0f).y;
                Assert.LessOrEqual(altoNecesario, caja.height + 1f, string.Format(
                    "[{0}] El texto '{1}' no cabe de alto: necesita {2:0.0} y tiene {3:0.0}. Dice: \"{4}\"",
                    momento, Ruta(t.transform), altoNecesario, caja.height, Recorta(t.text)));

                // Ancho, solo si no envuelve: si envuelve, el alto de arriba ya lo cubre.
                if (t.textWrappingMode == TextWrappingModes.NoWrap)
                {
                    float anchoNecesario = t.GetPreferredValues(t.text, 0f, 0f).x;
                    Assert.LessOrEqual(anchoNecesario, caja.width + 1f, string.Format(
                        "[{0}] El texto '{1}' no cabe de ancho: necesita {2:0.0} y tiene {3:0.0}. Dice: \"{4}\"",
                        momento, Ruta(t.transform), anchoNecesario, caja.width, Recorta(t.text)));
                }

                // Autoajuste contra el suelo: cabe, pero ya no puede encoger más.
                if (t.enableAutoSizing)
                    Assert.Greater(t.fontSize, t.fontSizeMin + .01f, string.Format(
                        "[{0}] El texto '{1}' tuvo que encoger hasta su minimo ({2:0.0}) para caber. " +
                        "Lo siguiente que haga el espanol lo corta. Dice: \"{3}\"",
                        momento, Ruta(t.transform), t.fontSizeMin, Recorta(t.text)));
            }

            // Y que no se crucen entre si.
            for (int i = 0; i < textos.Length; i++)
            {
                for (int j = i + 1; j < textos.Length; j++)
                {
                    if (EsPariente(textos[i].transform, textos[j].transform))
                        continue;
                    // Sobre las LETRAS, no sobre el rect: el rect de un TMP es bastante mas alto
                    // que lo que pinta. Y como poligonos, no como cajas: hay interfaz girada.
                    if (!TryGlyphQuad(textos[i], out Vector2[] a) || !TryGlyphQuad(textos[j], out Vector2[] b))
                        continue;
                    if (!SeCruzan(a, b, 2f))
                        continue;
                    Assert.Fail(string.Format(
                        "[{0}] Dos textos se pisan en pantalla ({1}x{2}):\n   '{3}' = \"{4}\"\n   '{5}' = \"{6}\"",
                        momento, Screen.width, Screen.height,
                        Ruta(textos[i].transform), Recorta(textos[i].text),
                        Ruta(textos[j].transform), Recorta(textos[j].text)));
                }
            }
        }

        private static bool EsPariente(Transform a, Transform b) => a.IsChildOf(b) || b.IsChildOf(a);

        /// <summary>
        /// Las cuatro esquinas de lo que el texto realmente dibuja, en píxeles de pantalla.
        /// <para>
        /// Se devuelve el <b>cuadrilátero</b> y no su caja alineada a los ejes porque la
        /// interfaz de este módulo no está toda en el mismo plano: el checklist lo gira el
        /// <c>GazeFollower</c> para mirar al aprendiz. La caja de un cuadrilátero inclinado es
        /// bastante mayor que el cuadrilátero, y comparando cajas salían solapes de hasta 27 px
        /// entre textos que en pantalla ni se rozan.
        /// </para>
        /// <para>
        /// Devuelve <c>false</c> si el texto no está delante de la cámara o cae entero fuera de
        /// la pantalla: <c>WorldToScreenPoint</c> de algo que está <b>detrás</b> devuelve
        /// coordenadas espejadas y perfectamente creíbles.
        /// </para>
        /// </summary>
        private bool TryGlyphQuad(TMP_Text t, out Vector2[] quad)
        {
            quad = null;
            t.ForceMeshUpdate();
            Bounds b = t.textBounds;
            Vector3[] esquinas =
            {
                t.transform.TransformPoint(new Vector3(b.min.x, b.min.y, 0f)),
                t.transform.TransformPoint(new Vector3(b.max.x, b.min.y, 0f)),
                t.transform.TransformPoint(new Vector3(b.max.x, b.max.y, 0f)),
                t.transform.TransformPoint(new Vector3(b.min.x, b.max.y, 0f)),
            };

            Vector3[] p = esquinas.Select(c => _camera.WorldToScreenPoint(c)).ToArray();
            if (p.Any(v => v.z <= 0f))
                return false;

            quad = p.Select(v => (Vector2)v).ToArray();
            if (quad.All(v => v.x < 0f) || quad.All(v => v.x > Screen.width)
                || quad.All(v => v.y < 0f) || quad.All(v => v.y > Screen.height))
                return false;

            // Lo que recorta una ventana que se desplaza (RectMask2D) no se ve: se compara solo
            // la parte visible. Sin esto, las filas de «Mi Elección» que quedan fuera de la
            // ventana «se pisaban» con la nota y con «Continuar al Módulo 2» sin verse.
            RectMask2D mask = t.GetComponentInParent<RectMask2D>();
            return mask == null || ClipToMask(mask, ref quad);
        }

        /// <summary>Recorta el cuadrilátero a la caja en pantalla de la máscara; false si no queda nada.</summary>
        private bool ClipToMask(RectMask2D mask, ref Vector2[] quad)
        {
            Vector3[] corners = new Vector3[4];
            mask.rectTransform.GetWorldCorners(corners);
            Vector2[] window = corners.Select(c => (Vector2)_camera.WorldToScreenPoint(c)).ToArray();
            Vector2 min = new Vector2(window.Min(v => v.x), window.Min(v => v.y));
            Vector2 max = new Vector2(window.Max(v => v.x), window.Max(v => v.y));

            quad = quad.Select(v => Vector2.Max(min, Vector2.Min(max, v))).ToArray();
            return quad.Max(v => v.x) - quad.Min(v => v.x) > 1f
                && quad.Max(v => v.y) - quad.Min(v => v.y) > 1f;
        }

        /// <summary>
        /// ¿Se cruzan dos cuadriláteros convexos? Por el teorema del eje separador, que es
        /// exacto estén como estén girados.
        /// <para>
        /// Cada uno se encoge <paramref name="holgura"/> píxeles hacia su centro antes de
        /// comparar: dos textos que se tocan por el borde no se están tapando.
        /// </para>
        /// </summary>
        private static bool SeCruzan(Vector2[] a, Vector2[] b, float holgura)
        {
            Vector2[] ea = Encoger(a, holgura), eb = Encoger(b, holgura);
            return !HayEjeSeparador(ea, eb) && !HayEjeSeparador(eb, ea);
        }

        private static Vector2[] Encoger(Vector2[] q, float px)
        {
            Vector2 centro = (q[0] + q[1] + q[2] + q[3]) * .25f;
            return q.Select(v =>
            {
                Vector2 d = v - centro;
                float m = d.magnitude;
                return m <= px ? centro : centro + d * ((m - px) / m);
            }).ToArray();
        }

        private static bool HayEjeSeparador(Vector2[] forma, Vector2[] otra)
        {
            for (int i = 0; i < forma.Length; i++)
            {
                Vector2 borde = forma[(i + 1) % forma.Length] - forma[i];
                Vector2 eje = new Vector2(-borde.y, borde.x);
                if (eje.sqrMagnitude < 1e-6f)
                    continue;
                float minA = forma.Min(v => Vector2.Dot(v, eje)), maxA = forma.Max(v => Vector2.Dot(v, eje));
                float minB = otra.Min(v => Vector2.Dot(v, eje)), maxB = otra.Max(v => Vector2.Dot(v, eje));
                if (maxA < minB || maxB < minA)
                    return true;
            }
            return false;
        }

        private static string Recorta(string s) => s.Length <= 42 ? s : s.Substring(0, 42) + "...";

        private static string Ruta(Transform t)
        {
            string ruta = t.name;
            for (Transform p = t.parent; p != null; p = p.parent)
                ruta = p.name + "/" + ruta;
            return ruta;
        }

        /// <summary>
        /// Nada de lo que esté encendido puede taparse entre sí. Quién está encendido lo decide
        /// el código, no el test: simular los estados a mano se equivoca en cuáles coexisten.
        /// </summary>
        private void AssertHudDoesNotOverlap()
        {
            // ItemName is the popup's header since 2026-10-16: it lives inside Confirmation.
            string[] names = { "Confirmation", "Navigation", "StationInstruction",
                               "ReadinessDecision", "ChecklistPanel" };
            var live = Object.FindObjectsByType<RectTransform>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                             .Where(x => names.Contains(x.name)).ToArray();
            for (int i = 0; i < live.Length; i++)
                for (int j = i + 1; j < live.Length; j++)
                {
                    Rect a = ScreenRect(live[i]), b = ScreenRect(live[j]);
                    Assert.IsFalse(a.Overlaps(b),
                        "Se tapan en pantalla: " + live[i].name + " " + a + " y " + live[j].name + " " + b);
                }
        }

        /// <summary>
        /// PO, 2026-12-04: mientras suena la explicación de la sección no se ve «Continuar» (se saltaba la
        /// voz), y los botones de estación se dibujan sobre el mundo (la mesa del logo los tapaba).
        /// </summary>
        private void AssertStationNavigation(Module01Experience experience, string zoneId)
        {
            var navigation = Field<GameObject>(experience, "_navigation");
            if (experience.NavigationHeld)
                Assert.IsFalse(navigation.activeInHierarchy, "«Continuar» se ve mientras suena la explicación en " + zoneId);
            foreach (Graphic graphic in navigation.GetComponentsInChildren<Graphic>(true))
            {
                Material material = graphic is TMP_Text text ? text.fontMaterial : graphic.material;
                Assert.AreEqual((int)UnityEngine.Rendering.CompareFunction.Always, material.GetInt("unity_GUIZTestMode"),
                    graphic.name + " de la navegación no se dibuja sobre el mundo: la mesa lo tapa.");
            }
        }

        /// <summary>T10: la primera felicitación, centrada bajo el logo de la pared y sin tocarlo.</summary>
        private void AssertCardBelowLogo(Module01Experience experience, RectTransform panel)
        {
            var logo = Field<Renderer>(experience, "_wallLogo");
            Assert.IsNotNull(logo, "La felicitación no tiene el logo de la pared (Fase 3 sin aplicar).");
            Bounds visible = logo.bounds;
            visible.SetMinMax(new Vector3(visible.min.x, AlignBelowMark.VisibleBottom(logo), visible.min.z), visible.max);
            Rect mark = ScreenRect(visible), card = ScreenRect(Module01Experience.AchievementCard(panel));
            // Y que la mesa no la corte: el botón queda por encima del canto del tablero.
            Assert.Greater(card.yMin, Screen.height * .25f, "La felicitación baja hasta la mesa: " + card);
            Assert.AreEqual(mark.center.x, card.center.x, Screen.width * .03f,
                "La felicitación no está centrada bajo el logo: " + card + " frente a " + mark);
            Assert.LessOrEqual(card.yMax, mark.yMin + 1f, "La felicitación tapa el logo: " + card + " frente a " + mark);
        }

        /// <summary>T12: en la inspección del vehículo los subtítulos no tapan la bici.</summary>
        private void AssertSubtitlesClearVehicle(VehicleStage stage)
        {
            var experience = Object.FindAnyObjectByType<Module01Experience>();
            var view = Field<SubtitleView>(experience, "_subtitles");
            if (stage == null || stage.ActiveModel == null || view == null) return;
            var box = Field<GameObject>(view, "_visuals").transform as RectTransform;
            var renderers = stage.ActiveModel.GetComponentsInChildren<Renderer>().Where(r => r.enabled).ToArray();
            if (box == null || renderers.Length == 0) return;
            Bounds bike = renderers[0].bounds;
            foreach (Renderer r in renderers) bike.Encapsulate(r.bounds);
            Rect sub = ScreenRect(box), model = ScreenRect(bike);
            Assert.IsFalse(sub.Overlaps(model), "Los subtítulos tapan la bici: " + sub + " sobre " + model);
        }

        private Rect ScreenRect(Bounds bounds)
        {
            var pts = Enumerable.Range(0, 8).Select(i => (Vector2)_camera.WorldToScreenPoint(bounds.center + Vector3.Scale(bounds.extents,
                new Vector3((i & 1) == 0 ? -1f : 1f, (i & 2) == 0 ? -1f : 1f, (i & 4) == 0 ? -1f : 1f)))).ToArray();
            float x0 = pts.Min(p => p.x), x1 = pts.Max(p => p.x);
            float y0 = pts.Min(p => p.y), y1 = pts.Max(p => p.y);
            return new Rect(x0, y0, x1 - x0, y1 - y0);
        }

        private Rect ScreenRect(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            var pts = corners.Select(c => (Vector2)_camera.WorldToScreenPoint(c)).ToArray();
            float x0 = pts.Min(p => p.x), x1 = pts.Max(p => p.x);
            float y0 = pts.Min(p => p.y), y1 = pts.Max(p => p.y);
            return new Rect(x0, y0, x1 - x0, y1 - y0);
        }

        /// <summary>El modelo tampoco puede taparle el nombre, y por la misma razón: perspectiva.</summary>
        private void AssertModelClearsName()
        {
            // Lo del pedestal puede ser un objeto o el signo de un punto sin pieza, y el signo
            // es un canvas: no tiene Renderer. Indexar renderers[0] a secas reventaba con un
            // IndexOutOfRange en cuanto el inspector dejo de fabricar la esfera blanca.
            var stage = Field<Transform>(_inspector, "_stage");
            var renderers = stage.GetComponentsInChildren<Renderer>();
            Bounds model;
            if (renderers.Length > 0)
            {
                model = renderers[0].bounds;
                foreach (var r in renderers) model.Encapsulate(r.bounds);
            }
            else
            {
                var glyph = stage.GetComponentsInChildren<TMP_Text>().FirstOrDefault();
                if (glyph == null) return;          // pedestal vacio: ya lo afirma el recorrido
                var esquinas = new Vector3[4];
                glyph.rectTransform.GetWorldCorners(esquinas);
                model = new Bounds(esquinas[0], Vector3.zero);
                foreach (var c in esquinas) model.Encapsulate(c);
            }
            // El nombre es la cabecera del popup desde 2026-10-16: tiene que ir dentro de la caja,
            // y la caja entera por debajo del modelo.
            var label = Field<TMP_Text>(_inspector, "_nameLabel").rectTransform;
            var box = (RectTransform)Field<GameObject>(_inspector, "_confirmRoot").transform;
            Rect name = ScreenRect(label), popup = ScreenRect(box);
            Assert.IsTrue(popup.Contains(name.min) && popup.Contains(name.max),
                "El nombre se sale del popup: " + name + " fuera de " + popup);
            Assert.Less(popup.yMax, Lowest(model), string.Format(
                "El modelo tapa el popup (el modelo baja a y={0:0}) en {1}", Lowest(model),
                _inspector.Current != null ? _inspector.Current.ItemId : "?"));
        }

        /// <summary>Las 8 esquinas, no el centro: una caja con fondo proyecta más alto y más bajo que su centro.</summary>
        private static IEnumerable<float> Projected(Bounds b, Camera camera)
        {
            for (int k = 0; k < 8; k++)
                yield return camera.WorldToScreenPoint(b.center + Vector3.Scale(b.extents,
                    new Vector3((k & 1) == 0 ? -1 : 1, (k & 2) == 0 ? -1 : 1, (k & 4) == 0 ? -1 : 1))).y;
        }
        private float Lowest(Bounds b) => Projected(b, _camera).Min();
        private float Highest(Bounds b) => Projected(b, _camera).Max();

        /// <summary>
        /// Todo boton sale del kit del atlas, lo construya el prefab o el montador de escena.
        /// Un Image de color plano con la fuente por defecto de TMP se ve pegado al lado del
        /// modulo 0, y es justo lo que este test esta para no dejar pasar.
        /// </summary>
        private static void AssertOnBrand(Button b)
        {
            Assert.AreEqual(Selectable.Transition.SpriteSwap, b.transition, "Boton sin sprite-swap: " + b.name);
            Assert.IsNotNull((b.targetGraphic as Image)?.sprite, "Boton sin pastilla del atlas: " + b.name);
            Assert.IsNotNull(b.spriteState.pressedSprite, "Boton sin estado Pressed: " + b.name);
            Assert.IsNotNull(b.spriteState.highlightedSprite, "Boton sin estado Hover: " + b.name);
            var label = b.GetComponentInChildren<TMP_Text>(true);
            Assert.IsNotNull(label, "Boton sin etiqueta: " + b.name);
            Assert.AreNotEqual(TMP_Settings.defaultFontAsset, label.font,
                               "Boton con la fuente por defecto de TMP en vez de la del kit: " + b.name);
        }
        /// <summary>Salió un efecto nuevo, el que toca, delante de la cámara y sonando su clip.</summary>
        private void AssertFeedback(ExamFeedback fx, GameObject before, string prefab, string clip, string when)
        {
            GameObject spawned = fx.LastSpawned;
            Assert.IsNotNull(spawned, "No salio " + prefab + " en " + when);
            Assert.AreNotSame(before, spawned, "No salio un " + prefab + " nuevo en " + when);
            StringAssert.StartsWith(prefab, spawned.name, when);
            Assert.Greater(spawned.GetComponentsInChildren<ParticleSystem>().Count(p => p.isPlaying), 0, prefab + " sin particulas en " + when);
            Vector3 view = _camera.WorldToViewportPoint(spawned.transform.position);
            Assert.IsTrue(view.z > 0 && view.x > 0 && view.x < 1 && view.y > 0 && view.y < 1, prefab + " fuera de camara en " + when + ": " + view);
            AudioSource sound = spawned.GetComponentInChildren<AudioSource>();
            Assert.IsNotNull(sound, prefab + " sin sonido");
            Assert.AreEqual(clip, sound.clip != null ? sound.clip.name : null, when);
            Assert.IsTrue(sound.isPlaying, clip + " no suena en " + when);
        }

        private IEnumerator ClickGraphic(RectTransform rect)
        {
            if (_demo) yield return DemoPause();
            yield return PanelsSettle();
            yield return null; yield return null;
            Canvas.ForceUpdateCanvases();
            AssertVisible(rect);
            var canvas = rect.GetComponentInParent<Canvas>();
            Vector2 point = RectTransformUtility.WorldToScreenPoint(canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _camera, rect.TransformPoint(rect.rect.center));
            yield return Dispatch(point, rect.gameObject);
            yield return PanelsSettle();
        }

        /// <summary>
        /// Espera a que ningún panel se esté desvaneciendo. Sin efecto con
        /// <see cref="ModuleUI.InstantTransitions"/>; en el demo, que graba las transiciones reales
        /// (PO, 2026-12-04), lo que se mide o se pulsa después ya está quieto y a la vista.
        /// </summary>
        private static IEnumerator PanelsSettle()
        {
            yield return WaitFor(() => Object.FindObjectsByType<ModuleUI>(FindObjectsSortMode.None).All(m => !m.IsTransitioning),
                "Los paneles siguen en transicion", 3);
        }
        private IEnumerator ClickWorld(WorldObjectTaskEntity entity)
        {
            if (_demo) yield return DemoPause();
            Physics.SyncTransforms();
            var collider = entity.GetComponent<Collider>();
            Vector3 p = _camera.WorldToScreenPoint(collider.bounds.center);
            // Los EPP van donde los dejó el artista, a veces en otra pared (PO, 2026-10-27): el
            // aprendiz gira la cabeza para verlo. Aquí se gira la cámara igual, en horizontal.
            if (!OnScreen(p))
            {
                Vector3 to = collider.bounds.center - _camera.transform.position;
                to.y = 0f;
                _camera.transform.rotation = Quaternion.LookRotation(to, Vector3.up);
                yield return null;
                Physics.SyncTransforms();
                p = _camera.WorldToScreenPoint(collider.bounds.center);
            }
            // Lo que está en el suelo (las Crocs, la bolsa) queda por debajo de la vista: se baja
            // la mirada, como la bajaría el aprendiz.
            if (!OnScreen(p))
            {
                _camera.transform.rotation = Quaternion.LookRotation(
                    collider.bounds.center - _camera.transform.position, Vector3.up);
                yield return null;
                Physics.SyncTransforms();
                p = _camera.WorldToScreenPoint(collider.bounds.center);
            }
            // El mensaje lleva los numeros: "fuera de pantalla" a secas obliga a adivinar por
            // que lado se sale y desde donde se estaba mirando, y eso cuesta una vuelta entera
            // de PlayMode por cada hipotesis.
            Assert.IsTrue(OnScreen(p),
                string.Format(
                    "Objeto fuera de pantalla: {0}. pantalla={1}x{2} viewport=({3:0.000}, {4:0.000}, {5:0.00}) "
                    + "mundo={6} camara={7} rot={8}",
                    entity.ItemId, Screen.width, Screen.height,
                    p.x / Mathf.Max(1, Screen.width), p.y / Mathf.Max(1, Screen.height), p.z,
                    collider.bounds.center.ToString("F2"),
                    _camera.transform.position.ToString("F2"),
                    _camera.transform.eulerAngles.ToString("F0")));
            // Se pulsa donde se ve: si otro objeto le tapa el centro, en uno de sus costados, como
            // haría una persona. Son los mismos puntos con los que se eligió el punto de vista, y
            // si no, puntos de su superficie: desde que los EPP se pulsan por su forma (2026-10-28)
            // el centro de la caja de una espiral o de unas gafas cae en el aire.
            foreach (Vector3 sample in StationLayout.SamplePoints(collider.bounds).Concat(SurfacePoints(entity)))
            {
                Vector3 s = _camera.WorldToScreenPoint(sample);
                if (OnScreen(s) && HandlerAt(s) == entity.gameObject)
                {
                    p = s;
                    break;
                }
            }
            // En el video los aros se abren como en VR (Charlie, 2026-12-05): el rayo encima llena el
            // centro y, lleno, sale el podio. Los tests siguen con el clic, que es el atajo.
            var marker = entity.GetComponent<InspectionMarker>();
            if (_demo && marker != null && marker.IsVisible)
            {
                var pointer = new PointerEventData(EventSystem.current) { position = p };
                ExecuteEvents.ExecuteHierarchy(entity.gameObject, pointer, ExecuteEvents.pointerEnterHandler);
                float limit = Time.realtimeSinceStartup + FeedbackTiming.SelectDwell + 3f;
                while (!_inspector.IsPresenting && Time.realtimeSinceStartup < limit)
                    yield return null;
                ExecuteEvents.ExecuteHierarchy(entity.gameObject, pointer, ExecuteEvents.pointerExitHandler);
                Assert.IsTrue(_inspector.IsPresenting, "Llenar el aro de " + entity.ItemId + " no abrió el podio");
            }
            else
                yield return Dispatch(p, entity.gameObject);
            yield return PanelsSettle();
            // Y se vuelve a mirar al frente: los paneles de la parada se leen con la cabeza recta.
            Vector3 ahead = _camera.transform.forward;
            ahead.y = 0f;
            _camera.transform.rotation = Quaternion.LookRotation(ahead, Vector3.up);
        }

        private static IEnumerable<Vector3> SurfacePoints(WorldObjectTaskEntity entity)
        {
            foreach (MeshFilter mf in entity.GetComponentsInChildren<MeshFilter>())
            {
                if (mf.sharedMesh == null)
                    continue;
                // Sin «Read/Write» leer vértices escribe un error en consola: la caja basta para apuntar.
                if (!mf.sharedMesh.isReadable)
                {
                    Bounds b = mf.sharedMesh.bounds;
                    yield return mf.transform.TransformPoint(b.center);
                    for (int c = 0; c < 8; c++)
                        yield return mf.transform.TransformPoint(b.center + Vector3.Scale(b.extents * .8f,
                            new Vector3((c & 1) == 0 ? -1 : 1, (c & 2) == 0 ? -1 : 1, (c & 4) == 0 ? -1 : 1)));
                    continue;
                }
                Vector3[] v = mf.sharedMesh.vertices;
                for (int i = 0; i < v.Length; i += Mathf.Max(1, v.Length / 60))
                    yield return mf.transform.TransformPoint(v[i]);
            }
        }

        private static GameObject HandlerAt(Vector2 point)
        {
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = point }, hits);
            return hits.Count > 0 ? ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject) : null;
        }
        private static bool OnScreen(Vector3 p) =>
            p.z > 0 && p.x > 0 && p.x < Screen.width && p.y > 0 && p.y < Screen.height;

        private IEnumerator Dispatch(Vector2 point, GameObject expected)
        {
            var data = new PointerEventData(EventSystem.current) { position = point, button = PointerEventData.InputButton.Left };
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(data, hits);
            Assert.IsNotEmpty(hits, "Ningun raycast en " + expected.name);
            var target = ExecuteEvents.GetEventHandler<IPointerClickHandler>(hits[0].gameObject);
            Assert.AreEqual(expected, target, "Clic bloqueado por " + hits[0].gameObject.name);
            data.pointerCurrentRaycast = hits[0];
            ExecuteEvents.Execute(target, data, ExecuteEvents.pointerClickHandler);
            yield return null; yield return null;
        }
        /// <summary>
        /// Cada punto de la zona del vehículo lleva su signo de exclamación, y además el contorno
        /// sobre la pieza real si su perfil declara una (Cindy, 2026-10-21: solo con el contorno,
        /// encontrar todas las piezas con la vista costaba). Nunca sin ningún aviso.
        /// <para>
        /// Qué puntos tienen pieza no se escribe aquí: se le pregunta al perfil del vehículo que
        /// se está recorriendo. Así el test sigue valiendo cuando Daniel entregue la maneta de
        /// freno o el faro, y falla si alguien declara una pieza que la malla no tiene.
        /// </para>
        /// </summary>
        private void AssertInspectionCues(string zoneId, string vehicleId)
        {
            var profile = _director.SelectedVehicle;
            Assert.IsNotNull(profile, "La seccion del vehiculo sin perfil elegido en " + zoneId);
            Assert.AreEqual(vehicleId, profile.VehicleContextValue, "Perfil equivocado en " + zoneId);

            foreach (var item in _director.CurrentZone.Items)
            {
                var entity = Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                    .Single(e => e.ItemId == item.ItemId);
                var highlight = entity.GetComponent<InspectionHighlight>();
                var marker = entity.GetComponent<InspectionMarker>();
                Assert.IsNotNull(highlight, "Sin InspectionHighlight: " + item.ItemId);
                Assert.IsNotNull(marker, "Sin InspectionMarker: " + item.ItemId);

                string part = profile.PartNameFor(item.ItemId);
                if (string.IsNullOrEmpty(part))
                {
                    Assert.IsNull(highlight.Outline,
                        item.ItemId + " no declara pieza y sin embargo tiene contorno.");
                    Assert.IsTrue(marker.IsVisible,
                        item.ItemId + " se quedo sin ningun aviso: ni contorno ni signo.");
                    continue;
                }

                Assert.IsNotNull(highlight.Outline,
                    item.ItemId + " declara la pieza '" + part + "' y no se delineo: "
                    + "o la malla del vehiculo no la tiene, o el escenario no la encontro.");
                Assert.AreEqual(part, highlight.Outline.transform.parent.name,
                    "El contorno de " + item.ItemId + " cuelga de la pieza equivocada.");
                // Apagado hasta que el rayo lo toca (cliente, 2026-11-19): se apunta con un evento
                // de puntero de verdad, que sube por la jerarquía como el del control.
                Assert.IsFalse(highlight.Outline.enabled,
                    item.ItemId + " se delinea sin que nadie le apunte.");
                var pointer = new PointerEventData(EventSystem.current);
                ExecuteEvents.ExecuteHierarchy(entity.gameObject, pointer, ExecuteEvents.pointerEnterHandler);
                Assert.IsTrue(highlight.Outline.enabled,
                    item.ItemId + " es de la zona en curso y apuntarle no lo delinea.");
                ExecuteEvents.ExecuteHierarchy(entity.gameObject, pointer, ExecuteEvents.pointerExitHandler);
                Assert.IsFalse(highlight.Outline.enabled, item.ItemId + " sigue delineado al dejar de apuntarle.");
                // Cindy, 2026-10-21: el signo acompaña al contorno; se pulsa cualquiera de los dos.
                Assert.IsTrue(marker.IsVisible,
                    item.ItemId + " tiene contorno pero perdió su signo: cuesta encontrarlo con la vista.");
                Assert.AreSame(highlight.Outline.transform.parent, entity.transform.parent,
                    "La esfera clicable de " + item.ItemId + " no se mudo a su pieza: el aprendiz "
                    + "apunta a lo que brilla y pulsa el aire.");
            }
        }

        /// <summary>
        /// «Mi Elección» como tabla (PO, 2026-10-26): el elemento a la izquierda y, en su propia
        /// columna, si fue correcto, no necesario o incorrecto. Cada fila dice su estado —las
        /// amarillas salían en blanco— y la nota va justo bajo la lista, sin el hueco que dejaba
        /// el reporte del vehículo ni montada sobre el aviso de lista vacía.
        /// </summary>
        private void AssertReportLayout(string momento)
        {
            Canvas.ForceUpdateCanvases();
            Transform panel = _binding.Comparison.transform;
            RectTransform list = (RectTransform)panel.Find("LeftColumn");
            RectTransform note = (RectTransform)panel.Find("Header/Body");
            // Desde que la lista se desplaza (PO, 2026-10-26) las filas viven en su ventana.
            RectTransform rows = (RectTransform)(list.Find("Viewport/Rows") ?? list.Find("Rows"));
            foreach (Transform row in rows)
            {
                if (!row.gameObject.activeInHierarchy)
                    continue;
                TMP_Text state = row.Find("State")?.GetComponent<TMP_Text>();
                Assert.IsNotNull(state, "[" + momento + "] fila sin columna de estado: " + row.name);
                Assert.IsTrue(state.gameObject.activeInHierarchy && !string.IsNullOrWhiteSpace(state.text),
                    "[" + momento + "] fila sin estado: " + row.name);
                Assert.IsFalse(state.text.StartsWith("M1/"), "[" + momento + "] estado sin traducir: " + state.text);
                TMP_Text title = row.Find("Text/Title").GetComponent<TMP_Text>();
                Assert.LessOrEqual(Right(title.rectTransform, row), Left(state.rectTransform, row) + .5f,
                    "[" + momento + "] el nombre invade la columna de estado: " + row.name);
            }

            // La sección de EPP se evalúa en tarjetas desde el 2026-11-04 (PO): título, «Puntaje: N»
            // y una tarjeta con su icono por elemento. El vehículo sigue en filas, sin nota, y solo
            // el resumen final lleva pie: si sigue o repite, sin puntaje (PO, 2026-11-06).
            RectTransform cards = (RectTransform)list.Find("Viewport/Cards");
            bool gear = cards != null && cards.gameObject.activeInHierarchy;
            if (gear)
            {
                foreach (ItemCard card in cards.GetComponentsInChildren<ItemCard>())
                {
                    Assert.IsTrue(card.ShowsStatus, "[" + momento + "] tarjeta sin icono de estado: " + card.name);
                    Assert.IsFalse(string.IsNullOrWhiteSpace(card.Name) || card.Name.StartsWith("M1/"),
                        "[" + momento + "] tarjeta sin nombre traducido: " + card.Name);
                    Assert.IsNotNull(card.Picture, "[" + momento + "] tarjeta sin render: " + card.ItemId);
                }
                // Solo los EPP llevan puntaje; la revisión del vehículo no (PO, 2026-11-06).
                TMP_Text score = list.Find("ScorePill/Pill/Text").GetComponent<TMP_Text>();
                if (!_director.InVehicleSection)
                {
                    Assert.IsTrue(score.gameObject.activeInHierarchy, "[" + momento + "] sin puntaje");
                    StringAssert.IsMatch(@"\d+$", score.text, "[" + momento + "] el puntaje es el número solo: " + score.text);
                    Assert.IsFalse(score.text.StartsWith("M1/"), "[" + momento + "] puntaje sin traducir");
                }
                else
                    Assert.IsFalse(list.Find("ScorePill").gameObject.activeInHierarchy,
                        "[" + momento + "] el vehículo enseña la píldora del puntaje vacía");
            }
            bool final = momento == "reporte final";
            Assert.AreEqual(final, note.gameObject.activeInHierarchy,
                "[" + momento + "] " + (final ? "el veredicto va bajo la lista" : "sin nota bajo la lista"));
            float listBottom = Bottom(list, panel);
            if (final)
            {
                // The note's top edge right under the list's visible bottom.
                float noteTop = Top(note, panel);
                Assert.GreaterOrEqual(listBottom - noteTop, -.5f, "[" + momento + "] la nota se monta sobre la lista");
                Assert.LessOrEqual(listBottom - noteTop, ColumnComposition.Gap * 2f,
                    "[" + momento + "] hueco entre la lista y la nota: " + (listBottom - noteTop));
                StringAssert.DoesNotContain("/ 100", note.GetComponentInChildren<TMP_Text>().text, "[" + momento + "] sin puntaje");
                Assert.IsFalse(Object.FindObjectsByType<RectTransform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                        .Any(r => r.name == "FinalScore" && r.gameObject.activeInHierarchy),
                    "[" + momento + "] el panel aparte de la nota ya no se enseña: se montaba sobre la lista");
            }
            GameObject empty = list.Find("EmptyState")?.gameObject;
            if (empty != null && empty.activeInHierarchy)
                Assert.GreaterOrEqual(Bottom((RectTransform)empty.transform, panel), listBottom - .5f,
                    "[" + momento + "] el aviso de lista vacía se sale de su caja");
        }

        private static float Left(RectTransform r, Transform space) { var c = new Vector3[4]; r.GetWorldCorners(c); return space.InverseTransformPoint(c[0]).x; }
        private static float Right(RectTransform r, Transform space) { var c = new Vector3[4]; r.GetWorldCorners(c); return space.InverseTransformPoint(c[2]).x; }
        // y in the panel's space, growing up: «Bottom» is the lower edge.
        private static float Bottom(RectTransform r, Transform space) { var c = new Vector3[4]; r.GetWorldCorners(c); return space.InverseTransformPoint(c[0]).y; }
        private static float Top(RectTransform r, Transform space) { var c = new Vector3[4]; r.GetWorldCorners(c); return space.InverseTransformPoint(c[1]).y; }

        private void AssertWhollyOnScreen(RectTransform rect)
        {
            AssertVisible(rect);
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            foreach (Vector3 corner in corners)
            {
                Vector3 p = _camera.WorldToScreenPoint(corner);
                Assert.IsTrue(p.z > 0 && p.x >= 0 && p.x <= Screen.width && p.y >= 0 && p.y <= Screen.height,
                    rect.name + " se sale de la vista: esquina en " + p + " de " + Screen.width + "x" + Screen.height);
            }
        }

        private void AssertVisible(RectTransform rect)
        {
            Assert.IsTrue(rect.gameObject.activeInHierarchy, "UI inactiva " + rect.name);
            foreach(var group in rect.GetComponentsInParent<CanvasGroup>()) Assert.Greater(group.alpha, .9f);
            var canvas = rect.GetComponentInParent<Canvas>();
            Assert.IsNotNull(canvas); Assert.IsTrue(canvas.enabled);
            Vector3 p = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? rect.TransformPoint(rect.rect.center) : _camera.WorldToScreenPoint(rect.TransformPoint(rect.rect.center));
            Assert.IsTrue((canvas.renderMode == RenderMode.ScreenSpaceOverlay || p.z > 0) && p.x > 0 && p.x < Screen.width && p.y > 0 && p.y < Screen.height, "UI fuera de pantalla: " + rect.name + " " + p);
        }
        /// <summary>
        /// Captura el frame tal cual sale por pantalla. Antes renderizaba solo la camara
        /// principal, y desde que la UI vive en una camara de overlay del stack de URP eso
        /// dejaba fuera toda la interfaz: la captura mentia justo sobre lo que hay que revisar.
        /// </summary>
        /// <summary>
        /// La franja visible de cada fila —la fila menos el borde transparente de su sprite,
        /// 16/3 arriba y abajo— tiene que ser al menos tan alta como su nombre.
        /// </summary>
        private static void AssertRowsHoldTheirText(Transform list)
        {
            // Las filas viven en la barra que sigue a la cabeza, no bajo la vista, que queda
            // apagada. Sin filas no hay nada que afirmar, y eso sería un falso verde.
            Transform[] rows = list.GetComponentsInChildren<Transform>(false).Where(t => t.name.StartsWith("Row · ")).ToArray();
            Assert.IsNotEmpty(rows, "«Mi preparación» abierta sin filas a la vista");
            foreach (Transform row in rows)
            {
                var label = (RectTransform)row.Find("Label");
                var text = label.GetComponent<TMP_Text>();
                float band = ((RectTransform)row).rect.height - 2f * 16f / 3f;
                float needed = text.GetPreferredValues(text.text, label.rect.width, 0f).y;
                Assert.GreaterOrEqual(band + .5f, needed, string.Format(
                    "La franja de '{0}' mide {1:0.0} y su texto {2:0.0} (fila {3:0.0}, ancho {4:0.0}, letra {5:0.0})",
                    text.text, band, needed, ((RectTransform)row).rect.height, label.rect.width, text.fontSize));
            }
        }

        /// <summary>
        /// Revisión 24-11, Fase 2 (T5): con todo pendiente, y luego con el rayo sobre un punto —un evento
        /// de puntero de verdad, como en <see cref="AssertInspectionCues"/>—: su aro enfocado, el nombre en
        /// el callout y su contorno azul. Al soltarlo el callout se va.
        /// </summary>
        private IEnumerator CapturePhase2Focus()
        {
            yield return Capture("f2-1-pendientes");
            SafetyItemSO item = _director.CurrentZone.Items.First();
            var entity = Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsSortMode.None).Single(e => e.ItemId == item.ItemId);
            var marker = entity.GetComponent<InspectionMarker>();
            var pointer = new PointerEventData(EventSystem.current);
            ExecuteEvents.ExecuteHierarchy(entity.gameObject, pointer, ExecuteEvents.pointerEnterHandler);
            yield return new WaitForSecondsRealtime(FeedbackTiming.FocusEntry + .1f);
            Assert.IsTrue(marker.IsCalloutVisible && marker.IsLabelVisible, "Con foco, el aro dice el nombre de " + item.ItemId);
            Assert.IsFalse(string.IsNullOrWhiteSpace(marker.LabelText) || marker.LabelText.StartsWith("M1/"),
                "Callout sin nombre traducido: " + marker.LabelText);
            yield return Capture("f2-2-foco-nombre");
            ExecuteEvents.ExecuteHierarchy(entity.gameObject, pointer, ExecuteEvents.pointerExitHandler);
            yield return null;
            Assert.IsFalse(marker.IsCalloutVisible, "Sin foco, el callout de " + item.ItemId + " se va");
        }

        private IEnumerator Capture(string name)
        {
            const string folder = "Docs/verification/module01";
            System.IO.Directory.CreateDirectory(folder);
            yield return PanelsSettle();
            // En -batchmode no hay Game View y ScreenCapture no escribe nada: se renderiza la
            // cámara principal —con su stack, donde vive la UI— a una textura.
            if (Application.isBatchMode)
            {
                // Un frame normal: WaitForEndOfFrame no vuelve en batchmode.
                yield return null;
                CaptureCamera(folder + "/" + name + _captureTag + ".png");
                yield break;
            }
            // CaptureScreenshot a archivo, no CaptureScreenshotAsTexture: la variante en memoria
            // devolvia el frame sin la UI desde que esta vive en la camara de overlay del stack.
            string path = folder + "/" + name + _captureTag + ".png";
            // Exigir escritura NUEVA, no solo que el archivo exista: si el borrado falla, un
            // File.Exists sobre la captura vieja da verde y la evidencia queda caducada.
            System.DateTime before = System.IO.File.Exists(path)
                ? System.IO.File.GetLastWriteTimeUtc(path)
                : System.DateTime.MinValue;
            ScreenCapture.CaptureScreenshot(path);
            float until = Time.realtimeSinceStartup + 10f;
            while (Time.realtimeSinceStartup < until
                   && (!System.IO.File.Exists(path) || System.IO.File.GetLastWriteTimeUtc(path) <= before))
                yield return null;
            Assert.Greater(System.IO.File.GetLastWriteTimeUtc(path), before,
                "La captura '" + name + _captureTag + "' no se reescribio: la evidencia seria la de la corrida anterior.");
        }
        private static void CaptureCamera(string path, int width = 1600, int height = 900)
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                Debug.LogWarning("[test] Sin cámara principal para la captura " + path);
                return;
            }
            var rt = new RenderTexture(width, height, 24);
            RenderTexture prevTarget = cam.targetTexture, prevActive = RenderTexture.active;
            // La UI la dibuja la cámara de overlay del stack, que no se renderiza sola: durante la
            // foto la base se queda con sus capas y con los canvas que miraban a otra cámara.
            int prevMask = cam.cullingMask;
            foreach (Camera other in Camera.allCameras)
                if (other != cam)
                    cam.cullingMask |= other.cullingMask;
            var canvases = new List<(Canvas Canvas, RenderMode Mode, Camera Camera, float Plane)>();
            foreach (Canvas c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                if (c.isRootCanvas && c.renderMode != RenderMode.WorldSpace)
                {
                    canvases.Add((c, c.renderMode, c.worldCamera, c.planeDistance));
                    c.renderMode = RenderMode.ScreenSpaceCamera;
                    c.worldCamera = cam;
                    c.planeDistance = cam.nearClipPlane + .05f;
                }
            Canvas.ForceUpdateCanvases();
            cam.targetTexture = rt;
            cam.Render();
            cam.cullingMask = prevMask;
            foreach (var c in canvases)
            {
                c.Canvas.renderMode = c.Mode;
                c.Canvas.worldCamera = c.Camera;
                c.Canvas.planeDistance = c.Plane;
            }
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            cam.targetTexture = prevTarget;
            RenderTexture.active = prevActive;
            System.IO.File.WriteAllBytes(path, path.EndsWith(".jpg") ? tex.EncodeToJPG(85) : tex.EncodeToPNG());
            Object.Destroy(tex);
            rt.Release();
            Object.Destroy(rt);
        }

        private static string Path(Transform t)
        {
            string path = t.name;
            for (Transform p = t.parent; p != null; p = p.parent) path = p.name + "/" + path;
            return path;
        }
        private static GameObject FindIncludingInactive(string name) =>
            Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .FirstOrDefault(g => g.name == name);
        private static void SetField(object o, string name, object value) =>
            o.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(o, value);
        private static T Field<T>(object o, string name) => (T)o.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(o);
        /// <summary>
        /// Elementos cuyos terminos todavia no estan en I2, con su motivo. La lista esta aqui a
        /// proposito y no se desactiva la comprobacion: lo que no esta traducido sale en pantalla
        /// como la clave cruda, y eso no puede llegar a una demo sin que nadie se entere.
        /// <para>
        /// <b>Vacia desde el 2026-10-16</b>, cuando los 101 terminos del modulo entraron a I2
        /// bajo la categoria <c>M1/</c>. El test avisa en los dos sentidos: si falta una
        /// traduccion revienta por la clave cruda, y si se traduce algo que sigue en esta lista
        /// revienta pidiendo que se quite de aqui. Asi la deuda no se queda declarada de mas.
        /// </para>
        /// </summary>
        private static readonly string[] SinTraducirTodavia = { };

        private static bool PendienteDeTraducir(string itemId) =>
            System.Array.IndexOf(SinTraducirTodavia, itemId) >= 0;

        private static IEnumerator WaitFor(System.Func<bool> condition, string label, float seconds = 5)
        { yield return WaitFor(condition, () => label, seconds); }
        /// <summary>Mensaje diferido: se arma al expirar, con el estado real en vez de un "Timeout" pelado.</summary>
        private static IEnumerator WaitFor(System.Func<bool> condition, System.Func<string> label, float seconds = 5)
        { float until = Time.realtimeSinceStartup + seconds; while (!condition() && Time.realtimeSinceStartup < until) yield return null; Assert.IsTrue(condition(), "Timeout: " + label()); }
        private void Collect(string message, string stack, LogType type)
        { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) if (message.Contains("Module01") || stack.Contains("RideSafe.Module01")) _problems.Add(message); }
    }
}






