using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Items;
using AshenVeil.Progression;
using AshenVeil.Runes;
using AshenVeil.Save;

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

        [Header("Tiered drops (stage 4)")]
        [Tooltip("Injected from EnemyData for normal/elite enemies; assigned directly on the boss.")]
        [SerializeField] private DropProfileData dropProfile;

        [Tooltip("Runtime item/rune catalog. Build Save System keeps this list current.")]
        [SerializeField] private SaveRegistry registry;

        [Tooltip("World prefab used for hidden rune drops. Runes bypass the equipment inventory.")]
        [SerializeField] private RuneDrop runeDropPrefab;

        private Health health;
        private System.Random rng;

        public DropProfileData DropProfile => dropProfile;
        public SaveRegistry Registry => registry;
        public RuneDrop RuneDropPrefab => runeDropPrefab;

        private void Awake()
        {
            health = GetComponent<Health>();
            rng = new System.Random(unchecked(System.Environment.TickCount * 397 ^ GetInstanceID()));
        }

        /// <summary>Injects the enemy tier profile. Called by EnemyController.ApplyDefinition.</summary>
        public void Configure(DropProfileData profile)
        {
            dropProfile = profile;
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
            if (dropProfile != null)
            {
                SpawnTieredDrops();
                return;
            }

            SpawnLegacyEquipmentDrop();
        }

        private void SpawnTieredDrops()
        {
            if (rng == null)
            {
                rng = new System.Random(unchecked(System.Environment.TickCount * 397 ^ GetInstanceID()));
            }

            Vector3 spawnPosition = transform.position;
            if (dropPrefab != null && registry != null
                && DropResolver.RollEquipmentGate(dropProfile, rng)
                && DropResolver.TryRollRarity(dropProfile, rng, out ItemRarity rarity))
            {
                ItemData item = DropResolver.PickItemOfRarity(registry.Items, rarity, rng);
                if (item != null)
                {
                    ItemDrop itemDrop = Instantiate(dropPrefab, spawnPosition, Quaternion.identity);
                    itemDrop.Initialize(item);
                    RunTelemetry.RecordEquipmentDrop(item.Rarity);
                }
            }

            // Independent roll: one kill can drop equipment, a rune, both, or neither.
            if (runeDropPrefab != null && registry != null
                && DropResolver.RollRuneGate(dropProfile, rng))
            {
                SkillRuneData rune = DropResolver.PickRune(registry.Runes, rng);
                if (rune != null)
                {
                    RuneDrop runeDrop = Instantiate(runeDropPrefab,
                        spawnPosition + new Vector3(0.35f, 0f, 0f), Quaternion.identity);
                    runeDrop.Initialize(rune);
                    RunTelemetry.RecordRuneDrop(rune.RuneId);
                }
            }
        }

        private void SpawnLegacyEquipmentDrop()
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
            RunTelemetry.RecordEquipmentDrop(rolled.Rarity);
        }
    }
}
