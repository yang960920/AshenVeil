using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using AshenVeil.Combat;
using AshenVeil.Skills;
using AshenVeil.UI;

namespace AshenVeil.Player
{
    /// <summary>
    /// Casts the unlockable tree skills on Q / E / R (tree node indices 1 / 2 / 3; node 0 is the
    /// basic attack owned by PlayerAttack). W is deliberately NOT used - it belongs to WASD movement.
    /// Resolves effective values through PlayerSkillTree, applies the Docs/06 damage formula per
    /// target, and tracks one cooldown per skill.
    /// Attach to: Player.prefab (expects Health, PlayerAim, PlayerStats, PlayerSkillTree, Rigidbody2D).
    /// </summary>
    public class SkillCaster : MonoBehaviour
    {
        private const int OverlapBufferSize = 16;

        [Tooltip("Layers considered as valid skill targets. Must include the Enemy layer.")]
        [SerializeField] private LayerMask enemyLayers;

        [Tooltip("Bonus damage added to skill base damage. Set at runtime by PlayerController from the player's effective stats.")]
        [SerializeField] private float attackPower;

        private Health ownHealth;
        private PlayerAim aim;
        private PlayerStats stats;
        private PlayerSkillTree skillTree;
        private Rigidbody2D body;

        private readonly Collider2D[] overlapBuffer = new Collider2D[OverlapBufferSize];
        private readonly HashSet<Health> hitTargets = new HashSet<Health>();

        // Cooldown end time (Time.time based) per skill asset.
        private readonly Dictionary<SkillData, float> cooldownUntil = new Dictionary<SkillData, float>();

        private void Awake()
        {
            ownHealth = GetComponent<Health>();
            aim = GetComponent<PlayerAim>();
            stats = GetComponent<PlayerStats>();
            skillTree = GetComponent<PlayerSkillTree>();
            body = GetComponent<Rigidbody2D>();
        }

        /// <summary>Applies the effective attack power. Called by PlayerController on stat changes.</summary>
        public void Configure(float effectiveAttackPower)
        {
            attackPower = Mathf.Max(0f, effectiveAttackPower);
        }

        /// <summary>The tree skill bound to HUD slot 1..3 (Q/E/R), or null.</summary>
        public SkillData GetSkillForSlot(int slot)
        {
            return skillTree != null ? skillTree.GetSkillAt(slot) : null;
        }

        /// <summary>Seconds of cooldown remaining for the skill (0 when ready).</summary>
        public float GetCooldownRemaining(SkillData skill)
        {
            if (skill == null || !cooldownUntil.TryGetValue(skill, out float until))
            {
                return 0f;
            }
            return Mathf.Max(0f, until - Time.time);
        }

        private void Update()
        {
            if (ownHealth == null || ownHealth.IsDead || skillTree == null)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.qKey.wasPressedThisFrame) TryCast(1);
            if (keyboard.eKey.wasPressedThisFrame) TryCast(2);
            if (keyboard.rKey.wasPressedThisFrame) TryCast(3);
        }

        private void TryCast(int slot)
        {
            SkillData skill = GetSkillForSlot(slot);
            if (skill == null || !skillTree.IsUnlocked(skill) || GetCooldownRemaining(skill) > 0f)
            {
                return;
            }

            ResolvedSkill resolved = skillTree.Resolve(skill);
            Execute(resolved);
            cooldownUntil[skill] = Time.time + resolved.Cooldown;
        }

        private void Execute(ResolvedSkill resolved)
        {
            switch (resolved.Kind)
            {
                case SkillKind.MeleeBox:
                    DamageBox(resolved);
                    break;
                case SkillKind.AoeCircle:
                    DamageCircle(transform.position, resolved);
                    break;
                case SkillKind.Dash:
                    ExecuteDash(resolved);
                    break;
                case SkillKind.SelfBuff:
                    ExecuteBuff(resolved);
                    break;
                case SkillKind.Projectile:
                    ExecuteProjectile(resolved);
                    break;
                case SkillKind.AoeAtCursor:
                    ExecuteAoeAtCursor(resolved);
                    break;
            }
        }

        private void ExecuteProjectile(ResolvedSkill resolved)
        {
            Vector2 direction = aim != null ? aim.AimDirection : Vector2.right;
            SkillData source = resolved.Source;
            ProjectilePool.SpawnSpread(transform.position, direction, source.ProjectileCount, source.ProjectileSpread,
                resolved.Damage + attackPower, resolved.DamageMultiplier, source.ProjectileSpeed, resolved.Range, enemyLayers);
        }

        private void ExecuteAoeAtCursor(ResolvedSkill resolved)
        {
            Vector2 origin = transform.position;
            Vector2 point = aim != null ? aim.AimWorldPoint : origin + Vector2.right;

            // Cast distance is capped at the skill's range; aiming further drops the circle at the cap.
            Vector2 offset = point - origin;
            if (offset.magnitude > resolved.Range)
            {
                point = origin + offset.normalized * resolved.Range;
            }

            DamageCircle(point, resolved);
        }

        private void ExecuteDash(ResolvedSkill resolved)
        {
            Vector2 direction = aim != null ? aim.AimDirection : Vector2.right;
            Vector2 destination = (Vector2)transform.position + direction * resolved.DashDistance;

            // v1 is an instant reposition (the test scene has no walls). Replace with a swept
            // motion + collision check when real level geometry arrives.
            if (body != null)
            {
                body.position = destination;
            }
            else
            {
                transform.position = destination;
            }

            DamageCircle(destination, resolved);
        }

        private void ExecuteBuff(ResolvedSkill resolved)
        {
            if (stats == null || resolved.BuffAttackPower <= 0f || resolved.BuffDuration <= 0f)
            {
                return;
            }

            stats.AddTimedModifier(new StatModifier(StatType.AttackPower, resolved.BuffAttackPower), resolved.BuffDuration);
        }

        private void DamageBox(ResolvedSkill resolved)
        {
            Vector2 direction = aim != null ? aim.AimDirection : Vector2.right;
            Vector2 center = (Vector2)transform.position + direction * (resolved.Range * 0.5f);
            Vector2 size = new Vector2(resolved.Range, resolved.Width);
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            ContactFilter2D filter = BuildFilter();
            hitTargets.Clear();
            int count = Physics2D.OverlapBox(center, size, angle, filter, overlapBuffer);
            DamageOverlapped(count, resolved);
        }

        private void DamageCircle(Vector2 center, ResolvedSkill resolved)
        {
            ContactFilter2D filter = BuildFilter();
            hitTargets.Clear();
            int count = Physics2D.OverlapCircle(center, resolved.Radius, filter, overlapBuffer);
            DamageOverlapped(count, resolved);
        }

        private ContactFilter2D BuildFilter()
        {
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(enemyLayers);
            filter.useTriggers = true;
            return filter;
        }

        private void DamageOverlapped(int count, ResolvedSkill resolved)
        {
            float attackValue = resolved.Damage + attackPower;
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
                    float finalDamage = DamageCalculator.Calculate(attackValue, resolved.DamageMultiplier, target.Defense);
                    target.TakeDamage(finalDamage);
                    DamageTextPool.Spawn(target.transform.position, finalDamage);
                }
            }
        }
    }
}
