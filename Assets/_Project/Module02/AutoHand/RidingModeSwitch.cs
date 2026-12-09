using System;
using System.Collections.Generic;
using Autohand;
using Autohand.Demo;
using UnityEngine;

namespace RideSafe.Module02.AutoHand
{
    /// <summary>
    /// Apaga en el XRPlayer lo que compite con conducir (locomoción, giro, teleport, agarre, puntero de UI y
    /// física de manos) y al salir deja cada cosa como estaba. No cambia bindings: los
    /// <see cref="XRHandControllerLink"/> se desactivan, pero sus ejes se siguen pudiendo leer.
    /// </summary>
    public class RidingModeSwitch : MonoBehaviour
    {
        [SerializeField] private AutoHandPlayer _player;

        private readonly List<Action> _restore = new List<Action>();
        private float _mountedHeight;

        public bool IsRiding { get; private set; }

        private Transform Rig => _player.transform.parent;

        private void OnDisable() => Exit();

        public void Enter()
        {
            if (IsRiding)
                return;
            IsRiding = true;
            _mountedHeight = Rig.position.y;

            CancelOngoingActions();
            TurnOff<XRHandControllerLink>();
            TurnOff<XRHandPlayerControllerLink>();
            TurnOff<XRTeleporterLink>();
            TurnOff<XRHandPointGrabLink>();
            TurnOff<HandTeleportGuard>();
            foreach (HandCanvasPointer pointer in Rig.GetComponentsInChildren<HandCanvasPointer>(true))
                Hide(pointer.gameObject);
            StopPlayer();
            StopHand(_player.handLeft);
            StopHand(_player.handRight);
        }

        public void Exit()
        {
            if (!IsRiding)
                return;
            IsRiding = false;
            for (int i = _restore.Count - 1; i >= 0; i--)
                _restore[i]();
            _restore.Clear();
            if (_player != null)
                SyncPlayerUnderHead();
        }

        private void CancelOngoingActions()
        {
            _player.handLeft.ForceReleaseGrab();
            _player.handRight.ForceReleaseGrab();
            foreach (Teleporter teleporter in Rig.GetComponentsInChildren<Teleporter>())
                teleporter.CancelTeleport();
            foreach (HandDistanceGrabber grabber in Rig.GetComponentsInChildren<HandDistanceGrabber>())
                grabber.StopPointing();
        }

        private void TurnOff<T>() where T : Behaviour
        {
            foreach (T component in Rig.GetComponentsInChildren<T>(true))
            {
                bool wasEnabled = component.enabled;
                component.enabled = false;
                _restore.Add(() => { if (component != null) component.enabled = wasEnabled; });
            }
        }

        private void Hide(GameObject target)
        {
            bool wasActive = target.activeSelf;
            target.SetActive(false);
            _restore.Add(() => { if (target != null) target.SetActive(wasActive); });
        }

        private void StopPlayer()
        {
            AutoHandPlayer player = _player;
            bool usedMovement = player.useMovement;
            player.useMovement = false;
            _restore.Add(() => { if (player != null) player.useMovement = usedMovement; });
            Freeze(player.body);
        }

        private void StopHand(Hand hand)
        {
            bool moved = hand.enableMovement;
            hand.enableMovement = false;
            _restore.Add(() => { if (hand != null) hand.enableMovement = moved; });
            Freeze(hand.body);
        }

        private void Freeze(Rigidbody body)
        {
            bool wasKinematic = body.isKinematic, usedGravity = body.useGravity;
            if (!wasKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
            body.isKinematic = true;
            body.useGravity = false;
            _restore.Add(() =>
            {
                if (body == null)
                    return;
                body.isKinematic = wasKinematic;
                body.useGravity = usedGravity;
            });
        }

        /// <summary>
        /// Auto Hand guarda su última posición y no vio el recorrido: sin esto, al bajar saltaría la vista.
        /// Pone el cuerpo bajo la cabeza y deja que SetPosition actualice su estado sin mover la cámara; el
        /// desnivel recorrido se resta antes para que SetPosition lo vuelva a sumar.
        /// </summary>
        private void SyncPlayerUnderHead()
        {
            Transform body = _player.transform;
            Transform head = _player.headCamera.transform;
            Vector3 climbed = Vector3.up * (Rig.position.y - _mountedHeight);
            var underHead = new Vector3(head.position.x, body.position.y, head.position.z);

            body.position = underHead - climbed;
            _player.trackingContainer.position -= climbed;
            _player.SetPosition(underHead, head.rotation);
        }
    }
}
