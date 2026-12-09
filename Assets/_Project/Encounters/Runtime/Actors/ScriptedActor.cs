using System;
using UnityEngine;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Actor de un evento (auto o peatón): sigue su propia trayectoria, sin IA ni física, así que la pista sale igual
    /// en cada intento. Para el tiempo a colisión se ve como dos círculos, delante y detrás (un peatón: los dos en el
    /// mismo sitio). Si el modelo tiene Animator con «Speed», camina a su ritmo.
    /// </summary>
    public class ScriptedActor : MonoBehaviour
    {
        private static readonly int SpeedId = Animator.StringToHash("Speed");

        [SerializeField] private Vector3[] _path = Array.Empty<Vector3>();
        [SerializeField] private float _speed = 7f;
        [Tooltip("Distancia del centro a cada círculo de contacto: 1.1 un auto, 0 un peatón.")]
        [SerializeField] private float _halfLength = 1.1f;
        [SerializeField] private float _radius = 1f;

        private float[] _cumulative = Array.Empty<float>();
        private float _distance;
        private Animator _animator;
        private bool _animates;

        public bool Moving { get; private set; }
        public float Length => _cumulative.Length > 0 ? _cumulative[_cumulative.Length - 1] : 0f;
        public float PathProgress => Length > 0f ? _distance / Length : 0f;
        public float Speed => _speed;
        public Vector3 Velocity => Moving ? transform.forward * _speed : Vector3.zero;
        public Mover Front => Mover.FromWorld(transform.position + transform.forward * _halfLength, Velocity, _radius);
        public Mover Rear => Mover.FromWorld(transform.position - transform.forward * _halfLength, Velocity, _radius);
        public event Action Finished;

        /// <summary>El modelo se instancia apagado y sin sus scripts: es solo el cuerpo (y su Animator).</summary>
        public void Configure(Vector3[] path, float speed, GameObject model)
        {
            _path = path;
            _speed = speed;
            if (model != null)
                AddBody(model);
            ResetToStart();
        }

        public void Go() => Moving = _path.Length > 1;

        /// <summary>Cambia la velocidad sobre la marcha (para llegar al cruce a la vez que el alumno).</summary>
        public void SetSpeed(float metersPerSecond) => _speed = metersPerSecond;

        public void ResetToStart()
        {
            Moving = false;
            _distance = 0f;
            BuildDistances();
            Place();
            Animate();
        }

        /// <summary>Metros de trayectoria que le faltan para pasar por el punto de ella más cercano a <paramref name="point"/>.</summary>
        public float DistanceTo(Vector3 point) => Mathf.Max(0f, Nearest(point, out _) - _distance);

        /// <summary>El punto de su trayectoria más cercano a <paramref name="point"/>: donde cruza el camino del alumno.</summary>
        public Vector3 NearestPoint(Vector3 point)
        {
            Nearest(point, out Vector3 nearest);
            return nearest;
        }

        /// <summary>Metros desde el inicio de la trayectoria hasta su punto más cercano a <paramref name="point"/>.</summary>
        private float Nearest(Vector3 point, out Vector3 nearest)
        {
            float best = float.MaxValue, at = 0f;
            nearest = _path.Length > 0 ? _path[0] : point;
            for (int i = 1; i < _path.Length; i++)
            {
                Vector3 a = _path[i - 1], b = _path[i];
                Vector3 ab = b - a;
                float t = Mathf.Clamp01(Vector3.Dot(point - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
                Vector3 candidate = a + ab * t;
                float d = Vector3.Distance(candidate, point);
                if (d < best)
                {
                    best = d;
                    at = _cumulative[i - 1] + ab.magnitude * t;
                    nearest = candidate;
                }
            }
            return at;
        }

        private void Update()
        {
            if (!Moving)
                return;
            _distance = Mathf.Min(Length, _distance + _speed * Time.deltaTime);
            Place();
            if (_distance < Length)
            {
                Animate();
                return;
            }
            Moving = false;
            Animate();
            Finished?.Invoke();
        }

        private void Animate()
        {
            if (_animates)
                _animator.SetFloat(SpeedId, Moving ? _speed : 0f);
        }

        private void BuildDistances()
        {
            _cumulative = new float[_path.Length];
            for (int i = 1; i < _path.Length; i++)
                _cumulative[i] = _cumulative[i - 1] + Vector3.Distance(_path[i - 1], _path[i]);
        }

        private void Place()
        {
            if (_path.Length < 2)
                return;
            int i = 1;
            while (i < _path.Length - 1 && _cumulative[i] < _distance)
                i++;
            Vector3 a = _path[i - 1], b = _path[i];
            float segment = _cumulative[i] - _cumulative[i - 1];
            float t = segment > 0f ? (_distance - _cumulative[i - 1]) / segment : 0f;
            transform.SetPositionAndRotation(Vector3.Lerp(a, b, t), Quaternion.LookRotation(b - a, Vector3.up));
        }

        private void AddBody(GameObject model)
        {
            var holder = new GameObject("Body");
            holder.SetActive(false);
            holder.transform.SetParent(transform, false);
            GameObject body = Instantiate(model, holder.transform);
            body.transform.localPosition = Vector3.zero;
            body.transform.localRotation = Quaternion.identity;
            foreach (MonoBehaviour script in body.GetComponentsInChildren<MonoBehaviour>(true))
                DestroyImmediate(script);
            foreach (Rigidbody rigidbody in body.GetComponentsInChildren<Rigidbody>(true))
                rigidbody.isKinematic = true;
            holder.SetActive(true);
            _animator = body.GetComponentInChildren<Animator>();
            _animates = false;
            if (_animator == null || _animator.runtimeAnimatorController == null)
                return;
            foreach (AnimatorControllerParameter parameter in _animator.parameters)
                _animates |= parameter.nameHash == SpeedId && parameter.type == AnimatorControllerParameterType.Float;
        }
    }
}
