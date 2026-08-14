using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using AshenVeil.Enemy;

namespace AshenVeil.Tests
{
    /// <summary>
    /// Guards the BoneArcher 8-direction Aim Idle art contract (SkeletonArcher render set,
    /// 2026-08-14, Idle ONLY by owner contract): slicing at PPU 213 (the widened-camera
    /// compensation - never the shared 256), the fixed Blender-origin pivot, 6.4fps looping
    /// clip timing, the Idle-only 4-float-parameter animator (no Attack trigger, no Dead bool,
    /// no fake states), DIRECT direction mapping on all 8 blend positions (no HollowThrall-style
    /// E/W mirror), and EnemyData_BoneArcher wiring with every gameplay value untouched.
    /// </summary>
    public class BoneArcherIdleArtTests
    {
        private const string SheetFolder = "Assets/_Project/Art/Enemies/BoneArcher/Idle";
        private const string AnimFolder = "Assets/_Project/Animation/Enemies/BoneArcher";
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
        public void Controller_MatchesEnemyAnimatorContract_IdleOnly_WithDirectDirectionMapping()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            Assert.IsNotNull(controller, $"Missing controller at {ControllerPath}.");

            // EnemyAnimator writes exactly these four floats every frame. Idle-only contract:
            // NO Attack trigger (EnemyAnimator's hasAttackParameter skips the swing) and NO
            // Dead bool (EnemyDeathPresentation takes its fall-over fallback).
            string[] names = controller.parameters.Select(p => p.name).ToArray();
            CollectionAssert.AreEquivalent(
                new[] { "Speed", "DirX", "DirY", "LocomotionPlayback" }, names);
            Assert.IsTrue(controller.parameters.All(p => p.type == AnimatorControllerParameterType.Float),
                "Idle-only controller must carry only the four EnemyAnimator floats.");
            Assert.AreEqual(0f, controller.parameters.Single(p => p.name == "DirX").defaultFloat);
            Assert.AreEqual(-1f, controller.parameters.Single(p => p.name == "DirY").defaultFloat,
                "Default facing must be south (toward the camera).");
            Assert.AreEqual(1f,
                controller.parameters.Single(p => p.name == "LocomotionPlayback").defaultFloat);

            // Single Idle default state, no transitions of any kind, no fake Walk/Attack/Death.
            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            Assert.AreEqual(1, stateMachine.states.Length,
                "Idle-only contract: no fake Walk/Attack/Death states.");
            AnimatorState idleState = stateMachine.states.Single().state;
            Assert.AreEqual("Idle", idleState.name);
            Assert.AreEqual(idleState, stateMachine.defaultState);
            Assert.AreEqual(0, idleState.transitions.Length, "Idle must have no outgoing transitions.");
            Assert.AreEqual(0, stateMachine.anyStateTransitions.Length,
                "Idle-only contract: no Any State transitions.");
            Assert.IsFalse(idleState.speedParameterActive);

            var idleTree = idleState.motion as BlendTree;
            Assert.IsNotNull(idleTree, "Idle must use a blend tree.");
            Assert.AreEqual(BlendTreeType.SimpleDirectional2D, idleTree.blendType);
            Assert.AreEqual("DirX", idleTree.blendParameter);
            Assert.AreEqual("DirY", idleTree.blendParameterY);
            Assert.AreEqual(8, idleTree.children.Length);

            // Direct mapping on ALL 8 positions - no E/W mirror: each sheet was rendered
            // facing its own compass direction.
            for (int i = 0; i < Suffixes.Length; i++)
            {
                ChildMotion child = idleTree.children.Single(
                    c => c.motion.name == $"BoneArcher_Idle8_{Suffixes[i]}");
                Assert.AreEqual(BlendPositions[i], child.position,
                    $"{Suffixes[i]} clip must sit at its own compass position (direct mapping).");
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
            Assert.IsNull(data.ProjectileSprite,
                "BoneArcher must keep the shared default projectile visual (AshCaster-exclusive fireball).");
        }
    }
}
