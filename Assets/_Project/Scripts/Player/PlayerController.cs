using UnityEngine;
using AshenVeil.Combat;

namespace AshenVeil.Player
{
    /// <summary>
    /// Applies PlayerClassData to the player's components and coordinates player state.
    /// Attach to: Player.prefab (expects Health, PlayerMovement, PlayerAttack, and Rigidbody2D on the same GameObject).
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [Tooltip("Class data that defines this player's stats and primary skill. Assign Class_AshboundBerserker.")]
        [SerializeField] private PlayerClassData classData;

        private Health health;
        private PlayerMovement movement;
        private PlayerAttack attack;
        private Rigidbody2D body;
        private PlayerStats stats;

        // Base CombatStats derived from PlayerClassData at runtime. PlayerStats layers the equipped
        // item modifiers on top of this and pushes the result back through HandleStatsChanged
        // whenever the Equipment component changes.
        private CombatStats baseStats;

        /// <summary>Base combat stats derived from the assigned PlayerClassData. Null until ApplyClassData has run.</summary>
        public CombatStats BaseStats => baseStats;

        private void Awake()
        {
            health = GetComponent<Health>();
            movement = GetComponent<PlayerMovement>();
            attack = GetComponent<PlayerAttack>();
            body = GetComponent<Rigidbody2D>();
            stats = GetComponent<PlayerStats>();
        }

        private void OnEnable()
        {
            if (health != null)
            {
                health.OnDied += HandleDeath;
            }

            if (stats != null)
            {
                stats.OnStatsChanged += HandleStatsChanged;
            }
        }

        private void OnDisable()
        {
            if (health != null)
            {
                health.OnDied -= HandleDeath;
            }

            if (stats != null)
            {
                stats.OnStatsChanged -= HandleStatsChanged;
            }
        }

        private void Start()
        {
            ApplyClassData();
        }

        /// <summary>Pushes PlayerClassData values into the health, movement, and attack components.</summary>
        private void ApplyClassData()
        {
            if (classData == null)
            {
                Debug.LogError("PlayerController has no PlayerClassData assigned.", this);
                return;
            }

            if (classData.PrimarySkill == null)
            {
                Debug.LogError($"PlayerClassData '{classData.name}' has no PrimarySkill assigned; PlayerAttack will not be able to attack.", this);
            }

            if (health != null)
            {
                health.Configure(classData.MaxHealth);
            }

            if (movement != null)
            {
                movement.Configure(classData.MoveSpeed);
            }

            if (attack != null)
            {
                attack.Configure(classData.PrimarySkill, classData.AttackPower);
            }

            // Build the base CombatStats container last so it reflects the class values that were just applied.
            baseStats = CombatStats.FromBase(classData.MaxHealth, classData.MoveSpeed, classData.AttackPower);

            if (stats != null)
            {
                // Triggers HandleStatsChanged (via OnStatsChanged) with base + already-equipped items.
                stats.Initialize(baseStats);
            }
            else
            {
                Debug.LogWarning("PlayerController found no PlayerStats component; equipment stat modifiers will not be applied.", this);
            }
        }

        /// <summary>
        /// Pushes the effective stats (base + equipment) into the consuming components.
        /// MaxHP changes preserve current health (no free heal on equip); the initial full heal
        /// happens once in ApplyClassData via Health.Configure.
        /// </summary>
        private void HandleStatsChanged(CombatStats effective)
        {
            if (effective == null)
            {
                return;
            }

            if (health != null)
            {
                health.SetMaxHealth(effective.Get(StatType.MaxHP));
                health.SetDefense(effective.Get(StatType.Defense));
            }

            if (movement != null)
            {
                movement.Configure(effective.Get(StatType.MoveSpeed));
            }

            if (attack != null && classData != null)
            {
                attack.Configure(classData.PrimarySkill, effective.Get(StatType.AttackPower));
            }
        }

        private void HandleDeath()
        {
            Debug.Log("Player died.", this);

            if (movement != null)
            {
                movement.enabled = false;
            }

            if (attack != null)
            {
                attack.enabled = false;
            }

            // Switch to Kinematic so enemy collisions cannot keep shoving the dead player around.
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
                body.bodyType = RigidbodyType2D.Kinematic;
            }
        }
    }
}
