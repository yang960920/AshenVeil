using UnityEngine;
using UnityEngine.InputSystem;
using AshenVeil.Combat;
using AshenVeil.Player;
using AshenVeil.UI;

namespace AshenVeil.World
{
    /// <summary>
    /// Town rest point / healer (Emberkeeper). While the player overlaps the trigger, pressing the
    /// interact key (E) opens the choice dialogue (<see cref="HealerDialogueUI"/>, owner decision
    /// 2026-07-03) instead of the old all-in-one rest: Rest &amp; Recover (full heal +
    /// PotionFlask.RefillAll), Reset the Dungeon (queues the runtime-only DungeonResetRequest that
    /// the combat scene's MapResetService consumes on the next entry), or Leave (nothing changes -
    /// cleared rooms stay cleared via DungeonFieldState). It deliberately never touches
    /// DungeonProgress, so no choice can reset boss-clear or open-gate state (permanent
    /// progression). Town and combat are separate scenes, so this never references a combat-scene
    /// object directly - the request is handed off through the static DungeonResetRequest.
    /// Attach to: a GameObject with a trigger Collider2D (e.g. Emberkeeper / TownHealer).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class TownHealer : MonoBehaviour
    {
        [Tooltip("When true the dialogue opens on touch; when false the player must press E while overlapping the trigger.")]
        [SerializeField] private bool walkInActivate = false;

        [Tooltip("Field id queued for regeneration; must match the combat MapResetService.fieldId (e.g. dungeon01).")]
        [SerializeField] private string dungeonFieldId = "dungeon01";

        [Tooltip("Choice dialogue opened by this healer. When null, the scene is searched once on first use; without one, E falls back to an instant heal.")]
        [SerializeField] private HealerDialogueUI dialogue;

        private Health playerHealth;
        private PotionFlask playerFlask;
        private bool playerInRange;
        private bool dialogueSearched;
        private bool zoneRegistered;

        private void OnTriggerEnter2D(Collider2D other)
        {
            PlayerController player = other.GetComponentInParent<PlayerController>();
            if (player == null)
            {
                return;
            }

            playerHealth = player.GetComponent<Health>();
            playerFlask = player.GetComponent<PotionFlask>();
            playerInRange = true;
            RegisterZone();
            if (walkInActivate)
            {
                OpenDialogue();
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

            // Walking away closes the dialogue; the field reference is enough (never opened = never resolved).
            if (dialogue != null && dialogue.IsOpen)
            {
                dialogue.Close();
            }
        }

        // Scene unloads / disabling never fire OnTriggerExit2D, so the zone must be released
        // here too or the E-skill suppression would leak into the next scene (BUG-004).
        private void OnDisable()
        {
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
            // Paused (class select / demo end screens): a modal screen must not let E open the
            // dialogue underneath it. Mirrors SkillCaster / PlayerAttack / PotionFlask (BUG-007).
            if (Time.timeScale == 0f)
            {
                return;
            }

            if (walkInActivate || !playerInRange)
            {
                return;
            }

            // A corpse cannot talk to the healer during the respawn countdown.
            if (playerHealth != null && playerHealth.IsDead)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.eKey.wasPressedThisFrame)
            {
                ToggleDialogue();
            }
        }

        /// <summary>Resolves the dialogue from the inspector field or a one-time scene search.</summary>
        private HealerDialogueUI ResolveDialogue()
        {
            if (dialogue == null && !dialogueSearched)
            {
                dialogueSearched = true;
                dialogue = Object.FindFirstObjectByType<HealerDialogueUI>(FindObjectsInactive.Include);
            }
            return dialogue;
        }

        private void ToggleDialogue()
        {
            HealerDialogueUI ui = ResolveDialogue();
            if (ui == null)
            {
                // No dialogue in the scene: keep the healer usable with the old instant heal
                // (deliberately WITHOUT the dungeon reset - that now requires the explicit choice).
                RestoreVitals();
                return;
            }

            if (ui.IsOpen)
            {
                ui.Close();
            }
            else
            {
                ui.Open(this);
            }
        }

        private void OpenDialogue()
        {
            HealerDialogueUI ui = ResolveDialogue();
            if (ui == null)
            {
                RestoreVitals();
                return;
            }
            if (!ui.IsOpen)
            {
                ui.Open(this);
            }
        }

        /// <summary>
        /// Full heal + potion refill - the dialogue's Rest choice. Never queues a dungeon reset
        /// and never touches DungeonProgress.
        /// </summary>
        public void RestoreVitals()
        {
            if (playerHealth != null)
            {
                playerHealth.HealFull();
            }
            if (playerFlask != null)
            {
                playerFlask.RefillAll();
            }
        }

        /// <summary>
        /// Queues the one-shot dungeon regenerate consumed by MapResetService on the next combat
        /// entry - the dialogue's Reset choice. Never resets DungeonProgress, so the permanent
        /// boss-clear / gate state is untouched; only the volatile field is regenerated.
        /// </summary>
        public void RequestDungeonReset()
        {
            DungeonResetRequest.Request(dungeonFieldId);
        }
    }
}
