using UnityEngine;
using UnityEngine.InputSystem;
using AshenVeil.Combat;
using AshenVeil.Player;

namespace AshenVeil.World
{
    /// <summary>
    /// Town rest point / healer (Emberkeeper). While the player overlaps the trigger, pressing the
    /// interact key (E) fully restores health, refills every potion charge (PotionFlask.RefillAll), and
    /// queues a runtime-only dungeon-field regenerate (DungeonResetRequest) that the combat scene's
    /// MapResetService consumes on the next entry - the town-NPC re-fight loop (Docs/12 2026-06-20/06-21).
    /// It deliberately does NOT touch DungeonProgress, so resting never resets boss-clear or open-gate
    /// state (permanent progression). Town and combat are separate scenes, so this never references a
    /// combat-scene object directly - the request is handed off through the static DungeonResetRequest.
    /// Attach to: a GameObject with a trigger Collider2D (e.g. Emberkeeper / TownHealer).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class TownHealer : MonoBehaviour
    {
        [Tooltip("When true the player is healed on touch; when false they must press E while overlapping the trigger.")]
        [SerializeField] private bool walkInActivate = false;

        [Tooltip("Field id requested for regeneration; must match the combat MapResetService.fieldId (e.g. dungeon01).")]
        [SerializeField] private string dungeonFieldId = "dungeon01";

        private Health playerHealth;
        private PotionFlask playerFlask;
        private bool playerInRange;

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
            if (walkInActivate)
            {
                Rest();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerController>() == null)
            {
                return;
            }
            playerInRange = false;
        }

        private void Update()
        {
            if (walkInActivate || !playerInRange)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.eKey.wasPressedThisFrame)
            {
                Rest();
            }
        }

        /// <summary>
        /// Full heal + potion refill + queue a dungeon-field regenerate for the next combat entry.
        /// Public so a future prompt UI / button can call it. Never resets DungeonProgress, so the
        /// permanent boss-clear / gate state is untouched - only the volatile field is regenerated.
        /// </summary>
        public void Rest()
        {
            if (playerHealth != null)
            {
                playerHealth.HealFull();
            }
            if (playerFlask != null)
            {
                playerFlask.RefillAll();
            }
            DungeonResetRequest.Request(dungeonFieldId);
        }
    }
}
