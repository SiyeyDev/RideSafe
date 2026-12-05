using UnityEngine;

namespace RideSafe.Tutorial.AutoHand
{
    /// <summary>
    /// <see cref="IHapticFeedback"/> over AutoHand's controller links and nothing else (review 24-11,
    /// T6d). Module 1 runs in a scene without <see cref="AutoHandTutorialInputService"/>; this vibrates
    /// the same controller that service would, without registering as tutorial input.
    /// </summary>
    [AddComponentMenu("RideSafe/Tutorial/AutoHand Haptic Feedback")]
    [DisallowMultipleComponent]
    public sealed class AutoHandHapticFeedback : MonoBehaviour, IHapticFeedback
    {
        public bool TryPulse(XRNodeRole hand, float amplitude, float seconds)
        {
            Autohand.Demo.XRHandControllerLink link = AutoHandControlMap.LinkFor(hand);
            if (link == null)
                return false;
            link.TryHapticImpulse(seconds, amplitude);
            return true;
        }
    }
}
