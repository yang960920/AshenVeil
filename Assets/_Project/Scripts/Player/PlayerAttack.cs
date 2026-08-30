using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using AshenVeil.Combat;
using AshenVeil.Core;
using AshenVeil.Skills;
using AshenVeil.UI;

namespace AshenVeil.Player
{
    /// <summary>
    /// Basic attack for the player, driven by the class primary skill's kind: MeleeBox sweeps a
    /// directional box aligned with PlayerAim (Ashbound Berserker), Projectile fires through the
    /// ProjectilePool (Ember Arcanist). Other kinds fall back to the melee box.
    /// The melee swing is a committed action (owner decision 2026-07-11): the direction is locked
    /// at the click, movement is locked for attackDuration (PlayerMovement polls IsAttacking),
    /// the hit box fires after meleeHitDelay when the axe visually connects, and a new basic
    /// attack cannot start until the swing ends - so the effective melee period is
    /// max(skill cooldown, attackDuration) / AttackSpeed. The AttackSpeed multiplier (base value
    /// + equipment percent stat) scales the swing, hit timing, cooldown AND the animation (the
    /// Animator's Attack state reads the AttackSpeed parameter, mirrored by PlayerAnimator).
    /// Projectile attacks scale their cooldown only (instant, no lock).
    /// Attach to: Player.prefab (expects Health and PlayerAim on the same GameObject).
    /// </summary>
    public class PlayerAttack : MonoBehaviour
    {
        // Reusable overlap buffer so attacks do not allocate every swing (Codex performance note).
        private const int OverlapBufferSize = 16;

        [Tooltip("Skill used for the basic attack. Overwritten at runtime by PlayerController from PlayerClassData.")]
        [SerializeField] private SkillData skill;

        [Tooltip("Bonus damage added on top of the skill base damage. Set at runtime by PlayerController from the player's effective stats (class base + equipment).")]
        [SerializeField] private float attackPower;

        [Tooltip("Layers considered as valid attack targets. Must include the Enemy layer or attacks will hit nothing.")]
        [SerializeField] private LayerMask enemyLayers;

        [Tooltip("Melee only: delay from the swing start until the hit box fires, matching the axe-contact frame of the 32-frame 13fps attack (f10 = 10/13 s; the delivery suggests f09-f12).")]
        [SerializeField] private float meleeHitDelay = 10f / 13f;

        [Tooltip("Melee only: full swing duration (32 frames @ 13fps). Movement and new basic attacks stay locked until it ends.")]
        [SerializeField] private float attackDuration = 32f / 13f;

        [Tooltip("Skill caster whose committed Q/E/R casts block starting a basic attack. Defaults to the SkillCaster on this GameObject.")]
        [SerializeField] private SkillCaster caster;

        [Tooltip("Base attack-speed multiplier before item bonuses (1 = the authored 2.46s swing; 1.37 = the owner-tuned ~1.8s swing, 2026-07-11). The AttackSpeed stat adds percent on top; the final multiplier scales the animation, hit timing, swing lock and cooldown together.")]
        [SerializeField] private float baseAttackSpeed = 1.37f;

        private Health ownHealth;
        private PlayerAim aim;
        private PlayerSkillTree skillTree;
        private PlayerStats stats;
        private float cooldownTimer;

        // In-flight melee swing: the player is committed (movement locked via IsAttacking) and
        // the hit box fires after meleeHitDelay with the direction locked at the click.
        private float attackTimer;
        private float hitTimer;
        private bool hitPending;
        private ResolvedSkill pendingSkill;
        private Vector2 pendingDirection;

        // Percent bonus from the AttackSpeed equipment stat (+20 = 1.2x), pushed by PlayerController.
        private float attackSpeedPercent;

        // Preallocated overlap buffer.
        private readonly Collider2D[] overlapBuffer = new Collider2D[OverlapBufferSize];

        // Reused each attack so a single target is damaged only once, even if it has several colliders.
        private readonly HashSet<Health> hitTargets = new HashSet<Health>();

        /// <summary>Raised once each time a basic attack actually fires (after the cooldown gate).
        /// PlayerAnimator listens to this to play the attack animation.</summary>
        public event System.Action OnAttacked;

        /// <summary>True while a committed melee swing is in progress. PlayerMovement locks
        /// movement and PlayerAnimator freezes the facing direction for its duration.</summary>
        public bool IsAttacking => attackTimer > 0f;

        /// <summary>Final attack-speed multiplier: baseAttackSpeed scaled by the equipment percent
        /// bonus. PlayerAnimator mirrors this into the Animator's AttackSpeed parameter so the
        /// attack animation plays at the same rate the timers run. Floored so timers stay finite.</summary>
        public float AttackSpeed => Mathf.Max(0.1f, baseAttackSpeed * (1f + attackSpeedPercent * 0.01f));

        /// <summary>Sets the AttackSpeed stat bonus in percent points (+20 = 1.2x). Called by
        /// PlayerController whenever the effective stats (base + equipment) change.</summary>
        public void SetAttackSpeedBonus(float percentPoints)
        {
            attackSpeedPercent = percentPoints;
        }

        private void Awake()
        {
            ownHealth = GetComponent<Health>();
            aim = GetComponent<PlayerAim>();
            if (caster == null)
            {
                caster = GetComponent<SkillCaster>();
            }
            // Optional: resolves enhancement nodes for the basic attack. Raw values are used when absent.
            skillTree = GetComponent<PlayerSkillTree>();
            // Optional: critical/lifesteal stats. Attacks work without it (0% crit, 0% steal).
            stats = GetComponent<PlayerStats>();
            if (aim == null)
            {
                Debug.LogError("PlayerAttack requires a PlayerAim component on the same GameObject; attacks will use the +X direction fallback.", this);
            }
        }

        private void OnDisable()
        {
            // Death (PlayerController.HandleDeath) disables this component mid-swing; drop the
            // committed swing so a revived player is never movement-locked by a stale timer.
            attackTimer = 0f;
            hitTimer = 0f;
            hitPending = false;
        }

        /// <summary>Applies class data: the primary skill and the bonus attack power.</summary>
        public void Configure(SkillData primarySkill, float classAttackPower)
        {
            skill = primarySkill;
            attackPower = Mathf.Max(0f, classAttackPower);
        }

        private void Update()
        {
            // Paused (class select / demo end screens): ignore attack input entirely.
            if (Time.timeScale == 0f)
            {
                return;
            }

            if (cooldownTimer > 0f)
            {
                cooldownTimer -= Time.deltaTime;
            }

            TickSwing();

            if (skill == null || ownHealth == null || ownHealth.IsDead)
            {
                return;
            }

            Mouse mouse = Mouse.current;
            bool attackPressed = mouse != null && mouse.leftButton.wasPressedThisFrame;

            // Clicks on UI (inventory window, tooltip) must not swing the weapon.
            if (attackPressed && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                attackPressed = false;
            }

            if (attackPressed && cooldownTimer <= 0f && attackTimer <= 0f
                && (caster == null || !caster.IsBusy))
            {
                AudioManager.Play(AudioCue.PlayerAttack);
                ResolvedSkill resolved = skillTree != null ? skillTree.Resolve(skill) : ResolvedSkill.From(skill);
                float speed = AttackSpeed; // scales swing, hit timing and cooldown together
                if (resolved.Kind == SkillKind.Projectile)
                {
                    FireProjectile(resolved); // Arcanist: instant, no movement commit.
                }
                else
                {
                    // Melee commits to the full swing: the direction is locked at the click and
                    // the hit box fires when the axe visually connects (meleeHitDelay).
                    pendingSkill = resolved;
                    pendingDirection = aim != null ? aim.AimDirection : Vector2.right;
                    hitTimer = meleeHitDelay / speed;
                    hitPending = true;
                    attackTimer = attackDuration / speed;
                }
                cooldownTimer = resolved.Cooldown / speed;
                OnAttacked?.Invoke();
            }
        }

        /// <summary>Advances the committed melee swing: releases the movement lock when the swing
        /// ends and fires the delayed hit box at the axe-contact frame. Dying mid-windup cancels
        /// the strike (and the lock) so a dead player never deals damage.</summary>
        private void TickSwing()
        {
            if (attackTimer > 0f)
            {
                attackTimer -= Time.deltaTime;
            }

            if (!hitPending)
            {
                return;
            }

            if (ownHealth != null && ownHealth.IsDead)
            {
                hitPending = false;
                attackTimer = 0f;
                return;
            }

            hitTimer -= Time.deltaTime;
            if (hitTimer <= 0f)
            {
                hitPending = false;
                PerformAttack(pendingSkill, pendingDirection);
            }
        }

        private void FireProjectile(ResolvedSkill resolved)
        {
            Vector2 direction = aim != null ? aim.AimDirection : Vector2.right;
            SkillData source = resolved.Source;
            ProjectilePool.SpawnSpread(transform.position, direction, source.ProjectileCount, source.ProjectileSpread,
                resolved.Damage + attackPower, resolved.DamageMultiplier, source.ProjectileSpeed, resolved.Range, enemyLayers);
        }

        private void PerformAttack(ResolvedSkill resolved, Vector2 direction)
        {
            float length = resolved.Range;
            float width = resolved.Width;

            // Place the box so its near edge sits on the player and it extends "length" units toward the cursor.
            Vector2 center = (Vector2)transform.position + direction * (length * 0.5f);
            Vector2 size = new Vector2(length, width);
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            // Attack value = flat skill damage (with tree enhancements) + effective attack power.
            float attackValue = resolved.Damage + attackPower;

            // Unity 6 deprecated OverlapBoxNonAlloc; the replacement is OverlapBox with a ContactFilter2D.
            // SetLayerMask also flips useLayerMask on, so enemyLayers filtering still works the same way.
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(enemyLayers);
            filter.useTriggers = true;

            // Critical/lifesteal stats come from the same effective pool the passives feed.
            CombatStats effective = stats != null ? stats.EffectiveStats : null;
            float critChance = effective != null ? effective.Get(StatType.CriticalChance) : 0f;
            float critBonus = effective != null ? effective.Get(StatType.CriticalDamage) : 0f;
            float lifeSteal = effective != null ? effective.Get(StatType.LifeSteal) : 0f;
            float totalDealt = 0f;

            hitTargets.Clear();
            int count = Physics2D.OverlapBox(center, size, angle, filter, overlapBuffer);
            for (int i = 0; i < count; i++)
            {
                Collider2D hit = overlapBuffer[i];
                if (hit == null)
                {
                    continue;
                }

                Health target = hit.GetComponentInParent<Health>();
                if (target != null && target != ownHealth && hitTargets.Add(target))
                {
                    // Defense is read per target. The floating text shows the post-defense outgoing
                    // damage; it is still NOT clamped against the target's remaining HP (C-1 decision).
                    float finalDamage = DamageCalculator.Calculate(attackValue, resolved.DamageMultiplier, target.Defense);
                    if (DamageCalculator.RollCritical(critChance, Random.value))
                    {
                        finalDamage = DamageCalculator.ApplyCritical(finalDamage, critBonus);
                    }
                    target.TakeDamage(finalDamage);
                    totalDealt += finalDamage;
                    DamageTextPool.Spawn(target.transform.position, finalDamage);
                }
            }

            if (totalDealt > 0f && lifeSteal > 0f && ownHealth != null)
            {
                ownHealth.Heal(DamageCalculator.LifeStealHeal(totalDealt, lifeSteal));
            }
        }

        private void OnDrawGizmosSelected()
        {
            Vector2 direction = Application.isPlaying && aim != null ? aim.AimDirection : Vector2.right;
            float length = skill != null ? skill.Range : 1.5f;
            float width = skill != null ? skill.AttackWidth : 1f;
            Vector2 center = (Vector2)transform.position + direction * (length * 0.5f);
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            Gizmos.color = Color.red;
            Matrix4x4 previous = Gizmos.matrix;
            Gizmos.matrix = Matrix4x4.TRS(center, Quaternion.Euler(0f, 0f, angle), Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, new Vector3(length, width, 0f));
            Gizmos.matrix = previous;
        }
    }
}
