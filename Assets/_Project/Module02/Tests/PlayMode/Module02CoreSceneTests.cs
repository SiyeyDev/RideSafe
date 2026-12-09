using System.Collections;
using System.Linq;
using Autohand;
using NUnit.Framework;
using RideSafe.Module02.AutoHand;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace RideSafe.Module02.Tests
{
    /// <summary>M02_Core con CITY PARTE 1 cargada encima, sin visor.</summary>
    public class Module02CoreSceneTests
    {
        private const string ScenePath = "Assets/_Project/Module02/Scenes/M02_Core.unity";
        private const float RoadHeight = -0.06f;

        private AutoHandPlayer _player;
        private RideRigSpike _spike;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            LogAssert.ignoreFailingMessages = true; // Sin visor: los avisos de Auto Hand/OpenXR no son nuestros.
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            _player = Object.FindAnyObjectByType<AutoHandPlayer>();
            _spike = Object.FindAnyObjectByType<RideRigSpike>();
            var loader = Object.FindAnyObjectByType<AdditiveSceneLoader>();
            for (float end = Time.realtimeSinceStartup + 120f; !loader.IsLoaded && Time.realtimeSinceStartup < end;)
                yield return null;
            Assert.IsTrue(loader.IsLoaded, "la ciudad no cargó");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            LogAssert.ignoreFailingMessages = false;
            yield return null;
        }

        [UnityTest]
        public IEnumerator City_loads_around_a_player_standing_on_the_road()
        {
            yield return new WaitForSeconds(1f);
            Assert.AreEqual("CITY PARTE 1", SceneManager.GetActiveScene().name);
            Assert.AreEqual(1, Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Exclude).Count(l => l.isActiveAndEnabled), "AudioListener");
            Assert.IsTrue(Object.FindObjectsByType<Camera>(FindObjectsInactive.Exclude)
                .Where(c => c.isActiveAndEnabled && c.targetTexture == null)
                .All(c => c.transform.IsChildOf(_player.transform.parent)), "solo cámaras del XRPlayer");
            Assert.AreEqual(GameObject.Find("Start_Barrio").transform.position.y, _player.transform.parent.position.y, 0.05f);
        }

        [UnityTest]
        public IEnumerator User_starts_on_the_bike_but_it_does_not_move_until_confirmed()
        {
            yield return new WaitForSeconds(1.5f);
            Transform bike = Object.FindAnyObjectByType<RideBikeView>().transform;
            Vector3 seat = bike.InverseTransformPoint(_player.headCamera.transform.position);
            Assert.IsTrue(_spike.GetComponent<RidingModeSwitch>().IsRiding, "ya montado");
            Assert.IsFalse(_spike.IsRiding, "sin confirmar");
            Assert.AreEqual(0f, seat.x, 0.05f);
            Assert.AreEqual(-0.15f, seat.z, 0.1f, "sobre el sillín");

            Vector3 start = bike.position;
            FullThrottle();
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(0f, Vector3.Distance(start, bike.position), 0.001f);
        }

        [UnityTest]
        public IEnumerator Before_riding_hands_follow_the_controllers_and_rest_on_the_grips_when_close()
        {
            yield return new WaitForSeconds(1.5f);
            var bike = Object.FindAnyObjectByType<RideBikeView>();
            foreach (Hand hand in new[] { _player.handLeft, _player.handRight })
            {
                Transform grip = hand.left ? bike.LeftGrip : bike.RightGrip;
                hand.follow.SetPositionAndRotation(grip.position + new Vector3(0f, -0.3f, -0.3f), Quaternion.Euler(10f, 40f, 0f));
                yield return null;
                Assert.AreEqual(0f, Vector3.Distance(hand.follow.position, hand.transform.position), 0.001f, hand.name + " sigue al mando");
                Assert.AreEqual(0f, Quaternion.Angle(hand.follow.rotation, hand.transform.rotation), 0.1f, hand.name + " gira con el mando");

                hand.follow.position += grip.position + Vector3.up * 0.08f - hand.palmTransform.position;
                yield return null;
                Assert.AreEqual(0f, Vector3.Distance(grip.position, hand.palmTransform.position), 0.025f, hand.name + " en el puño");

                hand.follow.position += Vector3.up * 0.3f;
                yield return null;
                Assert.AreEqual(0f, Vector3.Distance(hand.follow.position, hand.transform.position), 0.001f, hand.name + " se suelta al alejarla");
            }
            Assert.IsFalse(_spike.IsRiding);
        }

        [UnityTest]
        public IEnumerator Start_points_move_the_bike_only_when_stopped()
        {
            var points = _spike.GetComponent<RideStartPoints>();
            Transform bike = Object.FindAnyObjectByType<RideBikeView>().transform;
            Transform avenue = GameObject.Find("Start_Avenida").transform;
            points.Next();
            Assert.Greater(Vector3.Distance(avenue.position, bike.position), 50f, "sin confirmar no salta");

            _spike.Mount();
            points.Next();
            Assert.AreEqual(0f, Vector3.Distance(avenue.position, bike.position), 0.001f);
            Assert.AreEqual(270f, _player.headCamera.transform.eulerAngles.y, 0.5f);

            FullThrottle();
            yield return new WaitForSeconds(1f);
            Vector3 riding = bike.position;
            Assert.Less(riding.x, avenue.position.x - 0.3f, "avanza hacia el oeste");
            points.Next();
            Assert.AreEqual(0f, Vector3.Distance(riding, bike.position), 0.01f, "en marcha no salta");
        }

        [UnityTest]
        public IEnumerator Leaving_home_rolls_down_the_driveway_to_the_road()
        {
            yield return new WaitForSeconds(1f);
            Transform bike = Object.FindAnyObjectByType<RideBikeView>().transform;
            Assert.AreEqual(0.12f, bike.position.y, 0.01f, "entrada de la casa");
            _spike.Mount();
            FullThrottle();
            float previous = bike.position.y;
            for (float end = Time.time + 8f; bike.position.z < -180f && Time.time < end;)
            {
                yield return null;
                Assert.AreEqual(previous, bike.position.y, 0.05f, "sin escalones");
                previous = bike.position.y;
            }
            Assert.AreEqual(RoadHeight, bike.position.y, 0.01f, "calle");
            Assert.AreEqual(176.5f, bike.position.x, 0.05f, "sale de frente a la calle");
        }

        private void FullThrottle()
        {
            ((MonoBehaviour)_spike.GetComponent("DesktopRideKeyboard")).enabled = false;
            var desktop = _spike.GetComponent<DesktopRideInput>();
            desktop.enabled = true;
            desktop.Values = new RideInputState { Throttle = 1f, LeftTracked = true, RightTracked = true, MappingValid = true };
        }

        [UnityTest]
        public IEnumerator City_occlusion_culling_works_when_loaded_additively()
        {
            var view = new GameObject("View").AddComponent<Camera>();
            view.transform.SetPositionAndRotation(new Vector3(-97f, 1.6f, -55f), Quaternion.identity);
            view.targetTexture = new RenderTexture(256, 256, 24);
            view.enabled = false;
            foreach (Camera other in _player.transform.parent.GetComponentsInChildren<Camera>())
                other.enabled = false;
            MeshRenderer[] renderers = Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude);

            var visible = new int[2];
            for (int i = 0; i < 2; i++)
            {
                view.useOcclusionCulling = i == 1;
                for (int frame = 0; frame < 3; frame++)
                {
                    yield return null;
                    view.Render();
                }
                visible[i] = renderers.Count(r => r.isVisible);
            }
            TestContext.WriteLine("visibles sin oclusión " + visible[0] + ", con oclusión " + visible[1]);
            Assert.Greater(visible[0], 1000);
            Assert.Less(visible[1], visible[0] * 0.7f, "sin " + visible[0] + " con " + visible[1]);
        }
    }
}
