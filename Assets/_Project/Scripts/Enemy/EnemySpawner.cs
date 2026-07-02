using System;
using System.Collections.Generic;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Progression;

namespace AshenVeil.Enemy
{
    /// <summary>
    /// Keeps the combat field populated: spawns enemy prefab instances around this GameObject's
    /// position on an interval, up to a concurrent alive cap, and injects the player target into
    /// each instance (EnemyController.SetTarget + XpReward.SetTarget) so spawned enemies never
    /// rely on the Find-by-tag fallback. Spawning pauses while the player is dead and resumes
    /// after respawn. Timing rules live in the unit-tested <see cref="SpawnScheduler"/>.
    /// Attach to: an empty "EnemySpawner" GameObject placed in the scene (e.g. 04_Test_Combat).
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

        [Header("Timing")]
        [Tooltip("Seconds between spawns once the field is below the alive cap.")]
        [SerializeField] private float spawnInterval = 4f;

        [Tooltip("Maximum enemies from this spawner alive at the same time.")]
        [SerializeField] private int maxAlive = 6;

        [Tooltip("Enemies spawned immediately when the scene starts (clamped to Max Alive).")]
        [SerializeField] private int initialCount = 3;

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
        private SpawnScheduler scheduler;
        private int aliveCount;

        // Live instances spawned by THIS spawner, tracked so ResetField can clear them.
        private readonly List<EnemyController> spawnedEnemies = new List<EnemyController>();

        private void Start()
        {
            ResolvePlayer();
            scheduler = new SpawnScheduler(spawnInterval, maxAlive);

            if (enemyPrefab == null)
            {
                Debug.LogError("EnemySpawner has no enemy prefab assigned; nothing will spawn.", this);
                return;
            }

            int burst = Mathf.Min(initialCount, maxAlive);
            for (int i = 0; i < burst; i++)
            {
                Spawn();
            }
        }

        private void Update()
        {
            if (enemyPrefab == null || scheduler == null)
            {
                return;
            }

            // Pause pressure while the player is dead; the scheduler keeps its "ready" state,
            // so the field refills promptly after respawn.
            if (playerHealth != null && playerHealth.IsDead)
            {
                return;
            }

            if (scheduler.Tick(Time.deltaTime, aliveCount))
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
            aliveCount++;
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
                // OnDied fires exactly once per Health; the handler is also Max(0,..)-guarded so a
                // stray double-callback can never drive aliveCount negative.
                enemyHealth.OnDied += () => HandleSpawnedDeath(enemy);
            }
            else
            {
                // Without a Health the slot could never free up; release it immediately.
                Debug.LogError("Spawned enemy has no Health component; it will not count against the alive cap.", enemy);
                HandleSpawnedDeath(enemy);
            }
        }

        /// <summary>Frees an alive slot on death/cleanup. Guarded so aliveCount never goes negative.</summary>
        private void HandleSpawnedDeath(EnemyController enemy)
        {
            aliveCount = Mathf.Max(0, aliveCount - 1);
            spawnedEnemies.Remove(enemy);
        }

        /// <summary>
        /// Clears this spawner's live enemies and respawns the initial burst - the town-NPC field
        /// regenerate (Docs/12 2026-06-20/06-21). Runtime-only; touches no progression/save state.
        /// Destroying enemies here does not fire their OnDied, so aliveCount is reset directly.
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
            aliveCount = 0;
            scheduler = new SpawnScheduler(spawnInterval, maxAlive);

            if (enemyPrefab == null)
            {
                return;
            }

            int burst = Mathf.Min(initialCount, maxAlive);
            for (int i = 0; i < burst; i++)
            {
                Spawn();
            }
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
            if (spawnInterval < 0.1f) spawnInterval = 0.1f;
            if (maxAlive < 0) maxAlive = 0;
            if (initialCount < 0) initialCount = 0;
            if (spawnRadiusMin < 0f) spawnRadiusMin = 0f;
            if (spawnRadiusMax < spawnRadiusMin) spawnRadiusMax = spawnRadiusMin;
            if (minDistanceFromPlayer < 0f) minDistanceFromPlayer = 0f;
        }
    }
}
