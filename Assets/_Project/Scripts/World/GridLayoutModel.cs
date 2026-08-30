using System;
using System.Collections.Generic;
using System.Text;

namespace AshenVeil.World
{
    /// <summary>Room role inside the generated dungeon grid.</summary>
    public enum RoomKind
    {
        Normal = 0,
        Entry = 1,
        Boss = 2,
    }

    /// <summary>Corner of the room grid by compass name; grid (0,0) is the south-west room.</summary>
    public enum GridCorner
    {
        SouthWest = 0,
        NorthWest = 1,
        SouthEast = 2,
        NorthEast = 3,
    }

    /// <summary>
    /// Input parameters for <see cref="GridLayoutModel.Generate"/>. Plain C# (no UnityEngine) so the
    /// generator and its tests run without engine state; <c>DungeonLayoutConfig</c> is the Unity-facing
    /// authoring wrapper. All coordinates are Tilemap cells (1 world unit per cell) in the dungeon's
    /// local space with (0,0) at the outer south-west wall; walls are 1 shared cell thick.
    /// </summary>
    [Serializable]
    public class DungeonLayoutSettings
    {
        public int seed;
        public int gridWidth = 6;
        public int gridHeight = 4;
        public int roomInterior = 40;
        public int doorWidth = 3;
        public GridCorner entryCorner = GridCorner.SouthWest;
        public GridCorner bossCorner = GridCorner.NorthEast;
        public float extraDoorChance = 0.15f;
        public int waypointCount = 3;
        public int pillarAttemptsPerRoom = 3;
        public int pillarMinDistanceFromSpawner = 10;

        /// <summary>
        /// EnemySpawner's spawn ring reaches at most this many units from the spawner
        /// (EnemySpawner.spawnRadiusMax default). PickSpawnPosition does NO geometry check, so the
        /// clamps below keep every ring cell inside open floor: rooms wide enough that a centered
        /// spawner's ring never touches a wall, and pillars never inside the ring.
        /// </summary>
        public const int SpawnRingMax = 8;

        /// <summary>
        /// Returns a sanitized copy; <see cref="GridLayoutModel.Generate"/> always works on this, so
        /// degenerate inspector input can never produce an invalid layout.
        /// </summary>
        public DungeonLayoutSettings Clamped()
        {
            var clamped = new DungeonLayoutSettings
            {
                seed = seed,
                gridWidth = Math.Max(2, Math.Min(32, gridWidth)),
                gridHeight = Math.Max(2, Math.Min(32, gridHeight)),
                // Interior floor: 2*SpawnRingMax+1 keeps the centered spawner's ring >= 1 cell
                // clear of every wall (spawn-ring safety, see SpawnRingMax).
                roomInterior = Math.Max(2 * SpawnRingMax + 1, Math.Min(64, roomInterior)),
                entryCorner = entryCorner,
                bossCorner = bossCorner,
                extraDoorChance = Math.Max(0f, Math.Min(1f, extraDoorChance)),
                waypointCount = Math.Max(0, waypointCount),
                pillarAttemptsPerRoom = Math.Max(0, Math.Min(16, pillarAttemptsPerRoom)),
                // Floor: ring max + 1 so a pillar can never sit inside the spawn ring.
                pillarMinDistanceFromSpawner = Math.Max(SpawnRingMax + 1, pillarMinDistanceFromSpawner),
            };
            // Door windows keep a 1-cell margin from wall corners, so the width cap is interior - 2.
            clamped.doorWidth = Math.Max(1, Math.Min(clamped.roomInterior - 2, doorWidth));
            if (clamped.bossCorner == clamped.entryCorner)
            {
                clamped.bossCorner = Opposite(clamped.entryCorner);
            }
            return clamped;
        }

        internal static GridCorner Opposite(GridCorner corner)
        {
            switch (corner)
            {
                case GridCorner.SouthWest: return GridCorner.NorthEast;
                case GridCorner.NorthWest: return GridCorner.SouthEast;
                case GridCorner.SouthEast: return GridCorner.NorthWest;
                default: return GridCorner.SouthWest;
            }
        }
    }

    /// <summary>Bottom-left cell of a 2x2 wall pillar inside a room.</summary>
    [Serializable]
    public struct PillarSpot
    {
        public int x;
        public int y;

        public PillarSpot(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }

    /// <summary>One room of the grid with everything the scene baker needs to stamp it.</summary>
    [Serializable]
    public class DungeonRoom
    {
        public int index;
        public int gridX;
        public int gridY;
        public RoomKind kind;
        public int interiorMinX;
        public int interiorMinY;
        public int interiorSize;
        public bool hasSpawner;
        public int spawnerX;
        public int spawnerY;
        public bool hasWaypoint;
        public int waypointX;
        public int waypointY;

        /// <summary>Rooms walked from the entry along the door graph (entry = 0). Derived data, not
        /// part of <see cref="DungeonLayout.Signature"/>; the baker uses it to tier enemy density
        /// (light near the entry, elite-heavy toward the boss).</summary>
        public int distanceFromEntry;

        public List<PillarSpot> pillars = new List<PillarSpot>();
    }

    /// <summary>A doorWidth-cell opening carved out of the 1-cell wall between two adjacent rooms.</summary>
    [Serializable]
    public class DungeonDoor
    {
        public int roomAIndex;
        public int roomBIndex;

        /// <summary>True when the shared wall runs north-south (the rooms are east-west neighbors);
        /// the opening then extends along +Y at a fixed X. False = opening extends along +X.</summary>
        public bool wallIsVertical;

        public int cellMinX;
        public int cellMinY;
        public int width;

        /// <summary>True on the boss room's single ENTRANCE. This door is always open (never gated) -
        /// gating it would lock the boss away forever. The DungeonGate goes in the boss room's
        /// outer-wall exit opening instead (<see cref="DungeonLayout"/> bossExitOpening fields).</summary>
        public bool isBossDoor;
    }

    /// <summary>
    /// Deterministic output of <see cref="GridLayoutModel.Generate"/>: identical settings (seed
    /// included) always produce an identical layout, so the baked scene is reproducible and the
    /// layout can be diffed/grep-verified via <see cref="Signature"/>.
    /// </summary>
    [Serializable]
    public class DungeonLayout
    {
        public DungeonLayoutSettings settings;
        public List<DungeonRoom> rooms = new List<DungeonRoom>();
        public List<DungeonDoor> doors = new List<DungeonDoor>();
        public int entryRoomIndex;
        public int bossRoomIndex;

        /// <summary>Corridor opening in the outer wall of the entry room (west outer wall when the
        /// entry corner is on the west side, east otherwise). Extends along +Y.</summary>
        public int entryOpeningMinX;
        public int entryOpeningMinY;
        public int entryOpeningWidth;

        /// <summary>Exit opening in the boss room's outer wall (same west/east rule as the entry
        /// opening, extends along +Y). This is the DungeonGate site: closed until the boss is
        /// cleared, then permanently open toward the next map - matching the shipped gate-behind-
        /// the-boss semantics. The boss room's entrance door is never gated.</summary>
        public int bossExitOpeningMinX;
        public int bossExitOpeningMinY;
        public int bossExitOpeningWidth;

        /// <summary>Total footprint in cells, outer walls included.</summary>
        public int FootprintWidth => settings.gridWidth * (settings.roomInterior + 1) + 1;

        /// <summary>Total footprint in cells, outer walls included.</summary>
        public int FootprintHeight => settings.gridHeight * (settings.roomInterior + 1) + 1;

        public DungeonRoom RoomAt(int gridX, int gridY)
        {
            return rooms[gridX + gridY * settings.gridWidth];
        }

        /// <summary>
        /// Compact one-string dump of every placement decision. Two layouts are identical exactly
        /// when their signatures match - used by tests and by bake logs for owner verification.
        /// </summary>
        public string Signature()
        {
            var sb = new StringBuilder(4096);
            sb.Append("seed=").Append(settings.seed)
              .Append(" grid=").Append(settings.gridWidth).Append('x').Append(settings.gridHeight)
              .Append(" interior=").Append(settings.roomInterior)
              .Append(" entry=").Append(entryRoomIndex)
              .Append(" boss=").Append(bossRoomIndex)
              .Append(" opening=").Append(entryOpeningMinX).Append(',').Append(entryOpeningMinY)
              .Append('w').Append(entryOpeningWidth)
              .Append(" exit=").Append(bossExitOpeningMinX).Append(',').Append(bossExitOpeningMinY)
              .Append('w').Append(bossExitOpeningWidth).Append('\n');
            foreach (DungeonRoom room in rooms)
            {
                sb.Append('R').Append(room.index).Append(':').Append((int)room.kind);
                if (room.hasSpawner)
                {
                    sb.Append(" s").Append(room.spawnerX).Append(',').Append(room.spawnerY);
                }
                if (room.hasWaypoint)
                {
                    sb.Append(" w").Append(room.waypointX).Append(',').Append(room.waypointY);
                }
                foreach (PillarSpot pillar in room.pillars)
                {
                    sb.Append(" p").Append(pillar.x).Append(',').Append(pillar.y);
                }
                sb.Append('\n');
            }
            foreach (DungeonDoor door in doors)
            {
                sb.Append('D').Append(door.roomAIndex).Append('-').Append(door.roomBIndex)
                  .Append('@').Append(door.cellMinX).Append(',').Append(door.cellMinY)
                  .Append('w').Append(door.width)
                  .Append(door.wallIsVertical ? 'V' : 'H');
                if (door.isBossDoor)
                {
                    sb.Append('B');
                }
                sb.Append('\n');
            }
            return sb.ToString();
        }
    }

    /// <summary>
    /// Pure C# seeded generator for the ~10x dungeon room grid (Docs/12 2026-07-03): square rooms
    /// repeated on a grid, all rooms guaranteed reachable (randomized-DFS spanning tree over the
    /// non-boss rooms plus optional extra loop doors), the boss room in a configured corner with
    /// exactly ONE always-open entrance door plus a gate-able outer-wall exit opening, spawner
    /// points in every normal room except waypoint rooms (waypoint rooms are safe rooms, so a
    /// slice-4 teleport/respawn never drops the player inside an active spawn ring), farthest-
    /// spread waypoints, and 2x2 pillars that keep the tutorial-field spawn-ring clearance.
    ///
    /// Uses System.Random only - never UnityEngine.Random - so generation cannot disturb the
    /// gameplay RNG stream (LootRoller/EnemySpawner). The RNG draw order below is part of the
    /// layout contract: (1) DFS neighbor picks, (2) boss-door neighbor pick, (3) extra-door rolls
    /// in room-index scan order, (4) door-offset rolls in room-index scan order, (5) pillar rolls
    /// in room-index order. Reordering any of these changes every map for a given seed - the
    /// golden-signature test pins it.
    /// </summary>
    public static class GridLayoutModel
    {
        /// <summary>
        /// The layout's waypoint (safe) rooms ordered shallow -> deep by the door-graph BFS depth
        /// (<see cref="DungeonRoom.distanceFromEntry"/>), ties broken by room index so the order is
        /// deterministic. This is the naming contract for the fast-travel waypoints (owner 2026-07-29):
        /// position [0] = the dungeon's Entrance waypoint, [1] = Depths, [2] = Far Depths - decided by
        /// actual depth, never by room number or world X.
        /// </summary>
        public static List<DungeonRoom> WaypointRoomsByDepth(DungeonLayout layout)
        {
            var result = new List<DungeonRoom>();
            if (layout == null)
            {
                return result;
            }
            foreach (DungeonRoom room in layout.rooms)
            {
                if (room.hasWaypoint)
                {
                    result.Add(room);
                }
            }
            result.Sort((a, b) => a.distanceFromEntry != b.distanceFromEntry
                ? a.distanceFromEntry.CompareTo(b.distanceFromEntry)
                : a.index.CompareTo(b.index));
            return result;
        }

        public static DungeonLayout Generate(DungeonLayoutSettings rawSettings)
        {
            DungeonLayoutSettings s = rawSettings.Clamped();
            var rng = new Random(s.seed);
            var layout = new DungeonLayout { settings = s };

            CreateRooms(layout);
            BuildDoors(layout, rng);
            ComputeEntryDistances(layout);
            // Waypoints before spawners: waypoint rooms become safe rooms (no spawner).
            PlaceWaypoints(layout);
            PlaceSpawners(layout);
            PlacePillars(layout, rng);
            PlaceEntryOpening(layout);
            PlaceBossExitOpening(layout);
            return layout;
        }

        private static void CreateRooms(DungeonLayout layout)
        {
            DungeonLayoutSettings s = layout.settings;
            for (int gy = 0; gy < s.gridHeight; gy++)
            {
                for (int gx = 0; gx < s.gridWidth; gx++)
                {
                    layout.rooms.Add(new DungeonRoom
                    {
                        index = gx + gy * s.gridWidth,
                        gridX = gx,
                        gridY = gy,
                        kind = RoomKind.Normal,
                        interiorMinX = 1 + gx * (s.roomInterior + 1),
                        interiorMinY = 1 + gy * (s.roomInterior + 1),
                        interiorSize = s.roomInterior,
                    });
                }
            }

            layout.entryRoomIndex = CornerIndex(s.entryCorner, s.gridWidth, s.gridHeight);
            layout.bossRoomIndex = CornerIndex(s.bossCorner, s.gridWidth, s.gridHeight);
            layout.rooms[layout.entryRoomIndex].kind = RoomKind.Entry;
            layout.rooms[layout.bossRoomIndex].kind = RoomKind.Boss;
        }

        private static void BuildDoors(DungeonLayout layout, Random rng)
        {
            DungeonLayoutSettings s = layout.settings;
            int w = s.gridWidth, h = s.gridHeight;
            int boss = layout.bossRoomIndex;
            var chosenEdges = new HashSet<long>();

            // 1) Randomized-DFS spanning tree over every non-boss room, rooted at the entry room,
            //    so every room is reachable through exactly one guaranteed path.
            var visited = new bool[w * h];
            var stack = new Stack<int>();
            var candidates = new List<int>(4);
            visited[layout.entryRoomIndex] = true;
            stack.Push(layout.entryRoomIndex);
            while (stack.Count > 0)
            {
                int current = stack.Peek();
                candidates.Clear();
                CollectNeighbors(current, w, h, candidates);
                for (int i = candidates.Count - 1; i >= 0; i--)
                {
                    if (candidates[i] == boss || visited[candidates[i]])
                    {
                        candidates.RemoveAt(i);
                    }
                }
                if (candidates.Count == 0)
                {
                    stack.Pop();
                    continue;
                }
                int next = candidates[rng.Next(candidates.Count)];
                visited[next] = true;
                chosenEdges.Add(EdgeKey(current, next));
                stack.Push(next);
            }

            // 2) The boss room gets exactly ONE entrance door, to a random adjacent room. A corner
            //    has exactly two neighbors, at most one of which can be the entry room (possible in
            //    2-wide/2-tall grids) - excluded so the boss never opens into the safe entry room.
            candidates.Clear();
            CollectNeighbors(boss, w, h, candidates);
            candidates.Remove(layout.entryRoomIndex);
            chosenEdges.Add(EdgeKey(boss, candidates[rng.Next(candidates.Count)]));

            // 3) Extra loop doors between normal rooms, rolled in fixed room-index order so the
            //    draw sequence stays deterministic regardless of the tree shape.
            for (int i = 0; i < w * h; i++)
            {
                if (i == boss)
                {
                    continue;
                }
                int east = (i % w) + 1 < w ? i + 1 : -1;
                if (east >= 0 && east != boss && !chosenEdges.Contains(EdgeKey(i, east))
                    && rng.NextDouble() < s.extraDoorChance)
                {
                    chosenEdges.Add(EdgeKey(i, east));
                }
                int north = (i / w) + 1 < h ? i + w : -1;
                if (north >= 0 && north != boss && !chosenEdges.Contains(EdgeKey(i, north))
                    && rng.NextDouble() < s.extraDoorChance)
                {
                    chosenEdges.Add(EdgeKey(i, north));
                }
            }

            // 4) Materialize doors in a canonical room-index scan (never by HashSet iteration, whose
            //    order is unspecified), rolling each door's window offset along the shared wall.
            for (int i = 0; i < w * h; i++)
            {
                int east = (i % w) + 1 < w ? i + 1 : -1;
                if (east >= 0 && chosenEdges.Contains(EdgeKey(i, east)))
                {
                    layout.doors.Add(MakeDoor(layout, rng, i, east, true, boss));
                }
                int north = (i / w) + 1 < h ? i + w : -1;
                if (north >= 0 && chosenEdges.Contains(EdgeKey(i, north)))
                {
                    layout.doors.Add(MakeDoor(layout, rng, i, north, false, boss));
                }
            }
        }

        private static DungeonDoor MakeDoor(DungeonLayout layout, Random rng, int a, int b, bool wallIsVertical, int boss)
        {
            DungeonLayoutSettings s = layout.settings;
            DungeonRoom roomA = layout.rooms[a];
            DungeonRoom roomB = layout.rooms[b];
            // Window offset within the shared wall, keeping 1 cell from both wall corners.
            int offset = 1 + rng.Next(s.roomInterior - s.doorWidth - 1);
            var door = new DungeonDoor
            {
                roomAIndex = a,
                roomBIndex = b,
                wallIsVertical = wallIsVertical,
                width = s.doorWidth,
                isBossDoor = a == boss || b == boss,
            };
            if (wallIsVertical)
            {
                door.cellMinX = roomB.interiorMinX - 1;
                door.cellMinY = roomA.interiorMinY + offset;
            }
            else
            {
                door.cellMinX = roomA.interiorMinX + offset;
                door.cellMinY = roomB.interiorMinY - 1;
            }
            return door;
        }

        // Deterministic (no RNG): BFS depth from the entry over the door graph, stored per room for
        // the baker's density tiers. Every room is reachable (spanning tree), so no -1 survives.
        private static void ComputeEntryDistances(DungeonLayout layout)
        {
            int[] distance = MultiSourceBfs(BuildAdjacency(layout), new List<int> { layout.entryRoomIndex });
            for (int i = 0; i < layout.rooms.Count; i++)
            {
                layout.rooms[i].distanceFromEntry = distance[i];
            }
        }

        private static void PlaceSpawners(DungeonLayout layout)
        {
            foreach (DungeonRoom room in layout.rooms)
            {
                // Entry stays a safe arrival area, the boss room has the boss, and waypoint rooms
                // are safe rooms - the 4-8 unit spawn ring would otherwise reach the waypoint.
                if (room.kind != RoomKind.Normal || room.hasWaypoint)
                {
                    continue;
                }
                room.hasSpawner = true;
                room.spawnerX = room.interiorMinX + room.interiorSize / 2;
                room.spawnerY = room.interiorMinY + room.interiorSize / 2;
            }
        }

        private static void PlaceWaypoints(DungeonLayout layout)
        {
            DungeonLayoutSettings s = layout.settings;
            if (s.waypointCount <= 0)
            {
                return;
            }

            // Farthest-point sampling over door-graph BFS distance from the entry (then from all
            // placed waypoints), so waypoints spread across the dungeon instead of clustering.
            List<int>[] adjacency = BuildAdjacency(layout);
            var anchors = new List<int> { layout.entryRoomIndex };
            for (int k = 0; k < s.waypointCount; k++)
            {
                int[] distance = MultiSourceBfs(adjacency, anchors);
                int best = -1;
                int bestDistance = -1;
                for (int i = 0; i < layout.rooms.Count; i++)
                {
                    DungeonRoom room = layout.rooms[i];
                    if (room.kind != RoomKind.Normal || room.hasWaypoint)
                    {
                        continue;
                    }
                    if (distance[i] > bestDistance)
                    {
                        bestDistance = distance[i];
                        best = i; // ties resolve to the lowest index - deterministic
                    }
                }
                if (best < 0)
                {
                    return; // fewer normal rooms than requested waypoints
                }
                DungeonRoom chosen = layout.rooms[best];
                chosen.hasWaypoint = true;
                // Off-center, toward the room's south-west quarter. The room becomes a safe room:
                // PlaceSpawners (which runs after this) skips waypoint rooms entirely.
                chosen.waypointX = chosen.interiorMinX + chosen.interiorSize / 4;
                chosen.waypointY = chosen.interiorMinY + chosen.interiorSize / 4;
                anchors.Add(best);
            }
        }

        private static void PlacePillars(DungeonLayout layout, Random rng)
        {
            DungeonLayoutSettings s = layout.settings;
            // 2-cell margin from every interior edge so no door mouth can ever be walled shut.
            int minOffset = 2;
            int maxOffset = s.roomInterior - 4;
            if (maxOffset < minOffset || s.pillarAttemptsPerRoom <= 0)
            {
                return;
            }
            foreach (DungeonRoom room in layout.rooms)
            {
                if (room.kind != RoomKind.Normal)
                {
                    continue;
                }
                for (int attempt = 0; attempt < s.pillarAttemptsPerRoom; attempt++)
                {
                    // Draws happen for every attempt, accepted or not, to keep the stream stable.
                    int px = room.interiorMinX + minOffset + rng.Next(maxOffset - minOffset + 1);
                    int py = room.interiorMinY + minOffset + rng.Next(maxOffset - minOffset + 1);
                    if (PillarFits(room, px, py, s.pillarMinDistanceFromSpawner))
                    {
                        room.pillars.Add(new PillarSpot(px, py));
                    }
                }
            }
        }

        private static bool PillarFits(DungeonRoom room, int px, int py, int minSpawnerDistance)
        {
            for (int dx = 0; dx < 2; dx++)
            {
                for (int dy = 0; dy < 2; dy++)
                {
                    int cx = px + dx;
                    int cy = py + dy;
                    // Spawn-ring clearance (tutorial-field rule): no pillar cell inside the radius
                    // the spawner uses, so spawned enemies can never appear inside geometry.
                    double sdx = cx - room.spawnerX;
                    double sdy = cy - room.spawnerY;
                    if (room.hasSpawner && Math.Sqrt(sdx * sdx + sdy * sdy) < minSpawnerDistance)
                    {
                        return false;
                    }
                    // Keep at least 1 free cell around the waypoint so it stays reachable.
                    if (room.hasWaypoint
                        && Math.Max(Math.Abs(cx - room.waypointX), Math.Abs(cy - room.waypointY)) < 2)
                    {
                        return false;
                    }
                }
            }
            foreach (PillarSpot existing in room.pillars)
            {
                // Bottom-left starts closer than 2 (Chebyshev) would merge/touch two 2x2 pillars.
                if (Math.Max(Math.Abs(px - existing.x), Math.Abs(py - existing.y)) < 2)
                {
                    return false;
                }
            }
            return true;
        }

        private static void PlaceEntryOpening(DungeonLayout layout)
        {
            DungeonLayoutSettings s = layout.settings;
            DungeonRoom entry = layout.rooms[layout.entryRoomIndex];
            layout.entryOpeningWidth = s.doorWidth;
            layout.entryOpeningMinX = entry.gridX == 0 ? 0 : layout.FootprintWidth - 1;
            layout.entryOpeningMinY = entry.interiorMinY + (entry.interiorSize - s.doorWidth) / 2;
        }

        // Deterministic (no RNG draws, so it cannot shift the seed stream): the DungeonGate site in
        // the boss room's outer wall, centered like the entry opening. Entry and boss are different
        // corners, so even when both openings land on the same west/east wall their row spans can
        // never overlap.
        private static void PlaceBossExitOpening(DungeonLayout layout)
        {
            DungeonLayoutSettings s = layout.settings;
            DungeonRoom boss = layout.rooms[layout.bossRoomIndex];
            layout.bossExitOpeningWidth = s.doorWidth;
            layout.bossExitOpeningMinX = boss.gridX == 0 ? 0 : layout.FootprintWidth - 1;
            layout.bossExitOpeningMinY = boss.interiorMinY + (boss.interiorSize - s.doorWidth) / 2;
        }

        private static int CornerIndex(GridCorner corner, int w, int h)
        {
            switch (corner)
            {
                case GridCorner.SouthWest: return 0;
                case GridCorner.NorthWest: return (h - 1) * w;
                case GridCorner.SouthEast: return w - 1;
                default: return w - 1 + (h - 1) * w;
            }
        }

        private static void CollectNeighbors(int index, int w, int h, List<int> into)
        {
            int gx = index % w;
            int gy = index / w;
            if (gx > 0) into.Add(index - 1);
            if (gx + 1 < w) into.Add(index + 1);
            if (gy > 0) into.Add(index - w);
            if (gy + 1 < h) into.Add(index + w);
        }

        private static long EdgeKey(int a, int b)
        {
            return a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
        }

        private static List<int>[] BuildAdjacency(DungeonLayout layout)
        {
            var adjacency = new List<int>[layout.rooms.Count];
            for (int i = 0; i < adjacency.Length; i++)
            {
                adjacency[i] = new List<int>(4);
            }
            foreach (DungeonDoor door in layout.doors)
            {
                adjacency[door.roomAIndex].Add(door.roomBIndex);
                adjacency[door.roomBIndex].Add(door.roomAIndex);
            }
            return adjacency;
        }

        private static int[] MultiSourceBfs(List<int>[] adjacency, List<int> sources)
        {
            var distance = new int[adjacency.Length];
            for (int i = 0; i < distance.Length; i++)
            {
                distance[i] = -1;
            }
            var queue = new Queue<int>();
            foreach (int source in sources)
            {
                distance[source] = 0;
                queue.Enqueue(source);
            }
            while (queue.Count > 0)
            {
                int current = queue.Dequeue();
                foreach (int next in adjacency[current])
                {
                    if (distance[next] < 0)
                    {
                        distance[next] = distance[current] + 1;
                        queue.Enqueue(next);
                    }
                }
            }
            return distance;
        }
    }
}
