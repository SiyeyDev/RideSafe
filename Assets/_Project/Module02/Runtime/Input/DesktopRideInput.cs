using UnityEngine;

namespace RideSafe.Module02
{
    /// <summary>Entrada simulada para PC y tests. Quien la usa asigna los valores; no lee ningún dispositivo.</summary>
    public class DesktopRideInput : MonoBehaviour, IRideInput
    {
        public RideInputState Values;

        public RideInputState Current => Values.Sanitized();
    }
}
