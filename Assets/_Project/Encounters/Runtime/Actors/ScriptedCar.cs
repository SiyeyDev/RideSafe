using System;
using UnityEngine;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Auto que sigue su propia trayectoria a velocidad fija, sin IA ni física: siempre hace lo mismo, así que la
    /// pista sale igual en cada intento. Para el tiempo a colisión se ve como dos círculos (delante y detrás).
    /// </summary>
    public class ScriptedCar : MonoBehaviour
    {
        private const float HalfLength = 1.1f;
        private const float Radius = 1f;

        [SerializeField] private Vector3[] _path = Array.Empty<Vector3>();
        [SerializeField] private float _speed = 7f;

        private float[] _cumulative = Array.Empty<float>();
        private float _distance;

        public bool Moving { get; private set; }
        public float Length => _cumulative.Length > 0 ? _cumulative[_cumulative.Length - 1] : 0f;
        public float PathProgress => Length > 0f ? _distance / Length : 0f;
        public float Speed => _speed;
        public Vector3 Velocity => Moving ? transform.forward * _speed : Vector3.zero;
        public Mover Front => Mover.FromWorld(transform.position + transform.forward * HalfLength, Velocity, Radius);
        public Mover Rear => Mover.FromWorld(transform.position - transform.forward * HalfLength, Velocity, Radius);
        public event Action Finished;

        /// <summary>El modelo se instancia apagado y sin sus scripts: es solo la carrocería.</summary>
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
        }

        /// <summary>Metros de trayectoria que le faltan para pasar por el punto de ella más cercano a <paramref name="point"/>.</summary>
        public float DistanceTo(Vector3 point)
        {
            float best = float.MaxValue, at = 0f;
            for (int i = 1; i < _path.Length; i++)
            {
                Vector3 a = _path[i - 1], b = _path[i];
                Vector3 ab = b - a;
                float t = Mathf.Clamp01(Vector3.Dot(point - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
                float d = Vector3.Distance(a + ab * t, point);
                if (d < best)
                {
                    best = d;
                    at = _cumulative[i - 1] + ab.magnitude * t;
                }
            }
            return Mathf.Max(0f, at - _distance);
        }

        private void Update()
        {
            if (!Moving)
                return;
            _distance = Mathf.Min(Length, _distance + _speed * Time.deltaTime);
            Place();
            if (_distance < Length)
                return;
            Moving = false;
            Finished?.Invoke();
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
        }
    }
}
