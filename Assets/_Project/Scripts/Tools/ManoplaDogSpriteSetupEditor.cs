#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using MisifuAlRescate.Enemies;

namespace MisifuAlRescate.Tools
{
    /// <summary>
    /// Configura automáticamente los sprites reales del Pitbull con guantes de boxeo
    /// (4 Walk, 3 Attack, 2 Hurt, 4 Death), calibra el PPU a 76 (~2.05 u de altura corpulenta),
    /// genera los clips a 12 FPS y actualiza PFB_PerroManopla.prefab en el Nivel 3.
    /// </summary>
    [InitializeOnLoad]
    public static class ManoplaDogSpriteSetupEditor
    {
        private const string Dir = "Assets/_Project/Art/Sprites/Enemies";
        private const string AnimDir = "Assets/_Project/Animations/Enemies";
        private const string PrefabDog = "Assets/_Project/Prefabs/Enemies/PFB_PerroManopla.prefab";
        private const string AutoKey = "Misifu_PitbullRealSpritesApplied_v1";

        // Altura cuerpo ~156 px / 76 = 2.05 u (corpulento, más grande que Misifú de 1.84 u)
        private const float PitbullPpu = 76f;

        private static readonly string[] WalkPaths =
        {
            Dir + "/SPR_PerroManopla_Walk_01.png",
            Dir + "/SPR_PerroManopla_Walk_02.png",
            Dir + "/SPR_PerroManopla_Walk_03.png",
            Dir + "/SPR_PerroManopla_Walk_04.png"
        };

        private static readonly string[] AttackPaths =
        {
            Dir + "/SPR_PerroManopla_Attack_01_Windup.png",
            Dir + "/SPR_PerroManopla_Attack_02_Punch.png",
            Dir + "/SPR_PerroManopla_Attack_03_Impact.png"
        };

        private static readonly string[] HurtPaths =
        {
            Dir + "/SPR_PerroManopla_Hurt_01.png",
            Dir + "/SPR_PerroManopla_Hurt_02.png"
        };

        private static readonly string[] DeathPaths =
        {
            Dir + "/SPR_PerroManopla_Death_01.png",
            Dir + "/SPR_PerroManopla_Death_02.png",
            Dir + "/SPR_PerroManopla_Death_03.png",
            Dir + "/SPR_PerroManopla_Death_04.png"
        };

        static ManoplaDogSpriteSetupEditor()
        {
            EditorApplication.delayCall += AutoApplyOnce;
        }

        private static void AutoApplyOnce()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (SessionState.GetBool(AutoKey, false)) return;
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), WalkPaths[0]))) return;

            SessionState.SetBool(AutoKey, true);
            ApplyRealPitbullSprites();
        }

        [MenuItem("Tools/Misifu al Rescate/10. Configurar Sprites Reales del Pitbull (Nivel 3)")]
        public static void ApplyRealPitbullSprites()
        {
            ConfigureSprite(Dir + "/SPR_PerroManopla.png", PitbullPpu);
            foreach (string p in WalkPaths) ConfigureSprite(p, PitbullPpu);
            foreach (string p in AttackPaths) ConfigureSprite(p, PitbullPpu);
            foreach (string p in HurtPaths) ConfigureSprite(p, PitbullPpu);
            foreach (string p in DeathPaths) ConfigureSprite(p, PitbullPpu);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Sprite[] walks = LoadArray(WalkPaths);
            Sprite[] attacks = LoadArray(AttackPaths);
            Sprite[] hurts = LoadArray(HurtPaths);
            Sprite[] deaths = LoadArray(DeathPaths);

            if (walks.Length == 0)
            {
                Debug.LogError("[Pitbull Sprites] No se pudieron cargar los sprites del Pitbull.");
                return;
            }

            CreateClip($"{AnimDir}/ANM_PerroManopla_Walk.anim", walks, loop: true);
            if (attacks.Length > 0) CreateClip($"{AnimDir}/ANM_PerroManopla_Smash.anim", attacks, loop: false);
            if (deaths.Length > 0) CreateClip($"{AnimDir}/ANM_PerroManopla_Death.anim", deaths, loop: false);

            if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), PrefabDog)))
            {
                GameObject root = PrefabUtility.LoadPrefabContents(PrefabDog);
                try
                {
                    Transform visual = root.transform.Find("Visual");
                    if (visual != null)
                    {
                        // Pies alineados con la base del BoxCollider2D (2.05 alto -> base en -1.025)
                        visual.localPosition = new Vector3(0f, -1.02f, 0f);
                        visual.localScale = Vector3.one;

                        SpriteRenderer sr = visual.GetComponent<SpriteRenderer>();
                        if (sr != null)
                        {
                            sr.sprite = walks[0];
                            sr.sortingOrder = 8;
                        }
                    }

                    ManoplaDogEnemy dog = root.GetComponent<ManoplaDogEnemy>();
                    if (dog != null)
                    {
                        SerializedObject so = new SerializedObject(dog);
                        AssignArray(so.FindProperty("walkSprites"), walks);
                        AssignArray(so.FindProperty("attackSprites"), attacks);
                        AssignArray(so.FindProperty("hurtSprites"), hurts);
                        AssignArray(so.FindProperty("deathSprites"), deaths);
                        so.ApplyModifiedPropertiesWithoutUndo();
                    }

                    PrefabUtility.SaveAsPrefabAsset(root, PrefabDog);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Pitbull Sprites] ¡13 sprites reales del Pitbull (Walk/Attack/Hurt/Death) aplicados a PFB_PerroManopla en Nivel 3!");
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
