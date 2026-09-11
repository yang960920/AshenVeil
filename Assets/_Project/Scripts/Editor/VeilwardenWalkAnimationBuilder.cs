using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.EditorTools
{
    /// <summary>Installs the approved S45 walk without rebuilding Idle, Attack, or combat data.</summary>
    public static class VeilwardenWalkAnimationBuilder
    {
        public const string SheetFolder = "Assets/_Project/Art/Bosses/Veilwarden/Walk";
        public const int CellSize = 896;
        public const int FrameCount = 42;
        public const float FrameRate = 30f;
        public static readonly Vector2 Pivot = new Vector2(.5f, .292250990857f);

        private static readonly Vector2[] Positions =
        {
            new Vector2(.7071f, -.7071f), Vector2.down,
            new Vector2(-.7071f, -.7071f), Vector2.left,
            new Vector2(-.7071f, .7071f), Vector2.up,
            new Vector2(.7071f, .7071f), Vector2.right,
        };

        public static bool SheetsExist => CharacterSheetSlicer.Walk8Suffixes.All(
            d => File.Exists($"{SheetFolder}/Veilwarden_Walk8_{d}.png"));

        [MenuItem("AshenVeil/Sprites/Build Veilwarden Walk 8-Dir (Approved S45)")]
        public static void BuildWalk8()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Build Veilwarden Walk in Edit Mode.");
            if (!SheetsExist) throw new FileNotFoundException("All eight approved Walk sheets are required.");
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(VeilwardenAnimationBuilder.ControllerPath);
            if (controller == null) throw new InvalidOperationException("Existing Idle controller is required.");
            var machine = controller.layers[0].stateMachine;
            var idle = machine.states.Select(s => s.state).SingleOrDefault(s => s.name == "Idle");
            if (idle == null) throw new InvalidOperationException("Existing Idle state is required.");
            if (controller.parameters.Any(p => p.name == "IsMoving" && p.type != AnimatorControllerParameterType.Bool))
                throw new InvalidOperationException("IsMoving must be an Animator bool.");

            var clips = new AnimationClip[8];
            for (int d = 0; d < clips.Length; d++)
            {
                string name = $"Veilwarden_Walk8_{CharacterSheetSlicer.Walk8Suffixes[d]}";
                string path = $"{SheetFolder}/{name}.png";
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                CharacterSheetSlicer.SliceGrid(path, 7, 6, FrameCount, CellSize, CellSize,
                    VeilwardenAnimationBuilder.PixelsPerUnit, Pivot, name + "_", 8192,
                    TextureImporterCompression.CompressedHQ);
                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>()
                    .OrderBy(s => s.name, StringComparer.Ordinal).ToArray();
                if (sprites.Length != FrameCount) throw new InvalidOperationException(path + " has an invalid frame count.");
                var candidate = new AnimationClip { name = name, frameRate = FrameRate };
                var keys = new ObjectReferenceKeyframe[FrameCount];
                for (int f = 0; f < keys.Length; f++)
                    keys[f] = new ObjectReferenceKeyframe { time = f / FrameRate, value = sprites[f] };
                AnimationUtility.SetObjectReferenceCurve(candidate,
                    EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite"), keys);
                var settings = AnimationUtility.GetAnimationClipSettings(candidate);
                settings.loopTime = true;
                settings.stopTime = FrameCount / FrameRate;
                AnimationUtility.SetAnimationClipSettings(candidate, settings);
                string clipPath = $"{VeilwardenAnimationBuilder.AnimationFolder}/{name}.anim";
                clips[d] = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
                if (clips[d] == null)
                {
                    AssetDatabase.CreateAsset(candidate, clipPath);
                    clips[d] = candidate;
                }
                else
                {
                    EditorUtility.CopySerialized(candidate, clips[d]);
                    UnityEngine.Object.DestroyImmediate(candidate);
                }
                AssetDatabase.SaveAssetIfDirty(clips[d]);
            }

            if (!controller.parameters.Any(p => p.name == "IsMoving"))
                controller.AddParameter("IsMoving", AnimatorControllerParameterType.Bool);
            var walk = machine.states.Select(s => s.state).SingleOrDefault(s => s.name == "Walk")
                ?? machine.AddState("Walk");
            var tree = walk.motion as BlendTree;
            if (tree == null)
            {
                tree = new BlendTree { name = "Walk8", hideFlags = HideFlags.HideInHierarchy };
                AssetDatabase.AddObjectToAsset(tree, controller);
            }
            tree.blendType = BlendTreeType.SimpleDirectional2D;
            tree.blendParameter = "DirX";
            tree.blendParameterY = "DirY";
            tree.children = clips.Select((clip, i) => new ChildMotion
                { motion = clip, position = Positions[i], timeScale = 1f }).ToArray();
            walk.motion = tree;
            walk.speed = 1f;

            var attack = machine.states.Select(s => s.state).SingleOrDefault(s => s.name == "Attack");
            RemoveTransitions(idle, walk);
            RemoveTransitions(walk, idle);
            if (attack != null)
            {
                RemoveTransitions(walk, attack);
                // Attack takes priority over stopping if both conditions become true together.
                AddTransition(walk, attack, "Attack", AnimatorConditionMode.If);
            }
            AddTransition(idle, walk, "IsMoving", AnimatorConditionMode.If);
            AddTransition(walk, idle, "IsMoving", AnimatorConditionMode.IfNot);
            VeilwardenAttackAnimationBuilder.ConfigureAttackExits(controller);
            EditorUtility.SetDirty(tree);
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssetIfDirty(controller);
            Debug.Log("Veilwarden Walk8 ready: 8 directions, 42 frames, 30 fps, loop 1.4s; Idle, Attack and combat values preserved.");
        }

        private static void RemoveTransitions(AnimatorState from, AnimatorState to)
        {
            foreach (var transition in from.transitions.Where(t => t.destinationState == to).ToArray())
                from.RemoveTransition(transition);
        }

        private static void AddTransition(AnimatorState from, AnimatorState to, string parameter, AnimatorConditionMode mode)
        {
            var transition = from.AddTransition(to);
            transition.hasExitTime = false;
            transition.duration = 0f;
            transition.AddCondition(mode, 0f, parameter);
        }
    }
}
