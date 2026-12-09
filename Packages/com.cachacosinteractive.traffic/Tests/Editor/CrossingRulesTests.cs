using NUnit.Framework;
using CachacosInteractive.Traffic.Pedestrians;

namespace CachacosInteractive.Traffic.Tests
{
    public class CrossingRulesTests
    {
        [Test]
        public void FarSlowCar_IsSafe()
        {
            Assert.IsTrue(CrossingRules.IsGapSafe(50f, 5f, 6f));
        }

        [Test]
        public void NearFastCar_IsUnsafe()
        {
            Assert.IsFalse(CrossingRules.IsGapSafe(20f, 14f, 6f));
        }

        [Test]
        public void StoppedCarFarEnough_IsSafe()
        {
            Assert.IsTrue(CrossingRules.IsGapSafe(3f, 0.05f, 6f));
        }

        [Test]
        public void StoppedCarOnTopOfCrossing_IsUnsafe()
        {
            Assert.IsFalse(CrossingRules.IsGapSafe(1f, 0.05f, 6f));
        }

        [Test]
        public void CarAlreadyPast_IsSafe()
        {
            Assert.IsTrue(CrossingRules.IsGapSafe(-6f, 10f, 6f));
        }

        [Test]
        public void CarStraddlingCrossing_IsUnsafe()
        {
            // Center already past but body still over the crossing.
            Assert.IsFalse(CrossingRules.IsGapSafe(-1f, 0f, 6f, vehicleHalfLength: 2.25f));
        }
    }
}
