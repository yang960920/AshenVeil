using System;
using System.Collections.Generic;

namespace AshenVeil.World
{
    /// <summary>
    /// Which dungeon waypoints the current run has discovered. A waypoint is usable when it is
    /// default-unlocked (the town) or its id is in the discovered set; discovery happens the
    /// first time the player physically reaches a waypoint's trigger. Plain static state like
    /// SceneFlow/DungeonResetRequest - it survives scene loads without a carrier object, and
    /// SaveSystem captures/restores it through SaveData.unlockedWaypointIds (an additive list
    /// field, so old saves keep loading: absent -> empty -> only defaults unlocked).
    /// Pure C# (no UnityEngine) so EditMode tests cover it directly.
    /// </summary>
    public static class WaypointProgress
    {
        private static readonly HashSet<string> discovered = new HashSet<string>();

        /// <summary>Raised when a NEW waypoint is discovered (not on restore/reset). SaveSystem autosaves off this.</summary>
        public static event Action OnChanged;

        /// <summary>True when the waypoint can be travelled to: default-unlocked or already discovered.</summary>
        public static bool IsUnlocked(WaypointData waypoint)
        {
            return waypoint != null && (waypoint.DefaultUnlocked || discovered.Contains(waypoint.WaypointId));
        }

        /// <summary>True when the id is in the discovered set (default unlocks are not listed here).</summary>
        public static bool IsDiscovered(string waypointId)
        {
            return !string.IsNullOrEmpty(waypointId) && discovered.Contains(waypointId);
        }

        /// <summary>
        /// Marks a waypoint as discovered. Returns true (and raises OnChanged) only on the FIRST
        /// discovery; repeats and null/empty ids are safe no-ops.
        /// </summary>
        public static bool Discover(string waypointId)
        {
            if (string.IsNullOrEmpty(waypointId) || !discovered.Add(waypointId))
            {
                return false;
            }
            OnChanged?.Invoke();
            return true;
        }

        /// <summary>Discovered ids in a stable order for saving (sorted so the file diff stays clean).</summary>
        public static List<string> DiscoveredIds
        {
            get
            {
                var ids = new List<string>(discovered);
                ids.Sort(StringComparer.Ordinal);
                return ids;
            }
        }

        /// <summary>
        /// Replaces the discovered set from a save file. Null (pre-feature saves) and null/empty
        /// entries are tolerated silently - the result is simply the defaults-only state.
        /// Deliberately does NOT raise OnChanged: a restore is not a progress change.
        /// </summary>
        public static void LoadDiscovered(List<string> ids)
        {
            discovered.Clear();
            if (ids == null)
            {
                return;
            }
            foreach (string id in ids)
            {
                if (!string.IsNullOrEmpty(id))
                {
                    discovered.Add(id);
                }
            }
        }

        /// <summary>Back to the new-run default (nothing discovered). Called by SaveSystem.BeginNewRun.</summary>
        public static void ResetAll()
        {
            discovered.Clear();
        }

        // Statics survive Play sessions when domain reload is disabled; reset like the other
        // world-state statics (SceneFlow, InteractionZones, DungeonResetRequest).
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            discovered.Clear();
            OnChanged = null;
        }
    }
}
