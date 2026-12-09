using NUnit.Framework;
using UnityEngine;

namespace RideSafe.Module02.Tests
{
    public class RiderAlignmentTests
    {
        private static readonly Pose Vehicle = new Pose(new Vector3(50f, 2f, -30f), Quaternion.Euler(0f, 270f, 0f));
        private static readonly Vector3 Grips = Vehicle.position + Vehicle.rotation * new Vector3(0f, 1.08f, 0.3f);

        /// <summary>Usuario en la habitación, mirando a userYaw, con las manos a 40 cm delante de la cara.</summary>
        private static void Align(float userYaw, float handHeight, bool tracked, out Pose head, out Vector3 hands, float handsYaw = 0f, float span = 0.5f)
        {
            var rig = new Pose(new Vector3(3f, 0f, 1f), Quaternion.Euler(0f, 20f, 0f));
            Quaternion user = Quaternion.Euler(0f, userYaw, 0f);
            var before = new Pose(new Vector3(3.4f, 1.3f, 1.7f), user);
            Vector3 center = new Vector3(before.position.x, handHeight, before.position.z) + user * new Vector3(0f, 0f, 0.4f);
            Vector3 half = user * Quaternion.Euler(0f, handsYaw, 0f) * new Vector3(span * 0.5f, 0f, 0f);

            Pose after = RiderAlignment.RigPose(rig, before, center - half, center + half, tracked, Vehicle, Grips);

            Quaternion turn = after.rotation * Quaternion.Inverse(rig.rotation);
            head = new Pose(after.position + turn * (before.position - rig.position), turn * before.rotation);
            hands = after.position + turn * (center - rig.position);
        }

        [TestCase(0f)]
        [TestCase(90f)]
        [TestCase(180f)]
        [TestCase(-135f)]
        public void Faces_the_road_whatever_way_the_user_was_facing(float userYaw)
        {
            Align(userYaw, 1.08f, true, out Pose head, out Vector3 hands);
            Assert.AreEqual(0f, Vector3.Angle(Vehicle.forward, head.forward), 0.1f);
            Assert.AreEqual(0f, Vector3.Distance(Grips, hands), 0.001f);
            Assert.AreEqual(1.3f, head.position.y - Vehicle.position.y, 0.001f, "de pie no cambia la altura");
        }

        [Test]
        public void Seated_user_is_lifted_until_the_hands_reach_the_grips()
        {
            Align(180f, 0.78f, true, out Pose head, out Vector3 hands);
            Assert.AreEqual(Grips.y, hands.y, 0.001f);
            Assert.AreEqual(1.6f, head.position.y - Vehicle.position.y, 0.001f);
        }

        [Test]
        public void Lift_is_limited()
        {
            Align(0f, 0.1f, true, out Pose head, out _);
            Assert.AreEqual(1.8f, head.position.y - Vehicle.position.y, 0.001f);
        }

        [TestCase(false, 0f, 0.5f, TestName = "Without_tracked_hands_the_look_decides")]
        [TestCase(true, 180f, 0.5f, TestName = "Crossed_hands_do_not_turn_the_user_around")]
        [TestCase(true, 0f, 0.05f, TestName = "Hands_together_are_not_a_handlebar")]
        public void Look_decides(bool tracked, float handsYaw, float span)
        {
            Align(130f, 0.8f, tracked, out Pose head, out _, handsYaw, span);
            Assert.AreEqual(0f, Vector3.Angle(Vehicle.forward, head.forward), 0.1f);
            Vector3 reach = Grips - head.position;
            Assert.AreEqual(0.45f, new Vector2(reach.x, reach.z).magnitude, 0.001f);
            Assert.AreEqual(0.5f, head.position.y - Grips.y, 0.001f, "sentado se sube hasta tener el manubrio a mano");
        }
    }
}
