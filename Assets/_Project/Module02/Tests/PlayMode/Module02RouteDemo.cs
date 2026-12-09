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
    /// No son tests: graban la experiencia del M2 para enseñarla, como las demos del módulo 1. Un piloto
    /// automático conduce como lo haría una persona y se guarda un JPG por frame con su instante real en
    /// Docs/verification/demo/m2-*; el mp4 lo arma ffmpeg. Solo corren si se piden por su nombre.
    /// </summary>
    public class Module02RouteDemo
    {
        private const string ScenePath = "Assets/_Project/Module02/Scenes/M02_Ruta.unity";
        private const float Cruise = 0.6f;   // fracción del acelerador: ~18 km/h en modo Normal
        private const float ReadSeconds = 8f;

        private RideRigSpike _spike;
        private IRideVehicle _vehicle;
        private DesktopRideInput _input;
        private EncounterDirector _t2;
        private FreezeOverlay _overlay;

        [UnityTest, Explicit, Timeout(1800000)]
        public IEnumerator Demo_video_m2_t2_entrenamiento()
        {
            yield return Load();
            var recorder = new GameObject("DemoRecorder").AddComponent<FrameRecorder>();
            recorder.Folder = System.IO.Path.GetFullPath("Docs/verification/demo/m2-t2");
            try
            {
                yield return Hold(2f);

                // T1 (aún sin evaluar): parar antes de la acera, asomarse al punto de observación y salir a la derecha.
                yield return DriveTo("P1_Espera_AntesDeLaAcera", 0.35f, stop: true);
                yield return Hold(1.5f);
                yield return DriveTo("P1_Espera_PuntoObservacion", 0.3f, stop: true);
                yield return Hold(2f);
                Vector3 lane = Mark("P2_Espera_AntesDeLaT");
                Vector3 observation = Mark("P1_Espera_PuntoObservacion");
                yield return DriveTo(new Vector3(lane.x, 0f, observation.z + 8f), 0.35f);

                // Por el ciclocarril hasta T2, sin ceder: se congela antes del contacto.
                yield return DriveTo(new Vector3(lane.x, 0f, lane.z + 20f), Cruise, until: () => Time.timeScale == 0f);
                Assert.AreEqual(0f, Time.timeScale, "T2 no congeló");
                yield return Hold(ReadSeconds);
                _overlay.Confirm();
                yield return Hold(1.5f);

                // Segundo intento: baja la velocidad, espera antes de la trayectoria y sigue cuando pasa la cola.
                yield return DriveTo(lane - (Mark("P2_Conflicto_GiroIzquierda_T") - lane).normalized * 1f, Cruise, stop: true);
                for (float end = Time.realtimeSinceStartup + 25f; _t2.Run.Phase != EncounterPhase.Passed && Time.realtimeSinceStartup < end;)
                    yield return null;
                yield return Hold(1f);
                yield return DriveTo(new Vector3(lane.x, 0f, lane.z + 45f), Cruise);
                yield return Hold(1f);
            }
            finally
            {
                Object.Destroy(recorder.gameObject);
                Time.timeScale = 1f;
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
            _t2 = Object.FindAnyObjectByType<EncounterDirector>();
            _overlay = Object.FindAnyObjectByType<FreezeOverlay>();
            var loader = Object.FindAnyObjectByType<AdditiveSceneLoader>();
            for (float end = Time.realtimeSinceStartup + 240f; !(loader.IsLoaded && _t2.Ready) && Time.realtimeSinceStartup < end;)
                yield return null;
            Assert.IsTrue(_t2.Ready, "la ciudad o T2 no cargaron");
            ((MonoBehaviour)_spike.GetComponent("DesktopRideKeyboard")).enabled = false;
            _input = _spike.GetComponent<DesktopRideInput>();
            _input.enabled = true;
            _spike.Mount();
        }

        private static Vector3 Mark(string name) => GameObject.Find(name).transform.position;

        private IEnumerator DriveTo(string mark, float throttle, bool stop = false) => DriveTo(Mark(mark), throttle, stop);

        /// <summary>Persecución pura hacia el punto; frena al llegar si se pide. Se corta si <paramref name="until"/>.</summary>
        private IEnumerator DriveTo(Vector3 target, float throttle, bool stop = false, System.Func<bool> until = null)
        {
            for (float end = Time.realtimeSinceStartup + 90f; Time.realtimeSinceStartup < end;)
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

        private IEnumerator Hold(float seconds)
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
