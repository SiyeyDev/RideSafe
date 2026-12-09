using Autohand.Demo;
using RideSafe.Tutorial;
using RideSafe.Tutorial.AutoHand;
using UnityEngine;
using UnityEngine.XR;

namespace RideSafe.Module02.AutoHand
{
    /// <summary>
    /// Entrada de conducción desde los mandos montados. Único lector de ejes de Auto Hand en el módulo.
    /// </summary>
    public class AutoHandRideInput : MonoBehaviour, IRideInput, IRideControls
    {
        [SerializeField] private RideInputMapSO _map;
        [SerializeField] private MountedSteeringConfigSO _steering;
        [Tooltip("Mandos con tracking del XRPlayer, no las manos físicas.")]
        [SerializeField] private Transform _leftController;
        [SerializeField] private Transform _rightController;

        private MountedSteering _line;
        private MountedSteering _mean;

        public RideInputState Current =>
            RideInputMapper.Map(_map, this, _steering.Method == SteeringMethod.ControllerLine ? LineSteering : MeanSteering);

        /// <summary>Los dos candidatos a la vez, para compararlos en el visor.</summary>
        public float LineSteering => _line.Value;
        public float MeanSteering => _mean.Value;

        public bool LeftTracked => IsTracked(XRNode.LeftHand);
        public bool RightTracked => IsTracked(XRNode.RightHand);

        private void Awake()
        {
            _line = new MountedSteering(SteeringMethod.ControllerLine, _steering);
            _mean = new MountedSteering(SteeringMethod.MeanOrientation, _steering);
        }

        private void Update()
        {
            bool tracked = LeftTracked && RightTracked;
            Pose left = LocalPose(_leftController), right = LocalPose(_rightController);
            _line.Tick(left, right, tracked, Time.deltaTime);
            _mean.Tick(left, right, tracked, Time.deltaTime);
        }

        /// <summary>La posición actual del manubrio pasa a ser «recto».</summary>
        public void CalibrateNeutral()
        {
            Pose left = LocalPose(_leftController), right = LocalPose(_rightController);
            _line.Calibrate(left, right);
            _mean.Calibrate(left, right);
        }

        public float Read(RideAxis axis)
        {
            XRNode node = axis == RideAxis.LeftTrigger || axis == RideAxis.LeftGrip ? XRNode.LeftHand : XRNode.RightHand;
            CommonAxis common = axis == RideAxis.LeftTrigger || axis == RideAxis.RightTrigger ? CommonAxis.trigger : CommonAxis.grip;
            if (TryGetLiveLink(node, out XRHandControllerLink link))
                return link.GetAxis(common);
            return InputDevices.GetDeviceAtXRNode(node)
                .TryGetFeatureValue(XRHandControllerLink.GetCommonAxis(common), out float value) ? value : 0f;
        }

        public bool IsPressed(RideButton button)
        {
            XRNode node = button == RideButton.LeftPrimary || button == RideButton.LeftSecondary ? XRNode.LeftHand : XRNode.RightHand;
            CommonButton common = button == RideButton.LeftPrimary || button == RideButton.RightPrimary
                ? CommonButton.primaryButton : CommonButton.secondaryButton;
            if (TryGetLiveLink(node, out XRHandControllerLink link))
                return link.ButtonPressed(common);
            return InputDevices.GetDeviceAtXRNode(node)
                .TryGetFeatureValue(XRHandControllerLink.GetCommonButton(common), out bool pressed) && pressed;
        }

        /// <summary>
        /// El link apagado en modo conducción sigue entregando ejes, pero no se entera si el mando se
        /// desconecta y vuelve: entonces su dispositivo ya no es válido y se lee el actual.
        /// </summary>
        private static bool TryGetLiveLink(XRNode node, out XRHandControllerLink link)
        {
            link = AutoHandControlMap.LinkFor(node == XRNode.LeftHand ? XRNodeRole.LeftHand : XRNodeRole.RightHand);
            return link != null && link.Devices().Count > 0 && link.Devices()[0].isValid;
        }

        private static bool IsTracked(XRNode node) =>
            InputDevices.GetDeviceAtXRNode(node).TryGetFeatureValue(CommonUsages.isTracked, out bool tracked) && tracked;

        private static Pose LocalPose(Transform controller) => new Pose(controller.localPosition, controller.localRotation);
    }
}
