using System.Collections.Generic;
using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>
    /// Marks the player (or camera rig). Spawners create and remove agents around observers and only while
    /// they cannot see the spawn/despawn point. Put it on the player's vehicle root (or the XR rig).
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Traffic Observer")]
    public class TrafficObserver : MonoBehaviour
    {
        [Tooltip("Cámara del jugador. Vacío = Camera.main.")]
        public Camera viewCamera;

        [Tooltip("Distancia máxima a la que se considera que el jugador 've' algo.")]
        [Min(10f)] public float maxViewDistance = 250f;

        static readonly List<TrafficObserver> s_All = new List<TrafficObserver>();
        public static IReadOnlyList<TrafficObserver> All => s_All;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => s_All.Clear();

        readonly Plane[] _planes = new Plane[6];
        int _planesFrame = -1;
        bool _planesValid;

        public Vector3 Position => transform.position;

        void OnEnable() { if (!s_All.Contains(this)) s_All.Add(this); }
        void OnDisable() => s_All.Remove(this);

        Camera ResolveCamera() => viewCamera != null ? viewCamera : Camera.main;

        /// <summary>True when the sphere (p, radius) is inside this observer's camera frustum and view distance.</summary>
        public bool CanSee(Vector3 p, float radius)
        {
            float maxD = maxViewDistance + radius;
            var cam = ResolveCamera();
            Vector3 origin = cam != null ? cam.transform.position : transform.position;
            if ((p - origin).sqrMagnitude > maxD * maxD) return false;
            if (cam == null) return (p - origin).sqrMagnitude < 60f * 60f; // no camera: conservative

            if (_planesFrame != Time.frameCount)
            {
                _planesFrame = Time.frameCount;
                GeometryUtility.CalculateFrustumPlanes(cam, _planes);
                _planesValid = true;
            }
            return !_planesValid || GeometryUtility.TestPlanesAABB(_planes, new Bounds(p, Vector3.one * (radius * 2f)));
        }

        public static bool AnyCanSee(Vector3 p, float radius)
        {
            for (int i = 0; i < s_All.Count; i++)
                if (s_All[i] != null && s_All[i].CanSee(p, radius)) return true;
            return false;
        }

        /// <summary>Squared distance to the nearest observer (infinity when there are none).</summary>
        public static float NearestSqrDistance(Vector3 p)
        {
            float best = float.PositiveInfinity;
            for (int i = 0; i < s_All.Count; i++)
            {
                if (s_All[i] == null) continue;
                float d = (s_All[i].Position - p).sqrMagnitude;
                if (d < best) best = d;
            }
            return best;
        }

        public static bool HasAny
        {
            get
            {
                for (int i = 0; i < s_All.Count; i++) if (s_All[i] != null) return true;
                return false;
            }
        }
    }
}
