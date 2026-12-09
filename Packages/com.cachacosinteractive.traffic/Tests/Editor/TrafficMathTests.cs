using NUnit.Framework;
using UnityEngine;

namespace CachacosInteractive.Traffic.Tests
{
    public class TrafficMathTests
    {
        static readonly Vector3 A = new Vector3(-2, 0, 0);
        static readonly Vector3 B = new Vector3(2, 0, 0);

        [Test]
        public void StopLine_Forward_Crossing()
        {
            Assert.IsTrue(TrafficMath.CrossesStopLine(new Vector3(0, 0, -1), new Vector3(0, 0, 1), A, B, Vector3.forward));
        }

        [Test]
        public void StopLine_ReverseDirection_NotCrossing()
        {
            Assert.IsFalse(TrafficMath.CrossesStopLine(new Vector3(0, 0, 1), new Vector3(0, 0, -1), A, B, Vector3.forward));
        }

        [Test]
        public void StopLine_OutsideWidth_NotCrossing()
        {
            Assert.IsFalse(TrafficMath.CrossesStopLine(new Vector3(5, 0, -1), new Vector3(5, 0, 1), A, B, Vector3.forward));
        }

        [Test]
        public void StopLine_NotReached_NotCrossing()
        {
            Assert.IsFalse(TrafficMath.CrossesStopLine(new Vector3(0, 0, -3), new Vector3(0, 0, -1), A, B, Vector3.forward));
        }

        [Test]
        public void StopLine_Stationary_NotCrossing()
        {
            Assert.IsFalse(TrafficMath.CrossesStopLine(Vector3.zero, Vector3.zero, A, B, Vector3.forward));
        }

        [Test]
        public void StopLine_StepLandingExactlyOnLine_CountsOnce()
        {
            bool first = TrafficMath.CrossesStopLine(new Vector3(0, 0, -0.25f), new Vector3(0, 0, 0f), A, B, Vector3.forward);
            bool second = TrafficMath.CrossesStopLine(new Vector3(0, 0, 0f), new Vector3(0, 0, 0.25f), A, B, Vector3.forward);
            Assert.AreEqual(1, (first ? 1 : 0) + (second ? 1 : 0));
        }

        [Test]
        public void Bezier_Endpoints()
        {
            var p0 = Vector3.zero;
            var p3 = new Vector3(10, 0, 10);
            Assert.AreEqual(p0, TrafficMath.Bezier(p0, new Vector3(0, 0, 5), new Vector3(5, 0, 10), p3, 0f));
            Assert.AreEqual(p3, TrafficMath.Bezier(p0, new Vector3(0, 0, 5), new Vector3(5, 0, 10), p3, 1f));
        }
    }
}
