using System.Collections.Generic;
using UnityEngine;

namespace AshenVeil.Combat
{
    /// <summary>
    /// Pool of reusable <see cref="Projectile"/> instances, mirroring the DamageTextPool pattern.
    /// One pool object lives in each gameplay scene.
    /// Attach to: ProjectilePool.prefab (placed once per gameplay scene).
    /// Callers use the static <see cref="SpawnSpread"/>; the pool handles instantiation and recycling.
    /// </summary>
    public class ProjectilePool : MonoBehaviour
    {
        [Tooltip("Prefab spawned for every shot. Must have a Projectile component on the root.")]
        [SerializeField] private Projectile projectilePrefab;

        [Tooltip("Initial pool size pre-warmed on Awake.")]
        [SerializeField] private int prewarmCount = 16;

        private static ProjectilePool instance;

        private readonly Queue<Projectile> available = new Queue<Projectile>();

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning("Duplicate ProjectilePool detected; disabling extra instance.", this);
                enabled = false;
                return;
            }

            instance = this;

            if (projectilePrefab == null)
            {
                Debug.LogError("ProjectilePool has no prefab assigned; projectile skills will fire nothing.", this);
                return;
            }

            for (int i = 0; i < prewarmCount; i++)
            {
                available.Enqueue(CreateInstance());
            }
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        /// <summary>
        /// Fires a fan of projectiles centered on the direction (one flies straight when count is 1).
        /// Safe to call when no pool exists in the scene: logs once per call and fires nothing.
        /// </summary>
        public static void SpawnSpread(Vector2 origin, Vector2 direction, int count, float totalSpreadDegrees,
            float attackValue, float damageMultiplier, float speed, float maxDistance, LayerMask targetLayers)
        {
            if (instance == null || instance.projectilePrefab == null)
            {
                Debug.LogWarning("ProjectilePool is missing from the scene; place ProjectilePool.prefab to enable projectile skills.");
                return;
            }

            Vector2[] directions = ProjectileMath.SpreadDirections(direction, count, totalSpreadDegrees);
            for (int i = 0; i < directions.Length; i++)
            {
                Projectile projectile = instance.available.Count > 0 ? instance.available.Dequeue() : instance.CreateInstance();
                projectile.Launch(origin, directions[i], attackValue, damageMultiplier, speed, maxDistance, targetLayers, instance);
            }
        }

        /// <summary>Returns a projectile to the pool. Called by Projectile on hit or end of flight.</summary>
        public void Return(Projectile projectile)
        {
            if (projectile == null)
            {
                return;
            }

            projectile.gameObject.SetActive(false);
            available.Enqueue(projectile);
        }

        private Projectile CreateInstance()
        {
            Projectile projectile = Instantiate(projectilePrefab, transform);
            projectile.gameObject.SetActive(false);
            return projectile;
        }

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            if (prewarmCount < 0) prewarmCount = 0;
        }
    }
}
