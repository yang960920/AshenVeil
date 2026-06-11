using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Items;

namespace AshenVeil.Loot
{
    /// <summary>
    /// Subscribes to <see cref="Health.OnDied"/> and spawns an ItemDrop prefab at the death position
    /// using a roll from the assigned <see cref="LootTableData"/>.
    /// Attach to: Enemy_HollowThrall.prefab (and any future enemy that should drop loot).
    ///
    /// Designed so that enemy death proceeds normally even when:
    /// - <c>lootTable</c> is null,
    /// - the roll returns null (no entry won the roll),
    /// - <c>dropPrefab</c> is null.
    /// In all of those cases the dropper silently no-ops; EnemyController.HandleDeath still destroys
    /// the enemy via its own Health.OnDied subscription.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class LootDropper : MonoBehaviour
    {
        [Tooltip("Loot table consulted on death. If null, no drop is spawned.")]
        [SerializeField] private LootTableData lootTable;

        [Tooltip("Prefab instantiated at the death position when a roll wins. If null, no drop is spawned.")]
        [SerializeField] private ItemDrop dropPrefab;

        [Tooltip("Probability (0..1) that this enemy drops anything at all. 1 = always consult the table. Rarity distribution lives in the table weights; this gate only decides whether a drop happens.")]
        [Range(0f, 1f)]
        [SerializeField] private float dropChance = 1f;

        private Health health;

        private void Awake()
        {
            health = GetComponent<Health>();
        }

        private void OnEnable()
        {
            if (health != null)
            {
                health.OnDied += HandleDeath;
            }
        }

        private void OnDisable()
        {
            if (health != null)
            {
                health.OnDied -= HandleDeath;
            }
        }

        private void HandleDeath()
        {
            if (dropPrefab == null)
            {
                return;
            }

            if (Random.value > dropChance)
            {
                return;
            }

            ItemData rolled = LootRoller.RollOne(lootTable);
            if (rolled == null)
            {
                return;
            }

            // Capture position now: Unity defers Destroy(gameObject) (called by EnemyController.HandleDeath
            // via the same OnDied event) until end-of-frame, so transform is still valid here.
            Vector3 spawnPosition = transform.position;
            ItemDrop drop = Instantiate(dropPrefab, spawnPosition, Quaternion.identity);
            drop.Initialize(rolled);
        }
    }
}
