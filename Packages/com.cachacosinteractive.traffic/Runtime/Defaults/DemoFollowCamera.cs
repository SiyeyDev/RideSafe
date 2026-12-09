using UnityEngine;

namespace CachacosInteractive.Traffic.Defaults
{
    /// <summary>Simple chase camera for the demo.</summary>
    [AddComponentMenu("Cachacos Traffic/Defaults/Demo Follow Camera")]
    public class DemoFollowCamera : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 4f, -9f);
        [Range(0.5f, 20f)] public float smoothing = 6f;

        void LateUpdate()
        {
            if (target == null) return;
            Vector3 desired = target.TransformPoint(offset);
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-smoothing * Time.deltaTime));
            transform.rotation = Quaternion.LookRotation(target.position + Vector3.up * 1.2f - transform.position, Vector3.up);
        }
    }
}
