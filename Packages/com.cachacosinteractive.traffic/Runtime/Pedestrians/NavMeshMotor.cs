using UnityEngine;
using UnityEngine.AI;

namespace CachacosInteractive.Traffic.Pedestrians
{
    /// <summary>
    /// Optional pedestrian motor using a NavMeshAgent. The route (which sidewalk, when to cross) still comes from the
    /// walk-path graph; the agent handles the actual movement and local avoidance. Requires a baked NavMesh covering the
    /// sidewalks and crosswalks (bake with the AI Navigation package's NavMeshSurface). If the agent is not on a NavMesh
    /// the motor falls back to direct movement so the pedestrian never freezes.
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Pedestrian NavMesh Motor")]
    [RequireComponent(typeof(NavMeshAgent))]
    public class NavMeshMotor : MonoBehaviour, IPedestrianMotor
    {
        [Tooltip("Segundos mínimos entre recálculos de destino.")]
        [Range(0.05f, 2f)] public float repathInterval = 0.25f;

        NavMeshAgent _agent;
        float _lastRepath = -999f;
        Vector3 _lastTarget;
        bool _warned;
        Vector3 _fallbackVelocity;

        public Vector3 Velocity => _agent != null && _agent.enabled && _agent.isOnNavMesh ? _agent.velocity : _fallbackVelocity;

        public void Initialize(Pedestrian owner)
        {
            _agent = GetComponent<NavMeshAgent>();
            _agent.autoBraking = false;
            _agent.stoppingDistance = 0.1f;
        }

        public void MoveTowards(Vector3 target, float speed, float deltaTime)
        {
            if (_agent == null || !_agent.enabled || !_agent.isOnNavMesh)
            {
                if (!_warned)
                {
                    _warned = true;
                    Debug.LogWarning($"[Cachacos Traffic] '{name}' uses NavMeshMotor but is not on a NavMesh. Moving directly instead.", this);
                }
                Vector3 next = Vector3.MoveTowards(transform.position, target, speed * deltaTime);
                _fallbackVelocity = deltaTime > 0f ? (next - transform.position) / deltaTime : Vector3.zero;
                Vector3 flat = target - transform.position; flat.y = 0f;
                transform.position = next;
                if (flat.sqrMagnitude > 1e-4f) transform.rotation = Quaternion.LookRotation(flat, Vector3.up);
                return;
            }
            _agent.speed = speed;
            _agent.isStopped = false;
            if (Time.time - _lastRepath >= repathInterval || (target - _lastTarget).sqrMagnitude > 1f)
            {
                _lastRepath = Time.time;
                _lastTarget = target;
                _agent.SetDestination(target);
            }
        }

        public void Halt()
        {
            _fallbackVelocity = Vector3.zero;
            if (_agent != null && _agent.enabled && _agent.isOnNavMesh) _agent.isStopped = true;
        }

        public void Face(Vector3 direction, float deltaTime)
        {
            Halt();
            direction.y = 0f;
            if (direction.sqrMagnitude < 1e-4f) return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), 360f * deltaTime);
        }

        public void Warp(Vector3 position, Quaternion rotation)
        {
            if (_agent != null && _agent.enabled && _agent.Warp(position)) transform.rotation = rotation;
            else transform.SetPositionAndRotation(position, rotation);
        }

        public void Disable()
        {
            Halt();
            if (_agent != null) _agent.enabled = false;
            enabled = false;
        }
    }
}
