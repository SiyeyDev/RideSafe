using System.Collections.Generic;
using CachacosInteractive.Traffic.Pedestrians;
using CachacosInteractive.Traffic.Vehicles;
using UnityEngine;

namespace CachacosInteractive.Traffic.Evaluation
{
    /// <summary>
    /// Watches the PLAYER vehicle and raises <see cref="TrafficEvents"/>: red-light running, failure to yield at
    /// crosswalks, collisions and near misses. Put it on the GameObject that has the player's Rigidbody (if it is
    /// elsewhere, collisions are forwarded automatically). Works with any vehicle controller (kinematic or dynamic).
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Driver Monitor")]
    [DisallowMultipleComponent]
    public class DriverMonitor : MonoBehaviour
    {
        [Tooltip("Rigidbody del vehículo del jugador. Vacío = el de este objeto o un padre.")]
        public Rigidbody body;

        [Tooltip("Punto usado para cruzar líneas y cruces (p. ej. el parachoques delantero). Vacío = centro del Rigidbody.")]
        public Transform referencePoint;

        [Tooltip("Un desplazamiento por tick mayor que esta velocidad se trata como teletransporte (reinicio/checkpoint) y no genera infracciones.")]
        [Min(50f)] public float teleportSpeedKmh = 250f;

        [Header("Semáforo en rojo")]
        public bool detectRedLights = true;
        [Tooltip("Contar también cruzar en amarillo como infracción.")]
        public bool countYellowAsViolation;
        [Tooltip("Solo se revisan líneas de detención dentro de este radio (m).")]
        [Min(5f)] public float stopLineSearchRadius = 40f;
        [Tooltip("Qué tan alineado con el carril debe moverse el jugador (1 = exactamente).")]
        [Range(0f, 1f)] public float minDirectionDot = 0.5f;

        [Header("Ceder el paso en cruces peatonales")]
        public bool detectFailureToYield = true;
        [Tooltip("Margen (m) sumado al ancho del cruce (aprox. medio ancho del vehículo).")]
        [Min(0f)] public float crosswalkMargin = 1f;

        [Header("Colisiones")]
        public bool detectCollisions = true;
        [Tooltip("Velocidad relativa mínima (km/h) para reportar una colisión.")]
        [Min(0f)] public float minCollisionSpeedKmh = 3f;
        [Tooltip("Segundos antes de volver a reportar el mismo objeto.")]
        [Min(0f)] public float collisionCooldown = 2f;

        [Header("Cercanía peligrosa")]
        public bool detectNearMisses = true;
        [Min(0.02f)] public float nearMissCheckInterval = 0.1f;
        [Tooltip("Radio de búsqueda alrededor del jugador (m).")]
        [Min(1f)] public float nearMissSearchRadius = 6f;
        [Tooltip("Distancia libre (m) bajo la cual pasar junto a un peatón es peligroso.")]
        [Min(0.1f)] public float nearMissPedestrianDistance = 1.5f;
        [Tooltip("Distancia libre (m) bajo la cual pasar junto a un auto es peligroso.")]
        [Min(0.1f)] public float nearMissVehicleDistance = 0.8f;
        [Tooltip("Velocidad mínima del jugador (km/h) para considerar la cercanía peligrosa.")]
        [Min(0f)] public float nearMissMinSpeedKmh = 15f;
        [Tooltip("Segundos antes de volver a reportar el mismo objeto.")]
        [Min(0f)] public float nearMissCooldown = 3f;
        public LayerMask nearMissMask = ~0;

        public int RedLightCount { get; private set; }
        public int FailedToYieldCount { get; private set; }
        public int CollisionCount { get; private set; }
        public int NearMissCount { get; private set; }

        /// <summary>Player speed in km/h as measured by the monitor.</summary>
        public float SpeedKmh => _speed * TrafficMath.MsToKmh;

        Vector3 _prev;
        bool _hasPrev;
        bool _silentCrosswalkSync;
        float _speed;
        Vector3 _velocity;
        float _nextNearMiss;
        Collider[] _own = new Collider[0];
        readonly Collider[] _buffer = new Collider[48];
        readonly HashSet<Crosswalk> _inside = new HashSet<Crosswalk>();
        readonly Dictionary<GameObject, float> _collisionCooldowns = new Dictionary<GameObject, float>();
        readonly Dictionary<GameObject, float> _nearMissCooldowns = new Dictionary<GameObject, float>();
        readonly HashSet<GameObject> _seen = new HashSet<GameObject>();

        void Awake()
        {
            if (body == null) body = GetComponentInParent<Rigidbody>();
            if (body == null)
            {
                Debug.LogError("[Cachacos Traffic] DriverMonitor needs a Rigidbody on this object or a parent.", this);
                enabled = false;
                return;
            }
            _own = body.GetComponentsInChildren<Collider>(true);
            if (body.gameObject != gameObject)
            {
                var fwd = body.gameObject.GetComponent<DriverCollisionForwarder>();
                if (fwd == null) fwd = body.gameObject.AddComponent<DriverCollisionForwarder>();
                fwd.monitor = this;
            }
        }

        void OnEnable() => ResetTracking();

        /// <summary>
        /// Call after teleporting the player (checkpoint, respawn) so the jump is not evaluated as driving.
        /// Large jumps are also detected automatically (see <see cref="teleportSpeedKmh"/>).
        /// </summary>
        public void ResetTracking()
        {
            _hasPrev = false;
            _silentCrosswalkSync = true;
        }

        Vector3 MonitorPoint => referencePoint != null ? referencePoint.position : body.position;

        void FixedUpdate()
        {
            Vector3 pos = MonitorPoint;
            if (!_hasPrev)
            {
                _prev = pos;
                _hasPrev = true;
                if (detectFailureToYield) CheckCrosswalks(pos);
                return;
            }

            float dt = Time.fixedDeltaTime;
            float step = (pos - _prev).magnitude;
            if (step > teleportSpeedKmh * TrafficMath.KmhToMs * dt)
            {
                // Teleport: re-baseline without evaluating the jump.
                _prev = pos;
                _silentCrosswalkSync = true;
                if (detectFailureToYield) CheckCrosswalks(pos);
                return;
            }
            _velocity = body.isKinematic ? (pos - _prev) / Mathf.Max(dt, 1e-5f) : Compat.GetVelocity(body);
            _speed = _velocity.magnitude;

            if (detectRedLights) CheckRedLights(_prev, pos);
            if (detectFailureToYield) CheckCrosswalks(pos);
            // Kinematic players produce no OnCollisionEnter against kinematic traffic: check overlaps every tick.
            bool kinematicContacts = body.isKinematic && detectCollisions;
            if ((detectNearMisses || kinematicContacts) && (kinematicContacts || Time.time >= _nextNearMiss))
            {
                _nextNearMiss = Time.time + nearMissCheckInterval;
                CheckNearMisses();
            }
            _prev = pos;
        }

        void CheckRedLights(Vector3 prev, Vector3 curr)
        {
            float r2 = stopLineSearchRadius * stopLineSearchRadius;
            var lanes = TrafficLane.All;
            for (int i = 0; i < lanes.Count; i++)
            {
                var lane = lanes[i];
                if (lane == null || lane.stopLine == null || !lane.stopLine.HasSignal) continue;
                lane.GetStopLineSegment(out var a, out var b);
                if (((a + b) * 0.5f - curr).sqrMagnitude > r2) continue;
                if (!TrafficMath.CrossesStopLine(prev, curr, a, b, lane.Path.EndTangent, minDirectionDot)) continue;

                var state = lane.stopLine.State;
                bool violation = state == SignalState.Red || (countYellowAsViolation && state == SignalState.Yellow);
                if (!violation) continue;
                RedLightCount++;
                TrafficEvents.RaiseRedLightViolation(new RedLightViolationInfo
                {
                    driver = body.gameObject,
                    lane = lane,
                    signal = lane.stopLine.signal,
                    state = state,
                    position = curr,
                    speedKmh = SpeedKmh,
                    time = Time.time
                });
            }
        }

        void CheckCrosswalks(Vector3 pos)
        {
            var all = Crosswalk.All;
            for (int i = 0; i < all.Count; i++)
            {
                var cw = all[i];
                if (cw == null) continue;
                bool inside = cw.ContainsPoint(pos, crosswalkMargin);
                if (inside && _inside.Add(cw) && !_silentCrosswalkSync)
                {
                    int crossing = cw.CrossingCount;
                    if (crossing <= 0) continue;
                    FailedToYieldCount++;
                    TrafficEvents.RaiseFailedToYield(new FailedToYieldInfo
                    {
                        driver = body.gameObject,
                        crosswalk = cw.gameObject,
                        pedestriansCrossing = crossing,
                        position = pos,
                        speedKmh = SpeedKmh,
                        time = Time.time
                    });
                }
                else if (!inside) _inside.Remove(cw);
            }
            _inside.RemoveWhere(c => c == null);
            _silentCrosswalkSync = false;
        }

        internal void HandleCollision(Collision collision)
        {
            if (!enabled || !detectCollisions) return;
            float rel = collision.relativeVelocity.magnitude * TrafficMath.MsToKmh;
            if (rel < minCollisionSpeedKmh) return;

            Classify(collision.collider, out var kind, out var target);
            if (kind == TrafficTargetKind.Other && IsGroundContact(collision)) return; // ground, ramps, curbs from above
            // A collision is always reported (a preceding near miss must not hide it); it also mutes near misses.
            if (IsCoolingDown(_collisionCooldowns, target)) return;
            _collisionCooldowns[target] = Time.time + collisionCooldown;
            _nearMissCooldowns[target] = Time.time + Mathf.Max(collisionCooldown, nearMissCooldown);

            CollisionCount++;
            TrafficEvents.RaiseCollision(new TrafficCollisionInfo
            {
                driver = body.gameObject,
                other = target,
                kind = kind,
                relativeSpeedKmh = rel,
                impulse = collision.impulse.magnitude,
                position = collision.contactCount > 0 ? collision.GetContact(0).point : body.position,
                time = Time.time
            });
        }

        void OnCollisionEnter(Collision collision)
        {
            if (body != null && body.gameObject == gameObject) HandleCollision(collision);
        }

        static bool IsGroundContact(Collision collision)
        {
            int n = collision.contactCount;
            if (n == 0) return false;
            Vector3 sum = Vector3.zero;
            for (int i = 0; i < n; i++) sum += collision.GetContact(i).normal;
            return Mathf.Abs((sum / n).y) > 0.7f;
        }

        void CheckNearMisses()
        {
            bool nearMissOn = detectNearMisses && SpeedKmh >= nearMissMinSpeedKmh;
            bool kinematicOn = body.isKinematic && detectCollisions && SpeedKmh >= minCollisionSpeedKmh;
            if (!nearMissOn && !kinematicOn) return;
            Vector3 center = body.position;
            int n = Physics.OverlapSphereNonAlloc(center, nearMissSearchRadius, _buffer, nearMissMask, QueryTriggerInteraction.Ignore);
            _seen.Clear();
            for (int i = 0; i < n; i++)
            {
                var col = _buffer[i];
                if (col == null || IsOwn(col)) continue;
                Classify(col, out var kind, out var target);
                if (kind == TrafficTargetKind.Other || !_seen.Add(target)) continue;

                float d = ClearanceTo(col);
                if (d <= 0.02f)
                {
                    // Touching. Dynamic bodies get OnCollisionEnter; kinematic ones are handled here.
                    // (Checked before the near-miss cooldown: a near miss must never hide the collision that follows.)
                    if (kinematicOn) HandleKinematicContact(kind, target);
                    continue;
                }
                if (!nearMissOn || IsCoolingDown(_nearMissCooldowns, target)) continue;
                float limit = kind == TrafficTargetKind.Pedestrian ? nearMissPedestrianDistance : nearMissVehicleDistance;
                if (d > limit) continue;

                _nearMissCooldowns[target] = Time.time + nearMissCooldown;
                NearMissCount++;
                TrafficEvents.RaiseNearMiss(new NearMissInfo
                {
                    driver = body.gameObject,
                    other = target,
                    kind = kind,
                    distance = d,
                    speedKmh = SpeedKmh,
                    position = center,
                    time = Time.time
                });
            }
        }

        void HandleKinematicContact(TrafficTargetKind kind, GameObject target)
        {
            if (IsCoolingDown(_collisionCooldowns, target)) return;
            _collisionCooldowns[target] = Time.time + collisionCooldown;
            _nearMissCooldowns[target] = Time.time + Mathf.Max(collisionCooldown, nearMissCooldown);
            CollisionCount++;
            TrafficEvents.RaiseCollision(new TrafficCollisionInfo
            {
                driver = body.gameObject,
                other = target,
                kind = kind,
                relativeSpeedKmh = SpeedKmh,
                impulse = 0f,
                position = body.position,
                time = Time.time
            });
            if (kind == TrafficTargetKind.Pedestrian && target.TryGetComponent(out Pedestrian ped))
                ped.Fall(body.gameObject, SpeedKmh, _velocity);
            else if (kind == TrafficTargetKind.Vehicle && target.TryGetComponent(out TrafficVehicle vehicle) &&
                     SpeedKmh >= vehicle.Profile.crashSpeedKmh)
                vehicle.Crash(body.gameObject, SpeedKmh);
        }

        bool IsOwn(Collider col) =>
            col.attachedRigidbody == body || col.transform.IsChildOf(body.transform);

        static bool IsCoolingDown(Dictionary<GameObject, float> map, GameObject target) =>
            target != null && map.TryGetValue(target, out float until) && Time.time < until;

        static void Classify(Collider col, out TrafficTargetKind kind, out GameObject target)
        {
            var v = col.GetComponentInParent<TrafficVehicle>();
            if (v != null) { kind = TrafficTargetKind.Vehicle; target = v.gameObject; return; }
            var p = col.GetComponentInParent<Pedestrian>();
            if (p != null) { kind = TrafficTargetKind.Pedestrian; target = p.gameObject; return; }
            kind = TrafficTargetKind.Other;
            target = col.attachedRigidbody != null ? col.attachedRigidbody.gameObject : col.gameObject;
        }

        float ClearanceTo(Collider other)
        {
            Vector3 center = body.position;
            Vector3 onOther = SafeClosest(other, center);
            float best = float.PositiveInfinity;
            for (int i = 0; i < _own.Length; i++)
            {
                var c = _own[i];
                if (c == null || !c.enabled || c.isTrigger) continue;
                Vector3 onOwn = SafeClosest(c, onOther);
                Vector3 back = SafeClosest(other, onOwn);
                float d = Vector3.Distance(onOwn, back);
                if (d < best) best = d;
            }
            return float.IsPositiveInfinity(best) ? Vector3.Distance(center, onOther) : best;
        }

        static Vector3 SafeClosest(Collider c, Vector3 point)
        {
            if (c is MeshCollider mc && !mc.convex) return c.bounds.ClosestPoint(point);
            return c.ClosestPoint(point);
        }
    }

    /// <summary>Added automatically to the player's Rigidbody object when the DriverMonitor lives elsewhere.</summary>
    [AddComponentMenu("")]
    public class DriverCollisionForwarder : MonoBehaviour
    {
        public DriverMonitor monitor;

        void OnCollisionEnter(Collision collision)
        {
            if (monitor != null) monitor.HandleCollision(collision);
        }
    }
}
