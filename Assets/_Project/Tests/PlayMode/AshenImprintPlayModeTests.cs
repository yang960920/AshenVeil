#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using AshenVeil.Combat;
using AshenVeil.Enemy;
using AshenVeil.Inventory;
using AshenVeil.Items;
using AshenVeil.Loot;
using AshenVeil.Player;
using AshenVeil.Progression;
using AshenVeil.Save;
using AshenVeil.UI;
using AshenVeil.World;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AshenVeil.Tests.PlayMode
{
    public sealed class AshenImprintPlayModeTests
    {
        private GameObject playerObject, saveObject, worldObject, canvasObject;
        private PlayerController controller;
        private PlayerAshenImprints imprints;
        private PlayerStats stats;
        private Health health;
        private Inventory.Inventory bag;
        private Equipment equipment;
        private PlayerRunes runes;
        private SaveSystem save;
        private SaveRegistry registry;
        private DungeonProgress world;
        private CharacterRoster roster;
        private string root, characterA, characterB;
        private Scene originalScene, transferScene;
        private static void Set(object target, string field, object value) =>
            target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        private static object Call(object target, string method, params object[] args) =>
            target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, args);

        [UnitySetUp]
        public IEnumerator Setup()
        {
            Time.timeScale = 1;
            ActiveCharacter.Deactivate();
            originalScene = SceneManager.GetActiveScene();
            registry = AssetDatabase.LoadAssetAtPath<SaveRegistry>("Assets/_Project/ScriptableObjects/SaveRegistry.asset");
            root = Path.Combine(Path.GetTempPath(), "AshenVeilImprintPlayTests", Guid.NewGuid().ToString("N"));
            roster = new CharacterRoster(root, key => registry.FindClass(key) != null);
            Assert.That(roster.CreateCharacter("Imprint A", "class.ashbound_berserker.name", out characterA), Is.EqualTo(CharacterRosterResult.Success));
            Assert.That(roster.CreateCharacter("Imprint B", "class.ashbound_berserker.name", out characterB), Is.EqualTo(CharacterRosterResult.Success));
            ActiveCharacter.Activate(characterA, roster);
            worldObject = new GameObject("ImprintTestWorld");
            world = worldObject.AddComponent<DungeonProgress>();
            CreatePlayerAndSave();
            yield return null;
            Assert.That(save.ContinueRun(), Is.True);
            imprints = playerObject.GetComponent<PlayerAshenImprints>();
            Assert.That(imprints.Ready, Is.True);
        }

        private void CreatePlayerAndSave()
        {
            playerObject = new GameObject("ImprintTestPlayer") { tag = "Player" };
            playerObject.SetActive(false);
            bag = playerObject.AddComponent<Inventory.Inventory>();
            equipment = playerObject.AddComponent<Equipment>();
            stats = playerObject.AddComponent<PlayerStats>();
            health = playerObject.AddComponent<Health>();
            var progression = playerObject.AddComponent<PlayerProgression>();
            Set(progression, "progressionData", AssetDatabase.LoadAssetAtPath<ProgressionData>("Assets/_Project/ScriptableObjects/Balance/Progression_Default.asset"));
            runes = playerObject.AddComponent<PlayerRunes>();
            controller = playerObject.AddComponent<PlayerController>();
            Set(controller, "classData", registry.FindClass("class.ashbound_berserker.name"));
            playerObject.SetActive(true);
            saveObject = new GameObject("ImprintTestSave");
            save = saveObject.AddComponent<SaveSystem>();
            save.enabled = false; // explicit writes; no real persistentDataPath is ever used
            Set(save, "player", controller); Set(save, "registry", registry);
            Set(save, "roster", roster); Set(save, "dungeonProgress", world);
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if (canvasObject != null) Object.Destroy(canvasObject);
            if (saveObject != null) Object.Destroy(saveObject);
            if (playerObject != null) Object.Destroy(playerObject);
            if (worldObject != null) Object.Destroy(worldObject);
            yield return null;
            ActiveCharacter.Deactivate();
            if (transferScene.IsValid() && transferScene.isLoaded)
            {
                SceneManager.SetActiveScene(originalScene);
                yield return SceneManager.UnloadSceneAsync(transferScene);
            }
            if (Directory.Exists(root)) Directory.Delete(root, true);
            Time.timeScale = 1;
        }

        [UnityTest]
        public IEnumerator ActualKillPickupAndBossEvents_UpdateOnlySuccessfulDistinctAcquisitions()
        {
            var enemy = new GameObject("ArbitraryDisplayObjectName");
            enemy.SetActive(false);
            var enemyHealth = enemy.AddComponent<Health>();
            var ai = enemy.AddComponent<EnemyController>();
            var xp = enemy.AddComponent<XpReward>();
            enemy.SetActive(true);
            try
            {
                ai.ApplyDefinition(imprints.Catalog.Definitions[1].enemy);
                ai.enabled = false;
                xp.SetTarget(playerObject.GetComponent<PlayerProgression>());
                xp.Configure(0); // isolate imprint HP checks from the existing level-up heal
                enemyHealth.TakeDamage(enemyHealth.MaxHealth);
                Call(xp, "HandleDeath"); // repeated death callback for the same spawn
                Assert.That(imprints.Model.Snapshot().specificEnemyKills, Is.EqualTo(1));
                Assert.That(imprints.Model.Snapshot().normalKills, Is.EqualTo(1));
                enemyHealth.Revive();
                enemyHealth.TakeDamage(enemyHealth.MaxHealth);
                Assert.That(imprints.Model.Snapshot().specificEnemyKills, Is.EqualTo(2));
            }
            finally { Object.Destroy(enemy); }

            var pickup = playerObject.AddComponent<PlayerPickup>();
            var item = registry.Items[0];
            var dropGo = new GameObject("UncollectedItem");
            var trigger = dropGo.AddComponent<CircleCollider2D>();
            trigger.isTrigger = true;
            var drop = dropGo.AddComponent<ItemDrop>();
            drop.Initialize(item);
            Assert.That(imprints.Model.Snapshot().equipmentIds, Is.Empty, "Ground creation is not acquisition.");
            Call(pickup, "TryPickup", trigger);
            Assert.That(drop.Consumed, Is.True);
            Assert.That(imprints.Model.Snapshot().equipmentIds, Is.EqualTo(new[] {item.ItemId}));
            bag.Remove(item);
            bag.TryAdd(item);
            equipment.Equip(item); equipment.Unequip(item.EquipmentSlot);
            Assert.That(imprints.Model.Snapshot().equipmentIds.Count, Is.EqualTo(1));

            var rune = registry.Runes[0];
            var runeGo = new GameObject("UncollectedRune");
            var runeTrigger = runeGo.AddComponent<CircleCollider2D>();
            runeTrigger.isTrigger = true;
            var runeDrop = runeGo.AddComponent<RuneDrop>();
            runeDrop.Initialize(rune);
            Assert.That(imprints.Model.Snapshot().runeIds, Is.Empty);
            Call(pickup, "TryPickup", runeTrigger);
            runes.AddRune(rune);
            Assert.That(imprints.Model.Snapshot().runeIds, Is.EqualTo(new[] {rune.RuneId}));

            // A full bag leaves a new kind on the ground and does not advance the ledger.
            while (!bag.IsFull) bag.TryAdd(item);
            var blockedGo = new GameObject("BlockedPickup");
            var blockedTrigger = blockedGo.AddComponent<CircleCollider2D>(); blockedTrigger.isTrigger = true;
            var blockedDrop = blockedGo.AddComponent<ItemDrop>(); blockedDrop.Initialize(registry.Items[1]);
            Call(pickup, "TryPickup", blockedTrigger);
            Assert.That(blockedDrop.Consumed, Is.False);
            Assert.That(imprints.Model.Snapshot().equipmentIds.Count, Is.EqualTo(1));
            Object.Destroy(blockedGo);
            world.MarkBossCleared("veilwarden"); world.MarkBossCleared("veilwarden");
            Assert.That(imprints.Model.IsComplete("imprint.boss"), Is.True);
            yield return null;
        }

        [UnityTest]
        public IEnumerator StatsRebuild_Equip_UiOpen_AndFieldReset_DoNotStackOrHeal()
        {
            float attackBefore = stats.EffectiveStats.Get(StatType.AttackPower);
            float hpBefore = health.MaxHealth;
            health.SetCurrentHealth(37);
            imprints.Restore(new AshenImprintState { migrationVersion = 1, normalKills = 99, specificEnemyKills = 29 }, null, registry, save);
            KillEvents.ReportClassifiedKill(imprints.Catalog.Definitions[1].enemy, playerObject.GetComponent<PlayerProgression>());
            Assert.That(stats.EffectiveStats.Get(StatType.AttackPower), Is.EqualTo(attackBefore * 1.03f).Within(.001f));
            Assert.That(health.MaxHealth, Is.EqualTo(hpBefore + 5));
            Assert.That(health.CurrentHealth, Is.EqualTo(37));
            for (int i = 0; i < 5; i++)
            {
                controller.RefreshBaseStats();
                equipment.Equip(registry.Items[0]); equipment.Unequip(registry.Items[0].EquipmentSlot);
            }
            var ui = BuildUi();
            for (int i = 0; i < 4; i++) { ui.Open(); ui.Close(); }
            worldObject.AddComponent<MapResetService>().RegenerateField();
            Assert.That(stats.EffectiveStats.Get(StatType.AttackPower), Is.EqualTo(attackBefore * 1.03f).Within(.001f));
            Assert.That(health.MaxHealth, Is.EqualTo(hpBefore + 5));
            Assert.That(health.CurrentHealth, Is.EqualTo(37));
            Assert.That(imprints.Model.CompletedCount, Is.EqualTo(2));
            Assert.That(save.TrySaveNow(), Is.True);
            Assert.That(save.ContinueRun(), Is.True);
            Assert.That(health.CurrentHealth, Is.EqualTo(37));
            Assert.That(health.MaxHealth, Is.EqualTo(hpBefore + 5));
            yield return null;
        }

        [UnityTest]
        public IEnumerator CharacterSwitch_MigratesOnlyConfirmedState_AndOldSessionCannotWrite()
        {
            equipment.Equip(registry.Items[0]);
            bag.TryAdd(registry.Items[1]);
            runes.AddRune(registry.Runes[0]);
            world.MarkBossCleared("veilwarden");
            Assert.That(save.TrySaveNow(), Is.True);
            string pathA = roster.GetCharacterSavePath(characterA);
            // Simulate a genuine pre-feature save containing only reliable owned/worn/clear data.
            var old = JsonUtility.FromJson<SaveData>(File.ReadAllText(pathA));
            old.ashenImprints = null;
            AtomicJsonFile.Write(pathA, JsonUtility.ToJson(old));
            Assert.That(save.ContinueRun(), Is.True);
            Assert.That(imprints.Model.Snapshot().equipmentIds.Count, Is.EqualTo(2));
            Assert.That(imprints.Model.Snapshot().normalKills, Is.Zero);
            Assert.That(imprints.Model.Snapshot().runeIds.Count, Is.EqualTo(1));
            Assert.That(imprints.Model.IsComplete("imprint.boss"), Is.True);
            Assert.That(save.TrySaveNow(), Is.True);

            ActiveCharacter.Activate(characterB, roster);
            Assert.That(imprints.Ready, Is.False);
            Assert.That(save.TrySaveNow(), Is.False);
            ActiveCharacter.Activate(characterA, roster);
            Assert.That(save.TrySaveNow(), Is.False, "Returning to the same id without restoring must not erase its ledger.");
            ActiveCharacter.Activate(characterB, roster);
            Assert.That(save.ContinueRun(), Is.True);
            Assert.That(imprints.Model.Snapshot().equipmentIds, Is.Empty);
            Assert.That(imprints.Model.Snapshot().runeIds, Is.Empty);
            Assert.That(imprints.Model.CompletedCount, Is.Zero);
            Assert.That(equipment.Get(registry.Items[0].EquipmentSlot), Is.Null);
            Assert.That(bag.Count, Is.Zero);
            Assert.That(save.TrySaveNow(), Is.True);
            ActiveCharacter.Activate(characterA, roster);
            Assert.That(save.ContinueRun(), Is.True);
            Assert.That(imprints.Model.Snapshot().equipmentIds.Count, Is.EqualTo(2));
            Assert.That(imprints.Model.Snapshot().runeIds.Count, Is.EqualTo(1));
            yield return null;
        }

        [UnityTest]
        public IEnumerator RealSave_ClaimAndSceneReplacement_RetainItemFlagStatsAndCurrentHp()
        {
            imprints.Restore(new AshenImprintState { migrationVersion = 1, normalKills = 100, specificEnemyKills = 30, eliteKills = 20 }, null, registry, save);
            health.SetCurrentHealth(29);
            Assert.That(imprints.Claim(out ItemData received), Is.EqualTo(ImprintClaimResult.Success));
            Assert.That(imprints.Claim(out _), Is.EqualTo(ImprintClaimResult.AlreadyClaimed));
            string itemId = received.ItemId;
            float expectedAttack = stats.EffectiveStats.Get(StatType.AttackPower), expectedMax = health.MaxHealth;
            transferScene = SceneManager.CreateScene("ImprintSceneTransfer");
            SceneManager.SetActiveScene(transferScene);
            Object.Destroy(saveObject); Object.Destroy(playerObject);
            yield return null;
            CreatePlayerAndSave();
            yield return null;
            Assert.That(save.ContinueRun(), Is.True);
            imprints = playerObject.GetComponent<PlayerAshenImprints>();
            Assert.That(imprints.Model.Claimed, Is.True);
            Assert.That(imprints.Model.RewardItemId, Is.EqualTo(itemId));
            Assert.That(bag.Items.Count(i => i.ItemId == itemId), Is.EqualTo(1));
            Assert.That(imprints.Claim(out _), Is.EqualTo(ImprintClaimResult.AlreadyClaimed));
            Assert.That(stats.EffectiveStats.Get(StatType.AttackPower), Is.EqualTo(expectedAttack));
            Assert.That(health.MaxHealth, Is.EqualTo(expectedMax));
            Assert.That(health.CurrentHealth, Is.EqualTo(29));
        }

        [UnityTest]
        public IEnumerator RoarHeir_HealsOnlyOnceOnActualShout_RequiresClaimAndSixWornPieces()
        {
            const string id = AshenImprintCatalog.RoarHeirId;
            var set = Resources.Load<ItemSetData>("Set_AshenRoar");
            foreach (var item in set.Members) { Assert.That(bag.TryAdd(item), Is.True); equipment.Equip(item); }
            var caster = playerObject.AddComponent<SkillCaster>();
            var resolved = AshenVeil.Runes.RuneEffectResolver.Resolve(AshenVeil.Skills.ResolvedSkill.From(set.ShoutSkill), null);
            Action cast = () => {
                Call(caster, "ExecuteBuff", resolved, AshenVeil.Runes.RuneBehaviorSummary.None);
                Set(caster, "buffElapsed", 1f);
                Call(caster, "TickBuffCast");
            };
            health.SetCurrentHealth(31);
            cast();
            Assert.That(health.CurrentHealth, Is.EqualTo(31), "Collection alone must not unlock healing.");
            Assert.That(imprints.ClaimImprint(id), Is.EqualTo(ImprintClaimResult.Success));
            Assert.That(health.CurrentHealth, Is.EqualTo(31), "Claiming is not a heal.");
            Call(caster, "ExecuteBuff", resolved, AshenVeil.Runes.RuneBehaviorSummary.None);
            Assert.That(health.CurrentHealth, Is.EqualTo(31), "Cast start is not the application point.");
            float expected = 31 + health.MaxHealth * .03f;
            Action reenter = () => Call(caster, "TickBuffCast");
            health.OnChanged += reenter;
            try { Set(caster, "buffElapsed", 1f); Call(caster, "TickBuffCast"); }
            finally { health.OnChanged -= reenter; }
            for (int i = 0; i < 5; i++) Call(caster, "TickBuffCast");
            Assert.That(health.CurrentHealth, Is.EqualTo(expected).Within(.001f));
            controller.RefreshBaseStats();
            equipment.Unequip(EquipmentSlot.Ring);
            cast();
            Assert.That(health.CurrentHealth, Is.EqualTo(expected).Within(.001f));
            equipment.Equip(set.Members[5]);
            Assert.That(health.CurrentHealth, Is.EqualTo(expected).Within(.001f), "Re-equipping must not heal.");
            var other = AssetDatabase.LoadAssetAtPath<AshenVeil.Skills.SkillData>("Assets/_Project/ScriptableObjects/Skills/Skill_RuinLeap.asset");
            Assert.That(imprints.GetShoutHealPercent(other), Is.Zero);
            health.SetCurrentHealth(health.MaxHealth - 1);
            cast();
            Assert.That(health.CurrentHealth, Is.EqualTo(health.MaxHealth), "Healing must clamp at max HP.");
            Call(caster, "ExecuteBuff", resolved, AshenVeil.Runes.RuneBehaviorSummary.None);
            health.TakeDamage(health.MaxHealth);
            Set(caster, "buffElapsed", 1f); Call(caster, "TickBuffCast");
            Assert.That(health.IsDead, Is.True);
            Assert.That(health.CurrentHealth, Is.Zero);
            yield return null;
        }

        [UnityTest]
        public IEnumerator FullSetHalo_RequiresSixWorn_NotCollectionOrClaim_AndReusesRenderer()
        {
            var set = Resources.Load<ItemSetData>("Set_AshenRoar");
            var actor = playerObject.AddComponent<SpriteRenderer>();
            actor.sprite = AssetDatabase.LoadAllAssetsAtPath("Assets/_Project/Art/Characters/Idle8/Berserker_Idle8_SE.png").OfType<Sprite>().First();
            actor.sortingOrder = 11;
            var halo = playerObject.GetComponent<AshenRoarHaloVfx>();
            var gold = playerObject.GetComponent<RoarHeirVfx>();
            foreach (var item in set.Members) Assert.That(bag.TryAdd(item), Is.True);
            Assert.That(imprints.Model.CanClaimImprint(AshenImprintCatalog.RoarHeirId), Is.True);
            Assert.That(halo.IsVisible, Is.False, "Owning all pieces alone must not display the halo.");
            foreach (var item in set.Members.Take(5)) equipment.Equip(item);
            Assert.That(halo.IsVisible, Is.False);
            health.SetCurrentHealth(37);
            equipment.Equip(set.Members[5]);
            Assert.That(halo.IsVisible, Is.True);
            Assert.That(gold.IsVisible, Is.False, "Unclaimed reward must not display its gold accent.");
            var visual = playerObject.transform.Find("AshenRoarFullSetHalo");
            var renderer = visual.GetComponent<SpriteRenderer>();
            Assert.That(renderer.sprite, Is.SameAs(set.FullSetHaloFrames[0]));
            Assert.That(renderer.sortingOrder, Is.EqualTo(9));
            Assert.That(renderer.sortingLayerID, Is.EqualTo(actor.sortingLayerID));
            for (int i = 0; i < 32; i++)
            {
                Set(halo, "elapsed", i / 16f);
                Call(halo, "ApplyFrame");
                Assert.That(renderer.sprite, Is.SameAs(set.FullSetHaloFrames[i]));
                Assert.That(visual.localPosition, Is.EqualTo(Vector3.zero));
            }
            Time.timeScale = 0;
            yield return null;
            Set(halo, "elapsed", 2f);
            Call(halo, "LateUpdate");
            Assert.That(renderer.sprite, Is.SameAs(set.FullSetHaloFrames[0]), "Last frame wraps to the first.");
            Set(halo, "elapsed", 1f); Call(halo, "ApplyFrame");
            yield return null;
            Assert.That(renderer.sprite, Is.SameAs(set.FullSetHaloFrames[16]), "Pause freezes playback.");
            Time.timeScale = 1;
            actor.enabled = false;
            yield return null;
            Assert.That(renderer.enabled, Is.False);
            actor.enabled = true;
            equipment.Unequip(EquipmentSlot.Ring);
            Assert.That(halo.IsVisible, Is.False);
            equipment.Equip(set.Members[5]);
            Assert.That(halo.IsVisible, Is.True);
            Assert.That(playerObject.transform.Find("AshenRoarFullSetHalo"), Is.SameAs(visual));
            Assert.That(health.CurrentHealth, Is.EqualTo(37));
            health.TakeDamage(health.MaxHealth);
            Assert.That(halo.IsVisible, Is.False);
            health.Revive();
            Assert.That(halo.IsVisible, Is.True);
            imprints.enabled = false;
            Assert.That(halo.IsVisible, Is.False);
            imprints.enabled = true;
            Assert.That(halo.IsVisible, Is.True);
            halo.enabled = false;
            Assert.That(halo.IsVisible, Is.False);
            halo.enabled = true;
            Assert.That(halo.IsVisible, Is.True);
            Assert.That(imprints.Model.IsRewardClaimed(AshenImprintCatalog.RoarHeirId), Is.False);
            Assert.That(save.TrySaveNow(), Is.True);
            transferScene = SceneManager.CreateScene("UnclaimedHaloTransfer");
            var actorSprite = actor.sprite;
            SceneManager.SetActiveScene(transferScene);
            Object.Destroy(saveObject); Object.Destroy(playerObject);
            yield return null;
            CreatePlayerAndSave();
            playerObject.AddComponent<SpriteRenderer>().sprite = actorSprite;
            yield return null;
            Assert.That(save.ContinueRun(), Is.True);
            imprints = playerObject.GetComponent<PlayerAshenImprints>();
            halo = playerObject.GetComponent<AshenRoarHaloVfx>();
            Assert.That(halo.IsVisible, Is.True, "Unclaimed halo survives character reload and scene replacement.");
            worldObject.AddComponent<MapResetService>().RegenerateField();
            Assert.That(halo.IsVisible, Is.True);
            ActiveCharacter.Activate(characterB, roster);
            Assert.That(halo.IsVisible, Is.False, "Old equipment must not leak during character switch.");
            Assert.That(save.ContinueRun(), Is.True);
            Assert.That(halo.IsVisible, Is.False);
        }

        [UnityTest]
        public IEnumerator RoarHeir_ClaimAndGoldenAccent_RestoreAcrossScenes_ResetAndCharacterSwitch()
        {
            const string id = AshenImprintCatalog.RoarHeirId;
            var set = Resources.Load<ItemSetData>("Set_AshenRoar");
            var actor = playerObject.AddComponent<SpriteRenderer>();
            actor.sprite = AssetDatabase.LoadAllAssetsAtPath("Assets/_Project/Art/Characters/Idle8/Berserker_Idle8_SE.png").OfType<Sprite>().First();
            foreach (var item in set.Members) { bag.TryAdd(item); equipment.Equip(item); }
            var vfx = playerObject.GetComponent<RoarHeirVfx>();
            Assert.That(vfx.IsVisible, Is.False);
            health.SetCurrentHealth(37);
            Assert.That(imprints.ClaimImprint(id), Is.EqualTo(ImprintClaimResult.Success));
            Assert.That(vfx.IsVisible, Is.True);
            var visuals = playerObject.transform.Find("RoarHeirGoldenAccent");
            Assert.That(visuals.childCount, Is.EqualTo(8));
            yield return null;
            // Render the real actor and earned accent, independently of the test-runner UI.
            var cameraObject = new GameObject("HeirAccentCapture", typeof(Camera));
            var camera = cameraObject.GetComponent<Camera>();
            var target = new RenderTexture(512, 512, 24);
            var capture = new Texture2D(512, 512, TextureFormat.RGBA32, false);
            var previousTarget = RenderTexture.active;
            try
            {
                camera.orthographic = true; camera.orthographicSize = 1.15f;
                camera.transform.position = playerObject.transform.position + new Vector3(0, .72f, -10);
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.035f, .04f, .035f);
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                capture.ReadPixels(new Rect(0, 0, 512, 512), 0, 0); capture.Apply();
                Directory.CreateDirectory("Temp/AshenImprints");
                File.WriteAllBytes("Temp/AshenImprints/roar-heir-gold.png", capture.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = previousTarget; camera.targetTexture = null;
                Object.Destroy(cameraObject); Object.Destroy(capture); target.Release(); Object.Destroy(target);
            }
            equipment.Unequip(EquipmentSlot.Ring);
            Assert.That(vfx.IsVisible, Is.False);
            equipment.Equip(set.Members[5]);
            Assert.That(vfx.IsVisible, Is.True);
            Assert.That(playerObject.transform.Find("RoarHeirGoldenAccent"), Is.SameAs(visuals));
            health.TakeDamage(health.MaxHealth);
            Assert.That(vfx.IsVisible, Is.False);
            health.Revive();
            Assert.That(vfx.IsVisible, Is.True);
            health.SetCurrentHealth(37);
            worldObject.AddComponent<MapResetService>().RegenerateField();
            Assert.That(imprints.Model.IsRewardClaimed(id), Is.True);
            Assert.That(save.TrySaveNow(), Is.True);
            transferScene = SceneManager.CreateScene("RoarHeirTransfer");
            SceneManager.SetActiveScene(transferScene);
            Object.Destroy(saveObject); Object.Destroy(playerObject);
            yield return null;
            CreatePlayerAndSave();
            var restoredActor = playerObject.AddComponent<SpriteRenderer>();
            restoredActor.sprite = AssetDatabase.LoadAllAssetsAtPath("Assets/_Project/Art/Characters/Idle8/Berserker_Idle8_SE.png").OfType<Sprite>().First();
            yield return null;
            Assert.That(save.ContinueRun(), Is.True);
            imprints = playerObject.GetComponent<PlayerAshenImprints>();
            vfx = playerObject.GetComponent<RoarHeirVfx>();
            Assert.That(imprints.Model.IsRewardClaimed(id), Is.True);
            Assert.That(imprints.RoarHeirActive, Is.True);
            Assert.That(vfx.IsVisible, Is.True);
            Assert.That(health.CurrentHealth, Is.EqualTo(37));
            Assert.That(imprints.ClaimImprint(id), Is.EqualTo(ImprintClaimResult.AlreadyClaimed));
            var caster = playerObject.AddComponent<SkillCaster>();
            var resolved = AshenVeil.Runes.RuneEffectResolver.Resolve(AshenVeil.Skills.ResolvedSkill.From(set.ShoutSkill), null);
            Call(caster, "ExecuteBuff", resolved, AshenVeil.Runes.RuneBehaviorSummary.None);
            ActiveCharacter.Activate(characterB, roster);
            Assert.That(vfx.IsVisible, Is.False);
            Assert.That(save.ContinueRun(), Is.True);
            Assert.That(imprints.Model.IsRewardClaimed(id), Is.False);
            Assert.That(imprints.RoarHeirActive, Is.False);
            health.SetCurrentHealth(21);
            Set(caster, "buffElapsed", 1f); Call(caster, "TickBuffCast");
            Assert.That(health.CurrentHealth, Is.EqualTo(21), "Old character's pending cast must be canceled.");
        }

        [UnityTest]
        public IEnumerator RoarHeir_UiShowsSixUniqueCollection_ManualClaim_AndLocalizedReward()
        {
            yield return LocalizationSettings.InitializationOperation;
            var previous = LocalizationSettings.SelectedLocale;
            try
            {
                LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale("ko");
                yield return null;
                var ui = BuildUi(); ui.Open();
                var win = canvasObject.transform.Find("AshenImprintsWindow");
                var row = win.Find("Imprint6");
                var button = row.Find("Claim").GetComponent<Button>();
                Assert.That(button.interactable, Is.False);
                Assert.That(row.Find("Name").GetComponent<TMP_Text>().text, Is.EqualTo("잿빛 포효의 계승자"));
                Assert.That(row.Find("Progress").GetComponent<TMP_Text>().text, Is.EqualTo("0/6"));
                var set = Resources.Load<ItemSetData>("Set_AshenRoar");
                foreach (var item in set.Members.Take(5)) bag.TryAdd(item);
                bag.TryAdd(set.Members[0]);
                Assert.That(row.Find("Progress").GetComponent<TMP_Text>().text, Is.EqualTo("5/6"));
                Assert.That(button.interactable, Is.False);
                bag.TryAdd(set.Members[5]);
                Assert.That(row.Find("Progress").GetComponent<TMP_Text>().text, Is.EqualTo("6/6"));
                Assert.That(button.interactable, Is.True);
                health.SetCurrentHealth(31);
                button.onClick.Invoke(); button.onClick.Invoke();
                Assert.That(button.interactable, Is.False);
                Assert.That(row.Find("Claim/Label").GetComponent<TMP_Text>().text, Is.EqualTo("수령 완료"));
                Assert.That(row.Find("Description").GetComponent<TMP_Text>().text, Does.Contain("3%"));
                Assert.That(health.CurrentHealth, Is.EqualTo(31));
                Canvas.ForceUpdateCanvases();
                var corners = new Vector3[4]; ((RectTransform)win).GetWorldCorners(corners);
                Assert.That(corners[0].y, Is.GreaterThanOrEqualTo(0));
                Assert.That(corners[2].y, Is.LessThanOrEqualTo(Screen.height));
                Directory.CreateDirectory("Temp/AshenImprints");
                ScreenCapture.CaptureScreenshot("Temp/AshenImprints/ko-roar-heir-claimed.png");
                yield return null; yield return null;
            }
            finally { LocalizationSettings.SelectedLocale = previous; }
        }

        [UnityTest]
        public IEnumerator AshenRoar_ActiveShoutReactsToEquipment_WithoutRefreshingOrRevivingExpiredBuff()
        {
            var set = Resources.Load<ItemSetData>("Set_AshenRoar");
            foreach (var piece in set.Members) equipment.Equip(piece);
            var caster = playerObject.AddComponent<SkillCaster>();
            health.SetCurrentHealth(31);
            var resolved = AshenVeil.Runes.RuneEffectResolver.Resolve(AshenVeil.Skills.ResolvedSkill.From(set.ShoutSkill), null);
            Call(caster, "ExecuteBuff", resolved, AshenVeil.Runes.RuneBehaviorSummary.None);
            Set(caster, "buffElapsed", 1f);
            Call(caster, "TickBuffCast");
            float baseAttack = equipment.BuildEffectiveStats(controller.BaseStats).Get(StatType.AttackPower);
            Assert.That(stats.EffectiveStats.Get(StatType.AttackPower), Is.EqualTo(baseAttack + 12.5f).Within(.001f));
            float started = (float)typeof(SkillCaster).GetField("shoutStartedAt", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(caster);
            float expires = (float)typeof(SkillCaster).GetField("shoutExpiresAt", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(caster);
            Assert.That(expires - started, Is.EqualTo(9f).Within(.001f));
            equipment.Unequip(EquipmentSlot.Ring);
            expires = (float)typeof(SkillCaster).GetField("shoutExpiresAt", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(caster);
            Assert.That(expires - started, Is.EqualTo(6f).Within(.001f));
            equipment.Unequip(EquipmentSlot.Amulet);
            equipment.Unequip(EquipmentSlot.Boots);
            baseAttack = equipment.BuildEffectiveStats(controller.BaseStats).Get(StatType.AttackPower);
            Assert.That(stats.EffectiveStats.Get(StatType.AttackPower), Is.EqualTo(baseAttack + 10f).Within(.001f));
            Set(caster, "shoutStartedAt", Time.time - 10f);
            equipment.Equip(set.Members[3]); // expired according to original cast time
            foreach (var piece in set.Members) equipment.Equip(piece);
            baseAttack = equipment.BuildEffectiveStats(controller.BaseStats).Get(StatType.AttackPower);
            Assert.That(stats.EffectiveStats.Get(StatType.AttackPower), Is.EqualTo(baseAttack).Within(.001f));
            Assert.That(health.CurrentHealth, Is.EqualTo(31));
            yield return null;
        }

        [UnityTest]
        public IEnumerator AshenRoar_XpFractionAndWornPieces_RestoreAndStayCharacterScoped()
        {
            var set = Resources.Load<ItemSetData>("Set_AshenRoar");
            equipment.Equip(set.Members[0]); equipment.Equip(set.Members[1]);
            var progression = playerObject.GetComponent<PlayerProgression>();
            for (int i = 0; i < 10; i++) progression.AddXp(1);
            Assert.That(progression.ExperienceBonusRemainder, Is.EqualTo(.5d).Within(1e-8));
            Assert.That(save.TrySaveNow(), Is.True);
            Assert.That(save.ContinueRun(), Is.True);
            Assert.That(equipment.Set.CountSetPieces(set), Is.EqualTo(2));
            for (int i = 0; i < 10; i++) progression.AddXp(1);
            int totalXp = progression.Model.XpIntoLevel;
            for (int level = 1; level < progression.Level; level++) totalXp += progression.Model.XpToNext(level);
            Assert.That(totalXp, Is.EqualTo(21));
            ActiveCharacter.Activate(characterB, roster);
            Assert.That(save.ContinueRun(), Is.True);
            Assert.That(equipment.Set.CountSetPieces(set), Is.Zero);
            Assert.That(progression.ExperienceBonusRemainder, Is.Zero);
            Assert.That(progression.Model.XpIntoLevel, Is.Zero);
            yield return null;
        }

        [UnityTest]
        public IEnumerator AshenRoar_TooltipShowsGreenNameAndAllThresholds_UpdatesOnUnequip()
        {
            yield return LocalizationSettings.InitializationOperation;
            var previous = LocalizationSettings.SelectedLocale;
            try
            {
                LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale("ko");
                yield return null;
                BuildUi().Close();
                var set = Resources.Load<ItemSetData>("Set_AshenRoar");
                foreach (var piece in set.Members) equipment.Equip(piece);
                var rootGo = new GameObject("SetTooltip", typeof(RectTransform));
                rootGo.SetActive(false);
                rootGo.transform.SetParent(canvasObject.transform, false);
                ((RectTransform)rootGo.transform).pivot = new Vector2(0, 1);
                ((RectTransform)rootGo.transform).sizeDelta = Vector2.zero;
                var contentGo = new GameObject("Content", typeof(RectTransform), typeof(Image));
                contentGo.transform.SetParent(rootGo.transform, false);
                contentGo.GetComponent<Image>().color = new Color32(24, 20, 16, 252);
                var titleGo = new GameObject("Name", typeof(RectTransform), typeof(TextMeshProUGUI));
                var bodyGo = new GameObject("Body", typeof(RectTransform), typeof(TextMeshProUGUI));
                titleGo.transform.SetParent(contentGo.transform, false);
                bodyGo.transform.SetParent(contentGo.transform, false);
                var titleText = titleGo.GetComponent<TMP_Text>();
                var bodyText = bodyGo.GetComponent<TMP_Text>();
                var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/Art/Fonts/NotoSerifKR-SemiBold SDF.asset");
                titleText.font = bodyText.font = font;
                titleText.fontSize = 23; bodyText.fontSize = 17;
                var tooltip = rootGo.AddComponent<ItemTooltipUI>();
                Set(tooltip, "content", contentGo); Set(tooltip, "nameText", titleText); Set(tooltip, "bodyText", bodyText);
                rootGo.SetActive(true);
                ItemTooltipUI.ShowEquipped(set.Members[0]);
                Canvas.ForceUpdateCanvases();
                Assert.That(titleText.color, Is.EqualTo(RarityColors.SetColor));
                Assert.That(titleText.text, Does.Contain("잿빛 포효의 검"));
                Assert.That(bodyText.text, Does.Contain("잿빛 포효 (6/6)"));
                Assert.That(bodyText.text, Does.Contain("(2) 경험치 획득량 +5%"));
                Assert.That(bodyText.text, Does.Contain("(4) 피의 포효 버프 강도 +25%"));
                Assert.That(bodyText.text, Does.Contain("(6) 피의 포효 버프 지속시간 +50%"));
                equipment.Unequip(EquipmentSlot.Ring);
                Assert.That(bodyText.text, Does.Contain("잿빛 포효 (5/6)"));
                Assert.That(bodyText.text, Does.Contain("<color=#8C8980>(6)"));
                equipment.Equip(set.Members[5]);
                Canvas.ForceUpdateCanvases();
                var corners = new Vector3[4];
                ((RectTransform)contentGo.transform).GetWorldCorners(corners);
                Assert.That(corners[0].x, Is.GreaterThanOrEqualTo(0));
                Assert.That(corners[2].x, Is.LessThanOrEqualTo(Screen.width));
                tooltip.enabled = false; // center this QA capture without moving the system cursor
                rootGo.transform.position = new Vector3(Screen.width * .5f - 150, Screen.height * .5f + 220, 0);
                Directory.CreateDirectory("Temp/AshenImprints");
                ScreenCapture.CaptureScreenshot("Temp/AshenImprints/ko-set-tooltip.png");
                yield return null;
                yield return null;
                ItemTooltipUI.Hide();
            }
            finally { LocalizationSettings.SelectedLocale = previous; }
        }

        private AshenImprintPanelUI BuildUi()
        {
            canvasObject = new GameObject("ImprintTestCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            var ownerGo = new GameObject("InventoryOwner", typeof(RectTransform));
            ownerGo.transform.SetParent(canvasObject.transform, false);
            var owner = ownerGo.AddComponent<InventoryPanelUI>();
            owner.enabled = false; // install against controlled existing-window references
            var rootGo = new GameObject("InventoryWindow", typeof(RectTransform));
            rootGo.transform.SetParent(ownerGo.transform, false);
            Set(owner, "panelRoot", rootGo);
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/Art/Fonts/NotoSerifKR-SemiBold SDF.asset");
            var slot = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/UI/ItemSlot.prefab").GetComponent<ItemSlotUI>();
            return AshenImprintPanelUI.Install(owner, bag, rootGo, font, slot);
        }

        [UnityTest]
        public IEnumerator Ui_LocalizedProgress_Eligibility_ResultIconAndEscapeCloseFirst()
        {
            yield return LocalizationSettings.InitializationOperation;
            var previous = LocalizationSettings.SelectedLocale;
            try
            {
                LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale("ko");
                yield return null;
                var ui = BuildUi();
                ui.Open(); Canvas.ForceUpdateCanvases();
                var win = canvasObject.transform.Find("AshenImprintsWindow");
                Assert.That(win.Find("Title").GetComponent<TMP_Text>().text, Is.EqualTo("잿빛 각인"));
                Assert.That(win.Find("MilestoneProgress").GetComponent<TMP_Text>().text, Is.EqualTo("0/3"));
                var button = win.Find("Claim").GetComponent<Button>();
                Assert.That(button.interactable, Is.False);
                imprints.Restore(new AshenImprintState { migrationVersion = 1, normalKills = 100, specificEnemyKills = 30, eliteKills = 20 }, null, registry, save);
                Assert.That(win.Find("MilestoneProgress").GetComponent<TMP_Text>().text, Is.EqualTo("3/3"));
                Assert.That(button.interactable, Is.True);
                while (!bag.IsFull) bag.TryAdd(registry.Items[0]);
                button.onClick.Invoke();
                Assert.That(imprints.Model.Claimed, Is.False);
                Assert.That(win.Find("Status").GetComponent<TMP_Text>().text, Is.EqualTo(UiTextSource.Get("ui.imprint.bag_full")));
                Assert.That(button.interactable, Is.True);
                bag.Model.Clear();
                button.onClick.Invoke(); button.onClick.Invoke();
                Assert.That(bag.Count, Is.EqualTo(1));
                Assert.That(button.interactable, Is.False);
                Assert.That(win.Find("Claim/Label").GetComponent<TMP_Text>().text, Is.EqualTo("수령 완료"));
                var slot = win.Find("RewardItem").GetComponent<ItemSlotUI>();
                Assert.That(slot.Item, Is.SameAs(bag.Items[0]));
                Assert.That(win.Find("Status").GetComponent<TMP_Text>().text, Does.Contain(UiTextSource.Get(slot.Item.DisplayNameKey)));
                var pause = canvasObject.AddComponent<PauseMenuUI>();
                pause.enabled = false;
                Assert.That(Call(pause, "CloseOpenWindows"), Is.True);
                Assert.That(ui.IsOpen, Is.False);
                ui.Open();
                for (int i = 0; i < 6; i++)
                {
                    var row = win.Find("Imprint" + i);
                    foreach (TMP_Text text in row.GetComponentsInChildren<TMP_Text>())
                    {
                        text.ForceMeshUpdate();
                        Assert.That(text.isTextOverflowing, Is.False, text.name + ": " + text.text);
                    }
                }
                // Screenshot is transient QA output, outside Assets and never a report document.
                Directory.CreateDirectory("Temp/AshenImprints");
                ScreenCapture.CaptureScreenshot("Temp/AshenImprints/ko-claimed.png");
                yield return null;
                yield return null;
            }
            finally { LocalizationSettings.SelectedLocale = previous; }
        }
    }
}
#endif
