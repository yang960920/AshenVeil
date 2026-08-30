using UnityEngine;
using AshenVeil.Passives;
using AshenVeil.Skills;

namespace AshenVeil.Player
{
    /// <summary>
    /// Data definition for a playable class.
    /// This is a ScriptableObject; create instances from the Unity asset menu
    /// (Create > AshenVeil > Player Class Data) under Assets/_Project/ScriptableObjects/Characters/.
    /// </summary>
    [CreateAssetMenu(fileName = "Class_", menuName = "AshenVeil/Player Class Data", order = 0)]
    public class PlayerClassData : ScriptableObject
    {
        [Header("Localization Keys")]
        [Tooltip("Localization key for the class name, e.g. class.ashbound_berserker.name. Store a key here, never visible text.")]
        [SerializeField] private string classNameKey;

        [Tooltip("Localization key for the class description, e.g. class.ashbound_berserker.desc.")]
        [SerializeField] private string classDescKey;

        [Header("Base Stats")]
        [Tooltip("Starting maximum health for this class.")]
        [SerializeField] private float maxHealth = 120f;

        [Tooltip("Movement speed in world units per second.")]
        [SerializeField] private float moveSpeed = 5f;

        [Tooltip("Attack power added on top of the skill base damage.")]
        [SerializeField] private float attackPower = 10f;

        [Header("Skills")]
        [Tooltip("Primary (basic attack) skill for this class.")]
        [SerializeField] private SkillData primarySkill;

        [Tooltip("Skill tree for this class (unlocks + enhancement nodes). Assign SkillTree_AshboundBerserker.")]
        [SerializeField] private SkillTreeData skillTree;

        [Tooltip("Passive graph for this class. Assign PassiveTree_AshboundBerserker (built by AshenVeil > Setup > Build Berserker Passive Tree). May stay null for classes without a tree yet.")]
        [SerializeField] private PassiveTreeData passiveTree;

        /// <summary>Localization key for the class name.</summary>
        public string ClassNameKey => classNameKey;

        /// <summary>Localization key for the class description.</summary>
        public string ClassDescKey => classDescKey;

        /// <summary>Starting maximum health.</summary>
        public float MaxHealth => maxHealth;

        /// <summary>Movement speed in world units per second.</summary>
        public float MoveSpeed => moveSpeed;

        /// <summary>Attack power added on top of skill base damage.</summary>
        public float AttackPower => attackPower;

        /// <summary>Primary skill for this class.</summary>
        public SkillData PrimarySkill => primarySkill;

        /// <summary>Skill tree for this class. May be null while a class has no tree yet.</summary>
        public SkillTreeData SkillTree => skillTree;

        /// <summary>Passive graph for this class. May be null while a class has no passive tree yet.</summary>
        public PassiveTreeData PassiveTree => passiveTree;

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            maxHealth = Mathf.Max(1f, maxHealth);
            moveSpeed = Mathf.Max(0f, moveSpeed);
            attackPower = Mathf.Max(0f, attackPower);
        }
    }
}
