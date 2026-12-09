namespace CachacosInteractive.Traffic
{
    /// <summary>State of one signal group. Vehicle groups use Red/Yellow/Green, pedestrian groups use the Ped* values.</summary>
    public enum SignalState
    {
        Red = 0,
        Yellow = 1,
        Green = 2,
        PedWalk = 3,
        PedFlashing = 4,
        PedDontWalk = 5
    }

    public static class SignalStateExtensions
    {
        /// <summary>True when a vehicle may enter (Green). Yellow is decided by the vehicle (dilemma zone).</summary>
        public static bool IsVehicleGo(this SignalState s) => s == SignalState.Green;

        /// <summary>True for states that forbid vehicles (Red) — used by red light detection.</summary>
        public static bool IsVehicleStop(this SignalState s) => s == SignalState.Red;

        /// <summary>True when pedestrians may start crossing.</summary>
        public static bool IsPedestrianGo(this SignalState s) => s == SignalState.PedWalk || s == SignalState.Green;
    }
}
