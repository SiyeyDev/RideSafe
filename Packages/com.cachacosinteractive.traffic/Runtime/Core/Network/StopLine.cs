using System;
using UnityEngine;

namespace CachacosInteractive.Traffic
{
    /// <summary>
    /// Stop line at the END of a lane. Vehicles stop here when the signal group is red (or yellow and they can stop),
    /// or when the intersection does not grant their connector. The driver monitor uses it to detect red-light running.
    /// </summary>
    [Serializable]
    public class StopLine
    {
        [Tooltip("Activa la línea de detención al final de este carril.")]
        public bool enabled;

        [Tooltip("Ancho de la línea en metros (normalmente el ancho del carril).")]
        [Min(0.5f)] public float width = 3.5f;

        [Tooltip("Semáforo que controla esta línea (opcional). Sin semáforo solo se aplica la prioridad de la intersección.")]
        public SignalController signal;

        [Tooltip("Grupo del plan de semáforo que controla este carril.")]
        [Min(0)] public int signalGroup;

        [Tooltip("Intersección a la que entra este carril (opcional). La rellena 'Generar conectores'.")]
        public Intersection intersection;

        public bool HasSignal => enabled && signal != null;

        /// <summary>Signal state for this stop line (Green when there is no signal).</summary>
        public SignalState State => HasSignal ? signal.GetState(signalGroup) : SignalState.Green;
    }
}
