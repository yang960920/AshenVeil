using UnityEngine;
using AshenVeil.Loot;

namespace AshenVeil.Enemy
{
    /// <summary>
    /// Data definition for one enemy variant (Docs/08 roster). One generic Enemy_Base.prefab is
    /// specialized at spawn time by EnemyController.ApplyDefinition(data): stats, tint, scale,
    /// and which behavior components activate (ranged attack, death explosion, speed aura,
    /// damage pulse - each stays dormant while its values are zero).
    /// Create instances via Create > AshenVeil > Enemy Data and save them under
    /// Assets/_Project/ScriptableObjects/Enemies/.
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyData_", menuName = "AshenVeil/Enemy Data", order = 5)]
    public class EnemyData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Localization key for the enemy display name, e.g. enemy.hollow_thrall.name. Store a key, never visible text.")]
        [SerializeField] private string displayNameKey;

        [Header("Core Stats")]
        [Tooltip("Maximum health.")]
        [SerializeField] private float maxHealth = 40f;

        [Tooltip("Flat damage reduction applied via DamageCalculator on the attacker's side.")]
        [SerializeField] private float defense = 0f;

        [Tooltip("Chase speed in world units per second.")]
        [SerializeField] private float moveSpeed = 2.5f;

        [Tooltip("Contact damage per hit. 0 disables contact damage (e.g. the exploder).")]
        [SerializeField] private float contactDamage = 8f;

        [Tooltip("Seconds between contact hits.")]
        [SerializeField] private float attackCooldown = 1f;

        [Tooltip("Distance from this enemy's pivot to the player within which melee hits land. Sized to cover the visual touch ring around the player regardless of collider fit (BUG-011); second-row enemies stay out of reach. NOT scaled by Scale - tune per variant.")]
        [SerializeField] private float meleeRange = 1.5f;

        [Tooltip("XP granted to the player on death.")]
        [SerializeField] private int xpReward = 10;

        [Header("Detection (0 radius = chase immediately)")]
        [Tooltip("Distance at which an idle enemy notices the player and enters combat. 0 = no gate: chases immediately (use for tight tutorial rooms). On wide maps set this near the camera's half-width (e.g. ~10) so enemies wake as they come on-screen.")]
        [SerializeField] private float detectionRadius = 0f;

        [Tooltip("Distance beyond which an engaged enemy gives up and returns to idle after a short delay. 0 = never de-aggro (chase to death). Keep larger than Detection Radius to avoid flicker.")]
        [SerializeField] private float deaggroRadius = 0f;

        [Header("Presentation")]
        [Tooltip("Sprite tint for this variant (placeholder art reads by color).")]
        [SerializeField] private Color tint = Color.red;

        [Tooltip("Uniform transform scale for this variant.")]
        [SerializeField] private float scale = 1f;

        [Tooltip("Animator controller driving this variant's sprite animation (Idle8/Walk8 blend trees reading Speed/DirX/DirY/LocomotionPlayback, applied by EnemyAnimator). Null = static placeholder sprite using tint/scale only.")]
        [SerializeField] private RuntimeAnimatorController animatorController;

        [Tooltip("Walk-cycle playback multiplier at this variant's own Move Speed (1 = the authored 24fps cycle). Foot-slide mitigation per creature, mirroring the player's stride fix: small fast creatures need faster cycling per world unit (RotHound ~3), human-sized shamblers are fine at 1.")]
        [SerializeField] private float locomotionPlaybackMultiplier = 1f;

        [Tooltip("Quantizes movement-facing to eight sprite directions and keeps the current sector briefly across boundaries. Enable only for direct-rendered 8-direction sprite sets whose asymmetric silhouettes visibly pop when raw steering jitters.")]
        [SerializeField] private bool useEightDirectionFacingHysteresis = false;

        [Tooltip("Extra degrees beyond each 22.5-degree sector boundary before an eight-direction facing change is accepted. Presentation only; 0 selects the nearest direction immediately.")]
        [SerializeField] private float directionHysteresisDegrees = 0f;

        [Tooltip("Seconds this variant's authored Death clip plays before the corpse linger starts. 0 = keep the EnemyDeathPresentation component default (the shared 1.34s clip length). Set only for variants whose Death clip is longer (AshCaster: 32 frames @ 9.0566 fps = 3.533s). Presentation timing only - never a balance value.")]
        [SerializeField] private float deathPresentationSeconds = 0f;

        [Header("Ranged (0 damage = melee only)")]
        [Tooltip("Preferred distance: the enemy stops approaching once within this range. 0 = melee chaser.")]
        [SerializeField] private float keepDistance = 0f;

        [Tooltip("Max distance at which projectiles are fired.")]
        [SerializeField] private float fireRange = 0f;

        [Tooltip("Projectile base damage. 0 disables the ranged attack entirely.")]
        [SerializeField] private float projectileDamage = 0f;

        [Tooltip("Projectile travel speed.")]
        [SerializeField] private float projectileSpeed = 8f;

        [Tooltip("Seconds between shots.")]
        [SerializeField] private float projectileCooldown = 2.5f;

        [Tooltip("Seconds movement stays locked after a projectile is fired so authored attack motion cannot slide. 0 keeps legacy movement. Tune to the attack clip length per ranged variant.")]
        [SerializeField] private float rangedAttackMoveLockDuration = 0f;

        [Tooltip("Optional variant-exclusive projectile art (owner 2026-08-10: the AshCaster fireball). The sprite must face +X; the pooled projectile shows it untinted and rotated to the flight direction. Null = the shared default projectile visual (orange square), used by every other shooter.")]
        [SerializeField] private Sprite projectileSprite;

        [Header("Death Explosion (0 damage = off)")]
        [Tooltip("Damage dealt to the player when this enemy dies in range. Also detonates on player contact.")]
        [SerializeField] private float explosionDamage = 0f;

        [Tooltip("Explosion radius in world units.")]
        [SerializeField] private float explosionRadius = 0f;

        [Header("Ally Speed Aura (0 radius = off)")]
        [Tooltip("Radius of the elite speed aura that hastes nearby enemies.")]
        [SerializeField] private float auraRadius = 0f;

        [Tooltip("Move speed multiplier granted by the aura, e.g. 1.35.")]
        [SerializeField] private float auraSpeedMultiplier = 1f;

        [Header("Damage Pulse (0 damage = off)")]
        [Tooltip("Damage of the periodic AoE pulse around this enemy (Burning Warden).")]
        [SerializeField] private float pulseDamage = 0f;

        [Tooltip("Pulse radius in world units.")]
        [SerializeField] private float pulseRadius = 0f;

        [Tooltip("Seconds between pulses.")]
        [SerializeField] private float pulseInterval = 4f;

        [Header("Classification")]
        [Tooltip("Elite flag used by classification and the shared elite aura presentation.")]
        [SerializeField] private bool isElite = false;

        [Tooltip("Stage-4 equipment/rune drop profile. Explicit per enemy tier; injected into LootDropper by EnemyController.")]
        [SerializeField] private DropProfileData dropProfile;

        public string DisplayNameKey => displayNameKey;
        public float MaxHealth => maxHealth;
        public float Defense => defense;
        public float MoveSpeed => moveSpeed;
        public float ContactDamage => contactDamage;
        public float AttackCooldown => attackCooldown;
        public float MeleeRange => meleeRange;
        public int XpReward => xpReward;
        public float DetectionRadius => detectionRadius;
        public float DeaggroRadius => deaggroRadius;
        public Color Tint => tint;
        public float Scale => scale;
        public RuntimeAnimatorController AnimatorController => animatorController;
        public float LocomotionPlaybackMultiplier => locomotionPlaybackMultiplier;
        public bool UseEightDirectionFacingHysteresis => useEightDirectionFacingHysteresis;
        public float DirectionHysteresisDegrees => directionHysteresisDegrees;
        public float DeathPresentationSeconds => deathPresentationSeconds;
        public float KeepDistance => keepDistance;
        public float FireRange => fireRange;
        public float ProjectileDamage => projectileDamage;
        public float ProjectileSpeed => projectileSpeed;
        public float ProjectileCooldown => projectileCooldown;
        public float RangedAttackMoveLockDuration => rangedAttackMoveLockDuration;
        public Sprite ProjectileSprite => projectileSprite;
        public float ExplosionDamage => explosionDamage;
        public float ExplosionRadius => explosionRadius;
        public float AuraRadius => auraRadius;
        public float AuraSpeedMultiplier => auraSpeedMultiplier;
        public float PulseDamage => pulseDamage;
        public float PulseRadius => pulseRadius;
        public float PulseInterval => pulseInterval;
        public bool IsElite => isElite;
        public DropProfileData DropProfile => dropProfile;

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            maxHealth = Mathf.Max(1f, maxHealth);
            defense = Mathf.Max(0f, defense);
            moveSpeed = Mathf.Max(0f, moveSpeed);
            contactDamage = Mathf.Max(0f, contactDamage);
            attackCooldown = Mathf.Max(0.1f, attackCooldown);
            meleeRange = Mathf.Max(0.1f, meleeRange);
            locomotionPlaybackMultiplier = Mathf.Max(0.1f, locomotionPlaybackMultiplier);
            directionHysteresisDegrees = Mathf.Clamp(directionHysteresisDegrees, 0f, 22.4f);
            deathPresentationSeconds = Mathf.Max(0f, deathPresentationSeconds);
            xpReward = Mathf.Max(0, xpReward);
            detectionRadius = Mathf.Max(0f, detectionRadius);
            deaggroRadius = Mathf.Max(0f, deaggroRadius);
            if (deaggroRadius > 0f && deaggroRadius < detectionRadius)
            {
                deaggroRadius = detectionRadius;
            }
            scale = Mathf.Max(0.1f, scale);
            keepDistance = Mathf.Max(0f, keepDistance);
            fireRange = Mathf.Max(0f, fireRange);
            projectileDamage = Mathf.Max(0f, projectileDamage);
            projectileSpeed = Mathf.Max(0.1f, projectileSpeed);
            projectileCooldown = Mathf.Max(0.2f, projectileCooldown);
            rangedAttackMoveLockDuration = Mathf.Max(0f, rangedAttackMoveLockDuration);
            explosionDamage = Mathf.Max(0f, explosionDamage);
            explosionRadius = Mathf.Max(0f, explosionRadius);
            auraRadius = Mathf.Max(0f, auraRadius);
            auraSpeedMultiplier = Mathf.Max(1f, auraSpeedMultiplier);
            pulseDamage = Mathf.Max(0f, pulseDamage);
            pulseRadius = Mathf.Max(0f, pulseRadius);
            pulseInterval = Mathf.Max(0.5f, pulseInterval);
        }
    }
}
