using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace AshenVeil.EditorTools
{
    /// <summary>Installs the approved S47 death. Cropped frames retain the original ground anchor.</summary>
    public static class VeilwardenDeathAnimationBuilder
    {
        public const string SheetFolder = "Assets/_Project/Art/Bosses/Veilwarden/Death";
        public const string ManifestPath = SheetFolder + "/Death8_AtlasManifest.json";
        public const int FrameCount = 118;
        public const float FrameRate = 30f;
        public static bool AssetsExist => File.Exists(ManifestPath);

        [Serializable] public class AtlasManifest
        {
            public int framesPerDirection, pixelsPerUnit, sourceCell;
            public float fps, sourcePivotX, sourcePivotY;
            public string[] directions;
            public AtlasPage[] pages;
        }
        [Serializable] public class AtlasPage
        {
            public string file;
            public int width, height;
            public AtlasSprite[] sprites;
        }
        [Serializable] public class AtlasSprite
        {
            public string name, direction;
            public int frame, x, y, width, height, cropX, cropY;
            public float pivotX, pivotY;
        }

        private static readonly Vector2[] Positions =
        {
            new Vector2(.7071f, -.7071f), Vector2.down,
            new Vector2(-.7071f, -.7071f), Vector2.left,
            new Vector2(-.7071f, .7071f), Vector2.up,
            new Vector2(.7071f, .7071f), Vector2.right,
        };

        [MenuItem("AshenVeil/Sprites/Build Veilwarden Death 8-Dir (Approved S47)")]
        public static void BuildDeath8()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Build Veilwarden Death in Edit Mode.");
            if (!AssetsExist) throw new FileNotFoundException(ManifestPath);
            var manifest = JsonUtility.FromJson<AtlasManifest>(File.ReadAllText(ManifestPath));
            if (manifest.framesPerDirection != FrameCount || manifest.fps != FrameRate ||
                manifest.pixelsPerUnit != VeilwardenAnimationBuilder.PixelsPerUnit ||
                !manifest.directions.SequenceEqual(CharacterSheetSlicer.Walk8Suffixes) ||
                manifest.pages.Any(p => !File.Exists(SheetFolder + "/" + p.file)))
                throw new InvalidOperationException("Death atlas manifest or pages are incomplete.");
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(VeilwardenAnimationBuilder.ControllerPath);
            if (controller == null) throw new InvalidOperationException("Existing Idle controller is required.");
            var machine = controller.layers[0].stateMachine;
            if (machine.defaultState == null || machine.defaultState.name != "Idle")
                throw new InvalidOperationException("Existing default Idle state is required.");
            if (controller.parameters.Any(p => p.name == "Dead" && p.type != AnimatorControllerParameterType.Bool))
                throw new InvalidOperationException("Dead must be an Animator bool.");

            var sprites = new Dictionary<string, Sprite>(StringComparer.Ordinal);
            foreach (var page in manifest.pages)
            {
                string path = SheetFolder + "/" + page.file;
                ImportPage(path, page, manifest.pixelsPerUnit);
                foreach (var sprite in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>())
                    sprites.Add(sprite.name, sprite);
            }
            if (sprites.Count != 8 * FrameCount) throw new InvalidOperationException("Death requires 944 unique frames.");
            var clips = new AnimationClip[8];
            for (int d = 0; d < clips.Length; d++)
            {
                string name = "Veilwarden_Death8_" + manifest.directions[d];
                var candidate = new AnimationClip { name = name, frameRate = FrameRate };
                var keys = new ObjectReferenceKeyframe[FrameCount];
                for (int f = 0; f < FrameCount; f++)
                    keys[f] = new ObjectReferenceKeyframe { time = f / FrameRate, value = sprites[$"{name}_{f:000}"] };
                AnimationUtility.SetObjectReferenceCurve(candidate,
                    EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite"), keys);
                var settings = AnimationUtility.GetAnimationClipSettings(candidate);
                settings.loopTime = false;
                settings.stopTime = FrameCount / FrameRate;
                AnimationUtility.SetAnimationClipSettings(candidate, settings);
                string path = VeilwardenAnimationBuilder.AnimationFolder + "/" + name + ".anim";
                clips[d] = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                if (clips[d] == null)
                {
                    AssetDatabase.CreateAsset(candidate, path);
                    clips[d] = candidate;
                }
                else
                {
                    EditorUtility.CopySerialized(candidate, clips[d]);
                    UnityEngine.Object.DestroyImmediate(candidate);
                }
                AssetDatabase.SaveAssetIfDirty(clips[d]);
            }

            if (!controller.parameters.Any(p => p.name == "Dead"))
                controller.AddParameter("Dead", AnimatorControllerParameterType.Bool);
            var death = machine.states.Select(s => s.state).SingleOrDefault(s => s.name == "Death")
                ?? machine.AddState("Death");
            var tree = death.motion as BlendTree;
            if (tree == null)
            {
                tree = new BlendTree { name = "Death8", hideFlags = HideFlags.HideInHierarchy };
                AssetDatabase.AddObjectToAsset(tree, controller);
            }
            tree.blendType = BlendTreeType.SimpleDirectional2D;
            tree.blendParameter = "DirX";
            tree.blendParameterY = "DirY";
            tree.children = clips.Select((clip, i) => new ChildMotion
                { motion = clip, position = Positions[i], timeScale = 1f }).ToArray();
            death.motion = tree;
            death.speed = 1f;
            foreach (var transition in death.transitions.ToArray()) death.RemoveTransition(transition);
            foreach (var transition in machine.anyStateTransitions.Where(t => t.destinationState == death).ToArray())
                machine.RemoveAnyStateTransition(transition);
            var enter = machine.AddAnyStateTransition(death);
            enter.hasExitTime = false;
            enter.duration = 0f;
            enter.canTransitionToSelf = false;
            enter.AddCondition(AnimatorConditionMode.If, 0f, "Dead");
            EditorUtility.SetDirty(tree);
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssetIfDirty(controller);
            Debug.Log($"Veilwarden Death8 ready: 8 x 118 frames, 30 fps, once; {manifest.pages.Length} cropped atlas pages. Idle, Attack, Walk and prefab preserved.");
        }

        private static void ImportPage(string path, AtlasPage page, int pixelsPerUnit)
        {
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 4096;
            importer.mipmapEnabled = false;
            importer.isReadable = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Bilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);

            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            var ids = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            var existing = new Dictionary<string, GUID>();
            if (ids != null)
                foreach (var pair in ids.GetNameFileIdPairs()) existing[pair.name] = pair.GetFileGUID();
            var rects = page.sprites.Select(s => new SpriteRect
            {
                name = s.name,
                spriteID = existing.TryGetValue(s.name, out var id) ? id : GUID.Generate(),
                rect = new Rect(s.x, s.y, s.width, s.height),
                alignment = SpriteAlignment.Custom,
                pivot = new Vector2(s.pivotX, s.pivotY),
            }).ToArray();
            provider.SetSpriteRects(rects);
            ids?.SetNameFileIdPairs(rects.Select(s => new SpriteNameFileIdPair(s.name, s.spriteID)).ToArray());
            provider.Apply();
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (texture.width != page.width || texture.height != page.height)
                throw new InvalidOperationException("Death atlas must not be rescaled: " + path);
        }
    }
}
