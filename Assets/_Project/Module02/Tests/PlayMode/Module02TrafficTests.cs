using System.Collections;
using System.Linq;
using CachacosInteractive.Traffic;
using CachacosInteractive.Traffic.Pedestrians;
using CachacosInteractive.Traffic.Vehicles;
using NUnit.Framework;
using RideSafe.Module02.AutoHand;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace RideSafe.Module02.Tests
{
    /// <summary>Tráfico de ambiente de M02_Core con la ciudad real, sin visor.</summary>
    public class Module02TrafficTests
    {
        private const string ScenePath = "Assets/_Project/Module02/Scenes/M02_Core.unity";

        private RideRigSpike _spike;
        private Transform _bike;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            LogAssert.ignoreFailingMessages = true; // Sin visor: los avisos de Auto Hand/OpenXR no son nuestros.
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#endif
            _spike = Object.FindAnyObjectByType<RideRigSpike>();
            _bike = Object.FindAnyObjectByType<RideBikeView>().transform;
            var loader = Object.FindAnyObjectByType<AdditiveSceneLoader>();
            for (float end = Time.realtimeSinceStartup + 120f; !loader.IsLoaded && Time.realtimeSinceStartup < end;)
                yield return null;
            Assert.IsTrue(loader.IsLoaded, "la ciudad no cargó");
            yield return new WaitForSeconds(1f);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            LogAssert.ignoreFailingMessages = false;
            Time.timeScale = 1f;
            yield return null;
        }

        private static T Find<T>(string name) where T : Component
        {
            T found = Object.FindObjectsByType<T>(FindObjectsInactive.Include).FirstOrDefault(c => c.name == name);
            Assert.IsNotNull(found, "falta " + name);
            return found;
        }

        /// <summary>Deja un solo carro en la red, a la velocidad de su carril.</summary>
        private static TrafficVehicle PlaceOnlyCar(string lane, float x, float z)
        {
            var spawner = Find<VehicleSpawner>("Cars");
            spawner.enabled = false;
            foreach (TrafficVehicle other in spawner.ActiveVehicles)
                other.gameObject.SetActive(false);
            TrafficLane on = Find<TrafficLane>(lane);
            TrafficVehicle car = Object.Instantiate(spawner.prefabs[0].prefab).GetComponent<TrafficVehicle>();
            car.Place(on, on.Path.ClosestDistance(new Vector3(x, 0f, z), out _), on.SpeedLimitMs);
            return car;
        }

        /// <summary>Un peatón nuevo, caminando delante de la bici por un tramo propio, sin desvío lateral al azar.</summary>
        private Pedestrian PlaceInFront(float distance)
        {
            var path = new GameObject("TestWalk").AddComponent<WalkPath>();
            path.width = 0f;
            path.SetWorldPoints(new[] { _bike.position + _bike.forward * distance, _bike.position + _bike.forward * (distance + 20f) });
            GameObject prefab = Object.FindAnyObjectByType<PedestrianSpawner>().prefabs[0].prefab;
            Pedestrian person = Object.Instantiate(prefab).GetComponent<Pedestrian>();
            person.Place(path, 0f, true);
            person.transform.position = path.Path.Start;
            return person;
        }

        [UnityTest]
        public IEnumerator Parked_cars_stay_only_in_the_residential_area()
        {
            MeshRenderer[] cars = Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include)
                .Where(m => m.gameObject.scene.name == "CITY PARTE 1" && (m.name == "Car" || m.name.StartsWith("Car ("))).ToArray();
            Assert.AreEqual(28, cars.Length);
            CollectionAssert.AreEquivalent(new[] { "Car", "Car (1)", "Car (2)", "Car (3)", "Car (4)", "Car (5)", "Car (27)" },
                cars.Where(c => c.gameObject.activeInHierarchy).Select(c => c.name));
            yield return null;
        }

        [UnityTest]
        public IEnumerator Every_lane_leads_somewhere()
        {
            Assert.GreaterOrEqual(TrafficLane.All.Count, 10);
            foreach (TrafficLane lane in TrafficLane.All)
                Assert.IsNotEmpty(lane.next, lane.name + " no tiene salida");
            yield return null;
        }

        [UnityTest]
        public IEnumerator People_walk_near_home()
        {
            var spawner = Find<PedestrianSpawner>("HomePedestrians");
            Pedestrian[] people = spawner.ActivePedestrians.ToArray();
            Assert.AreEqual(6, people.Length);
            Vector3[] before = people.Select(p => p.transform.position).ToArray();
            yield return new WaitForSeconds(3f);
            int walked = people.Where((p, i) => Vector3.Distance(p.transform.position, before[i]) > 1f).Count();
            Assert.GreaterOrEqual(walked, 4, "caminan");
            Assert.IsTrue(people.All(p => Vector3.Distance(p.transform.position, _bike.position) < 60f), "cerca de casa");
        }

        [UnityTest]
        public IEnumerator Avenue_fills_with_moving_cars_and_people()
        {
            _spike.Mount();
            _spike.GetComponent<RideStartPoints>().Next();
            Time.timeScale = 4f;
            yield return new WaitForSeconds(60f);
            var cars = Find<VehicleSpawner>("Cars");
            TrafficVehicle[] near = cars.ActiveVehicles
                .Where(c => Vector3.Distance(c.transform.position, _bike.position) < 200f).ToArray();
            Assert.GreaterOrEqual(near.Length, 4, "carros cerca");
            Assert.LessOrEqual(cars.ActiveVehicles.Count, 8);
            Assert.IsTrue(near.Any(c => c.Speed > 3f), "alguno circula");
            Assert.GreaterOrEqual(Find<PedestrianSpawner>("AvenuePedestrians").ActivePedestrians.Count, 20, "peatones");
        }

        [UnityTest]
        public IEnumerator Every_zone_has_its_people_from_the_start()
        {
            foreach (PedestrianSpawner spawner in Object.FindObjectsByType<PedestrianSpawner>())
                Assert.AreEqual(spawner.maxPedestrians, spawner.ActivePedestrians.Count, spawner.name);
            Assert.GreaterOrEqual(Pedestrian.All.Count, 60);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Heavy_city_models_have_light_versions_for_the_distance()
        {
            LODGroup[] groups = Object.FindObjectsByType<LODGroup>()
                .Where(g => g.gameObject.scene.name == "CITY PARTE 1" && g.transform.Find("Lod2") != null).ToArray();
            Assert.Greater(groups.Length, 100);
            foreach (LODGroup group in groups)
            {
                var near = group.GetComponent<MeshRenderer>();
                var far = group.transform.Find("Lod2").GetComponent<MeshRenderer>();
                CollectionAssert.AreEqual(near.sharedMaterials, far.sharedMaterials, group.name);
                Assert.AreEqual(near.lightmapIndex, far.lightmapIndex, group.name + " conserva su luz");
                Assert.AreEqual(near.lightmapScaleOffset, far.lightmapScaleOffset, group.name + " conserva su luz");
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator Pedestrians_are_animated_characters()
        {
            foreach (PedestrianSpawner spawner in Object.FindObjectsByType<PedestrianSpawner>())
                Assert.GreaterOrEqual(spawner.prefabs.Select(p => p.prefab).Distinct().Count(), 11, spawner.name);
            Pedestrian person = PlaceInFront(6f);
            Animator animator = person.GetComponentInChildren<Animator>();
            Assert.IsTrue(animator.isHuman);
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate; // Sin cámara que lo mire en batch.
            Transform foot = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
            float min = float.MaxValue, max = float.MinValue;
            for (float end = Time.time + 3f; Time.time < end;)
            {
                yield return null;
                float z = person.transform.InverseTransformPoint(foot.position).z;
                min = Mathf.Min(min, z);
                max = Mathf.Max(max, z);
            }
            Assert.Greater(max - min, 0.3f, "mueve las piernas");
        }

        [UnityTest]
        public IEnumerator Riding_into_a_pedestrian_knocks_them_down()
        {
            _spike.Mount();
            var ride = Object.FindAnyObjectByType<DesktopRideInput>(FindObjectsInactive.Include);
            ((MonoBehaviour)_spike.GetComponent("DesktopRideKeyboard")).enabled = false;
            ride.enabled = true;
            ride.Values = new RideInputState { LeftTracked = true, RightTracked = true, MappingValid = true };
            yield return null;

            Pedestrian touching = PlaceInFront(0.5f);
            yield return new WaitForSeconds(0.3f);
            Assert.AreNotEqual(PedestrianState.Fallen, touching.State, "la bici parada no tumba a nadie");
            Object.Destroy(touching.gameObject);

            Pedestrian person = PlaceInFront(5f);
            Animator animator = person.GetComponentInChildren<Animator>();
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            ride.Values = new RideInputState { Throttle = 1f, LeftTracked = true, RightTracked = true, MappingValid = true };
            for (float end = Time.time + 15f; person.State != PedestrianState.Fallen && Time.time < end;)
                yield return null;
            Assert.AreEqual(PedestrianState.Fallen, person.State, "cae al atropellarlo");
            Assert.Less(Vector3.Angle(person.transform.forward, -_bike.forward), 5f, "mira contra la marcha y cae hacia atrás");
            yield return new WaitForSeconds(3f);
            float head = animator.GetBoneTransform(HumanBodyBones.Head).position.y - person.transform.position.y;
            Assert.Less(head, 0.6f, "en el suelo");
        }

        [UnityTest]
        public IEnumerator Cars_come_in_many_models()
        {
            GameObject[] cars = Find<VehicleSpawner>("Cars").prefabs.Select(p => p.prefab).Distinct().ToArray();
            Assert.GreaterOrEqual(cars.Length, 12);
            foreach (GameObject prefab in cars)
            {
                GameObject car = Object.Instantiate(prefab, Vector3.up * 500f, Quaternion.identity);
                var bounds = new Bounds(car.transform.position, Vector3.zero);
                foreach (MeshRenderer part in car.GetComponentsInChildren<MeshRenderer>())
                    bounds.Encapsulate(part.bounds);
                Assert.AreEqual(car.GetComponent<TrafficVehicle>().length, bounds.size.z, 0.1f, prefab.name + " largo");
                Assert.AreEqual(500f, bounds.min.y, 0.03f, prefab.name + " apoyado en el suelo");
                Object.Destroy(car);
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator A_car_stops_behind_the_stopped_rider()
        {
            _spike.Mount();
            _spike.GetComponent<RideStartPoints>().Next();
            _bike.position += Vector3.left * 20f; // Deja espacio de frenado dentro del carril.
            yield return null;
            TrafficVehicle car = PlaceOnlyCar("AvenueWest", _bike.position.x + 33f, -78f);
            yield return new WaitForSeconds(10f);
            Assert.Less(car.Speed, 0.1f, "detenido");
            float gap = car.transform.position.x - car.Length * 0.5f - (_bike.position.x + 0.9f);
            Assert.That(gap, Is.InRange(0.3f, 5f), "detrás de la bici; carro en " + car.transform.position + " delante tiene " + string.Join(", ", Physics.OverlapBox(
                car.transform.position + car.transform.forward * 5f + Vector3.up * 0.9f, new Vector3(3f, 0.5f, 0.9f)).Select(c => c.name)));
        }

        [UnityTest]
        public IEnumerator Cars_wait_at_the_red_light_and_the_lamps_match()
        {
            var signal = Find<SignalController>("Signal");
            signal.Plan = SignalPlan.CreateFixed(SignalState.Red, SignalState.Green, SignalState.PedDontWalk, SignalState.PedWalk);
            TrafficVehicle car = PlaceOnlyCar("North", -106.5f, -10f);
            yield return new WaitForSeconds(10f);
            Assert.AreEqual(VehicleState.WaitingSignal, car.State);
            Assert.Less(car.transform.position.z + car.Length * 0.5f, 20.8f, "antes de la línea");

            SignalHead[] heads = signal.GetComponentsInChildren<SignalHead>();
            Assert.AreEqual(8, heads.Length);
            foreach (SignalHead head in heads.Where(h => h.red != null))
            {
                Assert.AreEqual(head.group == 0, head.red.activeSelf, "rojo del grupo " + head.group);
                Assert.AreEqual(head.group == 1, head.green.activeSelf, "verde del grupo " + head.group);
                Assert.IsFalse(head.yellow.activeSelf);
            }
            foreach (SignalHead head in heads.Where(h => h.walk != null))
            {
                Assert.AreEqual(head.group == 3, head.walk.activeSelf, "pasar del grupo " + head.group);
                Assert.AreEqual(head.group == 2, head.dontWalk.activeSelf, "esperar del grupo " + head.group);
            }

            signal.Plan = SignalPlan.CreateFixed(SignalState.Green, SignalState.Red, SignalState.PedDontWalk, SignalState.PedDontWalk);
            for (float end = Time.time + 40f; car.CurrentLane.name == "North" && Time.time < end;)
                yield return null;
            Assert.AreNotEqual("North", car.CurrentLane.name, "sigue con el verde");
        }

        [UnityTest]
        public IEnumerator The_bike_is_solid_for_cars_only_while_riding()
        {
            Collider body = Find<RiderObstacle>("RiderObstacle").GetComponent<Collider>();
            var mode = _spike.GetComponent<RidingModeSwitch>();
            mode.Exit();
            yield return null;
            Assert.IsFalse(body.enabled, "a pie no empuja al jugador");
            mode.Enter();
            yield return null;
            Assert.IsTrue(body.enabled);
        }
    }
}
