using RideSafe.Riding;
using UnityEngine;

namespace RideSafe.Module02.AutoHand
{
    /// <summary>La bici de <see cref="RideRigSpike"/> vista como <see cref="IRideVehicle"/>.</summary>
    [RequireComponent(typeof(RideRigSpike))]
    public class RideRigVehicle : MonoBehaviour, IRideVehicle
    {
        private RideRigSpike _rig;

        private RideRigSpike Rig => _rig != null ? _rig : _rig = GetComponent<RideRigSpike>();

        public float Speed => Rig.Speed;
        public Pose Pose => Rig.Pose;
        public float FrontBrake => Rig.Input.FrontBrake;
        public float RearBrake => Rig.Input.RearBrake;
        public bool IsRiding => Rig.IsRiding;

        public void PlaceAt(Pose pose) => Rig.MoveTo(pose.position, pose.rotation.eulerAngles.y);
    }
}
