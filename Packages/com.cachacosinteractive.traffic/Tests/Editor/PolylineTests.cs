using NUnit.Framework;
using UnityEngine;

namespace CachacosInteractive.Traffic.Tests
{
    public class PolylineTests
    {
        [Test]
        public void Length_SumsSegments()
        {
            var p = new Polyline(new[] { Vector3.zero, new Vector3(0, 0, 10), new Vector3(10, 0, 10) });
            Assert.AreEqual(20f, p.Length, 1e-4f);
        }

        [Test]
        public void Sample_Midpoint_ReturnsPointAndTangent()
        {
            var p = new Polyline(new[] { Vector3.zero, new Vector3(0, 0, 10) });
            p.Sample(5, out var pos, out var tan);
            Assert.AreEqual(5f, pos.z, 1e-4f);
            Assert.AreEqual(1f, tan.z, 1e-4f);
        }

        [Test]
        public void Sample_SecondSegment_InterpolatesCorrectly()
        {
            var p = new Polyline(new[] { Vector3.zero, new Vector3(0, 0, 10), new Vector3(10, 0, 10) });
            p.Sample(15, out var pos, out var tan);
            Assert.AreEqual(5f, pos.x, 1e-4f);
            Assert.AreEqual(10f, pos.z, 1e-4f);
            Assert.AreEqual(1f, tan.x, 1e-4f);
        }

        [Test]
        public void Sample_BeyondEnd_Clamps()
        {
            var p = new Polyline(new[] { Vector3.zero, new Vector3(0, 0, 10) });
            p.Sample(99, out var pos, out _);
            Assert.AreEqual(10f, pos.z, 1e-4f);
        }

        [Test]
        public void Sample_SinglePoint_DoesNotThrow()
        {
            var p = new Polyline(new[] { new Vector3(1, 2, 3) });
            p.Sample(5, out var pos, out var tan);
            Assert.AreEqual(new Vector3(1, 2, 3), pos);
            Assert.AreEqual(Vector3.forward, tan);
        }

        [Test]
        public void ClosestDistance_Projects()
        {
            var p = new Polyline(new[] { Vector3.zero, new Vector3(0, 0, 10) });
            float d = p.ClosestDistance(new Vector3(3, 0, 4), out float sq);
            Assert.AreEqual(4f, d, 1e-4f);
            Assert.AreEqual(9f, sq, 1e-4f);
        }

        [Test]
        public void Intersects2D_Cross()
        {
            var a = new Polyline(new[] { new Vector3(-5, 0, 0), new Vector3(5, 0, 0) });
            var b = new Polyline(new[] { new Vector3(0, 3, -5), new Vector3(0, 3, 5) });
            Assert.IsTrue(a.Intersects2D(b, out var da, out var db));
            Assert.AreEqual(5f, da, 1e-3f);
            Assert.AreEqual(5f, db, 1e-3f);
        }

        [Test]
        public void Intersects2D_Parallel_False()
        {
            var a = new Polyline(new[] { new Vector3(-5, 0, 0), new Vector3(5, 0, 0) });
            var b = new Polyline(new[] { new Vector3(-5, 0, 2), new Vector3(5, 0, 2) });
            Assert.IsFalse(a.Intersects2D(b, out _, out _));
        }
    }
}
