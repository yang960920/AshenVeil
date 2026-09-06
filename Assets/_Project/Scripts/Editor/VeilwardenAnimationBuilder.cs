using System.IO;
using System.Linq;
using AshenVeil.Boss;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Imports the directly rendered Veilwarden Idle set, builds an eight-direction
    /// BlendTree, and wires it to the existing Boss_Veilwarden prefab without changing
    /// combat values or replacing the prefab asset.
    /// </summary>
    public static class VeilwardenAnimationBuilder
    {
        public const string SheetFolder =
            "Assets/_Project/Art/Bosses/Veilwarden/Idle";
        public const string AnimationFolder =
            "Assets/_Project/Animation/Bosses/Veilwarden";
        public const string ControllerPath =
            AnimationFolder + "/Veilwarden_Idle.controller";
        public const string PrefabPath =
            "Assets/_Project/Prefabs/Bosses/Boss_Veilwarden.prefab";

        public const int FrameCount = 32;
        public const int PixelsPerUnit = 400;
        public const float FrameSeconds = 0.08f;
        public const float DurationSeconds = FrameCount * FrameSeconds;

        private static readonly Vector2 SharedPivot =
            new Vector2(0.5f, 0.136439234f);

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

        [MenuItem("AshenVeil/Sprites/Slice Veilwarden Idle 8-Dir (8 sheets, 8x4)")]
        public static void SliceIdle8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{SheetFolder}/Veilwarden_Idle8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: FrameCount,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: PixelsPerUnit,
                    pivot: SharedPivot,
                    namePrefix: $"Veilwarden_Idle8_{suffix}_",
                    maxTextureSize: 4096,
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Build Veilwarden Idle 8-Dir")]
        public static void BuildVeilwardenIdle8()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("VeilwardenAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            SliceIdle8();
            BuildAnimatorAssets();
            // Re-running the Idle builder must not discard an installed Attack set.
            if (VeilwardenAttackAnimationBuilder.SheetsExist)
                VeilwardenAttackAnimationBuilder.BuildAttack8();
            if (VeilwardenWalkAnimationBuilder.SheetsExist)
                VeilwardenWalkAnimationBuilder.BuildWalk8();
            if (VeilwardenDeathAnimationBuilder.AssetsExist)
                VeilwardenDeathAnimationBuilder.BuildDeath8();
        }

        private static void BuildAnimatorAssets()
        {
            EnsureFolder(AnimationFolder);
            string[] suffixes = CharacterSheetSlicer.Walk8Suffixes;
            var clips = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                string clipName = $"Veilwarden_Idle8_{suffixes[i]}";
                clips[i] = BuildClip($"{SheetFolder}/{clipName}.png", clipName);
                if (clips[i] == null)
                {
                    Debug.LogError($"VeilwardenAnimationBuilder: {suffixes[i]} is missing or "
                        + "is not sliced to exactly 32 sprites.");
                    return;
                }
            }

            AnimatorController controller =
                AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            }

            RebuildController(controller, clips);
            Sprite defaultSprite = AssetDatabase.LoadAllAssetsAtPath(
                    $"{SheetFolder}/Veilwarden_Idle8_S.png")
                .OfType<Sprite>()
                .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                .FirstOrDefault();
            if (defaultSprite == null || !WireExistingPrefab(controller, defaultSprite))
            {
                return;
            }

            foreach (AnimationClip clip in clips)
            {
                AssetDatabase.SaveAssetIfDirty(clip);
            }
            AssetDatabase.SaveAssetIfDirty(controller);
            AssetDatabase.Refresh();

            Debug.Log("VeilwardenAnimationBuilder: built 8 looping Idle clips (32 sprites, "
                + "2.56s), rebuilt the existing controller in place, and wired Animator plus "
                + "BossAnimator to Boss_Veilwarden without changing gameplay values.");
        }

        private static void RebuildController(
            AnimatorController controller, AnimationClip[] clips)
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

            controller.AddParameter("DirX", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirY", AnimatorControllerParameterType.Float);
            AnimatorControllerParameter[] parameters = controller.parameters;
            foreach (AnimatorControllerParameter parameter in parameters)
            {
                if (parameter.name == "DirY") parameter.defaultFloat = -1f;
            }
            controller.parameters = parameters;

            AnimatorState idle = stateMachine.AddState("Idle");
            var tree = new BlendTree
            {
                name = "Idle8",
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
            idle.motion = tree;
            stateMachine.defaultState = idle;
            EditorUtility.SetDirty(controller);
        }

        private static bool WireExistingPrefab(
            RuntimeAnimatorController controller, Sprite defaultSprite)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            if (root == null)
            {
                Debug.LogError($"VeilwardenAnimationBuilder: prefab not found at {PrefabPath}.");
                return false;
            }

            try
            {
                SpriteRenderer renderer = root.GetComponent<SpriteRenderer>();
                if (renderer == null)
                {
                    Debug.LogError("VeilwardenAnimationBuilder: Boss_Veilwarden has no SpriteRenderer.");
                    return false;
                }

                Animator animator = root.GetComponent<Animator>();
                if (animator == null) animator = root.AddComponent<Animator>();
                if (root.GetComponent<BossAnimator>() == null) root.AddComponent<BossAnimator>();

                animator.runtimeAnimatorController = controller;
                animator.applyRootMotion = false;
                renderer.sprite = defaultSprite;
                renderer.color = Color.white;

                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                return true;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static AnimationClip BuildClip(string sheetPath, string clipName)
        {
            Sprite[] frames = AssetDatabase.LoadAllAssetsAtPath(sheetPath)
                .OfType<Sprite>()
                .OrderBy(sprite => sprite.name, System.StringComparer.Ordinal)
                .ToArray();
            if (frames.Length != FrameCount)
            {
                return null;
            }

            var clip = new AnimationClip
            {
                name = clipName,
                frameRate = 1f / FrameSeconds,
            };
            var keyframes = new ObjectReferenceKeyframe[FrameCount];
            for (int i = 0; i < FrameCount; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe
                {
                    time = i * FrameSeconds,
                    value = frames[i],
                };
            }
            var binding = EditorCurveBinding.PPtrCurve(
                string.Empty, typeof(SpriteRenderer), "m_Sprite");
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            string path = $"{AnimationFolder}/{clipName}.anim";
            AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(clip, existing);
                return existing;
            }

            AssetDatabase.CreateAsset(clip, path);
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
