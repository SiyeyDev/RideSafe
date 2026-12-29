using System;
using UnityEngine;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Actor de un evento (auto o peatón): sigue su propia trayectoria, sin IA ni física, así que la pista sale igual
    /// en cada intento. Para el tiempo a colisión se ve como dos círculos, delante y detrás (un peatón: los dos en el
    /// mismo sitio). Si el modelo tiene Animator con «Speed», camina a su ritmo.
    /// </summary>
    public class ScriptedActor : MonoBehaviour, IPathMover
    {
        private static readonly int SpeedId = Animator.StringToHash("Speed");

        [SerializeField] private Vector3[] _path = Array.Empty<Vector3>();
        [SerializeField] private float _speed = 7f;
        [Tooltip("Distancia del centro a cada círculo de contacto: 1.1 un auto, 0 un peatón.")]
        [SerializeField] private float _halfLength = 1.1f;
        [SerializeField] private float _radius = 1f;
        [Tooltip("m/s² con que cambia de velocidad: sin tirones al ajustarse al alumno.")]
        [SerializeField] private float _acceleration = 4f;

        private float[] _cumulative = Array.Empty<float>();
        private float _distance;
        private float _targetSpeed;
        private GameObject _body;
        private readonly System.Collections.Generic.List<Animator> _animators = new System.Collections.Generic.List<Animator>();

        public bool Moving { get; private set; }
        public float Length => _cumulative.Length > 0 ? _cumulative[_cumulative.Length - 1] : 0f;
        public float PathProgress => Length > 0f ? _distance / Length : 0f;
        public float Speed => _speed;
        public Vector3 Velocity => Moving ? transform.forward * _speed : Vector3.zero;
        public Mover Front => Mover.FromWorld(transform.position + transform.forward * _halfLength, Velocity, _radius);
        public Mover Rear => Mover.FromWorld(transform.position - transform.forward * _halfLength, Velocity, _radius);
        public float HalfLength => _halfLength;
        public float Radius => _radius;
        public event Action Finished;

        /// <summary>El modelo se instancia apagado y sin sus scripts: es solo el cuerpo (y su Animator).</summary>
        /// <param name="companion">Otro cuerpo que va con él, a <paramref name="companionOffset"/> y escala <paramref name="companionScale"/>
        /// (P3: el menor junto al adulto, GDD §7.2).</param>
        public void Configure(Vector3[] path, float speed, GameObject model, GameObject companion = null,
            Vector3 companionOffset = default, float companionScale = 1f)
        {
            _path = path;
            _speed = _targetSpeed = speed;
            if (model != null)
                AddBody(model, Vector3.zero, 1f);
            if (companion != null)
                AddBody(companion, companionOffset, companionScale);
            ResetToStart();
        }

        public void Go() => Moving = _path.Length > 1;

        /// <summary>Cambia la velocidad sobre la marcha (para llegar al cruce a la vez que el alumno).</summary>
        public void SetSpeed(float metersPerSecond) => _targetSpeed = metersPerSecond;

        /// <summary>Velocidad de inmediato, sin rampa (al reiniciar).</summary>
        public void SetSpeedNow(float metersPerSecond) => _speed = _targetSpeed = metersPerSecond;

        /// <summary>Dónde estará su punto a <paramref name="along"/> m dentro de <paramref name="seconds"/> s si sigue igual.</summary>
        public Vector2 PositionAfter(float seconds, float along)
        {
            Vector3 p = PointAt(_distance + (Moving ? _speed * seconds : 0f) + along);
            return new Vector2(p.x, p.z);
        }

        public void ResetToStart()
        {
            Moving = false;
            _distance = 0f;
            BuildDistances();
            if (_body != null)
                _body.SetActive(true);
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
            _speed = Mathf.MoveTowards(_speed, _targetSpeed, _acceleration * Time.deltaTime);
            _distance = Mathf.Min(Length, _distance + _speed * Time.deltaTime);
            Place();
            if (_distance < Length)
            {
                Animate();
                return;
            }
            Moving = false;
            Animate();
            if (_body != null)
                _body.SetActive(false); // terminó su recorrido: no se queda plantado en el carril
            Finished?.Invoke();
        }

        private void Animate()
        {
            foreach (Animator animator in _animators)
                animator.SetFloat(SpeedId, Moving ? _speed : 0f);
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
            int i = Segment(_distance);
            Vector3 heading = _path[i] - _path[i - 1];
            transform.position = PointAt(_distance);
            if (heading.sqrMagnitude > 1e-6f) // un tramo de longitud cero no tiene dirección
                transform.rotation = Quaternion.LookRotation(heading, Vector3.up);
        }

        /// <summary>Punto de la trayectoria a <paramref name="distance"/> m del inicio (fuera de ella, en sus extremos).</summary>
        private Vector3 PointAt(float distance)
        {
            if (_path.Length == 0)
                return transform.position;
            if (_path.Length == 1)
                return _path[0];
            distance = Mathf.Clamp(distance, 0f, Length);
            int i = Segment(distance);
            float segment = _cumulative[i] - _cumulative[i - 1];
            float t = segment > 0f ? (distance - _cumulative[i - 1]) / segment : 0f;
            return Vector3.Lerp(_path[i - 1], _path[i], t);
        }

        private int Segment(float distance)
        {
            int i = 1;
            while (i < _path.Length - 1 && _cumulative[i] < distance)
                i++;
            return i;
        }

        /// <summary>Todos los cuerpos van en un solo «Body», que se apaga al terminar el recorrido.</summary>
        private void AddBody(GameObject model, Vector3 offset, float scale)
        {
            GameObject holder = _body != null ? _body : new GameObject("Body");
            holder.SetActive(false);
            holder.transform.SetParent(transform, false);
            GameObject body = Instantiate(model, holder.transform);
            body.transform.localPosition = offset;
            body.transform.localRotation = Quaternion.identity;
            body.transform.localScale = Vector3.one * scale;
            // Inmediato: con Destroy, al activar el cuerpo en este mismo cuadro ya correrían su Awake. Del último al primero:
            // el que depende de otro (RequireComponent) va detrás y hay que quitarlo antes; si no, Unity se niega a quitar
            // el Pedestrian del tráfico (lo pide PedestrianAnimatorBridge), que se queda vivo y planta el cuerpo en el
            // origen del mundo (18-12: el adulto y el menor de P3 en la avenida del barrio).
            MonoBehaviour[] scripts = body.GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = scripts.Length - 1; i >= 0; i--)
                DestroyImmediate(scripts[i]);
            foreach (Rigidbody rigidbody in body.GetComponentsInChildren<Rigidbody>(true))
                rigidbody.isKinematic = true;
            holder.SetActive(true);
            _body = holder;
            var animator = body.GetComponentInChildren<Animator>();
            if (animator == null || animator.runtimeAnimatorController == null)
                return;
            foreach (AnimatorControllerParameter parameter in animator.parameters)
                if (parameter.nameHash == SpeedId && parameter.type == AnimatorControllerParameterType.Float)
                    _animators.Add(animator);
        }
    }
}
