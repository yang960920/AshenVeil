using UnityEngine;

namespace AshenVeil.World
{
    /// <summary>
    /// Authoring asset for the ~10x dungeon room grid (Docs/12 2026-07-03): holds every layout
    /// parameter, including the bake seed, and converts them into the pure C#
    /// <see cref="DungeonLayoutSettings"/> consumed by <see cref="GridLayoutModel.Generate"/>.
    /// Consumed at EDIT time by the DungeonGridBuilder menu (next slice) to stamp one fixed,
    /// deterministic layout into the combat scene - nothing reads this asset at runtime, and the
    /// shipped demo bakes exactly one layout from it.
    /// Asset (no GameObject attachment): Assets > Create > AshenVeil > World > Dungeon Layout Config;
    /// keep the shipped asset at Assets/_Project/ScriptableObjects/World/DungeonLayout_Demo01.asset.
    /// </summary>
    [CreateAssetMenu(fileName = "DungeonLayout_Demo01", menuName = "AshenVeil/World/Dungeon Layout Config")]
    public class DungeonLayoutConfig : ScriptableObject
    {
        [Header("Bake")]
        [Tooltip("Deterministic bake seed. Same seed + same settings = identical map, always. Changing it re-rolls the WHOLE dungeon, so treat a re-roll as a content change for QA.")]
        [SerializeField] private int seed = 20261003;

        [Header("Grid")]
        [Tooltip("Rooms across (east-west). The 6x4 demo layout uses 40-cell interiors for the approved large-room balance pass. Clamped 2..32.")]
        [SerializeField] private int gridWidth = 6;

        [Tooltip("Rooms down (north-south). Clamped 2..32.")]
        [SerializeField] private int gridHeight = 4;

        [Tooltip("Interior cells per room side; walls are 1 shared cell thick and 1 cell = 1 world unit. Clamped 17..64 - below 17 a centered spawner's 4-8 unit spawn ring would reach into walls (EnemySpawner does no geometry check).")]
        [SerializeField] private int roomInterior = 40;

        [Tooltip("Cells removed from a shared wall to form a door (also the outer-wall corridor opening). Clamped 1..roomInterior-2. NOTE: the demo's tutorial-field corridor is fixed at 3 rows, so Build Dungeon Grid refuses any value other than 3.")]
        [SerializeField] private int doorWidth = 3;

        [Header("Special Rooms")]
        [Tooltip("Grid corner holding the entry room. Its outer wall gets the corridor opening from the tutorial field: west outer wall for SouthWest/NorthWest, east outer wall otherwise.")]
        [SerializeField] private GridCorner entryCorner = GridCorner.SouthWest;

        [Tooltip("Grid corner holding the boss room. It gets exactly ONE always-open entrance door plus an outer-wall exit opening where the DungeonGate goes (closed until the boss is cleared, then permanently open toward the next map). If set equal to Entry Corner it is pushed to the opposite corner.")]
        [SerializeField] private GridCorner bossCorner = GridCorner.NorthEast;

        [Header("Population")]
        [Tooltip("Chance (0..1) for each unused wall between two normal rooms to gain an extra door, adding loops beyond the guaranteed spanning tree. 0 = pure tree (many dead ends).")]
        [Range(0f, 1f)]
        [SerializeField] private float extraDoorChance = 0.15f;

        [Tooltip("In-map waypoints to place (Docs/12 2026-07-03), spread by farthest-distance sampling. Never in the entry or boss room; requests beyond the available normal rooms are ignored. Waypoint rooms become SAFE rooms (no spawner) so teleport/respawn arrivals never land in a spawn ring.")]
        [SerializeField] private int waypointCount = 3;

        [Tooltip("Random 2x2 pillar attempts per normal room. Attempts violating any clearance are skipped, so actual pillar counts vary per room (0..this value). Clamped 0..16.")]
        [SerializeField] private int pillarAttemptsPerRoom = 3;

        [Tooltip("Minimum distance (cells = world units) between any pillar cell and the room's spawner, so the 4-8 unit spawn ring can never place enemies inside geometry (tutorial-field rule). Clamped to at least 9 (spawn ring max + 1).")]
        [SerializeField] private int pillarMinDistanceFromSpawner = 10;

        /// <summary>Sanitized settings snapshot for <see cref="GridLayoutModel.Generate"/>.</summary>
        public DungeonLayoutSettings ToSettings()
        {
            return new DungeonLayoutSettings
            {
                seed = seed,
                gridWidth = gridWidth,
                gridHeight = gridHeight,
                roomInterior = roomInterior,
                doorWidth = doorWidth,
                entryCorner = entryCorner,
                bossCorner = bossCorner,
                extraDoorChance = extraDoorChance,
                waypointCount = waypointCount,
                pillarAttemptsPerRoom = pillarAttemptsPerRoom,
                pillarMinDistanceFromSpawner = pillarMinDistanceFromSpawner,
            }.Clamped();
        }

        // Clamps inspector input through the model's own rules so the asset always displays the
        // effective values that Generate would actually use.
        private void OnValidate()
        {
            DungeonLayoutSettings clamped = ToSettings();
            gridWidth = clamped.gridWidth;
            gridHeight = clamped.gridHeight;
            roomInterior = clamped.roomInterior;
            doorWidth = clamped.doorWidth;
            bossCorner = clamped.bossCorner;
            extraDoorChance = clamped.extraDoorChance;
            waypointCount = clamped.waypointCount;
            pillarAttemptsPerRoom = clamped.pillarAttemptsPerRoom;
            pillarMinDistanceFromSpawner = clamped.pillarMinDistanceFromSpawner;
        }
    }
}
