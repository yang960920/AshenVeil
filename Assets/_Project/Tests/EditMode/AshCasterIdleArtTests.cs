using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using AshenVeil.Enemy;

namespace AshenVeil.Tests
{
    /// <summary>
    /// Guards the AshCaster 8-direction Idle art contract (Necromancer render set, 2026-08-10):
    /// slicing (32 x 512px frames per sheet, shared Blender-origin pivot), clip timing
    /// (6.153846 fps loop - the approved source timing, not the player's 17 fps), the
    /// EnemyAnimator parameter contract on the controller, DIRECT direction mapping (no
    /// HollowThrall-style E/W mirror), and the EnemyData_AshCaster wiring with its gameplay
    /// values untouched.
    /// </summary>
    public class AshCasterIdleArtTests
    {
        private const string SheetFolder = "Assets/_Project/Art/Enemies/AshCaster/Idle";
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
        public void Controller_MatchesEnemyAnimatorContract_WithDirectDirectionMapping()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            Assert.IsNotNull(controller, $"Missing controller at {ControllerPath}.");

            // EnemyAnimator writes these four floats every frame; extra parameters would be
            // harmless, missing ones log per-frame warnings.
            string[] names = controller.parameters.Select(p => p.name).ToArray();
            CollectionAssert.AreEquivalent(
                new[] { "Speed", "DirX", "DirY", "LocomotionPlayback" }, names);
            Assert.IsTrue(controller.parameters.All(
                p => p.type == AnimatorControllerParameterType.Float));
            Assert.AreEqual(0f, controller.parameters.Single(p => p.name == "DirX").defaultFloat);
            Assert.AreEqual(-1f, controller.parameters.Single(p => p.name == "DirY").defaultFloat,
                "Default facing must be south (toward the camera).");

            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            Assert.AreEqual("Idle", stateMachine.defaultState.name);
            Assert.AreEqual(1, stateMachine.states.Length,
                "Only Idle exists until the Walk/Attack drops land (approved temporary state).");

            var tree = stateMachine.defaultState.motion as BlendTree;
            Assert.IsNotNull(tree, "Idle must use a blend tree.");
            Assert.AreEqual(BlendTreeType.SimpleDirectional2D, tree.blendType);
            Assert.AreEqual("DirX", tree.blendParameter);
            Assert.AreEqual("DirY", tree.blendParameterY);
            Assert.AreEqual(8, tree.children.Length);

            // Direct mapping: the E sheet must sit at (1,0) and W at (-1,0) - the delivered
            // renders already face their own compass direction (no HollowThrall E/W remap).
            ChildMotion east = tree.children.Single(c => c.motion.name == "AshCaster_Idle8_E");
            ChildMotion west = tree.children.Single(c => c.motion.name == "AshCaster_Idle8_W");
            ChildMotion south = tree.children.Single(c => c.motion.name == "AshCaster_Idle8_S");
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
