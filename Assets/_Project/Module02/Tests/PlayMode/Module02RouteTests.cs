using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using RideSafe.Encounters;
using RideSafe.Module02.AutoHand;
using RideSafe.Riding;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace RideSafe.Module02.Tests
{
    /// <summary>M02_Ruta: la ciudad de Daniel con la bici y los cinco eventos, sin visor.</summary>
    public class Module02RouteTests
    {
        private const string ScenePath = "Assets/_Project/Module02/Scenes/M02_Ruta.unity";

        private RideRigSpike _spike;
        private IRideVehicle _vehicle;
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
            _overlay = Object.FindAnyObjectByType<FreezeOverlay>();
            var loader = Object.FindAnyObjectByType<AdditiveSceneLoader>();
            for (float end = Time.realtimeSinceStartup + 240f; !(loader.IsLoaded && AllReady()) && Time.realtimeSinceStartup < end;)
                yield return null;
            Assert.IsTrue(loader.IsLoaded, "la ciudad no cargó");
            Assert.IsTrue(AllReady(), "algún evento no encontró sus marcas");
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
            Assert.Less(Planar(bike, mark), 1f, "en el garaje");
            Assert.AreEqual(GameObject.Find("Start_Garaje").transform.position.y, bike.y, 0.2f, "sobre el suelo");
        }

        [UnityTest]
        public IEnumerator PlaceAt_puts_the_bike_there_stopped()
        {
            Transform checkpoint = Point("Start_T2");
            FullThrottle();
            yield return new WaitForSeconds(1f);

            _vehicle.PlaceAt(new Pose(checkpoint.position, checkpoint.rotation));

            Assert.Less(Vector3.Distance(_vehicle.Pose.position, checkpoint.position), 0.3f);
            Assert.AreEqual(0f, _vehicle.Speed);
        }

        private static IEnumerable<TestCaseData> EncounterCases()
        {
            yield return new TestCaseData("T1", "Start_Garaje", false, 0.9f).SetName("T1_leaving_into_the_street_with_the_car_freezes_before_contact");
            yield return new TestCaseData("T2", "Start_T2", false, 0.9f).SetName("T2_turning_car_freezes_before_contact");
            yield return new TestCaseData("T3", "Start_T3", false, 1.5f).SetName("T3_school_crossing_freezes_before_contact");
            yield return new TestCaseData("E1", "Start_E1", true, 0.9f).SetName("E1_commercial_exit_freezes_as_an_accident");
            yield return new TestCaseData("E2", "Start_E2", true, 1.5f).SetName("E2_park_crossing_freezes_as_an_accident");
        }

        [UnityTest]
        public IEnumerator Riding_straight_without_yielding_freezes_before_contact(
            [ValueSource(nameof(EncounterCases))] TestCaseData encounter)
        {
            string id = (string)encounter.Arguments[0];
            bool evaluation = (bool)encounter.Arguments[2];
            EncounterDirector director = Director(id);

            yield return RideStraightFrom((string)encounter.Arguments[1]);

            Assert.AreEqual(0f, Time.timeScale, id + " congelado");
            Assert.AreEqual(EncounterPhase.Frozen, director.Run.Phase, id);
            Assert.IsTrue(_overlay.Visible, "pantalla gris");
            // La tarjeta del M1 que toca está en pantalla (no solo el texto en memoria).
            Transform card = _overlay.transform.Find("EncounterUI/" + (evaluation ? "Accident" : "Feedback"));
            Assert.IsTrue(card.gameObject.activeInHierarchy, id + ": tarjeta con la línea gráfica del M1");
            string text = _overlay.ShownText;
            if (evaluation)
                StringAssert.Contains("Has tenido un accidente", text, "en evaluación solo el accidente");
            else
                StringAssert.Contains("Qué debías hacer", text, "en entrenamiento, la retroalimentación");
            Assert.Greater(Planar(_vehicle.Pose.position, director.Actor.transform.position), (float)encounter.Arguments[3],
                "sin contacto; a un peatón, fuera de su zona de no paso");
        }

        [UnityTest]
        public IEnumerator Confirm_returns_to_the_checkpoint()
        {
            EncounterDirector t2 = Director("T2");
            yield return RideStraightFrom("Start_T2");
            Assert.AreEqual(0f, Time.timeScale, "congelado");

            _overlay.Confirm();
            yield return null;
            yield return null;

            Transform checkpoint = Point("Start_T2");
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(_overlay.Visible);
            Assert.Less(Vector3.Distance(_vehicle.Pose.position, checkpoint.position), 0.3f, "en el checkpoint");
            Assert.AreEqual(0f, _vehicle.Speed);
            Assert.IsFalse(t2.Actor.Moving, "el auto vuelve a su inicio");
            Assert.AreEqual(EncounterPhase.Idle, t2.Run.Phase);
        }

        [UnityTest]
        public IEnumerator Yielding_lets_the_car_pass_without_freezing()
        {
            EncounterDirector t2 = Director("T2");
            Transform wait = GameObject.Find("P2_Espera_AntesDeLaT").transform;
            Transform checkpoint = Point("Start_T2");
            _vehicle.PlaceAt(new Pose(new Vector3(wait.position.x, checkpoint.position.y, wait.position.z), checkpoint.rotation));

            for (float end = Time.realtimeSinceStartup + 40f; t2.Run.Phase != EncounterPhase.Passed && Time.realtimeSinceStartup < end;)
                yield return null;

            Assert.AreEqual(EncounterPhase.Passed, t2.Run.Phase, "el auto pasó");
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(_overlay.Visible);
        }

        [UnityTest]
        public IEnumerator Yielding_in_training_is_confirmed_without_freezing()
        {
            EncounterDirector t2 = Director("T2");
            Transform wait = GameObject.Find("P2_Espera_AntesDeLaT").transform;
            Transform checkpoint = Point("Start_T2");
            _vehicle.PlaceAt(new Pose(new Vector3(wait.position.x, checkpoint.position.y, wait.position.z), checkpoint.rotation));

            for (float end = Time.realtimeSinceStartup + 40f; t2.Run.Phase != EncounterPhase.Passed && Time.realtimeSinceStartup < end;)
                yield return null;
            yield return new WaitForSecondsRealtime(0.5f);

            Assert.IsTrue(_overlay.Confirming, "se confirma lo que hizo bien");
            StringAssert.StartsWith("Bien", _overlay.ShownText);
            Assert.AreEqual(1f, Time.timeScale, "sin congelar");
            Assert.IsFalse(_overlay.Visible, "no pide confirmar: sigue conduciendo");
        }

        [UnityTest]
        public IEnumerator T1_freezes_when_leaving_into_the_street_not_at_the_sidewalk()
        {
            yield return RideStraightFrom("Start_Garaje");

            Assert.AreEqual(0f, Time.timeScale, "congelado");
            StringAssert.Contains("sin esperar a que pasara el auto", _overlay.ShownText);
            // El garaje mira a −x. Congela pasada la acera, cuando ya no puede parar antes del auto que llega (antes
            // congelaba en la acera con el auto lejos): es la salida a la calle lo que se juzga.
            float sidewalkX = GameObject.Find("P1_Espera_AntesDeLaAcera").transform.position.x;
            Assert.Less(_vehicle.Pose.position.x, sidewalkX - 1f, "pasada la acera");
            Assert.Less(Planar(_vehicle.Pose.position, Director("T1").Actor.transform.position), 10f, "con el auto encima");
        }

        [UnityTest]
        public IEnumerator T1_entering_with_the_car_after_stopping_is_explained()
        {
            // Ya se asomó: está quieto en el punto de observación y el auto de la izquierda se acerca.
            Transform garage = Point("Start_Garaje");
            Vector3 observation = GameObject.Find("P1_Espera_PuntoObservacion").transform.position;
            _vehicle.PlaceAt(new Pose(new Vector3(observation.x, garage.position.y, observation.z), garage.rotation));
            EncounterDirector t1 = Director("T1");
            for (float end = Time.realtimeSinceStartup + 20f; t1.Actor.DistanceTo(observation) > 12f && Time.realtimeSinceStartup < end;)
                yield return null;
            yield return RideStraightFrom(null); // sale con el auto a 12 m

            Assert.AreEqual(0f, Time.timeScale, "congelado");
            StringAssert.Contains("sin esperar a que pasara el auto", _overlay.ShownText);
        }

        [UnityTest]
        public IEnumerator Holding_the_brakes_through_the_freeze_does_not_skip_the_feedback()
        {
            yield return RideStraightFrom("Start_T2");
            Assert.AreEqual(0f, Time.timeScale, "congelado");

            Brakes(true); // frenó al ver el auto y no suelta
            yield return new WaitForSecondsRealtime(3f);
            Assert.IsTrue(_overlay.Visible, "la explicación sigue: mantener los frenos no la salta");

            Brakes(false);
            yield return new WaitForSecondsRealtime(0.3f);
            Brakes(true);
            yield return new WaitForSecondsRealtime(1.5f);
            Assert.IsFalse(_overlay.Visible, "soltar y volver a mantener los frenos confirma");
            Assert.AreEqual(1f, Time.timeScale);
        }

        [UnityTest]
        public IEnumerator A_missing_mark_is_reported_and_the_event_disabled()
        {
            EncounterDirector clone = Object.Instantiate(Director("T2").gameObject).GetComponent<EncounterDirector>();
            const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
            typeof(EncounterDirector).GetField("_waitMark", Private).SetValue(clone, "Marca_Que_No_Existe");
            typeof(EncounterDirector).GetField("_marksTimeout", Private).SetValue(clone, 1f);
            LogAssert.Expect(LogType.Error, new Regex("Marca_Que_No_Existe"));

            yield return new WaitForSecondsRealtime(2.5f);

            Assert.IsFalse(clone.Ready);
            Assert.IsFalse(clone.enabled, "el evento queda desactivado");
        }

        private void Brakes(bool held)
        {
            var desktop = _spike.GetComponent<DesktopRideInput>();
            float value = held ? 1f : 0f;
            desktop.Values = new RideInputState
            {
                FrontBrake = value, RearBrake = value, LeftTracked = true, RightTracked = true, MappingValid = true
            };
        }

        [UnityTest]
        public IEnumerator T3_yielding_lets_the_pedestrian_cross_without_freezing()
        {
            EncounterDirector t3 = Director("T3");
            Transform wait = GameObject.Find("P3_Espera_AntesDeLaMeseta").transform;
            Transform checkpoint = Point("Start_T3");
            Vector3 back = (GameObject.Find("P3_Conflicto_CruceEscolarElevado").transform.position - wait.position).normalized;
            Vector3 stop = wait.position - back * 1f;
            _vehicle.PlaceAt(new Pose(new Vector3(stop.x, checkpoint.position.y, stop.z), checkpoint.rotation));

            for (float end = Time.realtimeSinceStartup + 40f; t3.Run.Phase != EncounterPhase.Passed && Time.timeScale > 0f && Time.realtimeSinceStartup < end;)
                yield return null;

            Assert.AreEqual(1f, Time.timeScale, "esperando antes de la meseta no se congela");
            Assert.AreEqual(EncounterPhase.Passed, t3.Run.Phase, "la persona cruzó");
        }

        [UnityTest]
        public IEnumerator Failing_the_evaluation_repeats_the_module()
        {
            // T2 (cebra del parque) mal al primer intento: accidente.
            yield return RideStraightFrom("Start_E2");
            Assert.AreEqual(0f, Time.timeScale, "accidente en la cebra");
            Brakes(false);
            _overlay.Confirm();
            yield return null;
            yield return null;

            // Llega al final del recorrido: cede en el cruce escolar y la persona cruza.
            EncounterDirector t3 = Director("T3");
            Transform wait = GameObject.Find("P3_Espera_AntesDeLaMeseta").transform;
            Vector3 back = (GameObject.Find("P3_Conflicto_CruceEscolarElevado").transform.position - wait.position).normalized;
            Vector3 stop = wait.position - back * 1f;
            Transform t3Start = Point("Start_T3");
            _vehicle.PlaceAt(new Pose(new Vector3(stop.x, t3Start.position.y, stop.z), t3Start.rotation));
            for (float end = Time.realtimeSinceStartup + 40f; t3.Run.Phase != EncounterPhase.Passed && Time.realtimeSinceStartup < end;)
                yield return null;
            Assert.AreEqual(EncounterPhase.Passed, t3.Run.Phase, "último evento superado");

            ModuleClose close = Object.FindAnyObjectByType<ModuleClose>();
            for (float end = Time.realtimeSinceStartup + 15f; close.Current != ModuleClose.Step.Summary && Time.realtimeSinceStartup < end;)
                yield return null;
            Assert.AreEqual(ModuleClose.Step.Summary, close.Current, "sale el resumen de la evaluación");
            Assert.IsTrue(_overlay.transform.Find("EncounterUI/Summary").gameObject.activeInHierarchy, "el panel «Mi elección» del M1");
            Assert.AreEqual(0f, Time.timeScale, "la escena se detiene");
            Assert.AreEqual(false, close.Passed);
            StringAssert.Contains("NO Ceder al peatón", _overlay.ShownText);

            _overlay.Confirm();
            yield return null;
            Assert.AreEqual(ModuleClose.Step.End, close.Current);
            Assert.IsTrue(_overlay.transform.Find("EncounterUI/End").gameObject.activeInHierarchy, "la tarjeta final del M1");
            StringAssert.Contains("Intentémoslo de nuevo", _overlay.ShownText);
            StringAssert.Contains("cebra del parque", _overlay.ShownText);

            _overlay.Confirm();
            yield return null;
            yield return null;
            Assert.AreEqual(ModuleClose.Step.Riding, close.Current, "repite el módulo");
            Assert.AreEqual(1f, Time.timeScale);
            Assert.Less(Vector3.Distance(_vehicle.Pose.position, Point("Start_Garaje").position), 0.5f, "de vuelta en el garaje");
            foreach (EncounterDirector director in Object.FindObjectsByType<EncounterDirector>(FindObjectsSortMode.None))
            {
                // Reiniciado: nada superado ni congelado (T1 se arma enseguida porque la bici ya está en el garaje).
                Assert.That(director.Run.Phase, Is.EqualTo(EncounterPhase.Idle).Or.EqualTo(EncounterPhase.Approach), director.name + " reiniciado");
                Assert.IsNull(director.FirstAttempt, director.name + " olvida el primer intento");
            }
        }

        private IEnumerator RideStraightFrom(string point, float seconds = 40f)
        {
            if (point != null)
            {
                Transform start = Point(point);
                _vehicle.PlaceAt(new Pose(start.position, start.rotation));
            }
            FullThrottle();
            for (float end = Time.realtimeSinceStartup + seconds; Time.timeScale > 0f && Time.realtimeSinceStartup < end;)
                yield return null;
        }

        private static bool AllReady()
        {
            foreach (EncounterDirector director in Object.FindObjectsByType<EncounterDirector>(FindObjectsSortMode.None))
                if (!director.Ready)
                    return false;
            return true;
        }

        private static EncounterDirector Director(string id) => GameObject.Find(id + "_Director").GetComponent<EncounterDirector>();

        private static Transform Point(string name) => GameObject.Find(name).transform;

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
