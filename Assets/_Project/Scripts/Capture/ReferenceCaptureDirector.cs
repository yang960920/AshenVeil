using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AshenVeil.Boss;
using AshenVeil.Combat;
using AshenVeil.Enemy;
using AshenVeil.Player;
using AshenVeil.Skills;
using AshenVeil.UI;
using AshenVeil.World;

namespace AshenVeil.Capture
{
    /// <summary>
    /// Persistent capture-only sequence director. It calls production UI entry points and feeds
    /// virtual keyboard/mouse input into the real gameplay controllers. Scene/prefab assets are
    /// never modified and this component is created only by the editor capture menu.
    /// </summary>
    public sealed class ReferenceCaptureDirector : MonoBehaviour
    {
        private const string MainMenuScene = "00_MainMenu";
        private const string CharacterRosterScene = "00_CharacterRoster";
        private const string CharacterCreateScene = "00_CharacterCreate";
        private const string TownScene = "01_Town";
        private const string DungeonScene = "02_Dungeon01_RuinedOutskirts";

        private const string BerserkerClassKey = "class.ashbound_berserker.name";
        private const string DungeonEntranceWaypointId = "dungeon01_entrance";

        private const float SceneLoadTimeout = 25f;
        private const float UiTimeout = 8f;
        private const float MovementTimeout = 12f;

        private static readonly string[] BerserkerUnlockNodes =
        {
            "berserker.ruin_leap",
            "berserker.blood_roar",
            "berserker.execution_spin",
        };

        // BossController is intentionally not changed for capture. These read-only observations
        // let the director recognize the existing coroutine state machine without forcing it.
        private static readonly FieldInfo BossFightingField = typeof(BossController)
            .GetField("fighting", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo BossCastingField = typeof(BossController)
            .GetField("casting", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo BossPatternIndexField = typeof(BossController)
            .GetField("patternIndex", BindingFlags.Instance | BindingFlags.NonPublic);

        private static readonly string[] BossPatternNames =
        {
            "Cleaving Arc",
            "Ashfall Circle",
            "Call the Hollow",
        };

        private ReferenceCaptureStartMode startMode;
        private ReferenceCaptureSection startSection;
        private ReferencePlayerDriver driver;
        private bool configured;
        private bool failed;
        private bool stopped;
        private bool sectionSkipRequested;
        private string failureMessage;
        private bool captureCharacterCreated;

        public ReferenceCaptureSection CurrentSection => AIReferenceCaptureSession.CurrentSection;

        public void Configure(
            ReferenceCaptureStartMode requestedStartMode,
            ReferenceCaptureSection requestedStartSection)
        {
            startMode = requestedStartMode;
            startSection = requestedStartSection;
            configured = true;
        }

        public void RequestAdvance()
        {
            AIReferenceCaptureSession.RequestAdvance();
        }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            driver = gameObject.AddComponent<ReferencePlayerDriver>();
        }

        private void Start()
        {
            if (!configured)
            {
                Configure(AIReferenceCaptureSession.StartMode, AIReferenceCaptureSession.StartSection);
            }
            StartCoroutine(RunCapture());
        }

        private void Update()
        {
            // Physical function keys remain usable even though the capture driver owns
            // Keyboard.current. Editor menu shortcuts cover the same controls.
            foreach (Keyboard keyboard in InputSystem.devices)
            {
                if (keyboard == null || keyboard == driver.VirtualKeyboard)
                {
                    continue;
                }
                if (keyboard.f8Key.wasPressedThisFrame)
                {
                    AIReferenceCaptureSession.RequestAdvance();
                }
                if (keyboard.f9Key.wasPressedThisFrame)
                {
                    AIReferenceCaptureSession.RequestStop();
                }
            }
        }

        private IEnumerator RunCapture()
        {
            yield return null;
            if (!AIReferenceCaptureSession.IsActive)
            {
                Fail("Capture session", "The editor boot request was not active before Play Mode started.");
                Finish();
                yield break;
            }

            Debug.Log($"[AI Reference Capture] Sequence start: mode={startMode}, section={startSection}");

            if (startMode == ReferenceCaptureStartMode.CurrentSection)
            {
                yield return RunSingleSection(startSection);
            }
            else
            {
                ReferenceCaptureSection first = startMode == ReferenceCaptureStartMode.Full
                    ? ReferenceCaptureSection.MainMenu
                    : startSection;
                yield return RunFromSection(first);
            }

            Finish();
        }

        private IEnumerator RunFromSection(ReferenceCaptureSection first)
        {
            if (first <= ReferenceCaptureSection.MainMenu)
            {
                yield return CaptureMainMenu(departAfter: true);
                if (ShouldEnd()) yield break;
            }
            if (first <= ReferenceCaptureSection.CharacterCreation)
            {
                yield return CaptureCharacterCreation(departAfter: true);
                if (ShouldEnd()) yield break;
            }
            if (first <= ReferenceCaptureSection.CharacterSelection)
            {
                yield return CaptureCharacterSelection(departAfter: true);
                if (ShouldEnd()) yield break;
            }
            if (first <= ReferenceCaptureSection.SurvivorCamp)
            {
                yield return CaptureSurvivorCamp();
                if (ShouldEnd()) yield break;
            }
            if (first <= ReferenceCaptureSection.NpcInteraction)
            {
                yield return CaptureNpcInteraction();
                if (ShouldEnd()) yield break;
            }
            if (first <= ReferenceCaptureSection.Waypoint)
            {
                yield return CaptureWaypointAndTravel();
                if (ShouldEnd()) yield break;
            }
            if (first <= ReferenceCaptureSection.DungeonArrival)
            {
                yield return CaptureDungeonArrival();
                if (ShouldEnd()) yield break;
            }
            if (first <= ReferenceCaptureSection.NormalCombat)
            {
                yield return CaptureNormalCombat();
                if (ShouldEnd()) yield break;
            }
            if (first <= ReferenceCaptureSection.PlayerSkills)
            {
                yield return CapturePlayerSkills();
                if (ShouldEnd()) yield break;
            }
            if (first <= ReferenceCaptureSection.BossIntro)
            {
                yield return CaptureBossIntro();
                if (ShouldEnd()) yield break;
            }
            if (first <= ReferenceCaptureSection.BossPatterns)
            {
                yield return CaptureBossPatterns();
                if (ShouldEnd()) yield break;
            }
            if (first <= ReferenceCaptureSection.BossCombat)
            {
                yield return CaptureBossCombat();
            }
        }

        private IEnumerator RunSingleSection(ReferenceCaptureSection section)
        {
            switch (section)
            {
                case ReferenceCaptureSection.MainMenu:
                    yield return CaptureMainMenu(departAfter: false);
                    break;
                case ReferenceCaptureSection.CharacterCreation:
                    yield return CaptureCharacterCreation(departAfter: false);
                    break;
                case ReferenceCaptureSection.CharacterSelection:
                    yield return CaptureCharacterSelection(departAfter: false);
                    break;
                case ReferenceCaptureSection.SurvivorCamp:
                    yield return CaptureSurvivorCamp();
                    break;
                case ReferenceCaptureSection.NpcInteraction:
                    yield return CaptureNpcInteraction();
                    break;
                case ReferenceCaptureSection.Waypoint:
                    yield return CaptureWaypointAndTravel();
                    break;
                case ReferenceCaptureSection.DungeonArrival:
                    yield return CaptureDungeonArrival();
                    break;
                case ReferenceCaptureSection.NormalCombat:
                    yield return CaptureNormalCombat();
                    break;
                case ReferenceCaptureSection.PlayerSkills:
                    yield return CapturePlayerSkills();
                    break;
                case ReferenceCaptureSection.BossIntro:
                    yield return CaptureBossIntro();
                    break;
                case ReferenceCaptureSection.BossPatterns:
                    yield return CaptureBossIntro();
                    if (!ShouldEnd()) yield return CaptureBossPatterns();
                    break;
                case ReferenceCaptureSection.BossCombat:
                    yield return CaptureBossIntro();
                    if (!ShouldEnd()) yield return CaptureBossCombat();
                    break;
            }
        }

        private IEnumerator CaptureMainMenu(bool departAfter)
        {
            yield return WaitForScene(MainMenuScene, SceneLoadTimeout);
            if (ShouldEnd()) yield break;

            BeginSection(ReferenceCaptureSection.MainMenu, "MainMenu");
            yield return WaitSectionSeconds(4.5f);
            if (!departAfter || ShouldEnd()) yield break;

            Button startButton = FindNamedComponent<Button>("StartButton");
            if (startButton == null)
            {
                Fail("StartButton", "00_MainMenu does not contain the production Start button.");
                yield break;
            }
            startButton.onClick.Invoke();
            yield return WaitForScene(CharacterRosterScene, SceneLoadTimeout);
        }

        private IEnumerator CaptureCharacterCreation(bool departAfter)
        {
            BeginSection(ReferenceCaptureSection.CharacterCreation, "Character Creation");

            if (SceneManager.GetActiveScene().name == CharacterRosterScene)
            {
                yield return WaitSectionSeconds(1.25f);
                CharacterRosterUI rosterUi = FindFirst<CharacterRosterUI>();
                if (rosterUi == null)
                {
                    Fail("CharacterRosterUI", "00_CharacterRoster is missing its production roster UI.");
                    yield break;
                }
                rosterUi.RequestCreate();
                yield return WaitForScene(CharacterCreateScene, SceneLoadTimeout);
                if (ShouldEnd()) yield break;
            }
            else
            {
                yield return WaitForScene(CharacterCreateScene, SceneLoadTimeout);
                if (ShouldEnd()) yield break;
            }

            CharacterCreateUI createUi = FindFirst<CharacterCreateUI>();
            TMP_InputField nameInput = FindNamedComponent<TMP_InputField>("NameInput");
            if (createUi == null || nameInput == null)
            {
                Fail("CharacterCreateUI and NameInput", "The character creation scene is not fully wired.");
                yield break;
            }

            yield return WaitSectionSeconds(1.5f);
            if (createUi.OptionCount > 1 && !sectionSkipRequested)
            {
                createUi.CycleClass(+1);
                yield return WaitSectionSeconds(1.25f);
                createUi.CycleClass(-1);
            }

            // Keep cycling toward the actual Berserker key in case catalog order changes.
            for (int i = 0; i < createUi.OptionCount && createUi.SelectedClassKey != BerserkerClassKey; i++)
            {
                createUi.CycleClass(+1);
                yield return null;
            }
            if (createUi.SelectedClassKey != BerserkerClassKey)
            {
                Fail(BerserkerClassKey, "The approved Berserker class is absent from CharacterCreateCatalog.");
                yield break;
            }

            nameInput.text = "Reference Berserker";
            yield return WaitSectionSeconds(1.5f);
            if (!departAfter || ShouldEnd()) yield break;

            createUi.ConfirmCreate();
            captureCharacterCreated = true;
            yield return WaitForScene(CharacterRosterScene, SceneLoadTimeout);
        }

        private IEnumerator CaptureCharacterSelection(bool departAfter)
        {
            yield return WaitForScene(CharacterRosterScene, SceneLoadTimeout);
            if (ShouldEnd()) yield break;

            // Starting directly from the roster uses a fresh temporary root, so create one
            // capture-only Berserker first. Full capture already did this in the prior section.
            if (!captureCharacterCreated)
            {
                CharacterRosterUI emptyRoster = FindFirst<CharacterRosterUI>();
                if (emptyRoster == null)
                {
                    Fail("CharacterRosterUI", "Cannot prepare the capture character.");
                    yield break;
                }
                Debug.Log("[AI Reference Capture] Preparing an isolated Berserker for the roster section.");
                emptyRoster.RequestCreate();
                yield return WaitForScene(CharacterCreateScene, SceneLoadTimeout);
                if (ShouldEnd()) yield break;

                CharacterCreateUI createUi = FindFirst<CharacterCreateUI>();
                TMP_InputField input = FindNamedComponent<TMP_InputField>("NameInput");
                if (createUi == null || input == null)
                {
                    Fail("CharacterCreateUI", "Could not prepare the roster section.");
                    yield break;
                }
                for (int i = 0; i < createUi.OptionCount && createUi.SelectedClassKey != BerserkerClassKey; i++)
                {
                    createUi.CycleClass(+1);
                }
                input.text = "Reference Berserker";
                createUi.ConfirmCreate();
                captureCharacterCreated = true;
                yield return WaitForScene(CharacterRosterScene, SceneLoadTimeout);
                if (ShouldEnd()) yield break;
            }

            BeginSection(ReferenceCaptureSection.CharacterSelection, "Character Selection");
            yield return WaitSectionSeconds(4.5f);
            if (!departAfter || ShouldEnd()) yield break;

            CharacterRosterUI rosterUi = FindFirst<CharacterRosterUI>();
            if (rosterUi == null)
            {
                Fail("CharacterRosterUI", "The production roster UI disappeared before Play confirmation.");
                yield break;
            }
            rosterUi.ConfirmPlay();
            yield return WaitForScene(TownScene, SceneLoadTimeout);
        }

        private IEnumerator CaptureSurvivorCamp()
        {
            yield return WaitForGameplayScene(TownScene);
            if (ShouldEnd()) yield break;

            BeginSection(ReferenceCaptureSection.SurvivorCamp, "Survivor Camp");
            PlayerController player = FindPlayer();
            Vector2 origin = player.transform.position;

            // A compact natural loop shows right/up/left/down and diagonal locomotion while the
            // production CameraFollow tracks the Rigidbody2D-driven player.
            yield return MovePlayerTo(origin + new Vector2(2.4f, 0f), 0.3f, MovementTimeout);
            yield return MovePlayerTo(origin + new Vector2(2.4f, 2f), 0.3f, MovementTimeout);
            yield return MovePlayerTo(origin + new Vector2(0f, 2f), 0.3f, MovementTimeout);
            yield return MovePlayerTo(origin, 0.3f, MovementTimeout);
            yield return MovePlayerTo(origin + new Vector2(-1.5f, 1.5f), 0.35f, MovementTimeout);
            driver.SetMovement(Vector2.zero);
            yield return WaitSectionSeconds(0.75f);
        }

        private IEnumerator CaptureNpcInteraction()
        {
            yield return WaitForGameplayScene(TownScene);
            if (ShouldEnd()) yield break;

            BeginSection(ReferenceCaptureSection.NpcInteraction, "NPC Interaction");
            TownHealer healer = FindFirst<TownHealer>();
            HealerDialogueUI dialogue = FindFirst<HealerDialogueUI>();
            if (healer == null || dialogue == null)
            {
                Fail("TownHealer and HealerDialogueUI", "The real Emberkeeper interaction is not fully present.");
                yield break;
            }

            Vector2 approach = (Vector2)healer.transform.position + Vector2.right * 0.8f;
            yield return MovePlayerTo(approach, 0.25f, MovementTimeout);
            if (sectionSkipRequested || ShouldEnd()) yield break;

            yield return WaitSectionSeconds(0.4f);
            driver.Tap(Key.E);
            yield return WaitUntil(
                () => dialogue.IsOpen,
                UiTimeout,
                "HealerDialogueUI.IsOpen",
                honorAdvance: false);
            if (ShouldEnd()) yield break;
            yield return WaitSectionSeconds(2.25f);
            if (dialogue.IsOpen && sectionSkipRequested)
            {
                dialogue.Close();
            }
            else if (dialogue.IsOpen)
            {
                driver.Tap(Key.E);
                yield return WaitUntil(
                    () => !dialogue.IsOpen,
                    UiTimeout,
                    "HealerDialogueUI closed",
                    honorAdvance: false);
            }
        }

        private IEnumerator CaptureWaypointAndTravel()
        {
            yield return WaitForGameplayScene(TownScene);
            if (ShouldEnd()) yield break;

            BeginSection(ReferenceCaptureSection.Waypoint, "Waypoint");
            WaypointInteractable townWaypoint = WaypointInteractable.FindActive("town");
            WaypointSelectUI waypointUi = FindFirst<WaypointSelectUI>();
            if (townWaypoint == null || waypointUi == null)
            {
                Fail("Town waypoint and WaypointSelectUI", "The production waypoint system is not fully wired.");
                yield break;
            }

            yield return MovePlayerTo(townWaypoint.transform.position, 0.3f, MovementTimeout);
            if (ShouldEnd()) yield break;

            // A new run intentionally has only Town unlocked. The capture's isolated progress
            // discovers the real dungeon entrance so the real list/travel pipeline can be shown.
            WaypointProgress.Discover(DungeonEntranceWaypointId);
            if (sectionSkipRequested)
            {
                WaypointInteractable.TeleportPlayerTo(FindPlayer().gameObject, townWaypoint.transform.position);
                Physics2D.SyncTransforms();
                yield return null;
            }
            yield return WaitSectionSeconds(0.4f);
            driver.Tap(Key.E);
            yield return WaitUntil(
                () => waypointUi.IsOpen,
                UiTimeout,
                "WaypointSelectUI.IsOpen",
                honorAdvance: false);
            if (ShouldEnd()) yield break;
            yield return WaitSectionSeconds(2.2f);

            // E submits the production UI's first interactable row: dungeon01_entrance.
            driver.Tap(Key.E);
            yield return WaitForScene(LoadingTransition.LoadingSceneName, UiTimeout);
            if (ShouldEnd()) yield break;
            Debug.Log("[AI Reference Capture] Loading / travel transition visible.");
            yield return WaitForScene(DungeonScene, SceneLoadTimeout);
        }

        private IEnumerator CaptureDungeonArrival()
        {
            yield return WaitForGameplayScene(DungeonScene);
            if (ShouldEnd()) yield break;

            BeginSection(ReferenceCaptureSection.DungeonArrival, "Dungeon Arrival");
            PlayerController player = FindPlayer();
            Vector2 arrival = player.transform.position;
            yield return WaitSectionSeconds(3.25f);
            if (!sectionSkipRequested)
            {
                // Walk naturally out of the actual waypoint ArrivalPoint.
                yield return MovePlayerTo(arrival + Vector2.down * 1.8f, 0.25f, MovementTimeout);
            }
            driver.SetMovement(Vector2.zero);
            yield return WaitSectionSeconds(0.5f);
        }

        private IEnumerator CaptureNormalCombat()
        {
            yield return WaitForGameplayScene(DungeonScene);
            if (ShouldEnd()) yield break;

            BeginSection(ReferenceCaptureSection.NormalCombat, "Normal Monster Combat");
            EnemySpawner spawner = FindClosestSpawner(FindPlayer().transform.position);
            if (spawner == null)
            {
                Fail("EnemySpawner", "The dungeon has no production enemy spawner.");
                yield break;
            }

            // The 22-room dungeon is too large for a 60-120 second reference. Use the existing
            // loading overlay and waypoint teleport helper only for between-section staging.
            yield return StagePlayerAt((Vector2)spawner.transform.position + Vector2.up * 5f);
            if (ShouldEnd()) yield break;
            yield return CombatLoop(18f, bossOnly: false);
        }

        private IEnumerator CapturePlayerSkills()
        {
            yield return WaitForGameplayScene(DungeonScene);
            if (ShouldEnd()) yield break;

            BeginSection(ReferenceCaptureSection.PlayerSkills, "Player Skills");
            PlayerController player = FindPlayer();
            PlayerSkillTree tree = player.GetComponent<PlayerSkillTree>();
            SkillCaster caster = player.GetComponent<SkillCaster>();
            if (tree == null || caster == null)
            {
                Fail("PlayerSkillTree and SkillCaster", "The Player prefab is missing its production skill components.");
                yield break;
            }

            tree.LoadPurchased(BerserkerUnlockNodes);
            for (int slot = 1; slot <= 3; slot++)
            {
                if (caster.GetSkillForSlot(slot) == null || !tree.IsUnlocked(caster.GetSkillForSlot(slot)))
                {
                    Fail($"Berserker skill slot {slot}", "The actual skill is missing or remained locked in the isolated capture state.");
                    yield break;
                }
            }

            Key[] keys = { Key.Q, Key.E, Key.R };
            string[] names = { "Ruin Leap", "Blood Roar", "Execution Spin" };
            for (int i = 0; i < keys.Length; i++)
            {
                if (sectionSkipRequested) yield break;
                EnemyController enemy = FindNearestLiveEnemy(player.transform.position);
                if (enemy != null)
                {
                    driver.AimAt(enemy.transform.position);
                }
                yield return null; // PlayerAim receives the target before the key press.
                driver.Tap(keys[i]);
                Debug.Log($"[AI Reference Capture] Player Skill: {names[i]}");
                yield return WaitUntil(() => caster.IsBusy, 2f, $"{names[i]} cast start", failOnTimeout: false);
                yield return WaitUntil(() => !caster.IsBusy, 6f, $"{names[i]} animation complete");
                if (sectionSkipRequested || ShouldEnd()) yield break;
                yield return WaitSectionSeconds(0.8f);
                if (sectionSkipRequested || ShouldEnd()) yield break;
            }
        }

        private IEnumerator CaptureBossIntro()
        {
            yield return WaitForGameplayScene(DungeonScene);
            if (ShouldEnd()) yield break;

            BossController boss = FindFirst<BossController>();
            if (boss == null)
            {
                Fail("BossController", "Boss_Veilwarden is absent from the dungeon scene.");
                yield break;
            }

            BeginSection(ReferenceCaptureSection.BossIntro, "Boss Encounter");
            yield return StagePlayerAt((Vector2)boss.transform.position + Vector2.left * 10.5f);
            if (ShouldEnd()) yield break;

            PlayerController player = FindPlayer();
            driver.AimAt(boss.transform.position);
            Vector2 approach = (Vector2)boss.transform.position + Vector2.left * 7f;
            yield return MovePlayerTo(approach, 0.35f, MovementTimeout);
            if (sectionSkipRequested)
            {
                WaypointInteractable.TeleportPlayerTo(player.gameObject, approach);
                Physics2D.SyncTransforms();
                yield return null;
            }
            driver.SetMovement(Vector2.zero);
            yield return WaitUntil(
                () => ReadBossBool(boss, BossFightingField),
                UiTimeout,
                "Boss fight / Boss HP UI",
                honorAdvance: false);
            if (ShouldEnd()) yield break;
            yield return WaitSectionSeconds(4.25f);
        }

        private IEnumerator CaptureBossPatterns()
        {
            BossController boss = FindFirst<BossController>();
            PlayerController player = FindPlayer();
            if (boss == null || player == null)
            {
                Fail("Boss and Player", "Boss pattern capture cannot start without both live actors.");
                yield break;
            }

            BeginSection(ReferenceCaptureSection.BossPatterns, "Boss Pattern Reference");
            int[] counts = new int[BossPatternNames.Length];
            bool previousCasting = ReadBossBool(boss, BossCastingField);
            float started = Time.realtimeSinceStartup;
            float dodgeUntil = 0f;
            int activePattern = -1;

            while (Time.realtimeSinceStartup - started < 42f && !AllAtLeast(counts, 2))
            {
                if (CheckStopOrAdvance()) break;
                if (boss == null || !boss.gameObject.activeInHierarchy)
                {
                    Fail("Live Boss_Veilwarden", "The boss was defeated before every pattern could be observed twice.");
                    yield break;
                }
                Health playerHealth = player.GetComponent<Health>();
                if (playerHealth == null || playerHealth.IsDead)
                {
                    Fail("Live player", "The automated player died during boss pattern capture.");
                    yield break;
                }

                bool casting = ReadBossBool(boss, BossCastingField);
                if (casting && !previousCasting)
                {
                    int nextIndex = ReadBossPatternIndex(boss);
                    activePattern = (nextIndex + BossPatternNames.Length - 1) % BossPatternNames.Length;
                    counts[activePattern]++;
                    dodgeUntil = Time.realtimeSinceStartup + 1.35f;
                    Debug.Log($"[AI Reference Capture] Boss Pattern: {BossPatternNames[activePattern]} ({counts[activePattern]}/2)");
                }
                previousCasting = casting;

                Vector2 fromBoss = (Vector2)player.transform.position - (Vector2)boss.transform.position;
                if (fromBoss.sqrMagnitude < 0.01f) fromBoss = Vector2.left;
                Vector2 move;
                if (Time.realtimeSinceStartup < dodgeUntil && activePattern == 0)
                {
                    move = new Vector2(-fromBoss.y, fromBoss.x).normalized;
                }
                else if (Time.realtimeSinceStartup < dodgeUntil && activePattern == 1)
                {
                    move = fromBoss.normalized;
                }
                else
                {
                    float side = Mathf.FloorToInt((Time.realtimeSinceStartup - started) / 2f) % 2 == 0 ? 1f : -1f;
                    move = new Vector2(-fromBoss.y, fromBoss.x).normalized * side;
                }
                driver.SetMovement(move);
                driver.AimAt(boss.transform.position);
                TryDrinkPotion(playerHealth);
                yield return null;
            }

            driver.SetMovement(Vector2.zero);
            if (!sectionSkipRequested && !AllAtLeast(counts, 2))
            {
                Debug.LogWarning($"[AI Reference Capture] Boss pattern timeout. " +
                    $"Cleaving Arc={counts[0]}, Ashfall Circle={counts[1]}, Call the Hollow={counts[2]}.");
            }
        }

        private IEnumerator CaptureBossCombat()
        {
            yield return WaitForGameplayScene(DungeonScene);
            if (ShouldEnd()) yield break;

            BossController boss = FindFirst<BossController>();
            if (boss == null)
            {
                Fail("BossController", "Boss combat section has no active Boss_Veilwarden.");
                yield break;
            }
            if (!ReadBossBool(boss, BossFightingField))
            {
                yield return CaptureBossIntro();
                if (ShouldEnd()) yield break;
                boss = FindFirst<BossController>();
            }

            BeginSection(ReferenceCaptureSection.BossCombat, "Full Boss Combat");
            yield return CombatLoop(20f, bossOnly: true);
        }

        private IEnumerator CombatLoop(float duration, bool bossOnly)
        {
            PlayerController player = FindPlayer();
            if (player == null)
            {
                Fail("PlayerController", "Combat cannot run without the production player.");
                yield break;
            }

            PlayerAttack attack = player.GetComponent<PlayerAttack>();
            SkillCaster caster = player.GetComponent<SkillCaster>();
            PlayerSkillTree tree = player.GetComponent<PlayerSkillTree>();
            Health playerHealth = player.GetComponent<Health>();
            if (attack == null || caster == null || playerHealth == null)
            {
                Fail("Player combat components", "PlayerAttack, SkillCaster, or Health is missing.");
                yield break;
            }

            if (bossOnly && tree != null)
            {
                tree.LoadPurchased(BerserkerUnlockNodes);
            }

            BossController bossTarget = bossOnly ? FindFirst<BossController>() : null;
            EnemyController[] enemyPool = bossOnly
                ? null
                : UnityEngine.Object.FindObjectsByType<EnemyController>(
                    FindObjectsInactive.Exclude, FindObjectsSortMode.None);

            float started = Time.realtimeSinceStartup;
            float nextAttack = started;
            float nextSkill = started + 2f;
            int skillCursor = 0;
            while (Time.realtimeSinceStartup - started < duration)
            {
                if (CheckStopOrAdvance()) break;
                if (playerHealth.IsDead)
                {
                    Fail("Live player", "The automated player died during combat.");
                    yield break;
                }

                Transform target = null;
                if (bossOnly)
                {
                    if (bossTarget == null || !bossTarget.gameObject.activeInHierarchy)
                    {
                        Debug.Log("[AI Reference Capture] Boss was defeated; ending the combat section early.");
                        break;
                    }
                    target = bossTarget.transform;
                }
                else
                {
                    EnemyController enemy = FindNearestLiveEnemy(player.transform.position, enemyPool);
                    target = enemy != null ? enemy.transform : null;
                }

                if (target == null)
                {
                    driver.SetMovement(Vector2.zero);
                    yield return null;
                    continue;
                }

                Vector2 toTarget = (Vector2)target.position - (Vector2)player.transform.position;
                float distance = toTarget.magnitude;
                driver.AimAt(target.position);

                if (!attack.IsAttacking && !caster.IsBusy && Time.realtimeSinceStartup >= nextAttack && distance <= 2.1f)
                {
                    driver.ClickAt(target.position);
                    nextAttack = Time.realtimeSinceStartup + 1.65f;
                }

                if (bossOnly && tree != null && Time.realtimeSinceStartup >= nextSkill
                    && !attack.IsAttacking && !caster.IsBusy)
                {
                    int slot = 1 + (skillCursor % 3);
                    SkillData skill = caster.GetSkillForSlot(slot);
                    if (skill != null && tree.IsUnlocked(skill) && caster.GetCooldownRemaining(skill) <= 0f)
                    {
                        driver.Tap(slot == 1 ? Key.Q : slot == 2 ? Key.E : Key.R);
                        Debug.Log($"[AI Reference Capture] Boss counterattack skill: {skill.name}");
                        skillCursor++;
                    }
                    nextSkill = Time.realtimeSinceStartup + 3.25f;
                }

                Vector2 move;
                if (distance > 1.65f)
                {
                    move = toTarget.normalized;
                }
                else
                {
                    float side = Mathf.FloorToInt((Time.realtimeSinceStartup - started) / 1.6f) % 2 == 0 ? 1f : -1f;
                    move = new Vector2(-toTarget.y, toTarget.x).normalized * side;
                }
                driver.SetMovement(move);
                TryDrinkPotion(playerHealth);
                yield return null;
            }
            driver.SetMovement(Vector2.zero);
        }

        private IEnumerator WaitForGameplayScene(string sceneName)
        {
            yield return WaitForScene(sceneName, SceneLoadTimeout);
            if (ShouldEnd()) yield break;

            float started = Time.realtimeSinceStartup;
            while (FindPlayer() == null && Time.realtimeSinceStartup - started < UiTimeout)
            {
                if (CheckStop()) yield break;
                yield return null;
            }
            if (FindPlayer() == null)
            {
                Fail("PlayerController", $"Scene '{sceneName}' loaded without a production player.");
                yield break;
            }

            // Direct-current-scene capture has no active character, so use the production
            // Berserker button. The resulting save still targets the isolated capture root.
            if (Time.timeScale == 0f)
            {
                Button berserkerButton = FindNamedComponent<Button>("BerserkerButton");
                if (berserkerButton != null && berserkerButton.gameObject.activeInHierarchy)
                {
                    berserkerButton.onClick.Invoke();
                }
            }

            yield return WaitUntil(
                () => Time.timeScale > 0f,
                UiTimeout,
                "ClassSelectUI closed and gameplay unpaused",
                honorAdvance: false);
        }

        private IEnumerator StagePlayerAt(Vector2 destination)
        {
            PlayerController player = FindPlayer();
            if (player == null)
            {
                Fail("PlayerController", "Cannot stage a capture section without the player.");
                yield break;
            }

            driver.ReleaseAll();
            LoadingScreenView overlay = FindFirst<LoadingScreenView>();
            if (overlay != null)
            {
                overlay.Show();
                overlay.SetProgress(0f);
                float started = Time.realtimeSinceStartup;
                const float duration = 0.65f;
                while (Time.realtimeSinceStartup - started < duration)
                {
                    overlay.SetProgress((Time.realtimeSinceStartup - started) / duration);
                    yield return null;
                }
                overlay.SetProgress(1f);
            }

            WaypointInteractable.TeleportPlayerTo(player.gameObject, destination);
            Physics2D.SyncTransforms();
            yield return null;
            if (overlay != null)
            {
                overlay.Hide();
            }
            Debug.Log($"[AI Reference Capture] Section staging complete at {destination} using the production loading overlay/teleport helper.");
        }

        private IEnumerator MovePlayerTo(Vector2 destination, float tolerance, float timeout)
        {
            PlayerController player = FindPlayer();
            if (player == null)
            {
                Fail("PlayerController", "Movement target was requested before the player existed.");
                yield break;
            }

            float started = Time.realtimeSinceStartup;
            while (Vector2.Distance(player.transform.position, destination) > tolerance)
            {
                if (CheckStop())
                {
                    driver.SetMovement(Vector2.zero);
                    yield break;
                }
                if (sectionSkipRequested)
                {
                    driver.SetMovement(Vector2.zero);
                    yield break;
                }
                if (CheckAdvance())
                {
                    driver.SetMovement(Vector2.zero);
                    yield break;
                }
                if (Time.realtimeSinceStartup - started >= timeout)
                {
                    driver.SetMovement(Vector2.zero);
                    Fail($"Player near {destination}", "Movement timed out; a Collider2D or scene layout change may be blocking the route.");
                    yield break;
                }

                Vector2 delta = destination - (Vector2)player.transform.position;
                Vector2 input = new Vector2(
                    Mathf.Abs(delta.x) > tolerance ? Mathf.Sign(delta.x) : 0f,
                    Mathf.Abs(delta.y) > tolerance ? Mathf.Sign(delta.y) : 0f);
                driver.SetMovement(input);
                driver.AimAt(destination);
                yield return null;
            }
            driver.SetMovement(Vector2.zero);
        }

        private IEnumerator WaitForScene(string expectedScene, float timeout)
        {
            float started = Time.realtimeSinceStartup;
            while (SceneManager.GetActiveScene().name != expectedScene)
            {
                if (CheckStop()) yield break;
                if (Time.realtimeSinceStartup - started >= timeout)
                {
                    Fail($"Scene '{expectedScene}'", $"Current scene remained '{SceneManager.GetActiveScene().name}'. Check Build Settings and the production transition UI.");
                    yield break;
                }
                yield return null;
            }
            // Let all Start methods wire buttons, save systems and scene-local singletons.
            yield return null;
        }

        private IEnumerator WaitUntil(
            Func<bool> predicate,
            float timeout,
            string expected,
            bool failOnTimeout = true,
            bool honorAdvance = true)
        {
            float started = Time.realtimeSinceStartup;
            while (!predicate())
            {
                if (CheckStop() || (honorAdvance && CheckAdvance())) yield break;
                if (Time.realtimeSinceStartup - started >= timeout)
                {
                    if (failOnTimeout)
                    {
                        Fail(expected, "The expected runtime state did not become ready before its timeout.");
                    }
                    yield break;
                }
                yield return null;
            }
        }

        private IEnumerator WaitSectionSeconds(float seconds)
        {
            float started = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - started < seconds)
            {
                if (CheckStop()) yield break;
                if (sectionSkipRequested) yield break;
                if (CheckAdvance()) yield break;
                yield return null;
            }
        }

        private void BeginSection(ReferenceCaptureSection section, string displayName)
        {
            sectionSkipRequested = false;
            AIReferenceCaptureSession.SetCurrentSection(section);
            Debug.Log($"[AI Reference Capture] Starting {displayName}");
        }

        private bool CheckStop()
        {
            if (!AIReferenceCaptureSession.StopRequested)
            {
                return false;
            }
            stopped = true;
            driver.ReleaseAll();
            return true;
        }

        private bool CheckStopOrAdvance()
        {
            if (CheckStop())
            {
                return true;
            }
            return CheckAdvance();
        }

        private bool CheckAdvance()
        {
            if (AIReferenceCaptureSession.ConsumeAdvanceRequest())
            {
                sectionSkipRequested = true;
                driver.ReleaseAll();
                Debug.Log($"[AI Reference Capture] Advancing past {CurrentSection} by request.");
                return true;
            }
            return false;
        }

        private bool ShouldEnd()
        {
            return failed || stopped;
        }

        private void Fail(string expectedState, string possibleCause)
        {
            if (failed || stopped)
            {
                return;
            }
            failed = true;
            failureMessage = $"Current Section: {CurrentSection}\nExpected State: {expectedState}\nPossible Cause: {possibleCause}";
            driver.ReleaseAll();
            Debug.LogError($"[AI Reference Capture] ERROR\n{failureMessage}");
        }

        private void Finish()
        {
            driver.ReleaseAll();
            if (stopped)
            {
                Debug.Log("[AI Reference Capture] Capture stopped by user.");
                AIReferenceCaptureSession.Complete(false, "Capture stopped by user.");
            }
            else if (failed)
            {
                AIReferenceCaptureSession.Complete(false, failureMessage);
            }
            else
            {
                Debug.Log("[AI Reference Capture] Capture Complete");
                AIReferenceCaptureSession.Complete(true, "Capture Complete");
            }
        }

        private void TryDrinkPotion(Health health)
        {
            if (health != null && health.MaxHealth > 0f && health.CurrentHealth / health.MaxHealth < 0.45f)
            {
                driver.Tap(Key.Digit1);
            }
        }

        private static bool AllAtLeast(int[] values, int minimum)
        {
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] < minimum) return false;
            }
            return true;
        }

        private static bool ReadBossBool(BossController boss, FieldInfo field)
        {
            return boss != null && field != null && field.GetValue(boss) is bool value && value;
        }

        private static int ReadBossPatternIndex(BossController boss)
        {
            return boss != null && BossPatternIndexField != null && BossPatternIndexField.GetValue(boss) is int value
                ? value
                : 0;
        }

        private static PlayerController FindPlayer()
        {
            GameObject playerGo = GameObject.FindGameObjectWithTag("Player");
            return playerGo != null ? playerGo.GetComponent<PlayerController>() : null;
        }

        private static T FindFirst<T>() where T : UnityEngine.Object
        {
            return UnityEngine.Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);
        }

        private static T FindNamedComponent<T>(string objectName) where T : Component
        {
            GameObject go = GameObject.Find(objectName);
            return go != null ? go.GetComponent<T>() : null;
        }

        private static EnemySpawner FindClosestSpawner(Vector3 origin)
        {
            EnemySpawner[] spawners = UnityEngine.Object.FindObjectsByType<EnemySpawner>(
                FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            EnemySpawner closest = null;
            float best = float.MaxValue;
            for (int i = 0; i < spawners.Length; i++)
            {
                float distance = (spawners[i].transform.position - origin).sqrMagnitude;
                if (distance < best)
                {
                    best = distance;
                    closest = spawners[i];
                }
            }
            return closest;
        }

        private static EnemyController FindNearestLiveEnemy(Vector3 origin)
        {
            EnemyController[] enemies = UnityEngine.Object.FindObjectsByType<EnemyController>(
                FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            return FindNearestLiveEnemy(origin, enemies);
        }

        private static EnemyController FindNearestLiveEnemy(Vector3 origin, EnemyController[] enemies)
        {
            EnemyController closest = null;
            float best = float.MaxValue;
            for (int i = 0; i < enemies.Length; i++)
            {
                Health health = enemies[i].GetComponent<Health>();
                if (health == null || health.IsDead)
                {
                    continue;
                }
                float distance = (enemies[i].transform.position - origin).sqrMagnitude;
                if (distance < best)
                {
                    best = distance;
                    closest = enemies[i];
                }
            }
            return closest;
        }
    }
}
