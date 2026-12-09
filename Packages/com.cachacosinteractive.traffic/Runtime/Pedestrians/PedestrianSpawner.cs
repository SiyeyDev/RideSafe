using System;
using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic.Pedestrians
{
    /// <summary>
    /// Keeps a population of pedestrians on the walk paths around the <see cref="TrafficObserver"/>s (out of view),
    /// pooling them when far away. Never spawns on crosswalks. Empty prefab list = procedural mannequin (Defaults module).
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Pedestrian Spawner")]
    public class PedestrianSpawner : MonoBehaviour
    {
        [Serializable]
        public class WeightedPrefab
        {
            [Tooltip("Prefab con Pedestrian (+ Rigidbody, Collider). Pivote en los pies, +Z adelante.")]
            public GameObject prefab;
            [Min(0f)] public float weight = 1f;
        }

        [Tooltip("Prefabs de peatones. Vacío = maniquí procedural por defecto.")]
        public List<WeightedPrefab> prefabs = new List<WeightedPrefab>();

        [Tooltip("Tramos donde pueden aparecer. Vacío = todos (excepto cruces).")]
        public List<WalkPath> paths = new List<WalkPath>();

        [Header("Población")]
        [Min(0)] public int maxPedestrians = 30;
        [Min(0)] public int initialPedestrians = 20;
        [Min(0.05f)] public float spawnInterval = 0.5f;
        [Min(1)] public int attemptsPerInterval = 4;

        [Header("Distancias al observador")]
        [Min(0f)] public float minSpawnRadius = 25f;
        [Min(1f)] public float maxSpawnRadius = 90f;
        [Min(1f)] public float despawnRadius = 110f;

        public static Func<GameObject> DefaultPrefabProvider;

        readonly List<Pedestrian> _active = new List<Pedestrian>();
        readonly Dictionary<GameObject, Stack<Pedestrian>> _pool = new Dictionary<GameObject, Stack<Pedestrian>>();
        readonly Dictionary<Pedestrian, GameObject> _origin = new Dictionary<Pedestrian, GameObject>();
        readonly List<WalkPath> _candidates = new List<WalkPath>();
        float _timer;
        bool _initialDone;
        bool _warned;

        public IReadOnlyList<Pedestrian> ActivePedestrians => _active;

        void Update()
        {
            Compat.RemoveDestroyed(_active);
            if (!_initialDone)
            {
                if (!Collect()) return;
                _initialDone = true;
                int target = Mathf.Min(initialPedestrians, maxPedestrians);
                for (int i = 0; i < target * 6 && _active.Count < target; i++) TrySpawn(true);
            }

            _timer += Time.deltaTime;
            if (_timer < spawnInterval) return;
            _timer = 0f;

            DespawnFar();
            if (_active.Count >= maxPedestrians || !Collect()) return;
            for (int i = 0; i < attemptsPerInterval && _active.Count < maxPedestrians; i++) TrySpawn(false);
        }

        bool Collect()
        {
            _candidates.Clear();
            var source = paths.Count > 0 ? (IReadOnlyList<WalkPath>)paths : WalkPath.All;
            foreach (var w in source)
                if (w != null && w.isActiveAndEnabled && !w.IsCrosswalk && w.Length > 2f) _candidates.Add(w);
            return _candidates.Count > 0;
        }

        void DespawnFar()
        {
            if (!TrafficObserver.HasAny) return;
            float r2 = despawnRadius * despawnRadius;
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                var p = _active[i];
                if (p == null || p.State == PedestrianState.Fallen || p.State == PedestrianState.Crossing) continue;
                if (TrafficObserver.NearestSqrDistance(p.transform.position) > r2 && !TrafficObserver.AnyCanSee(p.transform.position, 1f))
                    Return(p);
            }
        }

        bool TrySpawn(bool initial)
        {
            float total = 0f;
            foreach (var w in _candidates) total += w.Length;
            float r = UnityEngine.Random.value * total;
            WalkPath path = _candidates[_candidates.Count - 1];
            foreach (var w in _candidates)
            {
                r -= w.Length;
                if (r <= 0f) { path = w; break; }
            }

            float d = UnityEngine.Random.Range(0.5f, Mathf.Max(0.6f, path.Length - 0.5f));
            path.Path.Sample(d, out var pos, out _);
            if (TrafficObserver.HasAny)
            {
                float dist = Mathf.Sqrt(TrafficObserver.NearestSqrDistance(pos));
                if (dist > maxSpawnRadius) return false;
                if (!initial && (dist < minSpawnRadius || TrafficObserver.AnyCanSee(pos, 1f))) return false;
            }

            var prefab = PickPrefab();
            if (prefab == null) return false;
            var ped = GetInstance(prefab);
            if (ped == null) return false;
            ped.Place(path, d, UnityEngine.Random.value > 0.5f);
            _active.Add(ped);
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
            if (fallback == null && !_warned)
            {
                _warned = true;
                Debug.LogWarning("[Cachacos Traffic] PedestrianSpawner has no prefabs and no default provider.", this);
            }
            return fallback;
        }

        Pedestrian GetInstance(GameObject prefab)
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
            if (!go.TryGetComponent(out Pedestrian ped))
            {
                Debug.LogError($"[Cachacos Traffic] Prefab '{prefab.name}' has no Pedestrian component.", prefab);
                Destroy(go);
                return null;
            }
            go.SetActive(true);
            ped.DespawnRequested += Return;
            _origin[ped] = prefab;
            return ped;
        }

        void Return(Pedestrian p)
        {
            if (p == null) return;
            _active.Remove(p);
            if (p.UsedPhysicsFall || p.State == PedestrianState.Fallen || !_origin.TryGetValue(p, out var prefab))
            {
                Destroy(p.gameObject);
                return;
            }
            p.ResetForReuse();
            p.gameObject.SetActive(false);
            if (!_pool.TryGetValue(prefab, out var stack)) _pool[prefab] = stack = new Stack<Pedestrian>();
            stack.Push(p);
        }
    }
}
