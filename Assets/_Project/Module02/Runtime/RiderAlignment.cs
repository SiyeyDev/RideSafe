using UnityEngine;

namespace RideSafe.Module02
{
    /// <summary>
    /// Calcula dónde va el rig para que el usuario quede mirando al frente del vehículo y con las manos
    /// en los puños, mire hacia donde mire en la habitación.
    /// </summary>
    public static class RiderAlignment
    {
        private const float MinHandSpan = 0.2f;
        private const float MaxHandsToLookAngle = 60f;
        private const float ReachWithoutHands = 0.45f;
        private const float EyesAboveGrips = 0.5f;
        private const float MinLift = -0.15f;
        private const float MaxLift = 0.5f;

        /// <param name="grips">Centro del manubrio recto, en mundo.</param>
        public static Pose RigPose(Pose rig, Pose head, Vector3 left, Vector3 right, bool handsTracked, Pose vehicle, Vector3 grips)
        {
            Vector3 look = Flat(head.forward);
            Vector3 acrossHands = Flat(right - left);
            Vector3 handsForward = Vector3.Cross(acrossHands, Vector3.up);
            // Manos cruzadas, juntas o a un lado no son un manubrio: entonces manda la mirada.
            bool holdingBar = handsTracked && acrossHands.magnitude >= MinHandSpan
                              && Vector3.Angle(handsForward, look) <= MaxHandsToLookAngle;

            Vector3 facing = holdingBar ? handsForward : look;
            Vector3 anchor = holdingBar ? (left + right) * 0.5f : head.position + look.normalized * ReachWithoutHands;
            Quaternion turn = Quaternion.Euler(0f, Vector3.SignedAngle(facing, Flat(vehicle.forward), Vector3.up), 0f);
            Vector3 position = grips - turn * (anchor - rig.position);

            // Sentado, el manubrio queda más alto que las manos, casi a la altura de los ojos: se sube al usuario, con límite.
            float gripHeight = grips.y - vehicle.position.y;
            float lift = holdingBar
                ? gripHeight - (anchor.y - rig.position.y)
                : Mathf.Max(0f, gripHeight + EyesAboveGrips - (head.position.y - rig.position.y));
            position.y = vehicle.position.y + Mathf.Clamp(lift, MinLift, MaxLift);
            return new Pose(position, turn * rig.rotation);
        }

        private static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
