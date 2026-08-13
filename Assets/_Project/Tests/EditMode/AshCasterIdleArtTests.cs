using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using AshenVeil.Enemy;

namespace AshenVeil.Tests
{
    /// <summary>
    /// Guards the AshCaster 8-direction Idle + Walk + Attack art contract (Necromancer render
    /// sets, 2026-08-10 / Walk 2026-08-13): slicing, action-specific Blender-origin pivots
    /// (including the Walk E-only 0.4375 canvas-shift pivot), clip timing/loop flags, the
    /// EnemyAnimator parameter and transition contract (Speed-threshold Idle&lt;-&gt;Walk,
    /// LocomotionPlayback-scaled Walk, trigger Attack), DIRECT direction mapping (no
    /// HollowThrall-style E/W mirror), the Idle/Attack pixel-scale parity guard, and
    /// EnemyData_AshCaster wiring with gameplay values untouched.
    /// </summary>
    public class AshCasterIdleArtTests
    {
        private const string SheetFolder = "Assets/_Project/Art/Enemies/AshCaster/Idle";
        private const string WalkSheetFolder = "Assets/_Project/Art/Enemies/AshCaster/Walk";
        private const string AttackSheetFolder = "Assets/_Project/Art/Enemies/AshCaster/Attack";
        private const string AnimFolder = "Assets/_Project/Animation/Enemies/AshCaster";
        private const string ControllerPath = AnimFolder + "/AshCaster_Locomotion.controller";
        private const string EnemyDataPath = "Assets/_Project/ScriptableObjects/Enemies/EnemyData_AshCaster.asset";

        private static readonly string[] Suffixes = { "SE", "S", "SW", "W", "NW", "N", "NE", "E" };

        [Test]
        public void Sheets_SliceInto32FullResSprites_WithSharedBlenderOriginPivot()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{SheetFolder}/AshCaster_Idle8_{suffix}.png";
                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
                Assert.AreEqual(32, sprites.Length, $"{suffix} sheet must slice into exactly 32 sprites.");
                foreach (Sprite sprite in sprites)
                {
                    Assert.AreEqual(512f, sprite.rect.width, $"{sprite.name} must be a full-res 512px cell.");
                    Assert.AreEqual(512f, sprite.rect.height, $"{sprite.name} must be a full-res 512px cell.");
                    Vector2 normalizedPivot = sprite.pivot / sprite.rect.size;
                    Assert.AreEqual(0.5f, normalizedPivot.x, 0.0001f, $"{sprite.name} pivot X drifted.");
                    Assert.AreEqual(0.237308277f, normalizedPivot.y, 0.0001f,
                        $"{sprite.name} pivot Y must stay at the Blender world-origin ground line.");
                }
                for (int frame = 0; frame < 32; frame++)
                {
                    string expected = $"AshCaster_Idle8_{suffix}_{frame:00}";
                    Assert.IsTrue(sprites.Any(s => s.name == expected), $"Missing sprite '{expected}'.");
                }
            }
        }

        [Test]
        public void IdleClips_LoopAtTheApprovedSourceTiming()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/AshCaster_Idle8_{suffix}.anim";
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, $"Missing clip at {path}.");
                Assert.AreEqual(6.153846f, clip.frameRate, 0.001f,
                    $"{clip.name} must keep the 157f/30fps->32f source timing, not the 17 fps player value.");
                Assert.IsTrue(AnimationUtility.GetAnimationClipSettings(clip).loopTime,
                    $"{clip.name} must loop.");

                EditorCurveBinding binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(32, keys.Length, $"{clip.name} must key all 32 frames.");
                Assert.AreEqual($"AshCaster_Idle8_{suffix}_00", ((Sprite)keys[0].value).name,
                    $"{clip.name} must start on its own direction's frame 00.");
            }
        }

        [Test]
        public void AttackSheets_SliceInto32FullResSprites_WithSharedBlenderOriginPivot()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AttackSheetFolder}/AshCaster_Attack8_{suffix}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, $"Missing texture importer for {path}.");
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode);
                Assert.AreEqual(256f, importer.spritePixelsPerUnit);
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.IsTrue(importer.alphaIsTransparency);
                Assert.AreEqual(4096, importer.maxTextureSize);
                Assert.AreEqual(TextureImporterCompression.CompressedHQ, importer.textureCompression);

                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
                Assert.AreEqual(32, sprites.Length, $"{suffix} Attack sheet must contain exactly 32 sprites.");
                foreach (Sprite sprite in sprites)
                {
                    Assert.AreEqual(512f, sprite.rect.width, $"{sprite.name} must be a full-res 512px cell.");
                    Assert.AreEqual(512f, sprite.rect.height, $"{sprite.name} must be a full-res 512px cell.");
                    Vector2 normalizedPivot = sprite.pivot / sprite.rect.size;
                    Assert.AreEqual(0.5f, normalizedPivot.x, 0.0001f, $"{sprite.name} pivot X drifted.");
                    Assert.AreEqual(0.248639205f, normalizedPivot.y, 0.0001f,
                        $"{sprite.name} pivot Y must stay at the Attack Blender world-origin ground line.");
                }
                for (int frame = 0; frame < 32; frame++)
                {
                    string expected = $"AshCaster_Attack8_{suffix}_{frame:00}";
                    Assert.IsTrue(sprites.Any(s => s.name == expected), $"Missing sprite '{expected}'.");
                }
            }
        }

        [Test]
        public void WalkSheets_SliceInto32FullResSprites_WithDirectionSpecificPivots()
        {
            // Walk shares the Idle camera/ground line on seven directions; E ONLY uses pivot X
            // 0.4375 because the delivered E cells were canvas-shifted 32px left (32/512 =
            // 0.0625) for edge margin - a 0.5 pivot on E would hop the body horizontally on
            // facing changes (owner-approved early Walk restart, 2026-08-13).
            foreach (string suffix in Suffixes)
            {
                string path = $"{WalkSheetFolder}/AshCaster_Walk8_{suffix}.png";
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                Assert.IsNotNull(importer, $"Missing texture importer for {path}.");
                Assert.AreEqual(SpriteImportMode.Multiple, importer.spriteImportMode);
                Assert.AreEqual(256f, importer.spritePixelsPerUnit);
                Assert.AreEqual(FilterMode.Bilinear, importer.filterMode);
                Assert.AreEqual(TextureWrapMode.Clamp, importer.wrapMode);
                Assert.IsFalse(importer.mipmapEnabled);
                Assert.IsTrue(importer.alphaIsTransparency);
                Assert.AreEqual(4096, importer.maxTextureSize);
                Assert.AreEqual(TextureImporterCompression.CompressedHQ, importer.textureCompression);

                float expectedPivotX = suffix == "E" ? 0.4375f : 0.5f;
                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
                Assert.AreEqual(32, sprites.Length, $"{suffix} Walk sheet must contain exactly 32 sprites.");
                foreach (Sprite sprite in sprites)
                {
                    Assert.AreEqual(512f, sprite.rect.width, $"{sprite.name} must be a full-res 512px cell.");
                    Assert.AreEqual(512f, sprite.rect.height, $"{sprite.name} must be a full-res 512px cell.");
                    Vector2 normalizedPivot = sprite.pivot / sprite.rect.size;
                    Assert.AreEqual(expectedPivotX, normalizedPivot.x, 0.0001f,
                        $"{sprite.name} pivot X must be {expectedPivotX} (E carries the 32px canvas-shift).");
                    Assert.AreEqual(0.237308277f, normalizedPivot.y, 0.0001f,
                        $"{sprite.name} pivot Y must stay at the Idle Blender world-origin ground line.");
                }
                for (int frame = 0; frame < 32; frame++)
                {
                    string expected = $"AshCaster_Walk8_{suffix}_{frame:00}";
                    Assert.IsTrue(sprites.Any(s => s.name == expected), $"Missing sprite '{expected}'.");
                }
            }
        }

        [Test]
        public void WalkClips_LoopAtTheApprovedSourceTiming_WithAllFrames()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/AshCaster_Walk8_{suffix}.anim";
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, $"Missing clip at {path}.");
                Assert.AreEqual(28.235294f, clip.frameRate, 0.001f,
                    $"{clip.name} must keep the 34f/30fps->32f source stride timing (~1.1333s loop).");
                Assert.IsTrue(AnimationUtility.GetAnimationClipSettings(clip).loopTime,
                    $"{clip.name} must loop.");

                EditorCurveBinding binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(32, keys.Length, $"{clip.name} must key all 32 frames without duplicating the end.");
                for (int frame = 0; frame < keys.Length; frame++)
                {
                    Assert.AreEqual($"AshCaster_Walk8_{suffix}_{frame:00}", ((Sprite)keys[frame].value).name,
                        $"{clip.name} frame {frame} references the wrong sprite.");
                }
            }
        }

        [Test]
        public void AttackFrame0_RendersTheCharacterAtIdleFrame0PixelScale()
        {
            // 2026-08-13 follow-up: the Attack render camera used a larger orthographic scale
            // than Idle's, so the delivered Attack frames drew the character ~5.9% smaller and
            // the swap on Idle <-> Attack visibly shrank/grew the enemy. The sheets were
            // corrected by a pivot-centered 18/17 resample; this guard compares the frame-0
            // standing pose's alpha bounds straight from the PNGs (importer-independent) so a
            // future art drop with mismatched camera zoom fails here instead of in Play Mode.
            const float tolerance = 0.02f; // frame-0 poses differ slightly; scale error was 5.9%
            foreach (string suffix in Suffixes)
            {
                Vector2Int idle = Frame0AlphaBoundsSize($"{SheetFolder}/AshCaster_Idle8_{suffix}.png");
                Vector2Int attack = Frame0AlphaBoundsSize($"{AttackSheetFolder}/AshCaster_Attack8_{suffix}.png");
                Assert.AreEqual(1f, (float)attack.x / idle.x, tolerance,
                    $"{suffix}: Attack frame 0 width {attack.x}px vs Idle frame 0 width {idle.x}px "
                    + "- the Attack sheet's render scale drifted from Idle's.");
                Assert.AreEqual(1f, (float)attack.y / idle.y, tolerance,
                    $"{suffix}: Attack frame 0 height {attack.y}px vs Idle frame 0 height {idle.y}px "
                    + "- the Attack sheet's render scale drifted from Idle's.");
            }
        }

        /// <summary>Width/height of the alpha>8 bounding box of frame 0 (top-left 512px cell),
        /// decoded from the PNG bytes so texture compression cannot skew the measurement.</summary>
        private static Vector2Int Frame0AlphaBoundsSize(string assetPath)
        {
            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                Assert.IsTrue(texture.LoadImage(System.IO.File.ReadAllBytes(assetPath)),
                    $"Failed to decode {assetPath}.");
                Assert.AreEqual(4096, texture.width, $"{assetPath} must stay a 4096x2048 sheet.");
                Assert.AreEqual(2048, texture.height, $"{assetPath} must stay a 4096x2048 sheet.");

                // Frame 0 = top-left cell; Unity texture y runs bottom-up.
                Color32[] pixels = texture.GetPixels32();
                int minX = int.MaxValue, maxX = int.MinValue, minY = int.MaxValue, maxY = int.MinValue;
                for (int y = texture.height - 512; y < texture.height; y++)
                {
                    for (int x = 0; x < 512; x++)
                    {
                        if (pixels[y * texture.width + x].a <= 8)
                        {
                            continue;
                        }
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
                }
                Assert.Less(minX, int.MaxValue, $"{assetPath} frame 0 is fully transparent.");
                return new Vector2Int(maxX - minX + 1, maxY - minY + 1);
            }
            finally
            {
                Object.DestroyImmediate(texture);
            }
        }

        [Test]
        public void AttackClips_AreOneShotAtTheApprovedSourceTiming_WithAllFrames()
        {
            foreach (string suffix in Suffixes)
            {
                string path = $"{AnimFolder}/AshCaster_Attack8_{suffix}.anim";
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                Assert.IsNotNull(clip, $"Missing clip at {path}.");
                Assert.AreEqual(14.5454545f, clip.frameRate, 0.001f);
                Assert.IsFalse(AnimationUtility.GetAnimationClipSettings(clip).loopTime,
                    $"{clip.name} must be one-shot (Loop Time off).");

                EditorCurveBinding binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
                ObjectReferenceKeyframe[] keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                Assert.AreEqual(32, keys.Length, $"{clip.name} must key all 32 frames without duplicating the end.");
                for (int frame = 0; frame < keys.Length; frame++)
                {
                    Assert.AreEqual($"AshCaster_Attack8_{suffix}_{frame:00}", ((Sprite)keys[frame].value).name,
                        $"{clip.name} frame {frame} references the wrong sprite.");
                }
            }
        }

        [Test]
        public void Controller_MatchesEnemyAnimatorContract_WithDirectDirectionMapping()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            Assert.IsNotNull(controller, $"Missing controller at {ControllerPath}.");

            // EnemyAnimator writes the four floats every frame and fires the Attack trigger.
            string[] names = controller.parameters.Select(p => p.name).ToArray();
            CollectionAssert.AreEquivalent(
                new[] { "Speed", "DirX", "DirY", "LocomotionPlayback", "Attack" }, names);
            Assert.IsTrue(controller.parameters.Where(p => p.name != "Attack").All(
                p => p.type == AnimatorControllerParameterType.Float));
            Assert.AreEqual(AnimatorControllerParameterType.Trigger,
                controller.parameters.Single(p => p.name == "Attack").type);
            Assert.AreEqual(0f, controller.parameters.Single(p => p.name == "DirX").defaultFloat);
            Assert.AreEqual(-1f, controller.parameters.Single(p => p.name == "DirY").defaultFloat,
                "Default facing must be south (toward the camera).");
            Assert.AreEqual(1f,
                controller.parameters.Single(p => p.name == "LocomotionPlayback").defaultFloat);

            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            Assert.AreEqual("Idle", stateMachine.defaultState.name);
            CollectionAssert.AreEquivalent(new[] { "Idle", "Walk", "Attack" },
                stateMachine.states.Select(s => s.state.name).ToArray());

            AnimatorState idleState = stateMachine.states.Single(s => s.state.name == "Idle").state;
            AnimatorState walkState = stateMachine.states.Single(s => s.state.name == "Walk").state;
            AnimatorState attackState = stateMachine.states.Single(s => s.state.name == "Attack").state;
            var idleTree = idleState.motion as BlendTree;
            var walkTree = walkState.motion as BlendTree;
            var attackTree = attackState.motion as BlendTree;
            AssertDirectionalTree(idleTree, "Idle");
            AssertDirectionalTree(walkTree, "Walk");
            AssertDirectionalTree(attackTree, "Attack");

            // Direct mapping: the E sheet must sit at (1,0) and W at (-1,0) - the delivered
            // renders already face their own compass direction (no HollowThrall E/W remap).
            AssertDirectCardinalMapping(idleTree, "AshCaster_Idle8");
            AssertDirectCardinalMapping(walkTree, "AshCaster_Walk8");
            AssertDirectCardinalMapping(attackTree, "AshCaster_Attack8");

            // Walk stride speed follows EnemyAnimator's move-speed ratio.
            Assert.IsTrue(walkState.speedParameterActive,
                "Walk must scale playback with the LocomotionPlayback parameter.");
            Assert.AreEqual("LocomotionPlayback", walkState.speedParameter);
            Assert.IsFalse(idleState.speedParameterActive);
            Assert.IsFalse(attackState.speedParameterActive);

            // Idle: -> Walk on Speed > 0.1 and -> Attack on the trigger, both instant.
            Assert.AreEqual(2, idleState.transitions.Length);
            AnimatorStateTransition idleToWalk = idleState.transitions.Single(t => t.destinationState == walkState);
            Assert.IsFalse(idleToWalk.hasExitTime);
            Assert.AreEqual(0f, idleToWalk.duration, 0.0001f);
            Assert.AreEqual(1, idleToWalk.conditions.Length);
            Assert.AreEqual("Speed", idleToWalk.conditions[0].parameter);
            Assert.AreEqual(AnimatorConditionMode.Greater, idleToWalk.conditions[0].mode);
            Assert.AreEqual(0.1f, idleToWalk.conditions[0].threshold, 0.0001f);

            AnimatorStateTransition idleToAttack = idleState.transitions.Single(t => t.destinationState == attackState);
            Assert.IsFalse(idleToAttack.hasExitTime);
            Assert.AreEqual(0f, idleToAttack.duration, 0.0001f);
            Assert.AreEqual(1, idleToAttack.conditions.Length);
            Assert.AreEqual("Attack", idleToAttack.conditions[0].parameter);
            Assert.AreEqual(AnimatorConditionMode.If, idleToAttack.conditions[0].mode);

            // Walk: -> Idle on Speed < 0.1 and -> Attack on the trigger, both instant.
            Assert.AreEqual(2, walkState.transitions.Length);
            AnimatorStateTransition walkToIdle = walkState.transitions.Single(t => t.destinationState == idleState);
            Assert.IsFalse(walkToIdle.hasExitTime);
            Assert.AreEqual(0f, walkToIdle.duration, 0.0001f);
            Assert.AreEqual(1, walkToIdle.conditions.Length);
            Assert.AreEqual("Speed", walkToIdle.conditions[0].parameter);
            Assert.AreEqual(AnimatorConditionMode.Less, walkToIdle.conditions[0].mode);
            Assert.AreEqual(0.1f, walkToIdle.conditions[0].threshold, 0.0001f);

            AnimatorStateTransition walkToAttack = walkState.transitions.Single(t => t.destinationState == attackState);
            Assert.IsFalse(walkToAttack.hasExitTime);
            Assert.AreEqual(0f, walkToAttack.duration, 0.0001f);
            Assert.AreEqual(1, walkToAttack.conditions.Length);
            Assert.AreEqual("Attack", walkToAttack.conditions[0].parameter);
            Assert.AreEqual(AnimatorConditionMode.If, walkToAttack.conditions[0].mode);

            // Attack: unchanged one-shot return to Idle (leftover Speed re-enters Walk via
            // the Idle -> Walk condition on the next evaluation).
            Assert.AreEqual(1, attackState.transitions.Length);
            AnimatorStateTransition attackToIdle = attackState.transitions.Single();
            Assert.AreEqual(idleState, attackToIdle.destinationState);
            Assert.IsTrue(attackToIdle.hasExitTime);
            Assert.AreEqual(1f, attackToIdle.exitTime, 0.0001f);
            Assert.AreEqual(0f, attackToIdle.duration, 0.0001f);
            Assert.AreEqual(0, attackToIdle.conditions.Length);
        }

        private static void AssertDirectionalTree(BlendTree tree, string stateName)
        {
            Assert.IsNotNull(tree, $"{stateName} must use a blend tree.");
            Assert.AreEqual(BlendTreeType.SimpleDirectional2D, tree.blendType);
            Assert.AreEqual("DirX", tree.blendParameter);
            Assert.AreEqual("DirY", tree.blendParameterY);
            Assert.AreEqual(8, tree.children.Length);
        }

        private static void AssertDirectCardinalMapping(BlendTree tree, string clipPrefix)
        {
            ChildMotion east = tree.children.Single(c => c.motion.name == $"{clipPrefix}_E");
            ChildMotion west = tree.children.Single(c => c.motion.name == $"{clipPrefix}_W");
            ChildMotion south = tree.children.Single(c => c.motion.name == $"{clipPrefix}_S");
            Assert.AreEqual(new Vector2(1f, 0f), east.position);
            Assert.AreEqual(new Vector2(-1f, 0f), west.position);
            Assert.AreEqual(new Vector2(0f, -1f), south.position);
        }

        [Test]
        public void ProjectileArt_IsExclusiveToAshCaster()
        {
            var ashCaster = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            Assert.IsNotNull(ashCaster);
            Assert.IsNotNull(ashCaster.ProjectileSprite,
                "AshCaster must carry its exclusive fireball projectile sprite.");
            Assert.AreEqual("AshCaster_Projectile", ashCaster.ProjectileSprite.name);

            // The only other ranged variant must keep the shared pool visual (owner contract:
            // the fireball is AshCaster-exclusive).
            var boneArcher = AssetDatabase.LoadAssetAtPath<EnemyData>(
                "Assets/_Project/ScriptableObjects/Enemies/EnemyData_BoneArcher.asset");
            Assert.IsNotNull(boneArcher);
            Assert.IsNull(boneArcher.ProjectileSprite,
                "BoneArcher must keep the shared default projectile visual.");
        }

        [Test]
        public void RangedAttackMovementLock_IsConfiguredOnlyForTheTwoRequestedShooters()
        {
            var ashCaster = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            var boneArcher = AssetDatabase.LoadAssetAtPath<EnemyData>(
                "Assets/_Project/ScriptableObjects/Enemies/EnemyData_BoneArcher.asset");

            Assert.IsNotNull(ashCaster);
            Assert.IsNotNull(boneArcher);
            Assert.AreEqual(2.2f, ashCaster.RangedAttackMoveLockDuration, 0.0001f,
                "AshCaster movement lock must match the 2.2-second authored Attack motion.");
            Assert.AreEqual(2.2f, boneArcher.RangedAttackMoveLockDuration, 0.0001f,
                "BoneArcher must remain stationary through its current attack cycle.");

            foreach (string guid in AssetDatabase.FindAssets("t:EnemyData"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path == EnemyDataPath || path.EndsWith("EnemyData_BoneArcher.asset"))
                {
                    continue;
                }

                var other = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
                Assert.AreEqual(0f, other.RangedAttackMoveLockDuration, 0.0001f,
                    $"Movement-lock follow-up must not change another enemy: {path}");
            }
        }

        [Test]
        public void EnemyDataAshCaster_WiredWithWhiteTint_AndGameplayValuesUntouched()
        {
            var data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            Assert.IsNotNull(data);
            Assert.IsNotNull(data.AnimatorController, "AshCaster must reference the new controller.");
            Assert.AreEqual("AshCaster_Locomotion", data.AnimatorController.name);
            Assert.AreEqual(Color.white, data.Tint, "Real art must render untinted.");

            // Contract: the art hookup must not drift any gameplay value (owner instruction).
            Assert.AreEqual(35f, data.MaxHealth);
            Assert.AreEqual(1f, data.Defense);
            Assert.AreEqual(1.6f, data.MoveSpeed);
            Assert.AreEqual(4f, data.ContactDamage);
            Assert.AreEqual(1f, data.AttackCooldown);
            Assert.AreEqual(9f, data.DetectionRadius);
            Assert.AreEqual(12f, data.DeaggroRadius);
            Assert.AreEqual(6f, data.KeepDistance);
            Assert.AreEqual(8f, data.FireRange);
            Assert.AreEqual(16f, data.ProjectileDamage);
            Assert.AreEqual(5f, data.ProjectileSpeed);
            Assert.AreEqual(3.2f, data.ProjectileCooldown);
            Assert.AreEqual(1.05f, data.Scale);
        }
    }
}
