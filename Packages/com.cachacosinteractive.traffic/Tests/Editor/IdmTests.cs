using NUnit.Framework;
using CachacosInteractive.Traffic.Vehicles;

namespace CachacosInteractive.Traffic.Tests
{
    public class IdmTests
    {
        const float A = 1.5f, B = 2.5f, S0 = 2f, T = 1.4f;

        [Test]
        public void FreeRoad_FromStandstill_Accelerates()
        {
            Assert.Greater(Idm.Acceleration(0, 14, float.PositiveInfinity, 0, A, B, S0, T), 1.4f);
        }

        [Test]
        public void FreeRoad_AtDesiredSpeed_NearZero()
        {
            Assert.AreEqual(0f, Idm.Acceleration(14, 14, float.PositiveInfinity, 0, A, B, S0, T), 1e-3f);
        }

        [Test]
        public void CloseStoppedLeader_BrakesHard()
        {
            Assert.Less(Idm.Acceleration(10, 14, 5f, 0, A, B, S0, T), -2.5f);
        }

        [Test]
        public void ZeroGap_IsFiniteAndNegative()
        {
            float a = Idm.Acceleration(5, 14, 0f, 0, A, B, S0, T);
            Assert.IsFalse(float.IsNaN(a) || float.IsInfinity(a));
            Assert.Less(a, 0f);
        }

        [Test]
        public void ZeroDesiredSpeed_DoesNotAccelerate()
        {
            Assert.LessOrEqual(Idm.Acceleration(0, 0, float.PositiveInfinity, 0, A, B, S0, T), 0f);
        }

        [Test]
        public void StoppingDistance_Physics()
        {
            Assert.AreEqual(20f, Idm.StoppingDistance(10f, 2.5f), 1e-4f);
        }
    }
}
