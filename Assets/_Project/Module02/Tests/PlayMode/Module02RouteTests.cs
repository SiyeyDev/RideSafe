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
    /// <summary>M02_Ruta: la ciudad de Daniel con la bici y el evento T2, sin visor.</summary>
    public class Module02RouteTests
    {
        private const string ScenePath = "Assets/_Project/Module02/Scenes/M02_Ruta.unity";

        private RideRigSpike _spike;
        private IRideVehicle _vehicle;
        private EncounterDirector _t2;
        private FreezeOverlay _overlay;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            LogAssert.ignoreFailingMessages = true; // Sin visor: los avisos de Auto Hand/OpenXR no son nuestros.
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
            Assert.IsTrue(loader.IsLoaded, "la ciudad no cargó");
            Assert.IsTrue(_t2.Ready, "T2 no encontró sus marcas");
            _spike.Mount();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;
            LogAssert.ignoreFailingMessages = false;
            yield return null;
        }

        [UnityTest]
        public IEnumerator Bike_starts_at_the_garage_of_the_new_city()
        {
            yield return null;
            Vector3 mark = GameObject.Find("P1_Inicio_SalidaGaraje").transform.position;
            Vector3 bike = _vehicle.Pose.position;
            Assert.Less(Vector2.Distance(new Vector2(bike.x, bike.z), new Vector2(mark.x, mark.z)), 1f, "en el garaje");
            Assert.AreEqual(GameObject.Find("Start_Garaje").transform.position.y, bike.y, 0.2f, "sobre el suelo");
        }

        [UnityTest]
        public IEnumerator PlaceAt_puts_the_bike_there_stopped()
        {
            Transform checkpoint = GameObject.Find("Start_T2").transform;
            FullThrottle();
            yield return new WaitForSeconds(1f);

            _vehicle.PlaceAt(new Pose(checkpoint.position, checkpoint.rotation));

            Assert.Less(Vector3.Distance(_vehicle.Pose.position, checkpoint.position), 0.3f);
            Assert.AreEqual(0f, _vehicle.Speed);
        }

        [UnityTest]
        public IEnumerator Riding_straight_into_the_turn_freezes_before_contact()
        {
            yield return RideFromT2Checkpoint();

            Assert.AreEqual(0f, Time.timeScale, "congelado");
            Assert.IsTrue(_overlay.Visible, "pantalla gris con retroalimentación");
            Assert.AreEqual(EncounterPhase.Frozen, _t2.Run.Phase);
            Assert.Greater(Planar(_vehicle.Pose.position, _t2.Car.transform.position), 1f, "sin contacto");
        }

        [UnityTest]
        public IEnumerator Confirm_returns_to_the_checkpoint()
        {
            yield return RideFromT2Checkpoint();
            Assert.AreEqual(0f, Time.timeScale, "congelado");

            _overlay.Confirm();
            yield return null;
            yield return null;

            Transform checkpoint = GameObject.Find("Start_T2").transform;
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(_overlay.Visible);
            Assert.Less(Vector3.Distance(_vehicle.Pose.position, checkpoint.position), 0.3f, "en el checkpoint");
            Assert.AreEqual(0f, _vehicle.Speed);
            Assert.IsFalse(_t2.Car.Moving, "el auto vuelve a su inicio");
            Assert.AreEqual(EncounterPhase.Idle, _t2.Run.Phase);
        }

        [UnityTest]
        public IEnumerator Yielding_lets_the_car_pass_without_freezing()
        {
            Transform wait = GameObject.Find("P2_Espera_AntesDeLaT").transform;
            Transform checkpoint = GameObject.Find("Start_T2").transform;
            _vehicle.PlaceAt(new Pose(new Vector3(wait.position.x, checkpoint.position.y, wait.position.z), checkpoint.rotation));

            for (float end = Time.realtimeSinceStartup + 30f; _t2.Run.Phase != EncounterPhase.Passed && Time.realtimeSinceStartup < end;)
                yield return null;

            Assert.AreEqual(EncounterPhase.Passed, _t2.Run.Phase, "el auto pasó");
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(_overlay.Visible);
        }

        private IEnumerator RideFromT2Checkpoint()
        {
            Transform checkpoint = GameObject.Find("Start_T2").transform;
            _vehicle.PlaceAt(new Pose(checkpoint.position, checkpoint.rotation));
            FullThrottle();
            for (float end = Time.realtimeSinceStartup + 30f; Time.timeScale > 0f && Time.realtimeSinceStartup < end;)
                yield return null;
        }

        private void FullThrottle()
        {
            ((MonoBehaviour)_spike.GetComponent("DesktopRideKeyboard")).enabled = false;
            var desktop = _spike.GetComponent<DesktopRideInput>();
            desktop.enabled = true;
            desktop.Values = new RideInputState { Throttle = 1f, LeftTracked = true, RightTracked = true, MappingValid = true };
        }

        private static float Planar(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
    }
}
