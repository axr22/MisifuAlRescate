#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using MisifuAlRescate.Enemies;

namespace MisifuAlRescate.Tools
{
    /// <summary>
    /// Configura automáticamente los 20 sprites reales del Jefe Final Gato Tuerca
    /// (6 Walk, 4 Slash, 3 Throw, 6 Death y el Sable Rojo Giratorio), calibra PPU individual
    /// (Action=72, Death=110 => ~2.05 u uniforme), genera los clips a 12 FPS y actualiza PFB_GatoTuercaBoss.
    /// </summary>
    [InitializeOnLoad]
    public static class GatoTuercaSpriteSetupEditor
    {
        private const string Dir = "Assets/_Project/Art/Sprites/Enemies";
        private const string AnimDir = "Assets/_Project/Animations/Enemies";
        private const string PrefabBoss = "Assets/_Project/Prefabs/Enemies/PFB_GatoTuercaBoss.prefab";
        private const string AutoKey = "Misifu_GatoTuercaRealSpritesApplied_v1";

        // Calibrado para tamaño uniforme de jefe ~2.05 u en TODAS las animaciones
        private const float ActionPpu = 72f;
        private const float DeathPpu = 110f;
        private const float SpinSaberPpu = 90f;

        private const string SpinSaberPath = Dir + "/SPR_SableRojo_Spin.png";

        private static readonly string[] WalkPaths =
        {
            Dir + "/SPR_GatoTuerca_Walk_01.png",
            Dir + "/SPR_GatoTuerca_Walk_02.png",
            Dir + "/SPR_GatoTuerca_Walk_03.png",
            Dir + "/SPR_GatoTuerca_Walk_04.png",
            Dir + "/SPR_GatoTuerca_Walk_05.png",
            Dir + "/SPR_GatoTuerca_Walk_06.png"
        };

        private static readonly string[] SlashPaths =
        {
            Dir + "/SPR_GatoTuerca_Slash_01.png",
            Dir + "/SPR_GatoTuerca_Slash_02.png",
            Dir + "/SPR_GatoTuerca_Slash_03.png",
            Dir + "/SPR_GatoTuerca_Slash_04.png"
        };

        private static readonly string[] ThrowPaths =
        {
            Dir + "/SPR_GatoTuerca_Throw_01.png",
            Dir + "/SPR_GatoTuerca_Throw_02.png",
            Dir + "/SPR_GatoTuerca_Throw_03.png"
        };

        private static readonly string[] DeathPaths =
        {
            Dir + "/SPR_GatoTuerca_Death_01.png",
            Dir + "/SPR_GatoTuerca_Death_02.png",
            Dir + "/SPR_GatoTuerca_Death_03.png",
            Dir + "/SPR_GatoTuerca_Death_04.png",
            Dir + "/SPR_GatoTuerca_Death_05.png",
            Dir + "/SPR_GatoTuerca_Death_06.png"
        };

        static GatoTuercaSpriteSetupEditor()
        {
            EditorApplication.delayCall += AutoApplyOnce;
        }

        private static void AutoApplyOnce()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (SessionState.GetBool(AutoKey, false)) return;
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), WalkPaths[0]))) return;

            SessionState.SetBool(AutoKey, true);
            ApplyRealGatoTuercaSprites();
        }

        [MenuItem("Tools/Misifu al Rescate/11. Configurar Sprites Reales del Jefe Gato Tuerca (Nivel 3)")]
        public static void ApplyRealGatoTuercaSprites()
        {
            ConfigureSprite(Dir + "/SPR_GatoTuerca_Barca.png", ActionPpu, SpriteAlignment.BottomCenter);
            foreach (string p in WalkPaths) ConfigureSprite(p, ActionPpu, SpriteAlignment.BottomCenter);
            foreach (string p in SlashPaths) ConfigureSprite(p, ActionPpu, SpriteAlignment.BottomCenter);
            foreach (string p in ThrowPaths) ConfigureSprite(p, ActionPpu, SpriteAlignment.BottomCenter);
            foreach (string p in DeathPaths) ConfigureSprite(p, DeathPpu, SpriteAlignment.BottomCenter);
            ConfigureSprite(SpinSaberPath, SpinSaberPpu, SpriteAlignment.Center);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Sprite[] walks = LoadArray(WalkPaths);
            Sprite[] slashes = LoadArray(SlashPaths);
            Sprite[] throws = LoadArray(ThrowPaths);
            Sprite[] deaths = LoadArray(DeathPaths);
            Sprite spinSaber = AssetDatabase.LoadAssetAtPath<Sprite>(SpinSaberPath);

            if (walks.Length == 0)
            {
                Debug.LogError("[Gato Tuerca Sprites] No se pudieron cargar los sprites del jefe.");
                return;
            }

            CreateClip($"{AnimDir}/ANM_GatoTuerca_Idle.anim", new[] { slashes.Length >= 4 ? slashes[3] : walks[0] }, loop: true);
            CreateClip($"{AnimDir}/ANM_GatoTuerca_Walk.anim", walks, loop: true);
            if (slashes.Length > 0) CreateClip($"{AnimDir}/ANM_GatoTuerca_Slash.anim", slashes, loop: false);
            if (throws.Length > 0) CreateClip($"{AnimDir}/ANM_GatoTuerca_Throw.anim", throws, loop: false);
            if (deaths.Length > 0) CreateClip($"{AnimDir}/ANM_GatoTuerca_Death.anim", deaths, loop: false);

            if (File.Exists(Path.Combine(Directory.GetCurrentDirectory(), PrefabBoss)))
            {
                GameObject root = PrefabUtility.LoadPrefabContents(PrefabBoss);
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
                            sr.sprite = slashes.Length >= 4 ? slashes[3] : walks[0];
                            sr.sortingOrder = 9;
                        }

                        // Oculta el sable placeholder (el arte real ya lleva el sable rojo dibujado)
                        Transform oldSaber = visual.Find("RedSaberPivot/RedSaber");
                        if (oldSaber != null)
                        {
                            SpriteRenderer oldSr = oldSaber.GetComponent<SpriteRenderer>();
                            if (oldSr != null) oldSr.enabled = false;
                        }
                    }

                    GatoTuercaBoss boss = root.GetComponent<GatoTuercaBoss>();
                    if (boss != null)
                    {
                        SerializedObject so = new SerializedObject(boss);
                        AssignArray(so.FindProperty("walkSprites"), walks);
                        AssignArray(so.FindProperty("slashSprites"), slashes);
                        AssignArray(so.FindProperty("throwSprites"), throws);
                        AssignArray(so.FindProperty("deathSprites"), deaths);
                        so.FindProperty("spinningSaberSprite").objectReferenceValue = spinSaber;
                        so.ApplyModifiedPropertiesWithoutUndo();
                    }

                    PrefabUtility.SaveAsPrefabAsset(root, PrefabBoss);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Gato Tuerca Sprites] ¡20 sprites reales del Jefe Final Gato Tuerca y su sable giratorio aplicados en Nivel 3!");
        }

        private static void ConfigureSprite(string assetPath, float ppu, SpriteAlignment alignment)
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
