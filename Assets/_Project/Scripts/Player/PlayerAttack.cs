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

        private Health ownHealth;
        private PlayerAim aim;
        private PlayerSkillTree skillTree;
        private float cooldownTimer;

        // Preallocated overlap buffer.
        private readonly Collider2D[] overlapBuffer = new Collider2D[OverlapBufferSize];

        // Reused each attack so a single target is damaged only once, even if it has several colliders.
        private readonly HashSet<Health> hitTargets = new HashSet<Health>();

        /// <summary>Raised once each time a basic attack actually fires (after the cooldown gate).
        /// PlayerAnimator listens to this to play the attack animation.</summary>
        public event System.Action OnAttacked;

        private void Awake()
        {
            ownHealth = GetComponent<Health>();
            aim = GetComponent<PlayerAim>();
            // Optional: resolves enhancement nodes for the basic attack. Raw values are used when absent.
            skillTree = GetComponent<PlayerSkillTree>();
            if (aim == null)
            {
                Debug.LogError("PlayerAttack requires a PlayerAim component on the same GameObject; attacks will use the +X direction fallback.", this);
            }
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

            if (attackPressed && cooldownTimer <= 0f)
            {
                AudioManager.Play(AudioCue.PlayerAttack);
                ResolvedSkill resolved = skillTree != null ? skillTree.Resolve(skill) : ResolvedSkill.From(skill);
                if (resolved.Kind == SkillKind.Projectile)
                {
                    FireProjectile(resolved);
                }
                else
                {
                    PerformAttack(resolved);
                }
                cooldownTimer = resolved.Cooldown;
                OnAttacked?.Invoke();
            }
        }

        private void FireProjectile(ResolvedSkill resolved)
        {
            Vector2 direction = aim != null ? aim.AimDirection : Vector2.right;
            SkillData source = resolved.Source;
            ProjectilePool.SpawnSpread(transform.position, direction, source.ProjectileCount, source.ProjectileSpread,
                resolved.Damage + attackPower, resolved.DamageMultiplier, source.ProjectileSpeed, resolved.Range, enemyLayers);
        }

        private void PerformAttack(ResolvedSkill resolved)
        {
            Vector2 direction = aim != null ? aim.AimDirection : Vector2.right;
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
                    target.TakeDamage(finalDamage);
                    DamageTextPool.Spawn(target.transform.position, finalDamage);
                }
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
