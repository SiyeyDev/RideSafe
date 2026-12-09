namespace RideSafe.Module02
{
    /// <summary>Lo que el mapa necesita leer de los mandos, sin saber de dónde sale.</summary>
    public interface IRideControls
    {
        float Read(RideAxis axis);
        bool IsPressed(RideButton button);
        bool LeftTracked { get; }
        bool RightTracked { get; }
    }

    /// <summary>Aplica el mapa a los mandos y entrega la muestra lista para conducir.</summary>
    public static class RideInputMapper
    {
        public static RideInputState Map(RideInputMapSO map, IRideControls controls, float steering) =>
            new RideInputState
            {
                Steering = steering,
                Throttle = Read(controls, map.Throttle),
                FrontBrake = Read(controls, map.FrontBrake),
                RearBrake = Read(controls, map.RearBrake),
                ActivationPressed = IsPressed(controls, map.Activation),
                PausePressed = IsPressed(controls, map.Pause),
                RecenterPressed = IsPressed(controls, map.Recenter),
                LeftTracked = controls.LeftTracked,
                RightTracked = controls.RightTracked,
                MappingValid = map.IsValid
            }.Sanitized();

        // Auto Hand convierte algunos «none» en trigger: lo que no está asignado no se llega a preguntar.
        private static float Read(IRideControls controls, RideAxis axis) =>
            axis == RideAxis.None ? 0f : controls.Read(axis);

        private static bool IsPressed(IRideControls controls, RideButton button) =>
            button != RideButton.None && controls.IsPressed(button);
    }
}
