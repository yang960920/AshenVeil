using UnityEngine;
using UnityEngine.InputSystem;
using AshenVeil.Combat;
using AshenVeil.Player;

namespace AshenVeil.World
{
    /// <summary>
    /// A waystone/portal between scenes (Docs/12 2026-06-21). While the player overlaps the trigger,
    /// pressing the interact key (E) travels to <see cref="targetSceneName"/> through
    /// <see cref="SceneFlow.GoToScene"/> (which saves the run first and flags the destination to
    /// auto-restore). Set <see cref="walkInActivate"/> for touch-to-travel instead of a key press.
    /// Attach to: a GameObject with a trigger Collider2D (e.g. Waystone_To_Dungeon01, Portal_To_Town).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ScenePortal : MonoBehaviour
    {
        [Tooltip("Scene file name to load (must be listed in Build Settings). e.g. 02_Dungeon01_RuinedOutskirts or 01_Town.")]
        [SerializeField] private string targetSceneName = "";

        [Tooltip("When true the player travels on touch; when false they must press E while overlapping the trigger.")]
        [SerializeField] private bool walkInActivate = false;

        private bool playerInRange;
        private bool zoneRegistered;
        private Health playerHealth;

        /// <summary>Destination scene file name, for tests/tools.</summary>
        public string TargetSceneName => targetSceneName;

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
            if (walkInActivate && !PlayerIsDead())
            {
                Travel();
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

        private bool PlayerIsDead()
        {
            return playerHealth != null && playerHealth.IsDead;
        }

        private void Update()
        {
            // Paused (class select / demo end screens): a modal screen must not let E load a
            // scene underneath it. Mirrors SkillCaster / PlayerAttack / PotionFlask (BUG-007).
            if (Time.timeScale == 0f)
            {
                return;
            }

            if (walkInActivate || !playerInRange)
            {
                return;
            }

            // A corpse standing on a portal must not travel mid-respawn-countdown; the save
            // would capture the transient dead state.
            if (PlayerIsDead())
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.eKey.wasPressedThisFrame)
            {
                Travel();
            }
        }

        /// <summary>Saves and loads the target scene. Public so a future prompt UI / button can call it.</summary>
        public void Travel()
        {
            playerInRange = false; // guard against a second trigger firing before the scene unloads
            SceneFlow.GoToScene(targetSceneName);
        }
    }
}
