using System;
using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic.Vehicles
{
    /// <summary>
    /// Keeps a population of AI vehicles around the <see cref="TrafficObserver"/>s. Vehicles appear out of view inside a
    /// ring around the observer and are pooled when they get too far away and nobody sees them.
    /// With no observer in the scene, vehicles spawn anywhere on the network and are never removed by distance.
    /// With an empty prefab list a procedural default car is used (Defaults module).
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Vehicle Spawner")]
    public class VehicleSpawner : MonoBehaviour
    {
        [Serializable]
        public class WeightedPrefab
        {
            [Tooltip("Prefab con TrafficVehicle + Rigidbody + Collider (pivote abajo al centro, +Z adelante).")]
            public GameObject prefab;
            [Min(0f)] public float weight = 1f;
        }

        [Tooltip("Prefabs de vehículos con su peso de aparición. Vacío = auto procedural por defecto.")]
        public List<WeightedPrefab> prefabs = new List<WeightedPrefab>();

        [Tooltip("Carriles donde pueden aparecer. Vacío = todos los carriles (excepto conectores).")]
        public List<TrafficLane> lanes = new List<TrafficLane>();

        [Header("Población")]
        [Min(0)] public int maxVehicles = 25;
        [Tooltip("Vehículos creados al iniciar (pueden aparecer a la vista).")]
        [Min(0)] public int initialVehicles = 15;
        [Tooltip("Segundos entre intentos de aparición.")]
        [Min(0.05f)] public float spawnInterval = 0.5f;
        [Min(1)] public int attemptsPerInterval = 4;
        [Tooltip("Espacio libre requerido delante y detrás en el carril (m).")]
        [Min(2f)] public float minSpawnGap = 10f;

        [Header("Distancias al observador")]
        [Min(0f)] public float minSpawnRadius = 40f;
        [Min(1f)] public float maxSpawnRadius = 160f;
        [Min(1f)] public float despawnRadius = 200f;

        /// <summary>Provider used when <see cref="prefabs"/> is empty (set by the Defaults module).</summary>
        public static Func<GameObject> DefaultPrefabProvider;

        readonly List<TrafficVehicle> _active = new List<TrafficVehicle>();
        readonly Dictionary<GameObject, Stack<TrafficVehicle>> _pool = new Dictionary<GameObject, Stack<TrafficVehicle>>();
        readonly Dictionary<TrafficVehicle, GameObject> _origin = new Dictionary<TrafficVehicle, GameObject>();
        readonly List<TrafficLane> _candidates = new List<TrafficLane>();
        float _timer;
        bool _initialDone;
        bool _warnedNoPrefab;

        public IReadOnlyList<TrafficVehicle> ActiveVehicles => _active;

        void Update()
        {
            Compat.RemoveDestroyed(_active);
            if (!_initialDone)
            {
                if (!CollectLanes()) return;
                _initialDone = true;
                int target = Mathf.Min(initialVehicles, maxVehicles);
                for (int i = 0; i < target * 6 && _active.Count < target; i++) TrySpawn(true);
            }

            _timer += Time.deltaTime;
            if (_timer < spawnInterval) return;
            _timer = 0f;

            DespawnFar();
            if (_active.Count >= maxVehicles || !CollectLanes()) return;
            for (int i = 0; i < attemptsPerInterval && _active.Count < maxVehicles; i++) TrySpawn(false);
        }

        bool CollectLanes()
        {
            _candidates.Clear();
            var source = lanes.Count > 0 ? (IReadOnlyList<TrafficLane>)lanes : TrafficLane.All;
            foreach (var l in source)
                if (l != null && l.isActiveAndEnabled && !l.isConnector && l.Length > 8f) _candidates.Add(l);
            return _candidates.Count > 0;
        }

        void DespawnFar()
        {
            if (!TrafficObserver.HasAny) return;
            float r2 = despawnRadius * despawnRadius;
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                var v = _active[i];
                if (v == null || v.State == VehicleState.Crashed) continue;
                if (TrafficObserver.NearestSqrDistance(v.transform.position) > r2 && !TrafficObserver.AnyCanSee(v.transform.position, v.Length))
                    Return(v);
            }
        }

        bool TrySpawn(bool initial)
        {
            float totalLen = 0f;
            foreach (var l in _candidates) totalLen += l.Length;
            float r = UnityEngine.Random.value * totalLen;
            TrafficLane lane = _candidates[_candidates.Count - 1];
            foreach (var l in _candidates)
            {
                r -= l.Length;
                if (r <= 0f) { lane = l; break; }
            }

            float margin = lane.stopLine != null && lane.stopLine.enabled ? 8f : 3f;
            if (lane.Length < margin + 4f) return false;
            float d = UnityEngine.Random.Range(3f, lane.Length - margin);
            lane.Path.Sample(d, out var pos, out _);

            if (TrafficObserver.HasAny)
            {
                float dist = Mathf.Sqrt(TrafficObserver.NearestSqrDistance(pos));
                if (dist > maxSpawnRadius) return false;
                if (!initial && (dist < minSpawnRadius || TrafficObserver.AnyCanSee(pos, 4f))) return false;
                if (initial && dist < 8f) return false;
            }
            if (!lane.IsSpaceFree(d - minSpawnGap, d + minSpawnGap)) return false;

            var prefab = PickPrefab();
            if (prefab == null) return false;
            var v = GetInstance(prefab);
            if (v == null) return false;
            v.Place(lane, d, initial ? lane.SpeedLimitMs * 0.5f : lane.SpeedLimitMs * 0.7f);
            _active.Add(v);
            return true;
        }

        GameObject PickPrefab()
        {
            float total = 0f;
            foreach (var p in prefabs) if (p != null && p.prefab != null) total += p.weight;
            if (total > 0f)
            {
                float r = UnityEngine.Random.value * total;
                foreach (var p in prefabs)
                {
                    if (p == null || p.prefab == null) continue;
                    r -= p.weight;
                    if (r <= 0f) return p.prefab;
                }
            }
            var fallback = DefaultPrefabProvider?.Invoke();
            if (fallback == null && !_warnedNoPrefab)
            {
                _warnedNoPrefab = true;
                Debug.LogWarning("[Cachacos Traffic] VehicleSpawner has no prefabs and no default provider.", this);
            }
            return fallback;
        }

        TrafficVehicle GetInstance(GameObject prefab)
        {
            if (_pool.TryGetValue(prefab, out var stack))
            {
                while (stack.Count > 0)
                {
                    var pooled = stack.Pop();
                    if (pooled == null) continue;
                    pooled.gameObject.SetActive(true);
                    return pooled;
                }
            }

            var go = Instantiate(prefab, transform);
            go.name = prefab.name;
            go.hideFlags = HideFlags.None;
            if (!go.TryGetComponent(out TrafficVehicle v))
            {
                Debug.LogError($"[Cachacos Traffic] Prefab '{prefab.name}' has no TrafficVehicle component.", prefab);
                Destroy(go);
                return null;
            }
            go.SetActive(true);
            v.DespawnRequested += Return;
            _origin[v] = prefab;
            return v;
        }

        void Return(TrafficVehicle v)
        {
            if (v == null) return;
            _active.Remove(v);
            v.ResetForReuse();
            v.gameObject.SetActive(false);
            if (_origin.TryGetValue(v, out var prefab))
            {
                if (!_pool.TryGetValue(prefab, out var stack)) _pool[prefab] = stack = new Stack<TrafficVehicle>();
                stack.Push(v);
            }
            else Destroy(v.gameObject);
        }
    }
}
