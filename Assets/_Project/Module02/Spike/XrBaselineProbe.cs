using System.Collections.Generic;
using System.Text;
using Autohand.Demo;
using RideSafe.Tutorial;
using RideSafe.Tutorial.AutoHand;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

namespace RideSafe.Module02.Spike
{
    /// <summary>
    /// Baseline de Quest (F0.5): muestra en el visor y en logcat si hay HMD y dos mandos, y qué
    /// ejes y botones entrega Auto Hand. Solo lee: no conduce ni mueve nada.
    /// </summary>
    public class XrBaselineProbe : MonoBehaviour
    {
        private const float LogInterval = 1f;

        [SerializeField] private TMP_Text _label;

        private readonly StringBuilder _text = new StringBuilder();
        private readonly List<InputDevice> _devices = new List<InputDevice>();
        private readonly HandPeaks _left = new HandPeaks();
        private readonly HandPeaks _right = new HandPeaks();
        private float _nextLog;

        public void Bind(TMP_Text label) => _label = label;

        private void Update()
        {
            _text.Clear();
            _text.Append("XR ").Append(XRSettings.isDeviceActive ? XRSettings.loadedDeviceName : "INACTIVO")
                 .Append(" | ").AppendLine(SystemInfo.deviceModel);
            AppendDevice("HMD", XRNode.Head);
            AppendHand("IZQ", XRNode.LeftHand, XRNodeRole.LeftHand, _left);
            AppendHand("DER", XRNode.RightHand, XRNodeRole.RightHand, _right);

            if (_label != null)
                _label.SetText(_text);
            if (Time.unscaledTime < _nextLog)
                return;
            _nextLog = Time.unscaledTime + LogInterval;
            Debug.Log("[XrBaseline] " + _text.ToString().Replace("\r", "").Replace('\n', ' '));
        }

        private void AppendDevice(string title, XRNode node)
        {
            InputDevices.GetDevicesAtXRNode(node, _devices);
            _text.Append(title).Append(": ");
            if (_devices.Count == 0)
            {
                _text.AppendLine("no detectado");
                return;
            }
            bool tracked = _devices[0].TryGetFeatureValue(CommonUsages.isTracked, out bool value) && value;
            _text.Append(_devices[0].name).AppendLine(tracked ? " [tracking]" : " [SIN tracking]");
        }

        private void AppendHand(string title, XRNode node, XRNodeRole role, HandPeaks peaks)
        {
            AppendDevice(title, node);
            XRHandControllerLink link = AutoHandControlMap.LinkFor(role);
            if (link == null)
            {
                _text.AppendLine("  sin XRHandControllerLink");
                return;
            }

            float trigger = link.GetAxis(CommonAxis.trigger);
            float grip = link.GetAxis(CommonAxis.grip);
            Vector2 stick = link.GetAxis2D(Common2DAxis.primaryAxis);
            peaks.Trigger = Mathf.Max(peaks.Trigger, trigger);
            peaks.Grip = Mathf.Max(peaks.Grip, grip);

            _text.Append("  trigger ").Append(trigger.ToString("F2")).Append(" (max ").Append(peaks.Trigger.ToString("F2"))
                 .Append(")  grip ").Append(grip.ToString("F2")).Append(" (max ").Append(peaks.Grip.ToString("F2"))
                 .Append(")  stick ").AppendLine(stick.ToString("F2"));
            AppendButton("  A/X ", link.ButtonPressed(CommonButton.primaryButton), ref peaks.Primary);
            AppendButton("  B/Y ", link.ButtonPressed(CommonButton.secondaryButton), ref peaks.Secondary);
            AppendButton("  menu ", link.ButtonPressed(CommonButton.menuButton), ref peaks.Menu);
            _text.AppendLine();
        }

        /// <summary>Recuerda si se pulsó alguna vez: el log es de 1 Hz y se perdería una pulsación corta.</summary>
        private void AppendButton(string title, bool pressed, ref bool seen)
        {
            seen |= pressed;
            _text.Append(title).Append(pressed ? 1 : 0).Append(seen ? " (ok)" : " (-)");
        }

        private sealed class HandPeaks
        {
            public float Trigger;
            public float Grip;
            public bool Primary;
            public bool Secondary;
            public bool Menu;
        }
    }
}
