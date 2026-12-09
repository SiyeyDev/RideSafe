using UnityEngine;

namespace RideSafe.Module02
{
    public enum RideAxis { None, LeftTrigger, LeftGrip, RightTrigger, RightGrip }

    public enum RideButton { None, LeftPrimary, LeftSecondary, RightPrimary, RightSecondary }

    /// <summary>Qué control físico hace cada acción de conducción (D-04, provisional). None = sin asignar.</summary>
    [CreateAssetMenu(menuName = "RideSafe/Module 02/Ride Input Map")]
    public class RideInputMapSO : ScriptableObject
    {
        public RideAxis Throttle = RideAxis.RightGrip;
        public RideAxis FrontBrake = RideAxis.RightTrigger;
        public RideAxis RearBrake = RideAxis.LeftTrigger;
        public RideButton Activation = RideButton.None;
        public RideButton Pause = RideButton.None;
        public RideButton Recenter = RideButton.None;

        /// <summary>Los tres ejes asignados y sin repetir control.</summary>
        public bool IsValid =>
            Throttle != RideAxis.None && FrontBrake != RideAxis.None && RearBrake != RideAxis.None
            && Throttle != FrontBrake && Throttle != RearBrake && FrontBrake != RearBrake;
    }
}
