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

        [Tooltip("Melee reach radius in world units used by the attack overlap check.")]
        [SerializeField] private float range = 1.5f;

        /// <summary>Localization key for the skill name.</summary>
        public string SkillNameKey => skillNameKey;

        /// <summary>Localization key for the skill description.</summary>
        public string SkillDescKey => skillDescKey;

        /// <summary>Base damage before class attack power.</summary>
        public float Damage => damage;

        /// <summary>Cooldown in seconds.</summary>
        public float Cooldown => cooldown;

        /// <summary>Melee reach radius in world units.</summary>
        public float Range => range;
    }
}
