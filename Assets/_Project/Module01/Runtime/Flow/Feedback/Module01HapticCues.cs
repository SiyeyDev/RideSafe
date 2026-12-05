using RideSafe.Tutorial;
using UnityEngine;

namespace RideSafe.Module01
{
    /// <summary>
    /// Háptica ligera solo en acciones confirmadas (plan de la revisión del 24-11, T6d; G12). Escucha los
    /// cues que ya emitió <see cref="Module01SoundCues"/> y vibra por <see cref="IHapticFeedback"/> —en la
    /// escena, <c>AutoHandTutorialInputService</c>—, en la mano derecha, la del puntero, como enseña el
    /// tutorial del módulo 0.
    /// <para>
    /// <b>Nunca</b> en el foco ni el hover, ni en las transiciones o el cierre. «Sí» y «No» vibran igual:
    /// la vibración no delata la opción correcta. Sin implementación (PC), no hace nada.
    /// </para>
    /// </summary>
    [AddComponentMenu("RideSafe/Module 01/Haptic Cues")]
    [DisallowMultipleComponent]
    public class Module01HapticCues : MonoBehaviour
    {
        [Tooltip("Lo que emite los cues: el Module01SoundCues de la escena.")]
        [SerializeField] private Module01SoundCues _cues;

        [Tooltip("Un componente que implemente IHapticFeedback (AutoHandTutorialInputService).")]
        [SerializeField] private MonoBehaviour _hapticsSource;

        private IHapticFeedback _haptics;
        private Module01SoundCues _subscribedTo;

        private void Awake()
        {
            if (_haptics == null && _hapticsSource != null)
                _haptics = _hapticsSource as IHapticFeedback;
        }

        private void OnEnable() => Subscribe();

        private void OnDisable() => Unsubscribe();

        private void Subscribe()
        {
            if (_subscribedTo != null || _cues == null)
                return;
            _cues.Emitted += Handle;
            _subscribedTo = _cues;
        }

        private void Unsubscribe()
        {
            if (_subscribedTo == null)
                return;
            _subscribedTo.Emitted -= Handle;
            _subscribedTo = null;
        }

        /// <summary>Vibra si el cue es una acción confirmada; si no, nada.</summary>
        public void Handle(Module01Cue cue)
        {
            switch (cue)
            {
                case Module01Cue.UiSelect:
                case Module01Cue.InspectionOpen:
                case Module01Cue.ItemAdded:
                case Module01Cue.ItemRemoved:
                    Pulse(FeedbackTiming.HapticAmplitude, FeedbackTiming.HapticSeconds);
                    break;
                case Module01Cue.Registered:
                    Pulse(FeedbackTiming.HapticRegisteredAmplitude, FeedbackTiming.HapticRegisteredSeconds);
                    break;
            }
        }

        private void Pulse(float amplitude, float seconds)
        {
            // El origen puede ser un MonoBehaviour destruido: la interfaz no ve el nulo de Unity.
            if (_haptics == null || (!ReferenceEquals(_hapticsSource, null) && _hapticsSource == null))
                return;
            _haptics.TryPulse(XRNodeRole.RightHand, amplitude, seconds);
        }

        /// <summary>Solo para tests: la háptica y, si se da, la fuente de cues.</summary>
        public void ConfigureForTests(IHapticFeedback haptics, Module01SoundCues cues = null)
        {
            Unsubscribe();
            _haptics = haptics;
            _hapticsSource = null;
            if (cues != null)
                _cues = cues;
            Subscribe();
        }

        /// <summary>
        /// Lo usa el montador de escena. <paramref name="hapticsSource"/> tiene que implementar
        /// <see cref="IHapticFeedback"/>; si no, se queda sin háptica y lo dice.
        /// </summary>
        public bool Configure(Module01SoundCues cues, MonoBehaviour hapticsSource)
        {
            Unsubscribe();
            _cues = cues;
            _hapticsSource = hapticsSource is IHapticFeedback ? hapticsSource : null;
            _haptics = _hapticsSource as IHapticFeedback;
            if (isActiveAndEnabled)
                Subscribe();
            return _haptics != null;
        }
    }
}
