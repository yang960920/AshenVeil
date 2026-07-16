using UnityEngine;
using AshenVeil.Core;
using AshenVeil.Player;

namespace AshenVeil.World
{
    /// <summary>
    /// Switches the AudioManager ambience while the player is inside this trigger, and back when
    /// they leave. One instance covers the combat scene's safe arrival space (tutorial field +
    /// entry corridor): inside = DungeonSafe, outside = Dungeon, so crossing into the room grid
    /// swaps the bed to the dungeon track and walking back re-enters the safe track
    /// (owner request 2026-07-14: the entry space is the ONLY safe zone for the ambience).
    /// Attach to: a GameObject with a trigger Collider2D covering the safe space
    /// (AmbienceZone_DungeonEntry in 02_Dungeon01_RuinedOutskirts).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class AmbienceZoneTrigger : MonoBehaviour
    {
        [Tooltip("Ambience zone while the player overlaps this trigger.")]
        [SerializeField] private AmbienceZone insideZone = AmbienceZone.DungeonSafe;

        [Tooltip("Ambience zone applied when the player leaves this trigger.")]
        [SerializeField] private AmbienceZone outsideZone = AmbienceZone.Dungeon;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsPlayerBody(other))
            {
                AudioManager.SetAmbienceZone(insideZone);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (IsPlayerBody(other))
            {
                AudioManager.SetAmbienceZone(outsideZone);
            }
        }

        /// <summary>Only the player's solid body collider counts - the larger pickup trigger
        /// circle crosses the boundary at a different radius and would double-fire the switch.</summary>
        private static bool IsPlayerBody(Collider2D other)
        {
            return !other.isTrigger && other.GetComponentInParent<PlayerController>() != null;
        }
    }
}
