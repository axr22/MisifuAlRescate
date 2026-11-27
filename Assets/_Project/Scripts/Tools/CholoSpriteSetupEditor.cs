#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using MisifuAlRescate.Enemies;

namespace MisifuAlRescate.Tools
{
    /// <summary>
    /// Configura automáticamente los sprites reales del Cholo (Idle, Pickup, Windup, Throw) y la Piedra
    /// en Assets/_Project/Art/Sprites/Enemies/, genera los AnimationClips a 12 FPS y actualiza
    /// PFB_Cholo.prefab y PFB_Piedra.prefab para que todos los Cholos del Nivel 2 y Nivel 3 se vean así.
    /// </summary>
    [InitializeOnLoad]
    public static class CholoSpriteSetupEditor
    {
        private const string Dir = "Assets/_Project/Art/Sprites/Enemies";
        private const string AnimDir = "Assets/_Project/Animations/Enemies";
        private const string PrefabCholo = "Assets/_Project/Prefabs/Enemies/PFB_Cholo.prefab";
        private const string PrefabStone = "Assets/_Project/Prefabs/Enemies/PFB_Piedra.prefab";
        private const string AutoKey = "Misifu_CholoRealSpritesApplied_v2";

        // Altura cuerpo Idle/Walk = ~255 px -> 255 / 138 = 1.85 u (proporcional a Misifú de 1.84 u)
        private const float CholoPpu = 138f;
        private const float StonePpu = 110f;

        private const string PathIdle = Dir + "/SPR_Cholo_Idle.png";
        private const string PathPickup = Dir + "/SPR_Cholo_Attack_01_Pickup.png";
        private const string PathWindup = Dir + "/SPR_Cholo_Attack_02_Windup.png";
        private const string PathThrow = Dir + "/SPR_Cholo_Attack_03_Throw.png";
        private const string PathMain = Dir + "/SPR_Cholo.png";
        private const string PathStone = Dir + "/SPR_Piedra.png";

        private static readonly string[] WalkPaths =
        {
            Dir + "/SPR_Cholo_Walk_01.png",
            Dir + "/SPR_Cholo_Walk_02.png",
            Dir + "/SPR_Cholo_Walk_03.png",
            Dir + "/SPR_Cholo_Walk_04.png",
            Dir + "/SPR_Cholo_Walk_05.png"
        };

        private static readonly string[] DeathPaths =
        {
            Dir + "/SPR_Cholo_Death_01.png",
            Dir + "/SPR_Cholo_Death_02.png",
            Dir + "/SPR_Cholo_Death_03.png",
            Dir + "/SPR_Cholo_Death_04.png"
        };

        static CholoSpriteSetupEditor()
        {
            EditorApplication.delayCall += AutoApplyOnce;
        }

        private static void AutoApplyOnce()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (SessionState.GetBool(AutoKey, false)) return;
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), PathIdle))) return;

            SessionState.SetBool(AutoKey, true);
            ApplyRealCholoSprites();
        }

        [MenuItem("Tools/Misifu al Rescate/8. Configurar Sprites Reales del Cholo (Nivel 2 y 3)")]
        public static void ApplyRealCholoSprites()
        {
            ConfigureSingleSprite(PathIdle, CholoPpu, SpriteAlignment.BottomCenter);
            ConfigureSingleSprite(PathPickup, CholoPpu, SpriteAlignment.BottomCenter);
            ConfigureSingleSprite(PathWindup, CholoPpu, SpriteAlignment.BottomCenter);
            ConfigureSingleSprite(PathThrow, CholoPpu, SpriteAlignment.BottomCenter);
            ConfigureSingleSprite(PathMain, CholoPpu, SpriteAlignment.BottomCenter);
            ConfigureSingleSprite(PathStone, StonePpu, SpriteAlignment.Center);
            foreach (string wp in WalkPaths) ConfigureSingleSprite(wp, CholoPpu, SpriteAlignment.BottomCenter);
            foreach (string dp in DeathPaths) ConfigureSingleSprite(dp, CholoPpu, SpriteAlignment.BottomCenter);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Sprite sprIdle = AssetDatabase.LoadAssetAtPath<Sprite>(PathIdle);
            Sprite sprPickup = AssetDatabase.LoadAssetAtPath<Sprite>(PathPickup);
            Sprite sprWindup = AssetDatabase.LoadAssetAtPath<Sprite>(PathWindup);
            Sprite sprThrow = AssetDatabase.LoadAssetAtPath<Sprite>(PathThrow);
            Sprite sprStone = AssetDatabase.LoadAssetAtPath<Sprite>(PathStone);

            Sprite[] walkSprites = LoadSpriteArray(WalkPaths);
            Sprite[] deathSprites = LoadSpriteArray(DeathPaths);

            if (sprIdle == null)
            {
                Debug.LogError("[Cholo Sprites] No se pudo cargar SPR_Cholo_Idle.png.");
                return;
            }

            // Actualizar clips ANM_Cholo_* a 12 FPS
            CreateClip($"{AnimDir}/ANM_Cholo_Idle.anim", new[] { sprIdle }, loop: true);
            CreateClip($"{AnimDir}/ANM_Cholo_Throw.anim", new[] { sprPickup, sprWindup, sprThrow, sprIdle }, loop: false);
            if (walkSprites.Length > 0) CreateClip($"{AnimDir}/ANM_Cholo_Walk.anim", walkSprites, loop: true);
            if (deathSprites.Length > 0) CreateClip($"{AnimDir}/ANM_Cholo_Death.anim", deathSprites, loop: false);

            // Actualizar PFB_Piedra.prefab
            if (sprStone != null && File.Exists(Path.Combine(Directory.GetCurrentDirectory(), PrefabStone)))
            {
                GameObject stoneRoot = PrefabUtility.LoadPrefabContents(PrefabStone);
                try
                {
                    SpriteRenderer sr = stoneRoot.GetComponent<SpriteRenderer>();
                    if (sr != null) sr.sprite = sprStone;
                    PrefabUtility.SaveAsPrefabAsset(stoneRoot, PrefabStone);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(stoneRoot);
                }
            }

            // Actualizar PFB_Cholo.prefab (propaga automáticamente a TODOS los Cholos en Nivel 2 y Nivel 3!)
            if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), PrefabCholo)))
            {
                GameObject choloRoot = PrefabUtility.LoadPrefabContents(PrefabCholo);
                try
                {
                    Transform visual = choloRoot.transform.Find("Visual");
                    if (visual != null)
                    {
                        // Pies alineados con la base del BoxCollider2D (1.75 alto -> base en -0.875)
                        visual.localPosition = new Vector3(0f, -0.88f, 0f);
                        visual.localScale = Vector3.one;

                        SpriteRenderer sr = visual.GetComponent<SpriteRenderer>();
                        if (sr != null)
                        {
                            sr.sprite = sprIdle;
                            sr.sortingOrder = 8;
                        }
                    }

                    CholoStoneEnemy cholo = choloRoot.GetComponent<CholoStoneEnemy>();
                    if (cholo != null)
                    {
                        SerializedObject so = new SerializedObject(cholo);
                        so.FindProperty("idleSprite").objectReferenceValue = sprIdle;
                        so.FindProperty("pickupSprite").objectReferenceValue = sprPickup;
                        so.FindProperty("windupSprite").objectReferenceValue = sprWindup;
                        so.FindProperty("throwSprite").objectReferenceValue = sprThrow;
                        AssignSpriteArray(so.FindProperty("walkSprites"), walkSprites);
                        AssignSpriteArray(so.FindProperty("deathSprites"), deathSprites);
                        so.ApplyModifiedPropertiesWithoutUndo();
                    }

                    PrefabUtility.SaveAsPrefabAsset(choloRoot, PrefabCholo);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(choloRoot);
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Cholo Sprites] ¡Sprites reales del Cholo y Piedra configurados y aplicados a PFB_Cholo (Nivel 2 y Nivel 3)!");
        }

        private static Sprite[] LoadSpriteArray(string[] paths)
        {
            System.Collections.Generic.List<Sprite> list = new System.Collections.Generic.List<Sprite>();
            foreach (string p in paths)
            {
                Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(p);
                if (s != null) list.Add(s);
            }
            return list.ToArray();
        }

        private static void AssignSpriteArray(SerializedProperty prop, Sprite[] sprites)
        {
            if (prop == null) return;
            prop.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++)
                prop.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        }

        private static void ConfigureSingleSprite(string assetPath, float ppu, SpriteAlignment alignment)
        {
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp == null) return;

            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = ppu;
            imp.filterMode = FilterMode.Bilinear;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            imp.textureCompression = TextureImporterCompression.Uncompressed;

            TextureImporterSettings settings = new TextureImporterSettings();
            imp.ReadTextureSettings(settings);
            settings.spriteAlignment = (int)alignment;
            settings.spritePivot = alignment == SpriteAlignment.BottomCenter ? new Vector2(0.5f, 0f) : new Vector2(0.5f, 0.5f);
            imp.SetTextureSettings(settings);
            imp.SaveAndReimport();
        }

        private static void CreateClip(string assetPath, Sprite[] frames, bool loop)
        {
            AnimationClip clip = new AnimationClip { frameRate = 12f };
            EditorCurveBinding binding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = "",
                propertyName = "m_Sprite"
            };
            ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[frames.Length];
            for (int i = 0; i < frames.Length; i++)
                keys[i] = new ObjectReferenceKeyframe { time = i / 12f, value = frames[i] };

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
            AnimationClipSettings s = AnimationUtility.GetAnimationClipSettings(clip);
            s.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, s);

            if (AssetDatabase.LoadAssetAtPath<AnimationClip>(assetPath) != null)
                AssetDatabase.DeleteAsset(assetPath);
            AssetDatabase.CreateAsset(clip, assetPath);
        }
    }
}
#endif
