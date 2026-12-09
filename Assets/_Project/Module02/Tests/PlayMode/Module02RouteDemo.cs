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
    /// conduce como lo haría una persona —unas veces bien y otras mal, para que se vea la retroalimentación— y se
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
        private RunSession _session;
        private FreezeOverlay _overlay;

        [UnityTest, Explicit, Timeout(3600000)]
        public IEnumerator Demo_video_m2_completo()
        {
            yield return Load();
            var recorder = new GameObject("DemoRecorder").AddComponent<FrameRecorder>();
            recorder.Folder = System.IO.Path.GetFullPath("Docs/verification/demo/m2");
            try
            {
                yield return Hold(2f);

                // ── Entrenamiento ──
                // T1 mal: sale sin parar antes de la acera. Después bien: para, se asoma, deja pasar el auto y sale.
                yield return DriveTo(Mark("P1_Espera_PuntoObservacion"), Careful, until: () => Time.timeScale == 0f);
                yield return ReadAndRetry(ReadSeconds);
                yield return DriveTo(Mark("P1_Espera_AntesDeLaAcera"), Careful, stop: true);
                yield return Hold(1.5f);
                yield return DriveTo(Mark("P1_Espera_PuntoObservacion"), 0.3f, stop: true);
                yield return WaitPassed("T1");
                Vector3 laneA = Mark("P2_Espera_AntesDeLaT");
                yield return DriveTo(new Vector3(laneA.x, 0f, Mark("P1_Espera_PuntoObservacion").z + 10f), Careful);
                yield return Hold(3f); // que se lea la confirmación

                // T2 mal y después bien (corte al checkpoint de T2, 60 m antes).
                yield return Cut("Start_T2");
                yield return FailThenYield("T2", laneA + Vector3.forward * 25f, "P2_Espera_AntesDeLaT", "P2_Conflicto_GiroIzquierda_T");
                yield return DriveTo(laneA + Vector3.forward * 30f, Careful);
                yield return Hold(2f);

                // T3 mal y después bien.
                yield return Cut("Start_T3");
                yield return FailThenYield("T3", Mark("P3_Conflicto_CruceEscolarElevado") + Vector3.right * 15f,
                    "P3_Espera_AntesDeLaMeseta", "P3_Conflicto_CruceEscolarElevado");
                yield return DriveTo(Mark("P3_Conflicto_CruceEscolarElevado") + Vector3.right * 15f, Careful);

                // ── Salto a la evaluación (automático al superar T1–T3) ──
                System.IO.File.WriteAllText(recorder.Folder + "/estado.txt", Phases("T1", "T2", "T3"));
                Set(0f, 0f, 0f); // suelta el acelerador: tras el salto la bici no arranca con él apretado
                for (float end = Time.realtimeSinceStartup + 15f; _session.Mode == global::RideSafe.Encounters.RunMode.Training && Time.realtimeSinceStartup < end;)
                    yield return null;
                Assert.AreEqual(global::RideSafe.Encounters.RunMode.Evaluation, _session.Mode, "no saltó a la evaluación");
                yield return Hold(2f);

                // E1 bien: espera antes del acceso mientras sale el compacto (sin confirmación: es evaluación).
                yield return DriveTo(Mark("T1_Espera_AntesDelAcceso"), Careful, stop: true);
                yield return WaitPassed("E1");
                yield return DriveTo(Mark("T1_Conflicto_SalidaComercial") + Vector3.forward * 15f, Careful);

                // E2 mal (solo «Has tenido un accidente») y después bien.
                yield return Cut("Start_E2");
                yield return FailThenYield("E2", Mark("T2_Conflicto_CebraParque") + Vector3.right * 15f,
                    "T2_Espera_AntesDeLaCebra", "T2_Conflicto_CebraParque", readSeconds: 4f);
                yield return DriveTo(Mark("T2_Conflicto_CebraParque") + Vector3.right * 15f, Careful);
                yield return Hold(1f);
            }
            finally
            {
                Object.Destroy(recorder.gameObject);
                Time.timeScale = 1f;
            }
        }

        /// <summary>Diagnóstico corto: T1 mal y bien, y T3 mal y bien, sin grabar. Escribe las fases.</summary>
        [UnityTest, Explicit, Timeout(1800000)]
        public IEnumerator Diag_t1_t3()
        {
            yield return Load();
            var log = new System.Text.StringBuilder();
            yield return DriveTo(Mark("P1_Espera_PuntoObservacion"), Careful, until: () => Time.timeScale == 0f);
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

        /// <summary>Va recto sin ceder hasta que congela, deja leer, confirma y lo repite cediendo.</summary>
        private IEnumerator FailThenYield(string id, Vector3 through, string wait, string conflict, float readSeconds = ReadSeconds)
        {
            yield return DriveTo(through, Cruise, until: () => Time.timeScale == 0f);
            Assert.AreEqual(0f, Time.timeScale, id + " no congeló");
            yield return Hold(readSeconds);
            Set(0f, 0f, 0f); // suelta el acelerador: la bici no vuelve a arrancar con él apretado (RideRigSpike)
            _overlay.Confirm();
            yield return Hold(1.5f);
            Vector3 w = Mark(wait);
            yield return DriveTo(w - (Mark(conflict) - w).normalized * 1f, Careful, stop: true);
            yield return WaitPassed(id);
            yield return Hold(1f);
        }

        /// <summary>Deja leer la pantalla gris y confirma: vuelve al checkpoint del evento.</summary>
        private IEnumerator ReadAndRetry(float readSeconds)
        {
            Assert.AreEqual(0f, Time.timeScale, "no congeló");
            yield return Hold(readSeconds);
            Set(0f, 0f, 0f); // suelta el acelerador: la bici no vuelve a arrancar con él apretado (RideRigSpike)
            _overlay.Confirm();
            yield return Hold(1.5f);
        }

        /// <summary>Corte de edición: salta al checkpoint del siguiente evento (en VR se llega conduciendo).</summary>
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
            _session = Object.FindAnyObjectByType<RunSession>();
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
        private IEnumerator DriveTo(Vector3 target, float throttle, bool stop = false, System.Func<bool> until = null)
        {
            for (float end = Time.realtimeSinceStartup + 120f; Time.realtimeSinceStartup < end;)
            {
                if (until != null && until())
                    yield break;
                Pose pose = _vehicle.Pose;
                Vector3 to = Vector3.ProjectOnPlane(target - pose.position, Vector3.up);
                float distance = to.magnitude;
                if (distance < (stop ? 0.6f : 2f))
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
            private static bool Capture(string path)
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

            private void OnDestroy() => _frames?.Close();
        }
    }
}
