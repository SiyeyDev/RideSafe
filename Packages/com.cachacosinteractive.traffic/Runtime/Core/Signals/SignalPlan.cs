using System;
using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>One step of a signal cycle: how long it lasts and the state of every group.</summary>
    [Serializable]
    public class SignalPhase
    {
        [Tooltip("Duración de la fase en segundos.")]
        [Min(0.1f)] public float duration = 10f;

        [Tooltip("Estado de cada grupo durante esta fase. Índice = número de grupo.")]
        public SignalState[] states = Array.Empty<SignalState>();
    }

    /// <summary>
    /// Signal timing plan: a cycle of phases. Groups are integers (e.g. 0 = North/South vehicles,
    /// 1 = East/West vehicles, 2 and 3 = pedestrian groups). Create via Assets/Create/Cachacos Traffic/Signal Plan.
    /// </summary>
    [CreateAssetMenu(fileName = "SignalPlan", menuName = "Cachacos Traffic/Signal Plan", order = 10)]
    public class SignalPlan : ScriptableObject
    {
        [Tooltip("Fases del ciclo, en orden. El ciclo se repite.")]
        [SerializeField] List<SignalPhase> phases = new List<SignalPhase>();

        public IReadOnlyList<SignalPhase> Phases => phases;

        public float TotalDuration
        {
            get
            {
                float total = 0f;
                for (int i = 0; i < phases.Count; i++) total += Mathf.Max(0.1f, phases[i].duration);
                return total;
            }
        }

        public int GroupCount
        {
            get
            {
                int max = 0;
                for (int i = 0; i < phases.Count; i++) max = Mathf.Max(max, phases[i].states?.Length ?? 0);
                return max;
            }
        }

        /// <summary>
        /// State of a group in a phase. An empty plan (phase -1) returns Green so unconfigured signals never block traffic.
        /// A group missing from a phase returns Red (fail-safe).
        /// </summary>
        public SignalState GetState(int phaseIndex, int group)
        {
            if (phaseIndex < 0 || phaseIndex >= phases.Count) return SignalState.Green;
            var states = phases[phaseIndex].states;
            if (states == null || group < 0 || group >= states.Length) return SignalState.Red;
            return states[group];
        }

        public void SetPhases(IEnumerable<SignalPhase> newPhases)
        {
            phases = new List<SignalPhase>(newPhases);
        }

        /// <summary>
        /// Standard 4-way plan: group 0 and 1 are vehicle groups (crossing directions),
        /// group 2 pedestrians parallel to group 0, group 3 pedestrians parallel to group 1.
        /// </summary>
        public static SignalPlan CreateDefault(float green = 12f, float yellow = 3f, float allRed = 2f)
        {
            var plan = CreateInstance<SignalPlan>();
            plan.name = "DefaultSignalPlan";
            const SignalState R = SignalState.Red, Y = SignalState.Yellow, G = SignalState.Green;
            const SignalState W = SignalState.PedWalk, F = SignalState.PedFlashing, D = SignalState.PedDontWalk;
            plan.phases = new List<SignalPhase>
            {
                new SignalPhase { duration = green,  states = new[] { G, R, W, D } },
                new SignalPhase { duration = yellow, states = new[] { Y, R, F, D } },
                new SignalPhase { duration = allRed, states = new[] { R, R, D, D } },
                new SignalPhase { duration = green,  states = new[] { R, G, D, W } },
                new SignalPhase { duration = yellow, states = new[] { R, Y, D, F } },
                new SignalPhase { duration = allRed, states = new[] { R, R, D, D } },
            };
            return plan;
        }

        /// <summary>Plan with a single phase holding the given states forever (useful for tests and fixed signals).</summary>
        public static SignalPlan CreateFixed(params SignalState[] states)
        {
            var plan = CreateInstance<SignalPlan>();
            plan.name = "FixedSignalPlan";
            plan.phases = new List<SignalPhase> { new SignalPhase { duration = 3600f, states = states } };
            return plan;
        }
    }
}
