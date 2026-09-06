using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using AshenVeil.Combat;
using AshenVeil.Core;
using AshenVeil.Enemy;
using AshenVeil.Runes;
using AshenVeil.Skills;
using AshenVeil.UI;
using AshenVeil.World;

namespace AshenVeil.Player
{
    /// <summary>
    /// Casts the unlockable tree skills on Q / E / R (tree node indices 1 / 2 / 3; node 0 is the
    /// basic attack owned by PlayerAttack). W is deliberately NOT used - it belongs to WASD movement.
    /// Resolves effective values through PlayerSkillTree, applies the Docs/06 damage formula per
    /// target, and tracks one cooldown per skill.
    /// The Dash kind (Q, Ruin Leap) is a committed run-jump-attack (owner decision 2026-07-11):
    /// the aim direction is locked at the cast, the flight interpolates to the swept destination
    /// over the clip's run+jump frames, the landing AoE fires at leapHitTime (clip f23), and
    /// movement/basic attacks stay locked for leapDuration. Death cancels the leap.
    /// The SelfBuff kind (E, Blood Roar) is a committed battlecry cast: the clip plays toward
    /// the last facing, the buff lands once at buffApplyTime (clip f08) and its duration runs
    /// on PlayerStats' timer; re-entry is blocked while casting. Death cancels an unlanded buff.
    /// The RadialMelee kind (R, Execution Spin) is a committed in-place 360-degree attack: the
    /// last facing is latched for its directional clip, one radial AoE lands at f14, and no root
    /// movement is authored or applied. Death is the only animation that can interrupt it.
    /// Attach to: Player.prefab (expects Health, PlayerAim, PlayerStats, PlayerSkillTree, Rigidbody2D).
    /// </summary>
    public class SkillCaster : MonoBehaviour
    {
        private const int OverlapBufferSize = 32;

        // Dash stops this far short of the wall it hit, so the body never ends up overlapping it.
        private const float DashSkin = 0.05f;

        [Tooltip("Layers considered as valid skill targets. Must include the Enemy layer.")]
        [SerializeField] private LayerMask enemyLayers;

        [Tooltip("Layers that block the dash (walls, pillars). Must include the Obstacle layer. When empty, dashes travel the full distance (pre-geometry behavior).")]
        [SerializeField] private LayerMask obstacleLayers;

        [Tooltip("Bonus damage added to skill base damage. Set at runtime by PlayerController from the player's effective stats.")]
        [SerializeField] private float attackPower;

        [Tooltip("Q leap only: time from the cast until the landing impact, matching the main hit frame of the 48-frame 13fps clip (f23 = 23/13 s; delivery suggests f22-f24). The player travels from the cast point to the dash destination over this window.")]
        [SerializeField] private float leapHitTime = 23f / 13f;

        [Tooltip("Q leap only: full clip length (48 frames @ 13fps). Movement input stays locked and no new basic attack or leap can start until it ends.")]
        [SerializeField] private float leapDuration = 48f / 13f;

        [Tooltip("Battlecry (SelfBuff) only: time from the cast until the buff lands, matching the shout frame f08 at the BuffSkill state's 3x playback (8/33 s; owner pace decision 2026-07-11). Keep in sync with the state speed.")]
        [SerializeField] private float buffApplyTime = 8f / 33f;

        [Tooltip("Battlecry (SelfBuff) only: how long movement stays locked. Ends at frame 30 of 32 at the BuffSkill state's 3x playback (~0.91s) - just BEFORE the state's 0.95 exit-time, so control provably returns the moment the shout visually ends, never after it.")]
        [SerializeField] private float buffCastDuration = 30f / 33f;

        [Tooltip("RadialMelee (Execution Spin) only: time from R cast until its one radial AoE, matching f14 of the 32-frame 12fps clip played at 2x (effective 24fps).")]
        [SerializeField] private float radialHitTime = 14f / 24f;

        [Tooltip("RadialMelee (Execution Spin) only: full 32-frame 12fps clip length at 2x playback (effective 24fps). Movement, basic attacks and other committed skills stay locked until it ends.")]
        [SerializeField] private float radialCastDuration = 32f / 24f;

        [Tooltip("Basic attack whose committed swing blocks starting the leap (and vice versa). Defaults to the PlayerAttack on this GameObject.")]
        [SerializeField] private PlayerAttack attack;

        private Health ownHealth;
        private PlayerAim aim;
        private PlayerStats stats;
        private PlayerSkillTree skillTree;
        private PlayerRunes runes;
        private Rigidbody2D body;
        private Collider2D bodyCollider;

        private readonly Collider2D[] overlapBuffer = new Collider2D[OverlapBufferSize];
        private readonly RaycastHit2D[] castBuffer = new RaycastHit2D[8];
        private readonly HashSet<Health> hitTargets = new HashSet<Health>();

        private sealed class ChargeState
        {
            public int Available = 1;
            public int Maximum = 1;
            public float NextReadyAt;
            public float RechargeDuration = 0.05f;
        }

        // A one-charge skill behaves like the old cooldown dictionary. Echoing Ruin raises Q to
        // two charges; spent charges recover serially using the rune-resolved cooldown.
        private readonly Dictionary<SkillData, ChargeState> chargeStates =
            new Dictionary<SkillData, ChargeState>();

        // In-flight Q leap: the player is committed for leapDuration; the position interpolates
        // from leapStart to leapDestination and the landing AoE fires at leapHitTime (clip f23).
        private float leapTimer;
        private float leapElapsed;
        private bool leapHitPending;
        private Vector2 leapStart;
        private Vector2 leapDestination;
        private RuneResolvedSkill pendingLeap;
        private RuneBehaviorSummary pendingLeapBehavior;
        private float activeLeapHitTime;
        private float activeLeapDuration;

        /// <summary>Raised when the Q leap starts, with the locked aim direction. PlayerAnimator
        /// listens to fire the QSkill trigger and aim the directional clip.</summary>
        public event System.Action<Vector2> OnLeapStarted;

        /// <summary>True while the Q leap is in progress. PlayerMovement locks movement,
        /// PlayerAnimator freezes the facing and PlayerAttack refuses new swings for its duration.</summary>
        public bool IsLeaping => leapTimer > 0f;

        /// <summary>Animator speed matching the rune-scaled Q preparation/lock timing.</summary>
        public float LeapAnimationSpeed => activeLeapDuration > 0f
            ? leapDuration / activeLeapDuration : 1f;

        // In-flight battlecry cast (SelfBuff kind): committed like the leap; the buff itself
        // lands once at buffApplyTime (clip f08) and then runs on PlayerStats' own timer.
        private float buffTimer;
        private float buffElapsed;
        private bool buffApplyPending;
        private RuneResolvedSkill pendingBuff;
        private RuneBehaviorSummary pendingBuffBehavior;

        /// <summary>Raised when the battlecry cast starts. PlayerAnimator listens to fire the
        /// BuffSkill trigger; the clip plays toward the last facing (no aim redirect).</summary>
        public event System.Action OnBuffCastStarted;

        /// <summary>True while the battlecry cast is in progress.</summary>
        public bool IsBuffCasting => buffTimer > 0f;

        // In-flight radial melee cast: the visual spins in place and the existing one-shot
        // DamageCircle path fires exactly once at the authored f14 contact frame.
        private float radialTimer;
        private float radialElapsed;
        private bool radialHitPending;
        private RuneResolvedSkill pendingRadial;
        private RuneBehaviorSummary pendingRadialBehavior;
        private float activeRadialHitTime;
        private float activeRadialDuration;

        /// <summary>Raised when Execution Spin starts. PlayerAnimator fires the RSkill trigger
        /// without changing DirX/DirY, so the cast keeps the last facing.</summary>
        public event System.Action OnRadialCastStarted;

        /// <summary>True while the committed radial melee cast is in progress.</summary>
        public bool IsRadialCasting => radialTimer > 0f;

        /// <summary>Animator speed matching the rune-scaled R total duration.</summary>
        public float RadialAnimationSpeed => activeRadialDuration > 0f
            ? radialCastDuration / activeRadialDuration : 1f;

        /// <summary>Movement multiplier during a committed skill. Enduring Cycle explicitly
        /// permits movement at 70%; all other committed skills remain fully locked.</summary>
        public float CurrentMovementMultiplier
        {
            get
            {
                if (!IsBusy)
                {
                    return 1f;
                }
                if (IsRadialCasting && pendingRadialBehavior.AllowsMovementWhileSpinning)
                {
                    return pendingRadialBehavior.SpinMovementMultiplier;
                }
                return 0f;
            }
        }

        /// <summary>True while any committed skill action (leap, battlecry or radial melee) is running.
        /// PlayerMovement, PlayerAttack and PlayerAnimator gate on this.</summary>
        public bool IsBusy => IsLeaping || IsBuffCasting || IsRadialCasting;

        private void Awake()
        {
            equipment = GetComponent<AshenVeil.Inventory.Equipment>();
            ownHealth = GetComponent<Health>();
            aim = GetComponent<PlayerAim>();
            stats = GetComponent<PlayerStats>();
            skillTree = GetComponent<PlayerSkillTree>();
            runes = GetComponent<PlayerRunes>();
            body = GetComponent<Rigidbody2D>();
            if (attack == null)
            {
                attack = GetComponent<PlayerAttack>();
            }

            // The dash sweeps only the physics (non-trigger) collider; the pickup trigger is
            // larger than the body and would otherwise stop dashes a full radius early.
            foreach (Collider2D candidate in GetComponents<Collider2D>())
            {
                if (!candidate.isTrigger)
                {
                    bodyCollider = candidate;
                    break;
                }
            }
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
            if (skill == null)
            {
                return 0f;
            }

            if (!chargeStates.TryGetValue(skill, out ChargeState state))
            {
                return 0f;
            }
            RefreshCharges(state);
            return state.Available > 0 ? 0f : Mathf.Max(0f, state.NextReadyAt - Time.time);
        }

        private void OnEnable()
        {
            if (equipment != null) equipment.OnChanged += RefreshActiveShout;
            AshenVeil.Save.ActiveCharacter.OnChanged += ResetCharacterShout;
            if (runes != null)
            {
                runes.OnChanged += RefreshRuneChargeCaps;
            }
        }

        private void OnDestroy()
        {
            AshenVeil.Save.ActiveCharacter.OnChanged -= ResetCharacterShout;
            if (runes != null)
            {
                runes.OnChanged -= RefreshRuneChargeCaps;
            }
        }

        private AshenVeil.Inventory.Equipment equipment;
        private ResolvedSkill activeShout;
        private RuneBehaviorSummary activeShoutBehavior;
        private float shoutStartedAt, shoutExpiresAt;
        private string activeShoutSource;

        private void ResetCharacterShout()
        {
            buffTimer = 0;
            buffApplyPending = false;
            ClearActiveShout();
        }

        private void ClearActiveShout()
        {
            if (!string.IsNullOrEmpty(activeShoutSource))
                stats?.ReplaceShoutBuff(activeShoutSource, 0, 0, 0, 0, 0);
            activeShoutSource = null;
        }

        private void RefreshActiveShout()
        {
            if (string.IsNullOrEmpty(activeShoutSource) || stats == null) return;
            if (Time.time >= shoutExpiresAt) { ClearActiveShout(); return; }
            ApplyActiveShout();
        }

        private void ApplyActiveShout()
        {
            var bonus = equipment != null ? equipment.Set.GetShoutBonus(activeShout.Source) : default;
            float power = bonus.PowerMultiplier;
            shoutExpiresAt = shoutStartedAt + activeShout.BuffDuration * bonus.DurationMultiplier;
            float remaining = Mathf.Max(0f, shoutExpiresAt - Time.time);
            stats.ReplaceShoutBuff(activeShoutSource, activeShout.BuffAttackPower * power,
                activeShoutBehavior.MoveSpeedBuffPercent * power,
                activeShoutBehavior.AttackSpeedBuffPercent * power,
                activeShoutBehavior.DefenseBuffFlat * power, remaining);
            if (remaining <= 0f) activeShoutSource = null;
        }

        private void RefreshRuneChargeCaps()
        {
            if (skillTree == null)
            {
                return;
            }
            for (int slot = 1; slot <= 3; slot++)
            {
                SkillData skill = GetSkillForSlot(slot);
                if (skill == null)
                {
                    continue;
                }
                RuneResolvedSkill resolved = ResolveForSlot(slot, skill);
                RuneBehaviorSummary behavior = RuneBehaviorResolver.Resolve(resolved.BehavioralEffects);
                GetChargeState(skill, 1 + behavior.ExtraCharges);
            }
        }

        private void Update()
        {
            // Paused (class select / demo end screens): ignore skill input entirely.
            if (Time.timeScale == 0f)
            {
                return;
            }

            TickLeap();
            TickBuffCast();
            TickRadialCast();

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
            // E doubles as the interact key (healer, portals). Inside an interaction zone the
            // press belongs to the interaction, never to the E-slot skill (BUG-004).
            if (keyboard.eKey.wasPressedThisFrame && !InteractionZones.PlayerInside) TryCast(2);
            if (keyboard.rKey.wasPressedThisFrame) TryCast(3);
        }

        private void TryCast(int slot)
        {
            SkillData skill = GetSkillForSlot(slot);
            if (skill == null || !skillTree.IsUnlocked(skill))
            {
                return;
            }

            RuneResolvedSkill resolved = ResolveForSlot(slot, skill);
            RuneBehaviorSummary behavior = RuneBehaviorResolver.Resolve(resolved.BehavioralEffects);
            ChargeState chargeState = GetChargeState(skill, 1 + behavior.ExtraCharges);
            RefreshCharges(chargeState);
            if (chargeState.Available <= 0)
            {
                return;
            }

            // The leap, battlecry and radial melee are committed actions like the basic swing:
            // no commit can start while another is running. This also blocks self re-entry.
            bool committedKind = resolved.Skill.Kind == SkillKind.Dash
                || resolved.Skill.Kind == SkillKind.SelfBuff
                || resolved.Skill.Kind == SkillKind.RadialMelee;
            if (committedKind && (IsBusy || (attack != null && attack.IsAttacking)))
            {
                return;
            }

            AudioManager.Play(AudioCue.SkillCast);
            Execute(resolved, behavior);
            ConsumeCharge(chargeState, ComputeFinalCooldown(resolved, behavior));
        }

        private RuneResolvedSkill ResolveForSlot(int slot, SkillData skill)
        {
            ResolvedSkill treeResolved = skillTree.Resolve(skill);
            return runes != null
                ? runes.ResolveForSlot(slot - 1, treeResolved)
                : RuneEffectResolver.Resolve(treeResolved, null);
        }

        private ChargeState GetChargeState(SkillData skill, int requestedMaximum)
        {
            requestedMaximum = Mathf.Max(1, requestedMaximum);
            if (!chargeStates.TryGetValue(skill, out ChargeState state))
            {
                state = new ChargeState
                {
                    Available = requestedMaximum,
                    Maximum = requestedMaximum
                };
                chargeStates.Add(skill, state);
                return state;
            }

            if (requestedMaximum != state.Maximum)
            {
                int delta = requestedMaximum - state.Maximum;
                state.Maximum = requestedMaximum;
                state.Available = Mathf.Clamp(state.Available + Mathf.Max(0, delta), 0, state.Maximum);
                if (state.Available >= state.Maximum)
                {
                    state.NextReadyAt = 0f;
                }
            }
            return state;
        }

        private static void ConsumeCharge(ChargeState state, float rechargeDuration)
        {
            bool wasFull = state.Available >= state.Maximum;
            state.Available = Mathf.Max(0, state.Available - 1);
            state.RechargeDuration = Mathf.Max(0.05f, rechargeDuration);
            if (wasFull || state.NextReadyAt <= Time.time)
            {
                state.NextReadyAt = Time.time + state.RechargeDuration;
            }
        }

        private static void RefreshCharges(ChargeState state)
        {
            while (state.Available < state.Maximum && Time.time >= state.NextReadyAt)
            {
                state.Available++;
                if (state.Available < state.Maximum)
                {
                    state.NextReadyAt += state.RechargeDuration;
                }
                else
                {
                    state.NextReadyAt = 0f;
                }
            }
        }

        /// <summary>
        /// Final cooldown after the SkillCooldownReduction stat (percent, clamped 0..70 so
        /// cooldowns keep meaning). Committed kinds can never cool down faster than their own
        /// action lock (plan contract: Q/R cooldown >= lock duration), floor 0.05s.
        /// </summary>
        private float ComputeFinalCooldown(RuneResolvedSkill runeResolved,
            RuneBehaviorSummary behavior)
        {
            ResolvedSkill resolved = runeResolved.Skill;
            float reduction = stats != null && stats.EffectiveStats != null
                ? Mathf.Clamp(stats.EffectiveStats.Get(StatType.SkillCooldownReduction), 0f, 70f)
                : 0f;
            float cooldown = resolved.Cooldown * (1f - reduction / 100f);

            switch (resolved.Kind)
            {
                case SkillKind.Dash:
                    cooldown = Mathf.Max(cooldown, leapDuration * behavior.CastTimeMultiplier);
                    break;
                case SkillKind.RadialMelee:
                    cooldown = Mathf.Max(cooldown, Mathf.Max(
                        radialCastDuration * behavior.SpinDurationMultiplier,
                        radialHitTime * behavior.SpinPeriodMultiplier));
                    break;
                case SkillKind.SelfBuff:
                    cooldown = Mathf.Max(cooldown, buffCastDuration);
                    break;
            }

            return Mathf.Max(0.05f, cooldown);
        }

        private void Execute(RuneResolvedSkill resolved, RuneBehaviorSummary behavior)
        {
            switch (resolved.Skill.Kind)
            {
                case SkillKind.MeleeBox:
                    DamageBox(resolved);
                    break;
                case SkillKind.AoeCircle:
                    DamageCircle(transform.position, resolved);
                    break;
                case SkillKind.Dash:
                    ExecuteDash(resolved, behavior);
                    break;
                case SkillKind.SelfBuff:
                    ExecuteBuff(resolved, behavior);
                    break;
                case SkillKind.Projectile:
                    ExecuteProjectile(resolved);
                    break;
                case SkillKind.AoeAtCursor:
                    ExecuteAoeAtCursor(resolved);
                    break;
                case SkillKind.RadialMelee:
                    ExecuteRuneRadialMelee(resolved, behavior);
                    break;
            }
        }

        private void ExecuteProjectile(RuneResolvedSkill runeResolved)
        {
            ResolvedSkill resolved = runeResolved.Skill;
            Vector2 direction = aim != null ? aim.AimDirection : Vector2.right;
            SkillData source = resolved.Source;
            ProjectilePool.SpawnSpread(transform.position, direction, source.ProjectileCount, source.ProjectileSpread,
                resolved.Damage + attackPower, resolved.DamageMultiplier, source.ProjectileSpeed, resolved.Range, enemyLayers);
        }

        private void ExecuteAoeAtCursor(RuneResolvedSkill runeResolved)
        {
            ResolvedSkill resolved = runeResolved.Skill;
            Vector2 origin = transform.position;
            Vector2 point = aim != null ? aim.AimWorldPoint : origin + Vector2.right;

            // Cast distance is capped at the skill's range; aiming further drops the circle at the cap.
            Vector2 offset = point - origin;
            if (offset.magnitude > resolved.Range)
            {
                point = origin + offset.normalized * resolved.Range;
            }

            DamageCircle(point, runeResolved);
        }

        private void ExecuteDash(RuneResolvedSkill runeResolved, RuneBehaviorSummary behavior)
        {
            ResolvedSkill resolved = runeResolved.Skill;
            Vector2 direction = aim != null ? aim.AimDirection : Vector2.right;
            float distance = resolved.DashDistance;

            // Sweep the body collider along the dash so the player stops at the first wall
            // instead of teleporting through it. With no obstacle mask (older scenes without
            // level geometry) the dash keeps its full distance.
            if (bodyCollider != null && obstacleLayers.value != 0)
            {
                ContactFilter2D filter = new ContactFilter2D();
                filter.SetLayerMask(obstacleLayers);
                filter.useTriggers = false;
                int hitCount = bodyCollider.Cast(direction, filter, castBuffer, distance);
                for (int i = 0; i < hitCount; i++)
                {
                    distance = Mathf.Min(distance, Mathf.Max(0f, castBuffer[i].distance - DashSkin));
                }
            }

            // Commit the leap (owner decision 2026-07-11, run-jump-attack clip): the direction is
            // locked now, the flight interpolates in FixedUpdate over the run+jump frames, and
            // the landing (position snap + AoE) fires at leapHitTime = the clip's impact frame.
            leapStart = body != null ? body.position : (Vector2)transform.position;
            leapDestination = leapStart + direction * distance;
            leapElapsed = 0f;
            activeLeapHitTime = leapHitTime * behavior.CastTimeMultiplier;
            activeLeapDuration = leapDuration * behavior.CastTimeMultiplier;
            leapTimer = activeLeapDuration;
            leapHitPending = true;
            pendingLeap = runeResolved;
            pendingLeapBehavior = behavior;
            OnLeapStarted?.Invoke(direction);
        }

        /// <summary>Advances the committed leap: cancels it on death (Death interrupts Q) and
        /// fires the landing impact - destination snap plus the AoE circle - at leapHitTime.</summary>
        private void TickLeap()
        {
            if (leapTimer <= 0f)
            {
                return;
            }

            leapTimer -= Time.deltaTime;
            leapElapsed += Time.deltaTime;

            if (ownHealth != null && ownHealth.IsDead)
            {
                leapTimer = 0f;
                leapHitPending = false;
                return;
            }

            if (leapHitPending && leapElapsed >= activeLeapHitTime)
            {
                leapHitPending = false;
                if (body != null)
                {
                    body.position = leapDestination;
                }
                else
                {
                    transform.position = leapDestination;
                }
                DamageCircle(leapDestination, pendingLeap, pendingLeapBehavior);
            }
        }

        private void FixedUpdate()
        {
            // Carry the flight: MovePosition drives the motion (PlayerMovement zeroes the input
            // velocity while IsLeaping), reaching the destination exactly at the impact frame.
            if (leapTimer > 0f && leapHitPending && body != null)
            {
                float progress = Mathf.Clamp01(leapElapsed / Mathf.Max(0.01f, activeLeapHitTime));
                body.MovePosition(Vector2.Lerp(leapStart, leapDestination, progress));
            }
        }

        private void OnDisable()
        {
            if (equipment != null) equipment.OnChanged -= RefreshActiveShout;
            AshenVeil.Save.ActiveCharacter.OnChanged -= ResetCharacterShout;
            ClearActiveShout();
            if (runes != null)
            {
                runes.OnChanged -= RefreshRuneChargeCaps;
            }
            // Mirrors PlayerAttack: a disable mid-leap or mid-cast must not leave a stale lock.
            leapTimer = 0f;
            leapHitPending = false;
            buffTimer = 0f;
            buffApplyPending = false;
            radialTimer = 0f;
            radialHitPending = false;
        }

        private void ExecuteBuff(RuneResolvedSkill runeResolved, RuneBehaviorSummary behavior)
        {
            ResolvedSkill resolved = runeResolved.Skill;
            if (stats == null || resolved.BuffAttackPower <= 0f || resolved.BuffDuration <= 0f)
            {
                return;
            }

            // Commit the battlecry: the animation is only the cast. The buff itself lands once
            // at buffApplyTime (clip f08) in TickBuffCast, and its duration then runs on the
            // stat system's own timer - independent of the clip length.
            pendingBuff = runeResolved;
            pendingBuffBehavior = behavior;
            buffElapsed = 0f;
            buffTimer = buffCastDuration;
            buffApplyPending = true;
            OnBuffCastStarted?.Invoke();

            // TEMP diagnostic (2026-07-11): remove once the battlecry lock report is resolved.
            Debug.Log($"[Battlecry] cast start - lock {buffCastDuration:F3}s, buff at {buffApplyTime:F3}s", this);
        }

        /// <summary>Advances the committed battlecry: dying mid-shout before the buff lands
        /// cancels it (Death interrupts the cast); once applied, the timed modifier persists
        /// even if the animation is cut short.</summary>
        private void TickBuffCast()
        {
            if (buffTimer <= 0f)
            {
                return;
            }

            buffTimer -= Time.deltaTime;
            buffElapsed += Time.deltaTime;

            // TEMP diagnostic (2026-07-11): remove once the battlecry lock report is resolved.
            if (buffTimer <= 0f)
            {
                Debug.Log($"[Battlecry] lock released at {buffElapsed:F3}s " +
                    $"(IsAttacking={attack != null && attack.IsAttacking}, IsLeaping={IsLeaping})", this);
            }

            if (ownHealth != null && ownHealth.IsDead)
            {
                buffTimer = 0f;
                buffApplyPending = false;
                return;
            }

            if (buffApplyPending && buffElapsed >= buffApplyTime)
            {
                buffApplyPending = false;
                // Source-keyed: recasting the same buff skill REFRESHES its remaining time
                // instead of stacking a second copy (plan contract for Blood Roar).
                activeShout = pendingBuff.Skill;
                activeShoutBehavior = pendingBuffBehavior;
                activeShoutSource = "selfbuff:" + (activeShout.Source != null ? activeShout.Source.name : "unknown");
                shoutStartedAt = Time.time;
                ApplyActiveShout();
                // This branch consumes buffApplyPending BEFORE stats/health events run.
                // Equipment refreshes and timed-buff rebuilds never enter this heal path.
                var imprints = GetComponent<PlayerAshenImprints>();
                float healPercent = imprints != null ? imprints.GetShoutHealPercent(activeShout.Source) : 0;
                if (healPercent > 0 && ownHealth != null)
                    ownHealth.Heal(ownHealth.MaxHealth * healPercent / 100f);
            }
        }

        // Kept as the neutral internal entry point used by the established R-skill regression
        // tests and any legacy reflection harness. Runtime casts use ExecuteRuneRadialMelee.
        private void ExecuteRadialMelee(ResolvedSkill resolved)
        {
            ExecuteRuneRadialMelee(RuneEffectResolver.Resolve(resolved, null),
                RuneBehaviorSummary.None);
        }

        private void ExecuteRuneRadialMelee(RuneResolvedSkill resolved, RuneBehaviorSummary behavior)
        {
            pendingRadial = resolved;
            pendingRadialBehavior = behavior;
            radialElapsed = 0f;
            activeRadialHitTime = radialHitTime * behavior.SpinPeriodMultiplier;
            activeRadialDuration = radialCastDuration * behavior.SpinDurationMultiplier;
            radialTimer = Mathf.Max(activeRadialDuration, activeRadialHitTime);
            radialHitPending = true;
            OnRadialCastStarted?.Invoke();
        }

        /// <summary>
        /// Advances Execution Spin and applies its one radial AoE at f14. DamageCircle already
        /// clears and uses hitTargets, so several colliders belonging to one enemy still take
        /// damage only once. Death before the contact frame cancels the pending hit.
        /// </summary>
        private void TickRadialCast()
        {
            if (radialTimer <= 0f)
            {
                return;
            }

            radialTimer -= Time.deltaTime;
            radialElapsed += Time.deltaTime;

            if (ownHealth != null && ownHealth.IsDead)
            {
                radialTimer = 0f;
                radialHitPending = false;
                return;
            }

            if (radialHitPending && radialElapsed >= activeRadialHitTime)
            {
                radialHitPending = false;
                DamageCircle(transform.position, pendingRadial, pendingRadialBehavior);
            }
        }

        private void DamageBox(RuneResolvedSkill runeResolved)
        {
            ResolvedSkill resolved = runeResolved.Skill;
            Vector2 direction = aim != null ? aim.AimDirection : Vector2.right;
            Vector2 center = (Vector2)transform.position + direction * (resolved.Range * 0.5f);
            Vector2 size = new Vector2(resolved.Range, resolved.Width);
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            ContactFilter2D filter = BuildFilter();
            hitTargets.Clear();
            int count = Physics2D.OverlapBox(center, size, angle, filter, overlapBuffer);
            DamageOverlapped(count, runeResolved, RuneBehaviorResolver.Resolve(runeResolved.BehavioralEffects));
        }

        private void DamageCircle(Vector2 center, RuneResolvedSkill runeResolved)
        {
            DamageCircle(center, runeResolved,
                RuneBehaviorResolver.Resolve(runeResolved.BehavioralEffects));
        }

        private void DamageCircle(Vector2 center, RuneResolvedSkill runeResolved,
            RuneBehaviorSummary behavior)
        {
            ResolvedSkill resolved = runeResolved.Skill;
            ContactFilter2D filter = BuildFilter();
            hitTargets.Clear();
            int count = Physics2D.OverlapCircle(center, resolved.Radius, filter, overlapBuffer);
            DamageOverlapped(count, runeResolved, behavior);
        }

        private ContactFilter2D BuildFilter()
        {
            ContactFilter2D filter = new ContactFilter2D();
            filter.SetLayerMask(enemyLayers);
            filter.useTriggers = true;
            return filter;
        }

        private void DamageOverlapped(int count, RuneResolvedSkill runeResolved,
            RuneBehaviorSummary behavior)
        {
            ResolvedSkill resolved = runeResolved.Skill;
            float attackValue = resolved.Damage + attackPower;

            // Critical/lifesteal stats come from the same effective pool the passives feed.
            CombatStats effective = stats != null ? stats.EffectiveStats : null;
            float critChance = effective != null ? effective.Get(StatType.CriticalChance) : 0f;
            float critBonus = effective != null ? effective.Get(StatType.CriticalDamage) : 0f;
            float lifeSteal = effective != null ? effective.Get(StatType.LifeSteal) : 0f;
            float totalDealt = 0f;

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
                    finalDamage *= runeResolved.FinalDamageMultiplier;
                    EnemyController enemy = target.GetComponent<EnemyController>();
                    if (enemy != null && enemy.IsElite)
                    {
                        finalDamage *= behavior.EliteDamageMultiplier;
                    }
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
    }
}
