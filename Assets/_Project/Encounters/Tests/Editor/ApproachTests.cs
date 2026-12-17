using NUnit.Framework;
using RideSafe.Encounters;
using UnityEngine;

namespace RideSafe.Encounters.Tests
{
    public class ApproachTests
    {
        private static readonly Vector3 Crossing = new Vector3(4.7f, 0f, 320f);
        private static readonly Vector3 North = Vector3.forward;

        [Test]
        public void A_rider_waiting_short_of_the_crossing_is_before_it()
        {
            Assert.That(Approach.IsBefore(new Vector3(4.7f, 0f, 311f), Crossing, North), Is.True);
        }

        [Test]
        public void A_rider_who_already_rode_through_is_not()
        {
            Assert.That(Approach.IsBefore(new Vector3(4.7f, 0f, 330f), Crossing, North), Is.False);
        }

        [Test]
        public void Height_does_not_matter()
        {
            Assert.That(Approach.IsBefore(new Vector3(4.7f, 3f, 311f), Crossing, North), Is.True);
        }
    }
}
