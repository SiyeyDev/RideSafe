namespace RideSafe.Module01
{
    /// <summary>
    /// Anti-rebote del foco (plan de la revisión del 24-11, T5): dice <c>true</c> <b>una sola vez</b>
    /// por entrada sostenida —el puntero dentro al menos <c>dwell</c> segundos—, y no repite antes de
    /// <c>cooldown</c> aunque se salga y se vuelva. Así el SFX de foco no suena por fotograma ni por
    /// un roce (G12). Clase pura: el tiempo se le pasa, para probarla sin esperar.
    /// </summary>
    public sealed class StableFocus
    {
        private readonly float _dwell;
        private readonly float _cooldown;
        private float _enteredAt = -1f;
        private float _lastFiredAt = float.NegativeInfinity;
        private bool _fired;

        public StableFocus(float dwell, float cooldown)
        {
            _dwell = dwell;
            _cooldown = cooldown;
        }

        /// <summary>Un paso: ¿está el puntero dentro ahora? Devuelve si el foco acaba de estabilizarse.</summary>
        public bool Tick(bool pointerInside, float now)
        {
            if (!pointerInside)
            {
                _enteredAt = -1f;
                _fired = false;
                return false;
            }
            if (_enteredAt < 0f)
                _enteredAt = now;
            if (_fired || now - _enteredAt < _dwell || now - _lastFiredAt < _cooldown)
                return false;
            _fired = true;
            _lastFiredAt = now;
            return true;
        }

        /// <summary>Olvida la entrada en curso y el cooldown: al cambiar de estación se empieza de cero.</summary>
        public void Reset()
        {
            _enteredAt = -1f;
            _fired = false;
            _lastFiredAt = float.NegativeInfinity;
        }
    }
}
