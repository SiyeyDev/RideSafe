using System.Collections.Generic;
using System.Linq;
using Cachacos;
using NUnit.Framework;
using RideSafe.TaskSequence;
using UnityEngine;
using EntityId = RideSafe.TaskSequence.EntityId;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// El foco dentro de una estación del vehículo (plan de la revisión del 24-11, T5; G8): con un
    /// punto apuntado los demás se atenúan al instante y solo anima uno; cambiar de estación no deja
    /// foco, etiqueta ni contorno colgados; y cada marcador lleva el nombre de su elemento.
    /// </summary>
    public class ZoneRunnerFocusTests : CatalogFixture
    {
        private sealed class Point
        {
            public WorldObjectTaskEntity Entity;
            public InspectionMarker Marker;
            public InspectionHighlight Highlight;
        }

        private readonly List<GameObject> _objects = new List<GameObject>();
        private TaskContextService _registry;
        private TaskContextService _previousRegistry;
        private Material _material;
        private Mesh _mesh;
        private ZoneRunner _runner;
        private ZoneSO _cockpit;
        private ZoneSO _wheels;
        private Point _brakes;
        private Point _electrics;
        private Point _steering;
        private Point _tyres;

        [SetUp]
        public void SetUp()
        {
            _previousRegistry = ServiceLocator.Instance.RequestService<TaskContextService>();
            _registry = new TaskContextService();
            ServiceLocator.Instance.RegisterService(_registry);
            _mesh = TestMeshes.Tetrahedron();
            _material = new Material(Shader.Find("Unlit/Color"));

            SafetyItemSO brakes = Named(Item("point_brakes", SafetyItemCategory.Core), "M1/Point_Brakes");
            SafetyItemSO electrics = Named(Item("point_electrics", SafetyItemCategory.Core), "M1/Point_Electrics");
            SafetyItemSO steering = Named(Item("point_steering", SafetyItemCategory.Core), "M1/Point_Steering");
            SafetyItemSO tyres = Named(Item("point_wheels", SafetyItemCategory.Core), "M1/Point_Wheels");
            _cockpit = Zone("cockpit", brakes, electrics, steering);
            _wheels = Zone("wheels", tyres);
            _brakes = Make("cockpit", brakes);
            _electrics = Make("cockpit", electrics);
            _steering = Make("cockpit", steering);
            _tyres = Make("wheels", tyres);

            var go = Keep(new GameObject("runner"));
            _runner = go.AddComponent<ZoneRunner>();
            _runner.ConfigureForTests(go.AddComponent<ItemInspector>(), null);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in _objects)
                Object.DestroyImmediate(go);
            _objects.Clear();
            Object.DestroyImmediate(_material);
            Object.DestroyImmediate(_mesh);
            ServiceLocator.Instance.TryDeregisterService(_registry);
            if (_previousRegistry != null)
                ServiceLocator.Instance.RegisterService(_previousRegistry);
        }

        private GameObject Keep(GameObject go)
        {
            _objects.Add(go);
            return go;
        }

        private static SafetyItemSO Named(SafetyItemSO item, string nameKey)
        {
            item.ConfigureForTests(item.ItemId, nameKey, nameKey + "_Risk", SafetyItemCategory.Core);
            return item;
        }

        private Point Make(string zoneId, SafetyItemSO item)
        {
            // La entidad exige un Collider, y Collider es abstracto: hay que traerlo puesto.
            var go = Keep(new GameObject(item.ItemId, typeof(SphereCollider)));
            var entity = go.AddComponent<WorldObjectTaskEntity>();
            entity.Configure(new EntityId($"module01.{zoneId}.{item.ItemId}"), item.ItemId);
            Assert.IsTrue(_registry.RegisterEntity(entity));

            var billboard = new GameObject("Marker");
            billboard.transform.SetParent(go.transform, false);
            var marker = go.AddComponent<InspectionMarker>();
            marker.ConfigureForTests(null, billboard.transform);

            var part = Keep(new GameObject(item.ItemId + "_part", typeof(MeshFilter), typeof(MeshRenderer)));
            part.GetComponent<MeshFilter>().sharedMesh = _mesh;
            var highlight = go.AddComponent<InspectionHighlight>();
            highlight.ConfigureForTests(_material);
            highlight.Bind(part.transform);
            return new Point { Entity = entity, Marker = marker, Highlight = highlight };
        }

        private IEnumerable<InspectionMarker> CockpitMarkers => new[] { _brakes.Marker, _electrics.Marker, _steering.Marker };

        [Test]
        public void Cada_marcador_lleva_el_nombre_de_su_elemento()
        {
            _runner.Begin(_cockpit);
            _brakes.Entity.RaiseFocusForTests(true);
            Assert.AreEqual("M1/Point_Brakes", _brakes.Marker.LabelKey);
            Assert.AreEqual("M1/Point_Electrics", _electrics.Marker.LabelKey);
        }

        [Test]
        public void Con_un_foco_los_demas_se_atenuan_y_solo_uno_anima()
        {
            _runner.Begin(_cockpit);
            _brakes.Entity.RaiseFocusForTests(true);
            Assert.AreEqual(RideSafe.UI.UITokens.DimAlpha, _electrics.Marker.CurrentColor.a, 1e-3f);
            Assert.AreEqual(1, CockpitMarkers.Count(m => m.IsAnimating), "nunca dos animaciones a la vez");
            _brakes.Entity.RaiseFocusForTests(false);
            Assert.Greater(_electrics.Marker.CurrentColor.a, RideSafe.UI.UITokens.DimAlpha);
        }

        [Test]
        public void El_apuntado_no_se_atenua()
        {
            _runner.Begin(_cockpit);
            _brakes.Entity.RaiseFocusForTests(true);
            _brakes.Marker.TickForTests(1f);
            Assert.AreEqual(MarkerStyles.ElectricBlue.a, _brakes.Marker.CurrentColor.a, 1e-3f);
        }

        [Test]
        public void Cambiar_de_estacion_limpia_foco_etiqueta_y_contorno()
        {
            _runner.Begin(_cockpit);
            _brakes.Entity.RaiseFocusForTests(true);
            Assert.IsTrue(_brakes.Highlight.IsOutlineVisible, "apuntado: contorno encendido");

            _runner.Begin(_wheels);

            Assert.AreNotEqual(MarkerState.Focused, _brakes.Marker.State);
            Assert.IsFalse(_brakes.Marker.IsLabelVisible);
            Assert.IsFalse(_brakes.Highlight.IsOutlineVisible);
            Assert.AreEqual(MarkerStyles.PendingBlue.a, _electrics.Marker.CurrentColor.a, 1e-3f, "sin atenuado colgado");
        }

        [Test]
        public void Terminar_la_seccion_tambien_limpia()
        {
            _runner.Begin(_cockpit);
            _brakes.Entity.RaiseFocusForTests(true);
            _runner.Begin(null);
            Assert.AreNotEqual(MarkerState.Focused, _brakes.Marker.State);
            Assert.IsFalse(_brakes.Highlight.IsOutlineVisible);
        }
    }
}
