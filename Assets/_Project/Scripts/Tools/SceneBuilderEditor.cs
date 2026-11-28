#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using MisifuAlRescate.Combat;
using MisifuAlRescate.Core;
using MisifuAlRescate.Enemies;
using MisifuAlRescate.Environment;
using MisifuAlRescate.UI;

namespace MisifuAlRescate.Tools
{
    /// <summary>
    /// Construye todos los Prefabs y ensambla las 4 escenas completas de "Misifú al rescate"
    /// al doble+ de longitud, con estructuras flotantes pobladas de enemigos, plataformas móviles,
    /// acción constante que explota todas las mecánicas, checkpoints proporcionales y La Parada del Camión.
    /// Se auto-aplica al compilar una vez ([InitializeOnLoad]) para que los mapas se actualicen solos en Unity.
    /// </summary>
    [InitializeOnLoad]
    public static class SceneBuilderEditor
    {
        private const string Root = "Assets/_Project";
        private const string AutoBuildKey = "Misifu_AutoBuiltExpandedScenes_v18";
        private const string AutoExeKey = "Misifu_AutoBuiltWindowsExe_v1";

        static SceneBuilderEditor()
        {
            EditorApplication.delayCall += AutoBuildOnce;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredEditMode)
                AutoBuildOnce();
        }

        private static void AutoBuildOnce()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            ConfigureGamepadAxesInInputManager();
            bool starMissing = AssetDatabase.LoadAssetAtPath<GameObject>($"{Root}/Prefabs/Collectibles/PFB_Estrella.prefab") == null;
            if (!SessionState.GetBool(AutoBuildKey, false) || starMissing)
            {
                SessionState.SetBool(AutoBuildKey, true);
                BuildAllScenes();
            }

            // Compila automáticamente la v1.0 jugable para PC Windows si aún no existe el .exe
            string exePath = Path.Combine(Directory.GetCurrentDirectory(), "Builds", "MisifuAlRescate_v1", "MisifuAlRescate.exe");
            if (!SessionState.GetBool(AutoExeKey, false) && !File.Exists(exePath))
            {
                SessionState.SetBool(AutoExeKey, true);
                BuildWindowsPC();
            }
        }

        /// <summary>
        /// Registra en ProjectSettings/InputManager.asset los ejes de la Cruz (D-Pad Axis 6 y 7)
        /// y los gatillos LT/RT (Axis 3) para mandos Xbox One / 360 en Windows.
        /// </summary>
        private static void ConfigureGamepadAxesInInputManager()
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/InputManager.asset");
            if (assets == null || assets.Length == 0) return;

            SerializedObject so = new SerializedObject(assets[0]);
            SerializedProperty axes = so.FindProperty("m_Axes");
            if (axes == null) return;

            bool changed = false;
            changed |= EnsureJoystickAxis(axes, "DpadX", 5);         // 6th axis (Cruz Izq/Der Xbox One)
            changed |= EnsureJoystickAxis(axes, "DpadY", 6);         // 7th axis (Cruz Arr/Aba Xbox One)
            changed |= EnsureJoystickAxis(axes, "XboxTriggers", 2);  // 3rd axis (Gatillos LT/RT Xbox One)

            if (changed)
            {
                so.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.SaveAssets();
                Debug.Log("[Misifu Input] Ejes de Cruz (D-Pad) y gatillos Xbox One registrados en InputManager.");
            }
        }

        private static bool EnsureJoystickAxis(SerializedProperty axes, string axisName, int axisIndexZeroBased)
        {
            for (int i = 0; i < axes.arraySize; i++)
            {
                SerializedProperty el = axes.GetArrayElementAtIndex(i);
                if (el.FindPropertyRelative("m_Name").stringValue == axisName)
                    return false;
            }

            int newIdx = axes.arraySize;
            axes.InsertArrayElementAtIndex(newIdx);
            SerializedProperty item = axes.GetArrayElementAtIndex(newIdx);
            item.FindPropertyRelative("m_Name").stringValue = axisName;
            item.FindPropertyRelative("descriptiveName").stringValue = "";
            item.FindPropertyRelative("descriptiveNegativeName").stringValue = "";
            item.FindPropertyRelative("negativeButton").stringValue = "";
            item.FindPropertyRelative("positiveButton").stringValue = "";
            item.FindPropertyRelative("altNegativeButton").stringValue = "";
            item.FindPropertyRelative("altPositiveButton").stringValue = "";
            item.FindPropertyRelative("gravity").floatValue = 0f;
            item.FindPropertyRelative("dead").floatValue = 0.2f;
            item.FindPropertyRelative("sensitivity").floatValue = 1f;
            item.FindPropertyRelative("snap").boolValue = false;
            item.FindPropertyRelative("invert").boolValue = false;
            item.FindPropertyRelative("type").intValue = 2; // Joystick Axis
            item.FindPropertyRelative("axis").intValue = axisIndexZeroBased;
            item.FindPropertyRelative("joyNum").intValue = 0; // All Joysticks
            return true;
        }

        [MenuItem("Tools/Misifu al Rescate/5. Crear Todos los Prefabs (Enemigos, Entorno, Coleccionables)")]
        public static void CreateAllRemainingPrefabs()
        {
            ProjectSetupEditor.GenerateInitialAssets();
            ConfigureCraftPixEnvironmentImports();
            ProjectSetupEditor.CreatePlayerPrefabs();

            // Conserva tus sprites reales de Misifú y su PPU calibrado (Idle=200, Run=147, Combo1=221, Combo2=253)
            if (AssetDatabase.LoadAssetAtPath<Texture2D>($"{Root}/Art/Sprites/Player/SPR_Misifu_Sheet_Idle.png") != null)
                MisifuSpriteAnimatorSetupEditor.SetupRealSpritesAndAnimator();

            // --- Enemigos ---
            GameObject stonePrefab = CreateStonePrefab();
            CreateEnemyPrefab<AtreCatEnemy>("PFB_GatoATR", $"{Root}/Art/Sprites/Enemies/SPR_GatoATR.png", new Vector2(0.95f, 1.65f));
            GameObject choloPrefab = CreateEnemyPrefab<CholoStoneEnemy>("PFB_Cholo", $"{Root}/Art/Sprites/Enemies/SPR_Cholo.png", new Vector2(0.95f, 1.75f));
            AssignSerializedObjectRef(choloPrefab.GetComponent<CholoStoneEnemy>(), "stonePrefab", stonePrefab.GetComponent<Projectile>());
            PrefabUtility.SavePrefabAsset(choloPrefab);

            CreateEnemyPrefab<ManoplaDogEnemy>("PFB_PerroManopla", $"{Root}/Art/Sprites/Enemies/SPR_PerroManopla.png", new Vector2(1.45f, 2.05f));
            CreateEnemyPrefab<GatoTuercaBoss>("PFB_GatoTuercaBoss", $"{Root}/Art/Sprites/Enemies/SPR_GatoTuerca_Barca.png", new Vector2(1.35f, 2.05f));

            // --- Entorno ---
            CreateStreetLightPrefab();
            CreatePlatformPrefab("PFB_Plataforma_Cantera", $"{Root}/Art/Tilesets/TIL_LaCantera_Obra.png");
            CreatePlatformPrefab("PFB_Plataforma_2DeAgosto", $"{Root}/Art/Tilesets/TIL_2DeAgosto_Calle.png");
            CreatePlatformPrefab("PFB_Plataforma_TierraLibertad", $"{Root}/Art/Tilesets/TIL_TierraYLibertad_Noche.png");
            CreateCollectiblePrefab("PFB_Checkpoint", $"{Root}/Prefabs/Environment", $"{Root}/Art/Sprites/Props/SPR_Checkpoint.png",
                CollectibleType.Checkpoint, 0, "");

            // --- Coleccionables ---
            CreateCollectiblePrefab("PFB_CorazonExtra", $"{Root}/Prefabs/Collectibles", $"{Root}/Art/Sprites/Props/SPR_Corazon.png",
                CollectibleType.ExtraHeart, 1, "");
            CreateCollectiblePrefab("PFB_RayGunPickup", $"{Root}/Prefabs/Collectibles", $"{Root}/Art/Sprites/Player/SPR_RayGun.png",
                CollectibleType.RayGunPickup, 12, "");
            CreateCollectiblePrefab("PFB_CamisaMadrid", $"{Root}/Prefabs/Collectibles", $"{Root}/Art/Sprites/Player/SPR_Misifu_Madrid.png",
                CollectibleType.RealMadridShirt, 250, "");
            CreateCollectiblePrefab("PFB_PuntosItem", $"{Root}/Prefabs/Collectibles", $"{Root}/Art/Sprites/Props/SPR_Coleccionable.png",
                CollectibleType.PointsItem, 100, "");
            CreateCollectiblePrefab("PFB_Estrella", $"{Root}/Prefabs/Collectibles", $"{Root}/Art/Sprites/Props/SPR_Estrella.png",
                CollectibleType.LevelStar, 300, "");

            // También conserva los sprites reales del Cholo (Nivel 2 y 3) y del Gato ATR (3 Niveles)
            if (AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/Sprites/Enemies/SPR_Cholo_Idle.png") != null)
                CholoSpriteSetupEditor.ApplyRealCholoSprites();
            if (AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/Sprites/Enemies/SPR_GatoATR_Walk_01.png") != null)
                AtreCatSpriteSetupEditor.ApplyRealAtrSprites();
            if (AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/Sprites/Enemies/SPR_PerroManopla_Walk_01.png") != null)
                ManoplaDogSpriteSetupEditor.ApplyRealPitbullSprites();
            if (AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/Sprites/Enemies/SPR_GatoTuerca_Walk_01.png") != null)
                GatoTuercaSpriteSetupEditor.ApplyRealGatoTuercaSprites();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Misifu Setup] Todos los prefabs de Enemigos, Entorno y Coleccionables fueron actualizados.");
        }

        private static void ConfigureCraftPixEnvironmentImports()
        {
            AssetDatabase.Refresh();
            // Fondos CraftPix 1920x1080 -> PPU 64 => cada panel mide exactamente 30 x 16.875 unidades (sin costuras)
            string[] bgs =
            {
                $"{Root}/Art/Sprites/Environments/SPR_Bg_LaCantera.png",
                $"{Root}/Art/Sprites/Environments/SPR_Bg_2DeAgosto.png",
                $"{Root}/Art/Sprites/Environments/SPR_Bg_TierraYLibertad.png",
                $"{Root}/Art/UI/UI_Bg_MenuPrincipal.png"
            };
            foreach (string p in bgs)
            {
                TextureImporter imp = AssetImporter.GetAtPath(p) as TextureImporter;
                if (imp == null) continue;
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.spritePixelsPerUnit = 64f;
                imp.filterMode = p.Contains("UI_Bg_MenuPrincipal") ? FilterMode.Bilinear : FilterMode.Point;
                imp.maxTextureSize = 2048;
                imp.mipmapEnabled = false;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.SaveAndReimport();
            }

            // Extensiones de cielo degradado 512x256 -> PPU 16 => 32 x 16 u (empalme sin costuras arriba de CraftPix)
            string[] skies =
            {
                $"{Root}/Art/Sprites/Environments/SPR_SkyExt_LaCantera.png",
                $"{Root}/Art/Sprites/Environments/SPR_SkyExt_2DeAgosto.png",
                $"{Root}/Art/Sprites/Environments/SPR_SkyExt_TierraYLibertad.png"
            };
            foreach (string p in skies)
            {
                TextureImporter imp = AssetImporter.GetAtPath(p) as TextureImporter;
                if (imp == null) continue;
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.spritePixelsPerUnit = 16f;
                imp.filterMode = FilterMode.Bilinear;
                imp.wrapMode = TextureWrapMode.Clamp;
                imp.maxTextureSize = 1024;
                imp.mipmapEnabled = false;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.SaveAndReimport();
            }

            // Logo principal transparente y botones metálicos del menú
            string[] uiLogos =
            {
                $"{Root}/Art/UI/UI_Logo_MisifuAlRescate.png",
                $"{Root}/Art/UI/UI_Btn_Iniciar.png",
                $"{Root}/Art/UI/UI_Btn_Niveles.png",
                $"{Root}/Art/UI/UI_Btn_Salir.png"
            };
            foreach (string p in uiLogos)
            {
                TextureImporter lImp = AssetImporter.GetAtPath(p) as TextureImporter;
                if (lImp == null) continue;
                lImp.textureType = TextureImporterType.Sprite;
                lImp.spriteImportMode = SpriteImportMode.Single;
                lImp.spritePixelsPerUnit = 100f;
                lImp.filterMode = FilterMode.Bilinear;
                lImp.alphaIsTransparency = true;
                lImp.maxTextureSize = 1024;
                lImp.mipmapEnabled = false;
                lImp.textureCompression = TextureImporterCompression.Uncompressed;
                lImp.SaveAndReimport();
            }

            // Ícono del ejecutable Windows (.exe): requiere TextureImporterType.Default + isReadable = true
            TextureImporter iconImp = AssetImporter.GetAtPath($"{Root}/Art/UI/UI_AppIcon_Misifu.png") as TextureImporter;
            if (iconImp != null)
            {
                iconImp.textureType = TextureImporterType.Default;
                iconImp.npotScale = TextureImporterNPOTScale.None;
                iconImp.isReadable = true;
                iconImp.alphaIsTransparency = true;
                iconImp.maxTextureSize = 512;
                iconImp.mipmapEnabled = false;
                iconImp.textureCompression = TextureImporterCompression.Uncompressed;
                iconImp.SaveAndReimport();
            }

            // Páginas ilustradas de cinemáticas (Nivel 1: 1..6, Nivel 2: 7..8, Nivel 3: 9, Pre-Jefe: 10..11, Final: 12..15)
            string[] cutscenePaths =
            {
                $"{Root}/Art/Cutscenes/SPR_IntroCap1_01.jpg",
                $"{Root}/Art/Cutscenes/SPR_IntroCap1_02.jpg",
                $"{Root}/Art/Cutscenes/SPR_IntroCap1_03.jpg",
                $"{Root}/Art/Cutscenes/SPR_IntroCap1_04.jpg",
                $"{Root}/Art/Cutscenes/SPR_IntroCap1_05.jpg",
                $"{Root}/Art/Cutscenes/SPR_IntroCap1_06.jpg",
                $"{Root}/Art/Cutscenes/SPR_IntroCap2_01.jpg",
                $"{Root}/Art/Cutscenes/SPR_IntroCap2_02.jpg",
                $"{Root}/Art/Cutscenes/SPR_IntroCap3_01.jpg",
                $"{Root}/Art/Cutscenes/SPR_BossCap3_01.jpg",
                $"{Root}/Art/Cutscenes/SPR_BossCap3_02.jpg",
                $"{Root}/Art/Cutscenes/SPR_VictoryCap3_01.jpg",
                $"{Root}/Art/Cutscenes/SPR_VictoryCap3_02.jpg",
                $"{Root}/Art/Cutscenes/SPR_VictoryCap3_03.jpg",
                $"{Root}/Art/Cutscenes/SPR_VictoryCap3_04.jpg"
            };
            foreach (string p in cutscenePaths)
            {
                TextureImporter cImp = AssetImporter.GetAtPath(p) as TextureImporter;
                if (cImp == null) continue;
                cImp.textureType = TextureImporterType.Sprite;
                cImp.spriteImportMode = SpriteImportMode.Single;
                cImp.spritePixelsPerUnit = 100f;
                cImp.filterMode = FilterMode.Bilinear;
                cImp.maxTextureSize = 2048;
                cImp.mipmapEnabled = false;
                cImp.textureCompression = TextureImporterCompression.Uncompressed;
                cImp.SaveAndReimport();
            }
            AssetDatabase.Refresh();

            // Sprite de estrella dorada (3 estrellas estratégicas por nivel)
            TextureImporter starImp = AssetImporter.GetAtPath($"{Root}/Art/Sprites/Props/SPR_Estrella.png") as TextureImporter;
            if (starImp != null)
            {
                starImp.textureType = TextureImporterType.Sprite;
                starImp.spriteImportMode = SpriteImportMode.Single;
                starImp.spritePixelsPerUnit = 96f;
                starImp.filterMode = FilterMode.Bilinear;
                starImp.alphaIsTransparency = true;
                starImp.mipmapEnabled = false;
                starImp.textureCompression = TextureImporterCompression.Uncompressed;
                starImp.SaveAndReimport();
            }

            // Tiles de piso/banqueta CraftPix 128x128 -> PPU 128, Repeat para plataformas y estructuras flotantes
            string[] tiles =
            {
                $"{Root}/Art/Tilesets/TIL_LaCantera_Obra.png",
                $"{Root}/Art/Tilesets/TIL_2DeAgosto_Calle.png",
                $"{Root}/Art/Tilesets/TIL_TierraYLibertad_Noche.png"
            };
            foreach (string p in tiles)
            {
                TextureImporter imp = AssetImporter.GetAtPath(p) as TextureImporter;
                if (imp == null) continue;
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.spritePixelsPerUnit = 128f;
                imp.filterMode = FilterMode.Point;
                imp.wrapMode = TextureWrapMode.Repeat;
                imp.mipmapEnabled = false;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.SaveAndReimport();
            }
        }

        [MenuItem("Tools/Misifu al Rescate/6. Construir las 4 Escenas Completas y Build Settings")]
        public static void BuildAllScenes()
        {
            CreateAllRemainingPrefabs();

            string s0 = $"{Root}/Scenes/SCN_00_MainMenu.unity";
            string s1 = $"{Root}/Scenes/SCN_01_LaCantera.unity";
            string s2 = $"{Root}/Scenes/SCN_02_2DeAgosto.unity";
            string s3 = $"{Root}/Scenes/SCN_03_TierraYLibertad.unity";

            BuildMainMenuScene(s0);
            BuildChapter1Scene(s1);
            BuildChapter2Scene(s2);
            BuildChapter3Scene(s3);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(s0, true),
                new EditorBuildSettingsScene(s1, true),
                new EditorBuildSettingsScene(s2, true),
                new EditorBuildSettingsScene(s3, true)
            };

            // Abre directamente el Menú Principal con el nuevo logo listo
            EditorSceneManager.OpenScene(s0, OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
            Debug.Log("[Misifu Setup] ¡Logo integrado, 6 viñetas de intro en Nivel 1 y los 3 niveles completos listos!");
        }

        [MenuItem("Tools/Misifu al Rescate/8. Compilar Ejecutable Windows PC (.exe)")]
        public static void BuildWindowsPC()
        {
            ConfigureGamepadAxesInInputManager();
            PlayerSettings.productName = "Misifu al Rescate";
            PlayerSettings.companyName = "Alexander";
            PlayerSettings.bundleVersion = "1.0";
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.resizableWindow = true;

            // Asegura que el ícono esté importado como Default/Readable y rellena TODOS los tamaños requeridos por Windows
            TextureImporter iconImp = AssetImporter.GetAtPath($"{Root}/Art/UI/UI_AppIcon_Misifu.png") as TextureImporter;
            if (iconImp != null && (iconImp.textureType != TextureImporterType.Default || !iconImp.isReadable))
            {
                iconImp.textureType = TextureImporterType.Default;
                iconImp.npotScale = TextureImporterNPOTScale.None;
                iconImp.isReadable = true;
                iconImp.alphaIsTransparency = true;
                iconImp.maxTextureSize = 512;
                iconImp.mipmapEnabled = false;
                iconImp.textureCompression = TextureImporterCompression.Uncompressed;
                iconImp.SaveAndReimport();
            }

            Texture2D appIcon = AssetDatabase.LoadAssetAtPath<Texture2D>($"{Root}/Art/UI/UI_AppIcon_Misifu.png");
            if (appIcon != null)
            {
                // Default Icon (usado en todos los tamaños de Windows si no hay override)
                PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { appIcon }, IconKind.Any);

                // Override exacto para cada tamaño que espera Standalone Windows (1024, 512, 256, 128, 64, 48, 32, 16)
                int[] sizes = PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, IconKind.Application);
                if (sizes != null && sizes.Length > 0)
                {
                    Texture2D[] icons = new Texture2D[sizes.Length];
                    for (int i = 0; i < sizes.Length; i++) icons[i] = appIcon;
                    PlayerSettings.SetIcons(NamedBuildTarget.Standalone, icons, IconKind.Application);
                }
                AssetDatabase.SaveAssets();
            }

            string[] scenes =
            {
                $"{Root}/Scenes/SCN_00_MainMenu.unity",
                $"{Root}/Scenes/SCN_01_LaCantera.unity",
                $"{Root}/Scenes/SCN_02_2DeAgosto.unity",
                $"{Root}/Scenes/SCN_03_TierraYLibertad.unity"
            };

            string buildDir = Path.Combine(Directory.GetCurrentDirectory(), "Builds", "MisifuAlRescate_v1");
            Directory.CreateDirectory(buildDir);
            string exePath = Path.Combine(buildDir, "MisifuAlRescate.exe");

            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            Debug.Log($"[Misifu Build] Compilando ejecutable Windows PC en: {exePath} ...");
            BuildReport report = BuildPipeline.BuildPlayer(opts);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[Misifu Build] ¡COMPILACIÓN EXITOSA! Tamaño: {report.summary.totalSize / (1024f * 1024f):0.0} MB -> {exePath}");
                EditorUtility.RevealInFinder(exePath);
            }
            else
            {
                Debug.LogError($"[Misifu Build] Error al compilar Windows PC: {report.summary.result} ({report.summary.totalErrors} errores)");
            }
        }

        #region Prefab Creators

        private static GameObject CreateStonePrefab()
        {
            GameObject go = new GameObject("PFB_Piedra");
            SafeSetTag(go, "Projectile");
            SafeSetLayer(go, "Projectile");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/Sprites/Enemies/SPR_Piedra.png");
            sr.sortingOrder = 18;
            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0.85f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.24f;
            go.AddComponent<Projectile>();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{Root}/Prefabs/Enemies/PFB_Piedra.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateEnemyPrefab<T>(string name, string spritePath, Vector2 colliderSize) where T : EnemyBase
        {
            GameObject go = new GameObject(name);
            SafeSetTag(go, "Enemy");
            SafeSetLayer(go, "Enemy");

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.freezeRotation = true;
            rb.gravityScale = 3.2f;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = colliderSize;

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(go.transform, false);
            SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            sr.sortingOrder = 8;

            T comp = go.AddComponent<T>();
            AssignSerializedObjectRef(comp, "visualRoot", visual.transform);
            AssignSerializedObjectRef(comp, "bodyRenderer", sr);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{Root}/Prefabs/Enemies/{name}.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateStreetLightPrefab()
        {
            GameObject go = new GameObject("PFB_FaroLuz2D");
            GameObject halo = new GameObject("LightHalo");
            halo.transform.SetParent(go.transform, false);
            halo.transform.localScale = Vector3.one * 5.2f;
            SpriteRenderer sr = halo.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/Sprites/Environments/SPR_FarosLuz.png");
            sr.sortingOrder = 15;
            sr.color = new Color(1f, 0.90f, 0.56f, 0.38f);

            StreetLight2D light = go.AddComponent<StreetLight2D>();
            AssignSerializedObjectRef(light, "haloRenderer", sr);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{Root}/Prefabs/Environment/PFB_FaroLuz2D.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreatePlatformPrefab(string name, string tilePath)
        {
            GameObject go = new GameObject(name);
            SafeSetTag(go, "Ground");
            SafeSetLayer(go, "Ground");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(tilePath);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(6f, 1f);
            sr.sortingOrder = 2;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(6f, 1f);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{Root}/Prefabs/Environment/{name}.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        private static GameObject CreateCollectiblePrefab(string name, string folder, string spritePath,
            CollectibleType type, int value, string cutsceneKey)
        {
            GameObject go = new GameObject(name);
            SafeSetTag(go, type == CollectibleType.Checkpoint ? "Checkpoint" : "Collectible");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            sr.sortingOrder = 12;

            if (type == CollectibleType.Checkpoint)
            {
                go.transform.localScale = new Vector3(1.15f, 1.15f, 1f);
                BoxCollider2D box = go.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(1.6f, 2.2f);
            }
            else if (type == CollectibleType.LevelStar)
            {
                go.transform.localScale = new Vector3(1.35f, 1.35f, 1f);
                CircleCollider2D col = go.AddComponent<CircleCollider2D>();
                col.isTrigger = true;
                col.radius = 0.85f;
            }
            else
            {
                CircleCollider2D col = go.AddComponent<CircleCollider2D>();
                col.isTrigger = true;
                col.radius = 0.65f;
            }

            Collectible c = go.AddComponent<Collectible>();
            c.Configure(type, value, cutsceneKey);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{folder}/{name}.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        #endregion

        #region Scene Builders — Mapas Ampliados + Estructuras Flotantes con Enemigos

        private static void BuildMainMenuScene(string scenePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.05f, 0.06f, 0.14f), 6.5f);

            GameObject menuGo = new GameObject("MainMenuUI");
            MainMenuUI ui = menuGo.AddComponent<MainMenuUI>();
            Sprite bg = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/UI/UI_Bg_MenuPrincipal.png");
            Sprite logo = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/UI/UI_Logo_MisifuAlRescate.png");
            Sprite star = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/Sprites/Props/SPR_Estrella.png");
            Sprite btnIni = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/UI/UI_Btn_Iniciar.png");
            Sprite btnNiv = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/UI/UI_Btn_Niveles.png");
            Sprite btnSal = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/UI/UI_Btn_Salir.png");
            AssignSerializedObjectRef(ui, "backgroundSprite", bg);
            if (logo != null) AssignSerializedObjectRef(ui, "logoSprite", logo);
            if (star != null) AssignSerializedObjectRef(ui, "starIconSprite", star);
            if (btnIni != null) AssignSerializedObjectRef(ui, "btnIniciarSprite", btnIni);
            if (btnNiv != null) AssignSerializedObjectRef(ui, "btnNivelesSprite", btnNiv);
            if (btnSal != null) AssignSerializedObjectRef(ui, "btnSalirSprite", btnSal);

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        /// <summary>
        /// NIVEL 1 — LA CANTERA (0 → 220 u):
        /// 28 Gatos ATR en suelo + 7 estructuras flotantes con enemigos encima,
        /// 2 plataformas móviles, huecos de Salto+Dash, 3 Checkpoints de Whiskas, 3 Corazones Extra
        /// y La Parada del Camión rumbo a la 2 de Agosto.
        /// </summary>
        private static void BuildChapter1Scene(string scenePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.58f, 0.70f, 0.85f), 7.6f);
            CreateGameplaySystems(1, "Capítulo 1 — La Cantera", "cap1_intro", 0f, 220f);
            SpawnBackgroundRow(
                $"{Root}/Art/Sprites/Environments/SPR_Bg_LaCantera.png",
                $"{Root}/Art/Sprites/Environments/SPR_SkyExt_LaCantera.png",
                -12f, 248f, 18f, 4.2f, new Color(0.10f, 0.10f, 0.12f));

            GameObject plat = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Plataforma_Cantera.prefab");
            GameObject atr = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_GatoATR.prefab");
            GameObject extraHeart = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_CorazonExtra.prefab");
            GameObject star = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_Estrella.prefab");
            GameObject cp = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Checkpoint.prefab");
            GameObject shirt = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_CamisaMadrid.prefab");
            GameObject light = LoadPrefab($"{Root}/Prefabs/Environment/PFB_FaroLuz2D.prefab");

            SpawnMisifu(new Vector3(0f, 1.5f, 0f));

            // --- SUELO PRINCIPAL SÓLIDO (CON SUBSUELO RELLENO HASTA ABAJO Y HUECOS LIBRES EN ABISMOS) ---
            PlaceSolidGround(plat, new Vector3(13f, -1.5f, 0f), 32f, 1.5f);    // -3..29
            PlaceSolidGround(plat, new Vector3(46f, -1.5f, 0f), 26f, 1.5f);    // 33..59 (hueco 4u)
            PlaceSolidGround(plat, new Vector3(79f, -1.5f, 0f), 32f, 1.5f);    // 63..95 (hueco 4u)
            PlaceSolidGround(plat, new Vector3(114f, -1.5f, 0f), 22f, 1.5f);   // 103..125 (hueco 8u -> Dash/Doble salto!)
            PlaceSolidGround(plat, new Vector3(156f, -1.5f, 0f), 24f, 1.5f);   // 144..168
            PlaceSolidGround(plat, new Vector3(204f, -1.5f, 0f), 58f, 1.5f);   // 175..233 (Oleada + Parada del Camión)

            // --- ESTRUCTURAS FLOTANTES DE OBRA (CON ENEMIGOS ARRIBA!) ---
            // Estructura Flotante 1 (x = 18..28, y = 2.6)
            PlaceFloatingIsland(plat, new Vector3(23f, 2.6f, 0f), 10f, 1.0f);
            Spawn(atr, new Vector3(21f, 4.1f, 0f));
            Spawn(atr, new Vector3(25f, 4.1f, 0f));

            // Estructura Flotante 2 (doble piso en obra, x = 40..56)
            PlaceFloatingIsland(plat, new Vector3(44f, 2.4f, 0f), 9f, 1.0f);
            PlaceFloatingIsland(plat, new Vector3(53f, 5.2f, 0f), 10f, 1.0f);
            Spawn(atr, new Vector3(44f, 3.9f, 0f));
            Spawn(atr, new Vector3(52f, 6.7f, 0f));
            Spawn(atr, new Vector3(56f, 6.7f, 0f));

            // Estructura Flotante 3 (ruta alta con Corazón Extra, x = 70..92)
            PlaceFloatingIsland(plat, new Vector3(73f, 2.8f, 0f), 9f, 1.0f);
            PlaceFloatingIsland(plat, new Vector3(85f, 5.8f, 0f), 12f, 1.0f);
            Spawn(atr, new Vector3(73f, 4.3f, 0f));
            Spawn(atr, new Vector3(83f, 7.3f, 0f));
            Spawn(atr, new Vector3(88f, 7.3f, 0f));
            Spawn(extraHeart, new Vector3(86f, 7.6f, 0f));

            // Estructura Flotante 4 + Plataforma móvil sobre abismo (x = 97..142, Salto + Dash!)
            PlaceFloatingIsland(plat, new Vector3(99f, 2.2f, 0f), 6f, 0.9f);
            PlaceMovingPlatform(plat, new Vector3(127f, 1.2f, 0f), 7f, 0.8f, new Vector2(10f, 0f), 0.55f);
            PlaceFloatingIsland(plat, new Vector3(134f, 4.8f, 0f), 10f, 1.0f);
            Spawn(atr, new Vector3(132f, 6.3f, 0f));
            Spawn(atr, new Vector3(137f, 6.3f, 0f));
            Spawn(extraHeart, new Vector3(135f, 6.6f, 0f));

            // Estructura Flotante 5 (torre de andamios x = 152..172)
            PlaceFloatingIsland(plat, new Vector3(156f, 2.8f, 0f), 10f, 1.0f);
            PlaceFloatingIsland(plat, new Vector3(167f, 5.6f, 0f), 10f, 1.0f);
            Spawn(atr, new Vector3(156f, 4.3f, 0f));
            Spawn(atr, new Vector3(166f, 7.1f, 0f));
            Spawn(atr, new Vector3(170f, 7.1f, 0f));

            // Estructura Flotante 6 (sobre la mini-oleada final x = 186..204)
            PlaceFloatingIsland(plat, new Vector3(195f, 3.6f, 0f), 12f, 1.0f);
            Spawn(atr, new Vector3(192f, 5.1f, 0f));
            Spawn(atr, new Vector3(198f, 5.1f, 0f));
            Spawn(extraHeart, new Vector3(195f, 5.4f, 0f));

            // --- ENEMIGOS EN EL SUELO (OLEADAS DINÁMICAS) ---
            float[] groundAtrs = { 14f, 20f, 38f, 45f, 51f, 69f, 76f, 84f, 90f, 110f, 118f, 149f, 158f, 183f, 189f, 195f, 201f };
            foreach (float x in groundAtrs) Spawn(atr, new Vector3(x, 0.6f, 0f));

            // Luces cálidas de atardecer en obra
            for (float x = 10f; x <= 222f; x += 28f)
            {
                GameObject l = Spawn(light, new Vector3(x, 6.6f, 0f));
                l.GetComponent<StreetLight2D>()?.Configure(new Color(1f, 0.78f, 0.48f), 1.15f, 10.5f, false);
            }

            // 3 Estrellas estratégicas del Nivel 1 (La Cantera)
            Spawn(star, new Vector3(53f, 7.0f, 0f));   // Estrella 1: arriba de la estructura de doble piso
            Spawn(star, new Vector3(135f, 7.2f, 0f));  // Estrella 2: arriba de la estructura tras la plataforma móvil
            Spawn(star, new Vector3(195f, 6.2f, 0f));  // Estrella 3: arriba de la última estructura antes de la Parada del Camión

            // 3 Checkpoints de Whiskas + agua bien distribuidos
            Spawn(cp, new Vector3(57f, 0.25f, 0f));
            Spawn(cp, new Vector3(114f, 0.25f, 0f));
            Spawn(cp, new Vector3(178f, 0.25f, 0f));

            // Parada del Camión rumbo a la 2 de Agosto (Misifú ya usa sus sprites reales desde el inicio)
            CreateBusStopAndBus(new Vector3(221f, -0.75f, 0f), finalVictory: false, requireBoss: false);

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        /// <summary>
        /// NIVEL 2 — 2 DE AGOSTO (0 → 260 u):
        /// 30+ enemigos (Gatos ATR + Cholos lanzapiedras) en calles y 9 estructuras flotantes,
        /// 4 plataformas móviles (horizontales, diagonales y elevador vertical), Ray Gun al inicio,
        /// 3 Checkpoints de Whiskas, 3 Corazones Extra y Parada del Camión hacia Tierra y Libertad.
        /// </summary>
        private static void BuildChapter2Scene(string scenePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.11f, 0.15f, 0.21f), 7.6f);
            CreateGameplaySystems(2, "Capítulo 2 — 2 de Agosto", "cap2_intro", 0f, 260f);
            SpawnBackgroundRow(
                $"{Root}/Art/Sprites/Environments/SPR_Bg_2DeAgosto.png",
                $"{Root}/Art/Sprites/Environments/SPR_SkyExt_2DeAgosto.png",
                -12f, 290f, 18f, 4.2f, new Color(0.12f, 0.13f, 0.16f));

            GameObject plat = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Plataforma_2DeAgosto.prefab");
            GameObject atr = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_GatoATR.prefab");
            GameObject cholo = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_Cholo.prefab");
            GameObject rayGun = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_RayGunPickup.prefab");
            GameObject extraHeart = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_CorazonExtra.prefab");
            GameObject star = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_Estrella.prefab");
            GameObject cp = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Checkpoint.prefab");
            GameObject light = LoadPrefab($"{Root}/Prefabs/Environment/PFB_FaroLuz2D.prefab");

            SpawnMisifu(new Vector3(0f, 1.5f, 0f));
            Spawn(rayGun, new Vector3(7.5f, 0.8f, 0f));

            // --- SUELO URBANO SÓLIDO (CON SUBSUELO RELLENO Y ABISMOS LIBRES) ---
            PlaceSolidGround(plat, new Vector3(15f, -1.5f, 0f), 36f, 1.5f);    // -3..33
            PlaceSolidGround(plat, new Vector3(54f, -1.5f, 0f), 32f, 1.5f);    // 38..70 (hueco 5u)
            PlaceSolidGround(plat, new Vector3(110f, -1.5f, 0f), 34f, 1.5f);   // 93..127
            PlaceSolidGround(plat, new Vector3(152f, -1.5f, 0f), 36f, 1.5f);   // 134..170
            PlaceSolidGround(plat, new Vector3(202f, -1.5f, 0f), 26f, 1.5f);   // 189..215
            PlaceSolidGround(plat, new Vector3(250f, -1.5f, 0f), 46f, 1.5f);   // 227..273 (Parada del Camión)

            // --- ESTRUCTURAS FLOTANTES CALLEJERAS CON CHOLOS Y GATOS ATR ---
            // Flotante 1: Puesto elevado inicial
            PlaceFloatingIsland(plat, new Vector3(23f, 2.8f, 0f), 10f, 1.0f);
            Spawn(cholo, new Vector3(24f, 4.3f, 0f));
            Spawn(atr, new Vector3(20f, 4.3f, 0f));

            // Flotante 2 y 3: Doble balcón callejero (x = 44..66)
            PlaceFloatingIsland(plat, new Vector3(47f, 3.0f, 0f), 10f, 1.0f);
            PlaceFloatingIsland(plat, new Vector3(60f, 5.8f, 0f), 11f, 1.0f);
            Spawn(cholo, new Vector3(48f, 4.5f, 0f));
            Spawn(atr, new Vector3(57f, 7.3f, 0f));
            Spawn(cholo, new Vector3(63f, 7.3f, 0f));

            // Sección aérea sobre avenida con elevador vertical + plataforma móvil horizontal (x = 72..94)
            PlaceMovingPlatform(plat, new Vector3(73f, 1.2f, 0f), 6f, 0.8f, new Vector2(12f, 0f), 0.55f);
            PlaceMovingPlatform(plat, new Vector3(71f, 3.2f, 0f), 5f, 0.8f, new Vector2(0f, 4.5f), 0.6f);
            PlaceFloatingIsland(plat, new Vector3(84f, 7.8f, 0f), 12f, 1.0f); // Azotea flotante con premio!
            Spawn(cholo, new Vector3(81f, 9.3f, 0f));
            Spawn(atr, new Vector3(87f, 9.3f, 0f));
            Spawn(extraHeart, new Vector3(84f, 9.6f, 0f));

            // Flotante 5 y 6: Fortaleza callejera de 2 pisos (x = 102..126)
            PlaceFloatingIsland(plat, new Vector3(106f, 3.0f, 0f), 10f, 1.0f);
            PlaceFloatingIsland(plat, new Vector3(119f, 5.6f, 0f), 11f, 1.0f);
            Spawn(atr, new Vector3(104f, 4.5f, 0f));
            Spawn(cholo, new Vector3(109f, 4.5f, 0f));
            Spawn(cholo, new Vector3(119f, 7.1f, 0f));

            // Flotante 7 y 8: Callejón de combate intenso (x = 144..168)
            PlaceFloatingIsland(plat, new Vector3(147f, 2.8f, 0f), 10f, 1.0f);
            PlaceFloatingIsland(plat, new Vector3(160f, 5.8f, 0f), 12f, 1.0f);
            Spawn(atr, new Vector3(146f, 4.3f, 0f));
            Spawn(cholo, new Vector3(150f, 4.3f, 0f));
            Spawn(cholo, new Vector3(158f, 7.3f, 0f));
            Spawn(atr, new Vector3(163f, 7.3f, 0f));
            Spawn(extraHeart, new Vector3(161f, 7.6f, 0f));

            // Tramo móvil aéreo x = 172..188 y x = 216..228
            PlaceMovingPlatform(plat, new Vector3(173f, 1.5f, 0f), 6f, 0.8f, new Vector2(10f, 2.0f), 0.6f);
            PlaceFloatingIsland(plat, new Vector3(202f, 3.6f, 0f), 12f, 1.0f);
            Spawn(cholo, new Vector3(199f, 5.1f, 0f));
            Spawn(cholo, new Vector3(205f, 5.1f, 0f));
            Spawn(extraHeart, new Vector3(202f, 5.4f, 0f));
            PlaceMovingPlatform(plat, new Vector3(217f, 1.2f, 0f), 6f, 0.8f, new Vector2(7f, 1.2f), 0.6f);

            // Flotante 9: Azotea final antes de la Parada del Camión
            PlaceFloatingIsland(plat, new Vector3(238f, 3.2f, 0f), 10f, 1.0f);
            Spawn(cholo, new Vector3(238f, 4.7f, 0f));

            // --- ENEMIGOS EN EL SUELO ---
            float[] groundAtrs = { 16f, 27f, 44f, 55f, 64f, 100f, 112f, 121f, 141f, 153f, 164f, 196f, 207f, 234f, 243f };
            foreach (float x in groundAtrs) Spawn(atr, new Vector3(x, 0.6f, 0f));
            float[] groundCholos = { 50f, 116f, 158f, 240f };
            foreach (float x in groundCholos) Spawn(cholo, new Vector3(x, 0.6f, 0f));

            for (float x = 10f; x <= 262f; x += 26f)
            {
                GameObject l = Spawn(light, new Vector3(x, 6.4f, 0f));
                l.GetComponent<StreetLight2D>()?.Configure(new Color(1f, 0.84f, 0.52f), 1.3f, 10f, true);
            }

            // 3 Estrellas estratégicas del Nivel 2 (2 de Agosto)
            Spawn(star, new Vector3(84f, 10.2f, 0f));  // Estrella 1: azotea flotante alta tras el elevador vertical
            Spawn(star, new Vector3(160f, 8.2f, 0f));  // Estrella 2: callejón de combate de 2 pisos
            Spawn(star, new Vector3(238f, 5.4f, 0f));  // Estrella 3: azotea final antes de la Parada del Camión

            // 3 Checkpoints de Whiskas + agua
            Spawn(cp, new Vector3(66f, 0.25f, 0f));
            Spawn(cp, new Vector3(137f, 0.25f, 0f));
            Spawn(cp, new Vector3(193f, 0.25f, 0f));

            // Parada del Camión rumbo a Tierra y Libertad
            CreateBusStopAndBus(new Vector3(260f, -0.75f, 0f), finalVictory: false, requireBoss: false);

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        /// <summary>
        /// NIVEL 3 — TIERRA Y LIBERTAD (0 → 310 u, Clímax Nocturno con Faros 2D):
        /// 35+ enemigos (Gatos ATR, Cholos y 6 Pitbulls con manoplas) en callejones y 10 estructuras flotantes,
        /// 4 plataformas móviles, 4 Checkpoints de Whiskas (el #4 obligatorio justo antes del jefe),
        /// 4 Corazones Extra, Arena dedicada del Gato Tuerca con 3 plataformas tácticas, Alexander y el Camión final.
        /// </summary>
        private static void BuildChapter3Scene(string scenePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.04f, 0.035f, 0.10f), 7.8f);
            CreateGameplaySystems(3, "Capítulo 3 — Tierra y Libertad (Noche)", "cap3_intro", 0f, 310f);
            SpawnBackgroundRow(
                $"{Root}/Art/Sprites/Environments/SPR_Bg_TierraYLibertad.png",
                $"{Root}/Art/Sprites/Environments/SPR_SkyExt_TierraYLibertad.png",
                -12f, 338f, 18f, 4.2f, new Color(0.06f, 0.05f, 0.10f));

            GameObject plat = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Plataforma_TierraLibertad.prefab");
            GameObject atr = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_GatoATR.prefab");
            GameObject cholo = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_Cholo.prefab");
            GameObject dog = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_PerroManopla.prefab");
            GameObject bossPrefab = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_GatoTuercaBoss.prefab");
            GameObject extraHeart = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_CorazonExtra.prefab");
            GameObject star = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_Estrella.prefab");
            GameObject cp = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Checkpoint.prefab");
            GameObject light = LoadPrefab($"{Root}/Prefabs/Environment/PFB_FaroLuz2D.prefab");

            SpawnMisifu(new Vector3(0f, 1.5f, 0f));

            // --- SUELO NOCTURNO SÓLIDO + ARENA DEDICADA DEL JEFE (CON SUBSUELO RELLENO Y ABISMOS LIBRES) ---
            PlaceSolidGround(plat, new Vector3(16f, -1.5f, 0f), 38f, 1.5f);    // -3..35
            PlaceSolidGround(plat, new Vector3(58f, -1.5f, 0f), 36f, 1.5f);    // 40..76 (Explanada Pitbull 1)
            PlaceSolidGround(plat, new Vector3(114f, -1.5f, 0f), 38f, 1.5f);   // 95..133 (Explanada Pitbull 2)
            PlaceSolidGround(plat, new Vector3(162f, -1.5f, 0f), 38f, 1.5f);   // 143..181 (Explanada Pitbull 3)
            PlaceSolidGround(plat, new Vector3(214f, -1.5f, 0f), 32f, 1.5f);   // 198..230 (Explanada Pitbull 4)
            PlaceSolidGround(plat, new Vector3(282f, -1.5f, 0f), 78f, 1.5f);   // 243..321 (Pre-jefe + Arena Gato Tuerca + Camión)

            // --- ESTRUCTURAS FLOTANTES NOCTURNAS CON ENEMIGOS ---
            // Flotante 1 (x = 20..32)
            PlaceFloatingIsland(plat, new Vector3(25f, 3.0f, 0f), 11f, 1.0f);
            Spawn(cholo, new Vector3(23f, 4.5f, 0f));
            Spawn(atr, new Vector3(28f, 4.5f, 0f));

            // Flotante 2 y 3 (sobre Pitbull 1, x = 48..70)
            PlaceFloatingIsland(plat, new Vector3(52f, 3.4f, 0f), 10f, 1.0f);
            PlaceFloatingIsland(plat, new Vector3(65f, 6.2f, 0f), 11f, 1.0f);
            Spawn(cholo, new Vector3(52f, 4.9f, 0f));
            Spawn(atr, new Vector3(63f, 7.7f, 0f));
            Spawn(cholo, new Vector3(68f, 7.7f, 0f));
            Spawn(extraHeart, new Vector3(65f, 8.0f, 0f));

            // Tramo aéreo con plataforma móvil + isla flotante con Pitbull custodiando Corazón (x = 78..95)
            PlaceMovingPlatform(plat, new Vector3(79f, 1.2f, 0f), 6f, 0.8f, new Vector2(10f, 0f), 0.6f);
            PlaceFloatingIsland(plat, new Vector3(88f, 4.6f, 0f), 10f, 1.0f);
            Spawn(cholo, new Vector3(88f, 6.1f, 0f));

            // Flotante 5 y 6 (doble piso nocturno x = 104..128)
            PlaceFloatingIsland(plat, new Vector3(109f, 3.2f, 0f), 12f, 1.0f);
            PlaceFloatingIsland(plat, new Vector3(122f, 6.2f, 0f), 11f, 1.0f);
            Spawn(dog, new Vector3(109f, 4.8f, 0f)); // Pitbull en estructura flotante amplia!
            Spawn(cholo, new Vector3(122f, 7.7f, 0f));
            Spawn(extraHeart, new Vector3(124f, 8.0f, 0f));

            // Tramo móvil vertical + Flotante 7 y 8 (x = 135..178)
            PlaceMovingPlatform(plat, new Vector3(136f, 1.5f, 0f), 5.5f, 0.8f, new Vector2(0f, 4.2f), 0.65f);
            PlaceFloatingIsland(plat, new Vector3(156f, 3.4f, 0f), 11f, 1.0f);
            PlaceFloatingIsland(plat, new Vector3(170f, 6.0f, 0f), 11f, 1.0f);
            Spawn(cholo, new Vector3(154f, 4.9f, 0f));
            Spawn(atr, new Vector3(159f, 4.9f, 0f));
            Spawn(cholo, new Vector3(168f, 7.5f, 0f));
            Spawn(atr, new Vector3(173f, 7.5f, 0f));
            Spawn(extraHeart, new Vector3(170f, 7.8f, 0f));

            // Tramo móvil diagonal hacia la recta final (x = 183..238)
            PlaceMovingPlatform(plat, new Vector3(184f, 1.4f, 0f), 6f, 0.8f, new Vector2(9f, 1.8f), 0.65f);
            PlaceFloatingIsland(plat, new Vector3(214f, 3.6f, 0f), 13f, 1.0f);
            Spawn(dog, new Vector3(214f, 5.2f, 0f)); // Pitbull custodiando la estructura alta!
            Spawn(cholo, new Vector3(219f, 5.2f, 0f));
            PlaceMovingPlatform(plat, new Vector3(232f, 1.0f, 0f), 6f, 0.8f, new Vector2(7f, 0f), 0.6f);

            // --- ARENA DEDICADA DEL JEFE FINAL GATO TUERCA (x = 258..304) ---
            // 3 plataformas flotantes estratégicas para esquivar el sable rojo y contraatacar
            PlaceFloatingIsland(plat, new Vector3(266f, 2.8f, 0f), 7f, 0.8f);
            PlaceFloatingIsland(plat, new Vector3(280f, 5.2f, 0f), 8f, 0.8f);
            PlaceFloatingIsland(plat, new Vector3(294f, 2.8f, 0f), 7f, 0.8f);

            // Faros de luz 2D nocturnos a lo largo de toda Tierra y Libertad
            for (float x = 8f; x <= 314f; x += 16f)
            {
                GameObject l = Spawn(light, new Vector3(x, 5.8f, 0f));
                l.GetComponent<StreetLight2D>()?.Configure(new Color(1f, 0.90f, 0.56f), 1.95f, 10.5f, true);
            }

            // --- ENEMIGOS EN EL SUELO (BALANCEADOS Y DINÁMICOS) ---
            float[] groundAtrs = { 14f, 22f, 44f, 66f, 101f, 125f, 148f, 172f, 204f, 224f };
            foreach (float x in groundAtrs) Spawn(atr, new Vector3(x, 0.6f, 0f));
            float[] groundCholos = { 30f, 118f, 165f, 220f };
            foreach (float x in groundCholos) Spawn(cholo, new Vector3(x, 0.6f, 0f));
            float[] groundDogs = { 56f, 110f, 158f, 212f }; // + 2 Pitbulls en estructuras flotantes = 6 en total!
            foreach (float x in groundDogs) Spawn(dog, new Vector3(x, 0.7f, 0f));

            // 4 Checkpoints de Whiskas + agua (el #4 obligatorio justo antes del Jefe Final!)
            Spawn(cp, new Vector3(72f, 0.25f, 0f));
            Spawn(cp, new Vector3(146f, 0.25f, 0f));
            Spawn(cp, new Vector3(201f, 0.25f, 0f));
            Spawn(cp, new Vector3(249f, 0.25f, 0f));        // Checkpoint obligatorio pre-jefe
            Spawn(extraHeart, new Vector3(254f, 0.9f, 0f)); // Corazón extra pre-jefe

            // 3 Estrellas estratégicas del Nivel 3 (Tierra y Libertad)
            Spawn(star, new Vector3(65f, 8.6f, 0f));   // Estrella 1: estructura alta sobre el Pitbull 1
            Spawn(star, new Vector3(170f, 8.4f, 0f));  // Estrella 2: estructura flotante tras el elevador vertical
            Spawn(star, new Vector3(280f, 7.2f, 0f));  // Estrella 3: plataforma central alta en la arena del Gato Tuerca

            // Jefe Final: Gato Tuerca en el centro de la arena (al vencerlo salen las escenas finales 12..15 y resultados)
            Spawn(bossPrefab, new Vector3(282f, 0.9f, 0f));

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        #endregion

        #region Scene Helpers

        private static void CreateCamera(Color bgColor, float orthoSize)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 1.8f, -10f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = orthoSize;
            cam.backgroundColor = bgColor;
            camGo.AddComponent<AudioListener>();
        }

        private static void CreateGameplaySystems(int chapter, string title, string introKey, float startX, float endX)
        {
            GameObject systems = new GameObject("LevelSystems");
            LevelManager lm = systems.AddComponent<LevelManager>();
            lm.Configure(chapter, title, introKey, startX, endX);
            HUDController hud = systems.AddComponent<HUDController>();
            Sprite starSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/Sprites/Props/SPR_Estrella.png");
            if (starSprite != null) AssignSerializedObjectRef(hud, "starIconSprite", starSprite);
            systems.AddComponent<PauseMenuUI>();
            AmbientWeatherParticles weather = systems.AddComponent<AmbientWeatherParticles>();
            weather.Configure(chapter);
            if (chapter == 1 || chapter == 2)
            {
                TutorialOverlayUI tut = systems.AddComponent<TutorialOverlayUI>();
                tut.Configure(chapter);
            }
            CutsceneCupheadUI cutscene = systems.AddComponent<CutsceneCupheadUI>();
            SerializedObject cutsceneSo = new SerializedObject(cutscene);
            if (chapter == 1 || chapter == 2)
            {
                int count = chapter == 1 ? 6 : 2;
                AssignSpriteArray(cutsceneSo, "fullscreenIntroSlides", i => $"{Root}/Art/Cutscenes/SPR_IntroCap{chapter}_{i + 1:00}.jpg", count);
            }
            else if (chapter == 3)
            {
                AssignSpriteArray(cutsceneSo, "fullscreenIntroSlides", i => $"{Root}/Art/Cutscenes/SPR_IntroCap3_{i + 1:00}.jpg", 1);
                AssignSpriteArray(cutsceneSo, "bossIntroSlides", i => $"{Root}/Art/Cutscenes/SPR_BossCap3_{i + 1:00}.jpg", 2);
                AssignSpriteArray(cutsceneSo, "victorySlides", i => $"{Root}/Art/Cutscenes/SPR_VictoryCap3_{i + 1:00}.jpg", 4);
            }
            cutsceneSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AssignSpriteArray(SerializedObject so, string propName, System.Func<int, string> pathForIndex, int maxCount)
        {
            SerializedProperty prop = so.FindProperty(propName);
            if (prop == null) return;
            System.Collections.Generic.List<Sprite> loaded = new System.Collections.Generic.List<Sprite>();
            for (int i = 0; i < maxCount; i++)
            {
                Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(pathForIndex(i));
                if (s != null) loaded.Add(s);
            }
            prop.arraySize = loaded.Count;
            for (int i = 0; i < loaded.Count; i++)
                prop.GetArrayElementAtIndex(i).objectReferenceValue = loaded[i];
        }

        private static void SpawnBackgroundRow(string spritePath, string skyExtPath, float startX, float endX, float step, float y, Color abyssColor)
        {
            Sprite bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            Sprite skySprite = AssetDatabase.LoadAssetAtPath<Sprite>(skyExtPath);
            float panelWidth = (bgSprite != null && bgSprite.bounds.size.x > 1f) ? bgSprite.bounds.size.x : step;
            float panelHeight = (bgSprite != null && bgSprite.bounds.size.y > 1f) ? bgSprite.bounds.size.y : 16.875f;
            float topSeamY = y + panelHeight * 0.5f - 0.05f;
            float bottomSeamY = y - panelHeight * 0.5f + 0.05f;

            GameObject parent = new GameObject("Backgrounds");
            for (float x = startX; x <= endX + panelWidth; x += panelWidth)
            {
                // 1) Fondo principal CraftPix de la ciudad
                GameObject bg = new GameObject($"Bg_{x:0}");
                bg.transform.SetParent(parent.transform, false);
                bg.transform.position = new Vector3(x, y, 5f);
                bg.transform.localScale = Vector3.one;
                SpriteRenderer sr = bg.AddComponent<SpriteRenderer>();
                sr.sprite = bgSprite;
                sr.sortingOrder = -20;

                // 2) Extensión superior de cielo degradado sin costuras (cubre hasta y = 36+ para plataformas altas!)
                if (skySprite != null)
                {
                    float skyScaleX = panelWidth / Mathf.Max(0.1f, skySprite.bounds.size.x);
                    float skyScaleY = 1.6f; // 16 * 1.6 = 25.6 unidades extra de cielo arriba!
                    float skyCenterY = topSeamY + (skySprite.bounds.size.y * skyScaleY) * 0.5f;

                    GameObject sky = new GameObject($"SkyExt_{x:0}");
                    sky.transform.SetParent(parent.transform, false);
                    sky.transform.position = new Vector3(x, skyCenterY, 5.1f);
                    sky.transform.localScale = new Vector3(skyScaleX + 0.01f, skyScaleY, 1f);
                    SpriteRenderer skySr = sky.AddComponent<SpriteRenderer>();
                    skySr.sprite = skySprite;
                    skySr.sortingOrder = -21;
                }

                // 3) Fondo oscuro de profundidad debajo de los abismos (sin vacío gris)
                if (skySprite != null)
                {
                    float abScaleX = panelWidth / Mathf.Max(0.1f, skySprite.bounds.size.x);
                    GameObject abyss = new GameObject($"AbyssBg_{x:0}");
                    abyss.transform.SetParent(parent.transform, false);
                    abyss.transform.position = new Vector3(x, bottomSeamY - 10f, 5.2f);
                    abyss.transform.localScale = new Vector3(abScaleX + 0.01f, 1.4f, 1f);
                    SpriteRenderer abSr = abyss.AddComponent<SpriteRenderer>();
                    abSr.sprite = skySprite;
                    abSr.color = abyssColor;
                    abSr.sortingOrder = -22;
                }
            }
        }

        private static void SpawnMisifu(Vector3 pos)
        {
            GameObject prefab = LoadPrefab($"{Root}/Prefabs/Player/PFB_Misifu.prefab");
            Spawn(prefab, pos);
        }

        /// <summary>
        /// Coloca un tramo de suelo principal con su superficie caminable intacta Y un subsuelo sólido
        /// relleno hacia abajo (16 u de profundidad) para eliminar el vacío debajo del piso.
        /// Los huecos entre tramos quedan abiertos como abismos donde el jugador puede caer.
        /// </summary>
        private static GameObject PlaceSolidGround(GameObject prefab, Vector3 pos, float width, float surfaceHeight)
        {
            GameObject top = PlacePlatform(prefab, pos, width, surfaceHeight);
            top.name = $"SueloPrincipal_{pos.x:0}";

            const float fillDepth = 16f;
            float fillCenterY = pos.y - surfaceHeight * 0.5f - fillDepth * 0.5f + 0.04f;
            GameObject fill = PlacePlatform(prefab, new Vector3(pos.x, fillCenterY, pos.z), width, fillDepth);
            fill.name = $"Subsuelo_{pos.x:0}";

            SpriteRenderer fillSr = fill.GetComponent<SpriteRenderer>();
            if (fillSr != null)
            {
                fillSr.color = new Color(0.54f, 0.55f, 0.60f, 1f);
                fillSr.sortingOrder = 1;
            }
            return top;
        }

        private static GameObject PlacePlatform(GameObject prefab, Vector3 pos, float width, float height)
        {
            GameObject go = Spawn(prefab, pos);
            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            if (sr != null) sr.size = new Vector2(width, height);
            BoxCollider2D col = go.GetComponent<BoxCollider2D>();
            if (col != null) col.size = new Vector2(width, height);
            return go;
        }

        private static GameObject PlaceFloatingIsland(GameObject prefab, Vector3 pos, float width, float height)
        {
            GameObject go = PlacePlatform(prefab, pos, width, height);
            go.name = $"EstructuraFlotante_{pos.x:0}";
            return go;
        }

        private static void PlaceMovingPlatform(GameObject prefab, Vector3 pos, float width, float height, Vector2 offset, float speed)
        {
            GameObject go = PlacePlatform(prefab, pos, width, height);
            go.name = $"PlataformaMovil_{pos.x:0}";
            MovingPlatform2D mp = go.AddComponent<MovingPlatform2D>();
            mp.Configure(offset, speed);
        }

        private static void CreateBusStopAndBus(Vector3 groundPos, bool finalVictory, bool requireBoss)
        {
            GameObject root = new GameObject("LaParadaDelCamion");
            root.transform.position = groundPos;

            GameObject shelter = new GameObject("Parada_Cobertizo");
            shelter.transform.SetParent(root.transform, false);
            shelter.transform.localPosition = new Vector3(-4.2f, 1.35f, 0f);
            shelter.transform.localScale = new Vector3(1.1f, 1.1f, 1f);
            SpriteRenderer shSr = shelter.AddComponent<SpriteRenderer>();
            shSr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/Sprites/Props/SPR_ParadaCamion.png");
            shSr.sortingOrder = 4;

            GameObject bus = new GameObject("CamionUrbano");
            bus.transform.SetParent(root.transform, false);
            bus.transform.localPosition = new Vector3(1.5f, 1.85f, 0f);
            bus.transform.localScale = new Vector3(1.25f, 1.25f, 1f);
            SpriteRenderer busSr = bus.AddComponent<SpriteRenderer>();
            busSr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/Sprites/Props/SPR_CamionUrbano.png");
            busSr.sortingOrder = 14;

            GameObject doorTrigger = new GameObject("PuertaCamion_Trigger");
            doorTrigger.transform.SetParent(bus.transform, false);
            doorTrigger.transform.localPosition = new Vector3(1.45f, -0.35f, 0f);
            BoxCollider2D col = doorTrigger.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.4f, 2.4f);

            BusStopGoal goal = doorTrigger.AddComponent<BusStopGoal>();
            goal.Configure(finalVictory, requireBoss, bus.transform);
        }

        private static GameObject LoadPrefab(string path) => AssetDatabase.LoadAssetAtPath<GameObject>(path);

        private static GameObject Spawn(GameObject prefab, Vector3 pos)
        {
            if (prefab == null) return new GameObject("MissingPrefab");
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            inst.transform.position = pos;
            return inst;
        }

        private static void AssignSerializedObjectRef(Object target, string propName, Object value)
        {
            if (target == null) return;
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(propName);
            if (prop != null)
            {
                prop.objectReferenceValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SafeSetTag(GameObject go, string tag)
        {
            try { go.tag = tag; } catch (UnityException) { }
        }

        private static void SafeSetLayer(GameObject go, string layerName)
        {
            int layer = LayerMask.NameToLayer(layerName);
            if (layer >= 0) go.layer = layer;
        }

        #endregion
    }
}
#endif
