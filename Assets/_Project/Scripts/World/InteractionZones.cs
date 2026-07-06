using UnityEngine;

namespace AshenVeil.World
{
    /// <summary>
    /// Tracks whether the player currently stands inside any interact-key (E) zone - a town
    /// healer trigger or a scene portal. SkillCaster consults this so pressing E to interact
    /// never also casts the E-slot skill (the key was triple-bound: skill, healer, portal;
    /// BUG-004). Zone components call Enter from their trigger-enter callback and MUST pair it
    /// with Exit on trigger-exit AND on disable/destroy, so a scene change with the player
    /// still inside a zone can never leak the counter into the next scene.
    /// Pure static state - nothing to attach; not a MonoBehaviour.
    /// </summary>
    public static class InteractionZones
    {
        private static int zoneCount;

        /// <summary>True while the player overlaps at least one interaction zone.</summary>
        public static bool PlayerInside => zoneCount > 0;

        /// <summary>Registers the player entering a zone. Pair every call with exactly one Exit.</summary>
        public static void Enter()
        {
            zoneCount++;
        }

        /// <summary>Releases one zone registration. Clamped so an unmatched Exit can never go negative.</summary>
        public static void Exit()
        {
            zoneCount = Mathf.Max(0, zoneCount - 1);
        }

        // Statics survive Play sessions when domain reload is disabled; reset like the other
        // world-state statics (DungeonFieldState, DungeonResetRequest, SceneFlow).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            zoneCount = 0;
        }
    }
}
