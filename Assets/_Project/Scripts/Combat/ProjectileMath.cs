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

            Vector2 center = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
            if (count == 1)
            {
                return new[] { center };
            }

            float spread = Mathf.Abs(totalSpreadDegrees);
            var directions = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                // Evenly spaced from -spread/2 to +spread/2 inclusive.
                float angle = -spread * 0.5f + spread * i / (count - 1);
                directions[i] = Rotate(center, angle);
            }
            return directions;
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
