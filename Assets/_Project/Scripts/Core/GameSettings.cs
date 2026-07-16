using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AshenVeil.Core
{
    /// <summary>
    /// Player-adjustable settings (Docs/12 main-menu slice): master volume, UI/font scale and
    /// language, persisted in PlayerPrefs and applied globally. Static (no scene object): volume
    /// maps to AudioListener.volume, the UI scale rescales every ScaleWithScreenSize CanvasScaler
    /// on scene load (a runtime-only tracker component remembers each scaler's authored reference
    /// resolution so re-applying is idempotent), and the language sets the Unity Localization
    /// SelectedLocale once initialization completes. Values apply on boot and on scene loads, so
    /// saved settings hold in every scene without any per-scene setup.
    /// </summary>
    public static class GameSettings
    {
        private const string VolumeKey = "settings.master_volume";
        private const string UiScaleKey = "settings.ui_scale";
        private const string LocaleKey = "settings.locale";

        /// <summary>Inclusive UI scale range; 1 = authored size. Clamped on read and write.</summary>
        public const float MinUiScale = 0.8f;
        public const float MaxUiScale = 1.3f;

        private static bool loaded;
        private static float masterVolume = 1f;
        private static float uiScale = 1f;
        private static string localeCode = ""; // empty = follow the system locale

        /// <summary>Master volume 0..1, applied to AudioListener.volume (all game and video audio).</summary>
        public static float MasterVolume
        {
            get { EnsureLoaded(); return masterVolume; }
        }

        /// <summary>UI/font scale factor. 1 = authored size; larger = bigger UI and text.</summary>
        public static float UiScale
        {
            get { EnsureLoaded(); return uiScale; }
        }

        /// <summary>Saved locale code ("en", "ko", ...); empty when the player never chose one.</summary>
        public static string LocaleCode
        {
            get { EnsureLoaded(); return localeCode; }
        }

        public static void SetMasterVolume(float value)
        {
            EnsureLoaded();
            masterVolume = Mathf.Clamp01(value);
            AudioListener.volume = masterVolume;
            PlayerPrefs.SetFloat(VolumeKey, masterVolume);
        }

        public static void SetUiScale(float value)
        {
            EnsureLoaded();
            uiScale = Mathf.Clamp(value, MinUiScale, MaxUiScale);
            PlayerPrefs.SetFloat(UiScaleKey, uiScale);
            ApplyUiScaleToLoadedScenes();
        }

        /// <summary>
        /// Saves and applies the language. The locale must exist in the built Localization tables
        /// (AshenVeil > Setup > Build Localization Tables); unknown codes are saved but log a warning
        /// when no matching locale is available yet.
        /// </summary>
        public static void SetLocale(string code)
        {
            EnsureLoaded();
            localeCode = code ?? "";
            PlayerPrefs.SetString(LocaleKey, localeCode);
            ApplySavedLocaleWhenReady();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void ApplyOnBoot()
        {
            EnsureLoaded();
            AudioListener.volume = masterVolume;
            ApplyUiScaleToLoadedScenes();
            ApplySavedLocaleWhenReady();
            // Re-apply the UI scale to every freshly loaded scene's canvases. Unsubscribe first:
            // with domain reload disabled, statics survive editor play sessions.
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyUiScaleToLoadedScenes();
        }

        private static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }
            loaded = true;
            masterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 1f));
            uiScale = Mathf.Clamp(PlayerPrefs.GetFloat(UiScaleKey, 1f), MinUiScale, MaxUiScale);
            localeCode = PlayerPrefs.GetString(LocaleKey, "");
        }

        private static void ApplySavedLocaleWhenReady()
        {
            if (string.IsNullOrEmpty(localeCode) || !LocalizationSettings.HasSettings)
            {
                return;
            }
            var init = LocalizationSettings.InitializationOperation;
            if (init.IsDone)
            {
                ApplySavedLocale();
            }
            else
            {
                init.Completed += _ => ApplySavedLocale();
            }
        }

        private static void ApplySavedLocale()
        {
            if (string.IsNullOrEmpty(localeCode))
            {
                return;
            }
            foreach (Locale locale in LocalizationSettings.AvailableLocales.Locales)
            {
                if (locale.Identifier.Code == localeCode)
                {
                    if (LocalizationSettings.SelectedLocale != locale)
                    {
                        LocalizationSettings.SelectedLocale = locale;
                    }
                    return;
                }
            }
            Debug.LogWarning($"GameSettings: saved locale '{localeCode}' is not in AvailableLocales; keeping the current locale.");
        }

        private static void ApplyUiScaleToLoadedScenes()
        {
            CanvasScaler[] scalers = Object.FindObjectsByType<CanvasScaler>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (CanvasScaler scaler in scalers)
            {
                if (scaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize)
                {
                    continue;
                }
                var tracker = scaler.GetComponent<UiScaleTracker>();
                if (tracker == null)
                {
                    tracker = scaler.gameObject.AddComponent<UiScaleTracker>();
                    tracker.hideFlags = HideFlags.DontSave;
                    tracker.baseResolution = scaler.referenceResolution;
                }
                // Shrinking the reference resolution enlarges every element (and its text) uniformly.
                scaler.referenceResolution = tracker.baseResolution / uiScale;
            }
        }

        /// <summary>
        /// Runtime-only marker holding a CanvasScaler's authored reference resolution. Added by
        /// ApplyUiScaleToLoadedScenes (never authored in scenes or prefabs; DontSave keeps it out
        /// of saved scenes when applied in Edit Mode by mistake).
        /// </summary>
        private sealed class UiScaleTracker : MonoBehaviour
        {
            public Vector2 baseResolution;
        }
    }
}
