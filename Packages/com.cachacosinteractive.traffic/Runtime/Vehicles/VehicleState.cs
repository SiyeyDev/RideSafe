namespace CachacosInteractive.Traffic.Vehicles
{
    public enum VehicleState
    {
        /// <summary>Moving normally.</summary>
        Driving,
        /// <summary>Stopped or slow behind another vehicle/obstacle.</summary>
        Queued,
        /// <summary>Stopped at a red/yellow light.</summary>
        WaitingSignal,
        /// <summary>Waiting for the intersection to grant its turn.</summary>
        WaitingIntersection,
        /// <summary>Stopped before a crosswalk with pedestrians.</summary>
        WaitingPedestrians,
        /// <summary>Hit by a physics body; now a regular rigidbody.</summary>
        Crashed
    }

    public enum TurnSignal
    {
        None,
        Left,
        Right,
        Hazard
    }
}
