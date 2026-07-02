using UnityEngine;

namespace AshenVeil.World
{
    /// <summary>
    /// Runtime-only, one-shot hand-off for "regenerate the dungeon field" (Docs/12 2026-06-20/06-21).
    /// The town healer (Emberkeeper) calls <see cref="Request"/>; the combat scene's MapResetService
    /// <see cref="Consume"/>s it on entry and regenerates. A plain static (like SceneFlow) carries the
    /// flag across the scene load without a DontDestroyOnLoad object.
    ///
    /// This is deliberately NOT persisted: field/monster regeneration is volatile/runtime-only, while
    /// boss-clear and DungeonGate unlocks stay permanent in the save. Reset on every Play start so a
    /// leftover request can never fire (covers projects that disable domain reload).
    /// </summary>
    public static class DungeonResetRequest
    {
        private static string pendingFieldId; // null = no request pending

        /// <summary>True while a request is pending (for tests/tools).</summary>
        public static bool HasPending => pendingFieldId != null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            pendingFieldId = null;
        }

        /// <summary>Queues a regenerate request for the given field id (e.g. "dungeon01").</summary>
        public static void Request(string fieldId)
        {
            if (string.IsNullOrWhiteSpace(fieldId))
            {
                return;
            }
            pendingFieldId = fieldId;
        }

        /// <summary>
        /// Consumes a pending request that matches <paramref name="fieldId"/>. Returns true exactly
        /// once per request, then clears it. Non-matching ids leave the request pending.
        /// </summary>
        public static bool Consume(string fieldId)
        {
            if (pendingFieldId != null && pendingFieldId == fieldId)
            {
                pendingFieldId = null;
                return true;
            }
            return false;
        }

        /// <summary>Clears any pending request without acting on it.</summary>
        public static void Clear()
        {
            pendingFieldId = null;
        }
    }
}
