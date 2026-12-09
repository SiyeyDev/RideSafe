using UnityEngine;

namespace RideSafe.Module02.AutoHand
{
    /// <summary>
    /// Cuerpo de la bici que ven los carros para frenar. Es cinemático y solo existe conduciendo, así que nunca
    /// empuja al jugador de Auto Hand.
    /// </summary>
    public class RiderObstacle : MonoBehaviour
    {
        [SerializeField] private RidingModeSwitch _mode;
        [SerializeField] private Collider _body;

        private void Update() => _body.enabled = _mode.IsRiding;
    }
}
