using System;
using System.Collections.Generic;
using UnityEngine;
using AshenVeil.Boss;

namespace AshenVeil.World
{
    /// <summary>
    /// Runtime store of permanent world progression: the set of bosses cleared at least once.
    /// This is the non-volatile half of the Docs/12 (2026-06-20) boss-gated progression split -
    /// clears are written to the save file (SaveData.clearedBossIds) and never roll back when a
    /// regenerated boss is re-killed. The volatile field/monster regenerate (MapResetService)
    /// is intentionally NOT tracked here.
    ///
    /// Listens to <see cref="BossController.OnBossDefeatedId"/> so any boss death records its clear
    /// automatically; <see cref="DungeonGate"/> queries this (and its <see cref="OnChanged"/> event)
    /// to open permanently once the required boss is cleared.
    ///
    /// Attach to: the DungeonProgress GameObject (one per scene; a plain scene object, no
    /// DontDestroyOnLoad - SaveSystem re-fills it from clearedBossIds after every scene load).
    /// </summary>
    public class DungeonProgress : MonoBehaviour
    {
        // Single live instance so DungeonGate can query progression statically, independent of
        // component initialization order (gates may enable before this Awake runs).
        private static DungeonProgress instance;

        /// <summary>Raised whenever the cleared-boss set changes (a clear recorded, a load applied,
        /// or a reset). Gates subscribe to refresh regardless of initialization order.</summary>
        public static event Action OnChanged;

        /// <summary>Raised only when a boss id is recorded as cleared for the FIRST time this save -
        /// never on a re-kill of a regenerated boss and never when a save is loaded. One-shot
        /// celebrations (the demo ending screen) subscribe to this instead of the raw boss-death
        /// event, so the town farming loop can re-fight bosses without re-triggering them (BUG-005).</summary>
        public static event Action<string> OnBossFirstCleared;

        /// <summary>True while a live DungeonProgress exists in the scene. Lets fallback consumers
        /// (DemoEndUI in progression-less test scenes) know whether first-clear routing is available.</summary>
        public static bool HasInstance => instance != null;

        private readonly HashSet<string> clearedBosses = new HashSet<string>();

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning("A second DungeonProgress exists; destroying the duplicate to keep a single source of truth.", this);
                Destroy(gameObject);
                return;
            }
            instance = this;
        }

        private void OnEnable()
        {
            BossController.OnBossDefeatedId += HandleBossDefeated;
        }

        private void OnDisable()
        {
            BossController.OnBossDefeatedId -= HandleBossDefeated;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        private void HandleBossDefeated(string bossId)
        {
            MarkBossCleared(bossId);
        }

        /// <summary>Static query for gates: true when a boss with this id is cleared. Returns false
        /// when no live instance exists (so gates safely stay closed before progression loads).</summary>
        public static bool IsBossClearedStatic(string bossId)
        {
            return instance != null && instance.IsBossCleared(bossId);
        }

        /// <summary>True when a boss with this id has been cleared.</summary>
        public bool IsBossCleared(string bossId)
        {
            return !string.IsNullOrEmpty(bossId) && clearedBosses.Contains(bossId);
        }

        /// <summary>Records a boss clear. Idempotent: re-killing an already-cleared (regenerated)
        /// boss changes nothing, so forward progression can never be lost.</summary>
        public void MarkBossCleared(string bossId)
        {
            if (string.IsNullOrEmpty(bossId))
            {
                return;
            }
            if (clearedBosses.Add(bossId))
            {
                OnChanged?.Invoke();
                OnBossFirstCleared?.Invoke(bossId);
            }
        }

        /// <summary>Snapshot of cleared boss ids for the save file.</summary>
        public IReadOnlyCollection<string> ClearedBossIds => clearedBosses;

        /// <summary>Replaces the cleared-boss set from a loaded save, then notifies gates so they
        /// reflect the restored state immediately.</summary>
        public void LoadClearedBosses(IEnumerable<string> bossIds)
        {
            clearedBosses.Clear();
            if (bossIds != null)
            {
                foreach (string id in bossIds)
                {
                    if (!string.IsNullOrEmpty(id))
                    {
                        clearedBosses.Add(id);
                    }
                }
            }
            OnChanged?.Invoke();
        }

        /// <summary>Clears all recorded progression for a fresh run, notifying gates so they re-close.</summary>
        public void ResetAll()
        {
            if (clearedBosses.Count == 0)
            {
                return;
            }
            clearedBosses.Clear();
            OnChanged?.Invoke();
        }
    }
}
