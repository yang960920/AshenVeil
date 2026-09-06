using UnityEngine;
using AshenVeil.Combat;

namespace AshenVeil.Progression
{
    /// <summary>
    /// Grants XP to the player when this enemy dies. Mirrors the LootDropper pattern:
    /// subscribes to the local Health.OnDied and resolves the receiver once in Start
    /// (Player tag fallback; spawners should prefer SetTarget).
    /// Attach to: enemy prefabs (Enemy_HollowThrall.prefab).
    /// </summary>
    [RequireComponent(typeof(Health))]
    public class XpReward : MonoBehaviour
    {
        [Tooltip("XP granted to the player when this enemy dies.")]
        [SerializeField] private int xpAmount = 10;

        private Health health;
        private PlayerProgression target;
        private AshenVeil.Enemy.EnemyController enemy;
        private bool reported;

        private void Awake()
        {
            health = GetComponent<Health>();
            enemy = GetComponent<AshenVeil.Enemy.EnemyController>();
        }

        private void OnEnable()
        {
            if (!health.IsDead) reported = false;
            health.OnDied += HandleDeath;
            health.OnRevived += ResetReceipt;
        }

        private void OnDisable()
        {
            health.OnDied -= HandleDeath;
            health.OnRevived -= ResetReceipt;
        }

        private void Start()
        {
            // Fallback: when no target has been injected by a spawner, search by the Player tag.
            if (target != null)
            {
                return;
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.GetComponent<PlayerProgression>();
            }

            if (target == null)
            {
                Debug.LogWarning("XpReward could not find a PlayerProgression on the Player; no XP will be granted.", this);
            }
        }

        /// <summary>Injects the XP receiver from an external spawner. Call before or after Start().</summary>
        public void SetTarget(PlayerProgression newTarget)
        {
            target = newTarget;
        }

        /// <summary>Overrides the XP amount. Called by EnemyController.ApplyDefinition for roster variants.</summary>
        public void Configure(int newAmount)
        {
            xpAmount = Mathf.Max(0, newAmount);
        }

        private void HandleDeath()
        {
            if (reported) return;
            reported = true;
            // Report the kill before the XP lands so on-kill passives see the trigger even at
            // the exact moment a level-up rebuilds stats.
            KillEvents.ReportEnemyKilled(xpAmount, gameObject.name);
            KillEvents.ReportClassifiedKill(enemy != null ? enemy.Definition : null, target);

            if (target != null)
            {
                target.AddXp(xpAmount);
            }
        }

        private void ResetReceipt() { reported = false; }

        private void OnValidate()
        {
            if (xpAmount < 0) xpAmount = 0;
        }
    }
}
