using Autohand;
using TMPro;
using UnityEngine;

namespace RideSafe.Module02.AutoHand
{
    /// <summary>E-bike que ve el usuario: gira la horquilla, rueda las llantas, sujeta las manos y muestra la velocidad.</summary>
    public class RideBikeView : MonoBehaviour
    {
        private const float MaxForkAngle = 35f;
        private const float WheelRadius = 0.37f;
        private const float GripRadius = 0.02f;
        private const float FingerBend = 0.75f;
        private const float RestDistance = 0.15f;
        /// <summary>Eje de la dirección en el espacio del modelo, cuyo frente es -X.</summary>
        private static readonly Vector3 SteeringAxis = new Vector3(0.34f, 0.94f, 0f);

        private static readonly Vector3 PalmDirection = new Vector3(0f, -0.85f, 0.5f);
        private static readonly Vector3 FingersDirection = new Vector3(0f, 0.5f, 0.85f);

        [SerializeField] private Transform _fork;
        [SerializeField] private Transform[] _wheels;
        [SerializeField] private Transform _leftGrip;
        [SerializeField] private Transform _rightGrip;
        [SerializeField] private TMP_Text _speedLabel;

        private int _shownKmh = -1;

        public Transform LeftGrip => _leftGrip;
        public Transform RightGrip => _rightGrip;

        /// <summary>Centro del manubrio recto, en mundo.</summary>
        public Vector3 StraightGrips
        {
            get
            {
                Quaternion turned = _fork.localRotation;
                _fork.localRotation = Quaternion.identity;
                Vector3 center = (_leftGrip.position + _rightGrip.position) * 0.5f;
                _fork.localRotation = turned;
                return center;
            }
        }

        public void Show(float steering, float speed, float deltaTime)
        {
            _fork.localRotation = Quaternion.AngleAxis(steering * MaxForkAngle, SteeringAxis);
            foreach (Transform wheel in _wheels)
                wheel.Rotate(0f, 0f, speed * deltaTime / WheelRadius * Mathf.Rad2Deg, Space.Self);

            int kmh = Mathf.RoundToInt(speed * 3.6f);
            if (kmh == _shownKmh)
                return;
            _shownKmh = kmh;
            _speedLabel.SetText("{0}", kmh);
        }

        /// <summary>Antes de conducir la mano sigue a su mando, y al acercarla al puño se apoya en él.</summary>
        public void Reach(Hand hand, Transform grip)
        {
            hand.transform.SetPositionAndRotation(hand.follow.position, hand.follow.rotation);
            if (Vector3.Distance(hand.palmTransform.position, grip.position) <= RestDistance)
                Hold(hand, grip);
        }

        /// <summary>
        /// Mano fija en el puño: la palma apoya hacia abajo y los dedos rodean por delante. En Auto Hand el
        /// forward de la palma sale de ella y su up va hacia los dedos. El puño mira al frente de la bici.
        /// </summary>
        public void Hold(Hand hand, Transform grip)
        {
            Transform palm = hand.palmTransform;
            Quaternion onGrip = grip.rotation * Quaternion.LookRotation(PalmDirection, FingersDirection);
            hand.transform.rotation = onGrip * Quaternion.Inverse(palm.rotation) * hand.transform.rotation;
            hand.transform.position += grip.position - (palm.position + palm.forward * GripRadius);
            foreach (Finger finger in hand.fingers)
                finger.SetFingerBend(FingerBend);
        }
    }
}
