using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RideSafe.Module01
{
    /// <summary>
    /// Traduce lo que pasa en el módulo 1 a <see cref="Module01Cue"/> y lo hace sonar (plan de la
    /// revisión del 24-11, T6c; G12). Observer: solo escucha eventos que ya existen; Adapter: el
    /// sonido va por <see cref="ISfxPlayer"/>, que en la escena es el <c>SoundEnviorementManager</c>.
    /// <para>
    /// Lo que emite lo vuelve a avisar en <see cref="Emitted"/>, ya deduplicado: de ahí cuelga la
    /// háptica (<see cref="Module01HapticCues"/>), para que los dos canales nunca discrepen.
    /// </para>
    /// <para>
    /// Reglas: «Sí» del pedestal = <see cref="Module01Cue.ItemAdded"/>, «No» = un botón más
    /// (<see cref="Module01Cue.UiSelect"/>); ninguno es el sonido de acierto, que solo cierra el
    /// módulo. Un mismo cue dos veces en un fotograma suena una. El foco estable, además, respeta un
    /// hueco global (<see cref="FeedbackTiming.FocusGlobalGap"/>): barrer los aros no encadena sonidos.
    /// </para>
    /// </summary>
    [AddComponentMenu("RideSafe/Module 01/Sound Cues")]
    [DisallowMultipleComponent]
    public class Module01SoundCues : MonoBehaviour
    {
        /// <summary>Los puntos del vehículo se llaman así en el catálogo; lo demás es EPP.</summary>
        public const string VehiclePointPrefix = "point_";

        [SerializeField] private ZoneRunner _runner;
        [SerializeField] private ItemInspector _inspector;
        [SerializeField] private Module01Experience _experience;
        [SerializeField] private Module01Binding _binding;
        [SerializeField] private InspectionMarker[] _markers = new InspectionMarker[0];

        [Tooltip("Botones neutros de los paneles del módulo. Sin el «Sí» del pedestal: su sonido es el del resultado.")]
        [SerializeField] private Button[] _buttons = new Button[0];

        private readonly Dictionary<Module01Cue, int> _lastFrame = new Dictionary<Module01Cue, int>();
        private ISfxPlayer _player;
        private float _lastFocusStableAt = float.NegativeInfinity;
        private bool _subscribed;

        /// <summary>Un cue que acaba de sonar, ya deduplicado.</summary>
        public event Action<Module01Cue> Emitted;

        private void Awake()
        {
            if (_player == null)
                _player = new SoundSystemSfxPlayer();
        }

        private void OnEnable() => Subscribe();

        private void OnDisable() => Unsubscribe();

        private void Subscribe()
        {
            if (_subscribed)
                return;
            _subscribed = true;
            if (_runner != null)
                _runner.Selected += HandleSelected;
            if (_inspector != null)
                _inspector.Presenting += HandlePresenting;
            if (_binding != null && _binding.PreparationList != null)
                _binding.PreparationList.onItemRemoved.AddListener(HandleRemoved);
            if (_experience != null)
            {
                _experience.onSelectionStarted.AddListener(HandleSectionStarted);
                _experience.onVehicleSectionStarted.AddListener(HandleSectionStarted);
                _experience.onModuleCompleted.AddListener(HandleModuleCompleted);
            }
            foreach (InspectionMarker marker in _markers)
                if (marker != null)
                    marker.FocusStabilized += HandleMarkerFocus;
            foreach (Button button in _buttons)
                if (button != null)
                    button.onClick.AddListener(HandleButton);
        }

        private void Unsubscribe()
        {
            if (!_subscribed)
                return;
            _subscribed = false;
            if (_runner != null)
                _runner.Selected -= HandleSelected;
            if (_inspector != null)
                _inspector.Presenting -= HandlePresenting;
            if (_binding != null && _binding.PreparationList != null)
                _binding.PreparationList.onItemRemoved.RemoveListener(HandleRemoved);
            if (_experience != null)
            {
                _experience.onSelectionStarted.RemoveListener(HandleSectionStarted);
                _experience.onVehicleSectionStarted.RemoveListener(HandleSectionStarted);
                _experience.onModuleCompleted.RemoveListener(HandleModuleCompleted);
            }
            foreach (InspectionMarker marker in _markers)
                if (marker != null)
                    marker.FocusStabilized -= HandleMarkerFocus;
            foreach (Button button in _buttons)
                if (button != null)
                    button.onClick.RemoveListener(HandleButton);
        }

        /// <summary>Un elemento entra en la lista: un punto del vehículo se registra; un EPP se añade.</summary>
        public void HandleSelected(SafetyItemSO item)
        {
            bool point = item != null && item.ItemId.StartsWith(VehiclePointPrefix, StringComparison.Ordinal);
            Emit(point ? Module01Cue.Registered : Module01Cue.ItemAdded);
        }

        public void HandleRemoved(string itemId) => Emit(Module01Cue.ItemRemoved);

        public void HandlePresenting(SafetyItemSO item) => Emit(Module01Cue.InspectionOpen);

        public void HandleSectionStarted() => Emit(Module01Cue.SectionTransition);

        public void HandleModuleCompleted() => Emit(Module01Cue.ModuleComplete);

        public void HandleButton() => Emit(Module01Cue.UiSelect);

        private void HandleMarkerFocus(InspectionMarker marker) => HandleFocusStable(marker, Time.unscaledTime);

        /// <summary>
        /// Foco estable de un aro. Cada aro ya avisa una sola vez por entrada (<see cref="StableFocus"/>);
        /// aquí se pone el límite global entre aros. No pasa por el filtro de fotograma: el hueco ya lo cubre.
        /// </summary>
        public void HandleFocusStable(InspectionMarker marker, float now)
        {
            if (now - _lastFocusStableAt < FeedbackTiming.FocusGlobalGap)
                return;
            _lastFocusStableAt = now;
            Play(Module01Cue.FocusStable);
        }

        private void Emit(Module01Cue cue)
        {
            int frame = Time.frameCount;
            if (_lastFrame.TryGetValue(cue, out int last) && last == frame)
                return;
            _lastFrame[cue] = frame;
            Play(cue);
        }

        private void Play(Module01Cue cue)
        {
            _player?.Play(cue);
            Emitted?.Invoke(cue);
        }

        /// <summary>Solo para tests: el reproductor y los aros, sin escena. Los demás eventos se llaman a mano.</summary>
        public void ConfigureForTests(ISfxPlayer player, InspectionMarker[] markers)
        {
            Unsubscribe();
            _player = player;
            _markers = markers ?? new InspectionMarker[0];
            Subscribe();
        }

        /// <summary>Lo usa el montador de escena para enlazar las fuentes de eventos.</summary>
        public void Configure(ZoneRunner runner, ItemInspector inspector, Module01Experience experience,
                              Module01Binding binding, InspectionMarker[] markers, Button[] buttons)
        {
            Unsubscribe();
            _runner = runner;
            _inspector = inspector;
            _experience = experience;
            _binding = binding;
            _markers = markers ?? new InspectionMarker[0];
            _buttons = buttons ?? new Button[0];
            if (isActiveAndEnabled)
                Subscribe();
        }
    }
}
