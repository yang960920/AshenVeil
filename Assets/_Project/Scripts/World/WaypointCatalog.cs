using System.Collections.Generic;
using UnityEngine;

namespace AshenVeil.World
{
    /// <summary>
    /// The full roster of fast-travel waypoints, in display order. WaypointSelectUI builds its
    /// destination list from this asset, so adding a future dungeon means adding its WaypointData
    /// assets here - no code change. Currently: the town plus the three 02_Dungeon01 safe rooms.
    /// Asset (no GameObject attachment): created by AshenVeil > Setup > Build Waypoint System at
    /// Assets/_Project/ScriptableObjects/World/Waypoints/WaypointCatalog.asset.
    /// </summary>
    [CreateAssetMenu(fileName = "WaypointCatalog", menuName = "AshenVeil/World/Waypoint Catalog")]
    public class WaypointCatalog : ScriptableObject
    {
        [Tooltip("Every waypoint in the game, grouped by scene and ordered shallow -> deep within each dungeon. Wired by Build Waypoint System.")]
        [SerializeField] private List<WaypointData> waypoints = new List<WaypointData>();

        /// <summary>All waypoints (read-only view; may contain no nulls when built by the setup menu).</summary>
        public IReadOnlyList<WaypointData> Waypoints => waypoints;

        /// <summary>Returns the waypoint with the given id, or null (also for null/empty input).</summary>
        public WaypointData FindById(string waypointId)
        {
            if (string.IsNullOrEmpty(waypointId))
            {
                return null;
            }
            for (int i = 0; i < waypoints.Count; i++)
            {
                WaypointData waypoint = waypoints[i];
                if (waypoint != null && waypoint.WaypointId == waypointId)
                {
                    return waypoint;
                }
            }
            return null;
        }
    }
}
