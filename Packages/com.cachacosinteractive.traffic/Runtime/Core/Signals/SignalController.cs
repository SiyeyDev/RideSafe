using System;
using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>
    /// Runs a <see cref="SignalPlan"/> for one intersection. Lanes (stop lines), crosswalks and signal heads
    /// reference this controller plus a group index. If no plan is assigned a default 4-way plan is used.
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Signal Controller")]
    [DisallowMultipleComponent]
    public class SignalController : MonoBehaviour
    {
        [Tooltip("Plan de fases. Si se deja vacío se usa un plan por defecto de 4 grupos (0,1 vehiculares; 2,3 peatonales).")]
        [SerializeField] SignalPlan plan;

        [Tooltip("Desfase en segundos dentro del ciclo (para 'olas verdes').")]
        [SerializeField] float offset;

        [Tooltip("Si está activo, se suma un desfase aleatorio al iniciar para que no todos los semáforos cambien a la vez.")]
        [SerializeField] bool randomizeOffset = true;

        SignalPlan _runtimePlan;
        float _randomOffset;
        SignalState[] _lastStates = Array.Empty<SignalState>();

        /// <summary>Raised when a group changes state: (group, newState).</summary>
        public event Action<int, SignalState> StateChanged;

        public SignalPlan Plan
        {
            get
            {
                if (plan != null) return plan;
                if (_runtimePlan == null) _runtimePlan = SignalPlan.CreateDefault();
                return _runtimePlan;
            }
            set { plan = value; _lastStates = Array.Empty<SignalState>(); }
        }

        public float Offset { get => offset; set => offset = value; }
        public bool RandomizeOffset { get => randomizeOffset; set => randomizeOffset = value; }

        float CurrentTime => Time.time + offset + _randomOffset;

        void Awake()
        {
            if (randomizeOffset && Application.isPlaying)
                _randomOffset = UnityEngine.Random.Range(0f, Plan.TotalDuration);
        }

        public SignalState GetState(int group) => SignalTimeline.StateAt(Plan, group, CurrentTime);

        public float TimeUntilChange(int group) => SignalTimeline.TimeUntilChange(Plan, group, CurrentTime);

        void Update()
        {
            var p = Plan;
            int groups = p.GroupCount;
            if (_lastStates.Length != groups)
            {
                _lastStates = new SignalState[groups];
                for (int g = 0; g < groups; g++) _lastStates[g] = GetState(g);
                return;
            }
            for (int g = 0; g < groups; g++)
            {
                var s = GetState(g);
                if (s == _lastStates[g]) continue;
                _lastStates[g] = s;
                StateChanged?.Invoke(g, s);
            }
        }

        void OnDestroy()
        {
            if (_runtimePlan != null) Destroy(_runtimePlan);
        }
    }
}
