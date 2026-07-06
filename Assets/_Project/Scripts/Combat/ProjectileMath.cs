using UnityEngine;

namespace AshenVeil.Combat
{
    /// <summary>
    /// Pure math helpers for projectile spawning. Unity-scene-free so EditMode tests can cover
    /// the fan-spread geometry that Cinder Storm and future multi-shot skills rely on.
    /// </summary>
    public static class ProjectileMath
    {
        /// <summary>
        /// Returns normalized firing directions for a fan of projectiles centered on
        /// <paramref name="direction"/>. One projectile flies straight along the direction;
        /// multiple are spaced evenly across <paramref name="totalSpreadDegrees"/>.
        /// A zero direction falls back to +X; non-positive counts return an empty array.
        /// </summary>
        public static Vector2[] SpreadDirections(Vector2 direction, int count, float totalSpreadDegrees)
        {
            if (count <= 0)
            {
                return new Vector2[0];
            }

            var directions = new Vector2[count];
            FillSpreadDirections(direction, count, totalSpreadDegrees, directions);
            return directions;
        }

        /// <summary>
        /// Non-allocating variant of <see cref="SpreadDirections"/>: fills <paramref name="results"/>
        /// with the same fan geometry and returns the count written (clamped to the buffer length).
        /// Hot-path callers (ProjectilePool - ranged enemies fire constantly on the big grid) pass a
        /// reusable buffer so every shot stops costing a heap allocation.
        /// </summary>
        public static int FillSpreadDirections(Vector2 direction, int count, float totalSpreadDegrees, Vector2[] results)
        {
            if (results == null || count <= 0)
            {
                return 0;
            }
            count = Mathf.Min(count, results.Length);

            Vector2 center = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            if (count == 1)
            {
                results[0] = center;
                return 1;
            }

            float spread = Mathf.Abs(totalSpreadDegrees);
            for (int i = 0; i < count; i++)
            {
                // Evenly spaced from -spread/2 to +spread/2 inclusive.
                float angle = -spread * 0.5f + spread * i / (count - 1);
                results[i] = Rotate(center, angle);
            }
            return count;
        }

        /// <summary>Rotates a vector by the given angle in degrees (counter-clockwise).</summary>
        public static Vector2 Rotate(Vector2 vector, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);
            return new Vector2(vector.x * cos - vector.y * sin, vector.x * sin + vector.y * cos);
        }
    }
}
