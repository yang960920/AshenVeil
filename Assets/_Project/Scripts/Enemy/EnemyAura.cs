using UnityEngine;

namespace AshenVeil.Enemy
{
    /// <summary>
    /// Cursed Captain elite behavior: a periodic aura that hastes nearby enemies
    /// (EnemyController.ApplySpeedBoost with a short duration, refreshed every tick while
    /// they stay in range). Dormant until configured with a positive radius.
    /// Attach to: Enemy_Base.prefab.
    /// </summary>
    [RequireComponent(typeof(Combat.Health))]
    public class EnemyAura : MonoBehaviour
    {
        private const float TickInterval = 1f;
        private const float BoostDuration = 1.5f;

        private readonly Collider2D[] overlapBuffer = new Collider2D[16];

        private Combat.Health ownHealth;
        private float radius;
        private float speedMultiplier;
        private float tickTimer;

        private void Awake()
        {
            ownHealth = GetComponent<Combat.Health>();
            enabled = false;
        }

        /// <summary>Activates the aura from the enemy definition. Zero radius keeps it dormant.</summary>
        public void Configure(EnemyData data)
        {
            radius = data.AuraRadius;
            speedMultiplier = data.AuraSpeedMultiplier;
            enabled = radius > 0f && speedMultiplier > 1f;
        }

        private void Update()
        {
            if (ownHealth.IsDead)
            {
                return;
            }

            tickTimer -= Time.deltaTime;
            if (tickTimer > 0f)
            {
                return;
            }
            tickTimer = TickInterval;

            // Allies share this enemy's own layer.
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(1 << gameObject.layer);
            filter.useTriggers = false;

            int count = Physics2D.OverlapCircle(transform.position, radius, filter, overlapBuffer);
            for (int i = 0; i < count; i++)
            {
                if (overlapBuffer[i] == null)
                {
                    continue;
                }

                EnemyController ally = overlapBuffer[i].GetComponentInParent<EnemyController>();
                if (ally != null && ally.gameObject != gameObject)
                {
                    ally.ApplySpeedBoost(speedMultiplier, BoostDuration);
                }
            }
        }
    }
}
