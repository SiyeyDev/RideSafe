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
                // T1 bien: para antes de la acera, se asoma, deja pasar el auto de la izquierda y gira a la derecha.
                yield return DriveTo(Mark("P1_Espera_AntesDeLaAcera"), Careful, stop: true);
                yield return Hold(1.5f);
                yield return DriveTo(Mark("P1_Espera_PuntoObservacion"), 0.3f, stop: true);
                yield return WaitPassed("T1");
                yield return Hold(1f);
                Vector3 laneA = Mark("P2_Espera_AntesDeLaT");
                yield return DriveTo(new Vector3(laneA.x, 0f, Mark("P1_Espera_PuntoObservacion").z + 8f), Careful);

                // T2 mal y después bien.
                yield return FailThenYield("T2", laneA + Vector3.forward * 25f, "P2_Espera_AntesDeLaT", "P2_Conflicto_GiroIzquierda_T");
                yield return DriveTo(laneA + Vector3.forward * 40f, Cruise);

                // PARE en todas las vías y giro a la derecha al tramo B.
                Vector3 stopLine = Mark("G_Espera_LineaPare_TodasLasVias");
                Vector3 laneB = Mark("T2_Espera_AntesDeLaCebra");
                yield return DriveTo(new Vector3(laneA.x, 0f, stopLine.z), Cruise, stop: true);
                yield return Hold(1.5f);
                yield return DriveTo(new Vector3(laneA.x + 8f, 0f, laneB.z), Careful);

                // T3 mal y después bien (pasa por la zona de E2 sin que ocurra nada: es de la evaluación).
                yield return FailThenYield("T3", Mark("P3_Conflicto_CruceEscolarElevado") + Vector3.right * 15f,
                    "P3_Espera_AntesDeLaMeseta", "P3_Conflicto_CruceEscolarElevado");
                yield return DriveTo(Mark("P3_Conflicto_CruceEscolarElevado") + Vector3.right * 20f, Careful);

                // ── Salto a la evaluación ──
                for (float end = Time.realtimeSinceStartup + 15f; _session.Mode == global::RideSafe.Encounters.RunMode.Training && Time.realtimeSinceStartup < end;)
                    yield return null;
                Assert.AreEqual(global::RideSafe.Encounters.RunMode.Evaluation, _session.Mode, "no saltó a la evaluación");
                yield return Hold(2f);

                // E1 bien: espera antes del acceso mientras sale el compacto.
                yield return DriveTo(Mark("T1_Espera_AntesDelAcceso"), Careful, stop: true);
                yield return WaitPassed("E1");
                yield return DriveTo(new Vector3(laneA.x, 0f, stopLine.z), Cruise, stop: true);
                yield return Hold(1.5f);
                yield return DriveTo(new Vector3(laneA.x + 8f, 0f, laneB.z), Careful);

                // E2 mal (accidente, sin explicación) y después bien.
                yield return FailThenYield("E2", Mark("T2_Conflicto_CebraParque") + Vector3.right * 15f,
                    "T2_Espera_AntesDeLaCebra", "T2_Conflicto_CebraParque", readSeconds: 4f);
                yield return DriveTo(Mark("T2_Conflicto_CebraParque") + Vector3.right * 25f, Cruise);
                yield return Hold(1f);
            }
            finally
            {
                Object.Destroy(recorder.gameObject);
                Time.timeScale = 1f;
            }
        }

        /// <summary>Va recto sin ceder hasta que congela, deja leer, confirma y lo repite cediendo.</summary>
        private IEnumerator FailThenYield(string id, Vector3 through, string wait, string conflict, float readSeconds = ReadSeconds)
        {
            yield return DriveTo(through, Cruise, until: () => Time.timeScale == 0f);
            Assert.AreEqual(0f, Time.timeScale, id + " no congeló");
            yield return Hold(readSeconds);
            _overlay.Confirm();
            yield return Hold(1.5f);
            Vector3 w = Mark(wait);
            yield return DriveTo(w - (Mark(conflict) - w).normalized * 1f, Careful, stop: true);
            yield return WaitPassed(id);
            yield return Hold(1f);
        }

        private IEnumerator WaitPassed(string id)
        {
            EncounterDirector director = GameObject.Find(id + "_Director").GetComponent<EncounterDirector>();
            for (float end = Time.realtimeSinceStartup + 40f; director.Run.Phase != EncounterPhase.Passed && Time.realtimeSinceStartup < end;)
                yield return null;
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
                bool braking = stop && distance < Mathf.Max(2f, _vehicle.Speed * _vehicle.Speed / 6f);
                Set(Mathf.Clamp(angle / 25f, -1f, 1f), braking ? 0f : throttle, braking ? 0.6f : 0f);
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
            private int _n;

            private IEnumerator Start()
            {
                if (System.IO.Directory.Exists(Folder))
                    System.IO.Directory.Delete(Folder, true);
                System.IO.Directory.CreateDirectory(Folder);
                _frames = new System.IO.StreamWriter(Folder + "/frames.txt");
                _t0 = Time.realtimeSinceStartup;
                while (true)
                {
                    yield return new WaitForEndOfFrame();
                    Capture(Folder + "/f" + _n.ToString("D6") + ".jpg");
                    _frames.WriteLine(_n + " " + (Time.realtimeSinceStartup - _t0).ToString("F3", System.Globalization.CultureInfo.InvariantCulture));
                    _n++;
                }
            }

            private static void Capture(string path)
            {
                Camera cam = Camera.main;
                if (cam == null)
                    return;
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
            }

            private void OnDestroy() => _frames?.Close();
        }
    }
}
