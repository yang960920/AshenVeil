using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using AshenVeil.Save;
using AshenVeil.World;

namespace AshenVeil.Tests.EditMode
{
    /// <summary>
    /// Covers the waypoint fast-travel contracts (owner request 2026-07-29): depth-ordered naming
    /// of the three safe rooms, default vs first-discovery unlocking, save round-trip with
    /// old-save/null tolerance (no version bump), locked/current-position selection rules, the
    /// one-shot arrival request, and the InteractionZones counter cleanup. Scene loading, the
    /// list UI and the actual teleport are Play-Mode concerns left to the manual checklist.
    /// </summary>
    public class WaypointSystemTests
    {
        private readonly List<Object> created = new List<Object>();

        [SetUp]
        public void SetUp()
        {
            WaypointProgress.ResetAll();
            WaypointTravel.Clear();
        }

        [TearDown]
        public void TearDown()
        {
            WaypointProgress.ResetAll();
            WaypointTravel.Clear();
            ResetInteractionZones();
            foreach (Object obj in created)
            {
                if (obj != null)
                {
                    Object.DestroyImmediate(obj);
                }
            }
            created.Clear();
        }

        // ---- depth-ordered naming ----

        [Test]
        public void WaypointRoomsByDepth_OrdersByDepthThenIndex_NotByRoomNumber()
        {
            // Synthetic layout: room numbers and world positions deliberately DISAGREE with depth,
            // so an implementation sorting by index or X would fail.
            var layout = new DungeonLayout { settings = new DungeonLayoutSettings() };
            layout.rooms.Add(MakeRoom(index: 5, depth: 3, hasWaypoint: true));
            layout.rooms.Add(MakeRoom(index: 2, depth: 7, hasWaypoint: true));
            layout.rooms.Add(MakeRoom(index: 9, depth: 3, hasWaypoint: true));
            layout.rooms.Add(MakeRoom(index: 0, depth: 0, hasWaypoint: false));

            List<DungeonRoom> ordered = GridLayoutModel.WaypointRoomsByDepth(layout);

            Assert.AreEqual(3, ordered.Count);
            Assert.AreEqual(5, ordered[0].index, "Depth 3 comes before depth 7; the depth-3 tie resolves to the lower index.");
            Assert.AreEqual(9, ordered[1].index, "The second depth-3 room follows by index.");
            Assert.AreEqual(2, ordered[2].index, "The deepest room (depth 7) is last regardless of its low room number.");
        }

        [Test]
        public void WaypointRoomsByDepth_OnGeneratedLayout_YieldsThreeSafeRoomsShallowToDeep()
        {
            // The shipped bake settings (DungeonLayout_Demo01 defaults, seed 20261003).
            DungeonLayout layout = GridLayoutModel.Generate(new DungeonLayoutSettings { seed = 20261003 });

            List<DungeonRoom> ordered = GridLayoutModel.WaypointRoomsByDepth(layout);

            Assert.AreEqual(3, ordered.Count, "The demo layout places exactly 3 waypoints.");
            for (int i = 0; i < ordered.Count; i++)
            {
                Assert.IsTrue(ordered[i].hasWaypoint);
                Assert.IsFalse(ordered[i].hasSpawner, "Waypoint rooms must stay safe rooms.");
                if (i > 0)
                {
                    Assert.GreaterOrEqual(ordered[i].distanceFromEntry, ordered[i - 1].distanceFromEntry,
                        "Entrance/Depths/Far Depths naming must follow non-decreasing entry depth.");
                }
            }
        }

        // ---- unlocking ----

        [Test]
        public void DefaultUnlocked_IsUsableWithoutDiscovery()
        {
            WaypointData town = MakeWaypoint("town", "01_Town", defaultUnlocked: true);

            Assert.IsTrue(WaypointProgress.IsUnlocked(town));
            Assert.IsFalse(WaypointProgress.IsDiscovered("town"), "Default unlocks are never stored as discoveries.");
        }

        [Test]
        public void Discover_UnlocksOnceAndRaisesOnChangedOnce()
        {
            WaypointData deep = MakeWaypoint("dungeon01_depths", "02_Dungeon01_RuinedOutskirts", defaultUnlocked: false);
            Assert.IsFalse(WaypointProgress.IsUnlocked(deep), "A dungeon waypoint starts locked.");

            int changedCount = 0;
            System.Action onChanged = () => changedCount++;
            WaypointProgress.OnChanged += onChanged;
            try
            {
                Assert.IsTrue(WaypointProgress.Discover("dungeon01_depths"), "First arrival discovers.");
                Assert.IsFalse(WaypointProgress.Discover("dungeon01_depths"), "Repeat arrivals are no-ops.");
                Assert.IsFalse(WaypointProgress.Discover(""), "Empty ids are safe no-ops.");
            }
            finally
            {
                WaypointProgress.OnChanged -= onChanged;
            }

            Assert.IsTrue(WaypointProgress.IsUnlocked(deep));
            Assert.AreEqual(1, changedCount, "Only the FIRST discovery may trigger an autosave.");
        }

        [Test]
        public void ResetAll_ReturnsToDefaultsOnly()
        {
            WaypointProgress.Discover("dungeon01_entrance");
            WaypointProgress.ResetAll();

            Assert.IsFalse(WaypointProgress.IsDiscovered("dungeon01_entrance"),
                "A new run must start with only the default unlocks.");
        }

        // ---- save integration ----

        [Test]
        public void SaveRoundTrip_PreservesDiscoveredWaypoints()
        {
            WaypointProgress.Discover("dungeon01_entrance");
            WaypointProgress.Discover("dungeon01_depths");

            var data = new SaveData();
            data.unlockedWaypointIds.AddRange(WaypointProgress.DiscoveredIds);
            var parsed = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(data));

            WaypointProgress.ResetAll();
            WaypointProgress.LoadDiscovered(parsed.unlockedWaypointIds);

            Assert.IsTrue(WaypointProgress.IsDiscovered("dungeon01_entrance"));
            Assert.IsTrue(WaypointProgress.IsDiscovered("dungeon01_depths"));
            Assert.AreEqual(SaveData.CurrentVersion, parsed.version,
                "Adding the waypoint list must not bump the save version.");
        }

        [Test]
        public void OldSaveJson_WithoutWaypointField_LoadsAsDefaultsOnly()
        {
            // A pre-feature save file: the field is absent entirely. JsonUtility must leave the
            // list at its empty default instead of failing, and the restore must be a no-op.
            var parsed = JsonUtility.FromJson<SaveData>("{\"version\":1,\"classKey\":\"class.ashbound_berserker.name\"}");

            Assert.IsNotNull(parsed.unlockedWaypointIds, "JsonUtility leaves absent list fields as the empty default.");
            Assert.AreEqual(0, parsed.unlockedWaypointIds.Count);
            Assert.DoesNotThrow(() => WaypointProgress.LoadDiscovered(parsed.unlockedWaypointIds));
            Assert.IsFalse(WaypointProgress.IsDiscovered("dungeon01_entrance"));
        }

        [Test]
        public void LoadDiscovered_NullList_IsToleratedAsDefaultsOnly()
        {
            WaypointProgress.Discover("dungeon01_entrance");

            Assert.DoesNotThrow(() => WaypointProgress.LoadDiscovered(null),
                "A null list (defensive path) must never throw.");
            Assert.IsFalse(WaypointProgress.IsDiscovered("dungeon01_entrance"),
                "A null list restores the defaults-only state.");
        }

        // ---- selection rules ----

        [Test]
        public void CanTravel_BlocksLockedNullAndCurrentPosition()
        {
            WaypointData locked = MakeWaypoint("dungeon01_far_depths", "02_Dungeon01_RuinedOutskirts", defaultUnlocked: false);
            WaypointData town = MakeWaypoint("town", "01_Town", defaultUnlocked: true);

            Assert.IsFalse(WaypointTravelRules.CanTravel(locked, "town"), "Locked destinations are blocked.");
            Assert.IsFalse(WaypointTravelRules.CanTravel(null, "town"), "A missing destination is blocked.");
            Assert.IsFalse(WaypointTravelRules.CanTravel(town, "town"), "The spot the player stands at is blocked.");

            WaypointProgress.Discover("dungeon01_far_depths");
            Assert.IsTrue(WaypointTravelRules.CanTravel(locked, "town"), "Discovery unlocks travel.");
        }

        [Test]
        public void ShouldList_HidesCurrent_ScopesDungeonsToTownAndOwnScene()
        {
            WaypointData town = MakeWaypoint("town", "01_Town", defaultUnlocked: true);
            WaypointData entrance = MakeWaypoint("dungeon01_entrance", "02_Dungeon01_RuinedOutskirts", defaultUnlocked: false);
            WaypointData depths = MakeWaypoint("dungeon01_depths", "02_Dungeon01_RuinedOutskirts", defaultUnlocked: false);
            WaypointData otherDungeon = MakeWaypoint("dungeon02_entrance", "03_Dungeon02_Future", defaultUnlocked: false);

            // Town view: every dungeon waypoint is listed, the town itself (current) is hidden.
            Assert.IsFalse(WaypointTravelRules.ShouldList(town, town), "The current waypoint is hidden.");
            Assert.IsTrue(WaypointTravelRules.ShouldList(entrance, town));
            Assert.IsTrue(WaypointTravelRules.ShouldList(otherDungeon, town), "The hub lists every dungeon.");

            // Dungeon view: the town and the SAME dungeon's other waypoints - never another dungeon.
            Assert.IsTrue(WaypointTravelRules.ShouldList(town, entrance));
            Assert.IsTrue(WaypointTravelRules.ShouldList(depths, entrance));
            Assert.IsFalse(WaypointTravelRules.ShouldList(entrance, entrance), "The current waypoint is hidden.");
            Assert.IsFalse(WaypointTravelRules.ShouldList(otherDungeon, entrance),
                "Cross-dungeon travel routes through the town list.");
        }

        // ---- one-shot arrival ----

        [Test]
        public void ArrivalRequest_IsConsumedExactlyOnce_ByTheMatchingWaypoint()
        {
            WaypointTravel.RequestArrival("dungeon01_depths");

            Assert.IsFalse(WaypointTravel.TryConsumeArrivalFor("dungeon01_entrance"),
                "A non-matching waypoint must not consume the request.");
            Assert.IsTrue(WaypointTravel.HasPending, "The request stays for the right consumer.");

            Assert.IsTrue(WaypointTravel.TryConsumeArrivalFor("dungeon01_depths"), "The matching waypoint consumes it.");
            Assert.IsFalse(WaypointTravel.TryConsumeArrivalFor("dungeon01_depths"), "Exactly once - never twice.");
            Assert.IsFalse(WaypointTravel.HasPending, "Nothing may leak into the next scene load.");
        }

        [Test]
        public void ArrivalRequest_EmptyIdAndClear_AreSafe()
        {
            WaypointTravel.RequestArrival("");
            Assert.IsFalse(WaypointTravel.HasPending, "An empty request is a no-op.");

            WaypointTravel.RequestArrival("town");
            WaypointTravel.Clear();
            Assert.IsFalse(WaypointTravel.HasPending, "Clear drops a failed travel's request.");
            Assert.IsFalse(WaypointTravel.TryConsumeArrivalFor("town"));
        }

        // ---- InteractionZones cleanup ----

        [Test]
        public void InteractionZones_RegisterAndDisable_NeverLeakTheCounter()
        {
            ResetInteractionZones();
            var go = new GameObject("Waypoint_Test");
            created.Add(go);
            go.AddComponent<BoxCollider2D>().isTrigger = true; // satisfy RequireComponent before the script
            var interactable = go.AddComponent<WaypointInteractable>();

            // EditMode runs no physics callbacks; drive the private zone pairing directly, like
            // the double-collider player would (enter can fire more than once).
            Invoke(interactable, "RegisterZone");
            Invoke(interactable, "RegisterZone");
            Assert.IsTrue(InteractionZones.PlayerInside, "Standing in the zone suppresses the E skill.");

            // Scene unload / disable path (BUG-004): exactly the one registration is released.
            Invoke(interactable, "OnDisable");
            Assert.IsFalse(InteractionZones.PlayerInside, "Disable must release the zone registration.");

            // A second disable (destroy after disable) must not underflow the shared counter.
            Invoke(interactable, "OnDisable");
            InteractionZones.Enter();
            Assert.IsTrue(InteractionZones.PlayerInside, "The counter must not have gone negative.");
            InteractionZones.Exit();
            Assert.IsFalse(InteractionZones.PlayerInside);
        }

        // ---- helpers ----

        private static DungeonRoom MakeRoom(int index, int depth, bool hasWaypoint)
        {
            return new DungeonRoom
            {
                index = index,
                distanceFromEntry = depth,
                hasWaypoint = hasWaypoint,
            };
        }

        private WaypointData MakeWaypoint(string id, string sceneName, bool defaultUnlocked)
        {
            var data = ScriptableObject.CreateInstance<WaypointData>();
            created.Add(data);
            SetField(data, "waypointId", id);
            SetField(data, "sceneName", sceneName);
            SetField(data, "displayNameKey", $"ui.waypoint.test.{id}");
            SetField(data, "defaultUnlocked", defaultUnlocked);
            return data;
        }

        private static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Field '{fieldName}' not found on {target.GetType().Name}.");
            field.SetValue(target, value);
        }

        private static void Invoke(object target, string methodName)
        {
            MethodInfo method = target.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(method, $"Method '{methodName}' not found on {target.GetType().Name}.");
            method.Invoke(target, null);
        }

        private static void ResetInteractionZones()
        {
            MethodInfo reset = typeof(InteractionZones).GetMethod("ResetStatics", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.IsNotNull(reset, "InteractionZones.ResetStatics not found.");
            reset.Invoke(null, null);
        }
    }
}
