using UnityEngine;
using AshenVeil.Cameras;
using AshenVeil.Combat;
using AshenVeil.Core;
using AshenVeil.Progression;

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
        private PlayerProgression progression;
        private PlayerSkillTree skillTree;
        private PlayerPassiveTree passiveTree;
        private PlayerRunes runes;
        private SkillCaster caster;

        // Base CombatStats derived from PlayerClassData at runtime. PlayerStats layers the equipped
        // item modifiers on top of this and pushes the result back through HandleStatsChanged
        // whenever the Equipment component changes.
        private CombatStats baseStats;

        /// <summary>Base combat stats derived from the assigned PlayerClassData. Null until ApplyClassData has run.</summary>
        public CombatStats BaseStats => baseStats;

        /// <summary>Currently applied class data. Used by save capture and the Continue flow.</summary>
        public PlayerClassData CurrentClass => classData;

        /// <summary>
        /// Re-derives base stats (class values + level growth) and pushes them through
        /// PlayerStats. Called by the save system after restoring progression, because
        /// LoadState raises no OnLevelUp and the level bonuses would otherwise be stale.
        /// </summary>
        public void RefreshBaseStats()
        {
            RebuildBaseStats();
        }

        private void Awake()
        {
            health = GetComponent<Health>();
            movement = GetComponent<PlayerMovement>();
            attack = GetComponent<PlayerAttack>();
            body = GetComponent<Rigidbody2D>();
            stats = GetComponent<PlayerStats>();
            progression = GetComponent<PlayerProgression>();
            skillTree = GetComponent<PlayerSkillTree>();
            passiveTree = GetComponent<PlayerPassiveTree>();
            runes = GetComponent<PlayerRunes>();
            caster = GetComponent<SkillCaster>();
        }

        private void OnEnable()
        {
            if (health != null)
            {
                health.OnDied += HandleDeath;
                health.OnDamaged += HandleDamaged;
            }

            if (stats != null)
            {
                stats.OnStatsChanged += HandleStatsChanged;
            }

            if (progression != null)
            {
                progression.OnLevelUp += HandleLevelUp;
            }
        }

        private void OnDisable()
        {
            if (health != null)
            {
                health.OnDied -= HandleDeath;
                health.OnDamaged -= HandleDamaged;
            }

            if (stats != null)
            {
                stats.OnStatsChanged -= HandleStatsChanged;
            }

            if (progression != null)
            {
                progression.OnLevelUp -= HandleLevelUp;
            }
        }

        private void Start()
        {
            ApplyClassData();
        }

        /// <summary>
        /// Switches the player's class and re-applies all class data (stats, basic attack,
        /// skill tree). Called by ClassSelectUI at demo start, before any combat. The skill
        /// tree model is rebuilt, so purchases reset - fine at game start, not meant for
        /// mid-run swaps.
        /// </summary>
        public void SetClass(PlayerClassData newClassData)
        {
            if (newClassData == null)
            {
                return;
            }

            classData = newClassData;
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

            // Inject the class skill tree before the first stat build so resolved skills are available.
            if (skillTree != null)
            {
                skillTree.Initialize(classData.SkillTree, progression);
            }

            // Passive graph next (its effect source must exist before the stat build), then the
            // rune loadout bound to the Q/E/R tree slots (indices 1..3; node 0 is the basic attack).
            if (passiveTree != null)
            {
                passiveTree.Initialize(classData.PassiveTree, progression);
            }
            if (runes != null && skillTree != null)
            {
                runes.Initialize(new[]
                {
                    skillTree.GetSkillAt(1),
                    skillTree.GetSkillAt(2),
                    skillTree.GetSkillAt(3)
                });
            }

            RebuildBaseStats();
        }

        /// <summary>
        /// Builds base stats from class values plus level-up growth, then pushes them through
        /// PlayerStats (which layers equipment and buffs on top via HandleStatsChanged).
        /// </summary>
        private void RebuildBaseStats()
        {
            if (classData == null)
            {
                return;
            }

            baseStats = CombatStats.FromBase(classData.MaxHealth, classData.MoveSpeed, classData.AttackPower);

            if (progression != null)
            {
                baseStats.Add(StatType.AttackPower, progression.AttackPowerBonus);
                baseStats.Add(StatType.MaxHP, progression.MaxHealthBonus);
            }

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

        private void HandleLevelUp(int newLevel)
        {
            RebuildBaseStats();

            // Classic ARPG level-up reward: refill health after the new MaxHP is applied.
            if (health != null)
            {
                health.HealFull();
            }

            AudioManager.Play(AudioCue.LevelUp);
        }

        // Combat feel: a short camera shake every time the player takes a hit.
        private void HandleDamaged(float damage, float remaining)
        {
            CameraShake.Shake(0.12f, 0.25f);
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
                // AttackSpeed stat is percent points (+20 = 1.2x); PlayerAttack scales the swing,
                // hit timing and cooldown, and PlayerAnimator mirrors it into the Animator so the
                // attack animation speeds up to match.
                attack.SetAttackSpeedBonus(effective.Get(StatType.AttackSpeed));
            }

            if (caster != null)
            {
                caster.Configure(effective.Get(StatType.AttackPower));
            }
        }

        private void HandleDeath()
        {
            Debug.Log("Player died.", this);
            AudioManager.Play(AudioCue.PlayerDeath);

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

        /// <summary>
        /// Respawns the dead player at the given position: restores the physics body and the
        /// components HandleDeath disabled, then revives Health at full HP. No-op while alive.
        /// Called by PlayerRespawner after the respawn countdown.
        /// </summary>
        public void Respawn(Vector3 position)
        {
            if (health == null || !health.IsDead)
            {
                return;
            }

            if (body != null)
            {
                body.bodyType = RigidbodyType2D.Dynamic;
                body.linearVelocity = Vector2.zero;
                body.position = position;
            }
            else
            {
                transform.position = position;
            }

            if (movement != null)
            {
                movement.enabled = true;
            }

            if (attack != null)
            {
                attack.enabled = true;
            }

            health.Revive();
        }
    }
}
