using System.IO;
using System.Linq;
using AshenVeil.Enemy;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Imports the approved arm-corrected Burning Warden Idle, elbow-corrected Walking,
    /// Zombie Punching Attack, and Sword And Shield Death renders in eight direct
    /// directions and wires the resulting controller to EnemyData_BurningWarden.
    /// </summary>
    public static class BurningWardenIdleAnimationBuilder
    {
        private const string SheetFolder =
            "Assets/_Project/Art/Enemies/BurningWarden/Idle";
        private const string AttackSheetFolder =
            "Assets/_Project/Art/Enemies/BurningWarden/Attack";
        private const string WalkSheetFolder =
            "Assets/_Project/Art/Enemies/BurningWarden/Walk";
        private const string DeathSheetFolder =
            "Assets/_Project/Art/Enemies/BurningWarden/Death";
        private const string AnimFolder =
            "Assets/_Project/Animation/Enemies/BurningWarden";
        private const string ControllerPath =
            AnimFolder + "/BurningWarden_Idle.controller";
        private const string EnemyDataPath =
            "Assets/_Project/ScriptableObjects/Enemies/EnemyData_BurningWarden.asset";

        private const int FrameCount = 29;
        private const int WalkFrameCount = 32;
        private const int AttackFrameCount = 31;
        private const int DeathFrameCount = 60;
        private const int PixelsPerUnit = 128;
        private const float FramesPerSecond = 15f;
        private const float WalkFramesPerSecond = 24f;
        private const float AttackFramesPerSecond = 30f;
        private const float DeathFramesPerSecond = 15f;
        private const float MoveThreshold = 0.1f;
        private const float DeathPresentationSeconds =
            DeathFrameCount / DeathFramesPerSecond;

        // The Blender camera/ground setup is identical to the approved preview and the
        // Cursed Captain sets, so the projected world origin uses the same fixed pivot.
        private static readonly Vector2 SharedPivot = new Vector2(0.5f, 0.342f);

        // Sword And Shield Death moves the corpse sideways from the Blender world origin.
        // Each sheet is cropped horizontally just enough to retain a 5% edge margin at the
        // approved 512px scale. These pivots restore the same world origin after that crop,
        // so changing direction never moves the enemy GameObject or changes model scale.
        private static readonly Vector2[] DeathPivots =
        {
            new Vector2(0.43732673f, 0.342f), // SE
            new Vector2(0.5f, 0.342f),        // S (approved preview framing)
            new Vector2(0.61229867f, 0.342f), // SW
            new Vector2(0.60325646f, 0.342f), // W
            new Vector2(0.5604887f, 0.342f),  // NW
            new Vector2(0.5f, 0.342f),        // N
            new Vector2(0.38551685f, 0.342f), // NE
            new Vector2(0.3945589f, 0.342f),  // E
        };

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

        [MenuItem("AshenVeil/Sprites/Slice BurningWarden Idle 8-Dir (8 sheets, 8x4)")]
        public static void SliceBurningWardenIdle8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{SheetFolder}/BurningWarden_Idle8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: FrameCount,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: PixelsPerUnit,
                    pivot: SharedPivot,
                    namePrefix: $"BurningWarden_Idle8_{suffix}_",
                    maxTextureSize: 4096,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice BurningWarden Attack 8-Dir (8 sheets, 8x4)")]
        public static void SliceBurningWardenAttack8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{AttackSheetFolder}/BurningWarden_Attack8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: AttackFrameCount,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: PixelsPerUnit,
                    pivot: SharedPivot,
                    namePrefix: $"BurningWarden_Attack8_{suffix}_",
                    maxTextureSize: 4096,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice BurningWarden Walk 8-Dir (8 sheets, 8x4)")]
        public static void SliceBurningWardenWalk8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{WalkSheetFolder}/BurningWarden_Walk8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: WalkFrameCount,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: PixelsPerUnit,
                    pivot: SharedPivot,
                    namePrefix: $"BurningWarden_Walk8_{suffix}_",
                    maxTextureSize: 4096,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice BurningWarden Death 8-Dir (8 sheets, 8x8)")]
        public static void SliceBurningWardenDeath8()
        {
            string[] suffixes = CharacterSheetSlicer.Walk8Suffixes;
            for (int i = 0; i < suffixes.Length; i++)
            {
                string suffix = suffixes[i];
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{DeathSheetFolder}/BurningWarden_Death8_{suffix}.png",
                    columns: 8,
                    rows: 8,
                    frameCount: DeathFrameCount,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: PixelsPerUnit,
                    pivot: DeathPivots[i],
                    namePrefix: $"BurningWarden_Death8_{suffix}_",
                    maxTextureSize: 4096,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Build BurningWarden Idle + Walk + Attack + Death Art (8-Dir)")]
        public static void BuildBurningWardenIdleArt()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError(
                    "BurningWardenIdleAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            SliceBurningWardenIdle8();
            SliceBurningWardenWalk8();
            SliceBurningWardenAttack8();
            SliceBurningWardenDeath8();
            BuildAnimatorAssets();
        }

        private static void BuildAnimatorAssets()
        {
            EnsureFolder(AnimFolder);
            string[] suffixes = CharacterSheetSlicer.Walk8Suffixes;
            var idles = new AnimationClip[suffixes.Length];
            var walks = new AnimationClip[suffixes.Length];
            var attacks = new AnimationClip[suffixes.Length];
            var deaths = new AnimationClip[suffixes.Length];

            for (int i = 0; i < suffixes.Length; i++)
            {
                string suffix = suffixes[i];
                string sheetPath = $"{SheetFolder}/BurningWarden_Idle8_{suffix}.png";
                Sprite[] frames = AssetDatabase.LoadAllAssetsAtPath(sheetPath)
                    .OfType<Sprite>()
                    .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                    .ToArray();
                if (frames.Length != FrameCount)
                {
                    Debug.LogError($"BurningWardenIdleAnimationBuilder: '{sheetPath}' has "
                        + $"{frames.Length} sprites; expected {FrameCount}. Build stopped.");
                    return;
                }

                idles[i] = BuildClip(
                    $"BurningWarden_Idle8_{suffix}", frames, FramesPerSecond, true);

                string walkSheetPath =
                    $"{WalkSheetFolder}/BurningWarden_Walk8_{suffix}.png";
                Sprite[] walkFrames = AssetDatabase.LoadAllAssetsAtPath(walkSheetPath)
                    .OfType<Sprite>()
                    .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                    .ToArray();
                if (walkFrames.Length != WalkFrameCount)
                {
                    Debug.LogError($"BurningWardenIdleAnimationBuilder: '{walkSheetPath}' has "
                        + $"{walkFrames.Length} sprites; expected {WalkFrameCount}. "
                        + "Build stopped.");
                    return;
                }

                walks[i] = BuildClip(
                    $"BurningWarden_Walk8_{suffix}", walkFrames,
                    WalkFramesPerSecond, true);

                string attackSheetPath =
                    $"{AttackSheetFolder}/BurningWarden_Attack8_{suffix}.png";
                Sprite[] attackFrames = AssetDatabase.LoadAllAssetsAtPath(attackSheetPath)
                    .OfType<Sprite>()
                    .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                    .ToArray();
                if (attackFrames.Length != AttackFrameCount)
                {
                    Debug.LogError($"BurningWardenIdleAnimationBuilder: '{attackSheetPath}' has "
                        + $"{attackFrames.Length} sprites; expected {AttackFrameCount}. "
                        + "Build stopped.");
                    return;
                }

                attacks[i] = BuildClip(
                    $"BurningWarden_Attack8_{suffix}", attackFrames,
                    AttackFramesPerSecond, false);

                string deathSheetPath =
                    $"{DeathSheetFolder}/BurningWarden_Death8_{suffix}.png";
                Sprite[] deathFrames = AssetDatabase.LoadAllAssetsAtPath(deathSheetPath)
                    .OfType<Sprite>()
                    .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                    .ToArray();
                if (deathFrames.Length != DeathFrameCount)
                {
                    Debug.LogError($"BurningWardenIdleAnimationBuilder: '{deathSheetPath}' has "
                        + $"{deathFrames.Length} sprites; expected {DeathFrameCount}. "
                        + "Build stopped.");
                    return;
                }

                deaths[i] = BuildClip(
                    $"BurningWarden_Death8_{suffix}", deathFrames,
                    DeathFramesPerSecond, false);
            }

            AnimatorController controller =
                AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
            {
                controller =
                    AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            }

            AnimatorControllerParameter[] oldParameters = controller.parameters;
            for (int i = oldParameters.Length - 1; i >= 0; i--)
            {
                controller.RemoveParameter(oldParameters[i]);
            }

            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            foreach (AnimatorStateTransition transition in stateMachine.anyStateTransitions)
            {
                stateMachine.RemoveAnyStateTransition(transition);
            }
            foreach (ChildAnimatorState child in stateMachine.states)
            {
                stateMachine.RemoveState(child.state);
            }
            foreach (Object subAsset in AssetDatabase.LoadAllAssetsAtPath(ControllerPath))
            {
                if (subAsset is BlendTree staleTree)
                {
                    Object.DestroyImmediate(staleTree, true);
                }
            }

            // EnemyAnimator writes locomotion, facing, attack and death presentation values.
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirX", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirY", AnimatorControllerParameterType.Float);
            controller.AddParameter(
                "LocomotionPlayback", AnimatorControllerParameterType.Float);
            controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Dead", AnimatorControllerParameterType.Bool);

            AnimatorControllerParameter[] parameters = controller.parameters;
            foreach (AnimatorControllerParameter parameter in parameters)
            {
                if (parameter.name == "DirY")
                {
                    parameter.defaultFloat = -1f;
                }
                else if (parameter.name == "LocomotionPlayback")
                {
                    parameter.defaultFloat = 1f;
                }
            }
            controller.parameters = parameters;

            AnimatorState idleState = stateMachine.AddState("Idle");
            var idleTree = CreateDirectionTree("Idle8", idles);
            AssetDatabase.AddObjectToAsset(idleTree, controller);
            idleState.motion = idleTree;
            stateMachine.defaultState = idleState;

            AnimatorState walkState = stateMachine.AddState("Walk");
            var walkTree = CreateDirectionTree("Walk8", walks);
            AssetDatabase.AddObjectToAsset(walkTree, controller);
            walkState.motion = walkTree;
            walkState.speedParameterActive = true;
            walkState.speedParameter = "LocomotionPlayback";

            AnimatorState attackState = stateMachine.AddState("Attack");
            var attackTree = CreateDirectionTree("Attack8", attacks);
            AssetDatabase.AddObjectToAsset(attackTree, controller);
            attackState.motion = attackTree;

            AnimatorState deathState = stateMachine.AddState("Death");
            var deathTree = CreateDirectionTree("Death8", deaths);
            AssetDatabase.AddObjectToAsset(deathTree, controller);
            deathState.motion = deathTree;

            AnimatorStateTransition anyToDeath =
                stateMachine.AddAnyStateTransition(deathState);
            anyToDeath.hasExitTime = false;
            anyToDeath.hasFixedDuration = true;
            anyToDeath.duration = 0f;
            anyToDeath.canTransitionToSelf = false;
            anyToDeath.AddCondition(AnimatorConditionMode.If, 0f, "Dead");

            AnimatorStateTransition idleToAttack = idleState.AddTransition(attackState);
            idleToAttack.hasExitTime = false;
            idleToAttack.hasFixedDuration = true;
            idleToAttack.duration = 0f;
            idleToAttack.AddCondition(AnimatorConditionMode.If, 0f, "Attack");

            AnimatorStateTransition walkToAttack = walkState.AddTransition(attackState);
            walkToAttack.hasExitTime = false;
            walkToAttack.hasFixedDuration = true;
            walkToAttack.duration = 0f;
            walkToAttack.AddCondition(AnimatorConditionMode.If, 0f, "Attack");

            AnimatorStateTransition attackToIdle = attackState.AddTransition(idleState);
            attackToIdle.hasExitTime = true;
            attackToIdle.exitTime = 1f;
            attackToIdle.hasFixedDuration = true;
            attackToIdle.duration = 0f;

            AnimatorStateTransition idleToWalk = idleState.AddTransition(walkState);
            idleToWalk.hasExitTime = false;
            idleToWalk.hasFixedDuration = true;
            idleToWalk.duration = 0f;
            idleToWalk.AddCondition(
                AnimatorConditionMode.Greater, MoveThreshold, "Speed");

            AnimatorStateTransition walkToIdle = walkState.AddTransition(idleState);
            walkToIdle.hasExitTime = false;
            walkToIdle.hasFixedDuration = true;
            walkToIdle.duration = 0f;
            walkToIdle.AddCondition(
                AnimatorConditionMode.Less, MoveThreshold, "Speed");
            EditorUtility.SetDirty(controller);

            var data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            if (data == null)
            {
                Debug.LogError($"BurningWardenIdleAnimationBuilder: missing {EnemyDataPath}; "
                    + "art assets were built but not wired.");
                return;
            }

            var serialized = new SerializedObject(data);
            serialized.FindProperty("animatorController").objectReferenceValue = controller;
            serialized.FindProperty("tint").colorValue = Color.white;
            serialized.FindProperty("locomotionPlaybackMultiplier").floatValue = 1f;
            serialized.FindProperty("useEightDirectionFacingHysteresis").boolValue = true;
            serialized.FindProperty("directionHysteresisDegrees").floatValue = 6f;
            serialized.FindProperty("deathPresentationSeconds").floatValue =
                DeathPresentationSeconds;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            foreach (AnimationClip clip in idles)
            {
                AssetDatabase.SaveAssetIfDirty(clip);
            }
            foreach (AnimationClip clip in attacks)
            {
                AssetDatabase.SaveAssetIfDirty(clip);
            }
            foreach (AnimationClip clip in walks)
            {
                AssetDatabase.SaveAssetIfDirty(clip);
            }
            foreach (AnimationClip clip in deaths)
            {
                AssetDatabase.SaveAssetIfDirty(clip);
            }
            AssetDatabase.SaveAssetIfDirty(controller);
            AssetDatabase.SaveAssetIfDirty(data);
            AssetDatabase.Refresh();

            Debug.Log("BurningWardenIdleAnimationBuilder: configured 8 direct-rendered "
                + "looping Idle clips (29 frames at 15fps), 8 looping elbow-corrected "
                + "Walk clips (32 frames at 24fps), 8 one-shot Zombie Punching Attack "
                + "clips (31 frames at 30fps), and 8 one-shot Sword And Shield Death "
                + "clips (60 frames at 15fps). Walk uses LocomotionPlayback and Speed "
                + "transitions; Attack is reachable from Idle and Walk. Dead enters Death "
                + "immediately from Any State and holds its final frame; the death "
                + "presentation delay remains 4 seconds. White source tint and 6-degree "
                + "facing hysteresis remain wired to EnemyData_BurningWarden.");
        }

        private static BlendTree CreateDirectionTree(string name, AnimationClip[] clips)
        {
            var tree = new BlendTree
            {
                name = name,
                blendType = BlendTreeType.SimpleDirectional2D,
                blendParameter = "DirX",
                blendParameterY = "DirY",
                hideFlags = HideFlags.HideInHierarchy,
            };
            for (int i = 0; i < clips.Length; i++)
            {
                tree.AddChild(clips[i], BlendPositions[i]);
            }
            return tree;
        }

        private static AnimationClip BuildClip(
            string clipName, Sprite[] frames, float framesPerSecond, bool loop)
        {
            var clip = new AnimationClip { name = clipName, frameRate = framesPerSecond };
            var binding = EditorCurveBinding.PPtrCurve(
                string.Empty, typeof(SpriteRenderer), "m_Sprite");
            var keyframes = new ObjectReferenceKeyframe[frames.Length];
            for (int i = 0; i < frames.Length; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe
                {
                    time = i / framesPerSecond,
                    value = frames[i],
                };
            }
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            string clipPath = $"{AnimFolder}/{clipName}.anim";
            AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (existing != null)
            {
                EditorUtility.CopySerialized(clip, existing);
                return existing;
            }

            AssetDatabase.CreateAsset(clip, clipPath);
            return clip;
        }

        private static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            string parent = Path.GetDirectoryName(folderPath).Replace('\\', '/');
            string leaf = Path.GetFileName(folderPath);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
