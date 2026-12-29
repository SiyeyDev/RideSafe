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
            if (evaluation)
                director.Unlock(); // como tras el salto a la evaluación

            yield return RideStraightFrom((string)encounter.Arguments[1]);

            Assert.AreEqual(0f, Time.timeScale, id + " congelado");
            Assert.AreEqual(EncounterPhase.Frozen, director.Run.Phase, id);
            Assert.IsTrue(_overlay.Visible, "pantalla gris");
            // La tarjeta del M1 que toca está en pantalla (no solo el texto en memoria).
            Transform card = _overlay.transform.Find("EncounterUI/" + (evaluation ? "Accident" : "Feedback"));
            Assert.IsTrue(card.gameObject.activeInHierarchy, id + ": tarjeta con la línea gráfica del M1");
            string text = _overlay.ShownText;
            if (evaluation)
                StringAssert.Contains("Has chocado", text, "en evaluación solo «Has chocado» (Esteban, 15-12)");
            else
            {
                StringAssert.Contains("Intentémoslo de nuevo", text, "en práctica, la retroalimentación");
                StringAssert.DoesNotContain("Qué debías hacer", text, "solo qué hizo: el cómo va en el vídeo (Esteban, 15-12)");
            }
            Assert.Greater(Planar(_vehicle.Pose.position, director.Actor.transform.position), (float)encounter.Arguments[3],
                "sin contacto; a un peatón, fuera de su zona de no paso");
        }

        [UnityTest]
        public IEnumerator Practice_failure_shows_what_you_did_then_the_video_then_returns_to_the_checkpoint()
        {
            EncounterDirector t2 = Director("T2");
            yield return RideStraightFrom("Start_T2");
            Assert.AreEqual(0f, Time.timeScale, "congelado");
            StringAssert.Contains("empezaba a girar hacia tu carril", _overlay.ShownText, "qué hizo");

            // Sin puntero (los mandos van en el manubrio del cliente, 17-12): el botón cuenta hasta cerrarse solo.
            yield return new WaitForSecondsRealtime(1.5f);
            RectTransform countdown = (RectTransform)GameObject.Find("Countdown").transform;
            Assert.Greater(countdown.anchorMax.x, 0.05f, "el botón se va oscureciendo");
            Assert.Less(countdown.anchorMax.x, 0.9f, "y aún no ha terminado");
            StringAssert.IsMatch(@"^Continuar · \d+$", countdown.parent.Find("Label").GetComponent<TMP_Text>().text, "con los segundos que faltan");

            _overlay.Confirm();
            yield return null;
            yield return null;
            Assert.IsTrue(_overlay.transform.Find("EncounterUI/Video").gameObject.activeInHierarchy, "el panel de vídeo del M1");
            StringAssert.Contains("Video provisional", _overlay.ShownText, "sin vídeo todavía, el aviso del M1");
            Assert.AreEqual(0f, Time.timeScale, "sigue congelado durante el vídeo");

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
        public IEnumerator T1_crossing_the_sidewalk_without_stopping_is_explained()
        {
            // Primera espera de P1 (GDD §7.2 y revisión del 14-12): parar antes del andén.
            yield return RideStraightFrom("Start_Garaje");

            Assert.AreEqual(0f, Time.timeScale, "congelado");
            StringAssert.Contains("Cruzaste el andén sin detenerte", _overlay.ShownText);
            float along = Along(_vehicle.Pose.position);
            Assert.Greater(along, Along(GameObject.Find("P1_Espera_AntesDeLaAcera").transform.position), "pasó la línea del andén");
            Assert.Less(along, Along(GameObject.Find("P1_Espera_PuntoObservacion").transform.position) + 1f, "y aún no está en la calle");
        }

        [UnityTest]
        public IEnumerator Passing_P1_keeps_riding_without_a_jump()
        {
            // La práctica se recorre de corrido (Charlie, 18-12): tras P1 no hay fundido; se sigue desde la casa.
            EncounterDirector t1 = Director("T1");
            Transform garage = Point("Start_Garaje");
            _vehicle.PlaceAt(new Pose(garage.position, garage.rotation));
            yield return RollTo(GameObject.Find("P1_Espera_AntesDeLaAcera").transform.position, 0.8f); // para antes del andén
            Assert.AreEqual(EncounterPhase.Approach, t1.Run.Phase, "parado en el andén, el auto aún no sale");
            yield return RollTo(GameObject.Find("P1_Espera_PuntoObservacion").transform.position, 0.5f); // se asoma y espera
            for (float end = Time.realtimeSinceStartup + 40f; t1.Run.Phase != EncounterPhase.Passed && Time.timeScale > 0f && Time.realtimeSinceStartup < end;)
                yield return null;
            Assert.AreEqual(1f, Time.timeScale, "esperó: no se congela");
            Assert.AreEqual(EncounterPhase.Passed, t1.Run.Phase, "el auto pasó");

            Assert.AreEqual(true, t1.FirstAttempt, "bien a la primera");

            yield return new WaitForSecondsRealtime(6f);
            Assert.AreEqual(0, Object.FindAnyObjectByType<RouteJumps>().Done, "sin salto");
            Assert.Less(Planar(_vehicle.Pose.position, GameObject.Find("P1_Espera_PuntoObservacion").transform.position), 2f,
                "sigue en la salida de la casa");
        }

        /// <summary>Avanza hacia la calle y frena hasta parar <paramref name="before"/> m antes de la marca.</summary>
        private IEnumerator RollTo(Vector3 mark, float before)
        {
            var desktop = _spike.GetComponent<DesktopRideInput>();
            FullThrottle();
            for (float end = Time.realtimeSinceStartup + 10f; Time.realtimeSinceStartup < end
                 && Along(mark) - Along(_vehicle.Pose.position) > before + _vehicle.Speed * _vehicle.Speed / 8f;)
                yield return null;
            desktop.Values = new RideInputState { FrontBrake = 1f, RearBrake = 1f, LeftTracked = true, RightTracked = true, MappingValid = true };
            for (float end = Time.realtimeSinceStartup + 5f; _vehicle.Speed > 0.05f && Time.realtimeSinceStartup < end;)
                yield return null;
            desktop.Values = new RideInputState { LeftTracked = true, RightTracked = true, MappingValid = true };
            yield return new WaitForSecondsRealtime(1f);
        }

        /// <summary>Metros a lo largo de la salida del garaje (sirve para cualquier casa de Daniel).</summary>
        private static float Along(Vector3 point)
        {
            Transform garage = Point("Start_Garaje");
            return Vector3.Dot(Vector3.ProjectOnPlane(point - garage.position, Vector3.up), Vector3.ProjectOnPlane(garage.forward, Vector3.up).normalized);
        }

        [UnityTest]
        public IEnumerator T1_the_car_hitting_the_rider_is_explained()
        {
            // Solo está mal si el auto lo choca de verdad (Charlie, 18-12): el alumno se queda en el carril del auto.
            Transform garage = Point("Start_Garaje");
            Vector3 observation = GameObject.Find("P1_Espera_PuntoObservacion").transform.position;
            _vehicle.PlaceAt(new Pose(new Vector3(observation.x, garage.position.y, observation.z), garage.rotation));
            EncounterDirector t1 = Director("T1");
            for (float end = Time.realtimeSinceStartup + 20f; t1.Actor.DistanceTo(observation) > 25f && Time.realtimeSinceStartup < end;)
                yield return null;
            Vector3 lane = t1.Actor.NearestPoint(observation);
            _vehicle.PlaceAt(new Pose(new Vector3(lane.x, garage.position.y, lane.z), garage.rotation));
            Assert.AreEqual(1f, Time.timeScale, "aún sin contacto, no se congela por prever el choque");
            for (float end = Time.realtimeSinceStartup + 10f; Time.timeScale > 0f && Time.realtimeSinceStartup < end;)
                yield return null;

            Assert.AreEqual(0f, Time.timeScale, "congelado al chocar");
            Assert.Less(Planar(_vehicle.Pose.position, t1.Actor.transform.position), 3.5f, "el auto llegó a tocarlo");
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
            Assert.IsTrue(_overlay.transform.Find("EncounterUI/Video").gameObject.activeInHierarchy,
                "soltar y volver a mantener los frenos confirma: pasa al vídeo");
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
        public IEnumerator The_practice_rides_past_the_evaluation_without_arming_it()
        {
            // La práctica pasa por las calles de T1 (Charlie, 18-12): la evaluación sigue cerrada hasta su salto.
            EncounterDirector e1 = Director("E1");
            Assert.IsTrue(e1.Locked);
            Vector3 conflict = GameObject.Find("T1_Conflicto_SalidaComercial").transform.position;
            yield return RideStraightFrom("Start_E1", 0f);
            for (float end = Time.realtimeSinceStartup + 30f; _vehicle.Pose.position.z < conflict.z + 5f && Time.realtimeSinceStartup < end;)
                yield return null;

            Assert.Greater(_vehicle.Pose.position.z, conflict.z + 5f, "pasó por T1");
            Assert.AreEqual(EncounterPhase.Idle, e1.Run.Phase, "sin armarse");
            Assert.AreEqual(1f, Time.timeScale);
        }

        [UnityTest]
        public IEnumerator Passing_P3_fades_straight_to_the_evaluation_before_T1()
        {
            EncounterDirector t3 = Director("T3");
            Transform wait = GameObject.Find("P3_Espera_AntesDeLaMeseta").transform;
            Vector3 back = (GameObject.Find("P3_Conflicto_CruceEscolarElevado").transform.position - wait.position).normalized;
            Vector3 stop = wait.position - back * 1f;
            Transform t3Start = Point("Start_T3");
            _vehicle.PlaceAt(new Pose(new Vector3(stop.x, t3Start.position.y, stop.z), t3Start.rotation));
            for (float end = Time.realtimeSinceStartup + 40f; t3.Run.Phase != EncounterPhase.Passed && Time.realtimeSinceStartup < end;)
                yield return null;
            Assert.AreEqual(EncounterPhase.Passed, t3.Run.Phase, "la persona cruzó");

            // Solo el fundido (Charlie, 18-12): sin aviso ni tarjeta entre la práctica y la evaluación.
            bool blackout = false, card = false;
            Transform e1Start = Point("Start_E1");
            for (float end = Time.realtimeSinceStartup + 15f; Planar(_vehicle.Pose.position, e1Start.position) > 1f && Time.realtimeSinceStartup < end;)
            {
                blackout |= _overlay.Blackout;
                card |= _overlay.Visible;
                yield return null;
            }
            Assert.IsTrue(blackout, "con fundido a negro");
            Assert.IsFalse(card, "sin aviso");
            Assert.Less(Planar(_vehicle.Pose.position, e1Start.position), 1f, "en el salto 2, antes de T1");
            Assert.IsFalse(Director("E1").Locked, "el salto abre la evaluación");
            Assert.IsFalse(Director("E2").Locked);
        }

        [UnityTest]
        public IEnumerator Failing_the_evaluation_shows_badges_video_and_repeats_the_module()
        {
            // P2 bien al primer intento: media insignia «Prever al auto que gira».
            yield return PassP2();

            // T2 de la evaluación (cebra del parque) mal al primer intento: solo «Has chocado», sin vídeo, y al checkpoint.
            EncounterDirector e2 = Director("E2");
            e2.Unlock(); // como tras el salto a la evaluación
            yield return RideStraightFrom("Start_E2");
            Assert.AreEqual(0f, Time.timeScale, "choque en la cebra");
            Brakes(false);
            _overlay.Confirm();
            yield return null;
            yield return null;
            Assert.IsFalse(_overlay.Visible, "en la evaluación no hay vídeo tras el choque");
            Assert.Less(Planar(_vehicle.Pose.position, Point("Start_E2").position), 0.5f, "al checkpoint antes del evento");

            // Repite T2 cediendo: es el último evento.
            Transform wait = GameObject.Find("T2_Espera_AntesDeLaCebra").transform;
            Vector3 back = (GameObject.Find("T2_Conflicto_CebraParque").transform.position - wait.position).normalized;
            Vector3 stop = wait.position - back * 1f;
            Transform e2Start = Point("Start_E2");
            _vehicle.PlaceAt(new Pose(new Vector3(stop.x, e2Start.position.y, stop.z), e2Start.rotation));
            for (float end = Time.realtimeSinceStartup + 40f; e2.Run.Phase != EncounterPhase.Passed && Time.realtimeSinceStartup < end;)
                yield return null;
            Assert.AreEqual(EncounterPhase.Passed, e2.Run.Phase, "último evento superado");

            // Cierre como el M1 (Charlie, 15-12): insignias → vídeo de la evaluación → aprobó o no.
            ModuleClose close = Object.FindAnyObjectByType<ModuleClose>();
            for (float end = Time.realtimeSinceStartup + 15f; close.Current != ModuleClose.Step.Badges && Time.realtimeSinceStartup < end;)
                yield return null;
            Assert.AreEqual(ModuleClose.Step.Badges, close.Current, "salen las insignias");
            Assert.IsTrue(_overlay.transform.Find("EncounterUI/Summary").gameObject.activeInHierarchy, "con las tarjetas del M1");
            Assert.AreEqual(0f, Time.timeScale, "la escena se detiene");
            Assert.AreEqual(false, close.Passed, "T2 falló al primer intento");
            CollectionAssert.AreEqual(new[] { 0f, 0.5f, 0f }, close.BadgeFills(), "solo P2 bien: media insignia");
            StringAssert.Contains("MEDIA Prever al auto que gira", _overlay.ShownText);
            StringAssert.Contains("VACIA Ceder al peatón", _overlay.ShownText);

            _overlay.Confirm();
            yield return null;
            yield return null;
            Assert.AreEqual(ModuleClose.Step.Video, close.Current, "después, el vídeo de la evaluación");
            Assert.IsTrue(_overlay.transform.Find("EncounterUI/Video").gameObject.activeInHierarchy);

            _overlay.Confirm();
            yield return null;
            yield return null;
            Assert.AreEqual(ModuleClose.Step.End, close.Current);
            Assert.IsTrue(_overlay.transform.Find("EncounterUI/End").gameObject.activeInHierarchy, "la tarjeta final del M1");
            StringAssert.Contains("No aprobaste", _overlay.ShownText);

            _overlay.Confirm();
            yield return null;
            yield return null;
            Assert.AreEqual(ModuleClose.Step.Riding, close.Current, "repite el módulo");
            Assert.AreEqual(1f, Time.timeScale);
            Assert.Less(Vector3.Distance(_vehicle.Pose.position, Point("Start_Garaje").position), 0.5f, "de vuelta en el garaje");
            Assert.AreEqual(0, Object.FindAnyObjectByType<RouteJumps>().Done, "los saltos vuelven a esperar");
            Assert.IsTrue(e2.Locked, "la evaluación vuelve a cerrarse");
            foreach (EncounterDirector director in Object.FindObjectsByType<EncounterDirector>(FindObjectsSortMode.None))
            {
                // Reiniciado: nada superado ni congelado (T1 se arma enseguida porque la bici ya está en el garaje).
                Assert.That(director.Run.Phase, Is.EqualTo(EncounterPhase.Idle).Or.EqualTo(EncounterPhase.Approach), director.name + " reiniciado");
                Assert.IsNull(director.FirstAttempt, director.name + " olvida el primer intento");
            }
        }

        /// <summary>Espera quieto antes de la T a que pase el auto.</summary>
        private IEnumerator PassP2()
        {
            EncounterDirector t2 = Director("T2");
            Transform wait = GameObject.Find("P2_Espera_AntesDeLaT").transform;
            Transform checkpoint = Point("Start_T2");
            _vehicle.PlaceAt(new Pose(new Vector3(wait.position.x, checkpoint.position.y, wait.position.z), checkpoint.rotation));
            for (float end = Time.realtimeSinceStartup + 40f; t2.Run.Phase != EncounterPhase.Passed && Time.realtimeSinceStartup < end;)
                yield return null;
            Assert.AreEqual(EncounterPhase.Passed, t2.Run.Phase, "el auto pasó");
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
