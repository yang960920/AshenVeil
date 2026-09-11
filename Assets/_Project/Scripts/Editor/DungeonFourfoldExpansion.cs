using System;
using System.Collections.Generic;
using System.Linq;
using AshenVeil.Boss;
using AshenVeil.Enemy;
using AshenVeil.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AshenVeil.EditorTools
{
    public static partial class DungeonRuinCaveCandidateBuilder
    {
        // Reuse the eight room footprints at their original size, with different ordering,
        // mirrored silhouettes, openings and dressing. Nothing scales the dungeon or actors.
        private static readonly List<SectionSpec> extensionRooms = new List<SectionSpec>();
        private static readonly List<SectionSpec> extensionLinks = new List<SectionSpec>();
        private static readonly Dictionary<string, Material> extensionFloors = new Dictionary<string, Material>();
        private const float PassageHalfWidth = 2.3f;

        private static void PrepareFourfoldLayout()
        {
            extensionRooms.Clear();
            extensionLinks.Clear();
            extensionFloors.Clear();
            SectionSpec previous = BossApproachSection;
            int[][] orders =
            {
                new[] { 2, 5, 1, 6, 3, 0, 4, 7 },
                new[] { 6, 1, 4, 0, 7, 3, 5, 2 },
                new[] { 4, 2, 6, 3, 0, 5, 1, 7 },
            };
            for (int wing = 0; wing < 3; wing++)
            {
                for (int index = 0; index < 8; index++)
                {
                    SectionSpec source = AllSections[orders[wing][index]];
                    Rect bounds = source.Bounds;
                    bool north = index == 0 ? wing > 0 : index % 2 == 0;
                    int direction = wing == 1 ? -1 : 1;
                    float gap = north ? 7f : 5f;
                    Vector2 center = previous.Bounds.center;
                    if (north) center.y = previous.Top + gap + bounds.height * 0.5f;
                    else center.x += direction * (previous.Bounds.width * 0.5f + gap + bounds.width * 0.5f);
                    Vector2 delta = center - bounds.center;
                    bool mirror = (wing + index) % 2 == 1;
                    float axis = bounds.center.x;
                    var room = new SectionSpec
                    {
                        Name = $"DepthWing{wing + 1}_Room{index + 1:00}",
                        Top = source.Top + delta.y, Bottom = source.Bottom + delta.y,
                        TopLeft = (mirror ? 2f * axis - source.TopRight : source.TopLeft) + delta.x,
                        TopRight = (mirror ? 2f * axis - source.TopLeft : source.TopRight) + delta.x,
                        BottomLeft = (mirror ? 2f * axis - source.BottomRight : source.BottomLeft) + delta.x,
                        BottomRight = (mirror ? 2f * axis - source.BottomLeft : source.BottomRight) + delta.x,
                        FloorVariationSeed = 10007 + wing * 3001 + index * 137,
                        FloorVariationDensityPermille = 230 + ((index * 83 + wing * 71) % 260),
                    };
                    extensionRooms.Add(room);
                    extensionLinks.Add(ConnectRooms(previous, room, north, direction));
                    previous = room;
                }
            }
            var sections = AllSections.Concat(extensionRooms).Concat(extensionLinks).ToArray();
            DungeonBounds = Rect.MinMaxRect(
                sections.Min(s => s.Bounds.xMin) - 8f, sections.Min(s => s.Bottom) - 8f,
                sections.Max(s => s.Bounds.xMax) + 8f, sections.Max(s => s.Top) + 8f);
        }

        private static SectionSpec ConnectRooms(SectionSpec a, SectionSpec b, bool north, int direction)
        {
            float half = PassageHalfWidth;
            var link = new SectionSpec { Name = $"Link_{b.Name}", FloorVariationDensityPermille = 0 };
            if (north)
            {
                float x = a.Bounds.center.x;
                a.TopOpenings = new[] { new Vector2(x - half, x + half) };
                b.BottomOpenings = new[] { new Vector2(x - half, x + half) };
                link.Top = b.Bottom + 0.7f; link.Bottom = a.Top - 0.7f;
                link.TopLeft = link.BottomLeft = x - half;
                link.TopRight = link.BottomRight = x + half;
                link.TopOpenings = link.BottomOpenings = new[] { new Vector2(x - half, x + half) };
            }
            else
            {
                float y = a.Bounds.center.y;
                Vector2 aOpening = new Vector2((y - half - a.Bottom) / (a.Top - a.Bottom),
                    (y + half - a.Bottom) / (a.Top - a.Bottom));
                Vector2 bOpening = new Vector2((y - half - b.Bottom) / (b.Top - b.Bottom),
                    (y + half - b.Bottom) / (b.Top - b.Bottom));
                SectionSpec left = direction > 0 ? a : b, right = direction > 0 ? b : a;
                if (direction > 0) { a.RightOpeningT = aOpening; b.LeftOpeningT = bOpening; }
                else { a.LeftOpeningT = aOpening; b.RightOpeningT = bOpening; }
                // Reach the entire sloped opening, not just its midpoint.
                float leftT0 = Mathf.InverseLerp(left.Bottom, left.Top, y - half);
                float leftT1 = Mathf.InverseLerp(left.Bottom, left.Top, y + half);
                float rightT0 = Mathf.InverseLerp(right.Bottom, right.Top, y - half);
                float rightT1 = Mathf.InverseLerp(right.Bottom, right.Top, y + half);
                link.TopLeft = link.BottomLeft = Mathf.Min(Mathf.Lerp(left.BottomRight, left.TopRight, leftT0),
                    Mathf.Lerp(left.BottomRight, left.TopRight, leftT1)) - 0.7f;
                link.TopRight = link.BottomRight = Mathf.Max(Mathf.Lerp(right.BottomLeft, right.TopLeft, rightT0),
                    Mathf.Lerp(right.BottomLeft, right.TopLeft, rightT1)) + 0.7f;
                link.Top = y + half; link.Bottom = y - half;
                link.LeftOpeningT = link.RightOpeningT = new Vector2(0f, 1f);
            }
            return link;
        }

        private static void BuildFourfoldRooms(Transform root, ArtSet art, Material material)
        {
            Transform rooms = NewGroup(root, "Expansion_Fourfold_24Rooms");
            Transform passages = NewGroup(root, "Expansion_ConnectingPassages");
            foreach (SectionSpec section in extensionRooms.Concat(extensionLinks))
            {
                Material floor = EnsureMaterial(ArtFolder + $"/DungeonFloor_Feather_{section.Name}.mat",
                    "AshenVeil/Environment/SpriteEdgeFeather");
                ConfigureFloorMaterial(floor, section);
                extensionFloors.Add(section.Name, floor);
                bool isLink = section.Name.StartsWith("Link_", StringComparison.Ordinal);
                Transform parent = isLink ? passages : rooms;
                if (isLink)
                {
                    Transform passage = NewGroup(parent, section.Name);
                    BuildSectionFloor(passage, art, floor, section);
                    // Narrow connectors use the same rocks at their normal size; the chamber
                    // exterior/backing system would cover an adjoining room's open doorway.
                    BuildSectionBoundary(passage, section, LayerMask.NameToLayer("Obstacle"), true);
                    if (section.Top - section.Bottom > 6f)
                    {
                        PlaceSideWallRow(passage, section.Name + "_Left", art.SideWallA, material,
                            new Vector2(section.TopLeft, section.Bottom), new Vector2(section.TopLeft, section.Top),
                            new Vector2(-1f, -1f), BackWallOrder + 6);
                        PlaceSideWallRow(passage, section.Name + "_Right", art.SideWallB, material,
                            new Vector2(section.TopRight, section.Bottom), new Vector2(section.TopRight, section.Top),
                            new Vector2(-1f, -1f), BackWallOrder + 12);
                    }
                    else
                    {
                        PlaceBackWallRow(passage, section.Name + "_Back", art, material,
                            section.TopLeft, section.TopRight, section.Top, Array.Empty<Vector2>(),
                            0.88f, BackWallOrder, Color.white);
                        PlaceForegroundWallRow(passage, art, material, section);
                    }
                }
                else
                {
                    BuildExpandedSection(parent, art, material, floor, section);
                    BuildSectionBoundary(parent, section, LayerMask.NameToLayer("Obstacle"), false);
                    DressCopiedRoom(parent.Find("Section_" + section.Name), section, art, material);
                }
            }
        }

        private static void DressCopiedRoom(Transform parent, SectionSpec section, ArtSet art, Material material)
        {
            int index = extensionRooms.IndexOf(section);
            Sprite[] props = { art.RubbleA, art.BrokenPillar, art.StalagmiteB, art.RubbleB, art.StalagmiteA };
            // Keep the middle cross and all doorways free. Vary which edge holds a landmark,
            // silhouette, reflection and floor seed independently of the source room.
            for (int i = 0; i < 3; i++)
            {
                float x = Mathf.Lerp(section.TopLeft, section.TopRight, 0.18f + i * 0.30f);
                Vector2 point = new Vector2(x, section.Top - 2.3f);
                if (Mathf.Abs(x - section.Bounds.center.x) < 5f) continue;
                if (section.TopOpenings.Any(o => x > o.x - 3f && x < o.y + 3f)) continue;
                GameObject prop = Place(parent, $"Landmark_{section.Name}_{i}", props[(index + i * 2) % props.Length],
                    material, point.x, point.y, (index + i) % 2 == 0 ? 0.44f : 0.55f,
                    BackDecorationOrder + i, (index + i) % 2 == 0);
                AddStaticWorldFootprintCollider(prop, new Vector2(1.0f, 0.55f), Vector2.zero);
            }
            float side = index % 2 == 0 ? 0.28f : 0.72f;
            Vector2 brazierPoint = new Vector2(Mathf.Lerp(section.BottomLeft, section.BottomRight, side), section.Bottom + 2.1f);
            if (!section.BottomOpenings.Any(o => brazierPoint.x > o.x - 3f && brazierPoint.x < o.y + 3f))
            {
                GameObject brazier = Place(parent, "Brazier_" + section.Name, art.Brazier, material,
                    brazierPoint.x, brazierPoint.y, 0.42f, BackDecorationOrder + 4);
                AddStaticWorldFootprintCollider(brazier, new Vector2(0.7f, 0.5f), Vector2.zero);
            }
        }

        private static void CompleteFourfoldProgression(Transform root, Scene scene, GameObject player)
        {
            Physics2D.SyncTransforms();
            SectionSpec final = extensionRooms[extensionRooms.Count - 1];
            // The leash must enclose every walkable edge of the final chamber. An inset
            // rectangle is only suitable for selecting a safe spawn, not for resetting combat.
            Rect arena = final.Bounds;
            Rect spawnArea = Rect.MinMaxRect(Mathf.Max(final.TopLeft, final.BottomLeft) + 3f,
                final.Bottom + 3f, Mathf.Min(final.TopRight, final.BottomRight) - 3f, final.Top - 3f);
            var traversal = new DungeonTraversalBake(scene, root);
            traversal.Explore(ExpandedPlayerStart);
            Vector2 deepest = traversal.Farthest(p => spawnArea.Contains(p) && traversal.IsClear(p, 3f));
            Transform bossAnchor = root.GetComponentsInChildren<Transform>(true).Single(t => t.name == "BossSpawnAnchor");
            bossAnchor.position = deepest;
            BossController boss = bossAnchor.GetComponentInChildren<BossController>();
            var bossSerialized = new SerializedObject(boss);
            bossSerialized.FindProperty("restrictToArena").boolValue = true;
            bossSerialized.FindProperty("arenaBounds").rectValue = arena;
            bossSerialized.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.RecordPrefabInstancePropertyModifications(boss);
            Transform portal = root.GetComponentsInChildren<Transform>(true).Single(t => t.name == "Portal_NextRegion");
            portal.position = deepest + Vector2.right * 2.0f;
            if (!traversal.IsClear(portal.position, 0.65f))
                throw new InvalidOperationException("Final portal does not have a safe landing.");
            SpriteRenderer accent = root.GetComponentsInChildren<SpriteRenderer>().Single(s => s.name == "Floor_BossApproach_ArenaAccent");
            accent.transform.position = arena.center;
            accent.sharedMaterial = extensionFloors[final.Name];

            List<Vector2> path = traversal.PathTo(deepest);
            float length = DungeonTraversalBake.Length(path);
            WaypointInteractable[] nodes = root.GetComponentsInChildren<WaypointInteractable>()
                .OrderBy(n => n.Waypoint.SortOrder).ToArray();
            for (int i = 1; i <= 2; i++)
            {
                Vector2 position = traversal.SafeWaypointOnPath(path, length * i / 3f);
                nodes[i].transform.position = position;
            }
            Physics2D.SyncTransforms();
            AddCopiedEncounters(root, nodes);
            // Persist the measured route as editor-only gizmo anchors, rather than runtime search.
            Transform route = NewGroup(root, "Progression_MeasuredRoute");
            for (int i = 0; i < path.Count; i++)
            {
                var point = new GameObject($"Route_{i:0000}");
                point.tag = "EditorOnly";
                point.transform.SetParent(route, false);
                point.transform.position = path[i];
            }
            route.gameObject.tag = "EditorOnly";
            Debug.Log($"Fourfold dungeon: 32 original-size rooms, 24 passages, 56 encounters. "
                + $"Measured route {length:F1}u; boss {deepest}; gateways {nodes[1].transform.position}, {nodes[2].transform.position}.");
        }

        private static void AddCopiedEncounters(Transform root, WaypointInteractable[] nodes)
        {
            EnemySpawner[] source = root.GetComponentsInChildren<EnemySpawner>().OrderBy(s => s.name).ToArray();
            Transform parent = NewGroup(root, "Expansion_EncounterZones");
            var positions = new List<Vector2>();
            int count = 0;
            var roomSlots = new List<List<Vector2>>();
            Physics2D.SyncTransforms();
            // Copy the existing population/roster three times, spreading it among added rooms.
            // A candidate must reserve both the whole spawn box and gateway arrival safety.
            foreach (SectionSpec room in extensionRooms.Take(extensionRooms.Count - 1))
            {
                var slots = new List<Vector2>();
                roomSlots.Add(slots);
                for (float x = room.Bounds.xMin + 5f; x < room.Bounds.xMax - 4f; x += 6f)
                {
                    Vector2 point = new Vector2(x, room.Bounds.center.y);
                    if (!IsInsideSection(room, point, 3.5f)) continue;
                    if (Physics2D.OverlapBoxAll(point, new Vector2(6.2f, 5.2f), 0f, LayerMask.GetMask("Obstacle"))
                        .Any(c => !c.isTrigger && c.gameObject.scene == root.gameObject.scene)) continue;
                    if (nodes.Any(n => Vector2.Distance(point, n.transform.position) < 12.5f
                        || Vector2.Distance(point, n.ArrivalPosition) < 12.5f)) continue;
                    if (positions.Any(p => Vector2.Distance(p, point) < 6f)) continue;
                    slots.Add(point);
                    positions.Add(point);
                    if (slots.Count == 3) break;
                }
            }
            // Populate the whole journey before adding second/third packs; never exhaust all
            // copies in the first wing and leave the final stretch empty.
            for (int pass = 0; pass < 3 && count < 42; pass++)
            {
                foreach (List<Vector2> slots in roomSlots)
                {
                    if (slots.Count <= pass || count == 42) continue;
                    Vector2 point = slots[pass];
                    EnemySpawner clone = UnityEngine.Object.Instantiate(source[count % source.Length], parent);
                    clone.name = $"EnemySpawner_Zone{count + 15:00}";
                    clone.transform.position = point;
                    var serialized = new SerializedObject(clone);
                    serialized.FindProperty("firstClearRoomId").stringValue = $"dungeon01.encounter.{count + 15:00}";
                    var area = (BoxCollider2D)serialized.FindProperty("spawnArea").objectReferenceValue;
                    area.size = new Vector2(4f, 3f);
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                    count++;
                }
            }
            if (count != 42) throw new InvalidOperationException($"Only {count}/42 safe copied encounters fit.");
        }
    }
}
