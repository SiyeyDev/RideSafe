using NUnit.Framework;
using UnityEngine;

namespace CachacosInteractive.Traffic.Tests
{
    public class SignalTimelineTests
    {
        [Test]
        public void Evaluate_WrapsAround()
        {
            var p = SignalPlan.CreateDefault();
            SignalTimeline.Evaluate(p, p.TotalDuration + 1f, out int ph, out float t);
            Assert.AreEqual(0, ph);
            Assert.AreEqual(1f, t, 1e-4f);
        }

        [Test]
        public void Evaluate_SecondPhase_IsYellowForGroup0()
        {
            var p = SignalPlan.CreateDefault();
            SignalTimeline.Evaluate(p, 13f, out int ph, out _);
            Assert.AreEqual(1, ph);
            Assert.AreEqual(SignalState.Yellow, p.GetState(ph, 0));
            Assert.AreEqual(SignalState.PedFlashing, p.GetState(ph, 2));
        }

        [Test]
        public void TimeUntilChange_Group0AtStart()
        {
            var p = SignalPlan.CreateDefault();
            Assert.AreEqual(12f, SignalTimeline.TimeUntilChange(p, 0, 0f), 1e-4f);
        }

        [Test]
        public void NegativeTime_WrapsPositive()
        {
            var p = SignalPlan.CreateDefault();
            SignalTimeline.Evaluate(p, -1f, out int ph, out float t);
            Assert.AreEqual(p.Phases.Count - 1, ph);
            Assert.AreEqual(1f, t, 1e-4f);
        }

        [Test]
        public void EmptyPlan_ReturnsGreenAndNoThrow()
        {
            var p = ScriptableObject.CreateInstance<SignalPlan>();
            SignalTimeline.Evaluate(p, 5f, out int ph, out _);
            Assert.AreEqual(-1, ph);
            Assert.AreEqual(SignalState.Green, p.GetState(ph, 0));
            Object.DestroyImmediate(p);
        }

        [Test]
        public void GroupOutOfRange_ReturnsRedForSafety()
        {
            var p = SignalPlan.CreateDefault();
            Assert.AreEqual(SignalState.Red, p.GetState(0, 99));
        }
    }
}
