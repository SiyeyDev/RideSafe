using RideSafe.UI;

namespace RideSafe.Module01
{
    /// <summary>
    /// Dónde descansan los subtítulos (revisión 24-11, T12). Por defecto, 25° bajo la mirada a 2 m
    /// (<c>UIComposition.SubtitlePitch</c>). En la inspección del vehículo eso cae sobre las ruedas, y
    /// el video se graba en PC (campo vertical de ±30°: 35° abajo, como decía el plan, sale de cuadro).
    /// Por eso, en la inspección, van justo encima de la bici: entre el encabezado (+12°) y el manubrio
    /// (−5°); el patinete, con el manubrio más alto, pide 5° por encima. Decisión de la PO, 2026-12-04.
    /// </summary>
    public readonly struct SubtitleProfile
    {
        public SubtitleProfile(float distance, float pitchDegrees, float yawDegrees)
        {
            Distance = distance;
            PitchDegrees = pitchDegrees;
            YawDegrees = yawDegrees;
        }

        public float Distance { get; }
        /// <summary>Grados bajo la mirada; negativo, por encima.</summary>
        public float PitchDegrees { get; }
        public float YawDegrees { get; }

        public static readonly SubtitleProfile Default = new SubtitleProfile(2f, 25f, 0f);
        public static readonly SubtitleProfile Vehicle = new SubtitleProfile(2f, -5f, 0f);

        /// <summary>Lo aplica y lo coloca ya, sin esperar a que la cabeza salga de la zona muerta.</summary>
        public void ApplyTo(GazeFollower follower)
        {
            follower.Configure(Distance, PitchDegrees, YawDegrees);
            follower.SnapToRest();
        }
    }
}
