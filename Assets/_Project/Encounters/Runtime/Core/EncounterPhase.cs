namespace RideSafe.Encounters
{
    /// <summary>Fases de un evento, de la aproximación al despeje. Frozen: congelado antes de un contacto.</summary>
    public enum EncounterPhase { Idle, Approach, Cue, Conflict, Clear, Frozen, Passed }

    /// <summary>Entrenamiento explica y repite; evaluación calla y registra.</summary>
    public enum RunMode { Training, Evaluation }
}
