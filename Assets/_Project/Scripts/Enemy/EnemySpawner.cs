using System;
using System.Collections.Generic;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Progression;
using AshenVeil.World;

namespace AshenVeil.Enemy
{
    /// <summary>
    /// Populates its room: spawns enemy prefab instances scattered in a ring around this
    /// GameObject's position on scene start, and injects the player target into each instance
    /// (EnemyController.SetTarget + XpReward.SetTarget) so spawned enemies never rely on the
    /// Find-by-tag fallback. There is deliberately NO over-time respawn (owner decision
    /// 2026-07-03), and kills are recorded in the runtime-only <see cref="DungeonFieldState"/>
    /// ledger so a cleared room STAYS cleared across town round trips: Start spawns only
    /// initialCount minus the recorded kills. The healer's explicit dungeon reset wipes the
    /// ledger (MapResetService), and <see cref="ResetField"/> wipes this spawner's entry before
    /// respawning the full population (mid-play regenerate).
    /// Attach to: the "EnemySpawner_R#" GameObjects baked by DungeonGridBuilder (02_Dungeon01_RuinedOutskirts).
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        /// <summary>One weighted roster row: which EnemyData variant to apply and how often.</summary>
        [Serializable]
        public struct RosterEntry
        {
            [Tooltip("Variant applied to the spawned instance via EnemyController.ApplyDefinition.")]
            [SerializeField] private EnemyData data;

            [Tooltip("Relative weight. Larger weight = more frequent. Negative values are clamped to 0.")]
            [SerializeField] private int weight;

            public EnemyData Data => data;
            public int Weight => weight;
        }

        [Header("What to Spawn")]
        [Tooltip("Enemy prefab instantiated by this spawner. Assign Enemy_Base.prefab (roster variants) or Enemy_HollowThrall.prefab (legacy).")]
        [SerializeField] private EnemyController enemyPrefab;

        [Tooltip("Weighted enemy variants. Each spawn picks one and applies it to the instance. Empty list = spawn the prefab unchanged.")]
        [SerializeField] private List<RosterEntry> roster = new List<RosterEntry>();

        [Header("Target")]
        [Tooltip("Player transform injected into spawned enemies. When null, the Player tag is searched once in Start.")]
        [SerializeField] private Transform player;

        [Header("Population")]
        [Tooltip("Enemies spawned on scene start (and again on ResetField). This is the room's whole population - there is no over-time respawn.")]
        [SerializeField] private int initialCount = 10;

        [Header("Placement")]
        [Tooltip("Minimum spawn distance from this spawner's position, in world units.")]
        [SerializeField] private float spawnRadiusMin = 4f;

        [Tooltip("Maximum spawn distance from this spawner's position, in world units.")]
        [SerializeField] private float spawnRadiusMax = 8f;

        [Tooltip("Spawn points closer than this to the player are re-rolled (a few attempts, then accepted anyway).")]
        [SerializeField] private float minDistanceFromPlayer = 3f;

        private const int PlacementAttempts = 8;

        private Health playerHealth;
        private PlayerProgression playerProgression;

        // Live instances spawned by THIS spawner, tracked so ResetField can clear them.
        private readonly List<EnemyController> spawnedEnemies = new List<EnemyController>();

        /// <summary>
        /// Ledger key in <see cref="DungeonFieldState"/>. The baked spawner names
        /// (EnemySpawner_R#) are scene-unique; spawners sharing a name would share a ledger entry.
        /// </summary>
        private string SpawnerId => gameObject.name;

        private void Start()
        {
            ResolvePlayer();
            SpawnRemaining();
        }

        /// <summary>
        /// Spawns the room population minus the kills already recorded for this spawner, so a
        /// cleared room stays cleared across town round trips until a dungeon reset wipes the
        /// ledger. The one-time cost of the whole field's burst on scene load is a known
        /// trade-off; stagger it in the spawner-scale-safety slice if needed.
        /// </summary>
        private void SpawnRemaining()
        {
            if (enemyPrefab == null)
            {
                Debug.LogError("EnemySpawner has no enemy prefab assigned; nothing will spawn.", this);
                return;
            }

            int remaining = Mathf.Max(0, initialCount - DungeonFieldState.GetKilled(SpawnerId));
            for (int i = 0; i < remaining; i++)
            {
                Spawn();
            }
        }

        /// <summary>Resolves the player reference from the inspector field or the Player tag fallback.</summary>
        private void ResolvePlayer()
        {
            if (player == null)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null)
                {
                    player = playerObject.transform;
                }
            }

            if (player == null)
            {
                Debug.LogWarning("EnemySpawner could not find the player; spawned enemies will fall back to their own tag lookup.", this);
                return;
            }

            playerHealth = player.GetComponent<Health>();
            playerProgression = player.GetComponent<PlayerProgression>();
        }

        /// <summary>Weighted roster pick, mirroring LootRoller's null/zero-weight-safe semantics.</summary>
        private EnemyData PickDefinition()
        {
            int totalWeight = 0;
            for (int i = 0; i < roster.Count; i++)
            {
                if (roster[i].Data != null && roster[i].Weight > 0)
                {
                    totalWeight += roster[i].Weight;
                }
            }

            if (totalWeight <= 0)
            {
                return null;
            }

            int pick = UnityEngine.Random.Range(0, totalWeight);
            int running = 0;
            for (int i = 0; i < roster.Count; i++)
            {
                if (roster[i].Data == null || roster[i].Weight <= 0)
                {
                    continue;
                }
                running += roster[i].Weight;
                if (pick < running)
                {
                    return roster[i].Data;
                }
            }

            return null;
        }

        private void Spawn()
        {
            EnemyController enemy = Instantiate(enemyPrefab, PickSpawnPosition(), Quaternion.identity);
            spawnedEnemies.Add(enemy);

            EnemyData picked = PickDefinition();
            if (picked != null)
            {
                enemy.ApplyDefinition(picked);
            }

            if (player != null)
            {
                enemy.SetTarget(player, playerHealth);
            }

            XpReward xpReward = enemy.GetComponent<XpReward>();
            if (xpReward != null && playerProgression != null)
            {
                xpReward.SetTarget(playerProgression);
            }

            Health enemyHealth = enemy.GetComponent<Health>();
            if (enemyHealth != null)
            {
                // OnDied fires exactly once per Health, and ONLY from the damage-death path (never
                // from Destroy or scene unload), so the ledger counts real kills exclusively.
                enemyHealth.OnDied += () => HandleSpawnedDeath(enemy, countAsKill: true);
            }
            else
            {
                // Without a Health the instance can never leave the list on death; drop it now
                // (not a kill - the ledger must not shrink the room for a broken prefab).
                Debug.LogError("Spawned enemy has no Health component; it will not be tracked for field resets.", enemy);
                HandleSpawnedDeath(enemy, countAsKill: false);
            }
        }

        /// <summary>Drops a dead instance from the tracking list and records real kills in the
        /// ledger, so the room stays cleared across town round trips. Only still-tracked
        /// instances count: a Destroy-pending enemy from a field reset can die to a same-frame
        /// hit AFTER the ledger was wiped, and counting it would under-spawn the room on the
        /// next entry (review 2026-07-03).</summary>
        private void HandleSpawnedDeath(EnemyController enemy, bool countAsKill)
        {
            bool wasTracked = spawnedEnemies.Remove(enemy);
            if (countAsKill && wasTracked)
            {
                DungeonFieldState.RecordKill(SpawnerId);
            }
        }

        /// <summary>
        /// Clears this spawner's live enemies, forgets its kill ledger, and respawns the full
        /// population - the mid-play field regenerate (Docs/12 2026-06-20/06-21). Runtime-only;
        /// touches no progression/save state.
        /// </summary>
        public void ResetField()
        {
            for (int i = spawnedEnemies.Count - 1; i >= 0; i--)
            {
                if (spawnedEnemies[i] != null)
                {
                    Destroy(spawnedEnemies[i].gameObject);
                }
            }
            spawnedEnemies.Clear();
            DungeonFieldState.ClearSpawner(SpawnerId);

            if (enemyPrefab == null)
            {
                return;
            }
            SpawnRemaining();
        }

        /// <summary>
        /// Picks a random point in the ring around the spawner, re-rolling a few times when the
        /// point lands too close to the player. Falls back to the last candidate so spawning
        /// never stalls.
        /// </summary>
        private Vector3 PickSpawnPosition()
        {
            Vector3 candidate = transform.position;
            for (int i = 0; i < PlacementAttempts; i++)
            {
                Vector2 direction = UnityEngine.Random.insideUnitCircle.normalized;
                if (direction == Vector2.zero)
                {
                    direction = Vector2.right;
                }

                float distance = UnityEngine.Random.Range(spawnRadiusMin, spawnRadiusMax);
                candidate = transform.position + (Vector3)(direction * distance);

                if (player == null || Vector3.Distance(candidate, player.position) >= minDistanceFromPlayer)
                {
                    return candidate;
                }
            }

            return candidate;
        }

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            if (roster == null) roster = new List<RosterEntry>();
            if (initialCount < 0) initialCount = 0;
            if (spawnRadiusMin < 0f) spawnRadiusMin = 0f;
            if (spawnRadiusMax < spawnRadiusMin) spawnRadiusMax = spawnRadiusMin;
            if (minDistanceFromPlayer < 0f) minDistanceFromPlayer = 0f;
        }
    }
}
