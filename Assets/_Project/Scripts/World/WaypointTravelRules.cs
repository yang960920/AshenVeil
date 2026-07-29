namespace AshenVeil.World
{
    /// <summary>
    /// Pure selection rules for the waypoint destination list, shared by WaypointSelectUI and the
    /// EditMode tests: what appears in the list depends on where it was opened (town hub sees every
    /// dungeon waypoint; a dungeon sees the town plus its own other waypoints), and a destination
    /// is travellable only when it is unlocked and not the waypoint the player is standing at.
    /// </summary>
    public static class WaypointTravelRules
    {
        /// <summary>True when <paramref name="destination"/> can be travelled to from <paramref name="currentWaypointId"/>.</summary>
        public static bool CanTravel(WaypointData destination, string currentWaypointId)
        {
            if (destination == null || string.IsNullOrEmpty(destination.WaypointId))
            {
                return false;
            }
            if (destination.WaypointId == currentWaypointId)
            {
                return false; // already standing there - no same-spot travel
            }
            return WaypointProgress.IsUnlocked(destination);
        }

        /// <summary>
        /// True when the destination belongs in the list opened at <paramref name="current"/>:
        /// the current waypoint itself is always hidden; same-scene waypoints are always listed;
        /// default-unlocked hubs (the town) are listed from everywhere; and a hub lists every
        /// dungeon waypoint. From one dungeon, another dungeon's waypoints stay hidden - the spec
        /// routes cross-dungeon travel through the town list. (Only hubs are default-unlocked by
        /// design, so DefaultUnlocked doubles as the hub marker without a new field.)
        /// </summary>
        public static bool ShouldList(WaypointData destination, WaypointData current)
        {
            if (destination == null || current == null
                || string.IsNullOrEmpty(destination.WaypointId))
            {
                return false;
            }
            if (destination.WaypointId == current.WaypointId)
            {
                return false; // hide the spot the player is standing at
            }
            if (destination.SceneName == current.SceneName)
            {
                return true; // same map - always listed (locked ones show as locked)
            }
            if (destination.DefaultUnlocked)
            {
                return true; // the town hub is reachable from every dungeon
            }
            return current.DefaultUnlocked; // the hub lists every dungeon waypoint
        }
    }
}
