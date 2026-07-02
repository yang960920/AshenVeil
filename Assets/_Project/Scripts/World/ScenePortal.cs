using UnityEngine;
using UnityEngine.InputSystem;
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
        [Tooltip("Scene file name to load (must be listed in Build Settings). e.g. 04_Test_Combat or 01_Town.")]
        [SerializeField] private string targetSceneName = "";

        [Tooltip("When true the player travels on touch; when false they must press E while overlapping the trigger.")]
        [SerializeField] private bool walkInActivate = false;

        private bool playerInRange;

        /// <summary>Destination scene file name, for tests/tools.</summary>
        public string TargetSceneName => targetSceneName;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerController>() == null)
            {
                return;
            }
            playerInRange = true;
            if (walkInActivate)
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
