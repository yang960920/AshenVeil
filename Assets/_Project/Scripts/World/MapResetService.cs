using UnityEngine;
using UnityEngine.InputSystem;
using AshenVeil.Boss;
using AshenVeil.Enemy;

namespace AshenVeil.World
{
    /// <summary>
    /// Regenerates the combat field on demand (the town-NPC re-fight loop, Docs/12 2026-06-20/06-21).
    /// On scene entry it consumes a one-shot <see cref="DungeonResetRequest"/> (queued by the town
    /// healer's dungeon-reset choice) in Awake - BEFORE any spawner's Start - wiping the
    /// <see cref="DungeonFieldState"/> kill ledger so immediate legacy rooms refill on Start and
    /// large authored rooms refill when their proximity encounter activates, then re-arms each boss on the first
    /// Update via <see cref="BossController.ResetEncounter"/> (after every Start, so bosses are
    /// fully initialized). Without a pending request the ledger is left alone, so cleared rooms
    /// stay cleared across town round trips. <see cref="RegenerateField"/> (full clear + spawner
    /// re-burst + boss re-arm) stays available for mid-play callers such as the debug key.
    ///
    /// It NEVER touches DungeonProgress / clearedBossIds / DungeonGate, so re-killing a regenerated boss
    /// never re-locks progression (boss-clear and gate unlocks stay permanent in the save).
    /// Attach to: a "MapResetService" GameObject in the combat scene (02_Dungeon01_RuinedOutskirts). Spawner/boss refs
    /// are optional - when left empty they are resolved from the scene at runtime.
    /// </summary>
    public class MapResetService : MonoBehaviour
    {
        [Tooltip("Field id this service regenerates; must match the town healer's request id (e.g. dungeon01).")]
        [SerializeField] private string fieldId = "dungeon01";

        [Tooltip("Spawners to reset. Leave empty to auto-find every EnemySpawner in the scene.")]
        [SerializeField] private EnemySpawner[] spawners;

        [Tooltip("Bosses to re-arm. Leave empty to auto-find every BossController in the scene.")]
        [SerializeField] private BossController[] bosses;

        [Tooltip("Dev only: press R to force a regenerate in Play mode. Keep off for the demo build.")]
        [SerializeField] private bool debugRegenerateKey = false;

        private bool resetRequested;
        private bool consumedRequest;

        private void Awake()
        {
            // Consume before any spawner's Start (all Awakes precede all Starts on scene load):
            // Wiping the ledger here lets each spawner's normal activation path be the refill,
            // instead of a destroy + duplicate burst on the entry frame (review 2026-07-03).
            resetRequested = DungeonResetRequest.Consume(fieldId);
            if (resetRequested)
            {
                DungeonFieldState.Clear();
            }
        }

        private void Update()
        {
            // Boss re-arm waits for the first frame - after every Start has run, so bosses exist
            // and are fully initialized before ResetEncounter.
            if (!consumedRequest)
            {
                consumedRequest = true;
                if (resetRequested)
                {
                    RearmBosses();
                }
            }

            if (debugRegenerateKey && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            {
                RegenerateField();
            }
        }

        /// <summary>
        /// Clears all live enemies, resets spawners, and re-arms bosses. Leaves progression untouched.
        /// </summary>
        public void RegenerateField()
        {
            // 1) Clear every live enemy in the scene: spawner-spawned, hand-placed (Enemy_*), and boss
            //    adds. Bosses carry BossController (not EnemyController), so they are left for step 3.
            foreach (EnemyController enemy in Object.FindObjectsByType<EnemyController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (enemy != null)
                {
                    Destroy(enemy.gameObject);
                }
            }

            // 2) Reset each spawner. Immediate legacy rooms refill now; authored large-dungeon
            //    rooms wait unless the player is already inside their activation distance.
            foreach (EnemySpawner spawner in ResolveSpawners())
            {
                if (spawner != null)
                {
                    spawner.ResetField();
                }
            }

            // 3) Re-arm each boss.
            RearmBosses();
        }

        /// <summary>
        /// Re-arms every boss. ResetEncounter revives/clears its state only; it does NOT alter
        /// DungeonProgress, so an already-cleared boss stays cleared and its gate stays open.
        /// </summary>
        private void RearmBosses()
        {
            foreach (BossController boss in ResolveBosses())
            {
                if (boss != null)
                {
                    boss.ResetEncounter();
                }
            }
        }

        private EnemySpawner[] ResolveSpawners()
        {
            return spawners != null && spawners.Length > 0
                ? spawners
                : Object.FindObjectsByType<EnemySpawner>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        }

        private BossController[] ResolveBosses()
        {
            return bosses != null && bosses.Length > 0
                ? bosses
                : Object.FindObjectsByType<BossController>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        }
    }
}
