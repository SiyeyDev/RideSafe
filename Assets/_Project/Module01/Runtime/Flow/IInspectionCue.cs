namespace RideSafe.Module01
{
    /// <summary>
    /// Cómo un punto de inspección le dice al aprendiz «mira esto».
    /// <para>
    /// Hay dos maneras y conviven: <see cref="InspectionMarker"/>, el aro flotante, y
    /// <see cref="InspectionHighlight"/>, el contorno sobre la pieza real de la malla. Cuál se usa
    /// depende de qué piezas traiga despiezadas el vehículo, y eso es cosa del escenario, no del
    /// recorrido. Lo que no existe como pieza se queda con el aro.
    /// </para>
    /// <para>
    /// <see cref="ZoneRunner"/> habla por esta interfaz justamente para no enterarse: recorre
    /// todos los avisos que cuelguen del punto y les manda lo mismo.
    /// </para>
    /// </summary>
    public interface IInspectionCue
    {
        /// <summary>¿Es un punto de la zona que toca revisar ahora?</summary>
        void SetHighlighted(bool value);

        /// <summary>¿Ya lo resolvió el aprendiz?</summary>
        void SetResolved(bool value);

        /// <summary>Lo tapa algo —el popup del inspector— y no debe verse, pase lo que pase.</summary>
        void SetObscured(bool value);

        /// <summary>
        /// El aprendiz lo está apuntando. Cada aviso lo escucha de su entidad; el recorrido lo usa
        /// para limpiar al cambiar de estación (plan de la revisión del 24-11, T5).
        /// </summary>
        void SetFocused(bool value);

        /// <summary>
        /// Otro punto tiene el foco: este se atenúa, al instante y sin animar (G8). Lo revisado se
        /// atenúa menos que lo pendiente.
        /// </summary>
        void SetDimmed(bool value);
    }
}
