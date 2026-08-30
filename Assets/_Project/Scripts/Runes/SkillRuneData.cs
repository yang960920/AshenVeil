using System.Collections.Generic;
using UnityEngine;
using AshenVeil.Items;
using AshenVeil.Skills;

namespace AshenVeil.Runes
{
    /// <summary>
    /// One hidden-drop skill rune: a farmable item that changes how an ALREADY-OWNED Q/E/R skill
    /// behaves (never a new active skill; the basic attack takes no runes in the first demo).
    /// Compatible with exactly one skill and one slot family; equip rules live in
    /// RuneLoadoutModel, effect math in RuneEffectResolver.
    /// Generated/updated by AshenVeil > Setup > Build Berserker Runes And Drop Profiles;
    /// saved under Assets/_Project/ScriptableObjects/Runes/.
    /// </summary>
    [CreateAssetMenu(fileName = "Rune_", menuName = "AshenVeil/Skill Rune", order = 7)]
    public class SkillRuneData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Stable string id used by save data and drops, e.g. berserker.ruinleap.wide_impact. NEVER change after release.")]
        [SerializeField] private string runeId;

        [Header("Localization Keys")]
        [Tooltip("Localization key for the rune name, e.g. rune.berserker.ruinleap.wide_impact.name. Never visible text.")]
        [SerializeField] private string nameKey;

        [Tooltip("Localization key for the rune description.")]
        [SerializeField] private string descKey;

        [Header("Presentation")]
        [Tooltip("64x64 transparent icon. May stay null until art is ready.")]
        [SerializeField] private Sprite icon;

        [Header("Compatibility")]
        [Tooltip("The one skill this rune can attach to (Skill_RuinLeap / Skill_BloodRoar / Skill_ExecutionSpin).")]
        [SerializeField] private SkillData compatibleSkill;

        [Tooltip("The one slot direction this rune fits (Transform / Operation / Amplify).")]
        [SerializeField] private RuneSlotFamily family;

        [Tooltip("Rarity tier shown on drop/tooltip. Runes are hidden drops; Rare by default.")]
        [SerializeField] private ItemRarity rarity = ItemRarity.Rare;

        [Header("Effects")]
        [Tooltip("What the rune changes. Strong upsides carry explicit downsides (plan section 6).")]
        [SerializeField] private List<RuneEffect> effects = new List<RuneEffect>();

        public string RuneId => runeId;
        public string NameKey => nameKey;
        public string DescKey => descKey;
        public Sprite Icon => icon;
        public SkillData CompatibleSkill => compatibleSkill;
        public RuneSlotFamily Family => family;
        public ItemRarity Rarity => rarity;
        public IReadOnlyList<RuneEffect> Effects => effects;

        /// <summary>True when any effect needs the stage-4 behavioral wiring (SkillCaster/Animator).</summary>
        public bool HasBehavioralEffects
        {
            get
            {
                for (int i = 0; i < effects.Count; i++)
                {
                    if (!effects[i].IsNumeric)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        /// <summary>
        /// Fills every field. Editor builder / test use ONLY - never call from gameplay code
        /// (runeId is save identity and must stay stable).
        /// </summary>
        public void Configure(string newRuneId, string newNameKey, string newDescKey,
            SkillData newCompatibleSkill, RuneSlotFamily newFamily, ItemRarity newRarity,
            List<RuneEffect> newEffects)
        {
            runeId = newRuneId;
            nameKey = newNameKey;
            descKey = newDescKey;
            compatibleSkill = newCompatibleSkill;
            family = newFamily;
            rarity = newRarity;
            effects = newEffects ?? new List<RuneEffect>();
        }
    }
}
