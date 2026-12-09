using System.Collections;
using NUnit.Framework;
using RideSafe.Encounters;
using RideSafe.Module02.AutoHand;
using RideSafe.Riding;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace RideSafe.Module02.Tests
{
    /// <summary>
    /// No es un test: graba la experiencia del M2 para enseñarla, como las demos del módulo 1. Un piloto automático
    /// conduce la ruta entera de corrido, como lo haría una persona —unas veces bien y otras mal, para que se vea la
    /// retroalimentación; tras un error vuelve al checkpoint del evento, como en la experiencia— y se
    /// guarda un JPG por frame con su instante real en Docs/verification/demo/m2; el mp4 lo arma ffmpeg.
    /// Solo corre si se pide por su nombre.
    /// </summary>
    public class Module02RouteDemo
    {
        private const string ScenePath = "Assets/_Project/Module02/Scenes/M02_Ruta.unity";
        private const float Cruise = 0.85f;  // fracción del acelerador: ~25 km/h en modo Normal
        private const float Careful = 0.45f; // al acercarse a un cruce con cuidado
        private const float ReadSeconds = 8f;

        private RideRigSpike _spike;
        private IRideVehicle _vehicle;
        private DesktopRideInput _input;
        private FreezeOverlay _overlay;

        /// <summary>
        /// El vídeo de la entrega (Charlie, 09-12: uno solo, mixto): unos eventos bien a la primera y otros mal, para
        /// que se vean la retroalimentación, los checkpoints y el cierre. T1 mal (explicación y vuelta al garaje), T2 y
        /// E1 bien, E2 mal (accidente: suspende la evaluación), T3 bien; al final, repetir el módulo.
        /// </summary>
        [UnityTest, Explicit, Timeout(3600000)]
        public IEnumerator Demo_video_m2_completo() => Route("Docs/verification/demo/m2", "T1", "E2");

        /// <summary>Sin errores: cada evento bien a la primera; aprueba la evaluación y completa el módulo.</summary>
        [UnityTest, Explicit, Timeout(3600000)]
        public IEnumerator Demo_video_m2_sin_errores() => Route("Docs/verification/demo/m2_ok");

        private IEnumerator Route(string folder, params string[] wrong)
        {
            bool Wrong(string id) => System.Array.IndexOf(wrong, id) >= 0;
            yield return Load();
            var recorder = new GameObject("DemoRecorder").AddComponent<FrameRecorder>();
            recorder.Folder = System.IO.Path.GetFullPath(folder);
            try
            {
                yield return Hold(2f);
                // Una sola pasada de corrido, en el orden de la calle (vídeo de Daniel): T1, T2, E1, E2, T3.
                // Carril bici del tramo A (hacia +z) y del tramo B (hacia +x), leídos de las marcas.
                float laneA = Mark("P2_Espera_AntesDeLaT").x;
                float laneB = Mark("T2_Espera_AntesDeLaCebra").z;

                // T1 mal: sale con prisa a la calle sin esperar al auto que viene por la izquierda (despacio, el auto
                // pasa antes y no hay conflicto).
                Vector3 observation = Mark("P1_Espera_PuntoObservacion");
                if (Wrong("T1"))
                {
                    yield return DriveTo(observation + Vector3.left * 5f, Cruise, until: () => Time.timeScale == 0f);
                    yield return ReadAndRetry(ReadSeconds);
                }
                // T1 bien: para antes de la acera, se asoma, deja pasar el auto y gira a la derecha al carril más
                // cercano, por fuera de los autos estacionados.
                yield return DriveTo(Mark("P1_Espera_AntesDeLaAcera"), Careful, stop: true);
                yield return Hold(1.5f);
                yield return DriveTo(observation, 0.3f, stop: true);
                yield return WaitPassed("T1");
                // El barrio no tiene carril bici y los autos estacionados ocupan x≈3: va por el carril de circulación
                // hasta pasar C1, y ahí entra al carril bici de la avenida.
                const float residentialLane = 1.2f;
                float c1 = Mark("C1_Espera_LineaPare_STOP").z;
                yield return Through(Careful, new Vector3(2f, 0f, 32.5f), new Vector3(residentialLane, 0f, 40f));
                yield return DriveTo(new Vector3(residentialLane, 0f, c1 - 12f), Cruise);

                // C1: STOP.
                yield return StopAt(new Vector3(residentialLane, 0f, c1 - 1.5f), 1.5f);
                yield return Through(Careful, new Vector3(residentialLane, 0f, c1 + 8f), new Vector3(laneA, 0f, c1 + 24f));

                // T2 mal y después bien (vuelve a su checkpoint, 60 m antes).
                yield return Encounter(Wrong("T2"), "T2", new Vector3(laneA, 0f, Mark("P2_Conflicto_GiroIzquierda_T").z + 25f),
                    "P2_Espera_AntesDeLaT", "P2_Conflicto_GiroIzquierda_T");

                // E1 (evaluación, bien): espera antes del acceso mientras sale el compacto.
                yield return DriveTo(new Vector3(laneA, 0f, Mark("T1_Espera_AntesDelAcceso").z - 8f), Cruise);
                yield return DriveTo(Mark("T1_Espera_AntesDelAcceso"), Careful, stop: true);
                yield return WaitPassed("E1");

                // G: PARE en todas las vías y giro a la derecha al tramo B.
                yield return StopAt(new Vector3(laneA, 0f, Mark("G_Espera_LineaPare_TodasLasVias").z - 1f), 1.5f);
                // La esquina es en ángulo recto en (5,4; 554,5) (foto cenital, M02CityProbe.TopDown) y la bici gira con
                // un radio mínimo de ~3,8 m (45°/s en modo Normal): no cabe girar directo al carril bici del tramo B.
                // Como una bici real, pasa la esquina, abre el giro por el carril de autos y vuelve al carril bici.
                yield return Through(0.3f, new Vector3(laneA - 0.3f, 0f, laneB + 1.2f), new Vector3(laneA + 2.3f, 0f, laneB + 3.3f),
                    new Vector3(laneA + 7.3f, 0f, laneB + 3f));
                yield return Through(Careful, new Vector3(laneA + 17f, 0f, laneB + 0.3f), new Vector3(25f, 0f, laneB));

                // C3: semáforo. shortcut: el piloto para siempre 2 s, no lee la fase del semáforo.
                yield return StopAt(new Vector3(Mark("C3_Espera_LineaPare_Semaforo").x - 1.2f, 0f, laneB), 2f);

                // E2 mal (solo «Has tenido un accidente») y después bien.
                yield return Encounter(Wrong("E2"), "E2", new Vector3(Mark("T2_Conflicto_CebraParque").x + 15f, 0f, laneB),
                    "T2_Espera_AntesDeLaCebra", "T2_Conflicto_CebraParque", readSeconds: 4f);

                // T3 mal y después bien: la zona escolar cierra el recorrido.
                yield return Encounter(Wrong("T3"), "T3", new Vector3(Mark("P3_Conflicto_CruceEscolarElevado").x + 15f, 0f, laneB),
                    "P3_Espera_AntesDeLaMeseta", "P3_Conflicto_CruceEscolarElevado");
                Set(0f, 0f, 0f); // parado tras la zona escolar: el resumen congela la escena, el piloto no conduce

                // Cierre del módulo: resumen de la evaluación y tarjeta final (y, si suspende, de vuelta al garaje).
                ModuleClose close = Object.FindAnyObjectByType<ModuleClose>();
                for (float end = Time.realtimeSinceStartup + 20f; close.Current != ModuleClose.Step.Summary && Time.realtimeSinceStartup < end;)
                    yield return null;
                Assert.AreEqual(ModuleClose.Step.Summary, close.Current, "no salió el resumen");
                Set(0f, 0f, 0f);
                // El resumen y la tarjeta final se cierran solos (la final, al acabar su voz).
                for (float end = Time.realtimeSinceStartup + 60f; close.Current != ModuleClose.Step.Riding && close.Current != ModuleClose.Step.Done
                     && Time.realtimeSinceStartup < end;)
                    yield return null;
                yield return Hold(3f);
                System.IO.File.WriteAllText(recorder.Folder + "/estado.txt", Phases("T1", "T2", "E1", "E2", "T3") + "aprobado " + close.Passed);
                Assert.AreEqual(!Wrong("E1") && !Wrong("E2"), close.Passed, "resultado de la evaluación");
            }
            finally
            {
                Object.Destroy(recorder.gameObject);
                Time.timeScale = 1f;
            }
        }

        /// <summary>
        /// Fotos de las tres pantallas de los eventos (explicación, «Bien», accidente) para compararlas con el M1
        /// sin grabar el vídeo entero. En RIDESAFE_DIAG_OUT (carpeta) o en Docs/verification/module02.
        /// </summary>
        [UnityTest, Explicit, Timeout(1800000)]
        public IEnumerator Capture_m2_ui()
        {
            yield return Load();
            string folder = System.Environment.GetEnvironmentVariable("RIDESAFE_DIAG_OUT") ?? "Docs/verification/module02";
            System.IO.Directory.CreateDirectory(folder);
            yield return Cut("Start_T2");
            yield return DriveTo(Mark("P2_Conflicto_GiroIzquierda_T") + Vector3.forward * 25f, Cruise, until: () => Time.timeScale == 0f);
            yield return Hold(1f);
            FrameRecorder.Capture(folder + "/ui_explicacion.jpg");
            Set(0f, 0f, 0f);
            _overlay.Confirm();
            yield return Hold(1.5f);
            Vector3 w = Mark("P2_Espera_AntesDeLaT");
            yield return DriveTo(w - (Mark("P2_Conflicto_GiroIzquierda_T") - w).normalized * 1f, Careful, stop: true);
            yield return WaitPassed("T2");
            yield return Hold(0.5f);
            FrameRecorder.Capture(folder + "/ui_bien.jpg");
            yield return Cut("Start_E2");
            yield return DriveTo(Mark("T2_Conflicto_CebraParque") + Vector3.right * 15f, Cruise, until: () => Time.timeScale == 0f);
            yield return Hold(1f);
            FrameRecorder.Capture(folder + "/ui_accidente.jpg");
            Set(0f, 0f, 0f);
            _overlay.Confirm();
            yield return Hold(1.5f);
            yield return Cut("Start_T3");
            yield return Encounter(false, "T3", Vector3.zero, "P3_Espera_AntesDeLaMeseta", "P3_Conflicto_CruceEscolarElevado");
            ModuleClose close = Object.FindAnyObjectByType<ModuleClose>();
            for (float end = Time.realtimeSinceStartup + 20f; close.Current != ModuleClose.Step.Summary && Time.realtimeSinceStartup < end;)
                yield return null;
            yield return Hold(1f);
            FrameRecorder.Capture(folder + "/ui_resumen.jpg");
            _overlay.Confirm();
            yield return Hold(1f);
            FrameRecorder.Capture(folder + "/ui_final.jpg");
            Time.timeScale = 1f;
        }

        /// <summary>Diagnóstico corto: T1 mal y bien, y T3 mal y bien, sin grabar. Escribe las fases.</summary>
        [UnityTest, Explicit, Timeout(1800000)]
        public IEnumerator Diag_t1_t3()
        {
            yield return Load();
            var log = new System.Text.StringBuilder();
            yield return DriveTo(Mark("P1_Espera_PuntoObservacion") + Vector3.left * 5f, Cruise, until: () => Time.timeScale == 0f);
            log.AppendLine("T1 fallo: timeScale=" + Time.timeScale + " " + Phases("T1"));
            yield return ReadAndRetry(1f);
            yield return DriveTo(Mark("P1_Espera_AntesDeLaAcera"), Careful, stop: true);
            log.AppendLine("en la acera: bici " + _vehicle.Pose.position.ToString("F2") + " " + Phases("T1"));
            yield return Hold(1.5f);
            yield return DriveTo(Mark("P1_Espera_PuntoObservacion"), 0.3f, stop: true);
            log.AppendLine("en observación: bici " + _vehicle.Pose.position.ToString("F2") + " " + Phases("T1"));
            yield return WaitPassed("T1");
            log.AppendLine("tras esperar: " + Phases("T1") + " timeScale=" + Time.timeScale);
            yield return Cut("Start_T3");
            yield return DriveTo(Mark("P3_Conflicto_CruceEscolarElevado") + Vector3.right * 15f, Cruise, until: () => Time.timeScale == 0f);
            log.AppendLine("T3 fallo: timeScale=" + Time.timeScale + " " + Phases("T3"));
            yield return ReadAndRetry(1f);
            Vector3 w = Mark("P3_Espera_AntesDeLaMeseta");
            yield return DriveTo(w - (Mark("P3_Conflicto_CruceEscolarElevado") - w).normalized * 1f, Careful, stop: true);
            log.AppendLine("T3 parado: bici " + _vehicle.Pose.position.ToString("F2") + " timeScale=" + Time.timeScale + " " + Phases("T3"));
            yield return WaitPassed("T3");
            log.AppendLine("T3 final: timeScale=" + Time.timeScale + " " + Phases("T3"));
            System.IO.File.WriteAllText(System.Environment.GetEnvironmentVariable("RIDESAFE_DIAG_OUT") ?? "Logs/diag-demo.txt", log.ToString());
            Time.timeScale = 1f;
        }

        /// <summary>Con errores, falla y repite cediendo; sin errores, cede a la primera.</summary>
        private IEnumerator Encounter(bool mistakes, string id, Vector3 through, string wait, string conflict, float readSeconds = ReadSeconds)
        {
            if (mistakes)
            {
                yield return FailThenYield(id, through, wait, conflict, readSeconds);
                yield break;
            }
            Vector3 w = Mark(wait);
            yield return DriveTo(w - (Mark(conflict) - w).normalized * 1f, Careful, stop: true);
            yield return WaitPassed(id);
            yield return Hold(1f);
        }

        /// <summary>Va recto sin ceder hasta que congela, deja leer, confirma y lo repite cediendo.</summary>
        private IEnumerator FailThenYield(string id, Vector3 through, string wait, string conflict, float readSeconds = ReadSeconds)
        {
            yield return DriveTo(through, Cruise, until: () => Time.timeScale == 0f);
            Assert.AreEqual(0f, Time.timeScale, id + " no congeló");
            yield return WaitClosed();
            Vector3 w = Mark(wait);
            yield return DriveTo(w - (Mark(conflict) - w).normalized * 1f, Careful, stop: true);
            yield return WaitPassed(id);
            yield return Hold(1f);
        }

        /// <summary>Deja leer la pantalla gris y confirma: vuelve al checkpoint del evento.</summary>
        private IEnumerator ReadAndRetry(float readSeconds)
        {
            Assert.AreEqual(0f, Time.timeScale, "no congeló");
            yield return WaitClosed();
        }

        /// <summary>
        /// Suelta el acelerador (la bici no vuelve a arrancar con él apretado, RideRigSpike) y deja que la tarjeta se
        /// cierre sola cuando acaba la voz, como en la experiencia (Charlie, 09-12).
        /// </summary>
        private IEnumerator WaitClosed()
        {
            Set(0f, 0f, 0f);
            for (float end = Time.realtimeSinceStartup + 60f; _overlay.Visible && Time.realtimeSinceStartup < end;)
                yield return null;
            Assert.IsFalse(_overlay.Visible, "la tarjeta no se cerró sola");
            yield return Hold(1.5f);
        }

        /// <summary>Pasa por cada punto sin detenerse.</summary>
        private IEnumerator Through(float throttle, params Vector3[] points)
        {
            foreach (Vector3 point in points)
                yield return DriveTo(point, throttle);
        }

        /// <summary>Para antes de una línea (STOP, PARE, semáforo), espera y sigue.</summary>
        private IEnumerator StopAt(Vector3 point, float seconds)
        {
            yield return DriveTo(point, Careful, stop: true);
            yield return Hold(seconds);
        }

        /// <summary>Solo para el diagnóstico: salta al checkpoint de un evento. La demo va de corrido.</summary>
        private IEnumerator Cut(string checkpoint)
        {
            Transform point = GameObject.Find(checkpoint).transform;
            Set(0f, 0f, 0f);
            _vehicle.PlaceAt(new Pose(point.position, point.rotation));
            yield return Hold(1f);
        }

        private static string Phases(params string[] ids)
        {
            var text = new System.Text.StringBuilder();
            foreach (string id in ids)
                text.AppendLine(id + " " + GameObject.Find(id + "_Director").GetComponent<EncounterDirector>().Run.Phase);
            return text.ToString();
        }

        private IEnumerator WaitPassed(string id)
        {
            EncounterDirector director = GameObject.Find(id + "_Director").GetComponent<EncounterDirector>();
            for (float end = Time.realtimeSinceStartup + 40f; director.Run.Phase != EncounterPhase.Passed && Time.timeScale > 0f && Time.realtimeSinceStartup < end;)
                yield return null;
            if (Time.timeScale == 0f) // un congelado inesperado: se lee y se sigue, para no quedarse parado
            {
                Debug.Log("[Demo] " + id + ": congelado inesperado al esperar que se supere");
                yield return ReadAndRetry(4f);
            }
        }

        private IEnumerator Load()
        {
            LogAssert.ignoreFailingMessages = true;
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            _spike = Object.FindAnyObjectByType<RideRigSpike>();
            _vehicle = _spike.GetComponent<RideRigVehicle>();
            _overlay = Object.FindAnyObjectByType<FreezeOverlay>();
            var loader = Object.FindAnyObjectByType<AdditiveSceneLoader>();
            for (float end = Time.realtimeSinceStartup + 240f; !(loader.IsLoaded && AllReady()) && Time.realtimeSinceStartup < end;)
                yield return null;
            Assert.IsTrue(AllReady(), "la ciudad o algún evento no cargaron");
            ((MonoBehaviour)_spike.GetComponent("DesktopRideKeyboard")).enabled = false;
            _input = _spike.GetComponent<DesktopRideInput>();
            _input.enabled = true;
            _spike.Mount();
        }

        private static bool AllReady()
        {
            foreach (EncounterDirector director in Object.FindObjectsByType<EncounterDirector>(FindObjectsSortMode.None))
                if (!director.Ready)
                    return false;
            return true;
        }

        private static Vector3 Mark(string name) => GameObject.Find(name).transform.position;

        /// <summary>Persecución pura hacia el punto; frena al llegar si se pide. Se corta si <paramref name="until"/>.</summary>
        private IEnumerator DriveTo(Vector3 target, float throttle, bool stop = false, System.Func<bool> until = null, float reach = 2f)
        {
            for (float end = Time.realtimeSinceStartup + 120f; Time.realtimeSinceStartup < end;)
            {
                if (until != null && until())
                    yield break;
                Pose pose = _vehicle.Pose;
                Vector3 to = Vector3.ProjectOnPlane(target - pose.position, Vector3.up);
                float distance = to.magnitude;
                if (distance < (stop ? 0.6f : reach))
                    break;
                float angle = Vector3.SignedAngle(pose.rotation * Vector3.forward, to, Vector3.up);
                // Frena a fondo con margen (v²/2a con a = 4 m/s², más 1,5 m), como quien cede de verdad.
                bool braking = stop && distance < _vehicle.Speed * _vehicle.Speed / 8f + 1.5f;
                if (braking && _vehicle.Speed < 0.05f)
                    break; // ya parado antes del punto: ahí se queda
                Set(Mathf.Clamp(angle / 25f, -1f, 1f), braking ? 0f : throttle, braking ? 1f : 0f);
                yield return null;
            }
            if (!stop)
                yield break;
            for (float end = Time.realtimeSinceStartup + 6f; _vehicle.Speed > 0.05f && Time.realtimeSinceStartup < end;)
            {
                Set(0f, 0f, 1f);
                yield return null;
            }
            Set(0f, 0f, 0f);
        }

        private void Set(float steering, float throttle, float brake) =>
            _input.Values = new RideInputState
            {
                Steering = steering, Throttle = throttle, FrontBrake = brake, RearBrake = brake,
                LeftTracked = true, RightTracked = true, MappingValid = true
            };

        private static IEnumerator Hold(float seconds)
        {
            for (float end = Time.realtimeSinceStartup + seconds; Time.realtimeSinceStartup < end;)
                yield return null;
        }

        /// <summary>Un JPG por frame de la cámara principal con su instante real (frames.txt).</summary>
        private class FrameRecorder : MonoBehaviour
        {
            public string Folder;
            private System.IO.StreamWriter _frames;
            private float _t0;
            private float _last;
            private int _n;

            private IEnumerator Start()
            {
                // Se vacía la carpeta, no se borra: si algún proceso la tiene abierta (una consola dentro de ella),
                // borrarla falla y no se graba nada (09-12).
                System.IO.Directory.CreateDirectory(Folder);
                foreach (string old in System.IO.Directory.GetFiles(Folder))
                    System.IO.File.Delete(old);
                _frames = new System.IO.StreamWriter(Folder + "/frames.txt");
                // Cuándo empieza cada locución, con el mismo reloj que los fotogramas: el vídeo la mezcla ahí.
                _voices = new System.IO.StreamWriter(Folder + "/voces.txt");
                FreezeOverlay.VoiceStarted += OnVoice;
                _t0 = Time.realtimeSinceStartup;
                while (true)
                {
                    yield return null; // en batchmode WaitForEndOfFrame no llega nunca
                    if (Time.realtimeSinceStartup - _last < 1f / 30f)
                        continue; // 30 fps bastan para el vídeo
                    _last = Time.realtimeSinceStartup;
                    if (!Capture(Folder + "/f" + _n.ToString("D6") + ".jpg"))
                        continue;
                    _frames.WriteLine(_n + " " + (Time.realtimeSinceStartup - _t0).ToString("F3", System.Globalization.CultureInfo.InvariantCulture));
                    if (_n % 100 == 0)
                        _frames.Flush();
                    _n++;
                }
            }

            /// <summary>La cámara de la cabeza del alumno: lo que ve con el visor.</summary>
            internal static bool Capture(string path)
            {
                var player = Object.FindAnyObjectByType<Autohand.AutoHandPlayer>();
                Camera cam = player != null ? player.headCamera : Camera.main;
                if (cam == null)
                    return false;
                var rt = RenderTexture.GetTemporary(1280, 720, 24);
                RenderTexture previousTarget = cam.targetTexture, previousActive = RenderTexture.active;
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;
                var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                cam.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                RenderTexture.ReleaseTemporary(rt);
                System.IO.File.WriteAllBytes(path, image.EncodeToJPG(85));
                Object.Destroy(image);
                return true;
            }

            private System.IO.StreamWriter _voices;

            private void OnVoice(string clip) =>
                _voices.WriteLine((Time.realtimeSinceStartup - _t0).ToString("F3", System.Globalization.CultureInfo.InvariantCulture) + " " + clip);

            private void OnDestroy()
            {
                FreezeOverlay.VoiceStarted -= OnVoice;
                _frames?.Close();
                _voices?.Close();
            }
        }
    }
}
