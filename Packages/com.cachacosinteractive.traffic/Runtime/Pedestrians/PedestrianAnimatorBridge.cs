using UnityEngine;

namespace CachacosInteractive.Traffic.Pedestrians
{
    /// <summary>
    /// Drives an Animator from the pedestrian: a float parameter with the walking speed (m/s) and a trigger on fall.
    /// Parameters that do not exist in the controller are ignored, so it is safe with any Animator.
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Pedestrian Animator Bridge")]
    [RequireComponent(typeof(Pedestrian))]
    public class PedestrianAnimatorBridge : MonoBehaviour
    {
        [Tooltip("Animator del modelo. Vacío = el primero en los hijos.")]
        public Animator animator;

        [Tooltip("Parámetro float que recibe la velocidad en m/s.")]
        public string speedParameter = "Speed";

        [Tooltip("Parámetro trigger que se activa al ser atropellado (opcional).")]
        public string fallTrigger = "Fall";

        [Tooltip("Suavizado del parámetro de velocidad.")]
        [Range(0f, 0.5f)] public float dampTime = 0.1f;

        Pedestrian _ped;
        int _speedHash, _fallHash;
        bool _hasSpeed, _hasFall;

        public bool HasFallTrigger
        {
            get { Resolve(); return _hasFall; }
        }

        void Awake()
        {
            _ped = GetComponent<Pedestrian>();
            Resolve();
        }

        void Resolve()
        {
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (animator == null || animator.runtimeAnimatorController == null) return;
            _speedHash = Animator.StringToHash(speedParameter);
            _fallHash = Animator.StringToHash(fallTrigger);
            _hasSpeed = _hasFall = false;
            foreach (var p in animator.parameters)
            {
                if (p.nameHash == _speedHash && p.type == AnimatorControllerParameterType.Float) _hasSpeed = true;
                if (p.nameHash == _fallHash && p.type == AnimatorControllerParameterType.Trigger) _hasFall = true;
            }
        }

        void Update()
        {
            if (_hasSpeed && animator != null && animator.isActiveAndEnabled)
                animator.SetFloat(_speedHash, _ped.Speed, dampTime, Time.deltaTime);
        }

        public void TriggerFall()
        {
            if (_hasFall && animator != null) animator.SetTrigger(_fallHash);
        }
    }
}
