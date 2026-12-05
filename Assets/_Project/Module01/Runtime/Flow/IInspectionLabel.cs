namespace RideSafe.Module01
{
    /// <summary>
    /// Un aviso que enseña el nombre del punto al apuntarlo (plan de la revisión del 24-11, T5).
    /// <para>
    /// Va aparte de <see cref="IInspectionCue"/> a propósito (ISP): el contorno de la pieza no tiene
    /// etiqueta, y obligarlo a implementar un <c>SetLabel</c> vacío sería mentir sobre lo que hace.
    /// Hoy solo lo implementa <see cref="InspectionMarker"/>.
    /// </para>
    /// </summary>
    public interface IInspectionLabel
    {
        /// <summary>El término de I2 del nombre del punto; se resuelve en el idioma activo y lo sigue.</summary>
        void SetLabel(string nameKey);
    }
}
