namespace RideSafe.Module01
{
    /// <summary>
    /// Los momentos del módulo 1 que suenan o vibran (plan de la revisión del 24-11, G12). Es el
    /// vocabulario entre lo que pasa (<see cref="Module01SoundCues"/>) y cómo se siente
    /// (<see cref="ISfxPlayer"/>, <see cref="Module01HapticCues"/>).
    /// </summary>
    public enum Module01Cue
    {
        /// <summary>Un botón neutro, también el «No» del pedestal.</summary>
        UiSelect,
        /// <summary>El foco se sostuvo sobre un aro (<see cref="StableFocus"/>). Nunca vibra.</summary>
        FocusStable,
        /// <summary>Se abre la ficha o el pedestal de un elemento.</summary>
        InspectionOpen,
        /// <summary>Se confirma la revisión de un punto del vehículo.</summary>
        Registered,
        /// <summary>Un EPP entra en la lista: el «Sí» del pedestal. No es un acierto.</summary>
        ItemAdded,
        /// <summary>Un elemento sale de la lista.</summary>
        ItemRemoved,
        /// <summary>Empieza una sección.</summary>
        SectionTransition,
        /// <summary>Cierre del módulo: el único sonido de acierto.</summary>
        ModuleComplete,
    }
}
