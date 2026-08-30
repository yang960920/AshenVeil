using System;
using System.Collections.Generic;

namespace AshenVeil.World
{
    /// <summary>
    /// Which combat rooms have paid their one-time first-clear XP bonus this run. A room id is
    /// added the FIRST time its combat zone is cleared; re-entry, town round-trips and
    /// save/load must never pay the bonus again (plan section 4). Room-clear triggers wire in
    /// during stage 2 (large-room prototype); the ledger + save field land now so the save
    /// format is final. Plain static state exactly like WaypointProgress - SaveSystem
    /// captures/restores it through SaveData.firstClearRoomIds (additive list field).
    /// Pure C# (no UnityEngine in the API) so EditMode tests cover it directly.
    /// </summary>
    public static class FirstClearProgress
    {
        private static readonly HashSet<string> cleared = new HashSet<string>();

        /// <summary>Raised when a NEW room is first-cleared (not on restore/reset). SaveSystem autosaves off this.</summary>
        public static event Action OnChanged;

        /// <summary>True when the room's first-clear bonus has already been paid.</summary>
        public static bool IsCleared(string roomId)
        {
            return !string.IsNullOrEmpty(roomId) && cleared.Contains(roomId);
        }

        /// <summary>
        /// Marks the room as first-cleared. Returns true (and raises OnChanged) only on the
        /// FIRST clear; repeats and null/empty ids are safe no-ops - callers grant the bonus
        /// XP only when this returns true.
        /// </summary>
        public static bool MarkCleared(string roomId)
        {
            if (string.IsNullOrEmpty(roomId) || !cleared.Add(roomId))
            {
                return false;
            }
            OnChanged?.Invoke();
            return true;
        }

        /// <summary>Cleared ids in a stable order for saving (sorted so the file diff stays clean).</summary>
        public static List<string> ClearedIds
        {
            get
            {
                var ids = new List<string>(cleared);
                ids.Sort(StringComparer.Ordinal);
                return ids;
            }
        }

        /// <summary>
        /// Replaces the cleared set from a save file. Null (pre-feature saves) and null/empty
        /// entries are tolerated silently. Deliberately does NOT raise OnChanged: a restore is
        /// not a progress change.
        /// </summary>
        public static void LoadCleared(List<string> ids)
        {
            cleared.Clear();
            if (ids == null)
            {
                return;
            }
            foreach (string id in ids)
            {
                if (!string.IsNullOrEmpty(id))
                {
                    cleared.Add(id);
                }
            }
        }

        /// <summary>Back to the new-run default (no rooms cleared). Called by SaveSystem.BeginNewRun.</summary>
        public static void ResetAll()
        {
            cleared.Clear();
        }

        // Statics survive Play sessions when domain reload is disabled; reset like the other
        // world-state statics (WaypointProgress, SceneFlow, DungeonResetRequest).
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            cleared.Clear();
            OnChanged = null;
        }
    }
}
