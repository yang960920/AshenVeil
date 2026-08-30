using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;
using AshenVeil.Save;
using AshenVeil.UI;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Automated Play-Mode smoke test of the character flow (owner request 2026-07-29,
    /// slice 3): Main Menu -> 99_Loading -> 00_CharacterRoster -> Create ->
    /// 00_CharacterCreate (video loop x3+, class carousel + select flourish, name
    /// validation) -> create -> auto-selected roster slot (no activation) -> Play ->
    /// 99_Loading -> 01_Town auto-restore. Menu: AshenVeil > QA > Run Character Flow Smoke
    /// Test, starting from an OPEN 00_MainMenu scene. Results land in the Console as
    /// "[QA] ..." lines with a final PASS/FAIL summary; the character the run creates is
    /// deleted again right after Play Mode exits, so the owner's roster ends unchanged.
    /// State survives the enter-play domain reload through SessionState; a watchdog stops
    /// a stuck run. Editor-only tooling - nothing here ships in a build.
    /// </summary>
    [InitializeOnLoad]
    public static class CharacterFlowQaDriver
    {
        private const string RunningKey = "AshenVeil.QA.CharFlow.Running";
        private const string CleanupIdKey = "AshenVeil.QA.CharFlow.CleanupId";
        private const string RegistryPath = "Assets/_Project/ScriptableObjects/SaveRegistry.asset";
        private const string QaCharacterName = "QA_Smoke";
        private const float WatchdogSeconds = 240f;
        private const float VideoWatchSeconds = 60f;
        private const int ExitStep = 99;

        private static int step;
        private static float stepStartedAt;
        private static float runStartedAt;
        private static bool sawLoadingScene;
        private static int videoHandoffs;
        private static bool lastImageBVisible;
        private static float videoWatchStartedAt;
        private static int passCount;
        private static int failCount;
        private static string createdId;
        private static float flourishDeadline;
        private static bool sawFlourishState;

        static CharacterFlowQaDriver()
        {
            // The armed flag survives the enter-play domain reload in SessionState; the run
            // itself starts from the EnteredPlayMode event, which fires after that reload.
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            if (!Application.isPlaying)
            {
                TryCleanupAfterRun();
            }
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(RunningKey, false))
            {
                ResetRunState();
                EditorApplication.update -= Tick;
                EditorApplication.update += Tick;
            }
            else if (change == PlayModeStateChange.EnteredEditMode)
            {
                // A run that never called Finish (crash/abort) must not leave the flag armed.
                SessionState.SetBool(RunningKey, false);
                EditorApplication.update -= Tick;
                TryCleanupAfterRun();
            }
        }

        [MenuItem("AshenVeil/QA/Run Character Flow Smoke Test")]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("[QA] Already in Play Mode; stop it first.");
                return;
            }
            if (SceneManager.GetActiveScene().name != "00_MainMenu")
            {
                Debug.LogError("[QA] Open 00_MainMenu before running the character flow smoke test.");
                return;
            }
            SessionState.SetBool(RunningKey, true);
            SessionState.SetString(CleanupIdKey, "");
            Debug.Log("[QA] Character flow smoke test: entering Play Mode...");
            EditorApplication.isPlaying = true;
        }

        private static void ResetRunState()
        {
            step = 0;
            runStartedAt = Time.realtimeSinceStartup;
            stepStartedAt = runStartedAt;
            sawLoadingScene = false;
            videoHandoffs = 0;
            lastImageBVisible = false;
            passCount = 0;
            failCount = 0;
            createdId = null;
            sawFlourishState = false;
        }

        private static void Tick()
        {
            if (!Application.isPlaying)
            {
                EditorApplication.update -= Tick;
                return;
            }

            float now = Time.realtimeSinceStartup;
            if (step != ExitStep && now - runStartedAt > WatchdogSeconds)
            {
                Fail($"watchdog: run exceeded {WatchdogSeconds}s at step {step}");
                Finish();
                return;
            }

            string scene = SceneManager.GetActiveScene().name;
            if (scene == "99_Loading")
            {
                sawLoadingScene = true;
            }

            // Steps 4-7 live entirely on the creation screen. If the scene changed underneath
            // them, the OWNER interacted manually mid-run (e.g. typed a name and pressed Create
            // during the 60s video watch - observed 2026-07-29). That is not a product failure:
            // end the run without a verdict instead of misreporting missing objects.
            if (step >= 4 && step <= 7 && scene != "00_CharacterCreate")
            {
                Debug.LogWarning("[QA] INTERRUPTED: manual input changed the scene during the create-screen checks; " +
                    "ending the run without a verdict on the remaining checkpoints. Re-run without touching mouse/keyboard.");
                Finish();
                return;
            }

            switch (step)
            {
                case 0: // main menu up -> press Start
                    var menu = Object.FindFirstObjectByType<MainMenuUI>();
                    if (menu == null)
                    {
                        TimeoutFail(10f, "MainMenuUI not found in 00_MainMenu");
                        return;
                    }
                    var startButton = GetField<Button>(menu, "startButton");
                    if (startButton == null)
                    {
                        Fail("MainMenuUI.startButton is not wired");
                        Finish();
                        return;
                    }
                    FieldInfo startSceneField = typeof(MainMenuUI).GetField("startSceneName", BindingFlags.Instance | BindingFlags.NonPublic);
                    string startScene = startSceneField?.GetValue(menu) as string;
                    sawLoadingScene = false;
                    startButton.onClick.Invoke();
                    Pass($"Start Game pressed on the main menu (destination '{startScene}')");
                    NextStep();
                    break;

                case 1: // arrive at the roster through 99_Loading
                    if (scene == "00_CharacterRoster")
                    {
                        Pass($"Main Menu -> {(sawLoadingScene ? "99_Loading -> " : "(loading hop not observed) ")}00_CharacterRoster");
                        NextStep();
                    }
                    else
                    {
                        // Periodic probe while waiting: which scenes exist and is time advancing?
                        if (Mathf.FloorToInt(now - stepStartedAt) % 10 == 0 && Mathf.FloorToInt(now - stepStartedAt) > 0
                            && Mathf.FloorToInt((now - Time.unscaledDeltaTime) - stepStartedAt) % 10 != 0)
                        {
                            var names = new List<string>();
                            for (int s = 0; s < SceneManager.sceneCount; s++)
                            {
                                Scene sc = SceneManager.GetSceneAt(s);
                                names.Add($"{sc.name}(loaded={sc.isLoaded})");
                            }
                            Debug.Log($"[QA] probe t={now - stepStartedAt:0}s scenes=[{string.Join(", ", names)}] " +
                                $"udt={Time.unscaledDeltaTime:0.000} ts={Time.timeScale:0.00} " +
                                $"frame={Time.frameCount} paused={EditorApplication.isPaused}");
                            if (EditorApplication.isPaused)
                            {
                                EditorApplication.isPaused = false;
                                Debug.Log("[QA] editor was PAUSED during the transition - unpaused it.");
                            }
                        }
                        TimeoutFail(60f, $"never arrived at 00_CharacterRoster (stuck in '{scene}', " +
                            $"transitioning={AshenVeil.World.LoadingTransition.IsTransitioning}, " +
                            $"pending='{AshenVeil.World.LoadingTransition.PendingTargetScene}')");
                    }
                    break;

                case 2: // press Create on the roster
                    var roster = Object.FindFirstObjectByType<CharacterRosterUI>();
                    if (roster == null)
                    {
                        TimeoutFail(10f, "CharacterRosterUI not found");
                        return;
                    }
                    var createButton = GetField<Button>(roster, "createButton");
                    if (createButton != null && !createButton.interactable)
                    {
                        Fail("roster is full - free a slot and re-run the smoke test");
                        Finish();
                        return;
                    }
                    sawLoadingScene = false;
                    roster.RequestCreate();
                    Pass("Create pressed on the roster");
                    NextStep();
                    break;

                case 3: // arrive at the creation screen
                    if (scene == "00_CharacterCreate")
                    {
                        Pass($"Roster -> {(sawLoadingScene ? "99_Loading -> " : "(loading hop not observed) ")}00_CharacterCreate");
                        videoWatchStartedAt = now;
                        videoHandoffs = 0;
                        lastImageBVisible = false;
                        NextStep();
                    }
                    else
                    {
                        TimeoutFail(30f, "never arrived at 00_CharacterCreate");
                    }
                    break;

                case 4: // watch the background video loop (crossfade handoffs)
                    var looper = Object.FindFirstObjectByType<MainMenuVideoCrossLooper>();
                    if (looper == null)
                    {
                        // Scene-activation race: objects may integrate a tick after the scene
                        // name flips. Keep polling briefly instead of failing instantly.
                        TimeoutFail(10f, "MainMenuVideoCrossLooper not found in the create scene");
                        return;
                    }
                    var imageB = GetField<RawImage>(looper, "imageB");
                    var playerA = GetField<VideoPlayer>(looper, "playerA");
                    var playerB = GetField<VideoPlayer>(looper, "playerB");
                    bool anyPlaying = (playerA != null && playerA.isPlaying) || (playerB != null && playerB.isPlaying);
                    if (imageB != null)
                    {
                        bool visible = imageB.color.a > 0.5f;
                        if (visible != lastImageBVisible)
                        {
                            videoHandoffs++;
                            lastImageBVisible = visible;
                        }
                    }
                    if (now - videoWatchStartedAt >= VideoWatchSeconds)
                    {
                        // 15.04s clip: 60s of playback = 3+ full plays = 3+ crossfade handoffs.
                        if (videoHandoffs >= 3 && anyPlaying)
                        {
                            Pass($"background video looped continuously ({videoHandoffs} crossfade handoffs in {VideoWatchSeconds:0}s, still playing)");
                        }
                        else
                        {
                            Fail($"video loop suspect: handoffs={videoHandoffs}, playing={anyPlaying}");
                        }
                        NextStep();
                    }
                    break;

                case 5: // Berserker-only carousel remains stable + select flourish
                    var create = Object.FindFirstObjectByType<CharacterCreateUI>();
                    if (create == null)
                    {
                        Fail("CharacterCreateUI not found");
                        Finish();
                        return;
                    }
                    bool ok = create.SelectedIndex == 0;
                    create.CycleClass(+1);
                    ok &= create.SelectedIndex == 0; // one-entry forward wrap
                    var placeholder = GetField<TMP_Text>(create, "previewUnavailableText");
                    bool placeholderHidden = placeholder == null || !placeholder.gameObject.activeSelf;
                    create.CycleClass(+1);
                    ok &= create.SelectedIndex == 0;
                    create.CycleClass(-1);
                    ok &= create.SelectedIndex == 0; // one-entry backward wrap
                    // Rapid presses stay on the Berserker; the flourish must fire cleanly.
                    create.CycleClass(-1);
                    create.CycleClass(+1);
                    create.CycleClass(-1);
                    ok &= create.SelectedIndex == 0;
                    if (ok)
                    {
                        Pass("Berserker-only carousel stays on index 0 in both directions");
                    }
                    else
                    {
                        Fail("carousel index sequence wrong");
                    }
                    if (placeholderHidden)
                    {
                        Pass("Berserker preview is active; no unavailable-class placeholder is exposed");
                    }
                    else
                    {
                        Fail("preview-unavailable placeholder is visible in Berserker-only demo");
                    }
                    sawFlourishState = false;
                    flourishDeadline = now + 5f;
                    NextStep();
                    break;

                case 6: // berserker select flourish plays once, then returns to Idle
                    var previewInstance = GameObject.Find("Preview_class.ashbound_berserker.name");
                    var animator = previewInstance != null ? previewInstance.GetComponent<Animator>() : null;
                    if (animator == null)
                    {
                        Fail("berserker preview instance/animator not found");
                        NextStep();
                        return;
                    }
                    AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
                    if (state.IsName("BuffSkill"))
                    {
                        sawFlourishState = true;
                    }
                    if (sawFlourishState && state.IsName("Idle"))
                    {
                        Pass("select flourish (BuffSkill) played once and returned to Idle");
                        NextStep();
                    }
                    else if (now > flourishDeadline)
                    {
                        if (state.IsName("Idle"))
                        {
                            Fail("flourish state was never observed (idle-only) - verify the BuffSkill trigger wiring");
                        }
                        else
                        {
                            Fail($"preview stuck outside Idle after the flourish window (hash {state.shortNameHash})");
                        }
                        NextStep();
                    }
                    break;

                case 7: // empty-name create is rejected with a localized error
                    var createUi = Object.FindFirstObjectByType<CharacterCreateUI>();
                    var nameInput = GetField<TMP_InputField>(createUi, "nameInput");
                    var status = GetField<TMP_Text>(createUi, "statusText");
                    if (createUi == null || nameInput == null || status == null)
                    {
                        Fail("create-screen widgets missing for the name validation check");
                        Finish();
                        return;
                    }
                    nameInput.text = "";
                    createUi.ConfirmCreate();
                    if (SceneManager.GetActiveScene().name == "00_CharacterCreate"
                        && !string.IsNullOrEmpty(status.text) && createUi.CreatedCharacterId == null)
                    {
                        Pass($"empty name rejected with localized error (\"{status.text}\")");
                    }
                    else
                    {
                        Fail("empty-name create was not rejected cleanly");
                    }
                    // Now the real create.
                    nameInput.text = QaCharacterName;
                    sawLoadingScene = false;
                    createUi.ConfirmCreate();
                    createdId = createUi.CreatedCharacterId;
                    SessionState.SetString(CleanupIdKey, createdId ?? "");
                    if (createdId != null)
                    {
                        Pass($"character created once (id {createdId.Substring(0, 8)}...)");
                    }
                    else
                    {
                        Fail("create confirmation did not produce a character");
                        Finish();
                        return;
                    }
                    NextStep();
                    break;

                case 8: // back on the roster: new slot auto-selected, NOT activated
                    if (scene != "00_CharacterRoster")
                    {
                        TimeoutFail(30f, "never returned to 00_CharacterRoster after the create");
                        return;
                    }
                    var rosterUi = Object.FindFirstObjectByType<CharacterRosterUI>();
                    if (rosterUi == null)
                    {
                        Fail("CharacterRosterUI not found after returning");
                        Finish();
                        return;
                    }
                    if (rosterUi.SelectedIndex < 0)
                    {
                        // Start() consumes the pending id during scene setup; give it a frame.
                        TimeoutFail(10f, "new character slot was not auto-selected");
                        return;
                    }
                    var models = GetField<List<RosterSlotModel>>(rosterUi, "models");
                    bool selectionMatches = models != null && rosterUi.SelectedIndex < models.Count
                        && models[rosterUi.SelectedIndex].characterId == createdId;
                    if (selectionMatches && !ActiveCharacter.HasActive)
                    {
                        Pass("returning roster auto-SELECTED the new character without activating it");
                    }
                    else
                    {
                        Fail($"auto-selection wrong (matches={selectionMatches}, active={ActiveCharacter.HasActive})");
                    }
                    // The selected character must be visible in the roster preview (southwest idle).
                    var rosterPreview = Object.FindFirstObjectByType<CharacterRosterPreview>();
                    bool previewShown = false;
                    if (rosterPreview != null)
                    {
                        foreach (Transform child in rosterPreview.transform)
                        {
                            if (child.gameObject.activeSelf && child.GetComponent<Animator>() != null)
                            {
                                previewShown = true;
                                break;
                            }
                        }
                    }
                    if (previewShown)
                    {
                        Pass("selected character's class preview is visible on the roster");
                    }
                    else
                    {
                        Fail("roster preview shows no active class instance for the selected character");
                    }
                    sawLoadingScene = false;
                    rosterUi.ConfirmPlay();
                    Pass("Play pressed on the roster");
                    NextStep();
                    break;

                case 9: // arrive in town with the character active and class select skipped
                    if (scene != "01_Town")
                    {
                        TimeoutFail(45f, "never arrived at 01_Town after Play");
                        return;
                    }
                    if (now - stepStartedAt < 2f)
                    {
                        return; // give Town's deferred restore (first Update) time to run
                    }
                    // Include inactive: the auto-restore path hides the class-select panel.
                    var classSelect = Object.FindFirstObjectByType<ClassSelectUI>(FindObjectsInactive.Include);
                    var panelRoot = GetField<GameObject>(classSelect, "panelRoot");
                    bool panelHidden = panelRoot != null && !panelRoot.activeSelf;
                    bool activeMatches = ActiveCharacter.HasActive && ActiveCharacter.CurrentId == createdId;
                    bool unpaused = Mathf.Approximately(Time.timeScale, 1f);
                    if (panelHidden && activeMatches && unpaused)
                    {
                        Pass("Town restored the active character automatically (class select skipped, unpaused)");
                    }
                    else
                    {
                        Fail($"town arrival wrong (panelHidden={panelHidden}, activeMatches={activeMatches}, timeScale={Time.timeScale})");
                    }
                    Finish();
                    break;

                case ExitStep:
                    // Graceful exit: never stop Play Mode while a loading transition is in
                    // flight - a stranded LoadSceneAsync during the exit logs scary (but
                    // harmless) errors. Wait for the transition, with a hard cap.
                    if (!AshenVeil.World.LoadingTransition.IsTransitioning || now - stepStartedAt > 15f)
                    {
                        EditorApplication.update -= Tick;
                        SessionState.SetBool(RunningKey, false);
                        EditorApplication.isPlaying = false;
                    }
                    break;
            }
        }

        private static void NextStep()
        {
            step++;
            stepStartedAt = Time.realtimeSinceStartup;
        }

        private static void TimeoutFail(float seconds, string message)
        {
            if (Time.realtimeSinceStartup - stepStartedAt > seconds)
            {
                Fail(message);
                Finish();
            }
        }

        private static void Pass(string message)
        {
            passCount++;
            Debug.Log($"[QA] PASS: {message}");
        }

        private static void Fail(string message)
        {
            failCount++;
            Debug.LogError($"[QA] FAIL: {message}");
        }

        private static void Finish()
        {
            if (step == ExitStep)
            {
                return; // already finishing
            }
            Debug.Log($"[QA] Character flow smoke test finished: {passCount} pass, {failCount} fail. Exiting Play Mode.");
            // The actual exit happens in the ExitStep tick, AFTER any in-flight loading
            // transition completes. Cleanup of a QA-created character happens after the
            // edit-mode domain reload (playModeStateChanged handler).
            step = ExitStep;
            stepStartedAt = Time.realtimeSinceStartup;
        }

        /// <summary>Deletes the character the smoke test created, so the owner's roster ends unchanged.</summary>
        private static void TryCleanupAfterRun()
        {
            string id = SessionState.GetString(CleanupIdKey, "");
            if (string.IsNullOrEmpty(id) || Application.isPlaying)
            {
                return;
            }
            SessionState.SetString(CleanupIdKey, "");
            var registry = AssetDatabase.LoadAssetAtPath<SaveRegistry>(RegistryPath);
            if (registry == null)
            {
                Debug.LogWarning($"[QA] Cleanup skipped: SaveRegistry not found; delete the '{QaCharacterName}' character manually.");
                return;
            }
            CharacterRosterResult result = CharacterRoster.CreateDefault(registry).DeleteCharacter(id);
            Debug.Log(result == CharacterRosterResult.Success
                ? $"[QA] Cleanup: deleted the smoke-test character ({id.Substring(0, 8)}...)."
                : $"[QA] Cleanup: delete reported {result}; check the roster for a leftover '{QaCharacterName}' character.");
        }

        private static T GetField<T>(object target, string fieldName) where T : class
        {
            if (target == null)
            {
                return null;
            }
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            return field?.GetValue(target) as T;
        }
    }
}
