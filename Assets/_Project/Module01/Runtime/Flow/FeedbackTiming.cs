using RideSafe.UI;

namespace RideSafe.Module01
{
    /// <summary>
    /// Los tiempos y la háptica del feedback de la inspección, de la especificación visual v2 (30-11)
    /// del plan de la revisión del 24-11. Los de motion son los de <see cref="UITokens.Motion"/>, para
    /// que paneles y marcadores compartan ritmo (G7); los de foco y háptica solo los usa el módulo 1.
    /// Sin respiración ni latido: el aro pendiente está quieto y solo anima el elemento enfocado.
    /// </summary>
    public static class FeedbackTiming
    {
        /// <summary>Color, trazo y escala del aro entre estados.</summary>
        public const float StateTween = UITokens.Motion.StateTween;

        /// <summary>El aro encoge a ×0.8 y se apaga mientras el ✓ entra de ×0.8 a ×1.</summary>
        public const float ResolveSwap = UITokens.Motion.ResolveSwap;

        /// <summary>Fundido del contorno al encenderse; al apagarse es inmediato.</summary>
        public const float OutlineFade = UITokens.Motion.OutlineFade;

        public const float CalloutLine = UITokens.Motion.CalloutLine;
        public const float LabelInDelay = UITokens.Motion.LabelInDelay;
        public const float LabelIn = UITokens.Motion.LabelIn;
        public const float LabelOut = UITokens.Motion.LabelOut;

        /// <summary>
        /// Lo que dura entera la entrada en foco: aro (<see cref="StateTween"/>), línea y etiqueta del
        /// callout. Lo último en llegar es la etiqueta, a los 100 + 120 ms.
        /// </summary>
        public const float FocusEntry = LabelInDelay + LabelIn > CalloutLine
            ? (LabelInDelay + LabelIn > StateTween ? LabelInDelay + LabelIn : StateTween)
            : (CalloutLine > StateTween ? CalloutLine : StateTween);

        /// <summary>El foco tiene que sostenerse esto para contar como estable (SFX de foco).</summary>
        public const float FocusDwell = .15f;

        /// <summary>El mismo marcador no repite el SFX de foco antes de esto.</summary>
        public const float FocusCooldown = .40f;

        /// <summary>
        /// Lo que hay que sostener el rayo sobre un aro para abrirlo: el centro se llena como un reloj y,
        /// lleno, sale el podio. En VR se apunta, no se hace clic (Charlie, 2026-12-05).
        /// </summary>
        public const float SelectDwell = 1f;

        /// <summary>Límite global: un SFX de foco cada tanto, aunque se barran varios aros (G12).</summary>
        public const float FocusGlobalGap = .40f;

        /// <summary>Pulso de las acciones confirmadas.</summary>
        public const float HapticAmplitude = .20f;
        public const float HapticSeconds = .025f;

        /// <summary>Solo un punto del vehículo marcado como revisado.</summary>
        public const float HapticRegisteredAmplitude = .30f;
        public const float HapticRegisteredSeconds = .035f;
    }
}
