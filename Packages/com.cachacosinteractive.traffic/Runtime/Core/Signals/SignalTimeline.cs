using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>Pure functions that evaluate a <see cref="SignalPlan"/> at a given time.</summary>
    public static class SignalTimeline
    {
        /// <summary>Phase index and time inside that phase. Phase is -1 for an empty plan.</summary>
        public static void Evaluate(SignalPlan plan, float time, out int phaseIndex, out float timeInPhase)
        {
            phaseIndex = -1;
            timeInPhase = 0f;
            if (plan == null || plan.Phases.Count == 0) return;

            float total = plan.TotalDuration;
            float t = Mathf.Repeat(time, total);
            for (int i = 0; i < plan.Phases.Count; i++)
            {
                float d = Mathf.Max(0.1f, plan.Phases[i].duration);
                if (t < d || i == plan.Phases.Count - 1)
                {
                    phaseIndex = i;
                    timeInPhase = Mathf.Min(t, d);
                    return;
                }
                t -= d;
            }
        }

        public static SignalState StateAt(SignalPlan plan, int group, float time)
        {
            Evaluate(plan, time, out int phase, out _);
            return plan == null ? SignalState.Green : plan.GetState(phase, group);
        }

        /// <summary>Seconds until the given group changes state (infinity if it never changes).</summary>
        public static float TimeUntilChange(SignalPlan plan, int group, float time)
        {
            if (plan == null || plan.Phases.Count == 0) return float.PositiveInfinity;
            Evaluate(plan, time, out int phase, out float inPhase);
            SignalState current = plan.GetState(phase, group);
            float acc = Mathf.Max(0.1f, plan.Phases[phase].duration) - inPhase;
            int n = plan.Phases.Count;
            for (int k = 1; k <= n; k++)
            {
                int idx = (phase + k) % n;
                if (plan.GetState(idx, group) != current) return acc;
                acc += Mathf.Max(0.1f, plan.Phases[idx].duration);
            }
            return float.PositiveInfinity;
        }
    }
}
