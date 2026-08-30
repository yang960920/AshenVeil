using System.IO;
using System.Linq;
using System.Reflection;
using AshenVeil.Enemy;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.Tests
{
    /// <summary>
    /// Guards the eight directly-rendered Cursed Captain Idle/Walk/Bayonet Stab/Dying Backwards
    /// directions and their locomotion, contact-hit and authored-death integration.
    /// </summary>
    public class CursedCaptainAttackArtTests
    {
        private const string SheetFolder =
            "Assets/_Project/Art/Enemies/CursedCaptain/Attack";
        private const string IdleSheetFolder =
            "Assets/_Project/Art/Enemies/CursedCaptain/Idle";
        private const string WalkSheetFolder =
            "Assets/_Project/Art/Enemies/CursedCaptain/Walk";
        private const string DeathSheetFolder =
            "Assets/_Project/Art/Enemies/CursedCaptain/Death";
        private const string AnimFolder =
            "Assets/_Project/Animation/Enemies/CursedCaptain";
        private const string ControllerPath =
            AnimFolder + "/CursedCaptain_Attack.controller";
        private const string EnemyDataPath =
            "Assets/_Project/ScriptableObjects/Enemies/EnemyData_CursedCaptain.asset";

        private static readonly string[] Suffixes =
            { "SE", "S", "SW", "W", "NW", "N", "NE", "E" };

        private static readonly Vector2[] BlendPositions =
        {
            new Vector2(0.7071f, -0.7071f),
            new Vector2(0f, -1f),
            new Vector2(-0.7071f, -0.7071f),
            new Vector2(-1f, 0f),
            new Vector2(-0.7071f, 0.7071f),
            new Vector2(0f, 1f),
            new Vector2(0.7071f, 0.7071f),
            new Vector2(1f, 0f),
        };

        [Test]
        public void AttackFolder_ContainsOnlyEightTransparentDirectionSheets()
        {
            string[] actual = Directory.GetFiles(SheetFolder, "*.png")
                .Select(Path.GetFileName)
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            string[] expected = Suffixes
                .Select(suffix => $"CursedCaptain_Attack8_{suffix}.png")
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            CollectionAssert.AreEqual(expected, actual,
                "GIF, previews, FBX files and raw frames must stay out of Unity Assets.");

            foreach (string path in Directory.GetFiles(SheetFolder, "*.png"))
            {
                byte[] header = File.ReadAllBytes(path).Take(26).ToArray();
                Assert.AreEqual(6, header[25],
                    $"{path} must remain an RGBA PNG with transparent-background support.");
            }
        }

        [Test]
        public void AttackSheets_KeepFixedCameraGridPivotAndTwentyFourSprites()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{SheetFolder}/CursedCaptain_Attack8_{suffix}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, $"Missing texture importer for {path}.");
                Assert.AreEqual(TextureImporterType.Sprite, importer.textureType);
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode);
                Assert.AreEqual(128f, importer.spritePixelsPerUnit, 0.0001f);
                Assert.AreEqual(4096, importer.maxTextureSize);
                Assert.AreEqual(TextureImporterCompression.CompressedHQ,
                    importer.textureCompression);
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.IsTrue(importer.alphaIsTransparency);

                Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture);
                Assert.AreEqual(4096, texture.width);
                Assert.AreEqual(1536, texture.height);

                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                    .OfType<Sprite>()
                    .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                    .ToArray();
                Assert.AreEqual(24, sprites.Length, $"{suffix} must contain 24 sprites.");
                for (int frame = 0; frame < sprites.Length; frame++)
                {
                    Sprite sprite = sprites[frame];
                    Assert.AreEqual($"CursedCaptain_Attack8_{suffix}_{frame:00}", sprite.name);
                    Assert.AreEqual(512f, sprite.rect.width);
                    Assert.AreEqual(512f, sprite.rect.height);
                    Assert.AreEqual((frame % 8) * 512f, sprite.rect.x);
                    Assert.AreEqual(1536f - ((frame / 8) + 1) * 512f, sprite.rect.y);
                    Assert.AreEqual(128f, sprite.pixelsPerUnit, 0.0001f);
                    Vector2 pivot = sprite.pivot / sprite.rect.size;
                    Assert.AreEqual(0.5f, pivot.x, 0.0001f);
                    Assert.AreEqual(0.342f, pivot.y, 0.0001f,
                        "Every direction must keep the fixed projected world-origin pivot.");
                }
            }
        }

        [Test]
        public void DeathFolder_ContainsOnlyEightTransparentDirectionSheets()
        {
            string[] actual = Directory.GetFiles(DeathSheetFolder, "*.png")
                .Select(Path.GetFileName)
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            string[] expected = Suffixes
                .Select(suffix => $"CursedCaptain_Death8_{suffix}.png")
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            CollectionAssert.AreEqual(expected, actual,
                "GIF, previews, FBX files and raw frames must stay out of Unity Assets.");

            foreach (string path in Directory.GetFiles(DeathSheetFolder, "*.png"))
            {
                byte[] header = File.ReadAllBytes(path).Take(26).ToArray();
                Assert.AreEqual(6, header[25],
                    $"{path} must remain an RGBA PNG with transparent-background support.");
            }
        }

        [Test]
        public void DeathSheets_KeepFixedCameraGridPivotAndSixtyFourSprites()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{DeathSheetFolder}/CursedCaptain_Death8_{suffix}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, $"Missing texture importer for {path}.");
                Assert.AreEqual(TextureImporterType.Sprite, importer.textureType);
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode);
                Assert.AreEqual(128f, importer.spritePixelsPerUnit, 0.0001f);
                Assert.AreEqual(4096, importer.maxTextureSize);
                Assert.AreEqual(TextureImporterCompression.CompressedHQ,
                    importer.textureCompression);
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.IsTrue(importer.alphaIsTransparency);

                Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture);
                Assert.AreEqual(4096, texture.width);
                Assert.AreEqual(4096, texture.height);

                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                    .OfType<Sprite>()
                    .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                    .ToArray();
                Assert.AreEqual(64, sprites.Length, $"{suffix} must contain 64 sprites.");
                for (int frame = 0; frame < sprites.Length; frame++)
                {
                    Sprite sprite = sprites[frame];
                    Assert.AreEqual($"CursedCaptain_Death8_{suffix}_{frame:00}", sprite.name);
                    Assert.AreEqual(512f, sprite.rect.width);
                    Assert.AreEqual(512f, sprite.rect.height);
                    Assert.AreEqual((frame % 8) * 512f, sprite.rect.x);
                    Assert.AreEqual(4096f - ((frame / 8) + 1) * 512f, sprite.rect.y);
                    Assert.AreEqual(128f, sprite.pixelsPerUnit, 0.0001f);
                    Vector2 pivot = sprite.pivot / sprite.rect.size;
                    Assert.AreEqual(0.5f, pivot.x, 0.0001f);
                    Assert.AreEqual(0.342f, pivot.y, 0.0001f,
                        "Every direction must keep the fixed projected world-origin pivot.");
                }
            }
        }

        [Test]
        public void IdleFolder_ContainsOnlyEightTransparentDirectionSheets()
        {
            string[] actual = Directory.GetFiles(IdleSheetFolder, "*.png")
                .Select(Path.GetFileName)
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            string[] expected = Suffixes
                .Select(suffix => $"CursedCaptain_Idle8_{suffix}.png")
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            CollectionAssert.AreEqual(expected, actual,
                "GIF, previews, Blend files and raw frames must stay out of Unity Assets.");

            foreach (string path in Directory.GetFiles(IdleSheetFolder, "*.png"))
            {
                byte[] header = File.ReadAllBytes(path).Take(26).ToArray();
                Assert.AreEqual(6, header[25],
                    $"{path} must remain an RGBA PNG with transparent-background support.");
            }
        }

        [Test]
        public void IdleSheets_KeepFixedCameraGridPivotAndSixtyFourSprites()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{IdleSheetFolder}/CursedCaptain_Idle8_{suffix}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, $"Missing texture importer for {path}.");
                Assert.AreEqual(TextureImporterType.Sprite, importer.textureType);
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode);
                Assert.AreEqual(128f, importer.spritePixelsPerUnit, 0.0001f);
                Assert.AreEqual(4096, importer.maxTextureSize);
                Assert.AreEqual(TextureImporterCompression.CompressedHQ,
                    importer.textureCompression);
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.IsTrue(importer.alphaIsTransparency);

                Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture);
                Assert.AreEqual(4096, texture.width);
                Assert.AreEqual(4096, texture.height);

                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                    .OfType<Sprite>()
                    .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                    .ToArray();
                Assert.AreEqual(64, sprites.Length, $"{suffix} must contain 64 sprites.");
                for (int frame = 0; frame < sprites.Length; frame++)
                {
                    Sprite sprite = sprites[frame];
                    Assert.AreEqual($"CursedCaptain_Idle8_{suffix}_{frame:00}", sprite.name);
                    Assert.AreEqual(512f, sprite.rect.width);
                    Assert.AreEqual(512f, sprite.rect.height);
                    Assert.AreEqual((frame % 8) * 512f, sprite.rect.x);
                    Assert.AreEqual(4096f - ((frame / 8) + 1) * 512f, sprite.rect.y);
                    Assert.AreEqual(128f, sprite.pixelsPerUnit, 0.0001f);
                    Vector2 pivot = sprite.pivot / sprite.rect.size;
                    Assert.AreEqual(0.5f, pivot.x, 0.0001f);
                    Assert.AreEqual(0.342f, pivot.y, 0.0001f,
                        "Every direction must keep the fixed projected world-origin pivot.");
                }
            }
        }

        [Test]
        public void WalkFolder_ContainsOnlyEightTransparentDirectionSheets()
        {
            string[] actual = Directory.GetFiles(WalkSheetFolder, "*.png")
                .Select(Path.GetFileName)
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            string[] expected = Suffixes
                .Select(suffix => $"CursedCaptain_Walk8_{suffix}.png")
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            CollectionAssert.AreEqual(expected, actual,
                "GIF, previews, Blend files and raw frames must stay out of Unity Assets.");

            foreach (string path in Directory.GetFiles(WalkSheetFolder, "*.png"))
            {
                byte[] header = File.ReadAllBytes(path).Take(26).ToArray();
                Assert.AreEqual(6, header[25],
                    $"{path} must remain an RGBA PNG with transparent-background support.");
            }
        }

        [Test]
        public void WalkSheets_KeepFixedCameraGridPivotAndFortyOneSprites()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{WalkSheetFolder}/CursedCaptain_Walk8_{suffix}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, $"Missing texture importer for {path}.");
                Assert.AreEqual(TextureImporterType.Sprite, importer.textureType);
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode);
                Assert.AreEqual(128f, importer.spritePixelsPerUnit, 0.0001f);
                Assert.AreEqual(4096, importer.maxTextureSize);
                Assert.AreEqual(TextureImporterCompression.CompressedHQ,
                    importer.textureCompression);
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.IsTrue(importer.alphaIsTransparency);

                Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture);
                Assert.AreEqual(4096, texture.width);
                Assert.AreEqual(3072, texture.height);

                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                    .OfType<Sprite>()
                    .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                    .ToArray();
                Assert.AreEqual(41, sprites.Length, $"{suffix} must contain 41 sprites.");
                for (int frame = 0; frame < sprites.Length; frame++)
                {
                    Sprite sprite = sprites[frame];
                    Assert.AreEqual($"CursedCaptain_Walk8_{suffix}_{frame:00}", sprite.name);
                    Assert.AreEqual(512f, sprite.rect.width);
                    Assert.AreEqual(512f, sprite.rect.height);
                    Assert.AreEqual((frame % 8) * 512f, sprite.rect.x);
                    Assert.AreEqual(3072f - ((frame / 8) + 1) * 512f, sprite.rect.y);
                    Assert.AreEqual(128f, sprite.pixelsPerUnit, 0.0001f);
                    Vector2 pivot = sprite.pivot / sprite.rect.size;
                    Assert.AreEqual(0.5f, pivot.x, 0.0001f);
                    Assert.AreEqual(0.342f, pivot.y, 0.0001f,
                        "Every direction must keep the fixed projected world-origin pivot.");
                }
            }
        }

        [Test]
        public void AttackClips_PlayOnceAtTwentyFourFpsWithAllFramesInOrder()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/CursedCaptain_Attack8_{suffix}.anim";
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, path);
                Assert.AreEqual(24f, clip.frameRate, 0.0001f);
                Assert.IsFalse(AnimationUtility.GetAnimationClipSettings(clip).loopTime,
                    $"{clip.name} must play once and return to Idle.");

                EditorCurveBinding binding =
                    AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] keys =
                    AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(24, keys.Length);
                for (int frame = 0; frame < keys.Length; frame++)
                {
                    Assert.AreEqual(frame / 24f, keys[frame].time, 0.0001f);
                    Assert.AreEqual($"CursedCaptain_Attack8_{suffix}_{frame:00}",
                        ((Sprite)keys[frame].value).name);
                }
            }
        }

        [Test]
        public void IdleClips_LoopAtFifteenFpsWithAllFramesInOrder()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/CursedCaptain_Idle8_{suffix}.anim";
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, path);
                Assert.AreEqual(15f, clip.frameRate, 0.0001f);
                Assert.IsTrue(AnimationUtility.GetAnimationClipSettings(clip).loopTime);
                ObjectReferenceKeyframe[] keys = AnimationUtility.GetObjectReferenceCurve(
                    clip, AnimationUtility.GetObjectReferenceCurveBindings(clip).Single());
                Assert.AreEqual(64, keys.Length);
                for (int frame = 0; frame < keys.Length; frame++)
                {
                    Assert.AreEqual(frame / 15f, keys[frame].time, 0.0001f);
                    Assert.AreEqual($"CursedCaptain_Idle8_{suffix}_{frame:00}",
                        ((Sprite)keys[frame].value).name);
                }
            }
        }

        [Test]
        public void WalkClips_LoopAtThirtyFpsWithAllFramesInOrder()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/CursedCaptain_Walk8_{suffix}.anim";
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, path);
                Assert.AreEqual(30f, clip.frameRate, 0.0001f);
                Assert.IsTrue(AnimationUtility.GetAnimationClipSettings(clip).loopTime);

                EditorCurveBinding binding =
                    AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] keys =
                    AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(41, keys.Length);
                for (int frame = 0; frame < keys.Length; frame++)
                {
                    Assert.AreEqual(frame / 30f, keys[frame].time, 0.0001f);
                    Assert.AreEqual($"CursedCaptain_Walk8_{suffix}_{frame:00}",
                        ((Sprite)keys[frame].value).name);
                }
            }
        }

        [Test]
        public void DeathClips_PlayOnceAtFifteenFpsWithAllFramesInOrder()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/CursedCaptain_Death8_{suffix}.anim";
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, path);
                Assert.AreEqual(15f, clip.frameRate, 0.0001f);
                Assert.IsFalse(AnimationUtility.GetAnimationClipSettings(clip).loopTime,
                    $"{clip.name} must play once and hold its final corpse frame.");

                ObjectReferenceKeyframe[] keys = AnimationUtility.GetObjectReferenceCurve(
                    clip, AnimationUtility.GetObjectReferenceCurveBindings(clip).Single());
                Assert.AreEqual(64, keys.Length);
                for (int frame = 0; frame < keys.Length; frame++)
                {
                    Assert.AreEqual(frame / 15f, keys[frame].time, 0.0001f);
                    Assert.AreEqual($"CursedCaptain_Death8_{suffix}_{frame:00}",
                        ((Sprite)keys[frame].value).name);
                }
            }
        }

        [Test]
        public void Controller_UsesDirectEightDirectionIdleWalkAttackAndDeathTrees()
        {
            AnimatorController controller =
                AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            Assert.IsNotNull(controller);
            CollectionAssert.AreEquivalent(
                new[] { "Speed", "DirX", "DirY", "LocomotionPlayback", "Attack", "Dead" },
                controller.parameters.Select(parameter => parameter.name));
            Assert.AreEqual(6, controller.parameters.Length);
            Assert.AreEqual(AnimatorControllerParameterType.Trigger,
                controller.parameters.Single(parameter => parameter.name == "Attack").type);
            Assert.AreEqual(AnimatorControllerParameterType.Bool,
                controller.parameters.Single(parameter => parameter.name == "Dead").type);
            Assert.AreEqual(-1f,
                controller.parameters.Single(parameter => parameter.name == "DirY").defaultFloat);
            Assert.AreEqual(1f, controller.parameters.Single(parameter =>
                parameter.name == "LocomotionPlayback").defaultFloat);

            AnimatorStateMachine stateMachine = controller.layers.Single().stateMachine;
            CollectionAssert.AreEquivalent(new[] { "Idle", "Walk", "Attack", "Death" },
                stateMachine.states.Select(child => child.state.name));
            AnimatorState idle = stateMachine.states.Single(child =>
                child.state.name == "Idle").state;
            AnimatorState attack = stateMachine.states.Single(child =>
                child.state.name == "Attack").state;
            AnimatorState walk = stateMachine.states.Single(child =>
                child.state.name == "Walk").state;
            AnimatorState death = stateMachine.states.Single(child =>
                child.state.name == "Death").state;
            Assert.AreSame(idle, stateMachine.defaultState);
            AssertDirectionalTree(idle, "Idle8", "CursedCaptain_Idle8_");
            AssertDirectionalTree(walk, "Walk8", "CursedCaptain_Walk8_");
            AssertDirectionalTree(attack, "Attack8", "CursedCaptain_Attack8_");
            AssertDirectionalTree(death, "Death8", "CursedCaptain_Death8_");
            Assert.IsTrue(walk.speedParameterActive);
            Assert.AreEqual("LocomotionPlayback", walk.speedParameter);

            AnimatorStateTransition idleToAttack = idle.transitions.Single(transition =>
                transition.destinationState == attack);
            Assert.AreSame(attack, idleToAttack.destinationState);
            Assert.IsFalse(idleToAttack.hasExitTime);
            Assert.AreEqual(0f, idleToAttack.duration, 0.0001f);
            Assert.AreEqual("Attack", idleToAttack.conditions.Single().parameter);
            Assert.AreEqual(AnimatorConditionMode.If, idleToAttack.conditions.Single().mode);

            AnimatorStateTransition walkToAttack = walk.transitions.Single(transition =>
                transition.destinationState == attack);
            Assert.IsFalse(walkToAttack.hasExitTime);
            Assert.AreEqual(0f, walkToAttack.duration, 0.0001f);
            Assert.AreEqual("Attack", walkToAttack.conditions.Single().parameter);

            AnimatorStateTransition idleToWalk = idle.transitions.Single(transition =>
                transition.destinationState == walk);
            Assert.IsFalse(idleToWalk.hasExitTime);
            Assert.AreEqual(0f, idleToWalk.duration, 0.0001f);
            Assert.AreEqual("Speed", idleToWalk.conditions.Single().parameter);
            Assert.AreEqual(AnimatorConditionMode.Greater,
                idleToWalk.conditions.Single().mode);
            Assert.AreEqual(0.1f, idleToWalk.conditions.Single().threshold, 0.0001f);

            AnimatorStateTransition walkToIdle = walk.transitions.Single(transition =>
                transition.destinationState == idle);
            Assert.IsFalse(walkToIdle.hasExitTime);
            Assert.AreEqual(0f, walkToIdle.duration, 0.0001f);
            Assert.AreEqual("Speed", walkToIdle.conditions.Single().parameter);
            Assert.AreEqual(AnimatorConditionMode.Less,
                walkToIdle.conditions.Single().mode);
            Assert.AreEqual(0.1f, walkToIdle.conditions.Single().threshold, 0.0001f);

            AnimatorStateTransition attackToIdle = attack.transitions.Single();
            Assert.AreSame(idle, attackToIdle.destinationState);
            Assert.IsTrue(attackToIdle.hasExitTime);
            Assert.AreEqual(1f, attackToIdle.exitTime, 0.0001f);
            Assert.AreEqual(0f, attackToIdle.duration, 0.0001f);
            Assert.IsEmpty(death.transitions,
                "Death must hold the final frame and never return to locomotion.");
            AnimatorStateTransition anyToDeath = stateMachine.anyStateTransitions.Single();
            Assert.AreSame(death, anyToDeath.destinationState);
            Assert.IsFalse(anyToDeath.hasExitTime);
            Assert.AreEqual(0f, anyToDeath.duration, 0.0001f);
            Assert.IsFalse(anyToDeath.canTransitionToSelf,
                "A persistent Dead bool must not restart Death every frame.");
            Assert.AreEqual("Dead", anyToDeath.conditions.Single().parameter);
            Assert.AreEqual(AnimatorConditionMode.If, anyToDeath.conditions.Single().mode);
        }

        [Test]
        public void EnemyData_UsesAttackControllerAndPreservesGameplayValues()
        {
            EnemyData data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            Assert.IsNotNull(data);
            Assert.AreEqual("enemy.cursed_captain.name", data.DisplayNameKey);
            Assert.AreEqual(Color.white, data.Tint);
            Assert.AreEqual(ControllerPath, AssetDatabase.GetAssetPath(data.AnimatorController));
            Assert.IsTrue(data.UseEightDirectionFacingHysteresis);
            Assert.AreEqual(6f, data.DirectionHysteresisDegrees, 0.0001f);

            Assert.AreEqual(180f, data.MaxHealth);
            Assert.AreEqual(4f, data.Defense);
            Assert.AreEqual(2.6f, data.MoveSpeed);
            Assert.AreEqual(12f, data.ContactDamage);
            Assert.AreEqual(1f, data.AttackCooldown);
            Assert.AreEqual(1.5f, data.MeleeRange);
            Assert.AreEqual(28, data.XpReward); // stage-1 prototype XP (plan section 4: 40 -> 28)
            Assert.AreEqual(9f, data.DetectionRadius);
            Assert.AreEqual(12f, data.DeaggroRadius);
            Assert.AreEqual(1.5f, data.Scale);
            Assert.AreEqual(4f, data.AuraRadius);
            Assert.AreEqual(1.35f, data.AuraSpeedMultiplier);
            Assert.IsTrue(data.IsElite);
            Assert.AreEqual(64f / 15f, data.DeathPresentationSeconds, 0.0001f);
        }

        [Test]
        public void ContactAttack_SnapsToAuthoredSectorAndFiresThroughEnemyAnimator()
        {
            EnemyData data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            Assert.IsNotNull(data);
            var gameObject = new GameObject("Cursed Captain attack contract test");
            try
            {
                Animator animator = gameObject.AddComponent<Animator>();
                gameObject.AddComponent<Rigidbody2D>();
                var controller = gameObject.AddComponent<EnemyController>();
                var enemyAnimator = gameObject.AddComponent<EnemyAnimator>();
                enemyAnimator.Configure(data);

                FieldInfo hasAttackField = typeof(EnemyAnimator).GetField(
                    "hasAttackParameter", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(hasAttackField);
                Assert.IsTrue((bool)hasAttackField.GetValue(enemyAnimator));

                MethodInfo onEnable = typeof(EnemyAnimator).GetMethod(
                    "OnEnable", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(onEnable);
                onEnable.Invoke(enemyAnimator, null);

                FieldInfo contactEventField = typeof(EnemyController).GetField(
                    "OnContactAttack", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(contactEventField);
                var contactAttack = contactEventField.GetValue(controller)
                    as System.Action<Vector2>;
                Assert.IsNotNull(contactAttack);

                contactAttack.Invoke(new Vector2(-0.6f, 0.8f));
                float diagonal = Mathf.Sqrt(0.5f);
                Assert.AreEqual(-diagonal, animator.GetFloat("DirX"), 0.0001f);
                Assert.AreEqual(diagonal, animator.GetFloat("DirY"), 0.0001f,
                    "A direct-rendered Attack must select NW, never blend two camera views.");
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
            }
        }

        private static void AssertDirectionalTree(
            AnimatorState state, string expectedName, string clipPrefix)
        {
            var tree = state.motion as BlendTree;
            Assert.IsNotNull(tree, $"{state.name} must use a BlendTree.");
            Assert.AreEqual(expectedName, tree.name);
            Assert.AreEqual(BlendTreeType.SimpleDirectional2D, tree.blendType);
            Assert.AreEqual("DirX", tree.blendParameter);
            Assert.AreEqual("DirY", tree.blendParameterY);
            Assert.AreEqual(8, tree.children.Length);
            for (int i = 0; i < Suffixes.Length; i++)
            {
                ChildMotion child = tree.children.Single(candidate =>
                    candidate.motion.name == $"{clipPrefix}{Suffixes[i]}");
                Assert.AreEqual(BlendPositions[i], child.position,
                    $"{Suffixes[i]} must use its own rendered direction without mirroring.");
            }
        }
    }
}
