using System;
using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic.Vehicles
{
    /// <summary>
    /// Optional cosmetics for a <see cref="TrafficVehicle"/>: wheel spin/steer, brake lights, turn signals and hazards.
    /// Assign the transforms/objects of your own model. Everything is optional.
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Vehicle Visuals")]
    [RequireComponent(typeof(TrafficVehicle))]
    public class VehicleVisuals : MonoBehaviour
    {
        [Serializable]
        public class Wheel
        {
            public Transform transform;
            [Tooltip("Marcar en las ruedas delanteras que giran con la dirección.")]
            public bool steer;
        }

        public List<Wheel> wheels = new List<Wheel>();
        [Min(0.05f)] public float wheelRadius = 0.35f;
        [Tooltip("Eje de giro de la rueda en su espacio local (X para la mayoría de modelos).")]
        public Vector3 wheelSpinAxis = Vector3.right;
        [Range(0f, 45f)] public float maxSteerAngle = 30f;

        [Header("Luces (se encienden/apagan)")]
        public GameObject[] brakeLights = Array.Empty<GameObject>();
        public GameObject[] leftIndicators = Array.Empty<GameObject>();
        public GameObject[] rightIndicators = Array.Empty<GameObject>();
        [Min(0.05f)] public float blinkInterval = 0.4f;

        TrafficVehicle _vehicle;
        Quaternion[] _baseRotations = Array.Empty<Quaternion>();
        float _spin;

        void Awake()
        {
            _vehicle = GetComponent<TrafficVehicle>();
            _baseRotations = new Quaternion[wheels.Count];
            for (int i = 0; i < wheels.Count; i++)
                _baseRotations[i] = wheels[i].transform != null ? wheels[i].transform.localRotation : Quaternion.identity;
        }

        void Update()
        {
            if (_vehicle == null) return;
            float speed = _vehicle.State == VehicleState.Crashed ? 0f : _vehicle.Speed;
            _spin = Mathf.Repeat(_spin + speed / wheelRadius * Mathf.Rad2Deg * Time.deltaTime, 360f);
            float steer = Mathf.Clamp(_vehicle.SteerAngle, -maxSteerAngle, maxSteerAngle);
            for (int i = 0; i < wheels.Count && i < _baseRotations.Length; i++)
            {
                var w = wheels[i];
                if (w.transform == null) continue;
                var steerRot = w.steer ? Quaternion.Euler(0f, steer, 0f) : Quaternion.identity;
                w.transform.localRotation = steerRot * _baseRotations[i] * Quaternion.AngleAxis(_spin, wheelSpinAxis);
            }

            bool blinkOn = Mathf.Repeat(Time.time, blinkInterval * 2f) < blinkInterval;
            var signal = _vehicle.TurnSignal;
            SetAll(brakeLights, _vehicle.IsBraking);
            SetAll(leftIndicators, blinkOn && (signal == TurnSignal.Left || signal == TurnSignal.Hazard));
            SetAll(rightIndicators, blinkOn && (signal == TurnSignal.Right || signal == TurnSignal.Hazard));
        }

        static void SetAll(GameObject[] objects, bool on)
        {
            if (objects == null) return;
            foreach (var go in objects)
                if (go != null && go.activeSelf != on) go.SetActive(on);
        }
    }
}
