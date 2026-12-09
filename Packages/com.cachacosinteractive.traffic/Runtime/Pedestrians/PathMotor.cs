using UnityEngine;

namespace CachacosInteractive.Traffic.Pedestrians
{
    /// <summary>
    /// Default pedestrian motor: moves the (kinematic) rigidbody straight toward the target given by the route.
    /// Optionally snaps to the ground with a downward raycast.
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Pedestrian Path Motor")]
    public class PathMotor : MonoBehaviour, IPedestrianMotor
    {
        [Tooltip("Velocidad de giro (grados/s).")]
        [Range(90f, 1080f)] public float turnSpeed = 360f;

        [Tooltip("Ajustar la altura al suelo con un raycast (útil si los tramos no siguen el terreno).")]
        public bool snapToGround;

        [Tooltip("Capas consideradas suelo para el ajuste de altura.")]
        public LayerMask groundMask = ~0;

        Rigidbody _rb;
        Vector3 _velocity;
        readonly RaycastHit[] _hits = new RaycastHit[4];

        public Vector3 Velocity => _velocity;

        public void Initialize(Pedestrian owner) => _rb = GetComponent<Rigidbody>();

        public void MoveTowards(Vector3 target, float speed, float deltaTime)
        {
            Vector3 pos = CurrentPosition;
            Vector3 next = Vector3.MoveTowards(pos, target, speed * deltaTime);
            if (snapToGround) next.y = GroundHeight(next, next.y);
            _velocity = deltaTime > 0f ? (next - pos) / deltaTime : Vector3.zero;

            Vector3 flat = target - pos;
            flat.y = 0f;
            Quaternion rot = CurrentRotation;
            if (flat.sqrMagnitude > 1e-4f)
                rot = Quaternion.RotateTowards(rot, Quaternion.LookRotation(flat, Vector3.up), turnSpeed * deltaTime);
            Apply(next, rot);
        }

        public void Halt() => _velocity = Vector3.zero;

        public void Face(Vector3 direction, float deltaTime)
        {
            _velocity = Vector3.zero;
            direction.y = 0f;
            if (direction.sqrMagnitude < 1e-4f) return;
            var rot = Quaternion.RotateTowards(CurrentRotation, Quaternion.LookRotation(direction, Vector3.up), turnSpeed * deltaTime);
            Apply(CurrentPosition, rot);
        }

        public void Warp(Vector3 position, Quaternion rotation)
        {
            if (snapToGround) position.y = GroundHeight(position, position.y);
            transform.SetPositionAndRotation(position, rotation);
            if (_rb != null) { _rb.position = position; _rb.rotation = rotation; }
            _velocity = Vector3.zero;
        }

        public void Disable()
        {
            _velocity = Vector3.zero;
            enabled = false;
        }

        Vector3 CurrentPosition => _rb != null ? _rb.position : transform.position;
        Quaternion CurrentRotation => _rb != null ? _rb.rotation : transform.rotation;

        void Apply(Vector3 pos, Quaternion rot)
        {
            if (_rb != null && _rb.isKinematic)
            {
                _rb.MovePosition(pos);
                _rb.MoveRotation(rot);
            }
            else transform.SetPositionAndRotation(pos, rot);
        }

        float GroundHeight(Vector3 p, float fallback)
        {
            int n = Physics.RaycastNonAlloc(p + Vector3.up * 1.5f, Vector3.down, _hits, 4f, groundMask, QueryTriggerInteraction.Ignore);
            float best = float.NegativeInfinity;
            for (int i = 0; i < n; i++)
            {
                if (_hits[i].collider.transform.IsChildOf(transform)) continue;
                if (_hits[i].point.y > best) best = _hits[i].point.y;
            }
            return float.IsNegativeInfinity(best) ? fallback : best;
        }
    }
}
