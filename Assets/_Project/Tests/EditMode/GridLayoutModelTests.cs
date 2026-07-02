using System;
using System.Collections.Generic;
using NUnit.Framework;
using AshenVeil.World;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Locks the layout-generation contract for the ~10x dungeon room grid (Docs/12 2026-07-03):
    /// seed determinism, full reachability from the entry room, a single-door corner boss room,
    /// spawner/waypoint/pillar clearance rules, and settings clamping.
    /// </summary>
    public class GridLayoutModelTests
    {
        private const int SweepSeeds = 50;

        private static DungeonLayoutSettings Defaults(int seed)
        {
            return new DungeonLayoutSettings { seed = seed };
        }

        /// <summary>Independent BFS over the door graph (not the model's own helper).</summary>
        private static bool[] ReachableFromEntry(DungeonLayout layout)
        {
            var adjacency = new List<int>[layout.rooms.Count];
            for (int i = 0; i < adjacency.Length; i++)
            {
                adjacency[i] = new List<int>();
            }
            foreach (DungeonDoor door in layout.doors)
            {
                adjacency[door.roomAIndex].Add(door.roomBIndex);
                adjacency[door.roomBIndex].Add(door.roomAIndex);
            }

            var reachable = new bool[layout.rooms.Count];
            var queue = new Queue<int>();
            reachable[layout.entryRoomIndex] = true;
            queue.Enqueue(layout.entryRoomIndex);
            while (queue.Count > 0)
            {
                foreach (int next in adjacency[queue.Dequeue()])
                {
                    if (!reachable[next])
                    {
                        reachable[next] = true;
                        queue.Enqueue(next);
                    }
                }
            }
            return reachable;
        }

        [Test]
        public void Generate_SameSeed_ProducesIdenticalSignature()
        {
            string first = GridLayoutModel.Generate(Defaults(20261003)).Signature();
            string second = GridLayoutModel.Generate(Defaults(20261003)).Signature();
            Assert.AreEqual(first, second);
        }

        [Test]
        public void Generate_KnownSeed_MatchesGoldenSignature()
        {
            // Pins the RNG draw-order contract (GridLayoutModel class doc) across code versions and
            // runtimes: seeded System.Random uses the legacy-compatible sequence on both Unity's
            // Mono and modern .NET. If this fails, the generator now produces DIFFERENT maps for
            // every existing seed - update the constant ONLY for an intentional content change
            // (a bake re-roll is a QA-relevant content change, not a refactor detail).
            string[] goldenLines =
            {
                "seed=20261003 grid=6x4 interior=23 entry=0 boss=23 opening=0,11w3 exit=144,83w3",
                "R0:1",
                "R1:0 s36,12",
                "R2:0 s60,12",
                "R3:0 s84,12",
                "R4:0 s108,12",
                "R5:0 s132,12",
                "R6:0 s12,36",
                "R7:0 s36,36",
                "R8:0 w54,30 p67,28 p55,38 p60,28",
                "R9:0 s84,36",
                "R10:0 w102,30 p100,44 p114,28 p116,32",
                "R11:0 s132,36",
                "R12:0 s12,60",
                "R13:0 w30,54 p27,60 p33,58 p32,62",
                "R14:0 s60,60",
                "R15:0 s84,60",
                "R16:0 s108,60",
                "R17:0 s132,60",
                "R18:0 s12,84",
                "R19:0 s36,84",
                "R20:0 s60,84 p67,75",
                "R21:0 s84,84",
                "R22:0 s108,84 p115,75",
                "R23:2",
                "D0-6@20,24w3H",
                "D1-2@48,16w3V",
                "D1-7@41,24w3H",
                "D2-3@72,8w3V",
                "D3-9@80,24w3H",
                "D4-5@120,3w3V",
                "D4-10@106,24w3H",
                "D5-11@133,24w3H",
                "D6-7@24,29w3V",
                "D8-9@72,41w3V",
                "D8-14@53,48w3H",
                "D11-17@134,48w3H",
                "D12-13@24,54w3V",
                "D12-18@19,72w3H",
                "D14-15@72,68w3V",
                "D15-16@96,51w3V",
                "D16-17@120,51w3V",
                "D16-22@116,72w3H",
                "D18-19@24,77w3V",
                "D19-20@48,79w3V",
                "D20-21@72,85w3V",
                "D21-22@96,86w3V",
                "D22-23@120,87w3VB",
            };
            string golden = string.Join("\n", goldenLines) + "\n";
            Assert.AreEqual(golden, GridLayoutModel.Generate(Defaults(20261003)).Signature());
        }

        [Test]
        public void Generate_DifferentSeeds_ProduceDifferentLayouts()
        {
            string first = GridLayoutModel.Generate(Defaults(1)).Signature();
            string second = GridLayoutModel.Generate(Defaults(2)).Signature();
            Assert.AreNotEqual(first, second);
        }

        [Test]
        public void Generate_ManySeeds_AllRoomsReachableFromEntry()
        {
            for (int seed = 0; seed < SweepSeeds; seed++)
            {
                DungeonLayout layout = GridLayoutModel.Generate(Defaults(seed));
                bool[] reachable = ReachableFromEntry(layout);
                for (int i = 0; i < reachable.Length; i++)
                {
                    Assert.IsTrue(reachable[i], $"seed {seed}: room {i} unreachable from entry");
                }
            }
        }

        [TestCase(GridCorner.SouthWest, 0, 0)]
        [TestCase(GridCorner.NorthWest, 0, 3)]
        [TestCase(GridCorner.SouthEast, 5, 0)]
        [TestCase(GridCorner.NorthEast, 5, 3)]
        public void Generate_BossRoom_SitsAtConfiguredCorner(GridCorner corner, int expectedX, int expectedY)
        {
            DungeonLayoutSettings settings = Defaults(7);
            // Keep entry distinct from every tested boss corner.
            settings.entryCorner = corner == GridCorner.SouthWest ? GridCorner.NorthEast : GridCorner.SouthWest;
            settings.bossCorner = corner;

            DungeonRoom boss = GridLayoutModel.Generate(settings).rooms
                .Find(room => room.kind == RoomKind.Boss);
            Assert.AreEqual(expectedX, boss.gridX);
            Assert.AreEqual(expectedY, boss.gridY);
        }

        [Test]
        public void Generate_ManySeeds_BossRoomHasExactlyOneFlaggedDoor()
        {
            for (int seed = 0; seed < SweepSeeds; seed++)
            {
                DungeonLayout layout = GridLayoutModel.Generate(Defaults(seed));
                int bossDoors = 0;
                foreach (DungeonDoor door in layout.doors)
                {
                    bool touchesBoss = door.roomAIndex == layout.bossRoomIndex
                        || door.roomBIndex == layout.bossRoomIndex;
                    Assert.AreEqual(touchesBoss, door.isBossDoor,
                        $"seed {seed}: isBossDoor flag mismatch on door {door.roomAIndex}-{door.roomBIndex}");
                    if (touchesBoss)
                    {
                        bossDoors++;
                    }
                }
                Assert.AreEqual(1, bossDoors, $"seed {seed}: boss room must have exactly one door");
            }
        }

        [TestCase(2, 4, GridCorner.SouthWest, GridCorner.SouthEast)]
        [TestCase(6, 2, GridCorner.SouthWest, GridCorner.NorthWest)]
        public void Generate_AdjacentEntryAndBossCorners_BossDoorAvoidsEntryRoom(
            int gridWidth, int gridHeight, GridCorner entryCorner, GridCorner bossCorner)
        {
            // In 2-wide/2-tall grids the entry and boss corners can be direct neighbors; the boss
            // door must still never open into the safe entry room.
            for (int seed = 0; seed < SweepSeeds; seed++)
            {
                DungeonLayoutSettings settings = Defaults(seed);
                settings.gridWidth = gridWidth;
                settings.gridHeight = gridHeight;
                settings.entryCorner = entryCorner;
                settings.bossCorner = bossCorner;

                DungeonLayout layout = GridLayoutModel.Generate(settings);
                foreach (DungeonDoor door in layout.doors)
                {
                    if (door.isBossDoor)
                    {
                        Assert.AreNotEqual(layout.entryRoomIndex, door.roomAIndex,
                            $"seed {seed}: boss door opens into the entry room");
                        Assert.AreNotEqual(layout.entryRoomIndex, door.roomBIndex,
                            $"seed {seed}: boss door opens into the entry room");
                    }
                }
            }
        }

        [Test]
        public void Generate_EntryEqualsBossCorner_BossMovesToOppositeCorner()
        {
            DungeonLayoutSettings settings = Defaults(3);
            settings.entryCorner = GridCorner.NorthEast;
            settings.bossCorner = GridCorner.NorthEast;

            DungeonLayout layout = GridLayoutModel.Generate(settings);
            DungeonRoom entry = layout.rooms[layout.entryRoomIndex];
            DungeonRoom boss = layout.rooms[layout.bossRoomIndex];
            Assert.AreEqual(RoomKind.Entry, entry.kind);
            Assert.AreEqual(RoomKind.Boss, boss.kind);
            Assert.AreEqual(0, boss.gridX);
            Assert.AreEqual(0, boss.gridY);
        }

        [Test]
        public void Generate_RoomInteriors_StayDisjointAndInsideFootprint()
        {
            DungeonLayout layout = GridLayoutModel.Generate(Defaults(11));
            var occupied = new HashSet<long>();
            foreach (DungeonRoom room in layout.rooms)
            {
                for (int x = room.interiorMinX; x < room.interiorMinX + room.interiorSize; x++)
                {
                    for (int y = room.interiorMinY; y < room.interiorMinY + room.interiorSize; y++)
                    {
                        Assert.IsTrue(x >= 1 && x <= layout.FootprintWidth - 2
                            && y >= 1 && y <= layout.FootprintHeight - 2,
                            $"room {room.index} interior cell ({x},{y}) leaves the footprint");
                        Assert.IsTrue(occupied.Add(((long)x << 32) | (uint)y),
                            $"room {room.index} overlaps another interior at ({x},{y})");
                    }
                }
            }
        }

        [Test]
        public void Generate_Doors_SitInSharedWallsWithCornerMargin()
        {
            for (int seed = 0; seed < SweepSeeds; seed++)
            {
                DungeonLayout layout = GridLayoutModel.Generate(Defaults(seed));
                int interior = layout.settings.roomInterior;
                foreach (DungeonDoor door in layout.doors)
                {
                    DungeonRoom a = layout.rooms[door.roomAIndex];
                    DungeonRoom b = layout.rooms[door.roomBIndex];
                    Assert.AreEqual(layout.settings.doorWidth, door.width,
                        $"seed {seed}: door width must equal settings.doorWidth");
                    if (door.wallIsVertical)
                    {
                        Assert.AreEqual(a.gridX + 1, b.gridX, $"seed {seed}: vertical-wall door rooms not E-W neighbors");
                        Assert.AreEqual(a.gridY, b.gridY);
                        Assert.AreEqual(b.interiorMinX - 1, door.cellMinX, $"seed {seed}: door not in the shared wall column");
                        Assert.GreaterOrEqual(door.cellMinY, a.interiorMinY + 1, $"seed {seed}: door touches a wall corner");
                        Assert.LessOrEqual(door.cellMinY + door.width - 1, a.interiorMinY + interior - 2,
                            $"seed {seed}: door window leaves the shared wall span");
                    }
                    else
                    {
                        Assert.AreEqual(a.gridY + 1, b.gridY, $"seed {seed}: horizontal-wall door rooms not N-S neighbors");
                        Assert.AreEqual(a.gridX, b.gridX);
                        Assert.AreEqual(b.interiorMinY - 1, door.cellMinY, $"seed {seed}: door not in the shared wall row");
                        Assert.GreaterOrEqual(door.cellMinX, a.interiorMinX + 1, $"seed {seed}: door touches a wall corner");
                        Assert.LessOrEqual(door.cellMinX + door.width - 1, a.interiorMinX + interior - 2,
                            $"seed {seed}: door window leaves the shared wall span");
                    }
                }
            }
        }

        [Test]
        public void Generate_Spawners_OnlyInNonWaypointNormalRooms()
        {
            // Waypoint rooms are safe rooms: a slice-4 teleport/respawn arrival must never land
            // inside an active 4-8 unit spawn ring.
            DungeonLayout layout = GridLayoutModel.Generate(Defaults(5));
            foreach (DungeonRoom room in layout.rooms)
            {
                Assert.AreEqual(room.kind == RoomKind.Normal && !room.hasWaypoint, room.hasSpawner,
                    $"room {room.index} ({room.kind}, waypoint={room.hasWaypoint}) spawner presence is wrong");
            }
        }

        [Test]
        public void Generate_Waypoints_SpreadAcrossNormalRoomsOnly()
        {
            DungeonLayout layout = GridLayoutModel.Generate(Defaults(9));
            int waypoints = 0;
            foreach (DungeonRoom room in layout.rooms)
            {
                if (!room.hasWaypoint)
                {
                    continue;
                }
                waypoints++;
                Assert.AreEqual(RoomKind.Normal, room.kind, $"waypoint in a {room.kind} room");
                Assert.IsFalse(room.hasSpawner, $"room {room.index}: waypoint room must be a safe room");
            }
            Assert.AreEqual(layout.settings.waypointCount, waypoints);
        }

        [Test]
        public void Generate_WaypointCount_ClampedToAvailableNormalRooms()
        {
            DungeonLayoutSettings settings = Defaults(4);
            settings.gridWidth = 2;
            settings.gridHeight = 2;
            settings.waypointCount = 99; // only 2 normal rooms exist in a 2x2 grid

            DungeonLayout layout = GridLayoutModel.Generate(settings);
            int waypoints = 0;
            foreach (DungeonRoom room in layout.rooms)
            {
                if (room.hasWaypoint)
                {
                    waypoints++;
                }
            }
            Assert.AreEqual(2, waypoints);
        }

        /// <summary>Shared pillar invariants: wall margin, spawn-ring clearance (only where a
        /// spawner exists), waypoint clearance, and no pillar-pillar overlap.</summary>
        private static int AssertPillarInvariants(DungeonLayout layout, string label)
        {
            int total = 0;
            int minDistance = layout.settings.pillarMinDistanceFromSpawner;
            foreach (DungeonRoom room in layout.rooms)
            {
                total += room.pillars.Count;
                for (int i = 0; i < room.pillars.Count; i++)
                {
                    PillarSpot pillar = room.pillars[i];
                    // 2-cell margin from every interior edge (2x2 pillar occupies x..x+1).
                    Assert.GreaterOrEqual(pillar.x, room.interiorMinX + 2, $"{label} room {room.index}");
                    Assert.GreaterOrEqual(pillar.y, room.interiorMinY + 2, $"{label} room {room.index}");
                    Assert.LessOrEqual(pillar.x, room.interiorMinX + room.interiorSize - 4, $"{label} room {room.index}");
                    Assert.LessOrEqual(pillar.y, room.interiorMinY + room.interiorSize - 4, $"{label} room {room.index}");

                    for (int dx = 0; dx < 2; dx++)
                    {
                        for (int dy = 0; dy < 2; dy++)
                        {
                            // Ring clearance only applies where a spawner exists (safe rooms have none).
                            if (room.hasSpawner)
                            {
                                double distX = pillar.x + dx - room.spawnerX;
                                double distY = pillar.y + dy - room.spawnerY;
                                Assert.GreaterOrEqual(Math.Sqrt(distX * distX + distY * distY), minDistance,
                                    $"{label} room {room.index}: pillar cell inside the spawn ring");
                            }
                            if (room.hasWaypoint)
                            {
                                Assert.GreaterOrEqual(
                                    Math.Max(Math.Abs(pillar.x + dx - room.waypointX),
                                             Math.Abs(pillar.y + dy - room.waypointY)), 2,
                                    $"{label} room {room.index}: pillar crowds the waypoint");
                            }
                        }
                    }

                    // Pillars never merge/touch each other.
                    for (int j = i + 1; j < room.pillars.Count; j++)
                    {
                        PillarSpot other = room.pillars[j];
                        Assert.GreaterOrEqual(
                            Math.Max(Math.Abs(pillar.x - other.x), Math.Abs(pillar.y - other.y)), 2,
                            $"{label} room {room.index}: pillars overlap");
                    }
                }
            }
            return total;
        }

        [Test]
        public void Generate_Pillars_KeepSpawnRingWallAndWaypointClearance()
        {
            int totalPillars = 0;
            for (int seed = 0; seed < SweepSeeds; seed++)
            {
                totalPillars += AssertPillarInvariants(GridLayoutModel.Generate(Defaults(seed)), $"seed {seed}");
            }
            // Guards against the rules silently becoming dead code: the default geometry sits just
            // inside the feasibility limit (max nearest-cell distance ~ interior/2 * sqrt(2)), so a
            // parameter drift could zero out every pillar while all other asserts pass vacuously.
            Assert.Greater(totalPillars, 0, "default settings accepted zero pillars across the sweep");
        }

        [Test]
        public void Generate_Pillars_HighAcceptanceSettings_ExerciseOverlapAndWaypointRules()
        {
            // Large rooms + the minimum legal spawner distance accept most attempts, so the
            // pillar-overlap and waypoint-clearance branches run by construction, not by luck.
            int totalPillars = 0;
            int multiPillarRooms = 0;
            for (int seed = 0; seed < 10; seed++)
            {
                DungeonLayoutSettings settings = Defaults(seed);
                settings.roomInterior = 64;
                settings.pillarMinDistanceFromSpawner = 9;
                settings.pillarAttemptsPerRoom = 16;

                DungeonLayout layout = GridLayoutModel.Generate(settings);
                totalPillars += AssertPillarInvariants(layout, $"high-acceptance seed {seed}");
                foreach (DungeonRoom room in layout.rooms)
                {
                    if (room.pillars.Count >= 2)
                    {
                        multiPillarRooms++;
                    }
                }
            }
            Assert.Greater(totalPillars, 100, "high-acceptance settings should accept many pillars");
            Assert.Greater(multiPillarRooms, 0, "pillar-overlap rule was never exercised");
        }

        [Test]
        public void Clamped_SanitizesDegenerateInput()
        {
            var settings = new DungeonLayoutSettings
            {
                seed = 42,
                gridWidth = 0,
                gridHeight = 99,
                roomInterior = 3,
                doorWidth = 99,
                entryCorner = GridCorner.NorthEast,
                bossCorner = GridCorner.NorthEast,
                extraDoorChance = 5f,
                waypointCount = -3,
                pillarAttemptsPerRoom = 99,
                pillarMinDistanceFromSpawner = -5,
            };

            DungeonLayoutSettings clamped = settings.Clamped();
            Assert.AreEqual(42, clamped.seed);
            Assert.AreEqual(2, clamped.gridWidth);
            Assert.AreEqual(32, clamped.gridHeight);
            // Spawn-ring safety floors (SpawnRingMax = 8): interior >= 17, spawner distance >= 9.
            Assert.AreEqual(17, clamped.roomInterior);
            Assert.AreEqual(15, clamped.doorWidth); // roomInterior - 2
            Assert.AreEqual(GridCorner.SouthWest, clamped.bossCorner); // pushed opposite the entry
            Assert.AreEqual(1f, clamped.extraDoorChance);
            Assert.AreEqual(0, clamped.waypointCount);
            Assert.AreEqual(16, clamped.pillarAttemptsPerRoom);
            Assert.AreEqual(9, clamped.pillarMinDistanceFromSpawner);
        }

        [Test]
        public void Generate_DefaultScale_IsRoughlyTenTimesOldArena()
        {
            // The old dungeon arena was 40x30 = 1200 gross cells (Docs/14). The default grid must
            // deliver at least 10x that in room-interior cells to satisfy the 2026-07-03 decision.
            DungeonLayout layout = GridLayoutModel.Generate(Defaults(0));
            int interiorCells = layout.rooms.Count
                * layout.settings.roomInterior * layout.settings.roomInterior;
            Assert.GreaterOrEqual(interiorCells, 12000);
        }

        [Test]
        public void Generate_EntryOpening_SitsOnOuterWallOfEntryCorner()
        {
            DungeonLayout west = GridLayoutModel.Generate(Defaults(6));
            Assert.AreEqual(0, west.entryOpeningMinX); // SouthWest entry -> west outer wall
            Assert.AreEqual(west.settings.doorWidth, west.entryOpeningWidth);
            DungeonRoom westEntry = west.rooms[west.entryRoomIndex];
            Assert.GreaterOrEqual(west.entryOpeningMinY, westEntry.interiorMinY);
            Assert.LessOrEqual(west.entryOpeningMinY + west.entryOpeningWidth - 1,
                westEntry.interiorMinY + westEntry.interiorSize - 1);

            DungeonLayoutSettings eastSettings = Defaults(6);
            eastSettings.entryCorner = GridCorner.SouthEast;
            eastSettings.bossCorner = GridCorner.NorthWest;
            DungeonLayout east = GridLayoutModel.Generate(eastSettings);
            Assert.AreEqual(east.FootprintWidth - 1, east.entryOpeningMinX); // east outer wall
        }

        [Test]
        public void Generate_DistanceFromEntry_MatchesIndependentBfsDepth()
        {
            // The baker tiers enemy density by this field (light near the entry, elite-heavy deep),
            // so it must be the exact door-graph BFS depth for every room.
            for (int seed = 0; seed < SweepSeeds; seed++)
            {
                DungeonLayout layout = GridLayoutModel.Generate(Defaults(seed));

                var adjacency = new List<int>[layout.rooms.Count];
                for (int i = 0; i < adjacency.Length; i++)
                {
                    adjacency[i] = new List<int>();
                }
                foreach (DungeonDoor door in layout.doors)
                {
                    adjacency[door.roomAIndex].Add(door.roomBIndex);
                    adjacency[door.roomBIndex].Add(door.roomAIndex);
                }

                var distance = new int[layout.rooms.Count];
                for (int i = 0; i < distance.Length; i++)
                {
                    distance[i] = -1;
                }
                var queue = new Queue<int>();
                distance[layout.entryRoomIndex] = 0;
                queue.Enqueue(layout.entryRoomIndex);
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

                for (int i = 0; i < distance.Length; i++)
                {
                    Assert.AreEqual(distance[i], layout.rooms[i].distanceFromEntry,
                        $"seed {seed}: room {i} distanceFromEntry mismatch");
                }
                Assert.AreEqual(0, layout.rooms[layout.entryRoomIndex].distanceFromEntry);
            }
        }

        [Test]
        public void Generate_BossExitOpening_SitsOnOuterWallOfBossCorner()
        {
            // The DungeonGate site: an outer-wall opening at the boss room, distinct from the boss
            // room's always-open entrance door - gating the entrance would softlock the boss.
            for (int seed = 0; seed < SweepSeeds; seed++)
            {
                DungeonLayout layout = GridLayoutModel.Generate(Defaults(seed));
                DungeonRoom boss = layout.rooms[layout.bossRoomIndex];
                int expectedX = boss.gridX == 0 ? 0 : layout.FootprintWidth - 1;
                Assert.AreEqual(expectedX, layout.bossExitOpeningMinX, $"seed {seed}: wrong outer wall");
                Assert.AreEqual(layout.settings.doorWidth, layout.bossExitOpeningWidth, $"seed {seed}");
                Assert.GreaterOrEqual(layout.bossExitOpeningMinY, boss.interiorMinY, $"seed {seed}");
                Assert.LessOrEqual(layout.bossExitOpeningMinY + layout.bossExitOpeningWidth - 1,
                    boss.interiorMinY + boss.interiorSize - 1, $"seed {seed}");
            }

            // Entry and boss exit can share the same outer wall (both west here); their row spans
            // must stay disjoint.
            DungeonLayoutSettings sameWall = Defaults(8);
            sameWall.entryCorner = GridCorner.SouthWest;
            sameWall.bossCorner = GridCorner.NorthWest;
            DungeonLayout sameWallLayout = GridLayoutModel.Generate(sameWall);
            Assert.AreEqual(sameWallLayout.entryOpeningMinX, sameWallLayout.bossExitOpeningMinX);
            bool disjoint =
                sameWallLayout.bossExitOpeningMinY > sameWallLayout.entryOpeningMinY + sameWallLayout.entryOpeningWidth - 1
                || sameWallLayout.entryOpeningMinY > sameWallLayout.bossExitOpeningMinY + sameWallLayout.bossExitOpeningWidth - 1;
            Assert.IsTrue(disjoint, "boss exit opening overlaps the entry opening");
        }
    }
}
