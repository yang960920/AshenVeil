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

        [Header("Presentation")]
        [Tooltip("Borderless transparent skill icon shared by the HUD and skill tree.")]
        [SerializeField] private Sprite icon;

        [Header("Combat Values")]
        [Tooltip("Base damage for one use of this skill, before the class attack power is added.")]
        [SerializeField] private float damage = 10f;

        [Tooltip("Seconds before the skill can be used again.")]
        [SerializeField] private float cooldown = 0.5f;

        [Tooltip("Forward reach in world units. LENGTH of the attack box (MeleeBox), max travel distance (Projectile), or max cast distance from the player (AoeAtCursor).")]
        [SerializeField] private float range = 1.5f;

        [Tooltip("Lateral width of the directional attack box, perpendicular to the aim direction.")]
        [SerializeField] private float attackWidth = 1f;

        [Header("Behavior")]
        [Tooltip("How SkillCaster executes this skill. MeleeBox is the basic-attack shape.")]
        [SerializeField] private SkillKind skillKind = SkillKind.MeleeBox;

        [Tooltip("Docs/06 damage formula multiplier: FinalDamage = Max(1, attackValue * multiplier - defense).")]
        [SerializeField] private float damageMultiplier = 1f;

        [Tooltip("Circle radius for AoeCircle/RadialMelee skills and the Dash landing hit.")]
        [SerializeField] private float radius = 2f;

        [Tooltip("Travel distance in world units (Dash kind only).")]
        [SerializeField] private float dashDistance = 4f;

        [Tooltip("Flat AttackPower added while the buff is active (SelfBuff kind only).")]
        [SerializeField] private float buffAttackPower = 0f;

        [Tooltip("Buff duration in seconds (SelfBuff kind only).")]
        [SerializeField] private float buffDuration = 0f;

        [Tooltip("Projectile travel speed in world units per second (Projectile kind only).")]
        [SerializeField] private float projectileSpeed = 10f;

        [Tooltip("Projectiles fired per cast (Projectile kind only). 1 = single straight shot.")]
        [SerializeField] private int projectileCount = 1;

        [Tooltip("Total fan spread in degrees across all projectiles (Projectile kind, count > 1).")]
        [SerializeField] private float projectileSpread = 0f;

        /// <summary>Localization key for the skill name.</summary>
        public string SkillNameKey => skillNameKey;

        /// <summary>Localization key for the skill description.</summary>
        public string SkillDescKey => skillDescKey;

        /// <summary>Borderless transparent icon used by runtime UI. May be null while art is pending.</summary>
        public Sprite Icon => icon;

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

        /// <summary>Execution behavior of this skill.</summary>
        public SkillKind Kind => skillKind;

        /// <summary>Damage formula multiplier, with a fallback to 1 for assets serialized before the field existed.</summary>
        public float DamageMultiplier => damageMultiplier > 0f ? damageMultiplier : 1f;

        /// <summary>AoE radius, with a fallback for assets serialized before the field existed.</summary>
        public float Radius => radius > 0f ? radius : 2f;

        /// <summary>Dash travel distance (Dash kind only).</summary>
        public float DashDistance => dashDistance;

        /// <summary>Flat AttackPower granted while the buff is active (SelfBuff kind only).</summary>
        public float BuffAttackPower => buffAttackPower;

        /// <summary>Buff duration in seconds (SelfBuff kind only).</summary>
        public float BuffDuration => buffDuration;

        /// <summary>Projectile travel speed, with a fallback for assets serialized before the field existed.</summary>
        public float ProjectileSpeed => projectileSpeed > 0f ? projectileSpeed : 10f;

        /// <summary>Projectiles per cast, with a fallback for assets serialized before the field existed.</summary>
        public int ProjectileCount => projectileCount > 0 ? projectileCount : 1;

        /// <summary>Total fan spread in degrees (Projectile kind, count > 1).</summary>
        public float ProjectileSpread => projectileSpread > 0f ? projectileSpread : 0f;

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            damage = Mathf.Max(0f, damage);
            cooldown = Mathf.Max(0f, cooldown);
            range = Mathf.Max(0.1f, range);
            attackWidth = Mathf.Max(0.1f, attackWidth);
            damageMultiplier = Mathf.Max(0.1f, damageMultiplier);
            radius = Mathf.Max(0.1f, radius);
            dashDistance = Mathf.Max(0f, dashDistance);
            buffAttackPower = Mathf.Max(0f, buffAttackPower);
            buffDuration = Mathf.Max(0f, buffDuration);
            projectileSpeed = Mathf.Max(0.1f, projectileSpeed);
            projectileCount = Mathf.Max(1, projectileCount);
            projectileSpread = Mathf.Max(0f, projectileSpread);
        }
    }
}
