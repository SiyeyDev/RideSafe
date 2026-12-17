using System.Collections.Generic;
using UnityEngine;

namespace RideSafe.Module01
{
    /// <summary>Una estación del recorrido con los elementos que presenta.</summary>
    [CreateAssetMenu(fileName = "SO_Zone", menuName = "RideSafe/Module 01/Zone")]
    public class ZoneSO : ScriptableObject
    {
        [Tooltip("Id estable. Coincide con el nombre del ancla en la escena.")]
        [SerializeField] private string _zoneId;

        [Tooltip("Clave de localización del título de la zona.")]
        [SerializeField] private string _titleKey;

        [SerializeField] private List<SafetyItemSO> _items = new List<SafetyItemSO>();

        public string ZoneId => string.IsNullOrWhiteSpace(_zoneId) ? string.Empty : _zoneId.Trim();
        public string TitleKey => _titleKey;
        public IReadOnlyList<SafetyItemSO> Items => _items;

        /// <summary>
        /// La zona tal como se recorre con ese vehículo: sin lo que solo aparece con otro (ver
        /// <see cref="SafetyItemSO.AppliesTo"/>). Si todo aplica es la misma zona; si no, una copia
        /// en memoria que quien la pide tiene que destruir.
        /// </summary>
        public ZoneSO ForVehicle(string vehicleContextValue)
        {
            bool allApply = true;
            foreach (SafetyItemSO item in _items)
                allApply &= item == null || item.AppliesTo(vehicleContextValue);
            if (allApply)
                return this;

            ZoneSO view = CreateInstance<ZoneSO>();
            view.name = name + " (" + vehicleContextValue + ")";
            view._zoneId = _zoneId;
            view._titleKey = _titleKey;
            foreach (SafetyItemSO item in _items)
                if (item != null && item.AppliesTo(vehicleContextValue))
                    view._items.Add(item);
            return view;
        }

        /// <summary>Solo para tests.</summary>
        // De qué zona viene cada elemento de una zona fundida: su entidad en la escena se llama
        // module01.{esa zona}.{elemento}. Vacío en las zonas normales.
        [System.NonSerialized] private List<ZoneSO> _origins = new List<ZoneSO>();

        /// <summary>La primera de las zonas que se fundieron en esta, o ella misma.</summary>
        public ZoneSO Primary => _origins.Count > 0 ? _origins[0] : this;

        /// <summary>La zona cuyo id nombra la entidad del elemento <paramref name="index"/>.</summary>
        public string EntityZoneId(int index) => index < _origins.Count ? _origins[index].ZoneId : ZoneId;

        /// <summary>
        /// Las zonas del vehículo en una sola (reunión 09-12: «mostrar todos los círculos de una vez»).
        /// Toma id y título de la primera; con una sola zona, devuelve esa misma.
        /// </summary>
        public static ZoneSO Merge(IReadOnlyList<ZoneSO> zones)
        {
            if (zones.Count == 1)
                return zones[0];
            ZoneSO merged = CreateInstance<ZoneSO>();
            merged.name = "SO_Zone_merged";
            merged._zoneId = zones[0]._zoneId;
            merged._titleKey = zones[0]._titleKey;
            foreach (ZoneSO zone in zones)
                foreach (SafetyItemSO item in zone._items)
                {
                    merged._items.Add(item);
                    merged._origins.Add(zone);
                }
            return merged;
        }

        public void ConfigureForTests(string zoneId, string titleKey, IEnumerable<SafetyItemSO> items)
        {
            _zoneId = zoneId;
            _titleKey = titleKey;
            _items = new List<SafetyItemSO>(items);
        }
    }
}
