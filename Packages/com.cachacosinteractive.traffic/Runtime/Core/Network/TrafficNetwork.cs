using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>
    /// Optional root object for a lane network. Assigns the active <see cref="TrafficSettings"/> and provides
    /// network-wide editor actions (auto-connect, validate). Lanes may live anywhere in the scene.
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Traffic Network")]
    [DisallowMultipleComponent]
    public class TrafficNetwork : MonoBehaviour
    {
        [Tooltip("Ajustes globales (capas, LOD). Vacío = ajustes por defecto.")]
        public TrafficSettings settings;

        void OnEnable()
        {
            if (settings != null) TrafficSettings.Active = settings;
        }

        /// <summary>Lanes under this object (including inactive).</summary>
        public List<TrafficLane> GetLanes() => new List<TrafficLane>(GetComponentsInChildren<TrafficLane>(true));

        public int AutoConnect(float tolerance = 1.5f, float maxAngle = 60f) =>
            LaneAutoConnector.ConnectAll(GetLanes(), tolerance, maxAngle);

        public List<string> Validate() => NetworkValidator.Validate(GetLanes());
    }
}
