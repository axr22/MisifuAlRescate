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
    /// Configura automáticamente las hojas de sprites reales de Misifú en Assets/_Project/Art/Sprites/Player/
    /// mediante ISpriteEditorDataProvider (auto-slice con recorte exacto y pivote Bottom-Center),
    /// genera todos los AnimationClips a 12 FPS, construye el AnimatorController ANC_Misifu.controller
    /// y lo conecta al prefab PFB_Misifu y a las escenas sin romper físicas ni mecánicas.
    /// </summary>
    [InitializeOnLoad]
    public static class MisifuSpriteAnimatorSetupEditor
    {
        private const string SpritesDir = "Assets/_Project/Art/Sprites/Player";
        private const string AnimDir = "Assets/_Project/Animations/Player";
        private const string PrefabPath = "Assets/_Project/Prefabs/Player/PFB_Misifu.prefab";
        private const string ControllerPath = "Assets/_Project/Animations/Player/ANC_Misifu.controller";
        private const float TargetFps = 12f;

        // PPU individual calibrado al píxel para que el cuerpo de Misifú mida exactamente 1.84 u en TODAS las animaciones:
        // Idle (368 px) / 200 = 1.84 u | Run (270 px) / 147 = 1.84 u | Combo1 (406 px) / 221 = 1.84 u | Combo2 (466 px) / 253 = 1.84 u
        private const float PpuIdle = 200f;
        private const float PpuRun = 147f;
        private const float PpuCombo1 = 221f;
        private const float PpuCombo2 = 253f;

        private const string SheetIdle = SpritesDir + "/SPR_Misifu_Sheet_Idle.png";
        private const string SheetRun = SpritesDir + "/SPR_Misifu_Sheet_Run.png";
        private const string SheetCombo1 = SpritesDir + "/SPR_Misifu_Sheet_Combo1.png";
        private const string SheetCombo2 = SpritesDir + "/SPR_Misifu_Sheet_Combo2.png";

        static MisifuSpriteAnimatorSetupEditor()
        {
            EditorApplication.delayCall += AutoApplyIfPending;
        }

        private static void AutoApplyIfPending()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (SessionState.GetBool("Misifu_AutoAppliedRealSprites_v2", false)) return;

            bool hasRealSheets = File.Exists(Path.Combine(Directory.GetCurrentDirectory(), SheetIdle));
            if (!hasRealSheets) return;

            AnimatorController existingCtrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            TextureImporter runImp = AssetImporter.GetAtPath(SheetRun) as TextureImporter;
            bool needsPpuSync = runImp == null || !Mathf.Approximately(runImp.spritePixelsPerUnit, PpuRun);

            if (existingCtrl == null || needsPpuSync)
            {
                SessionState.SetBool("Misifu_AutoAppliedRealSprites_v2", true);
                SetupRealSpritesAndAnimator();
            }
        }

        [MenuItem("Tools/Misifu al Rescate/7. Configurar Sprites Reales y Animator de Misifu (12 FPS)")]
        public static void SetupRealSpritesAndAnimator()
        {
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), SheetIdle)))
            {
                Debug.LogError($"[Misifu Sprites] No se encontró {SheetIdle}. Verifica que los PNG estén en {SpritesDir}/.");
                return;
            }

            // 1. Slice automático exacto de las 4 hojas con PPU calibrado individualmente y pivote Bottom-Center
            SliceSpriteSheet(SheetIdle, "SPR_Misifu_Idle", 4, PpuIdle);
            SliceSpriteSheet(SheetRun, "SPR_Misifu_Run", 6, PpuRun);
            SliceSpriteSheet(SheetCombo1, "SPR_Misifu_Combo1", 3, PpuCombo1);
            SliceSpriteSheet(SheetCombo2, "SPR_Misifu_Combo2", 3, PpuCombo2);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Sprite[] idleFrames = LoadOrderedSprites(SheetIdle);
            Sprite[] runFrames = LoadOrderedSprites(SheetRun);
            Sprite[] combo1Frames = LoadOrderedSprites(SheetCombo1);
            Sprite[] combo2Frames = LoadOrderedSprites(SheetCombo2);

            if (idleFrames.Length == 0 || runFrames.Length == 0)
            {
                Debug.LogError("[Misifu Sprites] No se pudieron cargar los frames recortados.");
                return;
            }

            // 2. Generar AnimationClips a 12 FPS (Loop SOLO en Idle y Run)
            AnimationClip clipIdle = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Idle.anim", idleFrames, loop: true);
            AnimationClip clipRun = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Run.anim", runFrames, loop: true);

            // Jump/Fall usa los frames más dinámicos en el aire de la carrera
            Sprite[] jumpFrames = runFrames.Length >= 4
                ? new[] { runFrames[2], runFrames[3] }
                : new[] { runFrames[0] };
            AnimationClip clipJump = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Jump.anim", jumpFrames, loop: false);

            AnimationClip clipCombo1 = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Combo1.anim", combo1Frames, loop: false);
            AnimationClip clipCombo2 = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Combo2.anim", combo2Frames, loop: false);

            // Combo3 (remate) combina la elevación de Combo1 con el remate horizontal de Combo2
            List<Sprite> combo3List = new List<Sprite>();
            if (combo1Frames.Length >= 2) combo3List.Add(combo1Frames[1]);
            if (combo2Frames.Length >= 2) { combo3List.Add(combo2Frames[1]); combo3List.Add(combo2Frames[combo2Frames.Length - 1]); }
            if (combo3List.Count == 0) combo3List.Add(idleFrames[0]);
            AnimationClip clipCombo3 = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Combo3.anim", combo3List.ToArray(), loop: false);

            // HeavyAttack: preparación -> doble golpe fuerte -> recuperación
            List<Sprite> heavyList = new List<Sprite>();
            if (combo2Frames.Length >= 3) { heavyList.Add(combo2Frames[0]); heavyList.Add(combo2Frames[1]); heavyList.Add(combo2Frames[1]); heavyList.Add(combo2Frames[2]); }
            else if (combo1Frames.Length > 0) heavyList.AddRange(combo1Frames);
            AnimationClip clipHeavy = CreateSpriteClip($"{AnimDir}/ANM_Misifu_HeavyAttack.anim", heavyList.ToArray(), loop: false);

            // Dash: frames de impulso hacia adelante
            Sprite[] dashFrames = runFrames.Length >= 5
                ? new[] { runFrames[1], runFrames[4], runFrames[5] }
                : runFrames;
            AnimationClip clipDash = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Dash.anim", dashFrames, loop: false);

            // Hurt y Death
            Sprite hurtFrame = combo1Frames.Length > 0 ? combo1Frames[0] : idleFrames[0];
            Sprite deathFrame = combo2Frames.Length > 0 ? combo2Frames[0] : idleFrames[0];
            AnimationClip clipHurt = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Hurt.anim", new[] { hurtFrame, idleFrames[0] }, loop: false);
            AnimationClip clipDeath = CreateSpriteClip($"{AnimDir}/ANM_Misifu_Death.anim", new[] { deathFrame }, loop: false);

            // 3. Crear AnimatorController ANC_Misifu.controller con parámetros y transiciones limpias
            AnimatorController controller = BuildAnimatorController(
                clipIdle, clipRun, clipJump, clipCombo1, clipCombo2, clipCombo3, clipHeavy, clipDash, clipHurt, clipDeath);

            // 4. Conectar automáticamente al prefab PFB_Misifu y a cualquier instancia en la escena abierta
            UpdatePlayerPrefab(controller, idleFrames[0]);
            UpdateOpenSceneInstances(controller, idleFrames[0]);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Misifu Sprites] ¡Sprites reales recortados (PPU 200, Bottom-Center), 10 clips a 12 FPS, ANC_Misifu.controller y PFB_Misifu actualizados!");
        }

        #region Auto-Slice con ISpriteEditorDataProvider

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

                // Recorte exacto al bounding box de píxeles no transparentes dentro de cada columna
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
                            if (x < minX) minX = x;
                            if (x > maxX) maxX = x;
                            if (y < minY) minY = y;
                            if (y > maxY) maxY = y;
                        }
                    }
                }

                Rect frameRect;
                if (foundPixel)
                {
                    int pad = 2;
                    minX = Mathf.Max(xStart, minX - pad);
                    maxX = Mathf.Min(xEnd - 1, maxX + pad);
                    minY = Mathf.Max(0, minY - pad);
                    maxY = Mathf.Min(h - 1, maxY + pad);
                    frameRect = new Rect(minX, minY, (maxX - minX) + 1, (maxY - minY) + 1);
                }
                else
                {
                    frameRect = new Rect(xStart, 0, xEnd - xStart, h);
                }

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

        private static AnimationClip CreateSpriteClip(string assetPath, Sprite[] frames, bool loop)
        {
            AnimationClip clip = new AnimationClip { frameRate = TargetFps };

            EditorCurveBinding binding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = "",
                propertyName = "m_Sprite"
            };

            ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[frames.Length];
            for (int i = 0; i < frames.Length; i++)
            {
                keys[i] = new ObjectReferenceKeyframe
                {
                    time = i / TargetFps,
                    value = frames[i]
                };
            }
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
            AnimationClip idle, AnimationClip run, AnimationClip jump,
            AnimationClip combo1, AnimationClip combo2, AnimationClip combo3,
            AnimationClip heavy, AnimationClip dash, AnimationClip hurt, AnimationClip death)
        {
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
                AssetDatabase.DeleteAsset(ControllerPath);

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);

            // Parámetros exactos solicitados
            controller.AddParameter("isRunning", AnimatorControllerParameterType.Bool);
            controller.AddParameter("isGrounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("velocityY", AnimatorControllerParameterType.Float);
            controller.AddParameter("attackStep", AnimatorControllerParameterType.Int);
            controller.AddParameter("heavyAttack", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("dash", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("hurt", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("die", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine sm = controller.layers[0].stateMachine;

            AnimatorState stIdle = AddState(sm, "Idle", idle, new Vector3(260, 120, 0));
            sm.defaultState = stIdle;

            AnimatorState stRun = AddState(sm, "Run", run, new Vector3(540, 120, 0));
            AnimatorState stJump = AddState(sm, "Jump", jump, new Vector3(400, 260, 0));
            AnimatorState stCombo1 = AddState(sm, "Combo1", combo1, new Vector3(260, -80, 0));
            AnimatorState stCombo2 = AddState(sm, "Combo2", combo2, new Vector3(480, -80, 0));
            AnimatorState stCombo3 = AddState(sm, "Combo3", combo3, new Vector3(700, -80, 0));
            AnimatorState stHeavy = AddState(sm, "HeavyAttack", heavy, new Vector3(260, -180, 0));
            AnimatorState stDash = AddState(sm, "Dash", dash, new Vector3(480, -180, 0));
            AnimatorState stHurt = AddState(sm, "Hurt", hurt, new Vector3(700, -180, 0));
            AnimatorState stDeath = AddState(sm, "Death", death, new Vector3(700, 260, 0));

            // Transiciones instantáneas de locomoción (Has Exit Time = false, duration = 0)
            AddInstantTransition(stIdle, stRun, AnimatorConditionMode.If, 0, "isRunning");
            AddInstantTransition(stRun, stIdle, AnimatorConditionMode.IfNot, 0, "isRunning");

            AddInstantTransition(stIdle, stJump, AnimatorConditionMode.IfNot, 0, "isGrounded");
            AddInstantTransition(stRun, stJump, AnimatorConditionMode.IfNot, 0, "isGrounded");

            AnimatorStateTransition jumpToIdle = AddInstantTransition(stJump, stIdle, AnimatorConditionMode.If, 0, "isGrounded");
            jumpToIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "isRunning");
            AnimatorStateTransition jumpToRun = AddInstantTransition(stJump, stRun, AnimatorConditionMode.If, 0, "isGrounded");
            jumpToRun.AddCondition(AnimatorConditionMode.If, 0, "isRunning");

            // Combos 1, 2, 3 desde AnyState (sin re-dispararse sobre sí mismos)
            AddAnyStateIntTransition(sm, stCombo1, "attackStep", 1);
            AddAnyStateIntTransition(sm, stCombo2, "attackStep", 2);
            AddAnyStateIntTransition(sm, stCombo3, "attackStep", 3);

            // Triggers rápidos desde AnyState
            AddAnyStateTrigger(sm, stHeavy, "heavyAttack");
            AddAnyStateTrigger(sm, stDash, "dash");
            AddAnyStateTrigger(sm, stHurt, "hurt");
            AddAnyStateTrigger(sm, stDeath, "die");

            // Retorno limpio a Idle al terminar ataques, dash y hurt
            AddReturnToIdle(stCombo1, stIdle);
            AddReturnToIdle(stCombo2, stIdle);
            AddReturnToIdle(stCombo3, stIdle);
            AddReturnToIdle(stHeavy, stIdle);
            AddReturnToIdle(stDash, stIdle);
            AddReturnToIdle(stHurt, stIdle);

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

        #region Prefab Wiring

        private static void UpdatePlayerPrefab(AnimatorController controller, Sprite defaultIdleSprite)
        {
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), PrefabPath)))
            {
                Debug.LogWarning($"[Misifu Sprites] No existe {PrefabPath}. Ejecuta primero el paso 4 o 6.");
                return;
            }

            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                Transform visual = root.transform.Find("Visual");
                if (visual != null)
                {
                    // Pies exactamente alineados con la base del CapsuleCollider2D (y = -0.95)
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

                    // Ocultar placeholders de accesorios que ya vienen dibujados en el arte real de Misifú
                    DisableChildRenderer(visual, "Daytona");
                    DisableChildRenderer(visual, "SaberPivot/Saber");
                    DisableChildRenderer(visual, "RayGun");

                    // Ajustar AttackPoint y Muzzle a la nueva altura relativa desde los pies (y = -0.95 -> centro en +0.95)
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
