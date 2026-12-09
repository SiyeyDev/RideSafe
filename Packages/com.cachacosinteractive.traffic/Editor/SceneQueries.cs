using System.Collections.Generic;
using CachacosInteractive.Traffic.Pedestrians;
using UnityEngine;

namespace CachacosInteractive.Traffic.Editor
{
    /// <summary>Editor-time lookups of traffic components in the open scenes (runtime registries are play-mode only).</summary>
    public static class SceneQueries
    {
        public static List<TrafficLane> AllLanes() =>
            new List<TrafficLane>(Object.FindObjectsByType<TrafficLane>(FindObjectsInactive.Exclude, FindObjectsSortMode.None));

        public static List<WalkPath> AllWalkPaths() =>
            new List<WalkPath>(Object.FindObjectsByType<WalkPath>(FindObjectsInactive.Exclude, FindObjectsSortMode.None));

        public static List<Intersection> AllIntersections() =>
            new List<Intersection>(Object.FindObjectsByType<Intersection>(FindObjectsInactive.Exclude, FindObjectsSortMode.None));

        public static List<Crosswalk> AllCrosswalks() =>
            new List<Crosswalk>(Object.FindObjectsByType<Crosswalk>(FindObjectsInactive.Exclude, FindObjectsSortMode.None));
    }
}
