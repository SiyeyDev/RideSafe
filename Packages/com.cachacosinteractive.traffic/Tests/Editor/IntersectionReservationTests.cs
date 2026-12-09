using NUnit.Framework;
using UnityEngine;

namespace CachacosInteractive.Traffic.Tests
{
    public class IntersectionReservationTests
    {
        [Test]
        public void Reserve_NoConflict_Grants()
        {
            var r = new IntersectionReservations(2, new Vector2Int[0], 8);
            Assert.IsTrue(r.TryReserve("a", 0, 0, 0));
            Assert.IsTrue(r.TryReserve("b", 1, 0, 0));
        }

        [Test]
        public void Reserve_Conflict_DeniesUntilReleased()
        {
            var r = new IntersectionReservations(2, new[] { new Vector2Int(0, 1) }, 8);
            Assert.IsTrue(r.TryReserve("a", 0, 0, 0));
            Assert.IsFalse(r.TryReserve("b", 1, 0, 0.1f));
            r.Release("a");
            Assert.IsTrue(r.TryReserve("b", 1, 0, 0.2f));
        }

        [Test]
        public void Reserve_SameConnector_IsShared()
        {
            // Two vehicles following each other through the same connector do not conflict.
            var r = new IntersectionReservations(1, new Vector2Int[0], 8);
            Assert.IsTrue(r.TryReserve("a", 0, 0, 0));
            Assert.IsTrue(r.TryReserve("b", 0, 0, 0));
        }

        [Test]
        public void Reserve_HigherPriorityWaiter_Wins()
        {
            var r = new IntersectionReservations(3, new[] { new Vector2Int(0, 1), new Vector2Int(1, 2) }, 8);
            r.TryReserve("x", 2, 0, 0);
            Assert.IsFalse(r.TryReserve("hi", 1, 5, 0));
            Assert.IsFalse(r.TryReserve("lo", 0, 0, 0.1f));
        }

        [Test]
        public void Reserve_EqualPriority_EarlierArrivalWins()
        {
            var r = new IntersectionReservations(3, new[] { new Vector2Int(0, 1), new Vector2Int(1, 2) }, 8);
            r.TryReserve("x", 2, 0, 0);
            Assert.IsFalse(r.TryReserve("first", 1, 0, 0));
            r.Release("x");
            Assert.IsFalse(r.TryReserve("second", 0, 0, 0.5f));
            Assert.IsTrue(r.TryReserve("first", 1, 0, 0.6f));
        }

        [Test]
        public void Reserve_StaleWaiter_IsDropped()
        {
            var r = new IntersectionReservations(2, new[] { new Vector2Int(0, 1) }, 8);
            r.TryReserve("x", 0, 0, 0);
            Assert.IsFalse(r.TryReserve("gone", 1, 9, 0)); // waiter with high priority then disappears
            r.Release("x");
            Assert.IsTrue(r.TryReserve("late", 0, 0, 5f)); // "gone" not refreshed for > 1 s
        }

        [Test]
        public void Reserve_Deadlock_TimeoutGrants()
        {
            var r = new IntersectionReservations(2, new[] { new Vector2Int(0, 1) }, 2);
            r.TryReserve("stuck", 0, 0, 0);
            for (float t = 0; t < 4.5f; t += 0.5f) r.TryReserve("w", 1, 0, t);
            Assert.IsTrue(r.TryReserve("w", 1, 0, 4.5f));
        }

        [Test]
        public void Release_UnknownWho_DoesNotThrow()
        {
            var r = new IntersectionReservations(1, new Vector2Int[0], 8);
            Assert.DoesNotThrow(() => r.Release("nobody"));
            Assert.DoesNotThrow(() => r.Cancel("nobody"));
        }

        [Test]
        public void Reserve_InvalidConnector_Denies()
        {
            var r = new IntersectionReservations(1, new Vector2Int[0], 8);
            Assert.IsFalse(r.TryReserve("a", 5, 0, 0));
        }
    }
}
