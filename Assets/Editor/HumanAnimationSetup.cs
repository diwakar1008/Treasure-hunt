using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class HumanAnimationSetup
{
    private const string HumanRoot = "Assets/Sunnyside_World_ASSET_PACK_V2.1/Sunnyside_World_Assets/Characters/Human";
    private const string OutputRoot = "Assets/Animations/Human";
    private const float PixelsPerUnit = 16f;
    private const float FrameRate = 12f;
    private const float SpritePivotY = 25f / 64f;
    private const string SessionKey = "SunnysideHumanAnimationSetupComplete_v4";

    private static readonly string[] Variants =
    {
        "base",
        "bowlhair",
        "curlyhair",
        "longhair",
        "mophair",
        "shorthair",
        "spikeyhair",
        "tools"
    };

    private sealed class ActionDefinition
    {
        public readonly string Folder;
        public readonly string FileName;
        public readonly int Frames;
        public readonly bool Loop;
        public readonly string ClipName;

        public ActionDefinition(string folder, string fileName, int frames, bool loop, string clipName)
        {
            Folder = folder;
            FileName = fileName;
            Frames = frames;
            Loop = loop;
            ClipName = clipName;
        }
    }

    private static readonly ActionDefinition[] Actions =
    {
        new ActionDefinition("IDLE", "idle", 9, true, "Idle"),
        new ActionDefinition("WALKING", "walk", 8, true, "Walk"),
        new ActionDefinition("RUN", "run", 8, true, "Run"),
        new ActionDefinition("ATTACK", "attack", 10, false, "Attack"),
        new ActionDefinition("AXE", "axe", 10, false, "Axe"),
        new ActionDefinition("DEATH", "death", 13, false, "Death"),
        new ActionDefinition("HURT", "hurt", 8, false, "Hurt"),
        new ActionDefinition("JUMP", "jump", 9, true, "Jump")
    };

    [InitializeOnLoadMethod]
    private static void AutoSetupOnLoad()
    {
        if (SessionState.GetBool(SessionKey, false))
        {
            return;
        }

        EditorApplication.delayCall += DelayedAutoSetup;
    }

    private static void DelayedAutoSetup()
    {
        try
        {
            Setup();
            SessionState.SetBool(SessionKey, true);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
        }
    }

    [MenuItem("Tools/Sunnyside/Setup Human Animations")]
    private static void SetupFromMenu()
    {
        SessionState.SetBool(SessionKey, false);
        Setup();
        SessionState.SetBool(SessionKey, true);
    }

    public static void Setup()
    {
        AssetDatabase.Refresh();
        EnsureFolder(OutputRoot);

        foreach (string variant in Variants)
        {
            foreach (ActionDefinition action in Actions)
            {
                string texturePath = $"{HumanRoot}/{action.Folder}/{variant}_{action.FileName}_strip{action.Frames}.png";
                if (AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath) == null)
                {
                    Debug.LogWarning($"Missing Human sprite strip: {texturePath}");
                    continue;
                }

                SliceSpriteSheet(texturePath, ToTitle(variant), action);
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        foreach (string variant in Variants)
        {
            string variantTitle = ToTitle(variant);
            string variantFolder = $"{OutputRoot}/{variantTitle}";
            EnsureFolder(variantFolder);

            var clips = new Dictionary<string, AnimationClip>();

            foreach (ActionDefinition action in Actions)
            {
                string texturePath = $"{HumanRoot}/{action.Folder}/{variant}_{action.FileName}_strip{action.Frames}.png";
                Sprite[] sprites = LoadSprites(texturePath, $"{variantTitle}_{action.ClipName}_", action.Frames);
                if (sprites.Length != action.Frames)
                {
                    continue;
                }

                string clipPath = $"{variantFolder}/{action.ClipName}.anim";
                clips[action.ClipName] = CreateClip(clipPath, sprites, action.Loop);
            }

            if (clips.Count != Actions.Length)
            {
                Debug.LogError($"Only {clips.Count}/{Actions.Length} Human animations were created for {variantTitle}; Animator Controller was not created.");
                continue;
            }

            CreateAnimatorController($"{variantFolder}/{variantTitle}_Animator.controller", clips);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        WireOpenScenePlayers();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Sunnyside Human animations and Animator Controllers are ready.");
    }

    private static void SliceSpriteSheet(string assetPath, string variantTitle, ActionDefinition action)
    {
        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError($"Could not get TextureImporter for {assetPath}");
            return;
        }

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = PixelsPerUnit;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.npotScale = TextureImporterNPOTScale.None;
        importer.SaveAndReimport();

        Vector2Int sourceSize = GetSourceTextureSize(assetPath);
        int sourceWidth = sourceSize.x;
        int sourceHeight = sourceSize.y;

        if (sourceWidth <= 0 || sourceHeight <= 0)
        {
            Texture2D fallbackTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            if (fallbackTexture == null)
            {
                Debug.LogError($"Could not load texture {assetPath}");
                return;
            }

            sourceWidth = fallbackTexture.width;
            sourceHeight = fallbackTexture.height;
        }

        if (sourceWidth % action.Frames != 0)
        {
            Debug.LogError($"{assetPath} width {sourceWidth} is not divisible by {action.Frames} frames.");
            return;
        }

        int frameWidth = sourceWidth / action.Frames;
        var spriteRects = new SpriteRect[action.Frames];

        for (int i = 0; i < action.Frames; i++)
        {
            spriteRects[i] = new SpriteRect
            {
                name = $"{variantTitle}_{action.ClipName}_{i:00}",
                spriteID = GUID.Generate(),
                rect = new Rect(i * frameWidth, 0, frameWidth, sourceHeight),
                pivot = new Vector2(0.5f, SpritePivotY),
                alignment = SpriteAlignment.Custom
            };
        }

        var factories = new SpriteDataProviderFactories();
        factories.Init();
        ISpriteEditorDataProvider provider = factories.GetSpriteEditorDataProviderFromObject(importer);
        if (provider == null)
        {
            Debug.LogError($"Could not get sprite data provider for {assetPath}");
            return;
        }

        provider.InitSpriteEditorDataProvider();
        provider.SetSpriteRects(spriteRects);

        ISpriteNameFileIdDataProvider nameFileIdProvider = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
        if (nameFileIdProvider != null)
        {
            var nameFileIdPairs = new SpriteNameFileIdPair[action.Frames];
            for (int i = 0; i < action.Frames; i++)
            {
                nameFileIdPairs[i] = new SpriteNameFileIdPair(spriteRects[i].name, spriteRects[i].spriteID);
            }

            nameFileIdProvider.SetNameFileIdPairs(nameFileIdPairs);
        }

        provider.Apply();
        importer.SaveAndReimport();
    }

    private static Vector2Int GetSourceTextureSize(string assetPath)
    {
        try
        {
            string projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
            if (string.IsNullOrEmpty(projectRoot))
            {
                return Vector2Int.zero;
            }

            string fullPath = Path.Combine(projectRoot, assetPath.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(fullPath))
            {
                return Vector2Int.zero;
            }

            byte[] header = new byte[24];
            using (FileStream stream = File.OpenRead(fullPath))
            {
                if (stream.Read(header, 0, header.Length) < header.Length)
                {
                    return Vector2Int.zero;
                }
            }

            if (header[0] != 0x89 || header[1] != 0x50 || header[2] != 0x4E || header[3] != 0x47)
            {
                return Vector2Int.zero;
            }

            int width = (header[16] << 24) | (header[17] << 16) | (header[18] << 8) | header[19];
            int height = (header[20] << 24) | (header[21] << 16) | (header[22] << 8) | header[23];
            return new Vector2Int(width, height);
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Could not read source texture size for {assetPath}: {exception.Message}");
            return Vector2Int.zero;
        }
    }

    private static Sprite[] LoadSprites(string texturePath, string prefix, int expectedCount)
    {
        Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(texturePath)
            .OfType<Sprite>()
            .Where(sprite => sprite.name.StartsWith(prefix, StringComparison.Ordinal))
            .OrderBy(SpriteFrameIndex)
            .ToArray();

        if (sprites.Length != expectedCount)
        {
            Debug.LogWarning($"{texturePath} has {sprites.Length} sprites, expected {expectedCount}.");
        }

        return sprites;
    }

    private static int SpriteFrameIndex(Sprite sprite)
    {
        int separator = sprite.name.LastIndexOf('_');
        return separator >= 0 && int.TryParse(sprite.name.Substring(separator + 1), out int index) ? index : int.MaxValue;
    }

    private static AnimationClip CreateClip(string clipPath, Sprite[] sprites, bool loop)
    {
        if (AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath) != null)
        {
            AssetDatabase.DeleteAsset(clipPath);
        }

        var clip = new AnimationClip
        {
            frameRate = FrameRate,
            wrapMode = loop ? WrapMode.Loop : WrapMode.Once
        };

        int keyCount = sprites.Length + 1;
        var keys = new ObjectReferenceKeyframe[keyCount];

        for (int i = 0; i < keyCount; i++)
        {
            int spriteIndex = loop ? i % sprites.Length : Mathf.Min(i, sprites.Length - 1);
            keys[i] = new ObjectReferenceKeyframe
            {
                time = i / FrameRate,
                value = sprites[spriteIndex]
            };
        }

        EditorCurveBinding spriteBinding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, spriteBinding, keys);

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        settings.stopTime = sprites.Length / FrameRate;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        AssetDatabase.CreateAsset(clip, clipPath);
        return clip;
    }

    private static void CreateAnimatorController(string controllerPath, Dictionary<string, AnimationClip> clips)
    {
        if (AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(controllerPath) != null)
        {
            AssetDatabase.DeleteAsset(controllerPath);
        }

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        EnsureParameter(controller, "Locomotion", AnimatorControllerParameterType.Float);
        EnsureParameter(controller, "Attack", AnimatorControllerParameterType.Trigger);
        EnsureParameter(controller, "Axe", AnimatorControllerParameterType.Trigger);
        EnsureParameter(controller, "Hurt", AnimatorControllerParameterType.Trigger);
        EnsureParameter(controller, "IsDead", AnimatorControllerParameterType.Bool);

        AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
        AnimatorState locomotion = stateMachine.AddState("Locomotion");
        BlendTree locomotionBlendTree = CreateLocomotionBlendTree(clips);
        locomotion.motion = locomotionBlendTree;
        AssetDatabase.AddObjectToAsset(locomotionBlendTree, controller);

        AnimatorState attack = CreateActionState(stateMachine, "Attack", clips["Attack"]);
        AnimatorState axe = CreateActionState(stateMachine, "Axe", clips["Axe"]);
        AnimatorState hurt = CreateActionState(stateMachine, "Hurt", clips["Hurt"]);
        AnimatorState death = stateMachine.AddState("Death");
        death.motion = clips["Death"];

        AddAnyStateTrigger(stateMachine, attack, "Attack");
        AddAnyStateTrigger(stateMachine, axe, "Axe");
        AddAnyStateTrigger(stateMachine, hurt, "Hurt");

        AnimatorStateTransition toDeath = stateMachine.AddAnyStateTransition(death);
        toDeath.hasExitTime = false;
        toDeath.hasFixedDuration = true;
        toDeath.duration = 0.05f;
        toDeath.canTransitionToSelf = false;
        toDeath.AddCondition(AnimatorConditionMode.If, 0f, "IsDead");

        AddActionExit(attack, locomotion);
        AddActionExit(axe, locomotion);
        AddActionExit(hurt, locomotion);

        AnimatorStateTransition revive = death.AddTransition(locomotion);
        revive.hasExitTime = false;
        revive.hasFixedDuration = true;
        revive.duration = 0.1f;
        revive.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsDead");

        stateMachine.defaultState = locomotion;
        EditorUtility.SetDirty(controller);
    }

    private static BlendTree CreateLocomotionBlendTree(Dictionary<string, AnimationClip> clips)
    {
        var blendTree = new BlendTree
        {
            name = "LocomotionBlend",
            blendParameter = "Locomotion",
            blendType = BlendTreeType.Simple1D,
            useAutomaticThresholds = false
        };

        blendTree.AddChild(clips["Idle"], 0f);
        blendTree.AddChild(clips["Walk"], 1f);
        blendTree.AddChild(clips["Run"], 2f);
        blendTree.AddChild(clips["Jump"], 3f);
        return blendTree;
    }

    private static AnimatorState CreateActionState(AnimatorStateMachine stateMachine, string name, AnimationClip clip)
    {
        AnimatorState state = stateMachine.AddState(name);
        state.motion = clip;
        return state;
    }

    private static void AddAnyStateTrigger(AnimatorStateMachine stateMachine, AnimatorState state, string triggerName)
    {
        AnimatorStateTransition transition = stateMachine.AddAnyStateTransition(state);
        transition.hasExitTime = false;
        transition.hasFixedDuration = true;
        transition.duration = 0.05f;
        transition.canTransitionToSelf = false;
        transition.AddCondition(AnimatorConditionMode.If, 0f, triggerName);
        transition.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsDead");
    }

    private static void AddActionExit(AnimatorState state, AnimatorState locomotion)
    {
        AnimatorStateTransition transition = state.AddTransition(locomotion);
        transition.hasExitTime = true;
        transition.exitTime = 1f;
        transition.hasFixedDuration = true;
        transition.duration = 0.1f;
    }

    private static void EnsureParameter(AnimatorController controller, string name, AnimatorControllerParameterType type)
    {
        if (controller.parameters.Any(parameter => parameter.name == name))
        {
            return;
        }

        controller.AddParameter(name, type);
    }

    private static void WireOpenScenePlayers()
    {
        var controllers = new RuntimeAnimatorController[Variants.Length];

        for (int i = 0; i < Variants.Length; i++)
        {
            string path = $"{OutputRoot}/{ToTitle(Variants[i])}/{ToTitle(Variants[i])}_Animator.controller";
            controllers[i] = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(path);
        }

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded)
            {
                continue;
            }

            bool modified = false;

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                foreach (PlayerController player in root.GetComponentsInChildren<PlayerController>(true))
                {
                    Animator animator = player.GetComponent<Animator>();
                    if (animator == null)
                    {
                        animator = player.gameObject.AddComponent<Animator>();
                    }

                    player.SetVariantControllers(controllers);
                    player.SetCharacterVariant(HumanCharacterVariant.Base);
                    player.transform.localScale = Vector3.one;
                    modified = true;
                }
            }

            if (modified)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
        }
    }

    private static void EnsureFolder(string path)
    {
        if (string.IsNullOrEmpty(path) || path == "Assets" || AssetDatabase.IsValidFolder(path))
        {
            return;
        }

        string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
        if (!string.IsNullOrEmpty(parent))
        {
            EnsureFolder(parent);
        }

        string projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
        string fullPath = string.IsNullOrEmpty(projectRoot)
            ? null
            : Path.Combine(projectRoot, path.Replace('/', Path.DirectorySeparatorChar));
        if (!string.IsNullOrEmpty(fullPath) && Directory.Exists(fullPath))
        {
            return;
        }

        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    private static string ToTitle(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        return char.ToUpperInvariant(value[0]) + value.Substring(1);
    }
}
