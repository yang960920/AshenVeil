using UnityEngine;

namespace AshenVeil.Skills
{
    /// <summary>
    /// Data definition for a single active skill.
    /// This is a ScriptableObject; create instances from the Unity asset menu
    /// (Create > AshenVeil > Skill Data) under Assets/_Project/ScriptableObjects/Skills/.
    /// </summary>
    [CreateAssetMenu(fileName = "Skill_", menuName = "AshenVeil/Skill Data", order = 0)]
    public class SkillData : ScriptableObject
    {
        [Header("Localization Keys")]
        [Tooltip("Localization key for the skill name, e.g. skill.ash_cleave.name. Store a key here, never visible text.")]
        [SerializeField] private string skillNameKey;

        [Tooltip("Localization key for the skill description, e.g. skill.ash_cleave.desc.")]
        [SerializeField] private string skillDescKey;

        [Header("Combat Values")]
        [Tooltip("Base damage for one use of this skill, before the class attack power is added.")]
        [SerializeField] private float damage = 10f;

        [Tooltip("Seconds before the skill can be used again.")]
        [SerializeField] private float cooldown = 0.5f;

        [Tooltip("Forward reach in world units. Used as the LENGTH of the directional attack box (along the aim direction).")]
        [SerializeField] private float range = 1.5f;

        [Tooltip("Lateral width of the directional attack box, perpendicular to the aim direction.")]
        [SerializeField] private float attackWidth = 1f;

        /// <summary>Localization key for the skill name.</summary>
        public string SkillNameKey => skillNameKey;

        /// <summary>Localization key for the skill description.</summary>
        public string SkillDescKey => skillDescKey;

        /// <summary>Base damage before class attack power.</summary>
        public float Damage => damage;

        /// <summary>Cooldown in seconds.</summary>
        public float Cooldown => cooldown;

        /// <summary>Forward reach of the directional attack box (length along aim direction).</summary>
        public float Range => range;

        /// <summary>
        /// Lateral width of the directional attack box, with a runtime fallback for older assets that
        /// were serialized before attackWidth existed (Unity loads missing fields as 0).
        /// </summary>
        public float AttackWidth => attackWidth > 0f ? attackWidth : 1f;

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            damage = Mathf.Max(0f, damage);
            cooldown = Mathf.Max(0f, cooldown);
            range = Mathf.Max(0.1f, range);
            attackWidth = Mathf.Max(0.1f, attackWidth);
        }
    }
}
