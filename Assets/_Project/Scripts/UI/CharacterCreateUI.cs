using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using AshenVeil.Save;
using AshenVeil.World;

namespace AshenVeil.UI
{
    /// <summary>
    /// Character creation screen (owner request 2026-07-29, slice 3): name input plus a
    /// data-driven class carousel (CharacterCreateClassCatalog - the two approved demo
    /// classes) over the crossfade video background, with the world-side preview row shown
    /// through CharacterCreatePreview.
    ///
    /// Creation contract: entering the screen deactivates any ActiveCharacter; browsing
    /// classes or typing a name NEVER creates anything; only the Create confirmation calls
    /// <see cref="CharacterRoster.CreateCharacter"/> - exactly once, validated by the roster's
    /// own result codes (mapped to localized ui.character_create.error.* texts); a success
    /// stages the new id in <see cref="CharacterRosterNavigation"/> for the roster's one-shot
    /// auto-select and departs through 99_Loading WITHOUT activating the character (activation
    /// stays exclusive to the roster's Play confirmation). After a successful create the
    /// screen is create-locked: pressing Create again only retries a failed departure - a
    /// double click or a refused transition can never mint a second character. Back departs
    /// without creating or modifying any file. All strings come from UiTextSource.
    /// Attach to: the CharacterCreate_Canvas object in 00_CharacterCreate
    /// (created by AshenVeil > Setup > Build Character Create Scene).
    /// </summary>
    public class CharacterCreateUI : MonoBehaviour
    {
        [Tooltip("Id-to-asset registry used to build the production CharacterRoster (its class validator gates creation). Assign SaveRegistry.asset.")]
        [SerializeField] private SaveRegistry registry;

        [Tooltip("Data-driven class list (the two approved demo classes). Assign CharacterCreateCatalog.asset.")]
        [SerializeField] private CharacterCreateClassCatalog catalog;

        [Tooltip("World-side preview row (PreviewCamera + RenderTexture). Optional; without it only the text carousel works.")]
        [SerializeField] private CharacterCreatePreview preview;

        [Tooltip("Screen title, filled from ui.character_create.title.")]
        [SerializeField] private TMP_Text titleText;

        [Tooltip("Carousel heading, filled from ui.character_create.select_class.")]
        [SerializeField] private TMP_Text selectClassText;

        [Tooltip("Character name input. The typed value is used verbatim (trimmed by the roster) and never localized.")]
        [SerializeField] private TMP_InputField nameInput;

        [Tooltip("Name input placeholder, filled from ui.character_create.name.")]
        [SerializeField] private TMP_Text namePlaceholder;

        [Tooltip("Previous-class arrow button (left).")]
        [SerializeField] private Button previousButton;
        [SerializeField] private TMP_Text previousLabel;

        [Tooltip("Next-class arrow button (right).")]
        [SerializeField] private Button nextButton;
        [SerializeField] private TMP_Text nextLabel;

        [Tooltip("Localized name of the currently selected class.")]
        [SerializeField] private TMP_Text classNameText;

        [Tooltip("Localized description of the currently selected class.")]
        [SerializeField] private TMP_Text classDescText;

        [Tooltip("Localized placeholder shown while the selected class has no preview art yet (ui.character_create.preview_unavailable).")]
        [SerializeField] private TMP_Text previewUnavailableText;

        [Tooltip("Create button - the ONLY control that creates a character.")]
        [SerializeField] private Button createButton;
        [SerializeField] private TMP_Text createLabel;

        [Tooltip("Back button - returns to the roster without creating or modifying anything.")]
        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Text backLabel;

        [Tooltip("Status/error line, filled from ui.character_create.error.* keys.")]
        [SerializeField] private TMP_Text statusText;

        [Tooltip("Scene both Create (on success) and Back return to, through 99_Loading.")]
        [SerializeField] private string rosterSceneName = "00_CharacterRoster";

        private CharacterRoster roster;
        private int selectedIndex;
        private bool departing;
        private string createdCharacterId;
        private string statusLocalizationKey;

        /// <summary>Currently selected catalog entry index.</summary>
        public int SelectedIndex => selectedIndex;

        /// <summary>Id of the character this screen created, or null. Once set, Create only retries the departure.</summary>
        public string CreatedCharacterId => createdCharacterId;

        /// <summary>Number of selectable classes (catalog entries).</summary>
        public int OptionCount => catalog != null ? catalog.Entries.Count : 0;

        /// <summary>Class key (save id + localization key) of the current selection, or empty.</summary>
        public string SelectedClassKey
        {
            get
            {
                if (catalog == null || selectedIndex < 0 || selectedIndex >= catalog.Entries.Count)
                {
                    return "";
                }
                CharacterCreateClassCatalog.Entry entry = catalog.Entries[selectedIndex];
                return entry != null ? entry.ClassKey : "";
            }
        }

        private CharacterRoster Roster
        {
            get
            {
                if (roster == null)
                {
                    roster = CharacterRoster.CreateDefault(registry);
                }
                return roster;
            }
        }

        // ---- pure logic (EditMode-tested) ----

        /// <summary>Cyclic carousel index: wraps in both directions, tolerates any delta.</summary>
        public static int WrapIndex(int index, int count)
        {
            if (count <= 0)
            {
                return 0;
            }
            int wrapped = index % count;
            return wrapped < 0 ? wrapped + count : wrapped;
        }

        /// <summary>Localization key for a roster result surfaced on this screen.</summary>
        public static string ErrorKey(CharacterRosterResult result)
        {
            switch (result)
            {
                case CharacterRosterResult.RosterFull: return "ui.character_create.error.roster_full";
                case CharacterRosterResult.InvalidName: return "ui.character_create.error.invalid_name";
                case CharacterRosterResult.InvalidClass: return "ui.character_create.error.invalid_class";
                case CharacterRosterResult.IoError: return "ui.character_create.error.io_error";
                default: return "ui.character_create.error.unknown";
            }
        }

        // ---- lifecycle ----

        private void Start()
        {
            EnterScreen();

            if (previousButton != null) previousButton.onClick.AddListener(() => CycleClass(-1));
            if (nextButton != null) nextButton.onClick.AddListener(() => CycleClass(+1));
            if (createButton != null) createButton.onClick.AddListener(ConfirmCreate);
            if (backButton != null) backButton.onClick.AddListener(GoBack);

            if (preview != null)
            {
                preview.Initialize(catalog);
            }

            ApplyTexts();
            UiTextSource.LocaleTextsChanged += ApplyTexts;

            // Screen entry: the first class idles - deliberately no select flourish yet.
            SetSelectedIndex(0, playFlourish: false);

            if (Roster.IsFull)
            {
                // Normally unreachable (the roster gates entry), but a stale scene load or QA
                // jump must never end in a create that cannot succeed.
                ShowStatus(ErrorKey(CharacterRosterResult.RosterFull));
                if (createButton != null)
                {
                    createButton.interactable = false;
                }
            }
        }

        private void OnDestroy()
        {
            UiTextSource.LocaleTextsChanged -= ApplyTexts;
        }

        /// <summary>
        /// Screen-entry contract, split from Start for EditMode tests: browsing the creation
        /// screen must never keep a previous gameplay session's character active.
        /// </summary>
        public void EnterScreen()
        {
            ActiveCharacter.Deactivate();
            ShowStatus(null);
        }

        private void Update()
        {
            if (departing)
            {
                return; // in-flight transition: no carousel input, no cancel
            }

            Keyboard keyboard = Keyboard.current;
            Gamepad gamepad = Gamepad.current;

            // Carousel: arrow keys / A-D / D-Pad. Ignored while the name field is being typed
            // in, so "a"/"d" (and arrow cursor moves) edit the name instead of flipping class.
            bool typingName = nameInput != null && nameInput.isFocused;
            if (!typingName)
            {
                bool previousPressed = (keyboard != null && (keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame))
                    || (gamepad != null && gamepad.dpad.left.wasPressedThisFrame);
                bool nextPressed = (keyboard != null && (keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame))
                    || (gamepad != null && gamepad.dpad.right.wasPressedThisFrame);
                if (previousPressed)
                {
                    CycleClass(-1);
                }
                else if (nextPressed)
                {
                    CycleClass(+1);
                }
            }

            bool cancelPressed = (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                || (gamepad != null && gamepad.buttonEast.wasPressedThisFrame);
            if (cancelPressed)
            {
                GoBack();
            }
        }

        // ---- class carousel (never creates anything) ----

        /// <summary>Cycles the class selection by <paramref name="delta"/> with wrap-around. Browsing never creates or saves.</summary>
        public void CycleClass(int delta)
        {
            if (OptionCount <= 0 || departing)
            {
                return;
            }
            int next = WrapIndex(selectedIndex + delta, OptionCount);
            if (next == selectedIndex)
            {
                return; // single-entry catalog or no-op: never re-trigger the flourish
            }
            SetSelectedIndex(next, playFlourish: true);
        }

        private void SetSelectedIndex(int index, bool playFlourish)
        {
            selectedIndex = WrapIndex(index, Mathf.Max(1, OptionCount));
            if (preview != null)
            {
                preview.Select(selectedIndex, playFlourish);
            }
            RefreshClassTexts();
        }

        // ---- create ----

        /// <summary>
        /// Create button: runs the one-time creation, then departs on success. After a
        /// success the screen is create-locked - further presses only retry the departure,
        /// so a double click or a refused transition can never lead to a duplicate character.
        /// </summary>
        public void ConfirmCreate()
        {
            if (departing)
            {
                return; // transition already in flight (double click lands here)
            }
            if (TryCreate(nameInput != null ? nameInput.text : null) == CharacterRosterResult.Success)
            {
                DepartToRoster();
            }
        }

        /// <summary>
        /// The ONLY path that creates a character, and at most once per screen visit
        /// (idempotent: once created, further calls report Success without touching disk).
        /// Validation failures show a localized error and keep the screen and every input
        /// exactly as they were. A success stages the roster's one-shot auto-select -
        /// deliberately NOT activation: Play on the roster still validates and activates.
        /// Public split from ConfirmCreate so EditMode tests cover the contract directly.
        /// </summary>
        public CharacterRosterResult TryCreate(string enteredName)
        {
            if (createdCharacterId != null)
            {
                return CharacterRosterResult.Success; // create-locked: never a second character
            }

            CharacterRosterResult result = Roster.CreateCharacter(enteredName, SelectedClassKey, out string characterId);
            if (result != CharacterRosterResult.Success)
            {
                ShowStatus(ErrorKey(result)); // screen and inputs stay untouched for a fix-up
                return result;
            }

            createdCharacterId = characterId;
            CharacterRosterNavigation.SetPendingSelection(characterId);
            ShowStatus(null);
            return result;
        }

        // ---- back ----

        /// <summary>Back to the roster. Creates and modifies nothing - pure navigation.</summary>
        public void GoBack()
        {
            if (departing)
            {
                return;
            }
            DepartToRoster();
        }

        private void DepartToRoster()
        {
            if (!Application.isPlaying)
            {
                return; // EditMode (tests): the creation contract above is the testable part
            }
            if (LoadingTransition.IsTransitioning)
            {
                return;
            }
            departing = true;
            if (!LoadingTransition.BeginTransition(rosterSceneName))
            {
                // Refused start: stay on this screen, fully recoverable. With a character
                // already created, the next Create press retries ONLY this departure.
                departing = false;
                ShowStatus("ui.character_create.error.transition_failed");
            }
        }

        // ---- presentation ----

        private void ShowStatus(string localizationKey)
        {
            statusLocalizationKey = localizationKey;
            if (statusText != null)
            {
                statusText.text = string.IsNullOrEmpty(localizationKey) ? "" : UiTextSource.Get(localizationKey);
            }
        }

        private void ApplyTexts()
        {
            if (titleText != null) titleText.text = UiTextSource.Get("ui.character_create.title");
            if (selectClassText != null) selectClassText.text = UiTextSource.Get("ui.character_create.select_class");
            if (namePlaceholder != null) namePlaceholder.text = UiTextSource.Get("ui.character_create.name");
            if (previousLabel != null) previousLabel.text = UiTextSource.Get("ui.character_create.previous");
            if (nextLabel != null) nextLabel.text = UiTextSource.Get("ui.character_create.next");
            if (createLabel != null) createLabel.text = UiTextSource.Get("ui.character_create.create");
            if (backLabel != null) backLabel.text = UiTextSource.Get("ui.character_create.back");
            // The class name/desc and the preview placeholder embed localized fragments, and a
            // pending status line must re-render in the new locale too. The typed character
            // name is user input and is never rewritten.
            RefreshClassTexts();
            if (statusText != null)
            {
                statusText.text = string.IsNullOrEmpty(statusLocalizationKey)
                    ? ""
                    : UiTextSource.Get(statusLocalizationKey);
            }
        }

        private void RefreshClassTexts()
        {
            CharacterCreateClassCatalog.Entry entry =
                catalog != null && selectedIndex >= 0 && selectedIndex < catalog.Entries.Count
                    ? catalog.Entries[selectedIndex]
                    : null;

            if (classNameText != null)
            {
                classNameText.text = entry != null && entry.classData != null
                    ? UiTextSource.Get(entry.classData.ClassNameKey)
                    : "";
            }
            if (classDescText != null)
            {
                classDescText.text = entry != null && entry.classData != null
                    ? UiTextSource.Get(entry.classData.ClassDescKey)
                    : "";
            }
            if (previewUnavailableText != null)
            {
                bool hasPreview = preview != null && preview.HasPreview(selectedIndex);
                previewUnavailableText.gameObject.SetActive(!hasPreview);
                if (!hasPreview)
                {
                    previewUnavailableText.text = UiTextSource.Get("ui.character_create.preview_unavailable");
                }
            }
        }
    }
}
