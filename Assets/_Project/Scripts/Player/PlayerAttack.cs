using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using AshenVeil.Combat;
using AshenVeil.Skills;

namespace AshenVeil.Player
{
    /// <summary>
    /// Melee attack for the player. On input it damages every other Health within range,
    /// using the values from the assigned SkillData.
    /// Attach to: Player.prefab (expects a Health component on the same GameObject).
    /// </summary>
    public class PlayerAttack : MonoBehaviour
    {
        [Tooltip("Skill used for the basic attack. Overwritten at runtime by PlayerController from PlayerClassData.")]
        [SerializeField] private SkillData skill;

        [Tooltip("Bonus damage added on top of the skill base damage. Set at runtime by PlayerController from PlayerClassData.")]
        [SerializeField] private float attackPower;

        [Tooltip("Origin offset of the attack overlap circle, relative to the player position.")]
        [SerializeField] private Vector2 attackOffset = Vector2.zero;

        private Health ownHealth;
        private float cooldownTimer;

        // Reused each attack so a single target is damaged only once, even if it has several colliders.
        private readonly HashSet<Health> hitTargets = new HashSet<Health>();

        private void Awake()
        {
            ownHealth = GetComponent<Health>();
        }

        /// <summary>Applies class data: the primary skill and the bonus attack power.</summary>
        public void Configure(SkillData primarySkill, float classAttackPower)
        {
            skill = primarySkill;
            attackPower = Mathf.Max(0f, classAttackPower);
        }

        private void Update()
        {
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
            if (attackPressed && cooldownTimer <= 0f)
            {
                PerformAttack();
                cooldownTimer = skill.Cooldown;
            }
        }

        private void PerformAttack()
        {
            Vector2 center = (Vector2)transform.position + attackOffset;
            float totalDamage = skill.Damage + attackPower;

            hitTargets.Clear();
            Collider2D[] hits = Physics2D.OverlapCircleAll(center, skill.Range);
            foreach (Collider2D hit in hits)
            {
                Health target = hit.GetComponentInParent<Health>();
                if (target != null && target != ownHealth && hitTargets.Add(target))
                {
                    target.TakeDamage(totalDamage);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Vector2 center = (Vector2)transform.position + attackOffset;
            float radius = skill != null ? skill.Range : 1.5f;
            Gizmos.DrawWireSphere(center, radius);
        }
    }
}
