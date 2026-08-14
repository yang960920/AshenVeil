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
    /// Guards the GraveBrute Idle, Walk and Attack 8-direction art contract. Death is
    /// intentionally absent until its authored set arrives; EnemyAnimator drives all three
    /// directional blend trees through the standard locomotion and Attack parameters.
    /// </summary>
    public class GraveBruteIdleArtTests
    {
        private const string SheetFolder = "Assets/_Project/Art/Enemies/GraveBrute/Idle";
        private const string WalkSheetFolder = "Assets/_Project/Art/Enemies/GraveBrute/Walk";
        private const string AttackSheetFolder = "Assets/_Project/Art/Enemies/GraveBrute/Attack";
        private const string AnimFolder = "Assets/_Project/Animation/Enemies/GraveBrute";
        private const string ControllerPath = AnimFolder + "/GraveBrute_Locomotion.controller";
        private const string ControllerGuid = "5f938def723596c4aacc3b0bee3da043";
        private const string EnemyDataPath =
            "Assets/_Project/ScriptableObjects/Enemies/EnemyData_GraveBrute.asset";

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
        public void IdleFolder_ContainsOnlyTheEightDeliveredDirectionSheets()
        {
            string[] pngNames = Directory.GetFiles(SheetFolder, "*.png")
                .Select(Path.GetFileName)
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            string[] expected = Suffixes.Select(suffix => $"GraveBrute_Idle8_{suffix}.png")
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            CollectionAssert.AreEqual(expected, pngNames,
                "Preview, GIF, ZIP, metadata or non-Idle sheets must not enter Unity Assets.");
        }

        [Test]
        public void WalkFolder_ContainsOnlyTheEightDeliveredDirectionSheets()
        {
            string[] pngNames = Directory.GetFiles(WalkSheetFolder, "*.png")
                .Select(Path.GetFileName)
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            string[] expected = Suffixes.Select(suffix => $"GraveBrute_Walk8_{suffix}.png")
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            CollectionAssert.AreEqual(expected, pngNames,
                "Preview, GIF, ZIP, metadata or non-Walk sheets must not enter Unity Assets.");
        }

        [Test]
        public void AttackFolder_ContainsOnlyTheEightDeliveredDirectionSheets()
        {
            string[] pngNames = Directory.GetFiles(AttackSheetFolder, "*.png")
                .Select(Path.GetFileName)
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            string[] expected = Suffixes.Select(suffix => $"GraveBrute_Attack8_{suffix}.png")
                .OrderBy(name => name, System.StringComparer.Ordinal)
                .ToArray();
            CollectionAssert.AreEqual(expected, pngNames,
                "Preview, ZIP, metadata, Blender files and source frames must not enter Assets.");
        }

        [Test]
        public void IdleSheets_AreFullResolutionAndSliceInto64OrderedSprites()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{SheetFolder}/GraveBrute_Idle8_{suffix}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, $"Missing texture importer for {path}.");
                Assert.AreEqual(TextureImporterType.Sprite, importer.textureType);
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode);
                Assert.AreEqual(178f, importer.spritePixelsPerUnit, 0.0001f,
                    "PPU 178 compensates for the ortho 1.75 safety camera; never use 256.");
                Assert.AreEqual(4096, importer.maxTextureSize);
                Assert.AreEqual(TextureImporterCompression.CompressedHQ,
                    importer.textureCompression);
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.IsTrue(importer.alphaIsTransparency);

                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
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
                    Assert.AreEqual($"GraveBrute_Idle8_{suffix}_{frame:00}", sprite.name);
                    Assert.AreEqual(512f, sprite.rect.width);
                    Assert.AreEqual(512f, sprite.rect.height);
                    Assert.AreEqual((frame % 8) * 512f, sprite.rect.x,
                        $"{sprite.name} must follow row-major X order.");
                    Assert.AreEqual(4096f - ((frame / 8) + 1) * 512f, sprite.rect.y,
                        $"{sprite.name} must follow top-to-bottom row-major Y order.");
                    Assert.AreEqual(178f, sprite.pixelsPerUnit, 0.0001f);

                    Vector2 normalizedPivot = sprite.pivot / sprite.rect.size;
                    Assert.AreEqual(0.5f, normalizedPivot.x, 0.0001f);
                    Assert.AreEqual(0.265557289f, normalizedPivot.y, 0.0001f,
                        $"{sprite.name} must keep the fixed projected-world-origin pivot.");
                }
            }
        }

        [Test]
        public void WalkSheets_AreFullResolutionAndSliceInto32OrderedSprites()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{WalkSheetFolder}/GraveBrute_Walk8_{suffix}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, $"Missing texture importer for {path}.");
                Assert.AreEqual(TextureImporterType.Sprite, importer.textureType);
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode);
                Assert.AreEqual(178f, importer.spritePixelsPerUnit, 0.0001f);
                Assert.AreEqual(4096, importer.maxTextureSize);
                Assert.AreEqual(TextureImporterCompression.CompressedHQ,
                    importer.textureCompression);
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.IsTrue(importer.alphaIsTransparency);

                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture);
                Assert.AreEqual(4096, texture.width);
                Assert.AreEqual(2048, texture.height);

                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                    .OfType<Sprite>()
                    .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                    .ToArray();
                Assert.AreEqual(32, sprites.Length, $"{suffix} must contain 32 sprites.");
                for (int frame = 0; frame < sprites.Length; frame++)
                {
                    Sprite sprite = sprites[frame];
                    Assert.AreEqual($"GraveBrute_Walk8_{suffix}_{frame:00}", sprite.name);
                    Assert.AreEqual(512f, sprite.rect.width);
                    Assert.AreEqual(512f, sprite.rect.height);
                    Assert.AreEqual((frame % 8) * 512f, sprite.rect.x,
                        $"{sprite.name} must follow row-major X order.");
                    Assert.AreEqual(2048f - ((frame / 8) + 1) * 512f, sprite.rect.y,
                        $"{sprite.name} must follow top-to-bottom row-major Y order.");
                    Assert.AreEqual(178f, sprite.pixelsPerUnit, 0.0001f);

                    Vector2 normalizedPivot = sprite.pivot / sprite.rect.size;
                    Assert.AreEqual(0.5f, normalizedPivot.x, 0.0001f);
                    Assert.AreEqual(0.265557289f, normalizedPivot.y, 0.0001f,
                        $"{sprite.name} must share Idle's fixed projected-world-origin pivot.");
                }
            }
        }

        [Test]
        public void AttackSheets_AreFullResolutionAndSliceInto32OrderedSprites()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AttackSheetFolder}/GraveBrute_Attack8_{suffix}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, $"Missing texture importer for {path}.");
                Assert.AreEqual(TextureImporterType.Sprite, importer.textureType);
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode);
                Assert.AreEqual(178f, importer.spritePixelsPerUnit, 0.0001f);
                Assert.AreEqual(4096, importer.maxTextureSize);
                Assert.AreEqual(TextureImporterCompression.CompressedHQ,
                    importer.textureCompression);
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.IsTrue(importer.alphaIsTransparency);

                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture);
                Assert.AreEqual(4096, texture.width);
                Assert.AreEqual(2048, texture.height);

                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                    .OfType<Sprite>()
                    .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                    .ToArray();
                Assert.AreEqual(32, sprites.Length, $"{suffix} must contain 32 sprites.");
                for (int frame = 0; frame < sprites.Length; frame++)
                {
                    Sprite sprite = sprites[frame];
                    Assert.AreEqual($"GraveBrute_Attack8_{suffix}_{frame:00}", sprite.name);
                    Assert.AreEqual(512f, sprite.rect.width);
                    Assert.AreEqual(512f, sprite.rect.height);
                    Assert.AreEqual((frame % 8) * 512f, sprite.rect.x,
                        $"{sprite.name} must follow row-major X order.");
                    Assert.AreEqual(2048f - ((frame / 8) + 1) * 512f, sprite.rect.y,
                        $"{sprite.name} must follow top-to-bottom row-major Y order.");
                    Assert.AreEqual(178f, sprite.pixelsPerUnit, 0.0001f);

                    Vector2 normalizedPivot = sprite.pivot / sprite.rect.size;
                    Assert.AreEqual(0.5f, normalizedPivot.x, 0.0001f);
                    Assert.AreEqual(0.265557289f, normalizedPivot.y, 0.0001f,
                        $"{sprite.name} must share the fixed Idle/Walk world-origin pivot.");
                }
            }
        }

        [Test]
        public void IdleClips_LoopAtSourceTimingWithAll64FramesInRowMajorOrder()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/GraveBrute_Idle8_{suffix}.anim";
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, $"Missing clip at {path}.");
                Assert.AreEqual(4.496487f, clip.frameRate, 0.00001f);
                Assert.IsTrue(AnimationUtility.GetAnimationClipSettings(clip).loopTime);

                EditorCurveBinding binding =
                    AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] keys =
                    AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(64, keys.Length);
                Assert.AreEqual(14.233333f, keys.Length / clip.frameRate, 0.001f,
                    "The 64 sampled frames must preserve the source loop duration.");
                for (int frame = 0; frame < keys.Length; frame++)
                {
                    Assert.AreEqual(frame / clip.frameRate, keys[frame].time, 0.0001f);
                    Assert.AreEqual($"GraveBrute_Idle8_{suffix}_{frame:00}",
                        ((Sprite)keys[frame].value).name);
                }
            }
        }

        [Test]
        public void WalkClips_LoopAtSourceTimingWithAll32FramesInRowMajorOrder()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/GraveBrute_Walk8_{suffix}.anim";
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, $"Missing clip at {path}.");
                Assert.AreEqual(22.325581f, clip.frameRate, 0.00001f);
                Assert.IsTrue(AnimationUtility.GetAnimationClipSettings(clip).loopTime);

                EditorCurveBinding binding =
                    AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] keys =
                    AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(32, keys.Length);
                Assert.AreEqual(1.433333f, keys.Length / clip.frameRate, 0.001f,
                    "The 32 sampled frames must preserve the source loop duration.");
                for (int frame = 0; frame < keys.Length; frame++)
                {
                    Assert.AreEqual(frame / clip.frameRate, keys[frame].time, 0.0001f);
                    Assert.AreEqual($"GraveBrute_Walk8_{suffix}_{frame:00}",
                        ((Sprite)keys[frame].value).name);
                }
            }
        }

        [Test]
        public void AttackClips_PlayOnceAtSourceTimingWithAll32FramesInRowMajorOrder()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/GraveBrute_Attack8_{suffix}.anim";
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, $"Missing clip at {path}.");
                Assert.AreEqual(28.235294f, clip.frameRate, 0.00001f);
                Assert.IsFalse(AnimationUtility.GetAnimationClipSettings(clip).loopTime,
                    $"{clip.name} must play only once.");

                EditorCurveBinding binding =
                    AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] keys =
                    AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(32, keys.Length);
                Assert.AreEqual(1.133333f, keys.Length / clip.frameRate, 0.001f,
                    "The 32 sampled frames must preserve the delivered attack duration.");
                for (int frame = 0; frame < keys.Length; frame++)
                {
                    Assert.AreEqual(frame / clip.frameRate, keys[frame].time, 0.0001f);
                    Assert.AreEqual($"GraveBrute_Attack8_{suffix}_{frame:00}",
                        ((Sprite)keys[frame].value).name);
                }
            }
        }

        [Test]
        public void Controller_HasIdleWalkAttackWithExactParametersAndDirectDirectionMappings()
        {
            Assert.AreEqual(ControllerGuid, AssetDatabase.AssetPathToGUID(ControllerPath),
                "The controller must be rebuilt in place so its GUID remains stable.");
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            Assert.IsNotNull(controller);

            CollectionAssert.AreEquivalent(
                new[] { "Speed", "DirX", "DirY", "LocomotionPlayback", "Attack" },
                controller.parameters.Select(parameter => parameter.name).ToArray());
            Assert.AreEqual(5, controller.parameters.Length);
            Assert.AreEqual(4, controller.parameters.Count(parameter =>
                parameter.type == AnimatorControllerParameterType.Float));
            Assert.AreEqual(AnimatorControllerParameterType.Trigger,
                controller.parameters.Single(parameter => parameter.name == "Attack").type);
            Assert.AreEqual(0f,
                controller.parameters.Single(parameter => parameter.name == "DirX").defaultFloat);
            Assert.AreEqual(-1f,
                controller.parameters.Single(parameter => parameter.name == "DirY").defaultFloat);
            Assert.AreEqual(1f, controller.parameters
                .Single(parameter => parameter.name == "LocomotionPlayback").defaultFloat);
            Assert.IsFalse(controller.parameters.Any(parameter => parameter.name == "Dead"));

            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            CollectionAssert.AreEquivalent(new[] { "Idle", "Walk", "Attack" },
                stateMachine.states.Select(child => child.state.name).ToArray(),
                "The current delivery must contain Idle/Walk/Attack and no fake Death state.");
            AnimatorState idleState = stateMachine.states.Single(child =>
                child.state.name == "Idle").state;
            AnimatorState walkState = stateMachine.states.Single(child =>
                child.state.name == "Walk").state;
            AnimatorState attackState = stateMachine.states.Single(child =>
                child.state.name == "Attack").state;
            Assert.AreEqual("Idle", idleState.name);
            Assert.AreEqual(idleState, stateMachine.defaultState);
            Assert.AreEqual(0, stateMachine.anyStateTransitions.Length);
            Assert.IsFalse(idleState.speedParameterActive);
            Assert.IsTrue(walkState.speedParameterActive);
            Assert.AreEqual("LocomotionPlayback", walkState.speedParameter);
            Assert.IsFalse(attackState.speedParameterActive,
                "Attack must keep its authored frame rate without LocomotionPlayback.");

            AssertDirectionalTree(idleState, "Idle8", "GraveBrute_Idle8");
            AssertDirectionalTree(walkState, "Walk8", "GraveBrute_Walk8");
            AssertDirectionalTree(attackState, "Attack8", "GraveBrute_Attack8");

            var idleTree = (BlendTree)idleState.motion;
            ChildMotion south = idleTree.children.Single(child =>
                child.position == new Vector2(0f, -1f));
            Assert.AreEqual("GraveBrute_Idle8_S", south.motion.name,
                "Default DirX=0/DirY=-1 must display the S clip.");

            Assert.AreEqual(2, idleState.transitions.Length);
            Assert.AreEqual(2, walkState.transitions.Length);
            AssertAttackTransition(idleState.transitions[0], attackState, "Idle");
            AssertAttackTransition(walkState.transitions[0], attackState, "Walk");
            AssertSpeedTransition(idleState.transitions[1], walkState,
                AnimatorConditionMode.Greater);
            AssertSpeedTransition(walkState.transitions[1], idleState,
                AnimatorConditionMode.Less);

            Assert.AreEqual(1, attackState.transitions.Length);
            AnimatorStateTransition attackToIdle = attackState.transitions.Single();
            Assert.AreEqual(idleState, attackToIdle.destinationState);
            Assert.IsTrue(attackToIdle.hasExitTime);
            Assert.AreEqual(1f, attackToIdle.exitTime, 0.0001f);
            Assert.IsTrue(attackToIdle.hasFixedDuration);
            Assert.AreEqual(0f, attackToIdle.duration, 0.0001f);
            Assert.AreEqual(0, attackToIdle.conditions.Length);
        }

        [Test]
        public void EnemyAnimator_MovementUpdatesDirectionAndWalkPlaybackParameters()
        {
            var data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            Assert.IsNotNull(data);
            var gameObject = new GameObject("GraveBrute EnemyAnimator contract test");
            try
            {
                var animator = gameObject.AddComponent<Animator>();
                var body = gameObject.AddComponent<Rigidbody2D>();
                var enemyAnimator = gameObject.AddComponent<EnemyAnimator>();
                enemyAnimator.Configure(data);
                Assert.AreEqual(data.AnimatorController, animator.runtimeAnimatorController);

                MethodInfo update = typeof(EnemyAnimator).GetMethod(
                    "Update", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(update);
                for (int i = 0; i < BlendPositions.Length; i++)
                {
                    body.linearVelocity = BlendPositions[i];
                    update.Invoke(enemyAnimator, null);
                    Assert.AreEqual(BlendPositions[i].magnitude,
                        animator.GetFloat("Speed"), 0.0001f);
                    Assert.AreEqual(BlendPositions[i].x,
                        animator.GetFloat("DirX"), 0.0001f);
                    Assert.AreEqual(BlendPositions[i].y,
                        animator.GetFloat("DirY"), 0.0001f,
                        $"Movement toward {Suffixes[i]} must select that direction's Walk clip.");
                    Assert.AreEqual(BlendPositions[i].magnitude / data.MoveSpeed,
                        animator.GetFloat("LocomotionPlayback"), 0.0001f,
                        "Walk playback must follow the clamped velocity/base-speed ratio.");
                }
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
            }
        }

        [Test]
        public void EnemyAnimator_ConfigureDetectsAttackAndContactEventUpdatesFacing()
        {
            var data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            Assert.IsNotNull(data);
            var gameObject = new GameObject("GraveBrute contact attack contract test");
            try
            {
                var animator = gameObject.AddComponent<Animator>();
                gameObject.AddComponent<Rigidbody2D>();
                var enemyController = gameObject.AddComponent<EnemyController>();
                var enemyAnimator = gameObject.AddComponent<EnemyAnimator>();
                enemyAnimator.Configure(data);

                FieldInfo hasAttackField = typeof(EnemyAnimator).GetField(
                    "hasAttackParameter", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(hasAttackField);
                Assert.IsTrue((bool)hasAttackField.GetValue(enemyAnimator),
                    "Configure must detect the controller's Attack Trigger.");

                // AddComponent does not dispatch MonoBehaviour lifecycle callbacks in this
                // EditMode test context, so invoke the normal enable hook explicitly before
                // verifying the real EnemyController event subscription.
                MethodInfo onEnable = typeof(EnemyAnimator).GetMethod(
                    "OnEnable", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(onEnable);
                onEnable.Invoke(enemyAnimator, null);

                FieldInfo contactEventField = typeof(EnemyController).GetField(
                    "OnContactAttack", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.IsNotNull(contactEventField);
                var contactAttack = contactEventField.GetValue(enemyController)
                    as System.Action<Vector2>;
                Assert.IsNotNull(contactAttack,
                    "Enabled EnemyAnimator must subscribe to EnemyController.OnContactAttack.");

                Vector2 direction = new Vector2(-0.6f, 0.8f);
                contactAttack.Invoke(direction);
                Assert.AreEqual(direction.x, animator.GetFloat("DirX"), 0.0001f);
                Assert.AreEqual(direction.y, animator.GetFloat("DirY"), 0.0001f,
                    "A landed contact attack must face the player before firing Attack.");
            }
            finally
            {
                Object.DestroyImmediate(gameObject);
            }
        }

        private static void AssertDirectionalTree(
            AnimatorState state, string expectedTreeName, string clipPrefix)
        {
            var tree = state.motion as BlendTree;
            Assert.IsNotNull(tree, $"{state.name} must use a BlendTree.");
            Assert.AreEqual(expectedTreeName, tree.name);
            Assert.AreEqual(BlendTreeType.SimpleDirectional2D, tree.blendType);
            Assert.AreEqual("DirX", tree.blendParameter);
            Assert.AreEqual("DirY", tree.blendParameterY);
            Assert.AreEqual(8, tree.children.Length);
            for (int i = 0; i < Suffixes.Length; i++)
            {
                ChildMotion child = tree.children.Single(candidate =>
                    candidate.motion.name == $"{clipPrefix}_{Suffixes[i]}");
                Assert.AreEqual(BlendPositions[i], child.position,
                    $"{Suffixes[i]} must use its directly rendered direction without mirroring.");
            }
        }

        private static void AssertSpeedTransition(AnimatorStateTransition transition,
            AnimatorState destination, AnimatorConditionMode mode)
        {
            Assert.AreEqual(destination, transition.destinationState);
            Assert.IsFalse(transition.hasExitTime);
            Assert.IsTrue(transition.hasFixedDuration);
            Assert.AreEqual(0f, transition.duration);
            Assert.AreEqual(1, transition.conditions.Length);
            AnimatorCondition condition = transition.conditions.Single();
            Assert.AreEqual("Speed", condition.parameter);
            Assert.AreEqual(mode, condition.mode);
            Assert.AreEqual(0.1f, condition.threshold, 0.0001f);
        }

        private static void AssertAttackTransition(AnimatorStateTransition transition,
            AnimatorState destination, string sourceState)
        {
            Assert.AreEqual(destination, transition.destinationState,
                $"{sourceState}'s first transition must prioritize Attack.");
            Assert.IsFalse(transition.hasExitTime);
            Assert.IsTrue(transition.hasFixedDuration);
            Assert.AreEqual(0f, transition.duration, 0.0001f);
            Assert.AreEqual(1, transition.conditions.Length);
            AnimatorCondition condition = transition.conditions.Single();
            Assert.AreEqual("Attack", condition.parameter);
            Assert.AreEqual(AnimatorConditionMode.If, condition.mode);
        }

        [Test]
        public void EnemyData_UsesControllerAndWhiteTintWithoutGameplayDrift()
        {
            var data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            Assert.IsNotNull(data);
            Assert.AreEqual("enemy.grave_brute.name", data.DisplayNameKey);
            Assert.AreEqual(Color.white, data.Tint);
            Assert.IsNotNull(data.AnimatorController);
            Assert.AreEqual(ControllerPath, AssetDatabase.GetAssetPath(data.AnimatorController));

            Assert.AreEqual(90f, data.MaxHealth);
            Assert.AreEqual(4f, data.Defense);
            Assert.AreEqual(1.8f, data.MoveSpeed);
            Assert.AreEqual(14f, data.ContactDamage);
            Assert.AreEqual(1.4f, data.AttackCooldown);
            Assert.AreEqual(1.5f, data.MeleeRange);
            Assert.AreEqual(20, data.XpReward);
            Assert.AreEqual(9f, data.DetectionRadius);
            Assert.AreEqual(12f, data.DeaggroRadius);
            Assert.AreEqual(1.4f, data.Scale);
            Assert.AreEqual(1f, data.LocomotionPlaybackMultiplier);
            Assert.AreEqual(0f, data.DeathPresentationSeconds);
            Assert.AreEqual(0f, data.KeepDistance);
            Assert.AreEqual(0f, data.FireRange);
            Assert.AreEqual(0f, data.ProjectileDamage);
            Assert.AreEqual(8f, data.ProjectileSpeed);
            Assert.AreEqual(2.5f, data.ProjectileCooldown);
            Assert.AreEqual(0f, data.RangedAttackMoveLockDuration);
            Assert.IsNull(data.ProjectileSprite);
            Assert.AreEqual(0f, data.ExplosionDamage);
            Assert.AreEqual(0f, data.ExplosionRadius);
            Assert.AreEqual(0f, data.AuraRadius);
            Assert.AreEqual(1f, data.AuraSpeedMultiplier);
            Assert.AreEqual(0f, data.PulseDamage);
            Assert.AreEqual(0f, data.PulseRadius);
            Assert.AreEqual(4f, data.PulseInterval);
            Assert.IsFalse(data.IsElite);
        }
    }
}
