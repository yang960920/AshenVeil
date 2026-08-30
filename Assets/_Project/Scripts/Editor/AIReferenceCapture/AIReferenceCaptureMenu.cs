using System;
using System.IO;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Encoder;
using UnityEditor.Recorder.Input;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AshenVeil.Capture.Editor
{
    /// <summary>Editor coordinator for the capture-only runtime sequence and Unity Recorder.</summary>
    [InitializeOnLoad]
    public static class AIReferenceCaptureMenu
    {
        private const string MenuRoot = "Tools/ASHENVEIL/AI Reference Capture/";
        private const string MainMenuScene = "Assets/_Project/Scenes/00_MainMenu.unity";
        private const string CharacterRosterScene = "Assets/_Project/Scenes/00_CharacterRoster.unity";
        private const string CharacterCreateScene = "Assets/_Project/Scenes/00_CharacterCreate.unity";
        private const string TownScene = "Assets/_Project/Scenes/01_Town.unity";
        private const string DungeonScene = "Assets/_Project/Scenes/02_Dungeon01_RuinedOutskirts.unity";

        private const string SessionActiveKey = "AshenVeil.AIReferenceCapture.Active";
        private const string SessionModeKey = "AshenVeil.AIReferenceCapture.Mode";
        private const string SessionSectionKey = "AshenVeil.AIReferenceCapture.Section";
        private const string SessionTempRootKey = "AshenVeil.AIReferenceCapture.TempRoot";
        private const string SessionOutputKey = "AshenVeil.AIReferenceCapture.Output";

        private static RecorderController recorderController;
        private static RecorderControllerSettings recorderControllerSettings;
        private static MovieRecorderSettings movieRecorderSettings;
        private static bool exitQueued;

        static AIReferenceCaptureMenu()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        [MenuItem(MenuRoot + "Start Full Reference Capture _F6", priority = 0)]
        private static void StartFullCapture()
        {
            StartCapture(ReferenceCaptureStartMode.Full, ReferenceCaptureSection.MainMenu, MainMenuScene);
        }

        [MenuItem(MenuRoot + "Start From Current Scene", priority = 1)]
        private static void StartFromCurrentScene()
        {
            if (!TryInferSection(SceneManager.GetActiveScene().name, out ReferenceCaptureSection section))
            {
                EditorUtility.DisplayDialog(
                    "AI Reference Capture",
                    $"The open scene '{SceneManager.GetActiveScene().name}' is not part of the reference sequence.",
                    "OK");
                return;
            }
            StartCapture(ReferenceCaptureStartMode.FromCurrentScene, section, null);
        }

        [MenuItem(MenuRoot + "Capture Current Section _F7", priority = 2)]
        private static void CaptureCurrentSection()
        {
            if (!TryInferSection(SceneManager.GetActiveScene().name, out ReferenceCaptureSection section))
            {
                EditorUtility.DisplayDialog(
                    "AI Reference Capture",
                    $"The open scene '{SceneManager.GetActiveScene().name}' is not part of the reference sequence.",
                    "OK");
                return;
            }
            StartCapture(ReferenceCaptureStartMode.CurrentSection, section, null);
        }

        [MenuItem(MenuRoot + "Capture Section/01 Main Menu", priority = 20)]
        private static void CaptureMainMenu() => StartSection(ReferenceCaptureSection.MainMenu);

        [MenuItem(MenuRoot + "Capture Section/02 Character Creation", priority = 21)]
        private static void CaptureCharacterCreation() => StartSection(ReferenceCaptureSection.CharacterCreation);

        [MenuItem(MenuRoot + "Capture Section/03 Character Selection", priority = 22)]
        private static void CaptureCharacterSelection() => StartSection(ReferenceCaptureSection.CharacterSelection);

        [MenuItem(MenuRoot + "Capture Section/04 Survivor Camp", priority = 23)]
        private static void CaptureSurvivorCamp() => StartSection(ReferenceCaptureSection.SurvivorCamp);

        [MenuItem(MenuRoot + "Capture Section/05 NPC Interaction", priority = 24)]
        private static void CaptureNpcInteraction() => StartSection(ReferenceCaptureSection.NpcInteraction);

        [MenuItem(MenuRoot + "Capture Section/06 Waypoint", priority = 25)]
        private static void CaptureWaypoint() => StartSection(ReferenceCaptureSection.Waypoint);

        [MenuItem(MenuRoot + "Capture Section/07 Dungeon Arrival", priority = 26)]
        private static void CaptureDungeonArrival() => StartSection(ReferenceCaptureSection.DungeonArrival);

        [MenuItem(MenuRoot + "Capture Section/08 Normal Combat", priority = 27)]
        private static void CaptureNormalCombat() => StartSection(ReferenceCaptureSection.NormalCombat);

        [MenuItem(MenuRoot + "Capture Section/09 Player Skills", priority = 28)]
        private static void CapturePlayerSkills() => StartSection(ReferenceCaptureSection.PlayerSkills);

        [MenuItem(MenuRoot + "Capture Section/10 Boss Intro", priority = 29)]
        private static void CaptureBossIntro() => StartSection(ReferenceCaptureSection.BossIntro);

        [MenuItem(MenuRoot + "Capture Section/11 Boss Patterns", priority = 30)]
        private static void CaptureBossPatterns() => StartSection(ReferenceCaptureSection.BossPatterns);

        [MenuItem(MenuRoot + "Capture Section/12 Full Boss Combat", priority = 31)]
        private static void CaptureBossCombat() => StartSection(ReferenceCaptureSection.BossCombat);

        [MenuItem(MenuRoot + "Next Section _F8", priority = 50)]
        private static void NextSection()
        {
            if (EditorApplication.isPlaying && AIReferenceCaptureSession.IsActive)
            {
                AIReferenceCaptureSession.RequestAdvance();
                Debug.Log($"[AI Reference Capture] Next Section requested from {AIReferenceCaptureSession.CurrentSection}.");
            }
        }

        [MenuItem(MenuRoot + "Stop Capture _F9", priority = 51)]
        private static void StopCapture()
        {
            if (EditorApplication.isPlaying && AIReferenceCaptureSession.IsActive)
            {
                AIReferenceCaptureSession.RequestStop();
                Debug.Log("[AI Reference Capture] Stop requested.");
            }
        }

        [MenuItem(MenuRoot + "Open Capture Folder", priority = 70)]
        private static void OpenCaptureFolder()
        {
            string folder = GetCaptureFolder();
            Directory.CreateDirectory(folder);
            EditorUtility.RevealInFinder(folder);
        }

        private static void StartSection(ReferenceCaptureSection section)
        {
            StartCapture(ReferenceCaptureStartMode.CurrentSection, section, SceneForSection(section));
        }

        private static void StartCapture(
            ReferenceCaptureStartMode mode,
            ReferenceCaptureSection section,
            string sceneToOpen)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog(
                    "AI Reference Capture",
                    "Exit Play Mode before starting a new capture.",
                    "OK");
                return;
            }

            if (!string.IsNullOrEmpty(sceneToOpen))
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    return;
                }
                if (!File.Exists(Path.GetFullPath(sceneToOpen)))
                {
                    EditorUtility.DisplayDialog(
                        "AI Reference Capture",
                        $"Required scene is missing:\n{sceneToOpen}",
                        "OK");
                    return;
                }
                EditorSceneManager.OpenScene(sceneToOpen, OpenSceneMode.Single);
            }

            string tempRoot;
            try
            {
                tempRoot = AIReferenceCaptureSession.PrepareBootRequest(mode, section);
            }
            catch (Exception exception)
            {
                Debug.LogError($"[AI Reference Capture] Could not prepare isolated save data: {exception}");
                return;
            }

            string outputBase = BuildOutputBase(mode, section);
            SessionState.SetBool(SessionActiveKey, true);
            SessionState.SetInt(SessionModeKey, (int)mode);
            SessionState.SetInt(SessionSectionKey, (int)section);
            SessionState.SetString(SessionTempRootKey, tempRoot);
            SessionState.SetString(SessionOutputKey, outputBase);
            exitQueued = false;

            Debug.Log($"[AI Reference Capture] Prepared. Output: {outputBase}.mp4");
            EditorApplication.isPlaying = true;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(SessionActiveKey, false))
            {
                BeginRecordingAndSequence();
            }
            else if (state == PlayModeStateChange.ExitingPlayMode && SessionState.GetBool(SessionActiveKey, false))
            {
                AIReferenceCaptureSession.CaptureFinished -= OnCaptureFinished;
                StopRecorder();
            }
            else if (state == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(SessionActiveKey, false))
            {
                CleanupTemporarySession();
            }
        }

        private static void BeginRecordingAndSequence()
        {
            try
            {
                if (!AIReferenceCaptureSession.EnsureBootRequestActivated())
                {
                    throw new InvalidOperationException("The one-shot capture boot request was not activated.");
                }

                string outputBase = SessionState.GetString(SessionOutputKey, "");
                if (string.IsNullOrWhiteSpace(outputBase))
                {
                    throw new InvalidOperationException("The Recorder output path is missing.");
                }

                Directory.CreateDirectory(Path.GetDirectoryName(outputBase));
                recorderControllerSettings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
                recorderControllerSettings.name = "ASHENVEIL AI Reference Capture";
                recorderControllerSettings.SetRecordModeToManual();
                recorderControllerSettings.FrameRate = 60f;
                recorderControllerSettings.FrameRatePlayback = FrameRatePlayback.Constant;
                recorderControllerSettings.CapFrameRate = true;
                recorderControllerSettings.ExitPlayMode = false;

                movieRecorderSettings = ScriptableObject.CreateInstance<MovieRecorderSettings>();
                movieRecorderSettings.name = "ASHENVEIL MP4 1080p60";
                movieRecorderSettings.Enabled = true;
                movieRecorderSettings.EncoderSettings = new CoreEncoderSettings
                {
                    EncodingQuality = CoreEncoderSettings.VideoEncodingQuality.High,
                    Codec = CoreEncoderSettings.OutputCodec.MP4,
                };
                movieRecorderSettings.CaptureAlpha = false;
                movieRecorderSettings.CaptureAudio = true;
                movieRecorderSettings.ImageInputSettings = new GameViewInputSettings
                {
                    OutputWidth = 1920,
                    OutputHeight = 1080,
                };
                movieRecorderSettings.OutputFile = outputBase;

                recorderControllerSettings.AddRecorderSettings(movieRecorderSettings);
                recorderController = new RecorderController(recorderControllerSettings);
                RecorderOptions.VerboseMode = false;
                recorderController.PrepareRecording();
                if (!recorderController.StartRecording())
                {
                    throw new InvalidOperationException("Unity Recorder refused to start. Check Game View and encoder support.");
                }

                AIReferenceCaptureSession.CaptureFinished -= OnCaptureFinished;
                AIReferenceCaptureSession.CaptureFinished += OnCaptureFinished;

                var directorObject = new GameObject("[AI Reference Capture] Director");
                ReferenceCaptureDirector director = directorObject.AddComponent<ReferenceCaptureDirector>();
                director.Configure(
                    (ReferenceCaptureStartMode)SessionState.GetInt(SessionModeKey, 0),
                    (ReferenceCaptureSection)SessionState.GetInt(SessionSectionKey, 0));

                Debug.Log("[AI Reference Capture] Recorder started: 1920x1080, 60 FPS, MP4, audio enabled.");
            }
            catch (Exception exception)
            {
                Debug.LogError(
                    $"[AI Reference Capture] ERROR\n" +
                    $"Current Section: {(ReferenceCaptureSection)SessionState.GetInt(SessionSectionKey, 0)}\n" +
                    "Expected State: Recorder and runtime director start successfully\n" +
                    $"Possible Cause: {exception.Message}");
                StopRecorder();
                QueueExitPlayMode();
            }
        }

        private static void OnCaptureFinished(bool succeeded, string message)
        {
            AIReferenceCaptureSession.CaptureFinished -= OnCaptureFinished;
            StopRecorder();

            string outputFile = SessionState.GetString(SessionOutputKey, "") + ".mp4";
            if (succeeded)
            {
                Debug.Log($"[AI Reference Capture] Capture Complete\nOutput: {outputFile}");
            }
            else
            {
                Debug.LogWarning($"[AI Reference Capture] Capture ended early.\n{message}\nPartial output: {outputFile}");
            }
            QueueExitPlayMode();
        }

        private static void StopRecorder()
        {
            if (recorderController != null && recorderController.IsRecording())
            {
                recorderController.StopRecording();
            }
            recorderController = null;
            movieRecorderSettings = null;
            recorderControllerSettings = null;
        }

        private static void QueueExitPlayMode()
        {
            if (exitQueued)
            {
                return;
            }
            exitQueued = true;
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlaying)
                {
                    EditorApplication.isPlaying = false;
                }
            };
        }

        private static void CleanupTemporarySession()
        {
            string tempRoot = SessionState.GetString(SessionTempRootKey, "");
            try
            {
                AIReferenceCaptureSession.CancelPendingBootRequest();
                if (IsSafeTemporaryRoot(tempRoot) && Directory.Exists(tempRoot))
                {
                    Directory.Delete(tempRoot, recursive: true);
                    Debug.Log("[AI Reference Capture] Temporary save data removed. Production saves were not touched.");
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[AI Reference Capture] Could not remove temporary save data: {exception.Message}");
            }
            finally
            {
                SessionState.EraseBool(SessionActiveKey);
                SessionState.EraseInt(SessionModeKey);
                SessionState.EraseInt(SessionSectionKey);
                SessionState.EraseString(SessionTempRootKey);
                SessionState.EraseString(SessionOutputKey);
                exitQueued = false;
            }
        }

        private static bool IsSafeTemporaryRoot(string candidate)
        {
            if (string.IsNullOrWhiteSpace(candidate))
            {
                return false;
            }
            string parent = Path.GetFullPath(AIReferenceCaptureSession.GetTempSaveParent())
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            string full = Path.GetFullPath(candidate)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            return full.StartsWith(parent, StringComparison.OrdinalIgnoreCase);
        }

        private static string BuildOutputBase(
            ReferenceCaptureStartMode mode,
            ReferenceCaptureSection section)
        {
            Directory.CreateDirectory(GetCaptureFolder());
            string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string name = mode == ReferenceCaptureStartMode.CurrentSection
                ? $"{(int)section + 1:00}_{section}_{stamp}"
                : $"ASHENVEIL_AI_GameplayReference_{stamp}";
            return Path.Combine(GetCaptureFolder(), name);
        }

        private static string GetCaptureFolder()
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "AIReferenceCaptures"));
        }

        private static string SceneForSection(ReferenceCaptureSection section)
        {
            switch (section)
            {
                case ReferenceCaptureSection.MainMenu:
                    return MainMenuScene;
                case ReferenceCaptureSection.CharacterCreation:
                    return CharacterCreateScene;
                case ReferenceCaptureSection.CharacterSelection:
                    return CharacterRosterScene;
                case ReferenceCaptureSection.SurvivorCamp:
                case ReferenceCaptureSection.NpcInteraction:
                case ReferenceCaptureSection.Waypoint:
                    return TownScene;
                default:
                    return DungeonScene;
            }
        }

        private static bool TryInferSection(string sceneName, out ReferenceCaptureSection section)
        {
            switch (sceneName)
            {
                case "00_MainMenu":
                    section = ReferenceCaptureSection.MainMenu;
                    return true;
                case "00_CharacterCreate":
                    section = ReferenceCaptureSection.CharacterCreation;
                    return true;
                case "00_CharacterRoster":
                    section = ReferenceCaptureSection.CharacterSelection;
                    return true;
                case "01_Town":
                    section = ReferenceCaptureSection.SurvivorCamp;
                    return true;
                case "02_Dungeon01_RuinedOutskirts":
                    section = ReferenceCaptureSection.DungeonArrival;
                    return true;
                default:
                    section = ReferenceCaptureSection.MainMenu;
                    return false;
            }
        }
    }
}
