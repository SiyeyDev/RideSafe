using System;
using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic.Pedestrians
{
    public enum PedestrianState
    {
        Walking,
        Idle,
        WaitingToCross,
        Crossing,
        Fallen
    }

    /// <summary>
    /// AI pedestrian: walks along <see cref="WalkPath"/>s, picks a random connection at each end, waits at crosswalks
    /// until it is allowed/safe, crosses without stopping, and falls when hit by a moving physics body.
    /// Requirements: kinematic Rigidbody + Collider (added automatically), pivot at the feet, +Z forward.
    /// Movement is delegated to an <see cref="IPedestrianMotor"/> on the same object (PathMotor is added if none).
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Pedestrian")]
    [RequireComponent(typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public class Pedestrian : MonoBehaviour
    {
        const float CarrotDistance = 1.5f;
        const float EndThreshold = 0.4f;

        [Tooltip("Estilo de caminata. Vacío = perfil por defecto.")]
        [SerializeField] PedestrianProfile profile;

        [Tooltip("Tramo inicial si el peatón se coloca a mano (sin spawner).")]
        public WalkPath startPath;

        /// <summary>Raised when the pedestrian wants to be removed (spawners pool or destroy it).</summary>
        public event Action<Pedestrian> DespawnRequested;

        /// <summary>Raised when the pedestrian falls (for custom animation/sound).</summary>
        public event Action<Pedestrian> Fell;

        public PedestrianProfile Profile
        {
            get
            {
                if (profile != null) return profile;
                if (s_DefaultProfile == null) s_DefaultProfile = PedestrianProfile.CreateDefault();
                return s_DefaultProfile;
            }
            set => profile = value;
        }

        static PedestrianProfile s_DefaultProfile;
        static readonly List<Pedestrian> s_All = new List<Pedestrian>();
        public static IReadOnlyList<Pedestrian> All => s_All;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => s_All.Clear();

        public PedestrianState State { get; private set; } = PedestrianState.Walking;
        public WalkPath CurrentPath => _path;
        public Vector3 Velocity => _motor != null ? _motor.Velocity : Vector3.zero;
        public float Speed => Velocity.magnitude;
        /// <summary>True when the pedestrian used ragdoll or physics to fall (cannot be pooled).</summary>
        public bool UsedPhysicsFall { get; private set; }

        Rigidbody _rb;
        IPedestrianMotor _motor;
        WalkPath _path;
        bool _forward = true;
        float _progress;
        float _lateral;
        float _walkSpeed;
        float _idleUntil;
        float _fallTime;
        WalkPath _pendingPath;
        bool _pendingForward;
        Crosswalk _activeCrosswalk;
        Crosswalk _resumeCrosswalk;
        float _crossingStart;
        readonly List<WalkPath> _choices = new List<WalkPath>(4);

        public IPedestrianMotor Motor
        {
            get
            {
                if (_motor != null) return _motor;
                _motor = GetComponent<IPedestrianMotor>();
                if (_motor == null) _motor = gameObject.AddComponent<PathMotor>();
                _motor.Initialize(this);
                return _motor;
            }
        }

        void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.isKinematic = true;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            if (GetComponentInChildren<Collider>() == null)
            {
                var cap = gameObject.AddComponent<CapsuleCollider>();
                cap.height = 1.8f;
                cap.radius = 0.3f;
                cap.center = new Vector3(0f, 0.9f, 0f);
            }
            _ = Motor;
        }

        void OnEnable()
        {
            if (!s_All.Contains(this)) s_All.Add(this);
            // Resume after the host disabled/enabled the pedestrian.
            if (_path != null && State != PedestrianState.Fallen) _path.AddOccupant(this);
            if (State == PedestrianState.Crossing && _resumeCrosswalk != null)
            {
                _activeCrosswalk = _resumeCrosswalk;
                _activeCrosswalk.BeginCrossing(this);
            }
            _resumeCrosswalk = null;
        }

        void OnDisable()
        {
            s_All.Remove(this);
            _resumeCrosswalk = _activeCrosswalk;
            LeaveCrosswalk();
            if (_path != null) _path.RemoveOccupant(this);
        }

        void Start()
        {
            if (_path == null && startPath != null)
            {
                float d = startPath.Path.ClosestDistance(transform.position, out _);
                Place(startPath, d, UnityEngine.Random.value > 0.5f);
            }
        }

        /// <summary>Puts the pedestrian on a path at a distance (measured from the path start) walking forward or backward.</summary>
        public void Place(WalkPath path, float distanceFromStart, bool forward)
        {
            if (path == null) return;
            var p = Profile;
            _walkSpeed = UnityEngine.Random.Range(p.walkSpeedMin, Mathf.Max(p.walkSpeedMin, p.walkSpeedMax));
            _lateral = UnityEngine.Random.Range(-1f, 1f) * p.lateralSpread * path.width * 0.5f;
            State = PedestrianState.Walking;
            SetPath(path, forward, forward ? distanceFromStart : path.Length - distanceFromStart);
            Vector3 pos = PointAt(_progress, out var dir);
            Motor.Warp(pos, Quaternion.LookRotation(dir, Vector3.up));
        }

        public void ResetForReuse()
        {
            LeaveCrosswalk();
            if (_path != null) _path.RemoveOccupant(this);
            _path = null;
            _pendingPath = null;
            _resumeCrosswalk = null;
            State = PedestrianState.Walking;
            _rb.isKinematic = true;
            if (_motor is Behaviour b) b.enabled = true;
        }

        public void RequestDespawn()
        {
            LeaveCrosswalk();
            if (_path != null) _path.RemoveOccupant(this);
            _path = null;
            if (DespawnRequested != null) DespawnRequested.Invoke(this);
            else Destroy(gameObject);
        }

        void SetPath(WalkPath path, bool forward, float progress)
        {
            if (_path != null) _path.RemoveOccupant(this);
            _path = path;
            _forward = forward;
            _progress = Mathf.Clamp(progress, 0f, path.Length);
            _path.AddOccupant(this);
        }

        /// <summary>World point at a progress along the current path (in walking direction), including lateral offset.</summary>
        Vector3 PointAt(float progress, out Vector3 dir)
        {
            float d = _forward ? progress : _path.Length - progress;
            _path.Path.Sample(d, out var pos, out var tan);
            if (!_forward) tan = -tan;
            dir = tan;
            Vector3 right = Vector3.Cross(Vector3.up, tan).normalized;
            return pos + right * _lateral;
        }

        float ProgressOf(Vector3 world)
        {
            float d = _path.Path.ClosestDistance(world, out _);
            return _forward ? d : _path.Length - d;
        }

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            switch (State)
            {
                case PedestrianState.Fallen:
                    if (Time.time - _fallTime > Profile.despawnAfterFall && !TrafficObserver.AnyCanSee(transform.position, 1f))
                        RequestDespawn();
                    return;
                case PedestrianState.Idle:
                    Motor.Halt();
                    if (Time.time >= _idleUntil) State = PedestrianState.Walking;
                    return;
                case PedestrianState.WaitingToCross:
                    TickWaiting(dt);
                    return;
            }
            if (_path == null) return;
            TickWalking(dt);
        }

        void TickWaiting(float dt)
        {
            var cw = _pendingPath != null ? _pendingPath.Crosswalk : null;
            if (cw == null) { State = PedestrianState.Walking; return; }

            Vector3 facing = (_pendingForward ? _pendingPath.Path.End : _pendingPath.Path.Start) - transform.position;
            Motor.Face(facing, dt);
            if (!cw.CanStartCrossing(Profile.safeCrossingTime, out _)) return;

            SetPath(_pendingPath, _pendingForward, 0f);
            _pendingPath = null;
            _activeCrosswalk = cw;
            cw.BeginCrossing(this);
            State = PedestrianState.Crossing;
            _crossingStart = Time.time;
        }

        void TickWalking(float dt)
        {
            var p = Profile;
            float speed = _walkSpeed;
            if (State == PedestrianState.Crossing && _activeCrosswalk != null && _activeCrosswalk.IsFlashing)
                speed *= p.hurryMultiplier;

            // Keep personal space with the pedestrian ahead on the same path and direction.
            if (State != PedestrianState.Crossing)
            {
                var occ = _path.Occupants;
                for (int i = 0; i < occ.Count; i++)
                {
                    var o = occ[i];
                    if (o == null || o == this || o._forward != _forward || o.State == PedestrianState.Fallen) continue;
                    float ahead = o._progress - _progress;
                    if (ahead > 0f && ahead < p.personalSpace && Mathf.Abs(o._lateral - _lateral) < 0.6f)
                    {
                        speed = Mathf.Min(speed, o.Speed * 0.9f);
                        break;
                    }
                }
            }

            // Watchdog: a pedestrian that cannot progress (blocked motor/NavMesh) must not block the crossing forever.
            if (State == PedestrianState.Crossing &&
                Time.time - _crossingStart > _path.Length / Mathf.Max(0.3f, _walkSpeed) * 2f + 5f)
            {
                Vector3 end = PointAt(_path.Length, out var endDir);
                Motor.Warp(end, Quaternion.LookRotation(endDir, Vector3.up));
                _progress = _path.Length;
                OnReachedEnd();
                return;
            }

            _progress = Mathf.Max(_progress, ProgressOf(transform.position));
            if (_progress >= _path.Length - EndThreshold)
            {
                OnReachedEnd();
                return;
            }

            Vector3 target = PointAt(Mathf.Min(_progress + CarrotDistance, _path.Length), out _);
            Motor.MoveTowards(target, speed, dt);
        }

        void OnReachedEnd()
        {
            bool wasCrossing = State == PedestrianState.Crossing;
            if (wasCrossing) LeaveCrosswalk();
            State = PedestrianState.Walking;

            bool atEnd = _forward;
            _path.GetConnectionsAt(atEnd, _choices);
            Vector3 here = atEnd ? _path.Path.End : _path.Path.Start;

            // Do not immediately walk back across the crosswalk we just used.
            if (_choices.Count > 1) _choices.Remove(_path);

            if (_choices.Count == 0)
            {
                // Dead end: turn around.
                SetPath(_path, !_forward, 0f);
                return;
            }

            if (wasCrossing && _choices.Count > 1)
                for (int i = _choices.Count - 1; i >= 0 && _choices.Count > 1; i--)
                    if (_choices[i].IsCrosswalk) _choices.RemoveAt(i);

            var next = _choices[UnityEngine.Random.Range(0, _choices.Count)];
            bool forward = next.StartIsCloser(here);

            if (next.IsCrosswalk)
            {
                _pendingPath = next;
                _pendingForward = forward;
                State = PedestrianState.WaitingToCross;
                Motor.Halt();
                return;
            }

            SetPath(next, forward, 0f);
            var prof = Profile;
            if (UnityEngine.Random.value < prof.idleChance)
            {
                State = PedestrianState.Idle;
                _idleUntil = Time.time + UnityEngine.Random.Range(prof.idleMin, Mathf.Max(prof.idleMin, prof.idleMax));
            }
        }

        void LeaveCrosswalk()
        {
            if (_activeCrosswalk != null) _activeCrosswalk.EndCrossing(this);
            _activeCrosswalk = null;
        }

        // ------------------------------------------------------------------ Hit / fall

        void OnCollisionEnter(Collision collision)
        {
            if (State == PedestrianState.Fallen) return;
            var other = collision.rigidbody;
            if (other == null || other.isKinematic) return;
            float rel = collision.relativeVelocity.magnitude * TrafficMath.MsToKmh;
            if (rel < Profile.hitSpeedKmh) return;
            Fall(collision.gameObject, rel, collision.relativeVelocity);
        }

        /// <summary>Knocks the pedestrian down. Uses a ragdoll if the model has child rigidbodies, otherwise the
        /// PedestrianAnimatorBridge fall trigger, otherwise a physical topple of the whole body.</summary>
        public void Fall(GameObject other = null, float relativeSpeedKmh = 0f, Vector3 impactVelocity = default)
        {
            if (State == PedestrianState.Fallen) return;
            LeaveCrosswalk();
            if (_path != null) _path.RemoveOccupant(this);
            State = PedestrianState.Fallen;
            _fallTime = Time.time;
            Motor.Disable();

            var bodies = GetComponentsInChildren<Rigidbody>(true);
            bool ragdoll = false;
            foreach (var b in bodies)
            {
                if (b == _rb) continue;
                ragdoll = true;
                b.isKinematic = false;
                b.AddForce(impactVelocity * 0.5f, ForceMode.VelocityChange);
            }

            var bridge = GetComponent<PedestrianAnimatorBridge>();
            if (ragdoll)
            {
                UsedPhysicsFall = true;
                var anim = GetComponentInChildren<Animator>();
                if (anim != null) anim.enabled = false;
            }
            else if (bridge != null && bridge.HasFallTrigger)
            {
                bridge.TriggerFall();
            }
            else
            {
                UsedPhysicsFall = true;
                _rb.isKinematic = false;
                _rb.AddForce(impactVelocity * 0.4f + Vector3.up * 1.5f, ForceMode.VelocityChange);
                _rb.AddTorque(Vector3.Cross(Vector3.up, impactVelocity.sqrMagnitude > 0.01f ? impactVelocity.normalized : transform.forward) * 4f,
                    ForceMode.VelocityChange);
            }

            Fell?.Invoke(this);
            TrafficEvents.RaisePedestrianHit(new PedestrianHitInfo
            {
                pedestrian = gameObject,
                other = other,
                relativeSpeedKmh = relativeSpeedKmh,
                position = transform.position,
                time = Time.time
            });
        }
    }
}
