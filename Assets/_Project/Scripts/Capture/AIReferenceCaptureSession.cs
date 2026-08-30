using System;
using System.IO;
using UnityEngine;

namespace AshenVeil.Capture
{
    /// <summary>How an editor-started reference capture should enter the sequence.</summary>
    public enum ReferenceCaptureStartMode
    {
        Full,
        FromCurrentScene,
        CurrentSection,
    }

    /// <summary>The authentic gameplay sections available to the reference capture director.</summary>
    public enum ReferenceCaptureSection
    {
        MainMenu = 0,
        CharacterCreation = 1,
        CharacterSelection = 2,
        SurvivorCamp = 3,
        NpcInteraction = 4,
        Waypoint = 5,
        DungeonArrival = 6,
        NormalCombat = 7,
        PlayerSkills = 8,
        BossIntro = 9,
        BossPatterns = 10,
        BossCombat = 11,
    }

    /// <summary>
    /// Runtime-only state shared by the capture director and the production save layer.
    /// The editor writes a one-shot boot request before entering Play Mode; this class consumes
    /// it before the first scene loads, so CharacterRoster and SaveSystem are redirected before
    /// any Awake/Start method can inspect the real Application.persistentDataPath.
    /// </summary>
    public static class AIReferenceCaptureSession
    {
        private const string BootRequestFileName = "boot_request.json";
        private const string CaptureLibraryFolder = "AIReferenceCapture";
        private const string TempSaveFolder = "TempSave";

        [Serializable]
        private sealed class BootRequest
        {
            public ReferenceCaptureStartMode startMode;
            public ReferenceCaptureSection startSection;
            public string tempSaveRoot;
        }

        private static bool advanceRequested;
        private static bool stopRequested;
        private static bool completionRaised;

        /// <summary>True only inside an editor-started AI reference capture Play session.</summary>
        public static bool IsActive { get; private set; }

        /// <summary>Temporary persistent-data root used by CharacterRoster and SaveSystem.</summary>
        public static string TempSaveRoot { get; private set; }

        /// <summary>The requested entry behavior for the director.</summary>
        public static ReferenceCaptureStartMode StartMode { get; private set; }

        /// <summary>The first section inferred by the editor from the open scene.</summary>
        public static ReferenceCaptureSection StartSection { get; private set; }

        /// <summary>Current section, exposed for editor hotkeys and diagnostics.</summary>
        public static ReferenceCaptureSection CurrentSection { get; private set; }

        /// <summary>
        /// Save root selected for this process. Production gets the unchanged Unity path;
        /// capture sessions get their isolated Library subfolder.
        /// </summary>
        public static string PersistentDataPath => IsActive && !string.IsNullOrEmpty(TempSaveRoot)
            ? TempSaveRoot
            : Application.persistentDataPath;

        public static bool StopRequested => stopRequested;

        public static event Action<ReferenceCaptureSection> SectionChanged;
        public static event Action<bool, string> CaptureFinished;

        /// <summary>
        /// Creates the one-shot file consumed by BootstrapBeforeSceneLoad after the editor enters
        /// Play Mode. Returns the exact temporary save root so the editor can clean it on exit.
        /// </summary>
        public static string PrepareBootRequest(
            ReferenceCaptureStartMode startMode,
            ReferenceCaptureSection startSection)
        {
            string libraryRoot = GetCaptureLibraryRoot();
            string tempParent = Path.Combine(libraryRoot, TempSaveFolder);
            Directory.CreateDirectory(tempParent);

            string tempRoot = Path.Combine(tempParent, Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempRoot);

            var request = new BootRequest
            {
                startMode = startMode,
                startSection = startSection,
                tempSaveRoot = tempRoot,
            };
            File.WriteAllText(GetBootRequestPath(), JsonUtility.ToJson(request, prettyPrint: true));
            return tempRoot;
        }

        /// <summary>
        /// Idempotent fallback used by the editor coordinator in case its EnteredPlayMode callback
        /// precedes Unity's BeforeSceneLoad hook on a particular editor configuration.
        /// </summary>
        public static bool EnsureBootRequestActivated()
        {
            if (IsActive)
            {
                return true;
            }
            return TryConsumeBootRequest();
        }

        /// <summary>
        /// Removes only the fixed one-shot request file. The editor calls this if Play Mode is
        /// cancelled before BeforeSceneLoad can consume it, preventing a later normal Play run
        /// from accidentally entering capture mode.
        /// </summary>
        public static void CancelPendingBootRequest()
        {
            string path = GetBootRequestPath();
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        public static void SetCurrentSection(ReferenceCaptureSection section)
        {
            CurrentSection = section;
            SectionChanged?.Invoke(section);
        }

        public static void RequestAdvance()
        {
            if (IsActive)
            {
                advanceRequested = true;
            }
        }

        public static bool ConsumeAdvanceRequest()
        {
            bool requested = advanceRequested;
            advanceRequested = false;
            return requested;
        }

        public static void RequestStop()
        {
            if (IsActive)
            {
                stopRequested = true;
            }
        }

        /// <summary>
        /// Signals the editor coordinator. IsActive deliberately remains true until Play Mode
        /// exits, so SaveSystem.OnApplicationQuit can only write into the temporary root.
        /// </summary>
        public static void Complete(bool succeeded, string message)
        {
            if (completionRaised)
            {
                return;
            }
            completionRaised = true;
            CaptureFinished?.Invoke(succeeded, message ?? "");
        }

        public static string GetCaptureLibraryRoot()
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Library", CaptureLibraryFolder));
        }

        public static string GetTempSaveParent()
        {
            return Path.Combine(GetCaptureLibraryRoot(), TempSaveFolder);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            IsActive = false;
            TempSaveRoot = null;
            StartMode = ReferenceCaptureStartMode.Full;
            StartSection = ReferenceCaptureSection.MainMenu;
            CurrentSection = ReferenceCaptureSection.MainMenu;
            advanceRequested = false;
            stopRequested = false;
            completionRaised = false;
            SectionChanged = null;
            CaptureFinished = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void BootstrapBeforeSceneLoad()
        {
            TryConsumeBootRequest();
        }

        private static bool TryConsumeBootRequest()
        {
            string path = GetBootRequestPath();
            if (!File.Exists(path))
            {
                return false;
            }

            try
            {
                string json = File.ReadAllText(path);
                File.Delete(path);
                BootRequest request = JsonUtility.FromJson<BootRequest>(json);
                if (request == null || !IsSafeTempSaveRoot(request.tempSaveRoot))
                {
                    Debug.LogError("[AI Reference Capture] Invalid temporary save root; capture activation was refused.");
                    return false;
                }

                Directory.CreateDirectory(request.tempSaveRoot);
                IsActive = true;
                TempSaveRoot = Path.GetFullPath(request.tempSaveRoot);
                StartMode = request.startMode;
                StartSection = request.startSection;
                CurrentSection = request.startSection;
                advanceRequested = false;
                stopRequested = false;
                completionRaised = false;
                Debug.Log($"[AI Reference Capture] Capture Mode active. Temporary save root: {TempSaveRoot}");
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError($"[AI Reference Capture] Could not activate the boot request: {exception.Message}");
                return false;
            }
        }

        private static string GetBootRequestPath()
        {
            return Path.Combine(GetCaptureLibraryRoot(), BootRequestFileName);
        }

        private static bool IsSafeTempSaveRoot(string candidate)
        {
            if (string.IsNullOrWhiteSpace(candidate))
            {
                return false;
            }

            string parent = Path.GetFullPath(GetTempSaveParent())
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            string full = Path.GetFullPath(candidate)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            return full.StartsWith(parent, StringComparison.OrdinalIgnoreCase);
        }
    }
}
