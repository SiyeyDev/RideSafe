using System;
using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>What the player collided with / passed close to.</summary>
    public enum TrafficTargetKind
    {
        Vehicle,
        Pedestrian,
        Other
    }

    /// <summary>Player crossed a stop line while its signal was red (or yellow if configured).</summary>
    [Serializable]
    public struct RedLightViolationInfo
    {
        public GameObject driver;
        public TrafficLane lane;
        public SignalController signal;
        public SignalState state;
        public Vector3 position;
        public float speedKmh;
        public float time;
    }

    /// <summary>Player entered a crosswalk while pedestrians were crossing it.</summary>
    [Serializable]
    public struct FailedToYieldInfo
    {
        public GameObject driver;
        /// <summary>The crosswalk GameObject (component type lives in the Pedestrians assembly).</summary>
        public GameObject crosswalk;
        public int pedestriansCrossing;
        public Vector3 position;
        public float speedKmh;
        public float time;
    }

    /// <summary>Player collided with something.</summary>
    [Serializable]
    public struct TrafficCollisionInfo
    {
        public GameObject driver;
        public GameObject other;
        public TrafficTargetKind kind;
        public float relativeSpeedKmh;
        public float impulse;
        public Vector3 position;
        public float time;
    }

    /// <summary>Player passed dangerously close to a vehicle or pedestrian without touching it.</summary>
    [Serializable]
    public struct NearMissInfo
    {
        public GameObject driver;
        public GameObject other;
        public TrafficTargetKind kind;
        public float distance;
        public float speedKmh;
        public Vector3 position;
        public float time;
    }

    /// <summary>An AI vehicle was hit and switched to physics.</summary>
    [Serializable]
    public struct VehicleCrashedInfo
    {
        public GameObject vehicle;
        public GameObject other;
        public float relativeSpeedKmh;
        public Vector3 position;
        public float time;
    }

    /// <summary>A pedestrian was hit and fell.</summary>
    [Serializable]
    public struct PedestrianHitInfo
    {
        public GameObject pedestrian;
        public GameObject other;
        public float relativeSpeedKmh;
        public Vector3 position;
        public float time;
    }
}
