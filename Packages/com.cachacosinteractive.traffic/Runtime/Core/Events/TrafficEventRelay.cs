using System;
using UnityEngine;
using UnityEngine.Events;

namespace CachacosInteractive.Traffic
{
    /// <summary>
    /// Exposes <see cref="TrafficEvents"/> as UnityEvents so you can wire reactions in the Inspector without code
    /// (e.g. call ScoreManager.AddRedLight()). Each event has a typed version (with details) and a simple version
    /// (no parameters). Place one in the scene.
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Traffic Event Relay")]
    public class TrafficEventRelay : MonoBehaviour
    {
        [Serializable] public class RedLightEvent : UnityEvent<RedLightViolationInfo> { }
        [Serializable] public class YieldEvent : UnityEvent<FailedToYieldInfo> { }
        [Serializable] public class CollisionEvent : UnityEvent<TrafficCollisionInfo> { }
        [Serializable] public class NearMissEvent : UnityEvent<NearMissInfo> { }
        [Serializable] public class VehicleCrashedEvent : UnityEvent<VehicleCrashedInfo> { }
        [Serializable] public class PedestrianHitEvent : UnityEvent<PedestrianHitInfo> { }

        [Header("Pasar semáforo en rojo")]
        public UnityEvent onRedLightViolation = new UnityEvent();
        public RedLightEvent onRedLightViolationInfo = new RedLightEvent();

        [Header("No ceder el paso a peatón")]
        public UnityEvent onFailedToYield = new UnityEvent();
        public YieldEvent onFailedToYieldInfo = new YieldEvent();

        [Header("Colisión del jugador")]
        public UnityEvent onCollision = new UnityEvent();
        public CollisionEvent onCollisionInfo = new CollisionEvent();

        [Header("Cercanía peligrosa")]
        public UnityEvent onNearMiss = new UnityEvent();
        public NearMissEvent onNearMissInfo = new NearMissEvent();

        [Header("Auto IA chocado / peatón atropellado")]
        public VehicleCrashedEvent onVehicleCrashed = new VehicleCrashedEvent();
        public PedestrianHitEvent onPedestrianHit = new PedestrianHitEvent();

        void OnEnable()
        {
            TrafficEvents.RedLightViolation += HandleRed;
            TrafficEvents.FailedToYield += HandleYield;
            TrafficEvents.Collision += HandleCollision;
            TrafficEvents.NearMiss += HandleNearMiss;
            TrafficEvents.VehicleCrashed += HandleCrashed;
            TrafficEvents.PedestrianHit += HandlePedestrianHit;
        }

        void OnDisable()
        {
            TrafficEvents.RedLightViolation -= HandleRed;
            TrafficEvents.FailedToYield -= HandleYield;
            TrafficEvents.Collision -= HandleCollision;
            TrafficEvents.NearMiss -= HandleNearMiss;
            TrafficEvents.VehicleCrashed -= HandleCrashed;
            TrafficEvents.PedestrianHit -= HandlePedestrianHit;
        }

        void HandleRed(RedLightViolationInfo i) { onRedLightViolation.Invoke(); onRedLightViolationInfo.Invoke(i); }
        void HandleYield(FailedToYieldInfo i) { onFailedToYield.Invoke(); onFailedToYieldInfo.Invoke(i); }
        void HandleCollision(TrafficCollisionInfo i) { onCollision.Invoke(); onCollisionInfo.Invoke(i); }
        void HandleNearMiss(NearMissInfo i) { onNearMiss.Invoke(); onNearMissInfo.Invoke(i); }
        void HandleCrashed(VehicleCrashedInfo i) => onVehicleCrashed.Invoke(i);
        void HandlePedestrianHit(PedestrianHitInfo i) => onPedestrianHit.Invoke(i);
    }
}
