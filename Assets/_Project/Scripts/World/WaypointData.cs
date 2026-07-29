using UnityEngine;

namespace AshenVeil.World
{
    /// <summary>
    /// One fast-travel waypoint definition (owner request 2026-07-29): stable id, the scene that
    /// hosts it, its display-name localization key, list ordering and whether it starts unlocked.
    /// Waypoints are a SEPARATE system from the direct ScenePortals (Waystone_To_Dungeon01 /
    /// Portal_To_Town stay untouched): portals are progression doors, waypoints are the unlockable
    /// fast-travel network. Save files reference waypoints by <see cref="WaypointId"/> only, so
    /// re-baking the dungeon grid (which may move nodes to different rooms) never invalidates a
    /// save - the shallowest/middle/deepest safe rooms always map onto the same three assets.
    /// Asset (no GameObject attachment): created by AshenVeil > Setup > Build Waypoint System at
    /// Assets/_Project/ScriptableObjects/World/Waypoints/.
    /// </summary>
    [CreateAssetMenu(fileName = "Waypoint", menuName = "AshenVeil/World/Waypoint")]
    public class WaypointData : ScriptableObject
    {
        [Tooltip("Stable save/travel id (e.g. town, dungeon01_entrance). Never rename once shipped - saves store it.")]
        [SerializeField] private string waypointId = "";

        [Tooltip("Scene file name hosting this waypoint (must be in Build Settings), e.g. 01_Town.")]
        [SerializeField] private string sceneName = "";

        [Tooltip("UiTextSource key of the player-facing name, e.g. ui.waypoint.dungeon01.entrance.")]
        [SerializeField] private string displayNameKey = "";

        [Tooltip("List position among this scene's waypoints (shallow -> deep for dungeons).")]
        [SerializeField] private int sortOrder;

        [Tooltip("True for waypoints usable from the start (the town). Dungeon waypoints start locked and unlock on first arrival.")]
        [SerializeField] private bool defaultUnlocked;

        /// <summary>Stable save/travel id.</summary>
        public string WaypointId => waypointId;

        /// <summary>Scene file name hosting this waypoint.</summary>
        public string SceneName => sceneName;

        /// <summary>UiTextSource key of the display name.</summary>
        public string DisplayNameKey => displayNameKey;

        /// <summary>List position among this scene's waypoints.</summary>
        public int SortOrder => sortOrder;

        /// <summary>True when usable without being discovered first.</summary>
        public bool DefaultUnlocked => defaultUnlocked;
    }
}
