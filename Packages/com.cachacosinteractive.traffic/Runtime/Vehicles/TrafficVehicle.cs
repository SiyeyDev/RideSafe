using System;
using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic.Vehicles
{
    /// <summary>
    /// AI vehicle that follows lanes. Kinematic rigidbody moved along the lane by distance, with IDM speed control,
    /// traffic lights, intersection reservation, crosswalk yielding and a forward physics probe for unknown obstacles
    /// (player, pedestrians, props). When hit hard by a non-kinematic body it becomes a regular physics object.
    /// Requirements: Rigidbody + at least one Collider, pivot at bottom-center, +Z forward.
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Traffic Vehicle")]
    [RequireComponent(typeof(Rigidbody))]
    [DisallowMultipleComponent]
    public class TrafficVehicle : MonoBehaviour, ILaneOccupant
    {
        [Tooltip("Estilo de conducción. Vacío = perfil por defecto.")]
        [SerializeField] VehicleProfile profile;

        [Tooltip("Carril inicial si el vehículo se coloca a mano en la escena (sin spawner).")]
        public TrafficLane startLane;

        [Tooltip("Largo en metros. 0 = se calcula de las mallas al iniciar.")]
        [Min(0f)] public float length;

        [Tooltip("Ancho en metros. 0 = se calcula de las mallas al iniciar.")]
        [Min(0f)] public float width;

        [Tooltip("Altura del sensor frontal sobre el suelo (m).")]
        [Range(0.2f, 2f)] public float sensorHeight = 0.7f;

        [Tooltip("Cada cuántos ticks de física se lanza el sensor frontal.")]
        [Range(1, 10)] public int sensorInterval = 3;

        /// <summary>Raised when the vehicle wants to be removed (out of view, stuck, crashed). Spawners pool it.</summary>
        public event Action<TrafficVehicle> DespawnRequested;

        public VehicleProfile Profile
        {
            get
            {
                if (profile != null) return profile;
                if (s_DefaultProfile == null) s_DefaultProfile = VehicleProfile.CreateDefault();
                return s_DefaultProfile;
            }
            set => profile = value;
        }

        static VehicleProfile s_DefaultProfile;

        public VehicleState State { get; private set; } = VehicleState.Driving;
        public TurnSignal TurnSignal { get; private set; }
        public float Speed => _speed;
        public float SpeedKmh => _speed * TrafficMath.MsToKmh;
        public float Acceleration { get; private set; }
        public bool IsBraking => Acceleration < -0.8f || (_speed < 0.2f && State != VehicleState.Driving);
        public TrafficLane CurrentLane => _lane;
        public TrafficLane NextLane => _nextLane;
        public float DistanceOnLane => _distance;
        public float Length => length;
        public Transform Transform => transform;
        /// <summary>Signed steering hint in degrees (for wheel visuals).</summary>
        public float SteerAngle { get; private set; }
        /// <summary>True while this vehicle holds an intersection reservation.</summary>
        public bool HoldsIntersection => _heldIntersection != null;

        Rigidbody _rb;
        TrafficLane _lane;
        TrafficLane _nextLane;
        float _distance;
        float _speed;
        float _speedFactor = 1f;
        Intersection _heldIntersection;
        Intersection _pendingIntersection;
        bool _yellowGo;
        float _stoppedSince = -1f;
        float _crashTime;
        int _tick;
        int _sensorPhase;
        float _sensorGap = float.PositiveInfinity;
        float _sensorLeaderSpeed;
        float _frontOffset;
        bool _leaderOnCurrentLane;
        TrafficLane _resumeLane;
        float _resumeDistance;
        float _resumeSpeed;
        readonly RaycastHit[] _hits = new RaycastHit[12];
        readonly List<TrafficLane> _choices = new List<TrafficLane>(4);

        Rigidbody Body => _rb != null ? _rb : (_rb = GetComponent<Rigidbody>());

        void Awake()
        {
            var rb = Body;
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            MeasureIfNeeded();
            _sensorPhase = Mathf.Abs(GetHashCode()) % Mathf.Max(1, sensorInterval);
        }

        void Start()
        {
            if (_lane == null && startLane != null)
                Place(startLane, startLane.Path.ClosestDistance(transform.position, out _), 0f);
        }

        void OnEnable()
        {
            // Resume after the host disabled/enabled the vehicle (pause menus, loading screens).
            if (_resumeLane == null) return;
            var lane = _resumeLane;
            _resumeLane = null;
            if (lane != null && lane.isActiveAndEnabled) Place(lane, _resumeDistance, _resumeSpeed);
        }

        void OnDisable()
        {
            if (_lane != null && State != VehicleState.Crashed)
            {
                _resumeLane = _lane;
                _resumeDistance = _distance;
                _resumeSpeed = _speed;
            }
            LeaveNetwork();
        }

        // ------------------------------------------------------------------ Placement

        /// <summary>Puts the vehicle on a lane at a distance (center) with an initial speed (m/s).</summary>
        public void Place(TrafficLane lane, float distance, float initialSpeed)
        {
            if (lane == null) return;
            LeaveNetwork();
            MeasureIfNeeded();
            _lane = lane;
            _distance = Mathf.Clamp(distance, 0f, lane.Length);
            _speed = Mathf.Max(0f, initialSpeed);
            _nextLane = null;
            _yellowGo = false;
            _stoppedSince = -1f;
            _sensorGap = float.PositiveInfinity;
            var p = Profile;
            _speedFactor = p.speedFactor * (1f + UnityEngine.Random.Range(-p.speedVariation, p.speedVariation));
            State = VehicleState.Driving;
            TurnSignal = TurnSignal.None;
            _lane.Register(this);

            ComputePose(out var pos, out var rot);
            transform.SetPositionAndRotation(pos, rot);
            Body.position = pos;
            Body.rotation = rot;
        }

        /// <summary>Restores a pooled vehicle to its initial (kinematic, not crashed) state.</summary>
        public void ResetForReuse()
        {
            _resumeLane = null;
            LeaveNetwork();
            var rb = Body;
            if (!rb.isKinematic)
            {
                Compat.SetVelocity(rb, Vector3.zero);
                rb.angularVelocity = Vector3.zero;
            }
            rb.isKinematic = true;
            State = VehicleState.Driving;
            TurnSignal = TurnSignal.None;
            _speed = 0f;
            Acceleration = 0f;
        }

        public void RequestDespawn()
        {
            LeaveNetwork();
            if (DespawnRequested != null) DespawnRequested.Invoke(this);
            else Destroy(gameObject);
        }

        void LeaveNetwork()
        {
            if (_lane != null) _lane.Unregister(this);
            _lane = null;
            _nextLane = null;
            if (_heldIntersection != null) _heldIntersection.Release(this);
            if (_pendingIntersection != null) _pendingIntersection.Cancel(this);
            _heldIntersection = null;
            _pendingIntersection = null;
        }

        void MeasureIfNeeded()
        {
            if (length > 0.1f && width > 0.1f) { _frontOffset = length * 0.5f; return; }
            var b = new Bounds();
            bool any = false;
            var toRoot = transform.worldToLocalMatrix;
            foreach (var mf in GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null) continue;
                var mb = mf.sharedMesh.bounds;
                var m = toRoot * mf.transform.localToWorldMatrix;
                for (int i = 0; i < 8; i++)
                {
                    var c = mb.center + Vector3.Scale(mb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    var p = m.MultiplyPoint3x4(c);
                    if (!any) { b = new Bounds(p, Vector3.zero); any = true; } else b.Encapsulate(p);
                }
            }
            if (length <= 0.1f) length = any ? Mathf.Max(1f, b.size.z) : 4.5f;
            if (width <= 0.1f) width = any ? Mathf.Max(0.5f, b.size.x) : 1.8f;
            _frontOffset = length * 0.5f;
        }

        // ------------------------------------------------------------------ Simulation

        void FixedUpdate()
        {
            if (State == VehicleState.Crashed)
            {
                if (Time.time - _crashTime > Profile.despawnAfterCrash && !TrafficObserver.AnyCanSee(transform.position, length))
                    RequestDespawn();
                return;
            }
            if (_lane == null) return;

            float dt = Time.fixedDeltaTime;
            _tick++;
            var p = Profile;
            var settings = TrafficSettings.Active;

            int divisor = 1;
            if (TrafficObserver.HasAny)
            {
                float far = settings.lodFarDistance;
                if (TrafficObserver.NearestSqrDistance(transform.position) > far * far) divisor = settings.farUpdateDivisor;
            }

            EnsureNextLane();

            float v0 = _lane.SpeedLimitMs * _speedFactor;
            float gap = float.PositiveInfinity;
            float leaderSpeed = 0f;
            var reason = VehicleState.Driving;

            LaneLeader(ref gap, ref leaderSpeed);
            bool queued = !float.IsPositiveInfinity(gap);
            StopLineAndIntersection(p, ref gap, ref leaderSpeed, ref reason);
            Blockers(p, ref gap, ref leaderSpeed, ref reason);
            DeadEnd(p, ref gap, ref leaderSpeed);

            if ((_tick + _sensorPhase) % (Mathf.Max(1, sensorInterval) * divisor) == 0) Sense(settings);
            if (_sensorGap < gap)
            {
                gap = _sensorGap;
                leaderSpeed = _sensorLeaderSpeed;
                queued = true;
                reason = VehicleState.Driving;
            }

            float acc = Idm.Acceleration(_speed, v0, gap, leaderSpeed, p.acceleration, p.comfortableDecel, p.minGap, p.timeHeadway);
            acc = Mathf.Max(acc, -p.maxDecel);
            if (gap < 0.3f) { acc = -p.maxDecel; }
            Acceleration = acc;
            _speed = Mathf.Clamp(_speed + acc * dt, 0f, Mathf.Max(v0, 0f) * 1.05f);
            if (gap < 0.15f) _speed = 0f;

            Advance(_speed * dt);
            if (_lane == null) return;

            ComputePose(out var pos, out var rot);
            Body.MovePosition(pos);
            Body.MoveRotation(rot);

            UpdateState(p, reason, queued);
        }

        void UpdateState(VehicleProfile p, VehicleState reason, bool queued)
        {
            bool stopped = _speed < 0.5f;
            if (stopped && reason != VehicleState.Driving) State = reason;
            else if (stopped && queued) State = VehicleState.Queued;
            else State = VehicleState.Driving;

            if (_speed < 0.3f)
            {
                if (_stoppedSince < 0f) _stoppedSince = Time.time;
                else if (State != VehicleState.WaitingSignal && Time.time - _stoppedSince > p.stuckTimeout &&
                         !TrafficObserver.AnyCanSee(transform.position, length))
                    RequestDespawn();
            }
            else _stoppedSince = -1f;
        }

        float FrontDistance => _distance + _frontOffset;

        void LaneLeader(ref float gap, ref float leaderSpeed)
        {
            _leaderOnCurrentLane = false;
            if (_lane.FindLeader(_distance, this, out var leader, out float ld))
            {
                _leaderOnCurrentLane = true;
                Consider(ld - leader.Length * 0.5f - FrontDistance, leader.Speed, ref gap, ref leaderSpeed);
                return;
            }
            float acc = _lane.Length - FrontDistance;
            var lane = _nextLane;
            for (int hop = 0; hop < 2 && lane != null && acc < 80f; hop++)
            {
                if (lane.FindLeader(float.NegativeInfinity, this, out leader, out ld))
                {
                    Consider(acc + ld - leader.Length * 0.5f, leader.Speed, ref gap, ref leaderSpeed);
                    return;
                }
                acc += lane.Length;
                lane = lane.next.Count == 1 ? lane.next[0] : null;
            }
        }

        static void Consider(float candidateGap, float candidateSpeed, ref float gap, ref float leaderSpeed)
        {
            if (candidateGap < gap)
            {
                gap = candidateGap;
                leaderSpeed = candidateSpeed;
            }
        }

        void StopLineAndIntersection(VehicleProfile p, ref float gap, ref float leaderSpeed, ref VehicleState reason)
        {
            var sl = _lane.stopLine;
            if (sl == null || !sl.enabled) return;

            float toLine = _lane.Length - FrontDistance - p.stopLineMargin;
            if (toLine < -0.5f) return; // already over the line: committed

            bool mustStop = false;
            var stopReason = VehicleState.WaitingSignal;
            var state = sl.State;
            if (state == SignalState.Red || state == SignalState.PedDontWalk)
            {
                mustStop = true;
                _yellowGo = false;
            }
            else if (state == SignalState.Yellow || state == SignalState.PedFlashing)
            {
                if (!_yellowGo)
                {
                    bool canStop = Idm.StoppingDistance(_speed, p.comfortableDecel * 1.3f) <= toLine + 0.5f;
                    if (canStop) mustStop = true; else _yellowGo = true;
                }
            }
            else _yellowGo = false;

            var ix = sl.intersection;
            if (!mustStop && ix != null && _nextLane != null && _nextLane.isConnector && _heldIntersection != ix)
            {
                float requestAt = Mathf.Max(p.reserveDistance, Idm.StoppingDistance(_speed, p.comfortableDecel) + 5f);
                var exit = _nextLane.next.Count == 1 ? _nextLane.next[0] : null;
                if (_leaderOnCurrentLane)
                {
                    // Only the first vehicle of the queue asks for the intersection.
                    if (_pendingIntersection != null) { _pendingIntersection.Cancel(this); _pendingIntersection = null; }
                }
                else if (toLine <= requestAt && exit != null && !HasRoomAtStart(exit, length + p.minGap))
                {
                    // Do not block the box: wait at the line until the exit lane has room.
                    if (_pendingIntersection != null) { _pendingIntersection.Cancel(this); _pendingIntersection = null; }
                    mustStop = true;
                    stopReason = VehicleState.WaitingIntersection;
                }
                else if (toLine <= requestAt)
                {
                    if (ix.TryReserve(this, _nextLane, _lane.priority))
                    {
                        _heldIntersection = ix;
                        _pendingIntersection = null;
                    }
                    else
                    {
                        _pendingIntersection = ix;
                        mustStop = true;
                        stopReason = VehicleState.WaitingIntersection;
                    }
                }
            }

            if (mustStop)
            {
                if (_heldIntersection == ix && ix != null && stopReason == VehicleState.WaitingSignal)
                {
                    ix.Release(this);
                    _heldIntersection = null;
                }
                // IDM keeps minGap to a stopped leader; add it back so the bumper stops at the line margin.
                Consider(Mathf.Max(0f, toLine) + p.minGap, 0f, ref gap, ref leaderSpeed);
                if (Mathf.Approximately(gap, Mathf.Max(0f, toLine) + p.minGap)) reason = stopReason;
            }
        }

        void Blockers(VehicleProfile p, ref float gap, ref float leaderSpeed, ref VehicleState reason)
        {
            float front = FrontDistance;
            if (_lane.TryGetBlockerStop(front, out float d))
            {
                float g = d - front + p.minGap;
                if (g < gap) { gap = g; leaderSpeed = 0f; reason = VehicleState.WaitingPedestrians; }
            }
            if (_nextLane != null && _nextLane.TryGetBlockerStop(float.NegativeInfinity, out d))
            {
                float g = _lane.Length - front + d + p.minGap;
                if (g < gap) { gap = g; leaderSpeed = 0f; reason = VehicleState.WaitingPedestrians; }
            }
        }

        void DeadEnd(VehicleProfile p, ref float gap, ref float leaderSpeed)
        {
            if (_nextLane != null) return;
            float remaining = _lane.Length - FrontDistance;
            if (remaining > 80f) return;
            if (!HasAnyChoice(_lane)) Consider(Mathf.Max(0f, remaining) + p.minGap, 0f, ref gap, ref leaderSpeed);
        }

        void Sense(TrafficSettings settings)
        {
            _sensorGap = float.PositiveInfinity;
            _sensorLeaderSpeed = 0f;

            SampleRoute(FrontDistance + 1f, out _, out var dir);
            dir.y = 0f;
            if (dir.sqrMagnitude < 1e-4f) dir = transform.forward;
            dir.Normalize();

            Vector3 origin = transform.position + Vector3.up * sensorHeight + transform.forward * (_frontOffset - 0.3f);
            float range = Mathf.Clamp(_speed * 2.5f + 6f, 6f, 40f);
            if (_lane.isConnector) range = Mathf.Min(range, 12f);
            var half = new Vector3(Mathf.Max(0.3f, width * 0.45f), 0.35f, 0.1f);

            int n = Physics.BoxCastNonAlloc(origin, half, dir, _hits, Quaternion.LookRotation(dir), range,
                settings.vehicleObstacleMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var h = _hits[i];
                var col = h.collider;
                if (col == null) continue;
                if (col.attachedRigidbody == Body || col.transform.IsChildOf(transform)) continue;
                if (h.normal.y > 0.7f) continue; // ground / ramps

                float g = h.distance <= 0f && h.point == Vector3.zero ? 0.1f : h.distance;
                if (g >= _sensorGap) continue;

                float otherSpeed = 0f;
                var otherVehicle = col.GetComponentInParent<TrafficVehicle>();
                if (otherVehicle != null) otherSpeed = Vector3.Dot(otherVehicle.transform.forward, dir) * otherVehicle.Speed;
                else if (col.attachedRigidbody != null && !col.attachedRigidbody.isKinematic)
                    otherSpeed = Vector3.Dot(Compat.GetVelocity(col.attachedRigidbody), dir);
                _sensorGap = g;
                _sensorLeaderSpeed = Mathf.Max(0f, otherSpeed);
            }
        }

        // ------------------------------------------------------------------ Routing

        void EnsureNextLane()
        {
            if (_nextLane != null && !_nextLane.isActiveAndEnabled) _nextLane = null;
            if (_nextLane == null && _lane.Length - _distance < 80f) ChooseNext();
        }

        static bool HasAnyChoice(TrafficLane lane)
        {
            for (int i = 0; i < lane.next.Count; i++)
                if (lane.next[i] != null && lane.next[i].isActiveAndEnabled) return true;
            return false;
        }

        void ChooseNext()
        {
            _choices.Clear();
            float total = 0f;
            foreach (var n in _lane.next)
            {
                if (n == null || !n.isActiveAndEnabled || n.EditablePoints.Count < 2) continue;
                _choices.Add(n);
                total += n.routeWeight;
            }
            if (_choices.Count == 0) { _nextLane = null; return; }

            // Prefer lanes whose start has room; fall back to all options when every one is blocked.
            float need = length + Profile.minGap;
            int free = 0;
            for (int i = 0; i < _choices.Count; i++) if (HasRoomAtStart(_choices[i], need)) free++;
            if (free > 0 && free < _choices.Count)
            {
                total = 0f;
                for (int i = _choices.Count - 1; i >= 0; i--)
                {
                    if (!HasRoomAtStart(_choices[i], need)) _choices.RemoveAt(i);
                    else total += _choices[i].routeWeight;
                }
            }

            TrafficLane chosen = _choices[0];
            if (_choices.Count > 1)
            {
                if (total <= 0f) chosen = _choices[UnityEngine.Random.Range(0, _choices.Count)];
                else
                {
                    float r = UnityEngine.Random.value * total;
                    foreach (var c in _choices)
                    {
                        r -= c.routeWeight;
                        if (r <= 0f) { chosen = c; break; }
                    }
                }
            }
            _nextLane = chosen;

            TurnSignal = TurnSignal.None;
            if (chosen.isConnector)
            {
                float angle = TrafficMath.SignedAngleXZ(_lane.Path.EndTangent, chosen.Path.EndTangent);
                if (angle > 30f) TurnSignal = TurnSignal.Right;
                else if (angle < -30f) TurnSignal = TurnSignal.Left;
            }
        }

        /// <summary>False when a slow/stopped occupant sits within the first <paramref name="need"/> metres of the lane.</summary>
        static bool HasRoomAtStart(TrafficLane lane, float need)
        {
            var occ = lane.Occupants;
            for (int i = 0; i < occ.Count; i++)
            {
                var o = occ[i];
                if (o == null || (o is UnityEngine.Object uo && uo == null)) continue;
                if (o.DistanceOnLane - o.Length * 0.5f <= need && o.Speed < 3f) return false;
            }
            return true;
        }

        void Advance(float ds)
        {
            _distance += ds;
            int guard = 0;
            while (_lane != null && _distance > _lane.Length && guard++ < 8)
            {
                if (_nextLane == null) ChooseNext();
                if (_nextLane == null)
                {
                    _distance = _lane.Length;
                    _speed = 0f;
                    return;
                }
                float over = _distance - _lane.Length;
                MoveToLane(_nextLane);
                _distance = over;
            }
        }

        void MoveToLane(TrafficLane next)
        {
            var prev = _lane;
            prev.Unregister(this);
            _lane = next;
            _lane.Register(this);
            _nextLane = null;
            _yellowGo = false;

            if (prev.isConnector && _heldIntersection != null)
            {
                _heldIntersection.Release(this);
                _heldIntersection = null;
            }
            if (_pendingIntersection != null)
            {
                _pendingIntersection.Cancel(this);
                _pendingIntersection = null;
            }
            if (!_lane.isConnector) TurnSignal = TurnSignal.None;
        }

        // ------------------------------------------------------------------ Pose

        void SampleRoute(float d, out Vector3 pos, out Vector3 tan)
        {
            if (d <= _lane.Length || _nextLane == null)
            {
                _lane.Path.Sample(d, out pos, out tan);
                if (d > _lane.Length) pos += tan * (d - _lane.Length);
                return;
            }
            float over = d - _lane.Length;
            _nextLane.Path.Sample(over, out pos, out tan);
            if (over > _nextLane.Length) pos += tan * (over - _nextLane.Length);
        }

        void ComputePose(out Vector3 pos, out Quaternion rot)
        {
            SampleRoute(_distance, out pos, out var tan);
            float look = Mathf.Max(2f, length * 0.6f);
            SampleRoute(_distance + look, out var ahead, out _);
            Vector3 dir = ahead - pos;
            if (dir.sqrMagnitude < 0.01f) dir = tan;
            rot = Quaternion.LookRotation(dir.normalized, Vector3.up);
            SteerAngle = Mathf.Clamp(TrafficMath.SignedAngleXZ(tan, dir), -40f, 40f) * 2f;
        }

        // ------------------------------------------------------------------ Crash

        void OnCollisionEnter(Collision collision)
        {
            if (State == VehicleState.Crashed) return;
            var other = collision.rigidbody;
            if (other == null || other.isKinematic) return;
            float rel = collision.relativeVelocity.magnitude * TrafficMath.MsToKmh;
            if (rel < Profile.crashSpeedKmh) return;
            Crash(collision.gameObject, rel);
        }

        /// <summary>Switches the vehicle to free physics (also callable from game code).</summary>
        public void Crash(GameObject other = null, float relativeSpeedKmh = 0f)
        {
            if (State == VehicleState.Crashed) return;
            Vector3 v = transform.forward * _speed;
            LeaveNetwork();
            var rb = Body;
            rb.isKinematic = false;
            Compat.SetVelocity(rb, v);
            State = VehicleState.Crashed;
            TurnSignal = TurnSignal.Hazard;
            _speed = 0f;
            _crashTime = Time.time;
            TrafficEvents.RaiseVehicleCrashed(new VehicleCrashedInfo
            {
                vehicle = gameObject,
                other = other,
                relativeSpeedKmh = relativeSpeedKmh,
                position = transform.position,
                time = Time.time
            });
        }

        void OnDrawGizmosSelected()
        {
            if (_lane == null) return;
            Gizmos.color = State == VehicleState.Driving ? Color.green : Color.red;
            Gizmos.DrawWireCube(transform.position + Vector3.up, new Vector3(0.3f, 0.3f, 0.3f));
            if (!float.IsPositiveInfinity(_sensorGap))
                Gizmos.DrawLine(transform.position + Vector3.up * sensorHeight,
                    transform.position + Vector3.up * sensorHeight + transform.forward * (_frontOffset + _sensorGap));
        }
    }
}
