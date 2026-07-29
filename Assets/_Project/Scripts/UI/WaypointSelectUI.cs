using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using AshenVeil.World;

namespace AshenVeil.UI
{
    /// <summary>
    /// Waypoint destination list (owner request 2026-07-29), opened by pressing E at a
    /// WaypointInteractable - never by touch, and never travelling on the E that opened it.
    /// Modal: the game pauses (Time.timeScale 0, the class-select pause) while it is open, which
    /// also silences combat input and every ScenePortal/TownHealer/WaypointInteractable underneath
    /// (their shared BUG-007 guard). Mouse clicks, keyboard arrows + Enter/E, and gamepad
    /// stick/dpad + south-button all select; Escape / gamepad east closes.
    /// Rows come from the WaypointCatalog via WaypointTravelRules (data-driven for future
    /// dungeons): the current node is hidden, locked ones are shown disabled with the
    /// "Undiscovered" tag. Cross-scene travel rides the untouched SceneFlow/99_Loading pipeline
    /// with a one-shot WaypointTravel arrival request; same-scene travel shows the existing
    /// LoadingOverlay briefly and teleports without reloading the scene (enemy/boss/HP/inventory
    /// state survives).
    /// Attach to: the WaypointSelectPanel object under HUD_Canvas
    /// (created by AshenVeil > Setup > Build Waypoint System).
    /// </summary>
    public class WaypointSelectUI : MonoBehaviour
    {
        [Tooltip("Dim panel toggled by Open/Close. Starts hidden; the game is paused while it is visible.")]
        [SerializeField] private GameObject panelRoot;

        [Tooltip("Window title, filled from ui.waypoint.title.")]
        [SerializeField] private TMP_Text titleText;

        [Tooltip("Vertical container the destination rows are cloned into. Wired by Build Waypoint System.")]
        [SerializeField] private RectTransform rowContainer;

        [Tooltip("Inactive row button cloned once per destination (label child included). Wired by Build Waypoint System.")]
        [SerializeField] private Button rowTemplate;

        [Tooltip("Close button (also Escape / gamepad east).")]
        [SerializeField] private Button closeButton;

        [Tooltip("Close button label, filled from ui.waypoint.close.")]
        [SerializeField] private TMP_Text closeLabel;

        [Tooltip("All waypoints in the game. Assign WaypointCatalog.asset (wired by Build Waypoint System).")]
        [SerializeField] private WaypointCatalog catalog;

        [Tooltip("Loading overlay reused for same-scene travel (the LoadingOverlay instance under HUD_Canvas). Optional - without it same-scene travel is instant.")]
        [SerializeField] private LoadingScreenView loadingOverlay;

        [Tooltip("Seconds (unscaled) the same-scene travel overlay takes to fill. Presentation only; the teleport happens at 100%.")]
        [SerializeField] private float sameSceneOverlaySeconds = 0.5f;

        private readonly List<Button> spawnedRows = new List<Button>();
        private WaypointInteractable opener;
        private bool traveling;
        private int openedFrame = -1;
        private bool staleArrivalSwept;

        /// <summary>True while the destination list is on screen.</summary>
        public bool IsOpen => panelRoot != null && panelRoot.activeSelf;

        private void Start()
        {
            ApplyTexts();
            UiTextSource.LocaleTextsChanged += ApplyTexts;

            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Close);
            }
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
            if (rowTemplate != null)
            {
                rowTemplate.gameObject.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            UiTextSource.LocaleTextsChanged -= ApplyTexts;
        }

        private void ApplyTexts()
        {
            if (titleText != null)
            {
                titleText.text = UiTextSource.Get("ui.waypoint.title");
            }
            if (closeLabel != null)
            {
                closeLabel.text = UiTextSource.Get("ui.waypoint.close");
            }
        }

        /// <summary>Opens the destination list for the waypoint node the player pressed E at.</summary>
        public void Open(WaypointInteractable caller)
        {
            if (traveling || caller == null || caller.Waypoint == null)
            {
                return;
            }
            if (catalog == null)
            {
                Debug.LogError("WaypointSelectUI has no WaypointCatalog assigned; cannot list destinations.", this);
                return;
            }

            opener = caller;
            openedFrame = Time.frameCount; // the E press that opened the list must not also select
            BuildRows();

            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }
            Time.timeScale = 0f;
            SelectFirstRow();
        }

        /// <summary>Closes the list and unfreezes the game (no-op while a travel is running).</summary>
        public void Close()
        {
            if (traveling)
            {
                return;
            }
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
            opener = null;
            Time.timeScale = 1f;
        }

        private void Update()
        {
            // Stale-arrival sweep, once per scene: every WaypointInteractable.Start has run by the
            // first Update, so a still-pending arrival id matched nothing in this scene (bad id or
            // missing node) - clear it so it can never teleport a later, unrelated scene entry.
            if (!staleArrivalSwept)
            {
                staleArrivalSwept = true;
                if (WaypointTravel.HasPending)
                {
                    Debug.LogWarning($"Waypoint arrival '{WaypointTravel.PendingArrivalId}' matched no node in this scene; clearing the request.", this);
                    WaypointTravel.Clear();
                }
            }

            if (!IsOpen || traveling)
            {
                return;
            }

            // The frame that opened the list still holds the opening E press.
            if (Time.frameCount == openedFrame)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            Gamepad gamepad = Gamepad.current;

            // Escape / gamepad east = cancel. (Enter / gamepad south submit through the
            // InputSystemUIInputModule; arrows and stick move the selection the same way.)
            if ((keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                || (gamepad != null && gamepad.buttonEast.wasPressedThisFrame))
            {
                Close();
                return;
            }

            // E doubles as confirm on the highlighted row, matching the E that opened the list.
            if (keyboard != null && keyboard.eKey.wasPressedThisFrame && EventSystem.current != null)
            {
                GameObject selected = EventSystem.current.currentSelectedGameObject;
                if (selected != null && selected.activeInHierarchy)
                {
                    ExecuteEvents.Execute(selected, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
                }
            }
        }

        // ---- list construction ----

        private void BuildRows()
        {
            foreach (Button row in spawnedRows)
            {
                if (row != null)
                {
                    Destroy(row.gameObject);
                }
            }
            spawnedRows.Clear();

            if (rowTemplate == null || rowContainer == null)
            {
                Debug.LogError("WaypointSelectUI is missing its row template/container; the list will be empty.", this);
                return;
            }

            List<WaypointData> destinations = CollectDestinations();
            foreach (WaypointData destination in destinations)
            {
                Button row = Instantiate(rowTemplate, rowContainer);
                row.gameObject.SetActive(true);

                bool unlocked = WaypointProgress.IsUnlocked(destination);
                var label = row.GetComponentInChildren<TMP_Text>(true);
                if (label != null)
                {
                    string name = UiTextSource.Get(destination.DisplayNameKey);
                    label.text = unlocked ? name : $"{name}  ({UiTextSource.Get("ui.waypoint.locked")})";
                }

                row.interactable = unlocked;
                if (unlocked)
                {
                    WaypointData captured = destination;
                    row.onClick.AddListener(() => TravelTo(captured));
                }
                spawnedRows.Add(row);
            }

            WireNavigation();
        }

        /// <summary>Visible destinations for the opener, hub/town first, then by scene and depth order.</summary>
        private List<WaypointData> CollectDestinations()
        {
            var list = new List<WaypointData>();
            IReadOnlyList<WaypointData> all = catalog.Waypoints;
            for (int i = 0; i < all.Count; i++)
            {
                if (WaypointTravelRules.ShouldList(all[i], opener.Waypoint))
                {
                    list.Add(all[i]);
                }
            }
            list.Sort((a, b) =>
            {
                if (a.DefaultUnlocked != b.DefaultUnlocked)
                {
                    return a.DefaultUnlocked ? -1 : 1; // hub (town) rows first
                }
                int scene = string.CompareOrdinal(a.SceneName, b.SceneName);
                if (scene != 0)
                {
                    return scene; // grouped per dungeon
                }
                if (a.SortOrder != b.SortOrder)
                {
                    return a.SortOrder.CompareTo(b.SortOrder); // shallow -> deep
                }
                return string.CompareOrdinal(a.WaypointId, b.WaypointId);
            });
            return list;
        }

        /// <summary>Explicit vertical navigation over the interactable rows + Close, wrapping at both ends.</summary>
        private void WireNavigation()
        {
            var chain = new List<Button>();
            foreach (Button row in spawnedRows)
            {
                if (row.interactable)
                {
                    chain.Add(row);
                }
            }
            if (closeButton != null)
            {
                chain.Add(closeButton);
            }

            for (int i = 0; i < chain.Count; i++)
            {
                Button up = chain[(i - 1 + chain.Count) % chain.Count];
                Button down = chain[(i + 1) % chain.Count];
                chain[i].navigation = new Navigation
                {
                    mode = Navigation.Mode.Explicit,
                    selectOnUp = up,
                    selectOnDown = down,
                };
            }

            // Locked rows stay out of the keyboard/gamepad chain entirely.
            foreach (Button row in spawnedRows)
            {
                if (!row.interactable)
                {
                    row.navigation = new Navigation { mode = Navigation.Mode.None };
                }
            }
        }

        private void SelectFirstRow()
        {
            if (EventSystem.current == null)
            {
                return;
            }
            foreach (Button row in spawnedRows)
            {
                if (row.interactable)
                {
                    EventSystem.current.SetSelectedGameObject(row.gameObject);
                    return;
                }
            }
            if (closeButton != null)
            {
                EventSystem.current.SetSelectedGameObject(closeButton.gameObject);
            }
        }

        // ---- travel ----

        private void TravelTo(WaypointData destination)
        {
            if (traveling || opener == null || opener.Waypoint == null)
            {
                return;
            }
            if (!WaypointTravelRules.CanTravel(destination, opener.Waypoint.WaypointId))
            {
                return; // locked rows are non-interactable already; this is the belt to the braces
            }

            if (destination.SceneName == opener.Waypoint.SceneName)
            {
                TravelWithinScene(destination);
            }
            else
            {
                TravelToOtherScene(destination);
            }
        }

        /// <summary>
        /// Cross-scene: validate first (an invalid destination must not leave the scene), then a
        /// one-shot arrival request + the regular SceneFlow save-once/EnteredViaPortal/99_Loading
        /// ride. The destination node consumes the request and places the player.
        /// </summary>
        private void TravelToOtherScene(WaypointData destination)
        {
            if (LoadingTransition.IsTransitioning)
            {
                return;
            }
            if (!LoadingTransition.IsSceneLoadable(destination.SceneName))
            {
                Debug.LogError($"Waypoint '{destination.WaypointId}' points at scene '{destination.SceneName}', which is not loadable; staying put.", this);
                return; // list stays open; nothing moved
            }

            WaypointTravel.RequestArrival(destination.WaypointId);
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
            opener = null;
            Time.timeScale = 1f;
            SceneFlow.GoToScene(destination.SceneName);
        }

        /// <summary>
        /// Same-scene: no reload (enemy/boss/HP/inventory state must survive) - the loading
        /// overlay fills briefly on unscaled time, the player teleports to the destination's
        /// ArrivalPoint at 100%, and the game unfreezes.
        /// </summary>
        private void TravelWithinScene(WaypointData destination)
        {
            WaypointInteractable target = WaypointInteractable.FindActive(destination.WaypointId);
            if (target == null)
            {
                Debug.LogError($"Waypoint '{destination.WaypointId}' has no node in this scene; staying put.", this);
                return; // list stays open; nothing moved
            }
            StartCoroutine(SameSceneTravel(target));
        }

        private IEnumerator SameSceneTravel(WaypointInteractable target)
        {
            traveling = true;
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }

            // The game stays frozen (timeScale 0) under the overlay; everything below runs on
            // unscaled time, mirroring the class-select start overlay.
            if (loadingOverlay != null)
            {
                loadingOverlay.Show();
                loadingOverlay.SetProgress(0f);
                float duration = Mathf.Max(0.1f, sameSceneOverlaySeconds);
                float elapsed = 0f;
                while (elapsed < duration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    loadingOverlay.SetProgress(elapsed / duration);
                    yield return null;
                }
                loadingOverlay.SetProgress(1f);
            }
            else
            {
                Debug.LogWarning("WaypointSelectUI has no loading overlay wired; same-scene travel is instant.", this);
            }

            TeleportToNode(target);

            // The full bar stays visible for at least one rendered frame before the reveal.
            yield return null;

            if (loadingOverlay != null)
            {
                loadingOverlay.Hide();
            }
            opener = null;
            traveling = false;
            Time.timeScale = 1f;
        }

        private void TeleportToNode(WaypointInteractable target)
        {
            GameObject playerGo = GameObject.FindGameObjectWithTag("Player");
            if (playerGo == null)
            {
                Debug.LogError("Same-scene waypoint travel found no GameObject tagged 'Player'; nothing moved.", this);
                return;
            }
            WaypointInteractable.TeleportPlayerTo(playerGo, target.ArrivalPosition);
        }
    }
}
