using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>
    /// Pure reservation logic for an intersection. A requester ("who", usually a vehicle) asks for a connector.
    /// Rules:
    /// 1. Granted if no conflicting connector is held by someone else and no other active waiter on a conflicting
    ///    connector has higher priority (or equal priority and earlier arrival).
    /// 2. Waiters not refreshed within <see cref="WaiterTtl"/> seconds are dropped.
    /// 3. After waiting <c>deadlockTimeout</c> the waiter ignores other waiters; after 2x it ignores holders too
    ///    (protects against vehicles that died while holding a connector).
    /// Several requesters may hold the same connector (vehicles in a row).
    /// </summary>
    public sealed class IntersectionReservations
    {
        public const float WaiterTtl = 1f;

        sealed class Waiter
        {
            public int Connector;
            public int Priority;
            public float Since;
            public float LastSeen;
        }

        readonly int _count;
        readonly List<int>[] _conflicts;
        readonly int[] _occupancy;
        readonly Dictionary<object, int> _holders = new Dictionary<object, int>();
        readonly Dictionary<object, Waiter> _waiters = new Dictionary<object, Waiter>();
        readonly List<object> _scratch = new List<object>();
        readonly float _deadlockTimeout;

        public IntersectionReservations(int connectorCount, IEnumerable<Vector2Int> conflicts, float deadlockTimeout)
        {
            _count = Mathf.Max(0, connectorCount);
            _deadlockTimeout = Mathf.Max(0.1f, deadlockTimeout);
            _occupancy = new int[_count];
            _conflicts = new List<int>[_count];
            for (int i = 0; i < _count; i++) _conflicts[i] = new List<int>();
            if (conflicts == null) return;
            foreach (var c in conflicts)
            {
                if (c.x < 0 || c.y < 0 || c.x >= _count || c.y >= _count || c.x == c.y) continue;
                if (!_conflicts[c.x].Contains(c.y)) _conflicts[c.x].Add(c.y);
                if (!_conflicts[c.y].Contains(c.x)) _conflicts[c.y].Add(c.x);
            }
        }

        public int ConnectorCount => _count;

        public bool IsOccupied(int connector) => connector >= 0 && connector < _count && _occupancy[connector] > 0;

        public bool Holds(object who, out int connector) => _holders.TryGetValue(who, out connector);

        public bool Conflicts(int a, int b) => a >= 0 && a < _count && _conflicts[a].Contains(b);

        public bool TryReserve(object who, int connector, int priority, float now)
        {
            if (who == null || connector < 0 || connector >= _count) return false;

            if (_holders.TryGetValue(who, out int held))
            {
                if (held == connector) return true;
                Release(who);
            }

            PruneWaiters(now);

            if (!_waiters.TryGetValue(who, out var me))
            {
                me = new Waiter { Since = now };
                _waiters[who] = me;
            }
            me.LastSeen = now;
            me.Connector = connector;
            me.Priority = priority;

            float waited = now - me.Since;
            bool occupied = false;
            var conflicts = _conflicts[connector];
            for (int i = 0; i < conflicts.Count; i++)
                if (_occupancy[conflicts[i]] > 0) { occupied = true; break; }

            bool grant;
            if (!occupied)
            {
                grant = true;
                if (waited < _deadlockTimeout)
                {
                    foreach (var kv in _waiters)
                    {
                        if (ReferenceEquals(kv.Key, who)) continue;
                        var w = kv.Value;
                        if (w.Connector == connector || !conflicts.Contains(w.Connector)) continue;
                        if (w.Priority > priority || (w.Priority == priority && w.Since < me.Since))
                        {
                            grant = false;
                            break;
                        }
                    }
                }
            }
            else
            {
                grant = waited >= _deadlockTimeout * 2f;
            }

            if (!grant) return false;
            _holders[who] = connector;
            _occupancy[connector]++;
            _waiters.Remove(who);
            return true;
        }

        /// <summary>Releases the connector held by <paramref name="who"/> (call when leaving the connector).</summary>
        public void Release(object who)
        {
            if (who == null) return;
            if (_holders.TryGetValue(who, out int c))
            {
                _holders.Remove(who);
                _occupancy[c] = Mathf.Max(0, _occupancy[c] - 1);
            }
        }

        /// <summary>Removes a pending request (call when a waiting vehicle despawns or changes route).</summary>
        public void Cancel(object who)
        {
            if (who != null) _waiters.Remove(who);
        }

        void PruneWaiters(float now)
        {
            _scratch.Clear();
            foreach (var kv in _waiters)
                if (now - kv.Value.LastSeen > WaiterTtl) _scratch.Add(kv.Key);
            for (int i = 0; i < _scratch.Count; i++) _waiters.Remove(_scratch[i]);
        }
    }
}
