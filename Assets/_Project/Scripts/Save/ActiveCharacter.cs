using UnityEngine;

namespace AshenVeil.Save
{
    /// <summary>
    /// Which character the current session is playing (multi-character foundation, owner
    /// request 2026-07-29). A plain static like SceneFlow.EnteredViaPortal: it survives every
    /// scene load (portal travel included) without a DontDestroyOnLoad carrier, and resets on
    /// every Play start so a stale id can never leak into a new session. Activation is
    /// validated against the roster - a missing/deleted/invalid id can never become active,
    /// so SaveSystem can never write one character's progress into another's file.
    /// While no character is active (the current QA flow), SaveSystem keeps using the legacy
    /// single ashenveil_save.json exactly as before.
    /// </summary>
    public static class ActiveCharacter
    {
        public static event System.Action OnChanged;
        /// <summary>Active character id, or null when the session runs on the legacy single save.</summary>
        public static string CurrentId { get; private set; }

        /// <summary>True while a character-scoped session is active.</summary>
        public static bool HasActive => !string.IsNullOrEmpty(CurrentId);

        /// <summary>
        /// Activates a character after validating it against the roster (well-formed id AND
        /// present in the index). Returns false - leaving the previous state untouched - for
        /// anything else.
        /// </summary>
        public static bool Activate(string characterId, CharacterRoster roster)
        {
            if (roster == null || !CharacterRoster.IsValidCharacterId(characterId))
            {
                return false;
            }
            if (!roster.TryGetEntry(characterId, out _))
            {
                return false;
            }
            bool changed = CurrentId != characterId;
            CurrentId = characterId;
            if (changed) OnChanged?.Invoke();
            return true;
        }

        /// <summary>Back to the legacy-save session (no character active).</summary>
        public static void Deactivate()
        {
            bool changed = CurrentId != null;
            CurrentId = null;
            if (changed) OnChanged?.Invoke();
        }

        /// <summary>Roster callback: a deleted character must never stay active.</summary>
        internal static void OnCharacterDeleted(string characterId)
        {
            if (CurrentId == characterId)
            {
                Deactivate();
            }
        }

        // Statics survive Play sessions when domain reload is disabled; reset like the other
        // world-state statics (SceneFlow, LoadingTransition, WaypointTravel).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            CurrentId = null;
            OnChanged = null;
        }
    }
}
