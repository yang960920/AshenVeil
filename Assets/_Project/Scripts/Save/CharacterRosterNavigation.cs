using UnityEngine;

namespace AshenVeil.Save
{
    /// <summary>
    /// One-shot handoff of a just-created character id from the creation screen
    /// (00_CharacterCreate) to the roster screen (00_CharacterRoster), owner request
    /// 2026-07-29 (slice 3). A plain static like SceneFlow.EnteredViaPortal /
    /// ActiveCharacter: survives the 99_Loading stopover without a DontDestroyOnLoad
    /// carrier and resets on every Play start.
    ///
    /// Safety contract: only internally-generated 32-hex ids are accepted (the same
    /// validation the roster file layer enforces), the roster consumes the id exactly once,
    /// and consuming it only SELECTS the matching slot - it never touches ActiveCharacter.
    /// Activation stays exclusive to the roster's Play confirmation.
    /// </summary>
    public static class CharacterRosterNavigation
    {
        /// <summary>Character id the roster should auto-select on its next refresh, or null.</summary>
        public static string PendingSelectionId { get; private set; }

        /// <summary>
        /// Stages a pending selection. Returns false - leaving any previous value untouched -
        /// unless the id is a well-formed internally-generated character id.
        /// </summary>
        public static bool SetPendingSelection(string characterId)
        {
            if (!CharacterRoster.IsValidCharacterId(characterId))
            {
                return false;
            }
            PendingSelectionId = characterId;
            return true;
        }

        /// <summary>One-shot consume: returns the pending id (or null) and always clears it.</summary>
        public static string ConsumePendingSelection()
        {
            string id = PendingSelectionId;
            PendingSelectionId = null;
            return id;
        }

        // Statics survive Play sessions when domain reload is disabled; reset like the other
        // session statics (SceneFlow, LoadingTransition, ActiveCharacter).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            PendingSelectionId = null;
        }
    }
}
