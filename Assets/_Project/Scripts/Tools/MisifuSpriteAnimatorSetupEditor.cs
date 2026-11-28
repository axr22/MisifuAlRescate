#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using MisifuAlRescate.Player;

namespace MisifuAlRescate.Tools
{
    /// <summary>
    /// Configura automáticamente TODOS los sprites reales de Misifú en Assets/_Project/Art/Sprites/Player/:
    /// - Hojas Idle, Run, Combo1, Combo2 (auto-slice con ISpriteEditorDataProvider)
    /// - Frames individuales transparentes: Primer Salto (6), Doble Salto 360 (6), Disparando Ray Gun (3)
    ///   + Bala de anillos verdes, Recibiendo Daño (4) y Muriendo (6)
    /// Con PPU calibrado individualmente para tamaño 100% uniforme (1.84 u) y pivote Bottom-Center.
    /// </summary>
    [InitializeOnLoad]
    public static class MisifuSpriteAnimatorSetupEditor
    {
        private const string SpritesDir = "Assets/_Project/Art/Sprites/Player";
        private const string AnimDir = "Assets/_Project/Animations/Player";
        private const string PrefabPath = "Assets/_Project/Prefabs/Player/PFB_Misifu.prefab";
        private const string BulletPrefabPath = "Assets/_Project/Prefabs/Player/PFB_RayGunBullet.prefab";
        private const string ControllerPath = "Assets/_Project/Animations/Player/ANC_Misifu.controller";
        private const string AutoKey = "Misifu_AutoAppliedRealSprites_v6";
        private const float TargetFps = 12f;

        // PPU individual calibrado al píxel para altura uniforme exacta de 1.84 u en TODAS las acciones
        private const float PpuIdle = 200f;
        private const float PpuRun = 147f;
        private const float PpuCombo1 = 221f;
        private const float PpuCombo2 = 253f;
        private const float PpuComboNew = 80f;
        private const float PpuJump = 168f;
        private const float PpuShoot = 190f;
        private const float PpuHurt = 190f;
        private const float PpuDeath = 130f;
        private const float PpuShield = 74f;
        private const float PpuBullet = 260f;

        private const string SheetIdle = SpritesDir + "/SPR_Misifu_Sheet_Idle.png";
        private const string SheetRun = SpritesDir + "/SPR_Misifu_Sheet_Run.png";
        private const string SheetCombo1 = SpritesDir + "/SPR_Misifu_Sheet_Combo1.png";
        private const string SheetCombo2 = SpritesDir + "/SPR_Misifu_Sheet_Combo2.png";
        private const string PathBullet = SpritesDir + "/SPR_RayGunBullet.png";

        private static readonly string[] JumpPaths = {
            SpritesDir + "/SPR_Misifu_Jump_01.png", SpritesDir + "/SPR_Misifu_Jump_02.png",
            SpritesDir + "/SPR_Misifu_Jump_03.png", SpritesDir + "/SPR_Misifu_Jump_04.png",
            SpritesDir + "/SPR_Misifu_Jump_05.png", SpritesDir + "/SPR_Misifu_Jump_06.png"
        };

        private static readonly string[] DoubleJumpPaths = {
            SpritesDir + "/SPR_Misifu_DoubleJump_01.png", SpritesDir + "/SPR_Misifu_DoubleJump_02.png",
            SpritesDir + "/SPR_Misifu_DoubleJump_03.png", SpritesDir + "/SPR_Misifu_DoubleJump_04.png",
            SpritesDir + "/SPR_Misifu_DoubleJump_05.png", SpritesDir + "/SPR_Misifu_DoubleJump_06.png"
        };

        private static readonly string[] ShootPaths = {
            SpritesDir + "/SPR_Misifu_Shoot_01.png",
            SpritesDir + "/SPR_Misifu_Shoot_02.png",
            SpritesDir + "/SPR_Misifu_Shoot_03.png"
        };

        private static readonly string[] HurtPaths = {
            SpritesDir + "/SPR_Misifu_Hurt_01.png", SpritesDir + "/SPR_Misifu_Hurt_02.png",
            SpritesDir + "/SPR_Misifu_Hurt_03.png", SpritesDir + "/SPR_Misifu_Hurt_04.png"
        };

        private static readonly string[] DeathPaths = {
            SpritesDir + "/SPR_Misifu_Death_01.png", SpritesDir + "/SPR_Misifu_Death_02.png",
            SpritesDir + "/SPR_Misifu_Death_03.png", SpritesDir + "/SPR_Misifu_Death_04.png",
            SpritesDir + "/SPR_Misifu_Death_05.png", SpritesDir + "/SPR_Misifu_Death_06.png"
        };

        private static readonly string[] ShieldBluePaths = {
            SpritesDir + "/SPR_Misifu_ShieldBlue_01.png", SpritesDir + "/SPR_Misifu_ShieldBlue_02.png",
            SpritesDir + "/SPR_Misifu_ShieldBlue_03.png", SpritesDir + "/SPR_Misifu_ShieldBlue_04.png"
        };

        private static readonly string[] ShieldHit1Paths = {
            SpritesDir + "/SPR_Misifu_ShieldHit1_01.png", SpritesDir + "/SPR_Misifu_ShieldHit1_02.png",
            SpritesDir + "/SPR_Misifu_ShieldHit1_03.png", SpritesDir + "/SPR_Misifu_ShieldHit1_04.png"
        };

        private static readonly string[] ShieldBreakPaths = {
            SpritesDir + "/SPR_Misifu_ShieldBreak_01.png", SpritesDir + "/SPR_Misifu_ShieldBreak_02.png",
            SpritesDir + "/SPR_Misifu_ShieldBreak_03.png", SpritesDir + "/SPR_Misifu_ShieldBreak_04.png"
        };

        private static readonly string[] Combo1NewPaths = {
            SpritesDir + "/SPR_Misifu_Combo1_01.png", SpritesDir + "/SPR_Misifu_Combo1_02.png",
            SpritesDir + "/SPR_Misifu_Combo1_03.png", SpritesDir + "/SPR_Misifu_Combo1_04.png"
        };

        private static readonly string[] Combo2NewPaths = {
            SpritesDir + "/SPR_Misifu_Combo2_01.png", SpritesDir + "/SPR_Misifu_Combo2_02.png",
            SpritesDir + "/SPR_Misifu_Combo2_03.png", SpritesDir + "/SPR_Misifu_Combo2_04.png"
        };

        private static readonly string[] Combo3NewPaths = {
            SpritesDir + "/SPR_Misifu_Combo3_01.png", SpritesDir + "/SPR_Misifu_Combo3_02.png",
            SpritesDir + "/SPR_Misifu_Combo3_03.png", SpritesDir + "/SPR_Misifu_Combo3_04.png"
        };

        static MisifuSpriteAnimatorSetupEditor()
        {
            EditorApplication.delayCall += AutoApplyIfPending;
            EditorApplication.playModeStateChanged += state => {
                if (state == PlayModeStateChange.EnteredEditMode) AutoApplyIfPending();
            };
        }

        private static void AutoApplyIfPending()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (SessionState.GetBool(AutoKey, false)) return;
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), SheetIdle))) return;

            bool needsUpdate = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) == null
                            || AssetDatabase.LoadAssetAtPath<AnimationClip>($"{AnimDir}/ANM_Misifu_DoubleJump.anim") == null
                            || File.Exists(Path.Combine(Directory.GetCurrentDirectory(), JumpPaths[0]));

            if (needsUpdate)
            {
                SessionState.SetBool(AutoKey, true);
                SetupRealSpritesAndAnimator();
            }
        }

        [MenuItem("Tools/Misifu al Rescate/7. Configurar Sprites Reales y Animator de Misifu (12 FPS)")]
        public static void SetupRealSpritesAndAnimator()
        {
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), SheetIdle)))
            {
                Debug.LogError($"[Misifu Sprites] No se encontró {SheetIdle}.");
                return;
            }

            // 1. Slice automático de las 4 hojas base + importación calibrada de Jump, DoubleJump 360, Shoot, Hurt, Death y RayGunBullet
            SliceSpriteSheet(SheetIdle, "SPR_Misifu_Idle", 4, PpuIdle);
            SliceSpriteSheet(SheetRun, "SPR_Misifu_Run", 6, PpuRun);
            SliceSpriteSheet(SheetCombo1, "SPR_Misifu_Combo1", 3, PpuCombo1);
            SliceSpriteSheet(SheetCombo2, "SPR_Misifu_Combo2", 3, PpuCombo2);

            foreach (string p in JumpPaths) ConfigureSingleSprite(p, PpuJump, SpriteAlignment.BottomCenter);
            foreach (string p in DoubleJumpPaths) ConfigureSingleSprite(p, PpuJump, SpriteAlignment.BottomCenter);
            foreach (string p in ShootPaths) ConfigureSingleSprite(p, PpuShoot, SpriteAlignment.BottomCenter);
            foreach (string p in HurtPaths) ConfigureSingleSprite(p, PpuHurt, SpriteAlignment.BottomCenter);
            foreach (string p in DeathPaths) ConfigureSingleSprite(p, PpuDeath, SpriteAlignment.BottomCenter);
            foreach (string p in ShieldBluePaths) ConfigureSingleSprite(p, PpuShield, SpriteAlignment.BottomCenter);
            foreach (string p in ShieldHit1Paths) ConfigureSingleSprite(p, PpuShield, SpriteAlignment.BottomCenter);
            foreach (string p in ShieldBreakPaths) ConfigureSingleSprite(p, PpuShield, SpriteAlignment.BottomCenter);
            foreach (string p in Combo1NewPaths) ConfigureSingleSprite(p, PpuComboNew, SpriteAlignment.BottomCenter);
            foreach (string p in Combo2NewPaths) ConfigureSingleSprite(p, PpuComboNew, SpriteAlignment.BottomCenter);
            foreach (string p in Combo3NewPaths) ConfigureSingleSprite(p, PpuComboNew, SpriteAlignment.BottomCenter);
            ConfigureSingleSprite(PathBullet, PpuBullet, SpriteAlignment.Center);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Sprite[] idleFrames = LoadOrderedSprites(SheetIdle);
            Sprite[] runFrames = LoadOrderedSprites(SheetRun);
            Sprite[] combo1Fallback = LoadOrderedSprites(SheetCombo1);
            Sprite[] combo2Fallback = LoadOrderedSprites(SheetCombo2);
            Sprite[] combo1Frames = LoadIndividualArray(Combo1NewPaths, combo1Fallback);
            Sprite[] combo2Frames = LoadIndividualArray(Combo2NewPaths, combo2Fallback);
            Sprite[] combo3Frames = LoadIndividualArray(Combo3NewPaths, combo2Frames);
            Sprite[] jumpFrames = LoadIndividualArray(JumpPaths, runFrames);
            Sprite[] doubleJumpFrames = LoadIndividualArray(DoubleJumpPaths, jumpFrames);
            Sprite[] shootFrames = LoadIndividualArray(ShootPaths, idleFrames);
            Sprite[] hurtFrames = LoadIndividualArray(HurtPaths, idleFrames);
            Sprite[] deathFrames = LoadIndividualArray(DeathPaths, idleFrames);
            Sprite[] shieldBlueFrames = LoadIndividualArray(ShieldBluePaths, idleFrames);
            Sprite[] shieldHit1Frames = LoadIndividualArray(ShieldHit1Paths, idleFrames);
            Sprite[] shieldBreakFrames = LoadIndividualArray(ShieldBreakPaths, idleFrames);

            if (idleFrames.Length == 0 || runFrames.Length == 0)
            {
                Debug.LogError("[Misifu Sprites] No se pudieron cargar los frames recortados.");
                return;
            }

            // 2. Generar todos los AnimationClips (Loop SOLO en Idle y Run)
            AnimationClip clipIdle = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Idle.anim", idleFrames, true, TargetFps);
            AnimationClip clipRun = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Run.anim", runFrames, true, TargetFps);
            AnimationClip clipJump = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Jump.anim", jumpFrames, false, TargetFps);
            AnimationClip clipDoubleJump = CreateSpriteClip($"{AnimDir}/ANM_Misifu_DoubleJump.anim", doubleJumpFrames, false, 15f);
            AnimationClip clipShoot = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Shoot.anim", shootFrames, false, 14f);
            AnimationClip clipCombo1 = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Combo1.anim", combo1Frames, false, 18f);
            AnimationClip clipCombo2 = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Combo2.anim", combo2Frames, false, 18f);
            AnimationClip clipCombo3 = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Combo3.anim", combo3Frames, false, 16f);

            List<Sprite> heavyList = new List<Sprite>();
            if (combo3Frames.Length >= 4)
            {
                heavyList.Add(combo3Frames[0]);
                heavyList.Add(combo3Frames[1]);
                heavyList.Add(combo3Frames[2]);
                heavyList.Add(combo3Frames[2]);
                heavyList.Add(combo3Frames[3]);
            }
            else if (combo1Frames.Length > 0) heavyList.AddRange(combo1Frames);
            AnimationClip clipHeavy = CreateSpriteClip($"{AnimDir}/ANM_Misifu_HeavyAttack.anim", heavyList.ToArray(), false, 15f);

            Sprite[] dashFrames = runFrames.Length >= 5 ? new[] { runFrames[1], runFrames[4], runFrames[5] } : runFrames;
            AnimationClip clipDash = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Dash.anim", dashFrames, false, TargetFps);
            AnimationClip clipHurt = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Hurt.anim", hurtFrames, false, TargetFps);
            AnimationClip clipDeath = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Death.anim", deathFrames, false, TargetFps);
            AnimationClip clipShieldBlue = CreateSpriteClip($"{AnimDir}/ANM_Misifu_ShieldBlue.anim", shieldBlueFrames, false, 15f);
            AnimationClip clipShieldHit1 = CreateSpriteClip($"{AnimDir}/ANM_Misifu_ShieldHit1.anim", shieldHit1Frames, false, 14f);
            Sprite[] redHoldArr = shieldHit1Frames.Length > 0 ? new[] { shieldHit1Frames[shieldHit1Frames.Length - 1] } : idleFrames;
            AnimationClip clipShieldRedHold = CreateSpriteClip($"{AnimDir}/ANM_Misifu_ShieldRedHold.anim", redHoldArr, true, TargetFps);
            AnimationClip clipShieldBreak = CreateSpriteClip($"{AnimDir}/ANM_Misifu_ShieldBreak.anim", shieldBreakFrames, false, 14f);

            // 3. Construir AnimatorController completo (incluyendo DoubleJump 360, Shoot Ray Gun y Escudo Azul/Rojo/Quiebre)
            AnimatorController controller = BuildAnimatorController(
                clipIdle, clipRun, clipJump, clipDoubleJump, clipShoot,
                clipCombo1, clipCombo2, clipCombo3, clipHeavy, clipDash, clipHurt, clipDeath,
                clipShieldBlue, clipShieldHit1, clipShieldRedHold, clipShieldBreak);

            // 4. Conectar a PFB_Misifu, PFB_RayGunBullet y a TODAS las escenas de los 3 niveles (y quitar PFB_CamisaMadrid de Cap. 1)
            UpdatePlayerPrefab(controller, idleFrames[0]);
            UpdateBulletPrefab(AssetDatabase.LoadAssetAtPath<Sprite>(PathBullet));
            SyncAllLevelScenes(controller, idleFrames[0]);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Misifu Sprites] ¡Sprites reales sincronizados en los 3 niveles, camisa placeholder eliminada de Cap. 1 y Animator listo!");
        }

        #region Slicing & Single Sprite Helpers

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

        private static Sprite[] LoadIndividualArray(string[] paths, Sprite[] fallback)
        {
            List<Sprite> list = new List<Sprite>();
            foreach (string p in paths)
            {
                Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(p);
                if (s != null) list.Add(s);
            }
            return list.Count > 0 ? list.ToArray() : fallback;
        }

        private static void SliceSpriteSheet(string assetPath, string baseName, int columns, float pixelsPerUnit)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;

            bool prevReadable = importer.isReadable;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.filterMode = FilterMode.Bilinear;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.maxTextureSize = 2048;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.isReadable = true;
            importer.SaveAndReimport();

            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            if (tex == null) return;

            int w = tex.width;
            int h = tex.height;
            Color32[] pixels = tex.GetPixels32();
            int cellW = w / columns;

            List<SpriteRect> rects = new List<SpriteRect>();
            List<SpriteNameFileIdPair> pairs = new List<SpriteNameFileIdPair>();

            for (int i = 0; i < columns; i++)
            {
                int xStart = i * cellW;
                int xEnd = (i == columns - 1) ? w : (i + 1) * cellW;
                int minX = xEnd, maxX = xStart, minY = h, maxY = 0;
                bool foundPixel = false;

                for (int y = 0; y < h; y++)
                {
                    int rowOffset = y * w;
                    for (int x = xStart; x < xEnd; x++)
                    {
                        if (pixels[rowOffset + x].a > 15)
                        {
                            foundPixel = true;
                            if (x < minX) minX = x; if (x > maxX) maxX = x;
                            if (y < minY) minY = y; if (y > maxY) maxY = y;
                        }
                    }
                }

                Rect frameRect;
                if (foundPixel)
                {
                    int pad = 2;
                    minX = Mathf.Max(xStart, minX - pad); maxX = Mathf.Min(xEnd - 1, maxX + pad);
                    minY = Mathf.Max(0, minY - pad); maxY = Mathf.Min(h - 1, maxY + pad);
                    frameRect = new Rect(minX, minY, (maxX - minX) + 1, (maxY - minY) + 1);
                }
                else frameRect = new Rect(xStart, 0, xEnd - xStart, h);

                GUID guid = GUID.Generate();
                string spriteName = $"{baseName}_{i}";
                rects.Add(new SpriteRect
                {
                    name = spriteName,
                    spriteID = guid,
                    rect = frameRect,
                    alignment = SpriteAlignment.BottomCenter,
                    pivot = new Vector2(0.5f, 0f)
                });
                pairs.Add(new SpriteNameFileIdPair(spriteName, guid));
            }

            SpriteDataProviderFactories factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
            dataProvider.InitSpriteEditorDataProvider();
            dataProvider.SetSpriteRects(rects.ToArray());

            ISpriteNameFileIdDataProvider nameFileIdProvider = dataProvider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            nameFileIdProvider?.SetNameFileIdPairs(pairs);

            dataProvider.Apply();
            importer.isReadable = prevReadable;
            importer.SaveAndReimport();
        }

        private static Sprite[] LoadOrderedSprites(string assetPath)
        {
            return AssetDatabase.LoadAllAssetsAtPath(assetPath)
                .OfType<Sprite>()
                .OrderBy(s => ExtractTrailingIndex(s.name))
                .ToArray();
        }

        private static int ExtractTrailingIndex(string name)
        {
            int idx = name.LastIndexOf('_');
            if (idx >= 0 && int.TryParse(name.Substring(idx + 1), out int n))
                return n;
            return 0;
        }

        #endregion

        #region AnimationClips & AnimatorController

        private static AnimationClip CreateSpriteClip(string assetPath, Sprite[] frames, bool loop, float fps)
        {
            AnimationClip clip = new AnimationClip { frameRate = fps };

            EditorCurveBinding binding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = "",
                propertyName = "m_Sprite"
            };

            ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[frames.Length];
            for (int i = 0; i < frames.Length; i++)
                keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = frames[i] };

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            if (AssetDatabase.LoadAssetAtPath<AnimationClip>(assetPath) != null)
                AssetDatabase.DeleteAsset(assetPath);
            AssetDatabase.CreateAsset(clip, assetPath);
            return clip;
        }

        private static AnimatorController BuildAnimatorController(
            AnimationClip idle, AnimationClip run, AnimationClip jump, AnimationClip doubleJump, AnimationClip shoot,
            AnimationClip combo1, AnimationClip combo2, AnimationClip combo3,
            AnimationClip heavy, AnimationClip dash, AnimationClip hurt, AnimationClip death,
            AnimationClip shieldBlue, AnimationClip shieldHit1, AnimationClip shieldRedHold, AnimationClip shieldBreak)
        {
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
                AssetDatabase.DeleteAsset(ControllerPath);

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);

            controller.AddParameter("isRunning", AnimatorControllerParameterType.Bool);
            controller.AddParameter("isGrounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("velocityY", AnimatorControllerParameterType.Float);
            controller.AddParameter("attackStep", AnimatorControllerParameterType.Int);
            controller.AddParameter("heavyAttack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("doubleJump", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("shoot", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("dash", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("hurt", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("die", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("isBlocking", AnimatorControllerParameterType.Bool);
            controller.AddParameter("blocksRemaining", AnimatorControllerParameterType.Int);
            controller.AddParameter("shieldHit1", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("shieldBreak", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine sm = controller.layers[0].stateMachine;

            AnimatorState stIdle = AddState(sm, "Idle", idle, new Vector3(260, 120, 0));
            sm.defaultState = stIdle;

            AnimatorState stRun = AddState(sm, "Run", run, new Vector3(540, 120, 0));
            AnimatorState stJump = AddState(sm, "Jump", jump, new Vector3(360, 260, 0));
            AnimatorState stDoubleJump = AddState(sm, "DoubleJump", doubleJump, new Vector3(580, 260, 0));
            AnimatorState stShoot = AddState(sm, "Shoot", shoot, new Vector3(40, -80, 0));
            AnimatorState stCombo1 = AddState(sm, "Combo1", combo1, new Vector3(260, -80, 0));
            AnimatorState stCombo2 = AddState(sm, "Combo2", combo2, new Vector3(480, -80, 0));
            AnimatorState stCombo3 = AddState(sm, "Combo3", combo3, new Vector3(700, -80, 0));
            AnimatorState stHeavy = AddState(sm, "HeavyAttack", heavy, new Vector3(260, -180, 0));
            AnimatorState stDash = AddState(sm, "Dash", dash, new Vector3(480, -180, 0));
            AnimatorState stHurt = AddState(sm, "Hurt", hurt, new Vector3(700, -180, 0));
            AnimatorState stDeath = AddState(sm, "Death", death, new Vector3(800, 260, 0));
            AnimatorState stShieldBlue = AddState(sm, "ShieldBlue", shieldBlue, new Vector3(40, 120, 0));
            AnimatorState stShieldRedHold = AddState(sm, "ShieldRedHold", shieldRedHold, new Vector3(40, 220, 0));
            AnimatorState stShieldHit1 = AddState(sm, "ShieldHit1", shieldHit1, new Vector3(-180, 120, 0));
            AnimatorState stShieldBreak = AddState(sm, "ShieldBreak", shieldBreak, new Vector3(-180, 220, 0));

            AddInstantTransition(stIdle, stRun, AnimatorConditionMode.If, 0, "isRunning");
            AddInstantTransition(stRun, stIdle, AnimatorConditionMode.IfNot, 0, "isRunning");

            // Escudo Azul (2 bloqueos) y Escudo Rojo Crítico (1 bloqueo restante)
            AnimatorStateTransition idleToBlue = AddInstantTransition(stIdle, stShieldBlue, AnimatorConditionMode.If, 0, "isBlocking");
            idleToBlue.AddCondition(AnimatorConditionMode.Greater, 1, "blocksRemaining");
            AnimatorStateTransition runToBlue = AddInstantTransition(stRun, stShieldBlue, AnimatorConditionMode.If, 0, "isBlocking");
            runToBlue.AddCondition(AnimatorConditionMode.Greater, 1, "blocksRemaining");

            AnimatorStateTransition idleToRed = AddInstantTransition(stIdle, stShieldRedHold, AnimatorConditionMode.If, 0, "isBlocking");
            idleToRed.AddCondition(AnimatorConditionMode.Equals, 1, "blocksRemaining");
            AnimatorStateTransition runToRed = AddInstantTransition(stRun, stShieldRedHold, AnimatorConditionMode.If, 0, "isBlocking");
            runToRed.AddCondition(AnimatorConditionMode.Equals, 1, "blocksRemaining");

            // Soltar escudo -> regresa instantáneamente a Idle
            AddInstantTransition(stShieldBlue, stIdle, AnimatorConditionMode.IfNot, 0, "isBlocking");
            AddInstantTransition(stShieldRedHold, stIdle, AnimatorConditionMode.IfNot, 0, "isBlocking");
            AddInstantTransition(stShieldHit1, stIdle, AnimatorConditionMode.IfNot, 0, "isBlocking");

            AddInstantTransition(stIdle, stJump, AnimatorConditionMode.IfNot, 0, "isGrounded");
            AddInstantTransition(stRun, stJump, AnimatorConditionMode.IfNot, 0, "isGrounded");

            AnimatorStateTransition jumpToIdle = AddInstantTransition(stJump, stIdle, AnimatorConditionMode.If, 0, "isGrounded");
            jumpToIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "isRunning");
            AnimatorStateTransition jumpToRun = AddInstantTransition(stJump, stRun, AnimatorConditionMode.If, 0, "isGrounded");
            jumpToRun.AddCondition(AnimatorConditionMode.If, 0, "isRunning");

            AnimatorStateTransition djToIdle = AddInstantTransition(stDoubleJump, stIdle, AnimatorConditionMode.If, 0, "isGrounded");
            djToIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "isRunning");
            AnimatorStateTransition djToRun = AddInstantTransition(stDoubleJump, stRun, AnimatorConditionMode.If, 0, "isGrounded");
            djToRun.AddCondition(AnimatorConditionMode.If, 0, "isRunning");

            AddAnyStateIntTransition(sm, stCombo1, "attackStep", 1);
            AddAnyStateIntTransition(sm, stCombo2, "attackStep", 2);
            AddAnyStateIntTransition(sm, stCombo3, "attackStep", 3);

            AddAnyStateTrigger(sm, stDoubleJump, "doubleJump");
            AddAnyStateTrigger(sm, stShoot, "shoot");
            AddAnyStateTrigger(sm, stHeavy, "heavyAttack");
            AddAnyStateTrigger(sm, stDash, "dash");
            AddAnyStateTrigger(sm, stHurt, "hurt");
            AddAnyStateTrigger(sm, stDeath, "die");
            AddAnyStateTrigger(sm, stShieldHit1, "shieldHit1");
            AddAnyStateTrigger(sm, stShieldBreak, "shieldBreak");

            AddReturnToIdle(stCombo1, stIdle);
            AddReturnToIdle(stCombo2, stIdle);
            AddReturnToIdle(stCombo3, stIdle);
            AddReturnToIdle(stShoot, stIdle);
            AddReturnToIdle(stHeavy, stIdle);
            AddReturnToIdle(stDash, stIdle);
            AddReturnToIdle(stHurt, stIdle);
            AddReturnToIdle(stShieldBreak, stIdle);

            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static AnimatorState AddState(AnimatorStateMachine sm, string name, AnimationClip clip, Vector3 pos)
        {
            AnimatorState st = sm.AddState(name, pos);
            st.motion = clip;
            return st;
        }

        private static AnimatorStateTransition AddInstantTransition(AnimatorState from, AnimatorState to,
            AnimatorConditionMode mode, float threshold, string param)
        {
            AnimatorStateTransition tr = from.AddTransition(to);
            tr.hasExitTime = false;
            tr.duration = 0f;
            tr.AddCondition(mode, threshold, param);
            return tr;
        }

        private static void AddAnyStateIntTransition(AnimatorStateMachine sm, AnimatorState to, string param, int value)
        {
            AnimatorStateTransition tr = sm.AddAnyStateTransition(to);
            tr.hasExitTime = false;
            tr.duration = 0f;
            tr.canTransitionToSelf = false;
            tr.AddCondition(AnimatorConditionMode.Equals, value, param);
        }

        private static void AddAnyStateTrigger(AnimatorStateMachine sm, AnimatorState to, string triggerParam)
        {
            AnimatorStateTransition tr = sm.AddAnyStateTransition(to);
            tr.hasExitTime = false;
            tr.duration = 0f;
            tr.canTransitionToSelf = false;
            tr.AddCondition(AnimatorConditionMode.If, 0, triggerParam);
        }

        private static void AddReturnToIdle(AnimatorState from, AnimatorState idle)
        {
            AnimatorStateTransition tr = from.AddTransition(idle);
            tr.hasExitTime = true;
            tr.exitTime = 0.95f;
            tr.duration = 0f;
        }

        #endregion

        #region Prefab & Scene Wiring

        private static void UpdatePlayerPrefab(AnimatorController controller, Sprite defaultIdleSprite)
        {
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), PrefabPath))) return;

            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                Transform visual = root.transform.Find("Visual");
                if (visual != null)
                {
                    visual.localPosition = new Vector3(0f, -0.95f, 0f);
                    visual.localScale = Vector3.one;

                    SpriteRenderer sr = visual.GetComponent<SpriteRenderer>();
                    if (sr != null)
                    {
                        sr.sprite = defaultIdleSprite;
                        sr.sortingOrder = 10;
                    }

                    Animator anim = visual.GetComponent<Animator>();
                    if (anim == null) anim = visual.gameObject.AddComponent<Animator>();
                    anim.runtimeAnimatorController = controller;

                    DisableChildRenderer(visual, "Daytona");
                    DisableChildRenderer(visual, "SaberPivot/Saber");
                    DisableChildRenderer(visual, "RayGun");

                    Transform attackPoint = visual.Find("AttackPoint");
                    if (attackPoint != null) attackPoint.localPosition = new Vector3(1.15f, 0.95f, 0f);

                    Transform rayGun = visual.Find("RayGun");
                    if (rayGun != null) rayGun.localPosition = new Vector3(0.45f, 1.05f, 0f);

                    Transform saberPivot = visual.Find("SaberPivot");
                    if (saberPivot != null) saberPivot.localPosition = new Vector3(0.45f, 0.75f, 0f);

                    PlayerMisifu player = root.GetComponent<PlayerMisifu>();
                    if (player != null)
                    {
                        SerializedObject so = new SerializedObject(player);
                        so.FindProperty("animator").objectReferenceValue = anim;
                        so.FindProperty("baseSprite").objectReferenceValue = defaultIdleSprite;
                        so.FindProperty("madridSprite").objectReferenceValue = defaultIdleSprite;
                        so.ApplyModifiedPropertiesWithoutUndo();
                    }
                }

                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void UpdateBulletPrefab(Sprite bulletSprite)
        {
            if (bulletSprite == null || !File.Exists(Path.Combine(Directory.GetCurrentDirectory(), BulletPrefabPath))) return;
            GameObject root = PrefabUtility.LoadPrefabContents(BulletPrefabPath);
            try
            {
                SpriteRenderer sr = root.GetComponent<SpriteRenderer>();
                if (sr != null) sr.sprite = bulletSprite;
                PrefabUtility.SaveAsPrefabAsset(root, BulletPrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void SyncAllLevelScenes(AnimatorController controller, Sprite defaultIdleSprite)
        {
            string activeScenePath = UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
            string[] levelScenes =
            {
                "Assets/_Project/Scenes/SCN_01_LaCantera.unity",
                "Assets/_Project/Scenes/SCN_02_2DeAgosto.unity",
                "Assets/_Project/Scenes/SCN_03_TierraYLibertad.unity"
            };

            foreach (string scenePath in levelScenes)
            {
                if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), scenePath))) continue;
                var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                UpdateOpenSceneInstances(controller, defaultIdleSprite);

                // Eliminar el ítem placeholder PFB_CamisaMadrid del Nivel 1
                if (scenePath.Contains("SCN_01_LaCantera"))
                {
                    foreach (GameObject rootObj in scene.GetRootGameObjects())
                    {
                        if (rootObj.name.Contains("CamisaMadrid"))
                            UnityEngine.Object.DestroyImmediate(rootObj);
                    }
                }

                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            if (!string.IsNullOrEmpty(activeScenePath) && File.Exists(Path.Combine(Directory.GetCurrentDirectory(), activeScenePath)))
                EditorSceneManager.OpenScene(activeScenePath, OpenSceneMode.Single);
        }

        private static void UpdateOpenSceneInstances(AnimatorController controller, Sprite defaultIdleSprite)
        {
#if UNITY_2023_1_OR_NEWER
            PlayerMisifu[] players = UnityEngine.Object.FindObjectsByType<PlayerMisifu>(FindObjectsSortMode.None);
#else
            PlayerMisifu[] players = UnityEngine.Object.FindObjectsOfType<PlayerMisifu>();
#endif
            bool modified = false;
            foreach (PlayerMisifu player in players)
            {
                if (player == null) continue;
                Transform visual = player.transform.Find("Visual");
                if (visual == null) continue;

                visual.localPosition = new Vector3(0f, -0.95f, 0f);
                visual.localScale = Vector3.one;

                SpriteRenderer sr = visual.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sprite = defaultIdleSprite;
                    sr.sortingOrder = 10;
                    EditorUtility.SetDirty(sr);
                }

                Animator anim = visual.GetComponent<Animator>();
                if (anim == null) anim = visual.gameObject.AddComponent<Animator>();
                anim.runtimeAnimatorController = controller;
                EditorUtility.SetDirty(anim);

                DisableChildRenderer(visual, "Daytona");
                DisableChildRenderer(visual, "SaberPivot/Saber");
                DisableChildRenderer(visual, "RayGun");

                SerializedObject so = new SerializedObject(player);
                so.FindProperty("animator").objectReferenceValue = anim;
                so.FindProperty("baseSprite").objectReferenceValue = defaultIdleSprite;
                so.FindProperty("madridSprite").objectReferenceValue = defaultIdleSprite;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(player);
                modified = true;
            }

            if (modified)
            {
                EditorSceneManager.MarkAllScenesDirty();
                EditorSceneManager.SaveOpenScenes();
            }
        }

        private static void DisableChildRenderer(Transform parent, string relativePath)
        {
            Transform child = parent.Find(relativePath);
            if (child == null) return;
            SpriteRenderer sr = child.GetComponent<SpriteRenderer>();
            if (sr != null) sr.enabled = false;
        }

        #endregion
    }
}
#endif
