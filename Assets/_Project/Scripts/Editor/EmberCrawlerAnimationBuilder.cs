using System.IO;
using System.Linq;
using AshenVeil.Enemy;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Imports the FBX-rendered Ember Crawler Walk and Self-Destruct sheets, creates the
    /// directional clips, and wires them to the existing EnemyData_EmberCrawler asset.
    /// Re-running preserves sprite IDs, AnimationClip GUIDs and the AnimatorController GUID.
    /// </summary>
    public static class EmberCrawlerAnimationBuilder
    {
        public const string WalkSheetFolder =
            "Assets/_Project/Art/Enemies/EmberCrawler/Walk";
        public const string SelfDestructSheetFolder =
            "Assets/_Project/Art/Enemies/EmberCrawler/SelfDestruct";
        public const string AnimFolder =
            "Assets/_Project/Animation/Enemies/EmberCrawler";
        public const string ControllerPath =
            AnimFolder + "/EmberCrawler_Locomotion.controller";
        public const string EnemyDataPath =
            "Assets/_Project/ScriptableObjects/Enemies/EnemyData_EmberCrawler.asset";

        public const int FrameCount = 32;
        public const int PixelsPerUnit = 256;
        public const float WalkDurationSeconds = 1.92f;
        public const float SelfDestructDurationSeconds = 2.89f;
        public const float DamageFrameTimeSeconds = EnemyDeathExplosion.DamageFrameDelaySeconds;

        private const float WalkFrameSeconds = 0.06f;
        private const float WalkEnterThreshold = 0.15f;
        private const float WalkExitThreshold = 0.05f;
        private const float LocomotionPlaybackMultiplier = 2.5f;
        private const float DirectionHysteresisDegrees = 7.5f;
        private static readonly Vector2 SharedPivot = new Vector2(0.5f, 0.404868126f);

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

        [MenuItem("AshenVeil/Sprites/Slice Ember Crawler Walk 8-Dir (8 sheets, 8x4)")]
        public static void SliceWalk8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{WalkSheetFolder}/EmberCrawler_Walk8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: FrameCount,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: PixelsPerUnit,
                    pivot: SharedPivot,
                    namePrefix: $"EmberCrawler_Walk8_{suffix}_",
                    maxTextureSize: 4096,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Slice Ember Crawler Self-Destruct 8-Dir (8 sheets, 8x4)")]
        public static void SliceSelfDestruct8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{SelfDestructSheetFolder}/EmberCrawler_SelfDestruct8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: FrameCount,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: PixelsPerUnit,
                    pivot: SharedPivot,
                    namePrefix: $"EmberCrawler_SelfDestruct8_{suffix}_",
                    maxTextureSize: 4096,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Build Ember Crawler Animator (Walk + Self-Destruct 8-Dir)")]
        public static void BuildAnimator()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("EmberCrawlerAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            BuildAnimatorAssets();
        }

        [MenuItem("AshenVeil/Sprites/Build Ember Crawler Art (Walk + Self-Destruct 8-Dir)")]
        public static void BuildEmberCrawlerArt()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("EmberCrawlerAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            SliceWalk8();
            SliceSelfDestruct8();
            BuildAnimatorAssets();
        }

        private static void BuildAnimatorAssets()
        {
            EnsureFolder(AnimFolder);
            string[] suffixes = CharacterSheetSlicer.Walk8Suffixes;
            var idle8 = new AnimationClip[suffixes.Length];
            var walk8 = new AnimationClip[suffixes.Length];
            var selfDestruct8 = new AnimationClip[suffixes.Length];

            for (int i = 0; i < suffixes.Length; i++)
            {
                string suffix = suffixes[i];
                string walkName = $"EmberCrawler_Walk8_{suffix}";
                string walkPath = $"{WalkSheetFolder}/{walkName}.png";

                idle8[i] = BuildIdleClip(walkPath, $"EmberCrawler_Idle8_{suffix}");
                walk8[i] = BuildWalkClip(walkPath, walkName);

                string selfDestructName = $"EmberCrawler_SelfDestruct8_{suffix}";
                selfDestruct8[i] = BuildSelfDestructClip(
                    $"{SelfDestructSheetFolder}/{selfDestructName}.png", selfDestructName);

                if (idle8[i] == null || walk8[i] == null || selfDestruct8[i] == null)
                {
                    Debug.LogError($"EmberCrawlerAnimationBuilder: {suffix} is missing or is not "
                        + "sliced to exactly 32 sprites. Run the full Ember Crawler art builder.");
                    return;
                }
            }

            AnimatorController controller =
                AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            }

            RebuildController(controller, idle8, walk8, selfDestruct8);

            // A clean batchmode checkout can import ScriptableObject YAML before the runtime
            // assembly has finished its first domain reload. Force this one owned dependency
            // current before resolving it so the initial builder run also wires the data.
            AssetDatabase.ImportAsset(EnemyDataPath,
                ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            EnemyData data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            if (data == null)
            {
                Debug.LogError($"EnemyData_EmberCrawler not found at {EnemyDataPath}; "
                    + "art assets were built but not wired.");
                return;
            }

            var serialized = new SerializedObject(data);
            serialized.FindProperty("animatorController").objectReferenceValue = controller;
            // The old orange placeholder tint would recolor the authored PBR render.
            serialized.FindProperty("tint").colorValue = Color.white;
            // This small, fast crawler otherwise travels almost seven body lengths during one
            // authored 1.92-second cycle. Match the established RotHound stride correction and
            // keep its asymmetric direct-rendered facing stable around steering boundaries.
            serialized.FindProperty("locomotionPlaybackMultiplier").floatValue =
                LocomotionPlaybackMultiplier;
            serialized.FindProperty("useEightDirectionFacingHysteresis").boolValue = true;
            serialized.FindProperty("directionHysteresisDegrees").floatValue =
                DirectionHysteresisDegrees;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            foreach (AnimationClip clip in idle8.Concat(walk8).Concat(selfDestruct8))
            {
                AssetDatabase.SaveAssetIfDirty(clip);
            }
            AssetDatabase.SaveAssetIfDirty(controller);
            AssetDatabase.SaveAssetIfDirty(data);
            AssetDatabase.Refresh();

            Debug.Log("EmberCrawlerAnimationBuilder: built 8 static directional Idle clips, "
                + "8 looping Walk clips (32 sprites, 1.92s), and 8 non-looping SelfDestruct "
                + "clips (32 sprites, 2.89s) with the one-shot damage event at frame 22 / 1.68s. "
                + "Applied 2.5x locomotion playback, eight-direction facing hysteresis, and "
                + "separate Walk enter/exit thresholds without changing gameplay values. "
                + "Wired the existing EnemyData_EmberCrawler.");
        }

        private static void RebuildController(AnimatorController controller,
            AnimationClip[] idle8, AnimationClip[] walk8, AnimationClip[] selfDestruct8)
        {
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

            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirX", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirY", AnimatorControllerParameterType.Float);
            controller.AddParameter("LocomotionPlayback", AnimatorControllerParameterType.Float);
            controller.AddParameter("Dead", AnimatorControllerParameterType.Bool);
            AnimatorControllerParameter[] parameters = controller.parameters;
            foreach (AnimatorControllerParameter parameter in parameters)
            {
                if (parameter.name == "DirY") parameter.defaultFloat = -1f;
                if (parameter.name == "LocomotionPlayback") parameter.defaultFloat = 1f;
                if (parameter.name == "Dead") parameter.defaultBool = false;
            }
            controller.parameters = parameters;

            AnimatorState idleState = stateMachine.AddState("Idle");
            idleState.motion = BuildDirectionalTree(controller, "Idle8", idle8);
            stateMachine.defaultState = idleState;

            AnimatorState walkState = stateMachine.AddState("Walk");
            walkState.motion = BuildDirectionalTree(controller, "Walk8", walk8);
            walkState.speedParameterActive = true;
            walkState.speedParameter = "LocomotionPlayback";

            AnimatorState selfDestructState = stateMachine.AddState("SelfDestruct");
            selfDestructState.motion = BuildDirectionalTree(
                controller, "SelfDestruct8", selfDestruct8);
            selfDestructState.speedParameterActive = false;

            AnimatorStateTransition idleToWalk = idleState.AddTransition(walkState);
            ConfigureSpeedTransition(
                idleToWalk, AnimatorConditionMode.Greater, WalkEnterThreshold);
            AnimatorStateTransition walkToIdle = walkState.AddTransition(idleState);
            ConfigureSpeedTransition(
                walkToIdle, AnimatorConditionMode.Less, WalkExitThreshold);

            AnimatorStateTransition anyToSelfDestruct =
                stateMachine.AddAnyStateTransition(selfDestructState);
            anyToSelfDestruct.hasExitTime = false;
            anyToSelfDestruct.hasFixedDuration = true;
            anyToSelfDestruct.duration = 0f;
            anyToSelfDestruct.canTransitionToSelf = false;
            anyToSelfDestruct.AddCondition(AnimatorConditionMode.If, 0f, "Dead");

            // Intentionally no outgoing transition: the final rubble sprite remains until the
            // existing EnemyDeathPresentation corpse/fade pipeline destroys the object.
            EditorUtility.SetDirty(controller);
        }

        private static BlendTree BuildDirectionalTree(
            AnimatorController controller, string name, AnimationClip[] clips)
        {
            var tree = new BlendTree
            {
                name = name,
                blendType = BlendTreeType.SimpleDirectional2D,
                blendParameter = "DirX",
                blendParameterY = "DirY",
                hideFlags = HideFlags.HideInHierarchy,
            };
            AssetDatabase.AddObjectToAsset(tree, controller);
            for (int i = 0; i < clips.Length; i++)
            {
                tree.AddChild(clips[i], BlendPositions[i]);
            }
            return tree;
        }

        private static void ConfigureSpeedTransition(
            AnimatorStateTransition transition, AnimatorConditionMode mode, float threshold)
        {
            transition.hasExitTime = false;
            transition.hasFixedDuration = true;
            transition.duration = 0f;
            transition.AddCondition(mode, threshold, "Speed");
        }

        private static AnimationClip BuildIdleClip(string sheetPath, string clipName)
        {
            Sprite[] frames = LoadFrames(sheetPath);
            if (frames == null) return null;

            var clip = new AnimationClip { name = clipName, frameRate = 1f };
            SetSpriteCurve(clip, new[]
            {
                new ObjectReferenceKeyframe { time = 0f, value = frames[0] },
            });
            SetLoop(clip, false);
            return SaveClipInPlace(clip, clipName);
        }

        private static AnimationClip BuildWalkClip(string sheetPath, string clipName)
        {
            Sprite[] frames = LoadFrames(sheetPath);
            if (frames == null) return null;

            var clip = new AnimationClip { name = clipName, frameRate = 1f / WalkFrameSeconds };
            var keyframes = new ObjectReferenceKeyframe[FrameCount + 1];
            for (int i = 0; i < FrameCount; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe
                {
                    time = i * WalkFrameSeconds,
                    value = frames[i],
                };
            }
            keyframes[FrameCount] = new ObjectReferenceKeyframe
            {
                time = WalkDurationSeconds,
                value = frames[0],
            };
            SetSpriteCurve(clip, keyframes);
            SetLoop(clip, true);
            return SaveClipInPlace(clip, clipName);
        }

        private static AnimationClip BuildSelfDestructClip(string sheetPath, string clipName)
        {
            Sprite[] frames = LoadFrames(sheetPath);
            if (frames == null) return null;

            float[] startTimes = BuildSelfDestructStartTimes();
            var clip = new AnimationClip { name = clipName, frameRate = 100f };
            var keyframes = new ObjectReferenceKeyframe[FrameCount + 1];
            for (int i = 0; i < FrameCount; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe
                {
                    time = startTimes[i],
                    value = frames[i],
                };
            }
            keyframes[FrameCount] = new ObjectReferenceKeyframe
            {
                time = SelfDestructDurationSeconds,
                value = frames[FrameCount - 1],
            };
            SetSpriteCurve(clip, keyframes);
            SetLoop(clip, false);
            AnimationUtility.SetAnimationEvents(clip, new[]
            {
                new AnimationEvent
                {
                    time = DamageFrameTimeSeconds,
                    functionName = nameof(EnemyDeathExplosion.ApplyExplosionDamageAtAnimationFrame),
                },
            });
            return SaveClipInPlace(clip, clipName);
        }

        private static float[] BuildSelfDestructStartTimes()
        {
            var times = new float[FrameCount];
            float time = 0f;
            for (int i = 0; i < FrameCount; i++)
            {
                times[i] = time;
                if (i <= 20) time += 0.08f;
                else if (i <= 23) time += 0.05f;
                else if (i <= 30) time += 0.08f;
                else time += 0.5f;
            }
            return times;
        }

        private static Sprite[] LoadFrames(string sheetPath)
        {
            Sprite[] frames = AssetDatabase.LoadAllAssetsAtPath(sheetPath)
                .OfType<Sprite>()
                .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                .ToArray();
            return frames.Length == FrameCount ? frames : null;
        }

        private static void SetSpriteCurve(
            AnimationClip clip, ObjectReferenceKeyframe[] keyframes)
        {
            var binding = EditorCurveBinding.PPtrCurve(
                string.Empty, typeof(SpriteRenderer), "m_Sprite");
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);
        }

        private static void SetLoop(AnimationClip clip, bool loop)
        {
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
        }

        private static AnimationClip SaveClipInPlace(AnimationClip clip, string clipName)
        {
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
            if (AssetDatabase.IsValidFolder(folderPath)) return;

            string parent = Path.GetDirectoryName(folderPath).Replace('\\', '/');
            string leaf = Path.GetFileName(folderPath);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
