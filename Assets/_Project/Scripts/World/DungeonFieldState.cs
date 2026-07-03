using System.Collections.Generic;
using UnityEngine;

namespace AshenVeil.World
{
    /// <summary>
    /// Runtime-only kill ledger for the dungeon field (owner decision 2026-07-03): cleared rooms
    /// stay cleared across town round trips. EnemySpawner records each kill under its spawner id
    /// and, on scene entry, spawns only its remaining population (initialCount - killed). The
    /// ledger is wiped by the healer's explicit dungeon reset (MapResetService consuming the
    /// DungeonResetRequest) or per spawner by EnemySpawner.ResetField.
    ///
    /// Deliberately NOT persisted, mirroring <see cref="DungeonResetRequest"/>: field/monster
    /// state is volatile/runtime-only (quitting the game refills the dungeon), while boss-clear
    /// and DungeonGate unlocks stay permanent in the save. Reset on every Play start so leftover
    /// state can never leak into a fresh run (covers projects that disable domain reload).
    /// </summary>
    public static class DungeonFieldState
    {
        private static readonly Dictionary<string, int> KilledBySpawner = new Dictionary<string, int>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            KilledBySpawner.Clear();
        }

        /// <summary>Kills recorded under the spawner id; 0 for unknown or empty ids.</summary>
        public static int GetKilled(string spawnerId)
        {
            return !string.IsNullOrEmpty(spawnerId) && KilledBySpawner.TryGetValue(spawnerId, out int killed)
                ? killed
                : 0;
        }

        /// <summary>Records one kill under the spawner id. Empty ids are ignored.</summary>
        public static void RecordKill(string spawnerId)
        {
            if (string.IsNullOrEmpty(spawnerId))
            {
                return;
            }
            KilledBySpawner[spawnerId] = GetKilled(spawnerId) + 1;
        }

        /// <summary>Forgets one spawner's kills, so its room repopulates fully on the next spawn.</summary>
        public static void ClearSpawner(string spawnerId)
        {
            if (string.IsNullOrEmpty(spawnerId))
            {
                return;
            }
            KilledBySpawner.Remove(spawnerId);
        }

        /// <summary>Forgets every recorded kill - the full dungeon reset.</summary>
        public static void Clear()
        {
            KilledBySpawner.Clear();
        }
    }
}
