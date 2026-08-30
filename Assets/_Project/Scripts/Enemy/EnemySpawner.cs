using System;
using System.Collections.Generic;
using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.Progression;
using AshenVeil.World;

namespace AshenVeil.Enemy
{
    /// <summary>
    /// Populates its room: spawns enemy prefab instances scattered in an authored area (or the
    /// legacy ring) and injects the player target into each instance
    /// (EnemyController.SetTarget + XpReward.SetTarget) so spawned enemies never rely on the
    /// Find-by-tag fallback. There is deliberately NO over-time respawn (owner decision
    /// 2026-07-03), and kills are recorded in the runtime-only <see cref="DungeonFieldState"/>
    /// ledger so a cleared room STAYS cleared across town round trips: activation spawns only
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
        [Tooltip("Enemies spawned when this encounter activates (and again on ResetField when already in range). This is the room's whole population - there is no over-time respawn.")]
        [SerializeField] private int initialCount = 10;

        [Tooltip("0 spawns immediately for legacy rooms. A positive value waits until the player is this close, preventing a large dungeon from instantiating every encounter on scene load.")]
        [SerializeField] private float activationDistance = 0f;

        [Tooltip("Stable first-clear ledger id for this authored encounter. Empty disables the one-time room-clear reward.")]
        [SerializeField] private string firstClearRoomId = "";

        [Tooltip("One-time XP granted after the last live enemy in this encounter dies. Paid only when First Clear Room Id is set and has not been recorded before.")]
        [SerializeField] private int firstClearXp = 0;

        [Header("Placement")]
        [Tooltip("Minimum spawn distance from this spawner's position, in world units.")]
        [SerializeField] private float spawnRadiusMin = 4f;

        [Tooltip("Maximum spawn distance from this spawner's position, in world units.")]
        [SerializeField] private float spawnRadiusMax = 8f;

        [Tooltip("Spawn points closer than this to the player are rejected. If no valid point is found, that enemy is not spawned.")]
        [SerializeField] private float minDistanceFromPlayer = 3f;

        [Tooltip("Optional authored walkable spawn region. When assigned, every candidate must be inside this trigger collider instead of using the legacy ring alone.")]
        [SerializeField] private Collider2D spawnArea;

        [Tooltip("Clearance kept around walls and blocking props when validating a spawn point.")]
        [SerializeField] private float obstacleClearance = 0.55f;

        [Tooltip("Layers that invalidate a spawn point. Empty automatically falls back to the Obstacle layer.")]
        [SerializeField] private LayerMask spawnBlockerLayers;

        private const int PlacementAttempts = 32;

        private Health playerHealth;
        private PlayerProgression playerProgression;
        private bool encounterActivated;

        // Live instances spawned by THIS spawner, tracked so ResetField can clear them.
        private readonly List<EnemyController> spawnedEnemies = new List<EnemyController>();

        /// <summary>
        /// Ledger key in <see cref="DungeonFieldState"/>. The baked spawner names
        /// (EnemySpawner_R#) are scene-unique; spawners sharing a name would share a ledger entry.
        /// </summary>
        private string SpawnerId => gameObject.name;

        /// <summary>True after this encounter has performed its one-time spawn for the current scene visit.</summary>
        public bool EncounterActivated => encounterActivated;

        private void Start()
        {
            ResolvePlayer();
            if (activationDistance <= 0f)
            {
                ActivateEncounter();
            }
        }

        private void Update()
        {
            if (encounterActivated || activationDistance <= 0f || player == null)
            {
                return;
            }

            float activationDistanceSquared = activationDistance * activationDistance;
            if (((Vector2)player.position - (Vector2)transform.position).sqrMagnitude
                <= activationDistanceSquared)
            {
                ActivateEncounter();
            }
        }

        /// <summary>
        /// Activates this encounter exactly once for the current scene visit. Public for authored
        /// trigger/debug callers; proximity activation uses the same guarded path.
        /// </summary>
        public void ActivateEncounter()
        {
            if (encounterActivated)
            {
                return;
            }

            encounterActivated = true;
            SpawnRemaining();
        }

        /// <summary>
        /// Spawns the room population minus the kills already recorded for this spawner, so a
        /// cleared room stays cleared across town round trips until a dungeon reset wipes the
        /// ledger. Large authored dungeons set activationDistance so only the approached room
        /// pays this one-time instantiation cost.
        /// </summary>
        private void SpawnRemaining()
        {
            if (enemyPrefab == null)
            {
                Debug.LogError("EnemySpawner has no enemy prefab assigned; nothing will spawn.", this);
                return;
            }

            int remaining = Mathf.Max(0, initialCount - DungeonFieldState.GetKilled(SpawnerId));
            int failedPlacements = 0;
            for (int i = 0; i < remaining; i++)
            {
                if (!Spawn())
                {
                    failedPlacements++;
                }
            }

            if (failedPlacements > 0)
            {
                Debug.LogWarning($"{name} skipped {failedPlacements} enemy spawn(s) because no valid "
                    + "walkable point was found. Check its Spawn Area and obstacle clearance.", this);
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

        private bool Spawn()
        {
            if (!TryPickSpawnPosition(out Vector3 spawnPosition))
            {
                return false;
            }

            EnemyController enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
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

            return true;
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
                if (spawnedEnemies.Count == 0)
                {
                    GrantFirstClearXp();
                }
            }
        }

        private void GrantFirstClearXp()
        {
            if (firstClearXp <= 0 || string.IsNullOrWhiteSpace(firstClearRoomId)
                || playerProgression == null)
            {
                return;
            }

            string stableRoomId = firstClearRoomId.Trim();
            if (FirstClearProgress.MarkCleared(stableRoomId))
            {
                playerProgression.AddXp(firstClearXp);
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
            encounterActivated = false;

            if (enemyPrefab == null)
            {
                return;
            }

            bool playerAlreadyInRange = player != null && activationDistance > 0f
                && ((Vector2)player.position - (Vector2)transform.position).sqrMagnitude
                <= activationDistance * activationDistance;
            if (activationDistance <= 0f || playerAlreadyInRange)
            {
                ActivateEncounter();
            }
        }

        /// <summary>
        /// Picks a point inside the authored Spawn Area when present, otherwise in the legacy
        /// ring. A candidate is accepted only when it is clear of the player and Obstacle
        /// colliders. Failure is closed: never place an enemy at the last known-invalid point.
        /// </summary>
        private bool TryPickSpawnPosition(out Vector3 spawnPosition)
        {
            int blockerMask = spawnBlockerLayers.value != 0
                ? spawnBlockerLayers.value
                : LayerMask.GetMask("Obstacle");

            for (int i = 0; i < PlacementAttempts; i++)
            {
                Vector3 candidate;
                if (spawnArea != null)
                {
                    Bounds bounds = spawnArea.bounds;
                    candidate = new Vector3(
                        UnityEngine.Random.Range(bounds.min.x, bounds.max.x),
                        UnityEngine.Random.Range(bounds.min.y, bounds.max.y),
                        transform.position.z);

                    if (!spawnArea.OverlapPoint(candidate))
                    {
                        continue;
                    }
                }
                else
                {
                    Vector2 direction = UnityEngine.Random.insideUnitCircle.normalized;
                    if (direction == Vector2.zero)
                    {
                        direction = Vector2.right;
                    }

                    float distance = UnityEngine.Random.Range(spawnRadiusMin, spawnRadiusMax);
                    candidate = transform.position + (Vector3)(direction * distance);
                }

                if (player != null && Vector3.Distance(candidate, player.position) < minDistanceFromPlayer)
                {
                    continue;
                }

                if (blockerMask != 0 && Physics2D.OverlapCircle(
                    candidate, obstacleClearance, blockerMask) != null)
                {
                    continue;
                }

                spawnPosition = candidate;
                return true;
            }

            spawnPosition = transform.position;
            return false;
        }

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            if (roster == null) roster = new List<RosterEntry>();
            if (initialCount < 0) initialCount = 0;
            if (activationDistance < 0f) activationDistance = 0f;
            firstClearRoomId = firstClearRoomId == null ? "" : firstClearRoomId.Trim();
            if (firstClearXp < 0) firstClearXp = 0;
            if (spawnRadiusMin < 0f) spawnRadiusMin = 0f;
            if (spawnRadiusMax < spawnRadiusMin) spawnRadiusMax = spawnRadiusMin;
            if (minDistanceFromPlayer < 0f) minDistanceFromPlayer = 0f;
            if (obstacleClearance < 0f) obstacleClearance = 0f;
        }
    }
}
