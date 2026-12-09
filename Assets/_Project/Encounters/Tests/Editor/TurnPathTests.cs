using NUnit.Framework;
using RideSafe.Encounters;
using UnityEngine;

namespace RideSafe.Encounters.Tests
{
    public class TurnPathTests
    {
        private static readonly Vector3 Start = new Vector3(0f, 0f, 40f);
        private static readonly Vector3 Corner = new Vector3(0f, 0f, 0f);
        private static readonly Vector3 End = new Vector3(20f, 0f, 0f);

        [Test]
        public void Path_starts_at_the_start_and_ends_at_the_end()
        {
            Vector3[] path = TurnPath.Build(Start, Corner, End, 6f);

            Assert.That(path[0], Is.EqualTo(Start));
            Assert.That(path[path.Length - 1], Is.EqualTo(End));
        }

        [Test]
        public void The_corner_is_rounded_with_the_radius()
        {
            Vector3[] path = TurnPath.Build(Start, Corner, End, 6f);

            float closest = float.MaxValue;
            foreach (Vector3 p in path)
                closest = Mathf.Min(closest, Vector3.Distance(p, Corner));
            Assert.That(closest, Is.GreaterThan(1f), "no pasa por la esquina");
            Assert.That(closest, Is.LessThan(3f), "pero la sigue de cerca");
        }

        [Test]
        public void No_segment_turns_more_than_thirty_degrees()
        {
            Vector3[] path = TurnPath.Build(Start, Corner, End, 6f);

            for (int i = 2; i < path.Length; i++)
                Assert.That(Vector3.Angle(path[i - 1] - path[i - 2], path[i] - path[i - 1]), Is.LessThanOrEqualTo(30f));
        }
    }
}
