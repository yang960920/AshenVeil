using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using System.IO;
using System.Linq;
using AshenVeil.Enemy;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// Slices the AshCaster 8-direction Idle sheets (the Necromancer render set, owner delivery
    /// 2026-08-10: GPT -> Tripo -> Blender "Standing Idle 02" retarget, Docs/17) and builds the
    /// AshCaster locomotion animator. AshCaster reuses the existing data-driven enemy pipeline -
    /// no new enemy type: EnemyData_AshCaster gets the controller and a white tint, everything
    /// else (stats, projectile, scale 1.05) stays untouched.
    ///
    /// Menu: AshenVeil > Sprites > Slice AshCaster Idle 8-Dir (8 sheets, 8x4)
    ///   - 4096x2048 sheets, 8x4 grid of 512px cells, 32 frames per direction, PPU 256,
    ///     CompressedHQ - the HollowThrall/RotHound sheet contract. Custom pivot
    ///     (0.5, 0.237308277) = the Blender world origin projected into the cell, shared by
    ///     every frame of every direction so facing swaps never hop.
    ///
    /// Menu: AshenVeil > Sprites > Build AshCaster Animator (Idle 8-Dir)
    ///   - 8 looping clips at 6.153846 fps (157 source frames / 30 fps sampled to 32 without a
    ///     duplicated end frame - keeps the approved preview timing; NOT the 17 fps player value)
    ///     and AshCaster_Locomotion.controller: params Speed/DirX/DirY/LocomotionPlayback (all
    ///     read by EnemyAnimator every frame, so all four must exist), default facing S
    ///     (DirX 0 / DirY -1), a single default Idle state on a SimpleDirectional2D tree with
    ///     DIRECT direction mapping (E sheet faces screen-right; no HollowThrall E/W mirror).
    ///     Only Idle exists by owner instruction - while Walk art is pending, moving AshCasters
    ///     play Idle (explicit temporary state, do not clone Walk from it).
    ///   - Wires EnemyData_AshCaster: animatorController + tint white (art shows true colors).
    ///
    /// Both menus are re-runnable: SliceGrid keeps sprite GUIDs by name, clips rebuild in place
    /// via CopySerialized, and the controller asset GUID never changes.
    /// </summary>
    public static class AshCasterAnimationBuilder
    {
        private const string SheetFolder = "Assets/_Project/Art/Enemies/AshCaster/Idle";
        private const string AnimFolder = "Assets/_Project/Animation/Enemies/AshCaster";
        private const string ControllerPath = AnimFolder + "/AshCaster_Locomotion.controller";
        private const string EnemyDataPath = "Assets/_Project/ScriptableObjects/Enemies/EnemyData_AshCaster.asset";
        private const string ProjectilePath = "Assets/_Project/Art/Enemies/AshCaster/Projectile/AshCaster_Projectile.png";

        // AshCaster-exclusive fireball (owner 2026-08-10, WizardMS.png keyed copy, Docs/17).
        // The art flies +X; the pivot sits on the fireball head's center (measured opaque
        // bounds) so the pooled projectile's collider and rotation both anchor on the head
        // while the debris trail sweeps behind. PPU 225 maps the ~300px head to ~1.33 import
        // units = ~0.4 world units under the Projectile prefab's 0.3 scale (a touch larger
        // than the 0.3-unit default blob, matching the heavier fireball read).
        private static readonly Vector2 ProjectilePivot = new Vector2(0.602073f, 0.505582f);
        private const float ProjectilePpu = 225f;

        // Delivery-stated ground line: the Blender world origin projected into the 512px cell.
        // Never replace with Bottom Center or per-frame alpha bounds (facing swaps would hop).
        private static readonly Vector2 IdlePivot = new Vector2(0.5f, 0.237308277f);

        // 157 source frames at 30 fps sampled to 32 frames without the duplicated end frame:
        // 32 * (30 / 156) = 6.153846 fps keeps the approved single-direction preview timing.
        private const float Idle8Fps = 6.153846f;

        /// <summary>
        /// Blend positions index-aligned with CharacterSheetSlicer.Walk8Suffixes
        /// (SE, S, SW, W, NW, N, NE, E). DIRECT mapping - each sheet was rendered facing its
        /// own compass direction, so E goes to (1,0) and W to (-1,0) with no mirror exception.
        /// </summary>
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

        [MenuItem("AshenVeil/Sprites/Slice AshCaster Idle 8-Dir (8 sheets, 8x4)")]
        public static void SliceAshCasterIdle8()
        {
            foreach (string suffix in CharacterSheetSlicer.Walk8Suffixes)
            {
                CharacterSheetSlicer.SliceGrid(
                    assetPath: $"{SheetFolder}/AshCaster_Idle8_{suffix}.png",
                    columns: 8,
                    rows: 4,
                    frameCount: 32,
                    cellWidth: 512,
                    cellHeight: 512,
                    pixelsPerUnit: 256,
                    pivot: IdlePivot,
                    namePrefix: $"AshCaster_Idle8_{suffix}_",
                    maxTextureSize: 4096, // full-res cells; the default 2048 would halve them
                    compression: TextureImporterCompression.CompressedHQ);
            }
        }

        [MenuItem("AshenVeil/Sprites/Build AshCaster Animator (Idle 8-Dir)")]
        public static void BuildAnimator()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("AshCasterAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            EnsureFolder(AnimFolder);

            string[] suffixes = CharacterSheetSlicer.Walk8Suffixes;
            var idle8 = new AnimationClip[suffixes.Length];
            for (int i = 0; i < suffixes.Length; i++)
            {
                idle8[i] = BuildClip($"{SheetFolder}/AshCaster_Idle8_{suffixes[i]}.png",
                    $"AshCaster_Idle8_{suffixes[i]}", Idle8Fps, loop: true);
                if (idle8[i] == null)
                {
                    Debug.LogError("AshCasterAnimationBuilder: missing 8-dir idle sheet. Run " +
                        "'AshenVeil > Sprites > Slice AshCaster Idle 8-Dir (8 sheets, 8x4)' first.");
                    return;
                }
            }

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            }

            // Clean rebuild with a stable asset GUID (same recipe as BerserkerAnimationBuilder).
            AnimatorControllerParameter[] oldParams = controller.parameters;
            for (int i = oldParams.Length - 1; i >= 0; i--)
            {
                controller.RemoveParameter(oldParams[i]);
            }
            AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
            foreach (ChildAnimatorState child in stateMachine.states)
            {
                stateMachine.RemoveState(child.state);
            }
            foreach (Object sub in AssetDatabase.LoadAllAssetsAtPath(ControllerPath))
            {
                if (sub is BlendTree staleTree)
                {
                    Object.DestroyImmediate(staleTree, true);
                }
            }

            // EnemyAnimator writes all four floats every frame - each must exist or Unity logs
            // a missing-parameter warning per SetFloat. The optional Attack trigger is left out
            // on purpose: EnemyAnimator caches its absence and never fires it.
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirX", AnimatorControllerParameterType.Float);
            controller.AddParameter("DirY", AnimatorControllerParameterType.Float);
            controller.AddParameter("LocomotionPlayback", AnimatorControllerParameterType.Float);

            // Default facing = south (toward the camera) before the first velocity write.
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

            // Single Idle state: Walk/Attack art does not exist yet (owner instruction: do not
            // clone or fake them). Moving AshCasters play Idle until the Walk drop lands.
            AnimatorState idleState = stateMachine.AddState("Idle");
            var idleTree = new BlendTree
            {
                name = "Idle8",
                blendType = BlendTreeType.SimpleDirectional2D,
                blendParameter = "DirX",
                blendParameterY = "DirY",
                hideFlags = HideFlags.HideInHierarchy,
            };
            AssetDatabase.AddObjectToAsset(idleTree, controller);
            for (int i = 0; i < idle8.Length; i++)
            {
                idleTree.AddChild(idle8[i], BlendPositions[i]);
            }
            idleState.motion = idleTree;
            stateMachine.defaultState = idleState;

            EditorUtility.SetDirty(controller);

            // Wire the variant: controller + white tint so the art shows true colors. All
            // gameplay values (health/defense/speed/damage/cooldowns/projectile/detection/scale)
            // stay untouched by contract.
            var data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            if (data == null)
            {
                Debug.LogError($"EnemyData_AshCaster not found at {EnemyDataPath}; controller built but not wired.");
                return;
            }
            var serialized = new SerializedObject(data);
            serialized.FindProperty("animatorController").objectReferenceValue = controller;
            serialized.FindProperty("tint").colorValue = Color.white;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("AshCasterAnimationBuilder: built 8 looping Idle clips at 6.153846 fps, the "
                + "SimpleDirectional2D Idle blend tree (direct mapping, default facing S) and "
                + $"wired EnemyData_AshCaster (controller + white tint).\n  Controller: {ControllerPath}\n"
                + "  NOTE: Walk art is pending - moving AshCasters play Idle for now (approved "
                + "temporary state).");
        }

        [MenuItem("AshenVeil/Sprites/Apply AshCaster Projectile Art")]
        public static void ApplyProjectileArt()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("AshCasterAnimationBuilder must run in Edit Mode, not Play Mode.");
                return;
            }

            var importer = AssetImporter.GetAtPath(ProjectilePath) as TextureImporter;
            if (importer == null)
            {
                Debug.LogError($"Projectile art not found or not imported yet: {ProjectilePath}. "
                    + "Copy the PNG there, let Unity import it, then re-run.");
                return;
            }

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.textureType = TextureImporterType.Sprite;
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spriteMeshType = SpriteMeshType.Tight;
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = ProjectilePivot;
            settings.spritePixelsPerUnit = ProjectilePpu;
            settings.mipmapEnabled = false;
            settings.wrapMode = TextureWrapMode.Clamp;
            settings.filterMode = FilterMode.Bilinear;
            settings.alphaIsTransparency = true;
            settings.npotScale = TextureImporterNPOTScale.None;
            importer.SetTextureSettings(settings);
            importer.maxTextureSize = 2048;
            // 1254px is not 4px-aligned, so block compression cannot apply; Uncompressed also
            // keeps the ember-glow gradients band-free.
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ProjectilePath);
            var data = AssetDatabase.LoadAssetAtPath<EnemyData>(EnemyDataPath);
            if (sprite == null || data == null)
            {
                Debug.LogError("AshCasterAnimationBuilder: projectile sprite or EnemyData_AshCaster missing; nothing wired.");
                return;
            }
            var serialized = new SerializedObject(data);
            serialized.FindProperty("projectileSprite").objectReferenceValue = sprite;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();

            Debug.Log("AshCaster projectile art applied: head-pivot fireball sprite (PPU 225, +X "
                + "flight axis) wired to EnemyData_AshCaster.projectileSprite. Only AshCaster "
                + "shots use it - every other shooter keeps the shared pool visual.");
        }

        /// <summary>Builds a looping sprite clip from a sliced sheet, rebuilt in place (stable
        /// GUID) when it already exists. Mirrors BerserkerAnimationBuilder.BuildClip.</summary>
        private static AnimationClip BuildClip(string sheetPath, string clipName, float fps, bool loop)
        {
            Object[] all = AssetDatabase.LoadAllAssetsAtPath(sheetPath);
            Sprite[] frames = all == null
                ? null
                : all.OfType<Sprite>().OrderBy(s => s.name, System.StringComparer.Ordinal).ToArray();
            if (frames == null || frames.Length == 0)
            {
                return null;
            }

            var clip = new AnimationClip { name = clipName, frameRate = fps };
            var binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");
            var keyframes = new ObjectReferenceKeyframe[frames.Length];
            for (int i = 0; i < frames.Length; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe { time = i / fps, value = frames[i] };
            }
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            string path = $"{AnimFolder}/{clipName}.anim";
            AnimationClip existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
            if (existing != null)
            {
                EditorUtility.CopySerialized(clip, existing);
                return existing;
            }
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        /// <summary>Creates the folder chain under Assets if any part is missing.</summary>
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
