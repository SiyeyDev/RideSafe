using System;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Estado de un evento, sin Unity: quien lo conduce avisa de lo que pasa en la escena y le pasa el tiempo a
    /// colisión cada cuadro; él decide cuándo congelar. Igual para entrenamiento y evaluación.
    /// </summary>
    public sealed class EncounterRun
    {
        private readonly float _freezeAtSeconds;

        public EncounterRun(RunMode mode, float freezeAtSeconds)
        {
            Mode = mode;
            _freezeAtSeconds = freezeAtSeconds;
        }

        public RunMode Mode { get; }
        public EncounterPhase Phase { get; private set; } = EncounterPhase.Idle;
        public event Action<EncounterPhase> PhaseChanged;

        public void Arm() => MoveFrom(EncounterPhase.Idle, EncounterPhase.Approach);
        public void CueShown() => MoveFrom(EncounterPhase.Approach, EncounterPhase.Cue);

        public void ActorInConflict(bool inside)
        {
            if (inside)
                MoveFrom(EncounterPhase.Cue, EncounterPhase.Conflict);
            else
                MoveFrom(EncounterPhase.Conflict, EncounterPhase.Cue);
        }

        public void ActorCleared()
        {
            if (Phase != EncounterPhase.Cue && Phase != EncounterPhase.Conflict)
                return;
            Set(EncounterPhase.Clear);
            Set(EncounterPhase.Passed);
        }

        /// <summary>Devuelve true cuando hay que congelar: el contacto llegaría antes del umbral.</summary>
        public bool Tick(float timeToContact)
        {
            bool live = Phase == EncounterPhase.Cue || Phase == EncounterPhase.Conflict;
            if (!live || timeToContact > _freezeAtSeconds)
                return false;
            Set(EncounterPhase.Frozen);
            return true;
        }

        /// <summary>
        /// Una regla del evento se rompió (p. ej. no paró antes de la acera): congela si el evento está en marcha,
        /// aunque el actor aún no haya salido.
        /// </summary>
        public bool BreakRule()
        {
            bool live = Phase == EncounterPhase.Approach || Phase == EncounterPhase.Cue || Phase == EncounterPhase.Conflict;
            if (!live)
                return false;
            Set(EncounterPhase.Frozen);
            return true;
        }

        public void Reset() => Set(EncounterPhase.Idle);

        private void MoveFrom(EncounterPhase from, EncounterPhase to)
        {
            if (Phase == from)
                Set(to);
        }

        private void Set(EncounterPhase phase)
        {
            if (Phase == phase)
                return;
            Phase = phase;
            PhaseChanged?.Invoke(phase);
        }
    }
}
