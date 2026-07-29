using UnityEngine;

namespace AshenVeil.World
{
    /// <summary>
    /// One-shot cross-scene arrival handoff for waypoint fast travel: the origin scene requests
    /// an arrival waypoint id, the ride goes through the untouched SceneFlow/99_Loading pipeline,
    /// and the destination scene's matching WaypointInteractable consumes the request exactly once
    /// to place the player at its ArrivalPoint. WaypointSelectUI clears any unconsumed leftover on
    /// its first frame in a new scene, so a stale request can never teleport a later, unrelated
    /// scene entry. Plain static like SceneFlow.EnteredViaPortal - no carrier object.
    /// </summary>
    public static class WaypointTravel
    {
        /// <summary>Waypoint id the next scene should arrive at; null when nothing is pending.</summary>
        public static string PendingArrivalId { get; private set; }

        /// <summary>True while an arrival request is waiting to be consumed.</summary>
        public static bool HasPending => !string.IsNullOrEmpty(PendingArrivalId);

        /// <summary>Requests arrival at the given waypoint in the NEXT scene load. Overwrites any previous request.</summary>
        public static void RequestArrival(string waypointId)
        {
            PendingArrivalId = string.IsNullOrEmpty(waypointId) ? null : waypointId;
        }

        /// <summary>
        /// Consumes the pending request if (and only if) it matches <paramref name="waypointId"/>.
        /// Returns true exactly once per request; a non-matching caller leaves the request for the
        /// right consumer.
        /// </summary>
        public static bool TryConsumeArrivalFor(string waypointId)
        {
            if (!HasPending || string.IsNullOrEmpty(waypointId) || PendingArrivalId != waypointId)
            {
                return false;
            }
            PendingArrivalId = null;
            return true;
        }

        /// <summary>Drops any pending request (failed travel, or the stale-request sweep).</summary>
        public static void Clear()
        {
            PendingArrivalId = null;
        }

        // Statics survive Play sessions when domain reload is disabled; reset like the other
        // world-state statics (SceneFlow, LoadingTransition, DungeonResetRequest).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            PendingArrivalId = null;
        }
    }
}
