using UnityEngine;
using UnityEngine.InputSystem;
using AshenVeil.Boss;
using AshenVeil.Enemy;

namespace AshenVeil.World
{
    /// <summary>
    /// Regenerates the combat field on demand (the town-NPC re-fight loop, Docs/12 2026-06-20/06-21).
    /// On scene entry it consumes a one-shot <see cref="DungeonResetRequest"/> (queued by the town
    /// healer) and runs <see cref="RegenerateField"/>: clears every live enemy (spawner-spawned,
    /// hand-placed, and boss-summoned adds), resets each spawner to its initial burst, and re-arms each
    /// boss via <see cref="BossController.ResetEncounter"/>.
    ///
    /// It NEVER touches DungeonProgress / clearedBossIds / DungeonGate, so re-killing a regenerated boss
    /// never re-locks progression (boss-clear and gate unlocks stay permanent in the save).
    /// Attach to: a "MapResetService" GameObject in the combat scene (04_Test_Combat). Spawner/boss refs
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

        private bool consumedRequest;

        private void Update()
        {
            // Consume the queued request on the first frame - after every Start has run, so spawners
            // have already done their initial burst and bosses exist before we regenerate.
            if (!consumedRequest)
            {
                consumedRequest = true;
                if (DungeonResetRequest.Consume(fieldId))
                {
                    RegenerateField();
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

            // 2) Reset each spawner (counters to 0, respawn the initial burst). Its old instances were
            //    just destroyed above, so this does not accumulate.
            foreach (EnemySpawner spawner in ResolveSpawners())
            {
                if (spawner != null)
                {
                    spawner.ResetField();
                }
            }

            // 3) Re-arm each boss. ResetEncounter revives/clears its state only; it does NOT alter
            //    DungeonProgress, so an already-cleared boss stays cleared and its gate stays open.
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
