using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// Sin partículas en la inspección (plan de la revisión del 24-11, T6b; documento del cliente:
    /// «sin destellos ni partículas en el centro de la escena»). Elegir un EPP o registrar un punto
    /// no instancia nada; el juicio solo llega en «Evaluación de tus elecciones», y la X de reprobar
    /// la sección se mantiene.
    /// <para>
    /// Solo se mira <see cref="ExamFeedback"/> y los <see cref="ParticleSystem"/> que aparezcan: la
    /// escena real puede tener otros legítimos (ambiente, ciudad) que no son feedback.
    /// </para>
    /// </summary>
    public class ExamFeedbackTests : CatalogFixture
    {
        private readonly List<GameObject> _objects = new List<GameObject>();
        private ZoneRunner _runner;
        private Module01Experience _experience;
        private ExamFeedback _feedback;

        [SetUp]
        public void SetUp()
        {
            var runnerGo = Keep(new GameObject("runner"));
            _runner = runnerGo.AddComponent<ZoneRunner>();
            _runner.ConfigureForTests(runnerGo.AddComponent<ItemInspector>(), null);

            var experienceGo = Keep(new GameObject("experience"));
            _experience = experienceGo.AddComponent<Module01Experience>();
            var camera = Keep(new GameObject("camera"));
            var cross = Keep(new GameObject("CrossFX"));
            cross.SetActive(false);

            _feedback = experienceGo.AddComponent<ExamFeedback>();
            _feedback.ConfigureForTests(_experience, camera.transform, cross);
        }

        [TearDown]
        public void TearDown()
        {
            if (_feedback != null && _feedback.LastSpawned != null)
                Object.DestroyImmediate(_feedback.LastSpawned);
            foreach (GameObject go in _objects)
                Object.DestroyImmediate(go);
            _objects.Clear();
        }

        private GameObject Keep(GameObject go)
        {
            _objects.Add(go);
            return go;
        }

        private static int Particles() =>
            Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;

        [Test]
        public void Seleccionar_un_EPP_no_hace_que_ExamFeedback_instancie_nada()
        {
            int before = Particles();
            _runner.RaiseSelectedForTests(Item("hazard_earbuds", SafetyItemCategory.Inappropriate));
            Assert.IsNull(_feedback.LastSpawned, "ni chulito, ni destellos, ni partículas de CompleteFX");
            Assert.AreEqual(before, Particles());
        }

        [Test]
        public void Registrar_un_punto_del_vehiculo_no_hace_que_ExamFeedback_instancie_nada()
        {
            int before = Particles();
            _runner.RaiseSelectedForTests(Item("point_brakes", SafetyItemCategory.Core));
            Assert.IsNull(_feedback.LastSpawned);
            Assert.AreEqual(before, Particles());
        }

        [Test]
        public void Reprobar_la_seccion_sigue_mostrando_la_X()
        {
            _experience.onEppFailed.Invoke();
            Assert.IsNotNull(_feedback.LastSpawned, "la X es el resultado de la evaluación, tras el video");
        }
    }
}
