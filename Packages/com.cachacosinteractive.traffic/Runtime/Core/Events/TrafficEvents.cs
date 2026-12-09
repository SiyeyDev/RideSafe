using System;
using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>
    /// Global traffic event bus. Subscribe from your game code (e.g. in OnEnable) and unsubscribe in OnDisable:
    /// <code>TrafficEvents.RedLightViolation += info => score.redLights++;</code>
    /// Or use the <see cref="TrafficEventRelay"/> component to wire UnityEvents in the Inspector.
    /// Handlers are cleared when entering Play Mode.
    /// </summary>
    public static class TrafficEvents
    {
        public static event Action<RedLightViolationInfo> RedLightViolation;
        public static event Action<FailedToYieldInfo> FailedToYield;
        public static event Action<TrafficCollisionInfo> Collision;
        public static event Action<NearMissInfo> NearMiss;
        public static event Action<VehicleCrashedInfo> VehicleCrashed;
        public static event Action<PedestrianHitInfo> PedestrianHit;

        public static void RaiseRedLightViolation(RedLightViolationInfo info) => Invoke(RedLightViolation, info);
        public static void RaiseFailedToYield(FailedToYieldInfo info) => Invoke(FailedToYield, info);
        public static void RaiseCollision(TrafficCollisionInfo info) => Invoke(Collision, info);
        public static void RaiseNearMiss(NearMissInfo info) => Invoke(NearMiss, info);
        public static void RaiseVehicleCrashed(VehicleCrashedInfo info) => Invoke(VehicleCrashed, info);
        public static void RaisePedestrianHit(PedestrianHitInfo info) => Invoke(PedestrianHit, info);

        static void Invoke<T>(Action<T> handlers, T info)
        {
            if (handlers == null) return;
            // Isolate listeners so one failing handler does not break traffic or other listeners.
            foreach (var d in handlers.GetInvocationList())
            {
                try { ((Action<T>)d)(info); }
                catch (Exception e) { Debug.LogException(e); }
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            RedLightViolation = null;
            FailedToYield = null;
            Collision = null;
            NearMiss = null;
            VehicleCrashed = null;
            PedestrianHit = null;
        }
    }
}
