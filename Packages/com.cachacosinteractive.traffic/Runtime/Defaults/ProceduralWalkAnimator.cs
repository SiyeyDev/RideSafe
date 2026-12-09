using CachacosInteractive.Traffic.Pedestrians;
using UnityEngine;

namespace CachacosInteractive.Traffic.Defaults
{
    /// <summary>Swings the limbs of the default mannequin according to the pedestrian's speed (no Animator needed).</summary>
    [AddComponentMenu("Cachacos Traffic/Defaults/Procedural Walk Animator")]
    [RequireComponent(typeof(Pedestrian))]
    public class ProceduralWalkAnimator : MonoBehaviour
    {
        public Transform leftLeg, rightLeg, leftArm, rightArm;
        [Range(0f, 60f)] public float legAmplitude = 30f;
        [Range(0f, 60f)] public float armAmplitude = 25f;
        [Tooltip("Ciclos de paso por metro recorrido.")]
        [Range(0.1f, 2f)] public float stepsPerMeter = 0.75f;

        Pedestrian _ped;
        float _phase;

        void Awake() => _ped = GetComponent<Pedestrian>();

        void Update()
        {
            if (_ped == null || _ped.State == PedestrianState.Fallen) return;
            float speed = _ped.Speed;
            _phase += speed * stepsPerMeter * Mathf.PI * 2f * Time.deltaTime;
            float k = Mathf.Clamp01(speed / 1.2f);
            float s = Mathf.Sin(_phase) * k;
            Set(leftLeg, s * legAmplitude);
            Set(rightLeg, -s * legAmplitude);
            Set(leftArm, -s * armAmplitude);
            Set(rightArm, s * armAmplitude);
        }

        static void Set(Transform t, float angle)
        {
            if (t != null) t.localRotation = Quaternion.Euler(angle, 0f, 0f);
        }
    }
}
