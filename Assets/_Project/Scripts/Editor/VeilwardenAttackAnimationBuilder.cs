using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AshenVeil.EditorTools
{
    /// <summary>Adds the approved S43 attack without rebuilding Idle assets or combat data.</summary>
    public static class VeilwardenAttackAnimationBuilder
    {
        public const string SheetFolder = "Assets/_Project/Art/Bosses/Veilwarden/Attack";
        public const int CellSize = 896;
        public const int FrameCount = 38;
        public const float FrameRate = 30f;
        public static readonly Vector2 Pivot = new Vector2(0.5f, 0.292250990857f);

        private static readonly Vector2[] Positions =
        {
            new Vector2(.7071f, -.7071f), Vector2.down,
            new Vector2(-.7071f, -.7071f), Vector2.left,
            new Vector2(-.7071f, .7071f), Vector2.up,
            new Vector2(.7071f, .7071f), Vector2.right,
        };

        public static bool SheetsExist => CharacterSheetSlicer.Walk8Suffixes.All(
            d => File.Exists($"{SheetFolder}/Veilwarden_Attack8_{d}.png"));

        [MenuItem("AshenVeil/Sprites/Build Veilwarden Attack 8-Dir (Approved S43)")]
        public static void BuildAttack8()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Build Veilwarden Attack in Edit Mode.");
            if (!SheetsExist) throw new FileNotFoundException("All eight approved attack sheets are required.");
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(
                VeilwardenAnimationBuilder.ControllerPath);
            if (controller == null) throw new InvalidOperationException("Build the existing Idle controller first.");
            var machine = controller.layers[0].stateMachine;
            var idle = machine.states.Select(s => s.state).SingleOrDefault(s => s.name == "Idle");
            if (idle == null) throw new InvalidOperationException("Existing Idle state is required.");

            var clips = new AnimationClip[8];
            for (int d = 0; d < clips.Length; d++)
            {
                string suffix = CharacterSheetSlicer.Walk8Suffixes[d];
                string name = $"Veilwarden_Attack8_{suffix}";
                string path = $"{SheetFolder}/{name}.png";
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                CharacterSheetSlicer.SliceGrid(path, 8, 5, FrameCount, CellSize, CellSize,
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
                settings.loopTime = false;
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

            if (!controller.parameters.Any(p => p.name == "Attack"))
                controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
            if (controller.parameters.Single(p => p.name == "Attack").type != AnimatorControllerParameterType.Trigger)
                throw new InvalidOperationException("Attack must be an Animator trigger.");
            var attack = machine.states.Select(s => s.state).SingleOrDefault(s => s.name == "Attack")
                ?? machine.AddState("Attack");
            var tree = attack.motion as BlendTree;
            if (tree == null)
            {
                tree = new BlendTree { name = "Attack8", hideFlags = HideFlags.HideInHierarchy };
                AssetDatabase.AddObjectToAsset(tree, controller);
            }
            tree.blendType = BlendTreeType.SimpleDirectional2D;
            tree.blendParameter = "DirX";
            tree.blendParameterY = "DirY";
            tree.children = clips.Select((clip, i) => new ChildMotion
                { motion = clip, position = Positions[i], timeScale = 1f }).ToArray();
            attack.motion = tree;
            attack.speed = 1f;
            foreach (var transition in idle.transitions.Where(t => t.destinationState == attack).ToArray())
                idle.RemoveTransition(transition);
            foreach (var transition in attack.transitions.Where(t => t.destinationState == idle).ToArray())
                attack.RemoveTransition(transition);
            var enter = idle.AddTransition(attack);
            enter.hasExitTime = false;
            enter.duration = 0f;
            enter.AddCondition(AnimatorConditionMode.If, 0f, "Attack");
            var leave = attack.AddTransition(idle);
            leave.hasExitTime = true;
            leave.exitTime = 1f;
            leave.duration = 0f;
            machine.defaultState = idle;
            EditorUtility.SetDirty(tree);
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssetIfDirty(controller);
            BuildGuardIdle8();
            Debug.Log("Veilwarden Attack8 ready: 8 directions, 38 frames, 30 fps, PPU 400; greatsword guard Idle installed.");
        }

        [MenuItem("AshenVeil/Sprites/Use Veilwarden Greatsword Guard Idle")]
        public static void BuildGuardIdle8()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Build Veilwarden Guard in Edit Mode.");
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(VeilwardenAnimationBuilder.ControllerPath);
            if (controller == null) throw new InvalidOperationException("Existing Veilwarden controller is required.");
            var idle = controller.layers[0].stateMachine.states.Single(s => s.state.name == "Idle").state;
            var tree = idle.motion as BlendTree;
            if (tree == null) throw new InvalidOperationException("Directional Idle tree is required.");
            var binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");
            var guards = new AnimationClip[8];
            var sprites = new Sprite[8];
            // Reuse the approved grounded opening pose. No new textures, reslicing or
            // invented breathing motion; the original shield Idle assets remain available.
            for (int i = 0; i < guards.Length; i++)
            {
                string suffix = CharacterSheetSlicer.Walk8Suffixes[i];
                var attack = AssetDatabase.LoadAssetAtPath<AnimationClip>(
                    $"{VeilwardenAnimationBuilder.AnimationFolder}/Veilwarden_Attack8_{suffix}.anim");
                if (attack == null) throw new InvalidOperationException($"Missing approved Attack clip: {suffix}");
                sprites[i] = AnimationUtility.GetObjectReferenceCurve(attack, binding).First().value as Sprite;
                if (sprites[i] == null) throw new InvalidOperationException($"Missing guard sprite: {suffix}");
            }
            for (int i = 0; i < guards.Length; i++)
            {
                string name = $"Veilwarden_Guard8_{CharacterSheetSlicer.Walk8Suffixes[i]}";
                var candidate = new AnimationClip { name = name, frameRate = 30f };
                AnimationUtility.SetObjectReferenceCurve(candidate, binding, new[]
                {
                    new ObjectReferenceKeyframe { time = 0f, value = sprites[i] },
                    new ObjectReferenceKeyframe { time = 1f, value = sprites[i] },
                });
                var settings = AnimationUtility.GetAnimationClipSettings(candidate);
                settings.loopTime = true;
                settings.stopTime = 1f;
                AnimationUtility.SetAnimationClipSettings(candidate, settings);
                string path = $"{VeilwardenAnimationBuilder.AnimationFolder}/{name}.anim";
                guards[i] = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                if (guards[i] == null)
                {
                    AssetDatabase.CreateAsset(candidate, path);
                    guards[i] = candidate;
                }
                else
                {
                    EditorUtility.CopySerialized(candidate, guards[i]);
                    UnityEngine.Object.DestroyImmediate(candidate);
                }
                AssetDatabase.SaveAssetIfDirty(guards[i]);
            }
            tree.children = guards.Select((clip, i) => new ChildMotion
                { motion = clip, position = Positions[i], timeScale = 1f }).ToArray();
            ConfigureAttackExits(controller);
            EditorUtility.SetDirty(tree);
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssetIfDirty(controller);

            var prefab = PrefabUtility.LoadPrefabContents(VeilwardenAnimationBuilder.PrefabPath);
            try
            {
                prefab.GetComponent<SpriteRenderer>().sprite = sprites[1]; // S before the first Animator tick.
                PrefabUtility.SaveAsPrefabAsset(prefab, VeilwardenAnimationBuilder.PrefabPath);
            }
            finally { PrefabUtility.UnloadPrefabContents(prefab); }
            Debug.Log("Veilwarden Idle now uses the eight approved greatsword guard poses.");
        }

        public static void ConfigureAttackExits(AnimatorController controller)
        {
            var states = controller.layers[0].stateMachine.states.Select(s => s.state).ToArray();
            var attack = states.SingleOrDefault(s => s.name == "Attack");
            var idle = states.Single(s => s.name == "Idle");
            var walk = states.SingleOrDefault(s => s.name == "Walk");
            if (attack == null) return;
            foreach (var transition in attack.transitions.Where(t => t.destinationState == idle
                || (walk != null && t.destinationState == walk)).ToArray()) attack.RemoveTransition(transition);
            if (walk != null)
            {
                var moving = attack.AddTransition(walk);
                moving.hasExitTime = true;
                moving.exitTime = 1f;
                moving.duration = 0f;
                moving.AddCondition(AnimatorConditionMode.If, 0f, "IsMoving");
            }
            var stopped = attack.AddTransition(idle);
            stopped.hasExitTime = true;
            stopped.exitTime = 1f;
            stopped.duration = 0f;
            if (walk != null) stopped.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsMoving");
        }
    }
}
