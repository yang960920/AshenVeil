using NUnit.Framework;
using UnityEngine;
using AshenVeil.Combat;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>Covers the projectile fan-spread geometry used by multi-shot skills.</summary>
    public class ProjectileMathTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void SpreadDirections_SingleShot_FliesStraight()
        {
            Vector2[] directions = ProjectileMath.SpreadDirections(Vector2.up, 1, 40f);
            Assert.AreEqual(1, directions.Length);
            Assert.AreEqual(0f, (directions[0] - Vector2.up).magnitude, Tolerance);
        }

        [Test]
        public void SpreadDirections_ZeroCount_ReturnsEmpty()
        {
            Assert.AreEqual(0, ProjectileMath.SpreadDirections(Vector2.right, 0, 40f).Length);
        }

        [Test]
        public void SpreadDirections_ZeroDirection_FallsBackToRight()
        {
            Vector2[] directions = ProjectileMath.SpreadDirections(Vector2.zero, 1, 0f);
            Assert.AreEqual(0f, (directions[0] - Vector2.right).magnitude, Tolerance);
        }

        [Test]
        public void SpreadDirections_AllNormalized()
        {
            Vector2[] directions = ProjectileMath.SpreadDirections(new Vector2(3f, 4f), 5, 40f);
            foreach (Vector2 direction in directions)
            {
                Assert.AreEqual(1f, direction.magnitude, Tolerance);
            }
        }

        [Test]
        public void SpreadDirections_EndpointsSitAtHalfSpread()
        {
            // 5 shots over 40 degrees centered on +X: endpoints at -20 and +20 degrees.
            Vector2[] directions = ProjectileMath.SpreadDirections(Vector2.right, 5, 40f);
            float firstAngle = Vector2.SignedAngle(Vector2.right, directions[0]);
            float lastAngle = Vector2.SignedAngle(Vector2.right, directions[4]);
            Assert.AreEqual(-20f, firstAngle, 0.01f);
            Assert.AreEqual(20f, lastAngle, 0.01f);
        }

        [Test]
        public void SpreadDirections_MiddleShotFliesStraight()
        {
            Vector2[] directions = ProjectileMath.SpreadDirections(Vector2.up, 5, 40f);
            Assert.AreEqual(0f, (directions[2] - Vector2.up).magnitude, Tolerance);
        }

        [Test]
        public void SpreadDirections_NegativeSpread_TreatedAsPositive()
        {
            Vector2[] positive = ProjectileMath.SpreadDirections(Vector2.right, 3, 30f);
            Vector2[] negative = ProjectileMath.SpreadDirections(Vector2.right, 3, -30f);
            for (int i = 0; i < 3; i++)
            {
                Assert.AreEqual(0f, (positive[i] - negative[i]).magnitude, Tolerance);
            }
        }

        [Test]
        public void Rotate_QuarterTurn_IsCounterClockwise()
        {
            Vector2 rotated = ProjectileMath.Rotate(Vector2.right, 90f);
            Assert.AreEqual(0f, (rotated - Vector2.up).magnitude, Tolerance);
        }

        [Test]
        public void FillSpreadDirections_MatchesAllocatingVariant()
        {
            Vector2[] allocated = ProjectileMath.SpreadDirections(new Vector2(3f, 4f), 5, 40f);
            var buffer = new Vector2[8];

            int written = ProjectileMath.FillSpreadDirections(new Vector2(3f, 4f), 5, 40f, buffer);

            Assert.AreEqual(5, written);
            for (int i = 0; i < written; i++)
            {
                Assert.AreEqual(0f, (allocated[i] - buffer[i]).magnitude, Tolerance);
            }
        }

        [Test]
        public void FillSpreadDirections_ClampsToBufferLength()
        {
            var buffer = new Vector2[3];
            int written = ProjectileMath.FillSpreadDirections(Vector2.right, 5, 40f, buffer);
            Assert.AreEqual(3, written);
        }

        [Test]
        public void FillSpreadDirections_NullBufferOrZeroCount_WritesNothing()
        {
            Assert.AreEqual(0, ProjectileMath.FillSpreadDirections(Vector2.right, 3, 40f, null));
            Assert.AreEqual(0, ProjectileMath.FillSpreadDirections(Vector2.right, 0, 40f, new Vector2[4]));
        }
    }
}
