using UnityEngine;

namespace RideSafe.Encounters
{
    /// <summary>
    /// Regla «parar antes de la línea»: si el alumno la cruza sin haberse detenido justo antes en este intento, se
    /// rompe (una sola vez). Solo cuenta un cruce de verdad cerca de la marca: venir del lado de antes, a pocos
    /// metros de ella; aparecer del otro lado (un checkpoint, otro tramo) no es cruzarla. En planta (XZ).
    /// Sirve para la acera de T1 y para cualquier línea de espera de otros módulos.
    /// </summary>
    public sealed class StopBeforeLine
    {
        private const float MaxStep = 2f;

        private readonly Vector2 _point;
        private readonly Vector2 _crossing;
        private readonly Vector2 _side;
        private readonly float _stoppedSpeed;
        private readonly float _within;
        private readonly float _halfWidth;
        private bool _stopped;
        private bool _moved;
        private bool _judged;
        private float _previousAlong = float.NaN;

        /// <param name="point">Un punto de la línea (la marca).</param>
        /// <param name="crossing">Sentido en que se cruza la línea.</param>
        /// <param name="stoppedSpeed">Velocidad (m/s) por debajo de la que cuenta como detenido.</param>
        /// <param name="within">Metros antes de la línea en los que la parada cuenta (quieto en el garaje no vale).</param>
        /// <param name="halfWidth">Metros a cada lado de la marca en los que la línea existe.</param>
        public StopBeforeLine(Vector2 point, Vector2 crossing, float stoppedSpeed, float within, float halfWidth = 6f)
        {
            _point = point;
            _crossing = crossing.normalized;
            _side = new Vector2(-_crossing.y, _crossing.x);
            _stoppedSpeed = stoppedSpeed;
            _within = within;
            _halfWidth = halfWidth;
        }

        /// <summary>Ya se cruzó la línea (con parada o sin ella): no queda nada por juzgar.</summary>
        public bool Judged => _judged;

        /// <summary>Devuelve true en el instante en que el alumno la cruza sin haber parado.</summary>
        public bool Observe(Vector2 position, float speed)
        {
            if (_judged)
                return false;
            Vector2 offset = position - _point;
            float along = Vector2.Dot(offset, _crossing);
            float previous = _previousAlong;
            _previousAlong = along;
            if (Mathf.Abs(Vector2.Dot(offset, _side)) > _halfWidth)
                return false;
            if (along <= 0f)
            {
                // Solo cuenta parar después de haber rodado: aparecer quieto junto a la línea no es detenerse.
                _stopped |= _moved && speed <= _stoppedSpeed && along >= -_within;
                _moved |= speed > _stoppedSpeed;
                return false;
            }
            bool crossedNow = !float.IsNaN(previous) && previous <= 0f && along - previous <= MaxStep;
            if (!crossedNow)
                return false;
            _judged = true;
            return !_stopped;
        }

        public void Reset()
        {
            _stopped = false;
            _moved = false;
            _judged = false;
            _previousAlong = float.NaN;
        }
    }
}
