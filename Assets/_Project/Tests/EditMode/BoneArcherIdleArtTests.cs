using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using AshenVeil.Enemy;

namespace AshenVeil.Tests
{
    /// <summary>
    /// Guards the BoneArcher 8-direction Aim Idle + Walk + Attack + Death art contract
    /// (SkeletonArcher render sets, 2026-08-14): slicing
    /// at PPU 213 (the widened-camera compensation - never the shared 256), the fixed
    /// Blender-origin pivot shared by both actions, 6.4fps Idle / 19.5918367fps Walk looping
    /// clip timing plus the 30fps one-shot Attack and 13.3333333fps one-shot Death, the
    /// 4-float + Attack-trigger + Dead-bool animator, the Speed-threshold Idle&lt;-&gt;Walk transitions,
    /// LocomotionPlayback-scaled Walk,
    /// DIRECT direction mapping on all 8 blend positions (no HollowThrall-style E/W mirror),
    /// the stable controller GUID, and EnemyData_BoneArcher wiring with every gameplay value
    /// untouched.
    /// </summary>
    public class BoneArcherIdleArtTests
    {
        private const string SheetFolder = "Assets/_Project/Art/Enemies/BoneArcher/Idle";
        private const string WalkSheetFolder = "Assets/_Project/Art/Enemies/BoneArcher/Walk";
        private const string AttackSheetFolder = "Assets/_Project/Art/Enemies/BoneArcher/Attack";
        private const string DeathSheetFolder = "Assets/_Project/Art/Enemies/BoneArcher/Death";
        private const string ProjectilePath = "Assets/_Project/Art/Enemies/BoneArcher/Projectile/BoneArcher_Projectile.png";
        private const string AshCasterProjectilePath = "Assets/_Project/Art/Enemies/AshCaster/Projectile/AshCaster_Projectile.png";
        private const string AnimFolder = "Assets/_Project/Animation/Enemies/BoneArcher";

        /// <summary>The controller GUID as first committed (3df9352); the builder must rebuild
        /// in place, never delete/recreate the asset.</summary>
        private const string ControllerGuid = "e1ba8d0e22a874c4580b169d59104fa6";
        private const string ControllerPath = AnimFolder + "/BoneArcher_Locomotion.controller";
        private const string EnemyDataPath = "Assets/_Project/ScriptableObjects/Enemies/EnemyData_BoneArcher.asset";

        private static readonly string[] Suffixes = { "SE", "S", "SW", "W", "NW", "N", "NE", "E" };

        /// <summary>Direct compass mapping, index-aligned with Suffixes. E at (1,0) and W at
        /// (-1,0) - the delivered renders already face their own direction, no mirror.</summary>
        private static readonly Vector2[] BlendPositions =
        {
            new Vector2(0.7071f, -0.7071f),  // SE
            new Vector2(0f, -1f),            // S
            new Vector2(-0.7071f, -0.7071f), // SW
            new Vector2(-1f, 0f),            // W
            new Vector2(-0.7071f, 0.7071f),  // NW
            new Vector2(0f, 1f),             // N
            new Vector2(0.7071f, 0.7071f),   // NE
            new Vector2(1f, 0f),             // E
        };

        [Test]
        public void Sheets_AreFullRes4096x2048_AndSliceInto32SpritesWithTheDeliveryPivotAndPpu()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{SheetFolder}/BoneArcher_Idle8_{suffix}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, $"Missing texture importer for {path}.");
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode);
                Assert.AreEqual(213f, importer.spritePixelsPerUnit,
                    $"{suffix}: PPU must stay 213 - the delivery widened the render camera to "
                    + "ortho_scale 1.72 for bow-tip margin, and the shared 256 would shrink "
                    + "the archer ~17% below the approved world size.");
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.IsTrue(importer.alphaIsTransparency);
                Assert.AreEqual(4096, importer.maxTextureSize,
                    $"{suffix}: the 4096px sheet must not be downscaled by the 2048 default.");
                Assert.AreEqual(TextureImporterCompression.CompressedHQ, importer.textureCompression);

                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture, $"Missing texture at {path}.");
                Assert.AreEqual(4096, texture.width, $"{suffix} sheet must import at 4096x2048.");
                Assert.AreEqual(2048, texture.height, $"{suffix} sheet must import at 4096x2048.");

                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
                Assert.AreEqual(32, sprites.Length, $"{suffix} sheet must slice into exactly 32 sprites.");
                foreach (Sprite sprite in sprites)
                {
                    Assert.AreEqual(512f, sprite.rect.width, $"{sprite.name} must be a full-res 512px cell.");
                    Assert.AreEqual(512f, sprite.rect.height, $"{sprite.name} must be a full-res 512px cell.");
                    Vector2 normalizedPivot = sprite.pivot / sprite.rect.size;
                    Assert.AreEqual(0.5f, normalizedPivot.x, 0.0001f, $"{sprite.name} pivot X drifted.");
                    Assert.AreEqual(0.275040567f, normalizedPivot.y, 0.0001f,
                        $"{sprite.name} pivot Y must stay at the Blender world-origin ground line.");
                }
                for (int frame = 0; frame < 32; frame++)
                {
                    string expected = $"BoneArcher_Idle8_{suffix}_{frame:00}";
                    Assert.IsTrue(sprites.Any(s => s.name == expected), $"Missing sprite '{expected}'.");
                }
            }
        }

        [Test]
        public void WalkSheets_AreFullRes4096x2048_AndSliceInto32SpritesWithTheSharedPivotAndPpu()
        {
            // Walk shares the AimIdle camera (metadata: same ortho_scale 1.72), so the same
            // PPU 213 and Blender-origin pivot apply - a drift here would resize or hop the
            // body on every Idle <-> Walk swap.
            foreach (string suffix in Suffixes)
            {
                string path = $"{WalkSheetFolder}/BoneArcher_Walk8_{suffix}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, $"Missing texture importer for {path}.");
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode);
                Assert.AreEqual(213f, importer.spritePixelsPerUnit,
                    $"{suffix}: Walk must keep the AimIdle PPU 213 camera compensation.");
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.IsTrue(importer.alphaIsTransparency);
                Assert.AreEqual(4096, importer.maxTextureSize,
                    $"{suffix}: the 4096px sheet must not be downscaled by the 2048 default.");
                Assert.AreEqual(TextureImporterCompression.CompressedHQ, importer.textureCompression);

                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture, $"Missing texture at {path}.");
                Assert.AreEqual(4096, texture.width, $"{suffix} sheet must import at 4096x2048.");
                Assert.AreEqual(2048, texture.height, $"{suffix} sheet must import at 4096x2048.");

                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
                Assert.AreEqual(32, sprites.Length, $"{suffix} Walk sheet must slice into exactly 32 sprites.");
                foreach (Sprite sprite in sprites)
                {
                    Assert.AreEqual(512f, sprite.rect.width, $"{sprite.name} must be a full-res 512px cell.");
                    Assert.AreEqual(512f, sprite.rect.height, $"{sprite.name} must be a full-res 512px cell.");
                    Vector2 normalizedPivot = sprite.pivot / sprite.rect.size;
                    Assert.AreEqual(0.5f, normalizedPivot.x, 0.0001f, $"{sprite.name} pivot X drifted.");
                    Assert.AreEqual(0.275040567f, normalizedPivot.y, 0.0001f,
                        $"{sprite.name} pivot Y must stay at the shared Blender world-origin ground line.");
                }
                for (int frame = 0; frame < 32; frame++)
                {
                    string expected = $"BoneArcher_Walk8_{suffix}_{frame:00}";
                    Assert.IsTrue(sprites.Any(s => s.name == expected), $"Missing sprite '{expected}'.");
                }
            }
        }

        [Test]
        public void AttackSheets_AreFullRes4096x2048_AndSliceInto32OrderedSpritesWithTheSharedPivotAndPpu()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AttackSheetFolder}/BoneArcher_Attack8_{suffix}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, $"Missing texture importer for {path}.");
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode);
                Assert.AreEqual(213f, importer.spritePixelsPerUnit);
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.IsTrue(importer.alphaIsTransparency);
                Assert.AreEqual(4096, importer.maxTextureSize);
                Assert.AreEqual(TextureImporterCompression.CompressedHQ, importer.textureCompression);

                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture, $"Missing texture at {path}.");
                Assert.AreEqual(4096, texture.width);
                Assert.AreEqual(2048, texture.height);

                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                    .OfType<Sprite>().OrderBy(s => s.name, System.StringComparer.Ordinal).ToArray();
                Assert.AreEqual(32, sprites.Length, $"{suffix} Attack sheet must have 32 sprites.");
                for (int frame = 0; frame < sprites.Length; frame++)
                {
                    Sprite sprite = sprites[frame];
                    Assert.AreEqual($"BoneArcher_Attack8_{suffix}_{frame:00}", sprite.name);
                    Assert.AreEqual(512f, sprite.rect.width);
                    Assert.AreEqual(512f, sprite.rect.height);
                    Vector2 normalizedPivot = sprite.pivot / sprite.rect.size;
                    Assert.AreEqual(0.5f, normalizedPivot.x, 0.0001f);
                    Assert.AreEqual(0.275040567f, normalizedPivot.y, 0.0001f);
                }
            }
        }

        [Test]
        public void DeathSheets_AreFullRes4096x2048_AndSliceInto32OrderedSpritesWithDeathPivotAndPpu()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{DeathSheetFolder}/BoneArcher_Death8_{suffix}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, $"Missing texture importer for {path}.");
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode);
                Assert.AreEqual(204f, importer.spritePixelsPerUnit,
                    $"{suffix}: Death must use its ortho-scale-1.80 PPU, not locomotion PPU 213.");
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.IsTrue(importer.alphaIsTransparency);
                Assert.AreEqual(4096, importer.maxTextureSize);
                Assert.AreEqual(TextureImporterCompression.CompressedHQ, importer.textureCompression);

                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                Assert.IsNotNull(texture, $"Missing texture at {path}.");
                Assert.AreEqual(4096, texture.width);
                Assert.AreEqual(2048, texture.height);

                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                    .OfType<Sprite>().OrderBy(s => s.name, System.StringComparer.Ordinal).ToArray();
                Assert.AreEqual(32, sprites.Length, $"{suffix} Death sheet must have 32 sprites.");
                for (int frame = 0; frame < sprites.Length; frame++)
                {
                    Sprite sprite = sprites[frame];
                    Assert.AreEqual($"BoneArcher_Death8_{suffix}_{frame:00}", sprite.name);
                    Assert.AreEqual(512f, sprite.rect.width);
                    Assert.AreEqual(512f, sprite.rect.height);
                    Vector2 normalizedPivot = sprite.pivot / sprite.rect.size;
                    Assert.AreEqual(0.5f, normalizedPivot.x, 0.0001f);
                    Assert.AreEqual(0.365038723f, normalizedPivot.y, 0.0001f);
                }
            }
        }

        [Test]
        public void DeathFrame0_MatchesIdleFrame0WorldScaleWithinPoseTolerance()
        {
            // Width/height bounds are dominated by the different poses: AimIdle starts with
            // the bow arm raised while Death starts in a neutral standing pose. Comparing the
            // square root of opaque area gives a pose-tolerant linear scale measurement while
            // still catching an incorrect Death PPU or render scale.
            const float poseTolerance = 0.06f;
            foreach (string suffix in Suffixes)
            {
                Vector3Int idle = Frame0AlphaMetrics(
                    $"{SheetFolder}/BoneArcher_Idle8_{suffix}.png", 4096, 2048, 512);
                Vector3Int death = Frame0AlphaMetrics(
                    $"{DeathSheetFolder}/BoneArcher_Death8_{suffix}.png", 4096, 2048, 512);
                float idleWorldSize = Mathf.Sqrt(idle.z) / 213f;
                float deathWorldSize = Mathf.Sqrt(death.z) / 204f;
                Assert.AreEqual(1f, deathWorldSize / idleWorldSize, poseTolerance,
                    $"{suffix}: Death frame 0 equivalent alpha size {Mathf.Sqrt(death.z):F2}px/204ppu "
                    + $"vs Idle {Mathf.Sqrt(idle.z):F2}px/213ppu would visibly resize at the swap. "
                    + $"Bounds were Death {death.x}x{death.y}px and Idle {idle.x}x{idle.y}px.");
            }

            float cameraAndPpuScaleRatio = (213f / 204f) * (1.72f / 1.80f);
            Assert.AreEqual(1f, cameraAndPpuScaleRatio, 0.003f,
                "Death ortho 1.80 at 204 PPU must match locomotion ortho 1.72 at 213 PPU "
                + "within the documented ~0.23% world-scale tolerance.");
        }

        private static Vector3Int Frame0AlphaMetrics(string assetPath, int sheetWidth,
            int sheetHeight, int cellSize)
        {
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                Assert.IsTrue(texture.LoadImage(System.IO.File.ReadAllBytes(assetPath)),
                    $"Failed to decode {assetPath}.");
                Assert.AreEqual(sheetWidth, texture.width);
                Assert.AreEqual(sheetHeight, texture.height);

                Color32[] pixels = texture.GetPixels32();
                int minX = int.MaxValue, maxX = int.MinValue, minY = int.MaxValue, maxY = int.MinValue;
                int opaquePixelCount = 0;
                for (int y = texture.height - cellSize; y < texture.height; y++)
                {
                    for (int x = 0; x < cellSize; x++)
                    {
                        if (pixels[y * texture.width + x].a <= 8) continue;
                        opaquePixelCount++;
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
                }
                Assert.Less(minX, int.MaxValue, $"{assetPath} frame 0 is fully transparent.");
                return new Vector3Int(maxX - minX + 1, maxY - minY + 1, opaquePixelCount);
            }
            finally
            {
                Object.DestroyImmediate(texture);
            }
        }

        [Test]
        public void WalkClips_LoopAtTheDeliveredSourceTiming_WithAllFramesInRowMajorOrder()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/BoneArcher_Walk8_{suffix}.anim";
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, $"Missing clip at {path}.");
                Assert.AreEqual(19.5918367347f, clip.frameRate, 0.001f,
                    $"{clip.name} must keep the 49f/30fps->32f source stride timing (~1.633s loop).");
                Assert.IsTrue(AnimationUtility.GetAnimationClipSettings(clip).loopTime,
                    $"{clip.name} must loop.");

                EditorCurveBinding binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(32, keys.Length, $"{clip.name} must key all 32 frames.");
                for (int frame = 0; frame < keys.Length; frame++)
                {
                    Assert.AreEqual($"BoneArcher_Walk8_{suffix}_{frame:00}", ((Sprite)keys[frame].value).name,
                        $"{clip.name} frame {frame} must follow the sheet's row-major order.");
                }
            }
        }

        [Test]
        public void AttackClips_PlayOnceAt30Fps_WithAllFramesInRowMajorOrder()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/BoneArcher_Attack8_{suffix}.anim";
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, $"Missing clip at {path}.");
                Assert.AreEqual(30f, clip.frameRate, 0.001f);
                Assert.IsFalse(AnimationUtility.GetAnimationClipSettings(clip).loopTime,
                    $"{clip.name} must be a one-shot clip.");

                EditorCurveBinding binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(32, keys.Length);
                for (int frame = 0; frame < keys.Length; frame++)
                {
                    Assert.AreEqual($"BoneArcher_Attack8_{suffix}_{frame:00}",
                        ((Sprite)keys[frame].value).name);
                    Assert.AreEqual(frame / 30f, keys[frame].time, 0.0001f);
                }
            }
        }

        [Test]
        public void DeathClips_PlayOnceAtTheDeliveredTiming_WithAllFramesInRowMajorOrder()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/BoneArcher_Death8_{suffix}.anim";
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, $"Missing clip at {path}.");
                Assert.AreEqual(13.3333333333f, clip.frameRate, 0.001f);
                Assert.IsFalse(AnimationUtility.GetAnimationClipSettings(clip).loopTime,
                    $"{clip.name} must be a one-shot clip whose final corpse frame holds.");

                EditorCurveBinding binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(32, keys.Length);
                for (int frame = 0; frame < keys.Length; frame++)
                {
                    Assert.AreEqual($"BoneArcher_Death8_{suffix}_{frame:00}",
                        ((Sprite)keys[frame].value).name);
                    Assert.AreEqual(frame / 13.3333333333f, keys[frame].time, 0.0001f);
                }
            }
        }

        [Test]
        public void IdleClips_LoopAtTheDeliveredSourceTiming_WithAllFramesInRowMajorOrder()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/BoneArcher_Idle8_{suffix}.anim";
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, $"Missing clip at {path}.");
                Assert.AreEqual(6.4f, clip.frameRate, 0.001f,
                    $"{clip.name} must keep the 151f/30fps->32f source timing (~5s aim-idle loop).");
                Assert.IsTrue(AnimationUtility.GetAnimationClipSettings(clip).loopTime,
                    $"{clip.name} must loop.");

                EditorCurveBinding binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(32, keys.Length, $"{clip.name} must key all 32 frames.");
                for (int frame = 0; frame < keys.Length; frame++)
                {
                    Assert.AreEqual($"BoneArcher_Idle8_{suffix}_{frame:00}", ((Sprite)keys[frame].value).name,
                        $"{clip.name} frame {frame} must follow the sheet's row-major order.");
                }
            }
        }

        [Test]
        public void Controller_MatchesEnemyAnimatorContract_IdleWalkAttackDeath_WithDirectDirectionMapping()
        {
            Assert.AreEqual(ControllerGuid, AssetDatabase.AssetPathToGUID(ControllerPath),
                "The builder must rebuild the controller in place - the asset GUID may never change.");
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            Assert.IsNotNull(controller, $"Missing controller at {ControllerPath}.");

            // EnemyAnimator writes exactly these four floats every frame and fires Attack from
            // the existing post-projectile event. EnemyDeathPresentation sets Dead at death.
            string[] names = controller.parameters.Select(p => p.name).ToArray();
            CollectionAssert.AreEquivalent(
                new[] { "Speed", "DirX", "DirY", "LocomotionPlayback", "Attack", "Dead" }, names);
            Assert.AreEqual(4, controller.parameters.Count(
                p => p.type == AnimatorControllerParameterType.Float));
            Assert.AreEqual(AnimatorControllerParameterType.Trigger,
                controller.parameters.Single(p => p.name == "Attack").type);
            AnimatorControllerParameter deadParameter = controller.parameters.Single(p => p.name == "Dead");
            Assert.AreEqual(AnimatorControllerParameterType.Bool, deadParameter.type);
            Assert.IsFalse(deadParameter.defaultBool);
            Assert.AreEqual(0f, controller.parameters.Single(p => p.name == "DirX").defaultFloat);
            Assert.AreEqual(-1f, controller.parameters.Single(p => p.name == "DirY").defaultFloat,
                "Default facing must be south (toward the camera).");
            Assert.AreEqual(1f,
                controller.parameters.Single(p => p.name == "LocomotionPlayback").defaultFloat);

            // Idle (default) + Walk + Attack + Death only.
            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            CollectionAssert.AreEquivalent(new[] { "Idle", "Walk", "Attack", "Death" },
                stateMachine.states.Select(s => s.state.name).ToArray(),
                "Controller must contain exactly Idle, Walk, Attack and Death.");
            AnimatorState idleState = stateMachine.states.Single(s => s.state.name == "Idle").state;
            AnimatorState walkState = stateMachine.states.Single(s => s.state.name == "Walk").state;
            AnimatorState attackState = stateMachine.states.Single(s => s.state.name == "Attack").state;
            AnimatorState deathState = stateMachine.states.Single(s => s.state.name == "Death").state;
            Assert.AreEqual(idleState, stateMachine.defaultState);

            // Walk stride speed follows EnemyAnimator's move-speed ratio; Idle does not scale.
            Assert.IsTrue(walkState.speedParameterActive,
                "Walk must scale playback with the LocomotionPlayback parameter.");
            Assert.AreEqual("LocomotionPlayback", walkState.speedParameter);
            Assert.IsFalse(idleState.speedParameterActive);
            Assert.IsFalse(attackState.speedParameterActive,
                "Attack playback must stay at the authored 30 fps and not use LocomotionPlayback.");
            Assert.IsFalse(deathState.speedParameterActive);

            // Attack transitions are created first so the trigger wins over a same-frame Speed
            // change. Locomotion transitions retain the established Speed 0.1 contract.
            Assert.AreEqual(2, idleState.transitions.Length);
            AssertAttackTransition(idleState.transitions[0], attackState, "Idle");
            AnimatorStateTransition idleToWalk = idleState.transitions[1];
            Assert.AreEqual(walkState, idleToWalk.destinationState);
            Assert.IsFalse(idleToWalk.hasExitTime);
            Assert.IsTrue(idleToWalk.hasFixedDuration);
            Assert.AreEqual(0f, idleToWalk.duration, 0.0001f);
            Assert.AreEqual(1, idleToWalk.conditions.Length);
            Assert.AreEqual("Speed", idleToWalk.conditions[0].parameter);
            Assert.AreEqual(AnimatorConditionMode.Greater, idleToWalk.conditions[0].mode);
            Assert.AreEqual(0.1f, idleToWalk.conditions[0].threshold, 0.0001f);

            Assert.AreEqual(2, walkState.transitions.Length);
            AssertAttackTransition(walkState.transitions[0], attackState, "Walk");
            AnimatorStateTransition walkToIdle = walkState.transitions[1];
            Assert.AreEqual(idleState, walkToIdle.destinationState);
            Assert.IsFalse(walkToIdle.hasExitTime);
            Assert.IsTrue(walkToIdle.hasFixedDuration);
            Assert.AreEqual(0f, walkToIdle.duration, 0.0001f);
            Assert.AreEqual(1, walkToIdle.conditions.Length);
            Assert.AreEqual("Speed", walkToIdle.conditions[0].parameter);
            Assert.AreEqual(AnimatorConditionMode.Less, walkToIdle.conditions[0].mode);
            Assert.AreEqual(0.1f, walkToIdle.conditions[0].threshold, 0.0001f);

            Assert.AreEqual(1, attackState.transitions.Length);
            AnimatorStateTransition attackToIdle = attackState.transitions.Single();
            Assert.AreEqual(idleState, attackToIdle.destinationState);
            Assert.IsTrue(attackToIdle.hasExitTime);
            Assert.AreEqual(1f, attackToIdle.exitTime, 0.0001f);
            Assert.IsTrue(attackToIdle.hasFixedDuration);
            Assert.AreEqual(0f, attackToIdle.duration, 0.0001f);
            Assert.AreEqual(0, attackToIdle.conditions.Length);

            Assert.AreEqual(1, stateMachine.anyStateTransitions.Length);
            AnimatorStateTransition anyToDeath = stateMachine.anyStateTransitions.Single();
            Assert.AreEqual(deathState, anyToDeath.destinationState);
            Assert.IsFalse(anyToDeath.hasExitTime);
            Assert.IsTrue(anyToDeath.hasFixedDuration);
            Assert.AreEqual(0f, anyToDeath.duration, 0.0001f);
            Assert.IsFalse(anyToDeath.canTransitionToSelf,
                "The still-true Dead bool must not restart Death every frame.");
            Assert.AreEqual(1, anyToDeath.conditions.Length);
            Assert.AreEqual("Dead", anyToDeath.conditions[0].parameter);
            Assert.AreEqual(AnimatorConditionMode.If, anyToDeath.conditions[0].mode);
            Assert.AreEqual(0, deathState.transitions.Length,
                "Death must hold the final corpse frame with no outgoing transition.");

            // Direct mapping on ALL 8 positions of all four trees - no E/W mirror: each sheet was
            // rendered facing its own compass direction.
            AssertDirectionalTree(idleState.motion as BlendTree, "Idle", "BoneArcher_Idle8");
            AssertDirectionalTree(walkState.motion as BlendTree, "Walk", "BoneArcher_Walk8");
            AssertDirectionalTree(attackState.motion as BlendTree, "Attack", "BoneArcher_Attack8");
            AssertDirectionalTree(deathState.motion as BlendTree, "Death", "BoneArcher_Death8");
        }

        private static void AssertAttackTransition(AnimatorStateTransition transition,
            AnimatorState attackState, string sourceState)
        {
            Assert.AreEqual(attackState, transition.destinationState,
                $"{sourceState}'s first transition must target Attack.");
            Assert.IsFalse(transition.hasExitTime);
            Assert.IsTrue(transition.hasFixedDuration);
            Assert.AreEqual(0f, transition.duration, 0.0001f);
            Assert.AreEqual(1, transition.conditions.Length);
            Assert.AreEqual("Attack", transition.conditions[0].parameter);
            Assert.AreEqual(AnimatorConditionMode.If, transition.conditions[0].mode);
        }

        private static void AssertDirectionalTree(BlendTree tree, string stateName, string clipPrefix)
        {
            Assert.IsNotNull(tree, $"{stateName} must use a blend tree.");
            Assert.AreEqual(BlendTreeType.SimpleDirectional2D, tree.blendType);
            Assert.AreEqual("DirX", tree.blendParameter);
            Assert.AreEqual("DirY", tree.blendParameterY);
            Assert.AreEqual(8, tree.children.Length);
            for (int i = 0; i < Suffixes.Length; i++)
            {
                ChildMotion child = tree.children.Single(
                    c => c.motion.name == $"{clipPrefix}_{Suffixes[i]}");
                Assert.AreEqual(BlendPositions[i], child.position,
                    $"{stateName} {Suffixes[i]} clip must sit at its own compass position (direct mapping).");
            }
        }

        [Test]
        public void EnemyDataBoneArcher_WiredWithWhiteTint_AndGameplayValuesUntouched()
        {
            var data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            Assert.IsNotNull(data);
            Assert.IsNotNull(data.AnimatorController, "BoneArcher must reference the new controller.");
            Assert.AreEqual("BoneArcher_Locomotion", data.AnimatorController.name);
            Assert.AreEqual(Color.white, data.Tint, "Real art must render untinted.");

            // Contract: the art hookup must not drift any gameplay value (owner instruction).
            Assert.AreEqual(30f, data.MaxHealth);
            Assert.AreEqual(0f, data.Defense);
            Assert.AreEqual(2f, data.MoveSpeed);
            Assert.AreEqual(4f, data.ContactDamage);
            Assert.AreEqual(1f, data.AttackCooldown);
            Assert.AreEqual(9f, data.DetectionRadius);
            Assert.AreEqual(12f, data.DeaggroRadius);
            Assert.AreEqual(0.95f, data.Scale);
            Assert.AreEqual(5f, data.KeepDistance);
            Assert.AreEqual(7f, data.FireRange);
            Assert.AreEqual(10f, data.ProjectileDamage);
            Assert.AreEqual(8f, data.ProjectileSpeed);
            Assert.AreEqual(2.2f, data.ProjectileCooldown);
            Assert.AreEqual(2.2f, data.RangedAttackMoveLockDuration);
            Assert.AreEqual(1f, data.LocomotionPlaybackMultiplier,
                "The Walk hookup must not change the stride multiplier (default 1).");
            Assert.AreEqual(2.4f, data.DeathPresentationSeconds, 0.0001f,
                "Corpse linger must wait for the full 32-frame Death clip.");
            Assert.IsNotNull(data.ProjectileSprite,
                "BoneArcher must carry its exclusive arrow projectile sprite.");
            Assert.AreEqual("BoneArcher_Projectile", data.ProjectileSprite.name);
            Assert.AreEqual(ProjectilePath, AssetDatabase.GetAssetPath(data.ProjectileSprite));
        }

        [Test]
        public void ProjectileArt_UsesTheArrowheadPivotAndRequiredLosslessImportSettings()
        {
            var importer = AssetImporter.GetAtPath(ProjectilePath) as TextureImporter;
            Assert.IsNotNull(importer, $"Missing texture importer for {ProjectilePath}.");
            Assert.AreEqual(TextureImporterType.Sprite, importer.textureType);
            Assert.AreEqual(SpriteImportMode.Single, importer.spriteImportMode);
            Assert.AreEqual(256f, importer.spritePixelsPerUnit, 0.0001f);
            Assert.IsFalse(importer.mipmapEnabled);
            Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode);
            Assert.AreEqual(FilterMode.Bilinear, importer.filterMode);
            Assert.IsTrue(importer.alphaIsTransparency);
            Assert.AreEqual(TextureImporterNPOTScale.None, importer.npotScale);
            Assert.AreEqual(2048, importer.maxTextureSize);
            Assert.AreEqual(TextureImporterCompression.Uncompressed, importer.textureCompression);

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            Assert.AreEqual(SpriteMeshType.Tight, settings.spriteMeshType);
            Assert.AreEqual((int)SpriteAlignment.Custom, settings.spriteAlignment);
            Assert.AreEqual(0.9386f, settings.spritePivot.x, 0.0001f);
            Assert.AreEqual(0.5f, settings.spritePivot.y, 0.0001f);

            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(ProjectilePath);
            Assert.IsNotNull(texture);
            Assert.AreEqual(1254, texture.width);
            Assert.AreEqual(1254, texture.height);

            string projectileGuid = AssetDatabase.AssetPathToGUID(ProjectilePath);
            string ashCasterGuid = AssetDatabase.AssetPathToGUID(AshCasterProjectilePath);
            Assert.IsNotEmpty(projectileGuid);
            Assert.IsNotEmpty(ashCasterGuid);
            Assert.AreNotEqual(ashCasterGuid, projectileGuid,
                "BoneArcher arrow and AshCaster fireball must remain separate assets/GUIDs.");
        }
    }
}
