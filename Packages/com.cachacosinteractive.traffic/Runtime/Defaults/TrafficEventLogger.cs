using CachacosInteractive.Traffic.Evaluation;
using UnityEngine;

namespace CachacosInteractive.Traffic.Defaults
{
    /// <summary>
    /// Debug helper: prints every traffic event to the Console and (optionally) shows counters on screen.
    /// Useful to verify an integration; remove it in production.
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Traffic Event Logger")]
    public class TrafficEventLogger : MonoBehaviour
    {
        [Tooltip("Mostrar contadores en pantalla (IMGUI).")]
        public bool showOnScreen = true;

        [Tooltip("Monitor del que se muestran los contadores y la velocidad (opcional).")]
        public DriverMonitor monitor;

        int _red, _yield, _collisions, _nearMisses, _crashed, _hit;

        void OnEnable()
        {
            TrafficEvents.RedLightViolation += OnRed;
            TrafficEvents.FailedToYield += OnYield;
            TrafficEvents.Collision += OnCollision;
            TrafficEvents.NearMiss += OnNearMiss;
            TrafficEvents.VehicleCrashed += OnCrashed;
            TrafficEvents.PedestrianHit += OnHit;
        }

        void OnDisable()
        {
            TrafficEvents.RedLightViolation -= OnRed;
            TrafficEvents.FailedToYield -= OnYield;
            TrafficEvents.Collision -= OnCollision;
            TrafficEvents.NearMiss -= OnNearMiss;
            TrafficEvents.VehicleCrashed -= OnCrashed;
            TrafficEvents.PedestrianHit -= OnHit;
        }

        void OnRed(RedLightViolationInfo i)
        {
            _red++;
            Debug.Log($"[Cachacos Traffic] Semáforo en ROJO cruzado a {i.speedKmh:0} km/h ({(i.lane != null ? i.lane.name : "?")}).");
        }

        void OnYield(FailedToYieldInfo i)
        {
            _yield++;
            Debug.Log($"[Cachacos Traffic] No cedió el paso: {i.pedestriansCrossing} peatón(es) cruzando, {i.speedKmh:0} km/h.");
        }

        void OnCollision(TrafficCollisionInfo i)
        {
            _collisions++;
            Debug.Log($"[Cachacos Traffic] Colisión con {i.kind} '{(i.other != null ? i.other.name : "?")}' a {i.relativeSpeedKmh:0} km/h.");
        }

        void OnNearMiss(NearMissInfo i)
        {
            _nearMisses++;
            Debug.Log($"[Cachacos Traffic] Cercanía peligrosa con {i.kind} a {i.distance:0.00} m, {i.speedKmh:0} km/h.");
        }

        void OnCrashed(VehicleCrashedInfo i)
        {
            _crashed++;
            Debug.Log($"[Cachacos Traffic] Auto IA chocado: {(i.vehicle != null ? i.vehicle.name : "?")}.");
        }

        void OnHit(PedestrianHitInfo i)
        {
            _hit++;
            Debug.Log($"[Cachacos Traffic] Peatón atropellado a {i.relativeSpeedKmh:0} km/h.");
        }

        void OnGUI()
        {
            if (!showOnScreen) return;
            GUI.Box(new Rect(10, 10, 270, 150), GUIContent.none);
            GUILayout.BeginArea(new Rect(20, 15, 250, 140));
            GUILayout.Label("<b>Cachacos Traffic</b>  (WASD / flechas, Espacio = freno)", new GUIStyle(GUI.skin.label) { richText = true });
            if (monitor != null) GUILayout.Label($"Velocidad: {monitor.SpeedKmh:0} km/h");
            GUILayout.Label($"Rojo cruzado: {_red}    No ceder paso: {_yield}");
            GUILayout.Label($"Colisiones: {_collisions}    Cercanía: {_nearMisses}");
            GUILayout.Label($"Autos chocados: {_crashed}    Peatones: {_hit}");
            GUILayout.EndArea();
        }
    }
}
