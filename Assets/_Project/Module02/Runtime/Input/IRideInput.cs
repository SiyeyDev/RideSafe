namespace RideSafe.Module02
{
    /// <summary>Entrada de conducción. La lógica del vehículo solo conoce esto, nunca Auto Hand ni OpenXR.</summary>
    public interface IRideInput
    {
        RideInputState Current { get; }
    }
}
