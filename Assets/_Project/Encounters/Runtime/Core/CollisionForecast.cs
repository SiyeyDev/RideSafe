using UnityEngine;

namespace RideSafe.Encounters
{
    /// <summary>Algo que se mueve en planta (XZ), con su radio de contacto.</summary>
    public readonly struct Mover
    {
        public readonly Vector2 Position;
        public readonly Vector2 Velocity;
        public readonly float Radius;

        public Mover(Vector2 position, Vector2 velocity, float radius)
        {
            Position = position;
            Velocity = velocity;
            Radius = radius;
        }

        public static Mover FromWorld(Vector3 position, Vector3 velocity, float radius) =>
            new Mover(new Vector2(position.x, position.z), new Vector2(velocity.x, velocity.z), radius);
    }

    public static class CollisionForecast
    {
        /// <summary>Segundos hasta que los dos círculos se toquen si nadie cambia de velocidad; +inf si nunca.</summary>
        public static float TimeToContact(Mover a, Mover b)
        {
            Vector2 gap = b.Position - a.Position;
            Vector2 closing = b.Velocity - a.Velocity;
            float reach = a.Radius + b.Radius;
            float c = gap.sqrMagnitude - reach * reach;
            if (c <= 0f)
                return 0f;
            float aq = closing.sqrMagnitude;
            float bq = 2f * Vector2.Dot(gap, closing);
            float discriminant = bq * bq - 4f * aq * c;
            if (aq < 1e-6f || bq >= 0f || discriminant < 0f)
                return float.PositiveInfinity;
            return (-bq - Mathf.Sqrt(discriminant)) / (2f * aq);
        }
    }
}
