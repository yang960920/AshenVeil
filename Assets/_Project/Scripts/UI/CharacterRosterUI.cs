using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using AshenVeil.Save;
using AshenVeil.World;

namespace AshenVeil.UI
{
    /// <summary>
    /// Pure view model of one roster slot - built by
    /// <see cref="CharacterRosterUI.BuildSlotModels"/> so EditMode tests cover the slot logic
    /// without a scene: always exactly 3 slots, empty slots invite creation, corrupt saves are
    /// flagged (selectable for deletion, never startable).
    /// </summary>
    public class RosterSlotModel
    {
        public bool occupied;
        public bool corrupt;
        public string characterId = "";
        public string displayName = "";
        public string classKey = "";
        public int level = 1;
        public string lastSceneName = "";
    }

    /// <summary>
    /// Character roster screen (owner request 2026-07-29, slice 2; wired into the main flow
    /// in slice 3): lists up to 3 characters over the crossfade video background, lets the
    /// player select / delete (with confirmation) / import the legacy single save (with a
    /// name prompt), create a new character (00_CharacterCreate through 99_Loading), and
    /// start the selected character. Reached from the main menu's Start Game since slice 3.
    ///
    /// Activation contract: clicking a slot only SELECTS it; <see cref="ActiveCharacter"/> is
    /// activated exclusively inside the Play confirmation, after the save re-validates - and a
    /// failed departure deactivates again and stays on this screen. Corrupt saves can be
    /// selected (so they can be deleted) but never activated or started. The Create button
    /// raises <see cref="CreateRequested"/> (kept for existing subscribers) and departs to the
    /// creation scene; a returning create stages its new id in CharacterRosterNavigation,
    /// which is consumed exactly once to auto-SELECT (never activate) the new slot. All
    /// strings come from UiTextSource; errors surface as localized ui.character_roster.error.*
    /// texts mapped from CharacterRosterResult codes.
    /// Attach to: the CharacterRosterPanel object in 00_CharacterRoster
    /// (created by AshenVeil > Setup > Build Character Roster Scene).
    /// </summary>
    public class CharacterRosterUI : MonoBehaviour
    {
        /// <summary>Always exactly this many slots on screen (the demo character cap).</summary>
        public const int SlotCount = CharacterRoster.MaxCharacters;

        [Tooltip("Id-to-asset registry used to build the production CharacterRoster. Assign SaveRegistry.asset.")]
        [SerializeField] private SaveRegistry registry;

        [Tooltip("Screen title, filled from ui.character_roster.title.")]
        [SerializeField] private TMP_Text titleText;

        [Tooltip("One button per slot, top to bottom. Wired by Build Character Roster Scene.")]
        [SerializeField] private Button[] slotButtons = new Button[SlotCount];

        [Tooltip("Each slot's frame Image; the selected slot glows ember/brass.")]
        [SerializeField] private Image[] slotFrames = new Image[SlotCount];

        [Tooltip("Each slot's name line.")]
        [SerializeField] private TMP_Text[] slotNameLabels = new TMP_Text[SlotCount];

        [Tooltip("Each slot's class line (localized class name).")]
        [SerializeField] private TMP_Text[] slotClassLabels = new TMP_Text[SlotCount];

        [Tooltip("Each slot's info line (level, last location, or the corrupt-save warning).")]
        [SerializeField] private TMP_Text[] slotInfoLabels = new TMP_Text[SlotCount];

        [Tooltip("Start Game button (bottom center).")]
        [SerializeField] private Button playButton;
        [SerializeField] private TMP_Text playLabel;

        [Tooltip("Back button (bottom center) - returns to the main menu through the loading transition.")]
        [SerializeField] private Button backButton;
        [SerializeField] private TMP_Text backLabel;

        [Tooltip("Create button - raises CreateRequested only; the creation screen is a later slice.")]
        [SerializeField] private Button createButton;
        [SerializeField] private TMP_Text createLabel;

        [Tooltip("Delete button - opens the confirmation panel for the selected character.")]
        [SerializeField] private Button deleteButton;
        [SerializeField] private TMP_Text deleteLabel;

        [Tooltip("Import button - offers the legacy single save as a new character.")]
        [SerializeField] private Button importButton;
        [SerializeField] private TMP_Text importLabel;

        [Tooltip("Status/error line, filled from ui.character_roster.error.* keys.")]
        [SerializeField] private TMP_Text statusText;

        [Tooltip("Delete confirmation modal root. Starts hidden.")]
        [SerializeField] private GameObject deleteConfirmPanel;
        [SerializeField] private TMP_Text deleteConfirmText;
        [SerializeField] private Button deleteConfirmButton;
        [SerializeField] private TMP_Text deleteConfirmLabel;
        [SerializeField] private Button deleteCancelButton;
        [SerializeField] private TMP_Text deleteCancelLabel;

        [Tooltip("Legacy import modal root (name prompt + class/level info). Starts hidden.")]
        [SerializeField] private GameObject importPanel;
        [SerializeField] private TMP_Text importPromptText;
        [SerializeField] private TMP_Text importInfoText;
        [SerializeField] private TMP_InputField importNameInput;
        [SerializeField] private Button importConfirmButton;
        [SerializeField] private TMP_Text importConfirmLabel;
        [SerializeField] private Button importCancelButton;
        [SerializeField] private TMP_Text importCancelLabel;

        [Tooltip("Attach point for the character preview image (feet-anchored). The world-side preview renders into a RawImage under this root.")]
        [SerializeField] private RectTransform characterPreviewRoot;

        [Tooltip("World-side preview of the selected character's class (southwest-facing idle). Optional; without it the list works text-only.")]
        [SerializeField] private CharacterRosterPreview characterPreview;

        [Tooltip("Loading overlay connection point (LoadingScreen prefab instance). Optional in this slice; scene departures ride 99_Loading regardless.")]
        [SerializeField] private LoadingScreenView loadingOverlay;

        [Tooltip("Scene started by Play. Rides SceneFlow/99_Loading; Town's ClassSelectUI auto-restores the active character.")]
        [SerializeField] private string townSceneName = "01_Town";

        [Tooltip("Scene the Back button returns to (plain non-portal loading transition).")]
        [SerializeField] private string mainMenuSceneName = "00_MainMenu";

        [Tooltip("Scene the Create button / empty slots open (plain non-portal loading transition). Slice 3, 2026-07-29.")]
        [SerializeField] private string createSceneName = "00_CharacterCreate";

        private static readonly Color SlotFrameNormal = new Color(0.42f, 0.32f, 0.2f, 1f);   // ash-brass
        private static readonly Color SlotFrameSelected = new Color(0.92f, 0.55f, 0.18f, 1f); // ember

        /// <summary>Raised by the Create button / empty slots. The (later) creation screen subscribes here.</summary>
        public event Action CreateRequested;

        private CharacterRoster roster;
        private List<RosterSlotModel> models = new List<RosterSlotModel>();
        private int selectedIndex = -1;
        private bool departing;
        private string statusLocalizationKey;
        private LegacyImportCandidate pendingImportCandidate;

        /// <summary>Currently selected slot index, or -1. Selection alone never activates a character.</summary>
        public int SelectedIndex => selectedIndex;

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

        // ---- pure slot logic (EditMode-tested) ----

        /// <summary>
        /// Builds exactly <see cref="SlotCount"/> slot models from the roster listing:
        /// occupied entries carry their metadata and a corrupt flag from the validator;
        /// the remainder are empty (create) slots.
        /// </summary>
        public static List<RosterSlotModel> BuildSlotModels(
            IReadOnlyList<CharacterIndexEntry> characters,
            Func<string, CharacterRosterResult> validateSave)
        {
            var result = new List<RosterSlotModel>(SlotCount);
            for (int i = 0; i < SlotCount; i++)
            {
                CharacterIndexEntry entry = characters != null && i < characters.Count ? characters[i] : null;
                if (entry == null)
                {
                    result.Add(new RosterSlotModel { occupied = false });
                    continue;
                }
                CharacterRosterResult validation = validateSave != null
                    ? validateSave(entry.characterId)
                    : CharacterRosterResult.Success;
                result.Add(new RosterSlotModel
                {
                    occupied = true,
                    corrupt = validation != CharacterRosterResult.Success,
                    characterId = entry.characterId,
                    displayName = entry.displayName,
                    classKey = entry.classKey,
                    level = entry.level,
                    lastSceneName = entry.lastSceneName,
                });
            }
            return result;
        }

        /// <summary>Localization key for a roster result shown to the player.</summary>
        public static string ErrorKey(CharacterRosterResult result)
        {
            switch (result)
            {
                case CharacterRosterResult.RosterFull: return "ui.character_roster.error.roster_full";
                case CharacterRosterResult.InvalidName: return "ui.character_roster.error.invalid_name";
                case CharacterRosterResult.InvalidClass: return "ui.character_roster.error.invalid_class";
                case CharacterRosterResult.SaveDataInvalid: return "ui.character_roster.error.save_data_invalid";
                case CharacterRosterResult.DuplicateImport: return "ui.character_roster.error.duplicate_import";
                case CharacterRosterResult.NothingToImport: return "ui.character_roster.error.nothing_to_import";
                case CharacterRosterResult.IoError: return "ui.character_roster.error.io_error";
                default: return "ui.character_roster.error.unknown_character";
            }
        }

        /// <summary>Localization key of a scene's player-facing region name.</summary>
        public static string LocationKey(string sceneName)
        {
            switch (sceneName)
            {
                case "01_Town": return "ui.waypoint.town";
                case "02_Dungeon01_RuinedOutskirts": return "ui.character_roster.location.dungeon01";
                default: return "ui.character_roster.location.unknown";
            }
        }

        // ---- lifecycle ----

        private void Start()
        {
            // Entering the roster is a browsing state. No previous gameplay session may keep
            // redirecting the legacy SaveSystem until Play explicitly validates and activates
            // a selected character again.
            ActiveCharacter.Deactivate();
            ApplyTexts();
            UiTextSource.LocaleTextsChanged += ApplyTexts;

            for (int i = 0; i < slotButtons.Length; i++)
            {
                int slot = i;
                if (slotButtons[i] != null)
                {
                    slotButtons[i].onClick.AddListener(() => OnSlotClicked(slot));
                }
            }
            if (playButton != null) playButton.onClick.AddListener(ConfirmPlay);
            if (backButton != null) backButton.onClick.AddListener(GoBack);
            if (createButton != null) createButton.onClick.AddListener(RequestCreate);
            if (deleteButton != null) deleteButton.onClick.AddListener(RequestDelete);
            if (importButton != null) importButton.onClick.AddListener(RequestImport);
            if (deleteConfirmButton != null) deleteConfirmButton.onClick.AddListener(ConfirmDelete);
            if (deleteCancelButton != null) deleteCancelButton.onClick.AddListener(CancelDelete);
            if (importConfirmButton != null) importConfirmButton.onClick.AddListener(ConfirmImport);
            if (importCancelButton != null) importCancelButton.onClick.AddListener(CancelImport);

            SetActiveSafe(deleteConfirmPanel, false);
            SetActiveSafe(importPanel, false);
            ShowStatus(null);
            RefreshList();
            // Returning from a successful create: highlight the new character exactly once.
            ApplyPendingSelection();
            // Otherwise open on the first character so the preview shows someone immediately
            // (owner request 2026-07-29). Selection only - Play still validates and activates.
            SelectFirstOccupiedIfNone();
        }

        private void OnDestroy()
        {
            UiTextSource.LocaleTextsChanged -= ApplyTexts;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            Gamepad gamepad = Gamepad.current;
            bool cancelPressed = (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                || (gamepad != null && gamepad.buttonEast.wasPressedThisFrame);
            if (!cancelPressed)
            {
                return;
            }

            // Escape closes an open modal first; with none open it backs out to the main menu.
            if (deleteConfirmPanel != null && deleteConfirmPanel.activeSelf)
            {
                CancelDelete();
            }
            else if (importPanel != null && importPanel.activeSelf)
            {
                CancelImport();
            }
            else
            {
                GoBack();
            }
        }

        // ---- list ----

        /// <summary>Rebuilds the slot models from the roster and redraws every widget.</summary>
        public void RefreshList()
        {
            models = BuildSlotModels(Roster.Characters, id => Roster.ValidateCharacterSave(id));
            if (selectedIndex >= 0 && (selectedIndex >= models.Count || !models[selectedIndex].occupied))
            {
                selectedIndex = -1;
            }
            RefreshSlotWidgets();
            RefreshButtons();
            UpdatePreview();
        }

        /// <summary>
        /// Selects the first occupied slot when nothing is selected yet (screen entry with
        /// existing characters), so the preview shows a character immediately. Selection
        /// only - ActiveCharacter is never touched here.
        /// </summary>
        public void SelectFirstOccupiedIfNone()
        {
            if (selectedIndex >= 0)
            {
                return;
            }
            for (int i = 0; i < models.Count; i++)
            {
                if (models[i].occupied)
                {
                    SelectSlot(i);
                    return;
                }
            }
        }

        private void RefreshSlotWidgets()
        {
            for (int i = 0; i < SlotCount; i++)
            {
                RosterSlotModel model = i < models.Count ? models[i] : null;
                bool occupied = model != null && model.occupied;

                SetText(slotNameLabels, i, occupied ? model.displayName : UiTextSource.Get("ui.character_roster.empty_slot"));
                SetText(slotClassLabels, i, occupied ? UiTextSource.Get(model.classKey) : "");
                if (!occupied)
                {
                    SetText(slotInfoLabels, i, "");
                }
                else if (model.corrupt)
                {
                    SetText(slotInfoLabels, i, UiTextSource.Get("ui.character_roster.corrupt_save"));
                }
                else
                {
                    SetText(slotInfoLabels, i,
                        $"{UiTextSource.Get("ui.character_roster.level")}{model.level}   " +
                        $"{UiTextSource.Get("ui.character_roster.last_location")}{UiTextSource.Get(LocationKey(model.lastSceneName))}");
                }

                if (slotFrames != null && i < slotFrames.Length && slotFrames[i] != null)
                {
                    slotFrames[i].color = i == selectedIndex ? SlotFrameSelected : SlotFrameNormal;
                }
            }
        }

        private void RefreshButtons()
        {
            RosterSlotModel selected = SelectedModel();
            if (playButton != null)
            {
                playButton.interactable = selected != null && selected.occupied && !selected.corrupt;
            }
            if (deleteButton != null)
            {
                deleteButton.interactable = selected != null && selected.occupied;
            }
            if (createButton != null)
            {
                createButton.interactable = !Roster.IsFull;
            }
            if (importButton != null)
            {
                importButton.interactable = Roster.GetLegacyImportCandidate(out _) == CharacterRosterResult.Success;
            }
        }

        private RosterSlotModel SelectedModel()
        {
            return selectedIndex >= 0 && selectedIndex < models.Count ? models[selectedIndex] : null;
        }

        // ---- selection (never activates) ----

        private void OnSlotClicked(int slot)
        {
            if (slot < 0 || slot >= models.Count)
            {
                return;
            }
            if (!models[slot].occupied)
            {
                RequestCreate(); // empty slots invite creation
                return;
            }
            SelectSlot(slot);
        }

        /// <summary>
        /// Selects an occupied slot (corrupt ones included, so they can still be deleted).
        /// Selection NEVER touches ActiveCharacter - only the Play confirmation does.
        /// </summary>
        public void SelectSlot(int slot)
        {
            if (slot < 0 || slot >= models.Count || !models[slot].occupied)
            {
                return;
            }
            selectedIndex = slot;
            ShowStatus(null);
            RefreshSlotWidgets();
            RefreshButtons();
            UpdatePreview();
        }

        /// <summary>Shows the selected slot's class in the world-side preview (hidden when nothing is selected).</summary>
        private void UpdatePreview()
        {
            if (characterPreview == null)
            {
                return;
            }
            RosterSlotModel selected = SelectedModel();
            characterPreview.ShowClass(selected != null && selected.occupied ? selected.classKey : null);
        }

        // ---- play ----

        /// <summary>
        /// Re-validates the selected save and activates the character. False (with the session
        /// deactivated and a localized error shown) on any failure; corrupt saves never pass.
        /// Public split from ConfirmPlay so tests cover activation without a scene load.
        /// </summary>
        public bool TryActivateSelected()
        {
            RosterSlotModel selected = SelectedModel();
            if (selected == null || !selected.occupied || selected.corrupt)
            {
                ActiveCharacter.Deactivate();
                if (selected != null && selected.corrupt)
                {
                    ShowStatus(ErrorKey(CharacterRosterResult.SaveDataInvalid));
                }
                return false;
            }

            CharacterRosterResult validation = Roster.ValidateCharacterSave(selected.characterId);
            if (validation != CharacterRosterResult.Success)
            {
                ActiveCharacter.Deactivate();
                ShowStatus(ErrorKey(validation));
                RefreshList(); // the slot may have just turned corrupt
                return false;
            }

            if (!ActiveCharacter.Activate(selected.characterId, Roster))
            {
                ActiveCharacter.Deactivate();
                ShowStatus("ui.character_roster.error.activate_failed");
                return false;
            }
            return true;
        }

        /// <summary>Play: activate the validated selection, then ride SceneFlow/99_Loading into town.</summary>
        public void ConfirmPlay()
        {
            if (departing || !TryActivateSelected())
            {
                return;
            }

            departing = true;
            // Portal-style departure on purpose: EnteredViaPortal makes Town's ClassSelectUI
            // auto-restore the (now character-scoped) save instead of showing class select.
            SceneFlow.GoToScene(townSceneName);
            if (!LoadingTransition.IsTransitioning)
            {
                // The transition refused to start: stay on this screen with no active session.
                departing = false;
                ActiveCharacter.Deactivate();
                ShowStatus("ui.character_roster.error.activate_failed");
            }
        }

        /// <summary>Back to the main menu (non-portal loading transition, like the menu itself).</summary>
        public void GoBack()
        {
            if (departing || LoadingTransition.IsTransitioning)
            {
                return;
            }
            ActiveCharacter.Deactivate();
            departing = true;
            if (!LoadingTransition.BeginTransition(mainMenuSceneName))
            {
                departing = false;
            }
        }

        // ---- create ----

        /// <summary>
        /// Consumes a pending one-shot selection staged by the creation screen
        /// (CharacterRosterNavigation) and SELECTS the matching slot. Selection only - the
        /// character is never activated here; Play still validates and activates. An id that
        /// no longer matches a listed slot is silently dropped (the one-shot is consumed
        /// either way, so a stale id can never re-select on a later visit).
        /// </summary>
        public void ApplyPendingSelection()
        {
            string pendingId = CharacterRosterNavigation.ConsumePendingSelection();
            if (string.IsNullOrEmpty(pendingId))
            {
                return;
            }
            for (int i = 0; i < models.Count; i++)
            {
                if (models[i].occupied && models[i].characterId == pendingId)
                {
                    SelectSlot(i);
                    return;
                }
            }
        }

        /// <summary>
        /// Create button / empty slots: raises <see cref="CreateRequested"/> (kept for
        /// existing subscribers), then departs to the creation scene through 99_Loading.
        /// Guarded like every other departure so double clicks can never start two
        /// transitions. Slice 3, 2026-07-29.
        /// </summary>
        public void RequestCreate()
        {
            if (Roster.IsFull)
            {
                ShowStatus(ErrorKey(CharacterRosterResult.RosterFull));
                return;
            }
            CreateRequested?.Invoke();

            if (!Application.isPlaying)
            {
                return; // EditMode (tests): the event contract above is the testable part
            }
            if (departing || LoadingTransition.IsTransitioning)
            {
                return;
            }
            departing = true;
            if (!LoadingTransition.BeginTransition(createSceneName))
            {
                departing = false;
            }
        }

        // ---- delete ----

        /// <summary>Opens the delete confirmation for the selected character. Nothing is removed yet.</summary>
        public void RequestDelete()
        {
            RosterSlotModel selected = SelectedModel();
            if (selected == null || !selected.occupied)
            {
                return;
            }
            RefreshDeleteConfirmText();
            SetActiveSafe(deleteConfirmPanel, true);
        }

        /// <summary>Confirms the deletion. Only a SUCCESSFUL delete removes the slot from the list.</summary>
        public void ConfirmDelete()
        {
            SetActiveSafe(deleteConfirmPanel, false);
            RosterSlotModel selected = SelectedModel();
            if (selected == null || !selected.occupied)
            {
                return;
            }

            CharacterRosterResult result = Roster.DeleteCharacter(selected.characterId);
            if (result == CharacterRosterResult.Success)
            {
                selectedIndex = -1;
                ShowStatus(null);
                RefreshList();
            }
            else
            {
                // Failure keeps the list AND the selection exactly as they were.
                ShowStatus(ErrorKey(result));
                RefreshList();
            }
        }

        /// <summary>Cancels the deletion - nothing was touched.</summary>
        public void CancelDelete()
        {
            SetActiveSafe(deleteConfirmPanel, false);
        }

        // ---- legacy import ----

        /// <summary>Opens the import modal when the legacy single save is a valid, fresh candidate.</summary>
        public void RequestImport()
        {
            CharacterRosterResult result = Roster.GetLegacyImportCandidate(out LegacyImportCandidate candidate);
            if (result != CharacterRosterResult.Success)
            {
                ShowStatus(ErrorKey(result));
                return;
            }
            pendingImportCandidate = candidate;
            RefreshImportInfoText();
            if (importNameInput != null)
            {
                importNameInput.text = "";
            }
            SetActiveSafe(importPanel, true);
        }

        /// <summary>Imports the legacy save under the entered name. The original file is never deleted.</summary>
        public void ConfirmImport()
        {
            string enteredName = importNameInput != null ? importNameInput.text : null;
            CharacterRosterResult result = Roster.ImportLegacySave(enteredName, out string characterId);
            if (result != CharacterRosterResult.Success)
            {
                ShowStatus(ErrorKey(result)); // panel stays open so the name can be fixed
                return;
            }

            SetActiveSafe(importPanel, false);
            pendingImportCandidate = null;
            ShowStatus(null);
            RefreshList();
            for (int i = 0; i < models.Count; i++)
            {
                if (models[i].occupied && models[i].characterId == characterId)
                {
                    SelectSlot(i);
                    break;
                }
            }
        }

        /// <summary>Closes the import modal without importing.</summary>
        public void CancelImport()
        {
            SetActiveSafe(importPanel, false);
            pendingImportCandidate = null;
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
            if (titleText != null) titleText.text = UiTextSource.Get("ui.character_roster.title");
            if (playLabel != null) playLabel.text = UiTextSource.Get("ui.character_roster.play");
            if (backLabel != null) backLabel.text = UiTextSource.Get("ui.character_roster.back");
            if (createLabel != null) createLabel.text = UiTextSource.Get("ui.character_roster.create");
            if (deleteLabel != null) deleteLabel.text = UiTextSource.Get("ui.character_roster.delete");
            if (importLabel != null) importLabel.text = UiTextSource.Get("ui.character_roster.import");
            if (deleteConfirmLabel != null) deleteConfirmLabel.text = UiTextSource.Get("ui.character_roster.confirm");
            if (deleteCancelLabel != null) deleteCancelLabel.text = UiTextSource.Get("ui.character_roster.cancel");
            if (importPromptText != null) importPromptText.text = UiTextSource.Get("ui.character_roster.import_name");
            if (importConfirmLabel != null) importConfirmLabel.text = UiTextSource.Get("ui.character_roster.confirm");
            if (importCancelLabel != null) importCancelLabel.text = UiTextSource.Get("ui.character_roster.cancel");
            // Slot lines embed localized fragments, so a locale change redraws them too.
            RefreshSlotWidgets();
            RefreshDeleteConfirmText();
            RefreshImportInfoText();
            if (statusText != null)
            {
                statusText.text = string.IsNullOrEmpty(statusLocalizationKey)
                    ? ""
                    : UiTextSource.Get(statusLocalizationKey);
            }
        }

        private void RefreshDeleteConfirmText()
        {
            RosterSlotModel selected = SelectedModel();
            if (deleteConfirmText != null && selected != null && selected.occupied)
            {
                deleteConfirmText.text =
                    $"{selected.displayName}\n{UiTextSource.Get("ui.character_roster.delete_confirm")}";
            }
        }

        private void RefreshImportInfoText()
        {
            if (importInfoText != null && pendingImportCandidate != null)
            {
                importInfoText.text = $"{UiTextSource.Get(pendingImportCandidate.classKey)}   " +
                    $"{UiTextSource.Get("ui.character_roster.level")}{pendingImportCandidate.level}";
            }
        }

        private static void SetText(TMP_Text[] labels, int index, string text)
        {
            if (labels != null && index < labels.Length && labels[index] != null)
            {
                labels[index].text = text;
            }
        }

        private static void SetActiveSafe(GameObject go, bool active)
        {
            if (go != null)
            {
                go.SetActive(active);
            }
        }
    }
}
