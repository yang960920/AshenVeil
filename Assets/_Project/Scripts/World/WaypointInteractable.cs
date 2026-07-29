using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using AshenVeil.Cameras;
using AshenVeil.Combat;
using AshenVeil.Player;
using AshenVeil.UI;

namespace AshenVeil.World
{
    /// <summary>
    /// A fast-travel waypoint node (owner request 2026-07-29) - deliberately NOT a ScenePortal:
    /// standing in the trigger and pressing E opens the WaypointSelectUI destination list instead
    /// of travelling anywhere, and nothing happens on touch. First physical arrival in the trigger
    /// discovers (unlocks) the waypoint. On scene load it consumes a matching one-shot
    /// WaypointTravel arrival request and places the player at its serialized ArrivalPoint
    /// (outside the trigger, so arrival never re-interacts by itself).
    /// Follows the TownHealer interaction contract: InteractionZones Enter/Exit pairing balanced
    /// across trigger exit AND disable/scene unload (BUG-004), and the timeScale-0 modal guard
    /// (BUG-007).
    /// Attach to: a GameObject with a trigger Collider2D (Town_Waypoint / Waypoint_Dungeon01_R*,
    /// created by AshenVeil > Setup > Build Waypoint System).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class WaypointInteractable : MonoBehaviour
    {
        [Tooltip("This node's waypoint definition. Assign the matching WaypointData asset (wired by Build Waypoint System).")]
        [SerializeField] private WaypointData waypoint;

        [Tooltip("Where arriving players are placed. Must sit OUTSIDE this node's trigger so an arrival cannot immediately re-open the list. Wired by Build Waypoint System (the ArrivalPoint child).")]
        [SerializeField] private Transform arrivalPoint;

        [Tooltip("Destination list opened by E. When null, the scene is searched once on first use.")]
        [SerializeField] private WaypointSelectUI selectUi;

        // Live nodes in the loaded scene, so same-scene travel can resolve a destination node
        // without any per-frame Find. Cleared naturally by OnDisable on scene unload.
        private static readonly List<WaypointInteractable> active = new List<WaypointInteractable>();

        private Health playerHealth;
        private bool playerInRange;
        private bool zoneRegistered;
        private bool uiSearched;

        /// <summary>This node's waypoint definition.</summary>
        public WaypointData Waypoint => waypoint;

        /// <summary>World position arriving players are placed at (falls back to the node itself).</summary>
        public Vector2 ArrivalPosition => arrivalPoint != null ? (Vector2)arrivalPoint.position : (Vector2)transform.position;

        /// <summary>The node for the given waypoint id in the LOADED scene, or null.</summary>
        public static WaypointInteractable FindActive(string waypointId)
        {
            if (string.IsNullOrEmpty(waypointId))
            {
                return null;
            }
            for (int i = 0; i < active.Count; i++)
            {
                WaypointInteractable node = active[i];
                if (node != null && node.waypoint != null && node.waypoint.WaypointId == waypointId)
                {
                    return node;
                }
            }
            return null;
        }

        // Statics survive Play sessions when domain reload is disabled; reset like the other
        // world-state statics (OnDisable normally empties this, but never trust a leftover).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            active.Clear();
        }

        private void OnEnable()
        {
            active.Add(this);
        }

        private void Start()
        {
            // Cross-scene arrival: consume the one-shot request that matches this node exactly
            // once and place the player before the first rendered frame. Runs in Start so the
            // player object certainly exists; ClassSelectUI's deferred portal restore (first
            // Update) never moves the player, so the order between them does not matter.
            if (waypoint != null && WaypointTravel.TryConsumeArrivalFor(waypoint.WaypointId))
            {
                PlaceArrivingPlayer();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null)
            {
                return;
            }

            playerHealth = player.GetComponent<Health>();
            playerInRange = true;
            RegisterZone();

            // First physical arrival = discovery (Diablo-style waypoint activation). Repeats are
            // no-ops inside WaypointProgress, and the autosave picks the unlock up via OnChanged.
            if (waypoint != null)
            {
                WaypointProgress.Discover(waypoint.WaypointId);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerController>() == null)
            {
                return;
            }
            playerInRange = false;
            ReleaseZone();
        }

        // Scene unloads / disabling never fire OnTriggerExit2D, so the zone must be released
        // here too or the E-skill suppression would leak into the next scene (BUG-004).
        private void OnDisable()
        {
            active.Remove(this);
            ReleaseZone();
        }

        // The player prefab has two colliders (body + pickup trigger), so enter/exit can fire
        // more than once; the flag keeps the InteractionZones counter balanced regardless.
        private void RegisterZone()
        {
            if (!zoneRegistered)
            {
                zoneRegistered = true;
                InteractionZones.Enter();
            }
        }

        private void ReleaseZone()
        {
            if (zoneRegistered)
            {
                zoneRegistered = false;
                InteractionZones.Exit();
            }
        }

        private void Update()
        {
            // Paused (class select / demo end / an already-open waypoint list): a modal screen
            // must not let E interact underneath it. Mirrors ScenePortal/TownHealer (BUG-007).
            if (Time.timeScale == 0f)
            {
                return;
            }

            if (!playerInRange)
            {
                return;
            }

            // A corpse standing on a waypoint must not open the list mid-respawn-countdown.
            if (playerHealth != null && playerHealth.IsDead)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.eKey.wasPressedThisFrame)
            {
                OpenSelectUi();
            }
        }

        /// <summary>Resolves the list UI from the inspector field or a one-time scene search (TownHealer pattern).</summary>
        private WaypointSelectUI ResolveUi()
        {
            if (selectUi == null && !uiSearched)
            {
                uiSearched = true;
                selectUi = Object.FindFirstObjectByType<WaypointSelectUI>(FindObjectsInactive.Include);
            }
            return selectUi;
        }

        private void OpenSelectUi()
        {
            WaypointSelectUI ui = ResolveUi();
            if (ui == null)
            {
                Debug.LogWarning("WaypointInteractable found no WaypointSelectUI in the scene; the destination list cannot open.", this);
                return;
            }
            if (!ui.IsOpen)
            {
                ui.Open(this);
            }
        }

        /// <summary>
        /// Places the just-loaded player at this node's ArrivalPoint: Rigidbody2D position set
        /// with the velocity zeroed, transform synced for the first render, camera snapped so the
        /// follow never pans across the whole map.
        /// </summary>
        private void PlaceArrivingPlayer()
        {
            GameObject playerGo = GameObject.FindGameObjectWithTag("Player");
            if (playerGo == null)
            {
                Debug.LogError($"Waypoint arrival '{waypoint.WaypointId}': no GameObject tagged 'Player' in the scene; cannot place the player.", this);
                return;
            }
            TeleportPlayerTo(playerGo, ArrivalPosition);
        }

        /// <summary>
        /// Shared teleport used by cross-scene arrival and same-scene travel: Rigidbody2D.position
        /// + linearVelocity zero (Unity 6 API), transform set and physics-synced so the move is
        /// visible even while Time.timeScale is 0 under the travel overlay, camera snapped.
        /// </summary>
        public static void TeleportPlayerTo(GameObject playerGo, Vector2 destination)
        {
            var body = playerGo.GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
                body.position = destination;
            }
            playerGo.transform.position = destination;
            Physics2D.SyncTransforms();

            CameraFollow follow = Object.FindFirstObjectByType<CameraFollow>();
            if (follow != null)
            {
                follow.SnapTo(destination);
            }
        }
    }
}
