using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace RideSafe.Module02.Tests
{
    [TestFixture(SteeringMethod.ControllerLine)]
    [TestFixture(SteeringMethod.MeanOrientation)]
    public class MountedSteeringCalibrationTests
    {
        private readonly SteeringMethod _method;
        private MountedSteeringConfigSO _config;
        private MountedSteering _steering;

        public MountedSteeringCalibrationTests(SteeringMethod method) => _method = method;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<MountedSteeringConfigSO>();
            _config.DeadZoneDegrees = 2f;
            _config.MaxAngleDegrees = 32f;
            _config.SmoothingSeconds = 0f;
            _steering = new MountedSteering(_method, _config);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        /// <summary>Manubrio de 60 cm girado `degrees` (positivo = derecha), con los mandos inclinados en su soporte.</summary>
        private static (Pose left, Pose right) Bar(float degrees)
        {
            Quaternion turn = Quaternion.Euler(0f, degrees, 0f);
            var center = new Vector3(0.1f, 1.05f, 0.45f);
            return (new Pose(center + turn * new Vector3(-0.3f, 0f, 0f), turn * Quaternion.Euler(35f, 12f, -8f)),
                    new Pose(center + turn * new Vector3(0.3f, 0f, 0f), turn * Quaternion.Euler(35f, -12f, 8f)));
        }

        private float Tick(float degrees, bool tracked = true, float deltaTime = 0.02f)
        {
            (Pose left, Pose right) = Bar(degrees);
            return _steering.Tick(left, right, tracked, deltaTime);
        }

        private void Calibrate(float degrees = 0f)
        {
            (Pose left, Pose right) = Bar(degrees);
            _steering.Calibrate(left, right);
        }

        [Test]
        public void Steers_only_after_calibration()
        {
            Assert.AreEqual(0f, Tick(17f));
            Calibrate();
            Assert.IsTrue(_steering.IsCalibrated);
            Assert.AreEqual(0.5f, Tick(17f), 0.001f);
        }

        // (giro - 2 de zona muerta) / (32 - 2)
        [TestCase(1.5f, 0f)]
        [TestCase(-1.5f, 0f)]
        [TestCase(17f, 0.5f)]
        [TestCase(-17f, -0.5f)]
        [TestCase(32f, 1f)]
        [TestCase(60f, 1f)]
        [TestCase(-60f, -1f)]
        public void Bar_angle_becomes_steering(float degrees, float expected)
        {
            Calibrate();
            Assert.AreEqual(expected, Tick(degrees), 0.001f);
        }

        [Test]
        public void Neutral_is_the_calibrated_position_not_the_room()
        {
            Calibrate(40f);
            Assert.AreEqual(0f, Tick(40f), 0.001f);
            Assert.AreEqual(0.5f, Tick(57f), 0.001f);
        }

        [Test]
        public void Smoothing_gives_the_same_result_at_any_frame_rate()
        {
            _config.SmoothingSeconds = 0.1f;
            const float total = 0.2f;
            // Respuesta exponencial a un escalón de 0,5 tras dos constantes de tiempo: 0,5 * (1 - e^-2)
            const float expected = 0.43233f;
            float[][] runs =
            {
                Enumerable.Repeat(total / 29f, 29).ToArray(),
                Enumerable.Repeat(total / 14f, 14).ToArray(),
                Enumerable.Repeat(0.02f, 10).ToArray(),
                new[] { 0.007f, 0.05f, 0.013f, 0.03f, 0.1f }
            };
            foreach (float[] run in runs)
            {
                _steering = new MountedSteering(_method, _config);
                Calibrate();
                foreach (float step in run)
                    Tick(17f, true, step);
                Assert.AreEqual(expected, _steering.Value, 0.001f, run.Length + " pasos");
            }
        }

        [Test]
        public void Losing_tracking_holds_the_last_value()
        {
            Calibrate();
            Tick(17f);
            Assert.AreEqual(0.5f, Tick(-60f, false), 0.001f);
        }

        [Test]
        public void Recovering_tracking_does_not_jump()
        {
            _config.SmoothingSeconds = 0.1f;
            Calibrate();
            for (int i = 0; i < 200; i++) Tick(17f);
            for (int i = 0; i < 50; i++) Tick(17f, false);

            // Un paso de 0,01 s recorre el 9,5 % del camino de 0,5 a -1.
            Assert.AreEqual(0.357f, Tick(-60f, true, 0.01f), 0.002f);
        }

        [Test]
        public void Invalid_poses_do_not_poison_the_value()
        {
            Calibrate();
            Tick(17f);
            var broken = new Pose(new Vector3(float.NaN, 0f, 0f), new Quaternion(float.NaN, 0f, 0f, 1f));
            Assert.AreEqual(0.5f, _steering.Tick(broken, broken, true, 0.02f), 0.001f);
        }
    }
}
