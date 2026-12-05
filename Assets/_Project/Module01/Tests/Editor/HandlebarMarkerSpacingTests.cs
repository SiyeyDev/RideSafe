using System.Linq;
using NUnit.Framework;
using RideSafe.Module01.Editor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// Revisión 24-11, T7: dirección, frenos y eléctrico comparten el manubrio. Vistos desde el punto
    /// de exhibición, sus áreas de clic (<see cref="InspectionMarker.ClickSize"/>) no pueden pisarse, y
    /// cada aro tiene que caer dentro de su pieza. Se mide en la escena v5, con la bici girada como
    /// en la estación de cabina.
    /// </summary>
    public class HandlebarMarkerSpacingTests
    {
        private const string ScenePath = "Assets/_Project/Scene/RideSafe_Garaje_v5.unity";
        private const string EbikePath = "Assets/_Project/Module01/Data/SO_VehicleProfile_Ebike.asset";
        private const float Margin = .02f;
        private static readonly string[] Handlebar = { "point_steering", "point_brakes", "point_electrics" };

        private Scene _scene;
        private bool _openedHere;
        private Transform _bike;
        private Quaternion _bikeRotation;
        private Transform _eye;
        private VehicleProfileSO _profile;

        [OneTimeSetUp]
        public void Open()
        {
            _scene = SceneManager.GetSceneByPath(ScenePath);
            _openedHere = !_scene.isLoaded;
            if (_openedHere)
                _scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            Transform[] all = _scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToArray();
            _bike = all.First(t => t.name == "ebike");
            _eye = all.First(t => t.name == "anchor_" + Module01Director.VehicleAnchorId);
            _profile = UnityEditor.AssetDatabase.LoadAssetAtPath<VehicleProfileSO>(EbikePath);
            _bikeRotation = _bike.localRotation;
            ZoneSO cockpit = _profile.InspectionZones.First(z => z.ZoneId == "cockpit");
            _bike.localRotation = Quaternion.Euler(0f, _profile.YawFor(cockpit), 0f);
        }

        [OneTimeTearDown]
        public void Close()
        {
            _bike.localRotation = _bikeRotation;
            if (_openedHere)
                EditorSceneManager.CloseScene(_scene, true);
        }

        private Transform Mount(string point) => _bike.Find("mount_" + point);

        [Test]
        public void Desde_el_punto_de_vista_las_areas_de_clic_del_manubrio_no_se_pisan()
        {
            Vector3[] eye = Handlebar.Select(p => _eye.InverseTransformPoint(Mount(p).position)).ToArray();
            float depth = eye.Average(c => c.z);
            Vector2[] screen = eye.Select(c => new Vector2(c.x, c.y) * (depth / c.z)).ToArray();
            for (int a = 0; a < Handlebar.Length; a++)
                for (int b = a + 1; b < Handlebar.Length; b++)
                {
                    Vector2 d = screen[a] - screen[b];
                    float gap = Mathf.Max(Mathf.Abs(d.x), Mathf.Abs(d.y));
                    Assert.GreaterOrEqual(gap, InspectionMarker.ClickSize.x + Margin,
                        $"{Handlebar[a]} y {Handlebar[b]} se pisan: {d.x * 100:F1} x {d.y * 100:F1} cm en pantalla");
                }
        }

        [TestCase("point_steering")]
        [TestCase("point_brakes")]
        [TestCase("point_electrics")]
        public void Cada_aro_del_manubrio_cae_en_su_pieza(string point)
        {
            Transform part = _bike.GetComponentsInChildren<Transform>(true).First(t => t.name == _profile.PartNameFor(point));
            Bounds box = Module01VehicleStaging.PartBounds(_bike, part);
            box.Expand(.01f);
            Assert.IsTrue(box.Contains(_bike.InverseTransformPoint(Mount(point).position)),
                point + " no cae dentro de '" + part.name + "'");
        }
    }
}
