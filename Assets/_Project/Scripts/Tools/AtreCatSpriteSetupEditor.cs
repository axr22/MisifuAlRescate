#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using MisifuAlRescate.Enemies;

namespace MisifuAlRescate.Tools
{
    /// <summary>
    /// Configura automáticamente los sprites reales del Gato A.T.R. (5 Walk, 4 Attack, 4 Death)
    /// en Assets/_Project/Art/Sprites/Enemies/, calibra el PPU individual para tamaño 100% uniforme,
    /// genera los clips a 12 FPS y actualiza PFB_GatoATR.prefab en los 3 niveles.
    /// </summary>
    [InitializeOnLoad]
    public static class AtreCatSpriteSetupEditor
    {
        private const string Dir = "Assets/_Project/Art/Sprites/Enemies";
        private const string AnimDir = "Assets/_Project/Animations/Enemies";
        private const string PrefabAtr = "Assets/_Project/Prefabs/Enemies/PFB_GatoATR.prefab";
        private const string AutoKey = "Misifu_GatoAtrRealSpritesApplied_v1";

        // Calibrado para altura uniforme ~1.75 u (Walk ~206 px / 118 = 1.75 u; Attack ~245 px / 140 = 1.75 u)
        private const float WalkDeathPpu = 118f;
        private const float AttackPpu = 140f;

        private static readonly string[] WalkPaths =
        {
            Dir + "/SPR_GatoATR_Walk_01.png",
            Dir + "/SPR_GatoATR_Walk_02.png",
            Dir + "/SPR_GatoATR_Walk_03.png",
            Dir + "/SPR_GatoATR_Walk_04.png",
            Dir + "/SPR_GatoATR_Walk_05.png"
        };

        private static readonly string[] AttackPaths =
        {
            Dir + "/SPR_GatoATR_Attack_01_Windup.png",
            Dir + "/SPR_GatoATR_Attack_02_Slash.png",
            Dir + "/SPR_GatoATR_Attack_03_Lunge.png",
            Dir + "/SPR_GatoATR_Attack_04_Land.png"
        };

        private static readonly string[] DeathPaths =
        {
            Dir + "/SPR_GatoATR_Death_01.png",
            Dir + "/SPR_GatoATR_Death_02.png",
            Dir + "/SPR_GatoATR_Death_03.png",
            Dir + "/SPR_GatoATR_Death_04.png"
        };

        static AtreCatSpriteSetupEditor()
        {
            EditorApplication.delayCall += AutoApplyOnce;
        }

        private static void AutoApplyOnce()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (SessionState.GetBool(AutoKey, false)) return;
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), WalkPaths[0]))) return;

            SessionState.SetBool(AutoKey, true);
            ApplyRealAtrSprites();
        }

        [MenuItem("Tools/Misifu al Rescate/9. Configurar Sprites Reales del Gato ATR (3 Niveles)")]
        public static void ApplyRealAtrSprites()
        {
            ConfigureSprite(Dir + "/SPR_GatoATR.png", WalkDeathPpu);
            foreach (string p in WalkPaths) ConfigureSprite(p, WalkDeathPpu);
            foreach (string p in DeathPaths) ConfigureSprite(p, WalkDeathPpu);
            foreach (string p in AttackPaths) ConfigureSprite(p, AttackPpu);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Sprite[] walks = LoadArray(WalkPaths);
            Sprite[] attacks = LoadArray(AttackPaths);
            Sprite[] deaths = LoadArray(DeathPaths);

            if (walks.Length == 0)
            {
                Debug.LogError("[Gato ATR Sprites] No se pudieron cargar los sprites de caminata.");
                return;
            }

            CreateClip($"{AnimDir}/ANM_GatoATR_Walk.anim", walks, loop: true);
            if (attacks.Length > 0) CreateClip($"{AnimDir}/ANM_GatoATR_Attack.anim", attacks, loop: false);
            if (deaths.Length > 0) CreateClip($"{AnimDir}/ANM_GatoATR_Death.anim", deaths, loop: false);

            // Actualiza PFB_GatoATR.prefab (propaga automáticamente a los 3 niveles!)
            if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), PrefabAtr)))
            {
                GameObject root = PrefabUtility.LoadPrefabContents(PrefabAtr);
                try
                {
                    Transform visual = root.transform.Find("Visual");
                    if (visual != null)
                    {
                        // Pies alineados con la base del BoxCollider2D (1.65 alto -> base en -0.825)
                        visual.localPosition = new Vector3(0f, -0.83f, 0f);
                        visual.localScale = Vector3.one;

                        SpriteRenderer sr = visual.GetComponent<SpriteRenderer>();
                        if (sr != null)
                        {
                            sr.sprite = walks[0];
                            sr.sortingOrder = 8;
                        }
                    }

                    AtreCatEnemy atr = root.GetComponent<AtreCatEnemy>();
                    if (atr != null)
                    {
                        SerializedObject so = new SerializedObject(atr);
                        AssignArray(so.FindProperty("walkSprites"), walks);
                        AssignArray(so.FindProperty("attackSprites"), attacks);
                        AssignArray(so.FindProperty("deathSprites"), deaths);
                        so.ApplyModifiedPropertiesWithoutUndo();
                    }

                    PrefabUtility.SaveAsPrefabAsset(root, PrefabAtr);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Gato ATR Sprites] ¡13 sprites reales del Gato ATR (Walk/Attack/Death) aplicados a PFB_GatoATR en los 3 niveles!");
        }

        private static void ConfigureSprite(string assetPath, float ppu)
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
            settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
            settings.spritePivot = new Vector2(0.5f, 0f);
            imp.SetTextureSettings(settings);
            imp.SaveAndReimport();
        }

        private static Sprite[] LoadArray(string[] paths)
        {
            List<Sprite> list = new List<Sprite>();
            foreach (string p in paths)
            {
                Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(p);
                if (s != null) list.Add(s);
            }
            return list.ToArray();
        }

        private static void AssignArray(SerializedProperty prop, Sprite[] sprites)
        {
            if (prop == null) return;
            prop.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++)
                prop.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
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
