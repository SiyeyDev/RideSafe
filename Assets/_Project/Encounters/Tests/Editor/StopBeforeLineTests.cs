using NUnit.Framework;
using RideSafe.Encounters;
using UnityEngine;

namespace RideSafe.Encounters.Tests
{
    public class StopBeforeLineTests
    {
        // Línea en x = 8.7 que se cruza yendo hacia −x, como la acera de T1.
        private static StopBeforeLine Line() => new StopBeforeLine(new Vector2(8.7f, 30f), new Vector2(-1f, 0f), 0.3f, 2.5f);

        [Test]
        public void Crossing_without_stopping_breaks_the_rule()
        {
            StopBeforeLine line = Line();

            Assert.That(line.Observe(new Vector2(10f, 30f), 3f), Is.False);
            Assert.That(line.Observe(new Vector2(8.5f, 30f), 3f), Is.True);
        }

        [Test]
        public void Stopping_before_the_line_keeps_it()
        {
            StopBeforeLine line = Line();

            line.Observe(new Vector2(10.5f, 30f), 2f);
            line.Observe(new Vector2(9.5f, 30f), 0.1f);

            Assert.That(line.Observe(new Vector2(8.5f, 30f), 2f), Is.False);
        }

        [Test]
        public void Starting_still_next_to_the_line_is_not_a_stop()
        {
            // El garaje de la casa nueva de Daniel (16-12) queda a 2 m del andén: aparecer ahí quieto no es haber parado.
            StopBeforeLine line = Line();
            line.Observe(new Vector2(10.7f, 30f), 0f);
            line.Observe(new Vector2(9.7f, 30f), 2f);

            Assert.That(line.Observe(new Vector2(8.5f, 30f), 2f), Is.True);
        }

        [Test]
        public void A_stop_far_from_the_line_does_not_count()
        {
            StopBeforeLine line = Line();
            line.Observe(new Vector2(13f, 30f), 0f); // quieto dentro del garaje, a 4.3 m
            line.Observe(new Vector2(11.5f, 30f), 2f);
            line.Observe(new Vector2(10f, 30f), 2f);

            Assert.That(line.Observe(new Vector2(8.5f, 30f), 2f), Is.True);
        }

        [Test]
        public void A_stop_after_the_line_does_not_count()
        {
            StopBeforeLine line = Line();
            line.Observe(new Vector2(8.5f, 30f), 0f);

            Assert.That(line.Observe(new Vector2(8f, 30f), 2f), Is.False, "ya estaba pasada: no se juzga dos veces");
            line.Reset();
            Assert.That(line.Observe(new Vector2(10f, 30f), 2f), Is.False);
            Assert.That(line.Observe(new Vector2(8.5f, 30f), 2f), Is.True, "tras reiniciar vuelve a exigir la parada");
        }

        [Test]
        public void Being_placed_past_the_line_is_not_crossing_it()
        {
            StopBeforeLine line = Line();

            Assert.That(line.Observe(new Vector2(4.7f, 252f), 0f), Is.False, "el checkpoint de T2, lejos y del otro lado");
            Assert.That(line.Observe(new Vector2(4.7f, 260f), 8f), Is.False);
        }

        [Test]
        public void Crossing_far_to_the_side_of_the_mark_is_ignored()
        {
            StopBeforeLine line = Line();
            line.Observe(new Vector2(10f, 60f), 3f);

            Assert.That(line.Observe(new Vector2(8.5f, 60f), 3f), Is.False, "30 m al costado de la marca");
        }

        [Test]
        public void It_is_broken_only_once_per_attempt()
        {
            StopBeforeLine line = Line();
            line.Observe(new Vector2(10f, 30f), 3f);
            line.Observe(new Vector2(8.5f, 30f), 3f);

            Assert.That(line.Observe(new Vector2(7f, 30f), 3f), Is.False);
        }
    }
}
