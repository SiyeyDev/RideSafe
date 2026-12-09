using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace RideSafe.Module02.Tests
{
    public class RideInputStateTests
    {
        [Test]
        public void Values_out_of_range_are_clamped()
        {
            RideInputState state = new RideInputState { Steering = -3f, Throttle = 1.4f, FrontBrake = -0.2f, RearBrake = 0.6f }.Sanitized();

            Assert.AreEqual(-1f, state.Steering);
            Assert.AreEqual(1f, state.Throttle);
            Assert.AreEqual(0f, state.FrontBrake);
            Assert.AreEqual(0.6f, state.RearBrake);
        }

        [Test]
        public void NaN_reads_as_zero()
        {
            RideInputState state = new RideInputState
            { Steering = float.NaN, Throttle = float.NaN, FrontBrake = float.NaN, RearBrake = float.NaN }.Sanitized();

            Assert.AreEqual(0f, state.Steering);
            Assert.AreEqual(0f, state.Throttle);
            Assert.AreEqual(0f, state.FrontBrake);
            Assert.AreEqual(0f, state.RearBrake);
        }

        [TestCase(true, true, true)]
        [TestCase(true, false, false)]
        [TestCase(false, true, false)]
        public void Both_tracked_needs_the_two_controllers(bool left, bool right, bool expected) =>
            Assert.AreEqual(expected, new RideInputState { LeftTracked = left, RightTracked = right }.BothTracked);
    }

    public class DesktopRideInputTests
    {
        [Test]
        public void Assigned_values_reach_the_state_already_clamped()
        {
            var input = new GameObject("desktop").AddComponent<DesktopRideInput>();
            try
            {
                input.Values = new RideInputState
                {
                    Steering = 0.5f, Throttle = 2f, FrontBrake = 0.3f, RearBrake = 0.4f,
                    PausePressed = true, RecenterPressed = true, LeftTracked = true, RightTracked = false
                };

                RideInputState state = input.Current;

                Assert.AreEqual(0.5f, state.Steering);
                Assert.AreEqual(1f, state.Throttle);
                Assert.AreEqual(0.3f, state.FrontBrake);
                Assert.AreEqual(0.4f, state.RearBrake);
                Assert.IsTrue(state.PausePressed && state.RecenterPressed && state.LeftTracked);
                Assert.IsFalse(state.RightTracked);
            }
            finally { Object.DestroyImmediate(input.gameObject); }
        }
    }

    public class AutoHandRideInputMappingTests
    {
        private sealed class FakeControls : IRideControls
        {
            public readonly Dictionary<RideAxis, float> Axes = new Dictionary<RideAxis, float>();
            public readonly HashSet<RideButton> Buttons = new HashSet<RideButton>();

            // Imita el fallo de Auto Hand: lo no asignado cae en un control pulsado. El mapa no debe preguntar por None.
            public float Read(RideAxis axis) => axis == RideAxis.None ? 1f : Axes.TryGetValue(axis, out float v) ? v : 0f;
            public bool IsPressed(RideButton button) => button == RideButton.None || Buttons.Contains(button);
            public bool LeftTracked { get; set; } = true;
            public bool RightTracked { get; set; } = true;
        }

        private RideInputMapSO _map;
        private FakeControls _controls;

        [SetUp]
        public void SetUp()
        {
            _map = ScriptableObject.CreateInstance<RideInputMapSO>();
            _controls = new FakeControls();
            _controls.Axes[RideAxis.LeftTrigger] = 0.1f;
            _controls.Axes[RideAxis.LeftGrip] = 0.2f;
            _controls.Axes[RideAxis.RightTrigger] = 0.3f;
            _controls.Axes[RideAxis.RightGrip] = 0.4f;
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_map);

        private RideInputState Map() => RideInputMapper.Map(_map, _controls, 0.25f);

        [Test]
        public void Right_grip_is_throttle() => Assert.AreEqual(0.4f, Map().Throttle);

        [Test]
        public void Right_trigger_is_front_brake() => Assert.AreEqual(0.3f, Map().FrontBrake);

        [Test]
        public void Left_trigger_is_rear_brake() => Assert.AreEqual(0.1f, Map().RearBrake);

        [Test]
        public void Steering_and_tracking_pass_through()
        {
            _controls.RightTracked = false;
            RideInputState state = Map();
            Assert.AreEqual(0.25f, state.Steering);
            Assert.IsTrue(state.LeftTracked);
            Assert.IsFalse(state.RightTracked);
            Assert.IsTrue(state.MappingValid);
        }

        [Test]
        public void Changing_the_asset_changes_the_reading()
        {
            _map.Throttle = RideAxis.LeftGrip;
            Assert.AreEqual(0.2f, Map().Throttle);
        }

        [Test]
        public void Axis_without_binding_is_zero_and_invalid_even_with_the_trigger_pressed()
        {
            _controls.Axes[RideAxis.RightTrigger] = 1f;
            Assert.IsTrue(Map().MappingValid);

            _map.FrontBrake = RideAxis.None;
            Assert.AreEqual(0f, Map().FrontBrake);
            Assert.IsFalse(Map().MappingValid);
        }

        [Test]
        public void Same_control_for_two_actions_is_invalid()
        {
            Assert.IsTrue(Map().MappingValid);
            _map.Throttle = RideAxis.RightTrigger;
            Assert.IsFalse(Map().MappingValid);
        }

        [Test]
        public void Both_brakes_to_the_end_do_not_activate()
        {
            _map.Activation = RideButton.RightPrimary;
            _controls.Axes[RideAxis.LeftTrigger] = 1f;
            _controls.Axes[RideAxis.RightTrigger] = 1f;
            Assert.IsFalse(Map().ActivationPressed);

            _controls.Buttons.Add(RideButton.RightPrimary);
            Assert.IsTrue(Map().ActivationPressed);
        }

        [Test]
        public void Pause_and_recenter_fire_only_with_their_own_binding()
        {
            Assert.IsFalse(Map().PausePressed || Map().RecenterPressed || Map().ActivationPressed, "sin binding");

            _map.Pause = RideButton.LeftSecondary;
            _map.Recenter = RideButton.LeftPrimary;
            _controls.Buttons.Add(RideButton.LeftSecondary);
            Assert.IsTrue(Map().PausePressed);
            Assert.IsFalse(Map().RecenterPressed);

            _controls.Buttons.Add(RideButton.LeftPrimary);
            Assert.IsTrue(Map().RecenterPressed);
        }
    }
}
