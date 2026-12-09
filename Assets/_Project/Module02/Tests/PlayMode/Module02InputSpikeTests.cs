using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Autohand;
using Autohand.Demo;
using NUnit.Framework;
using RideSafe.Module02.AutoHand;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace RideSafe.Module02.Tests
{
    /// <summary>Modo conducción y movimiento sobre la escena y el XRPlayer reales, sin visor.</summary>
    public class Module02InputSpikeTests
    {
        private const string ScenePath = "Assets/_Project/Module02/Scenes/M02_InputSpike.unity";

        private AutoHandPlayer _player;
        private Transform _rig;
        private RidingModeSwitch _mode;
        private RideRigSpike _spike;
        private DesktopRideInput _desktop;
        private RideBikeView _bike;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            LogAssert.ignoreFailingMessages = true; // Sin visor: los avisos de Auto Hand/OpenXR no son nuestros.
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            _player = Object.FindAnyObjectByType<AutoHandPlayer>();
            _rig = _player.transform.parent;
            _mode = Object.FindAnyObjectByType<RidingModeSwitch>();
            _spike = Object.FindAnyObjectByType<RideRigSpike>();
            _bike = Object.FindAnyObjectByType<RideBikeView>();
            _desktop = Object.FindAnyObjectByType<DesktopRideInput>(FindObjectsInactive.Include);
            // El teclado escribiría encima de los valores del test.
            ((MonoBehaviour)_spike.GetComponent("DesktopRideKeyboard")).enabled = false;
            _desktop.enabled = true;
            // Sin visor la cabeza queda a 13 cm del suelo y Auto Hand la «despega» moviendo al jugador.
            _player.headCamera.transform.localPosition = Vector3.up * 1.6f;
            // En batch no corre WaitForEndOfFrame, con lo que Auto Hand detecta el primer movimiento de cabeza.
            _player.SetPosition(_player.transform.position);
            Drive();
            yield return null;
            yield return new WaitForFixedUpdate();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            LogAssert.ignoreFailingMessages = false;
            yield return null;
        }

        private void Drive(float throttle = 0f, float steering = 0f, float brake = 0f, bool tracked = true) =>
            _desktop.Values = new RideInputState
            {
                Throttle = throttle, Steering = steering, FrontBrake = brake, RearBrake = brake,
                LeftTracked = tracked, RightTracked = tracked, MappingValid = true
            };

        private static IEnumerator Wait(float seconds)
        {
            for (float end = Time.time + seconds; Time.time < end;)
                yield return null;
        }

        private Vector3 Head => _player.headCamera.transform.position;

        private static T[] All<T>(Transform root) where T : Component => root.GetComponentsInChildren<T>(true);

        /// <summary>Todo lo que el modo conducción podría alterar, para comparar antes y después.</summary>
        private Dictionary<string, object> Snapshot()
        {
            var state = new Dictionary<string, object>();
            foreach (Transform t in All<Transform>(_rig))
                state["active " + t.GetEntityId()] = t.gameObject.activeSelf;
            foreach (MonoBehaviour b in All<MonoBehaviour>(_rig).Where(b => b != null))
                state["enabled " + b.GetType().Name + b.GetEntityId()] = b.enabled;
            foreach (Hand hand in All<Hand>(_rig))
                state["movement " + hand.name + hand.GetEntityId()] = hand.enableMovement;
            foreach (Rigidbody body in All<Rigidbody>(_rig))
                state["body " + body.name + body.GetEntityId()] = body.isKinematic + " " + body.useGravity;
            state["useMovement"] = _player.useMovement;
            return state;
        }

        [UnityTest]
        public IEnumerator Riding_turns_off_everything_that_competes()
        {
            _mode.Enter();
            yield return null;

            Assert.IsTrue(_mode.IsRiding);
            Assert.IsFalse(_player.useMovement, "locomoción");
            Assert.IsTrue(_player.body.isKinematic, "cuerpo");
            Assert.IsFalse(All<XRHandPlayerControllerLink>(_rig).Any(c => c.isActiveAndEnabled), "stick");
            Assert.IsFalse(All<XRTeleporterLink>(_rig).Any(c => c.isActiveAndEnabled), "teleport");
            Assert.IsFalse(All<XRHandControllerLink>(_rig).Any(c => c.isActiveAndEnabled), "agarre");
            Assert.IsFalse(All<XRHandPointGrabLink>(_rig).Any(c => c.isActiveAndEnabled), "agarre a distancia");
            Assert.IsFalse(All<HandCanvasPointer>(_rig).Any(c => c.isActiveAndEnabled), "puntero de UI");
            Assert.IsFalse(_player.handLeft.enableMovement || _player.handRight.enableMovement, "física de manos");
            Assert.IsNotNull(HandControllerLink.handLeft, "link izquierdo disponible");
            Assert.IsNotNull(HandControllerLink.handRight, "link derecho disponible");
        }

        [UnityTest]
        public IEnumerator Leaving_restores_the_exact_previous_state()
        {
            All<XRTeleporterLink>(_rig)[0].enabled = false; // Ya estaba apagado: debe seguir apagado.
            yield return null;
            Dictionary<string, object> before = Snapshot();

            _mode.Enter();
            _mode.Enter();
            CollectionAssert.AreNotEquivalent(before, Snapshot());
            _mode.Exit();

            Assert.IsFalse(_mode.IsRiding);
            CollectionAssert.AreEquivalent(before, Snapshot());
            _mode.Exit();
            CollectionAssert.AreEquivalent(before, Snapshot());
        }

        [UnityTest]
        public IEnumerator Disabling_the_switch_restores_the_player()
        {
            Dictionary<string, object> before = Snapshot();
            _mode.Enter();
            Assert.IsTrue(_mode.IsRiding);
            _mode.enabled = false;
            yield return null;
            CollectionAssert.AreEquivalent(before, Snapshot());
        }

        [UnityTest]
        public IEnumerator Holding_both_brakes_mounts_without_moving()
        {
            Vector3 start = _bike.transform.position;
            Drive(brake: 1f);
            yield return Wait(1f);
            Assert.IsFalse(_spike.IsRiding, "antes de tiempo");
            yield return Wait(1.3f);
            Assert.IsTrue(_spike.IsRiding);
            Assert.IsFalse(_spike.Input.ActivationPressed);
            Assert.AreEqual(0f, Vector3.Distance(start, _bike.transform.position), 0.001f);
        }

        [UnityTest]
        public IEnumerator A_throttle_already_held_when_mounting_waits_for_a_release()
        {
            Drive(throttle: 1f, brake: 1f);
            yield return Wait(2.3f);
            Assert.IsTrue(_spike.IsRiding);
            Drive(throttle: 1f);
            yield return Wait(0.5f);
            Assert.AreEqual(0f, _spike.Speed, "sin soltar no arranca");
            Drive();
            yield return Wait(0.1f);
            Drive(throttle: 1f);
            yield return Wait(0.5f);
            Assert.Greater(_spike.Speed, 0.2f);
        }

        [UnityTest]
        public IEnumerator Without_input_nothing_moves_even_if_the_stick_is_pushed()
        {
            _spike.Mount();
            yield return null;
            Vector3 rig = _rig.position, head = Head;
            Quaternion look = _player.headCamera.transform.rotation;
            for (int i = 0; i < 30; i++)
            {
                _player.Move(Vector2.one);
                _player.Turn(1f);
                yield return new WaitForFixedUpdate();
            }
            Assert.IsTrue(_mode.IsRiding);
            Assert.AreEqual(0f, Vector3.Distance(rig, _rig.position), 0.001f);
            Assert.AreEqual(0f, Vector3.Distance(head, Head), 0.001f);
            Assert.AreEqual(0f, Quaternion.Angle(look, _player.headCamera.transform.rotation), 0.1f);
        }

        [UnityTest]
        public IEnumerator Throttle_moves_forward_and_hands_stay_on_the_grips()
        {
            _spike.Mount();
            Vector3 start = Head;
            Drive(throttle: 1f);
            for (float end = Time.time + 1.5f; Time.time < end;)
            {
                yield return null;
                Assert.AreEqual(0f, Vector3.Distance(_bike.LeftGrip.position, _player.handLeft.palmTransform.position), 0.025f, "izquierda");
                Assert.AreEqual(0f, Vector3.Distance(_bike.RightGrip.position, _player.handRight.palmTransform.position), 0.025f, "derecha");
            }
            Vector3 moved = Head - start;
            Assert.Greater(moved.z, 0.5f);
            Assert.AreEqual(0f, moved.x, 0.01f);
        }

        [UnityTest]
        public IEnumerator A_user_facing_backwards_still_rides_forward()
        {
            _player.trackingContainer.rotation = Quaternion.Euler(0f, 180f, 0f);
            yield return null;
            _spike.Mount();
            Drive(throttle: 1f);
            Vector3 start = Head;
            yield return Wait(1.5f);
            Vector3 look = _player.headCamera.transform.forward;
            Assert.Less(Vector3.Angle(new Vector3(look.x, 0f, look.z), Head - start), 2f, "avanza hacia donde mira");
            Assert.Less(Vector3.Angle(_bike.transform.forward, Head - start), 2f, "la bici va de frente");
        }

        [UnityTest]
        public IEnumerator Positive_steering_turns_right()
        {
            _spike.Mount();
            Drive(throttle: 1f, steering: 1f);
            yield return Wait(1.5f);
            Assert.Greater(Mathf.DeltaAngle(0f, _rig.eulerAngles.y), 5f);
            Assert.Greater(Head.x, 0.02f);
        }

        [UnityTest]
        public IEnumerator Holding_the_throttle_keeps_accelerating_up_to_the_comfort_limit()
        {
            _spike.Mount();
            Drive(throttle: 1f);
            yield return Wait(3f);
            float halfway = _spike.Speed;
            Assert.Greater(halfway, 4f, "sigue acelerando");
            yield return Wait(4f);
            Assert.AreEqual(30f, _spike.Speed * 3.6f, 0.1f, "tope");

            Drive(throttle: 1f, steering: 1f);
            float yaw = _rig.eulerAngles.y;
            yield return Wait(1f);
            Assert.That(Mathf.DeltaAngle(yaw, _rig.eulerAngles.y), Is.InRange(10f, 25f), "a tope gira más abierto");

            Drive();
            yield return Wait(1f);
            Assert.That(_spike.Speed * 3.6f, Is.InRange(26f, 29.5f), "al soltar baja poco a poco");
        }

        [UnityTest]
        public IEnumerator Comfort_mode_is_chosen_before_riding_and_is_slower_and_softer()
        {
            _spike.NextMode();
            Assert.AreEqual("Confort", _spike.Mode.DisplayName);
            _spike.Mount();
            _spike.NextMode();
            Assert.AreEqual("Confort", _spike.Mode.DisplayName, "conduciendo no cambia");

            Drive(throttle: 1f);
            yield return Wait(8f);
            Assert.AreEqual(25f, _spike.Speed * 3.6f, 0.1f, "tope");

            Drive(throttle: 1f, steering: 1f);
            float yaw = _rig.eulerAngles.y;
            yield return Wait(0.2f);
            Assert.Less(Mathf.DeltaAngle(yaw, _rig.eulerAngles.y), 2.5f, "el giro entra poco a poco");
        }

        [UnityTest]
        public IEnumerator Vignette_stays_off_in_normal_mode()
        {
            var edge = Object.FindAnyObjectByType<RideVignette>().GetComponent<MeshRenderer>();
            _spike.Mount();
            Drive(throttle: 1f, steering: 1f);
            yield return Wait(2f);
            Assert.IsFalse(edge.enabled);
        }

        [UnityTest]
        public IEnumerator Vignette_shows_in_comfort_only_while_turning_or_changing_speed()
        {
            var vignette = Object.FindAnyObjectByType<RideVignette>();
            _spike.NextMode();
            _spike.Mount();
            Drive(throttle: 1f);
            yield return Wait(1f);
            Assert.Greater(vignette.Strength, 0.5f, "acelerando");
            yield return Wait(8f);
            Assert.IsFalse(vignette.GetComponent<MeshRenderer>().enabled, "recto a velocidad constante");
            Drive(throttle: 1f, steering: 1f);
            yield return Wait(1.5f);
            Assert.Greater(vignette.Strength, 0.5f, "girando");
        }

        [UnityTest]
        public IEnumerator Half_throttle_settles_at_half_the_limit()
        {
            _spike.Mount();
            Drive(throttle: 0.5f);
            yield return Wait(8f);
            Assert.AreEqual(15f, _spike.Speed * 3.6f, 0.1f);
        }

        [UnityTest]
        public IEnumerator Losing_tracking_cuts_the_throttle()
        {
            _spike.Mount();
            Drive(throttle: 1f);
            yield return Wait(1f);
            float speed = _spike.Speed;
            Assert.Greater(speed, 0.2f);

            Drive(throttle: 1f, tracked: false);
            yield return Wait(0.5f);
            Assert.IsFalse(_spike.Input.BothTracked);
            Assert.Less(_spike.Speed, speed);
        }

        [UnityTest]
        public IEnumerator Brakes_stop_the_ride()
        {
            _spike.Mount();
            Drive(throttle: 1f);
            yield return Wait(1f);
            Assert.Greater(_spike.Speed, 0.2f);
            Drive(brake: 1f);
            yield return Wait(2f);
            Assert.AreEqual(0f, _spike.Speed);
        }

        [UnityTest]
        public IEnumerator Getting_off_after_a_turn_and_a_climb_does_not_move_the_view()
        {
            yield return Wait(0.5f); // Auto Hand termina de asentar la altura inicial.
            _mode.Enter();
            // Terreno más alto al final del recorrido. Mover «Floor» lo convertiría en plataforma móvil de Auto Hand.
            GameObject hill = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hill.transform.position = new Vector3(4f, 0.5f, 3f);
            hill.transform.localScale = new Vector3(6f, 1f, 6f);
            _rig.SetPositionAndRotation(new Vector3(4f, 1f, 3f), Quaternion.Euler(0f, 90f, 0f));
            _player.trackingContainer.localPosition += new Vector3(0.3f, 0f, 0.1f); // El usuario se inclinó.
            yield return null;
            Vector3 head = Head;
            Assert.IsTrue(_mode.IsRiding);

            _mode.Exit();
            Assert.AreEqual(0f, Vector3.Distance(head, Head), 0.001f, "al salir: " + (Head - head));
            yield return Wait(0.3f);

            Assert.AreEqual(0f, Vector3.Distance(head, Head), 0.03f, "después: " + (Head - head));
            Assert.AreEqual(90f, _player.headCamera.transform.eulerAngles.y, 0.5f);
        }
    }
}
