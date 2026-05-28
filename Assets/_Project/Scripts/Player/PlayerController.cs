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

        // Base CombatStats derived from PlayerClassData at runtime. Equipment will later layer
        // its item modifiers on top of this via Equipment.BuildEffectiveStats(BaseStats).
        // Exposed but NOT yet consumed by PlayerAttack so the working damage path stays untouched.
        private CombatStats baseStats;

        /// <summary>Base combat stats derived from the assigned PlayerClassData. Null until ApplyClassData has run.</summary>
        public CombatStats BaseStats => baseStats;

        private void Awake()
        {
            health = GetComponent<Health>();
            movement = GetComponent<PlayerMovement>();
            attack = GetComponent<PlayerAttack>();
            body = GetComponent<Rigidbody2D>();
        }

        private void OnEnable()
        {
            if (health != null)
            {
                health.OnDied += HandleDeath;
            }
        }

        private void OnDisable()
        {
            if (health != null)
            {
                health.OnDied -= HandleDeath;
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
            // Future Equipment integration will read BaseStats and layer item modifiers on top of a clone.
            baseStats = CombatStats.FromBase(classData.MaxHealth, classData.MoveSpeed, classData.AttackPower);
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
