using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace CachacosInteractive.Traffic.Tests
{
    public class ConflictSolverTests
    {
        static Polyline Line(float x0, float z0, float x1, float z1)
            => new Polyline(new[] { new Vector3(x0, 0, z0), new Vector3(x1, 0, z1) });

        [Test]
        public void Conflicts_CrossingPaths()
        {
            var r = ConflictSolver.Compute(new List<Polyline> { Line(-5, 0, 5, 0), Line(0, -5, 0, 5) });
            CollectionAssert.Contains(r, new Vector2Int(0, 1));
        }

        [Test]
        public void Conflicts_SharedStart_NotConflict()
        {
            var r = ConflictSolver.Compute(new List<Polyline> { Line(0, 0, 5, 5), Line(0, 0, -5, 5) });
            Assert.IsEmpty(r);
        }

        [Test]
        public void Conflicts_SharedEnd_Merge_IsConflict()
        {
            var r = ConflictSolver.Compute(new List<Polyline> { Line(-5, 0, 0, 5), Line(5, 0, 0, 5) });
            CollectionAssert.Contains(r, new Vector2Int(0, 1));
        }

        [Test]
        public void Conflicts_Parallel_None()
        {
            var r = ConflictSolver.Compute(new List<Polyline> { Line(-5, 0, 5, 0), Line(-5, 3, 5, 3) });
            Assert.IsEmpty(r);
        }
    }
}
