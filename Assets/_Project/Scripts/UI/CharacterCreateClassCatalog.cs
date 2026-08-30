using System;
using System.Collections.Generic;
using UnityEngine;
using AshenVeil.Player;

namespace AshenVeil.UI
{
    /// <summary>
    /// Data-driven class list for the character creation screen (owner request 2026-07-29,
    /// slice 3): one entry per selectable class, holding the class asset plus everything the
    /// preview needs (animator, idle state, one-shot select flourish, framing). The screen
    /// iterates this list - it never hardcodes per-class if/switch behaviour - so the demo
    /// scope stays exactly the entries registered here (the two approved demo classes; adding
    /// a class is a data change gated by the scope rules, not a code change). The first public
    /// demo exposes Berserker only; old Arcanist save identity stays in SaveRegistry.
    /// Asset location: Assets/_Project/ScriptableObjects/Characters/CharacterCreateCatalog.asset
    /// (created/refreshed by AshenVeil > Setup > Build Character Create Scene).
    /// </summary>
    [CreateAssetMenu(fileName = "CharacterCreateCatalog", menuName = "AshenVeil/Character Create Catalog", order = 11)]
    public class CharacterCreateClassCatalog : ScriptableObject
    {
        /// <summary>One selectable class and its preview wiring.</summary>
        [Serializable]
        public class Entry
        {
            [Tooltip("Class asset. Its ClassNameKey is the save classKey AND the localization key of the display name.")]
            public PlayerClassData classData;

            [Tooltip("Animator controller driving the world-side preview. Leave EMPTY while the class has no preview art yet - the screen then shows the localized 'preview unavailable' placeholder instead of borrowing another class's art.")]
            public RuntimeAnimatorController previewAnimator;

            [Tooltip("Looping state the preview idles in (state name on layer 0).")]
            public string idleStateName = "Idle";

            [Tooltip("Trigger parameter fired ONCE when this class becomes selected. Leave empty to skip the flourish and stay in idle (the safe fallback when no select clip exists).")]
            public string selectTriggerName = "";

            [Tooltip("Uniform local scale of the preview instance.")]
            public float previewScale = 1f;

            [Tooltip("Feet-anchor offset in world units, added to the slot's baseline feet position.")]
            public Vector2 previewFeetOffset = Vector2.zero;

            /// <summary>Localization key of the class name; doubles as the save classKey. Empty when unassigned.</summary>
            public string ClassKey => classData != null ? classData.ClassNameKey : "";
        }

        [Tooltip("Selectable classes in display order. First public demo scope: Ashbound Berserker only.")]
        [SerializeField] private List<Entry> entries = new List<Entry>();

        /// <summary>Selectable classes in display order.</summary>
        public IReadOnlyList<Entry> Entries => entries;
    }
}
