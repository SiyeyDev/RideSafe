using NUnit.Framework;
using RideSafe.Encounters;
using UnityEngine;

namespace RideSafe.Encounters.Tests
{
    public class PathForecastTests
    {
        private const float RiderRadius = 0.6f;
        private const float Step = 0.05f;
        private static readonly Vector2 North = new Vector2(0f, 1f);

        /// <summary>Auto que va hacia −z por x=0 y, al llegar a z=10, gira a la izquierda del conductor (+x).</summary>
        private sealed class TurningCar : IPathMover
        {
            private readonly float _start, _speed;
            public TurningCar(float startZ, float speed) { _start = startZ; _speed = speed; }
            public float HalfLength => 1.1f;
            public float Radius => 1f;

            public Vector2 PositionAfter(float seconds, float along)
            {
                float d = _speed * seconds + along;     // metros recorridos desde (0, _start)
                float beyond = d - (_start - 10f);      // metros pasada la esquina (0, 10)
                return beyond <= 0f ? new Vector2(0f, _start - d) : new Vector2(beyond, 10f);
            }
        }

        [Test]
        public void A_rider_waiting_beside_the_turn_is_not_hit()
        {
            // A 2 m de la esquina: extrapolado en recto, el auto pasaría por (0, 6) junto al alumno.
            var car = new TurningCar(12f, 10f);

            float t = PathForecast.UnavoidableContact(car, new Vector2(-1f, 6f), North, 0f, RiderRadius, 4f, 1f, Step);

            Assert.That(t, Is.EqualTo(float.PositiveInfinity));
        }

        [Test]
        public void A_rider_stopped_in_the_exit_lane_is_hit()
        {
            var car = new TurningCar(14f, 10f);

            float t = PathForecast.UnavoidableContact(car, new Vector2(4f, 10f), North, 0f, RiderRadius, 4f, 1f, Step);

            Assert.That(t, Is.GreaterThan(0f).And.LessThan(1f));
        }

        [Test]
        public void A_rider_who_cannot_brake_meets_a_parked_car()
        {
            var car = new TurningCar(10f, 0f); // parado en la esquina, morro en (1.1, 10)

            float t = PathForecast.UnavoidableContact(car, Vector2.zero, North, 5f, RiderRadius, 0f, 3f, Step);

            // (10 − 5t)² ≤ 1.6² − 1.1² → t ≈ 1.77 s.
            Assert.That(t, Is.EqualTo(1.77f).Within(0.06f));
        }

        [Test]
        public void A_rider_who_can_still_stop_in_time_is_not_frozen()
        {
            var car = new TurningCar(10f, 0f);

            // A 5 m/s frenando a 4 m/s² para en 3.1 m, lejos del auto: aún tiene margen.
            float t = PathForecast.UnavoidableContact(car, Vector2.zero, North, 5f, RiderRadius, 4f, 3f, Step);

            Assert.That(t, Is.EqualTo(float.PositiveInfinity));
        }

        [Test]
        public void A_rider_too_close_to_stop_is_frozen()
        {
            var car = new TurningCar(10f, 0f);

            // A 8 m/s necesita 8 m para parar y el auto está a 7.3 m: el contacto ya es inevitable.
            float t = PathForecast.UnavoidableContact(car, new Vector2(0f, 1f), North, 8f, RiderRadius, 4f, 3f, Step);

            Assert.That(t, Is.LessThan(float.PositiveInfinity));
        }

        [Test]
        public void Touching_counts_the_side_of_the_car_not_only_its_ends()
        {
            var car = new TurningCar(30f, 0f); // en recto, de (0, 28.9) a (0, 31.1)

            // Junto al centro del costado: a 1.86 m de la punta y de la cola, pero a 1.5 m del cuerpo.
            Assert.IsTrue(PathForecast.Touching(car, new Vector2(1.5f, 30f), RiderRadius));
            Assert.IsFalse(PathForecast.Touching(car, new Vector2(2f, 30f), RiderRadius), "a 2 m no lo toca");
            Assert.IsFalse(PathForecast.Touching(car, new Vector2(0f, 26f), RiderRadius), "delante, sin llegar");
        }
    }
}
