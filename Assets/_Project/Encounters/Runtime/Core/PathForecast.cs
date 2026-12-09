using UnityEngine;

namespace RideSafe.Encounters
{
    /// <summary>Algo que se mueve por una trayectoria conocida: dónde estará un punto suyo dentro de unos segundos.</summary>
    public interface IPathMover
    {
        /// <summary>Posición en planta de su punto a <paramref name="along"/> m (delante +, detrás −) dentro de <paramref name="seconds"/> s.</summary>
        Vector2 PositionAfter(float seconds, float along);
        float HalfLength { get; }
        float Radius { get; }
    }

    /// <summary>
    /// ¿Ya es inevitable el contacto? Se avanza al actor por su trayectoria (también cuando gira: extrapolarlo en
    /// recto inventa choques) y al alumno frenando a fondo desde ya. Si aun así se tocan, el alumno perdió el
    /// margen de parada recuperable (M2-C1) y se congela; si todavía puede parar, no se le interrumpe.
    /// </summary>
    public static class PathForecast
    {
        /// <param name="direction">Sentido de marcha del alumno (unitario, en planta).</param>
        /// <param name="braking">Deceleración máxima del vehículo (m/s²); 0 si no puede frenar.</param>
        /// <param name="extraSeconds">Segundos que se sigue mirando después de que el alumno pararía.</param>
        /// <returns>Segundos hasta el contacto inevitable, o +inf si puede evitarlo frenando.</returns>
        public static float UnavoidableContact(IPathMover actor, Vector2 rider, Vector2 direction, float speed,
            float riderRadius, float braking, float extraSeconds, float step)
        {
            float stopTime = braking > 0f ? speed / braking : float.PositiveInfinity;
            float horizon = (braking > 0f ? stopTime : 0f) + extraSeconds;
            float reach = actor.Radius + riderRadius;
            float reachSq = reach * reach;
            for (float t = 0f; t <= horizon + 1e-4f; t += step)
            {
                float travelled = t < stopTime ? speed * t - 0.5f * braking * t * t : speed * stopTime * 0.5f;
                Vector2 r = rider + direction * travelled;
                if ((actor.PositionAfter(t, actor.HalfLength) - r).sqrMagnitude <= reachSq
                    || (actor.PositionAfter(t, -actor.HalfLength) - r).sqrMagnitude <= reachSq)
                    return t;
            }
            return float.PositiveInfinity;
        }
    }
}
