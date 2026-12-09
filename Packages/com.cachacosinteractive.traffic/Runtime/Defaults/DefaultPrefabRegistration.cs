using CachacosInteractive.Traffic.Pedestrians;
using CachacosInteractive.Traffic.Vehicles;
using UnityEngine;

namespace CachacosInteractive.Traffic.Defaults
{
    /// <summary>
    /// Registers the procedural default car and pedestrian as fallback prefabs for spawners with empty prefab lists.
    /// Runs automatically; set the providers to null yourself if you want empty spawners to do nothing.
    /// </summary>
    public static class DefaultPrefabRegistration
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        public static void Register()
        {
            VehicleSpawner.DefaultPrefabProvider ??= () => DefaultVehicleFactory.Template;
            PedestrianSpawner.DefaultPrefabProvider ??= () => DefaultPedestrianFactory.Template;
        }
    }
}
