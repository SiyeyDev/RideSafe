using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>
    /// Visual for a traffic light or pedestrian light. It only turns GameObjects on/off, so it works with any model:
    /// assign the existing light meshes (or light sources) of your traffic-light prefab.
    /// Vehicle head: assign red/yellow/green. Pedestrian head: assign walk/dontWalk (dontWalk blinks on PedFlashing).
    /// </summary>
    [AddComponentMenu("Cachacos Traffic/Signal Head")]
    public class SignalHead : MonoBehaviour
    {
        [Tooltip("Controlador del que se lee el estado.")]
        public SignalController controller;

        [Tooltip("Grupo del plan que muestra esta cabeza.")]
        public int group;

        [Header("Luces vehiculares")]
        public GameObject red;
        public GameObject yellow;
        public GameObject green;

        [Header("Luces peatonales")]
        public GameObject walk;
        public GameObject dontWalk;

        [Tooltip("Segundos de cada parpadeo en estado PedFlashing.")]
        [Min(0.05f)] public float blinkInterval = 0.4f;

        void Reset()
        {
            controller = GetComponentInParent<SignalController>();
        }

        void Update()
        {
            if (controller == null) return;
            var s = controller.GetState(group);
            bool blinkOn = Mathf.Repeat(Time.time, blinkInterval * 2f) < blinkInterval;

            // A pedestrian group read by a vehicle head (or vice versa) is mapped to the closest meaning.
            bool isRed = s == SignalState.Red || s == SignalState.PedDontWalk || s == SignalState.PedFlashing;
            bool isYellow = s == SignalState.Yellow;
            bool isGreen = s == SignalState.Green || s == SignalState.PedWalk;

            Set(red, isRed);
            Set(yellow, isYellow);
            Set(green, isGreen);
            Set(walk, s == SignalState.PedWalk || s == SignalState.Green);
            Set(dontWalk, s == SignalState.PedDontWalk || s == SignalState.Red || s == SignalState.Yellow ||
                          (s == SignalState.PedFlashing && blinkOn));
        }

        static void Set(GameObject go, bool on)
        {
            if (go != null && go.activeSelf != on) go.SetActive(on);
        }
    }
}
