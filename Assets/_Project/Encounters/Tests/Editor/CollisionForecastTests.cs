using NUnit.Framework;
using RideSafe.Encounters;
using UnityEngine;

namespace RideSafe.Encounters.Tests
{
    public class CollisionForecastTests
    {
        [Test]
        public void Head_on_at_ten_meters_touches_in_point_nine_seconds()
        {
            var bike = new Mover(new Vector2(0f, 0f), new Vector2(0f, 5f), 0.5f);
            var car = new Mover(new Vector2(0f, 10f), new Vector2(0f, -5f), 0.5f);

            Assert.That(CollisionForecast.TimeToContact(bike, car), Is.EqualTo(0.9f).Within(0.01f));
        }

        [Test]
        public void Parallel_movers_never_touch()
        {
            var bike = new Mover(new Vector2(0f, 0f), new Vector2(0f, 5f), 0.5f);
            var car = new Mover(new Vector2(3f, 0f), new Vector2(0f, 5f), 0.5f);

            Assert.That(CollisionForecast.TimeToContact(bike, car), Is.EqualTo(float.PositiveInfinity));
        }

        [Test]
        public void Overlapping_movers_touch_now()
        {
            var bike = new Mover(new Vector2(0f, 0f), Vector2.zero, 0.5f);
            var car = new Mover(new Vector2(0.5f, 0f), Vector2.zero, 0.5f);

            Assert.That(CollisionForecast.TimeToContact(bike, car), Is.EqualTo(0f));
        }

        [Test]
        public void Movers_going_apart_never_touch()
        {
            var bike = new Mover(new Vector2(0f, 0f), new Vector2(0f, -5f), 0.5f);
            var car = new Mover(new Vector2(0f, 10f), new Vector2(0f, 5f), 0.5f);

            Assert.That(CollisionForecast.TimeToContact(bike, car), Is.EqualTo(float.PositiveInfinity));
        }
    }
}
