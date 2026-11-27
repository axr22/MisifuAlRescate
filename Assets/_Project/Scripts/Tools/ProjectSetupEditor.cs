#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MisifuAlRescate.Tools
{
    /// <summary>
    /// Script de editor para crear automáticamente toda la estructura de carpetas en Assets/_Project/,
    /// generar sprites, tilesets, fondos, paneles narrativos estilo Cuphead, clips de animación,
    /// música/SFX en formato WAV y configurar Tags/Layers del proyecto "Misifu al rescate".
    /// </summary>
    public static class ProjectSetupEditor
    {
        private const string ProjectRoot = "Assets/_Project";

        private static readonly string[] RequiredFolders =
        {
            "Assets/_Project",
            "Assets/_Project/Art",
            "Assets/_Project/Art/Sprites",
            "Assets/_Project/Art/Sprites/Player",
            "Assets/_Project/Art/Sprites/Enemies",
            "Assets/_Project/Art/Sprites/Environments",
            "Assets/_Project/Art/Sprites/Props",
            "Assets/_Project/Art/Sprites/Cutscenes",
            "Assets/_Project/Art/Tilesets",
            "Assets/_Project/Art/UI",
            "Assets/_Project/Animations",
            "Assets/_Project/Animations/Player",
            "Assets/_Project/Animations/Enemies",
            "Assets/_Project/Animations/Cutscenes",
            "Assets/_Project/Audio",
            "Assets/_Project/Audio/Music",
            "Assets/_Project/Audio/SFX",
            "Assets/_Project/Prefabs",
            "Assets/_Project/Prefabs/Player",
            "Assets/_Project/Prefabs/Enemies",
            "Assets/_Project/Prefabs/Environment",
            "Assets/_Project/Prefabs/Collectibles",
            "Assets/_Project/Scenes",
            "Assets/_Project/Scripts",
            "Assets/_Project/Scripts/Core",
            "Assets/_Project/Scripts/Player",
            "Assets/_Project/Scripts/Enemies",
            "Assets/_Project/Scripts/Combat",
            "Assets/_Project/Scripts/Environment",
            "Assets/_Project/Scripts/UI",
            "Assets/_Project/Scripts/Tools"
        };

        [MenuItem("Tools/Misifu al Rescate/1. Crear Estructura de Carpetas")]
        public static void CreateProjectFolders()
        {
            foreach (string folder in RequiredFolders)
            {
                EnsureFolderExists(folder);
            }

            AssetDatabase.Refresh();
            Debug.Log("[Misifu Setup] Estructura de carpetas creada correctamente en Assets/_Project/.");
        }

        [MenuItem("Tools/Misifu al Rescate/2. Generar Assets Iniciales (Sprites, Tiles, Audio, Animaciones)")]
        public static void GenerateInitialAssets()
        {
            CreateProjectFolders();
            GenerateAllSprites();
            GenerateAllAudio();
            GenerateAllAnimationClips();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Misifu Setup] Todos los assets iniciales (SPR_, TIL_, UI_, BGM_, SFX_, ANM_) fueron generados y ordenados.");
        }

        [MenuItem("Tools/Misifu al Rescate/3. Configurar Todo Automaticamente (Estructura + Assets + Tags + Prefabs + 4 Escenas)")]
        public static void SetupEverything()
        {
            CreateProjectFolders();
            ConfigureTagsAndLayers();
            GenerateInitialAssets();
            SceneBuilderEditor.BuildAllScenes();
            Debug.Log("[Misifu Setup] Proyecto 'Misifu al rescate' inicializado al 100% (carpetas, assets, prefabs y las 4 escenas).");
        }

        [MenuItem("Tools/Misifu al Rescate/4. Crear Prefabs de Misifu (PFB_Misifu, PFB_TroncoDash, PFB_RayGunBullet)")]
        public static void CreatePlayerPrefabs()
        {
            CreateProjectFolders();
            ConfigureTagsAndLayers();

            string spritesDir = $"{ProjectRoot}/Art/Sprites/Player";
            if (AssetDatabase.LoadAssetAtPath<Sprite>($"{spritesDir}/SPR_Misifu_Base.png") == null ||
                AssetDatabase.LoadAssetAtPath<Sprite>($"{spritesDir}/SPR_RayGunBullet.png") == null)
            {
                GenerateInitialAssets();
            }

            Sprite sprBase = AssetDatabase.LoadAssetAtPath<Sprite>($"{spritesDir}/SPR_Misifu_Base.png");
            Sprite sprMadrid = AssetDatabase.LoadAssetAtPath<Sprite>($"{spritesDir}/SPR_Misifu_Madrid.png");
            Sprite sprDaytona = AssetDatabase.LoadAssetAtPath<Sprite>($"{spritesDir}/SPR_Daytona.png");
            Sprite sprSaber = AssetDatabase.LoadAssetAtPath<Sprite>($"{spritesDir}/SPR_SableLaser.png");
            Sprite sprRayGun = AssetDatabase.LoadAssetAtPath<Sprite>($"{spritesDir}/SPR_RayGun.png");
            Sprite sprTronco = AssetDatabase.LoadAssetAtPath<Sprite>($"{spritesDir}/SPR_TroncoDash.png");
            Sprite sprBullet = AssetDatabase.LoadAssetAtPath<Sprite>($"{spritesDir}/SPR_RayGunBullet.png");

            string prefabDir = $"{ProjectRoot}/Prefabs/Player";

            // --- PFB_TroncoDash ---
            GameObject tronco = new GameObject("PFB_TroncoDash");
            SpriteRenderer troncoSr = tronco.AddComponent<SpriteRenderer>();
            troncoSr.sprite = sprTronco;
            troncoSr.sortingOrder = 9;
            tronco.AddComponent<Player.TroncoDecoy>();
            GameObject troncoPrefab = SavePrefab(tronco, $"{prefabDir}/PFB_TroncoDash.prefab");

            // --- PFB_RayGunBullet ---
            GameObject bullet = new GameObject("PFB_RayGunBullet");
            SafeSetTag(bullet, "Projectile");
            SafeSetLayer(bullet, "Projectile");
            SpriteRenderer bulletSr = bullet.AddComponent<SpriteRenderer>();
            bulletSr.sprite = sprBullet;
            bulletSr.sortingOrder = 20;
            Rigidbody2D bulletRb = bullet.AddComponent<Rigidbody2D>();
            bulletRb.gravityScale = 0f;
            bulletRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            bulletRb.interpolation = RigidbodyInterpolation2D.Interpolate;
            CircleCollider2D bulletCol = bullet.AddComponent<CircleCollider2D>();
            bulletCol.isTrigger = true;
            bulletCol.radius = 0.18f;
            bullet.AddComponent<Combat.Projectile>();
            GameObject bulletPrefab = SavePrefab(bullet, $"{prefabDir}/PFB_RayGunBullet.prefab");

            // --- PFB_Misifu ---
            GameObject misifu = new GameObject("PFB_Misifu");
            misifu.tag = "Player";
            SafeSetLayer(misifu, "Player");

            Rigidbody2D rb = misifu.AddComponent<Rigidbody2D>();
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.gravityScale = 3.5f;

            CapsuleCollider2D capsule = misifu.AddComponent<CapsuleCollider2D>();
            capsule.size = new Vector2(0.9f, 1.7f);
            capsule.offset = new Vector2(0f, -0.1f);

            PhysicsMaterial2D noFriction = CreateOrLoadNoFrictionMaterial();
            capsule.sharedMaterial = noFriction;

            GameObject visual = CreateChild(misifu.transform, "Visual", Vector3.zero);
            SpriteRenderer bodySr = visual.AddComponent<SpriteRenderer>();
            bodySr.sprite = sprBase;
            bodySr.sortingOrder = 10;

            GameObject daytona = CreateChild(visual.transform, "Daytona", new Vector3(0.5f, -0.28f, 0f));
            daytona.transform.localScale = Vector3.one * 0.3f;
            SpriteRenderer daytonaSr = daytona.AddComponent<SpriteRenderer>();
            daytonaSr.sprite = sprDaytona;
            daytonaSr.sortingOrder = 12;

            GameObject saberPivot = CreateChild(visual.transform, "SaberPivot", new Vector3(0.45f, -0.25f, 0f));
            GameObject saber = CreateChild(saberPivot.transform, "Saber", new Vector3(0.75f, 0f, 0f));
            SpriteRenderer saberSr = saber.AddComponent<SpriteRenderer>();
            saberSr.sprite = sprSaber;
            saberSr.sortingOrder = 11;

            GameObject rayGun = CreateChild(visual.transform, "RayGun", new Vector3(0.3f, -0.1f, 0f));
            rayGun.transform.localScale = Vector3.one * 0.55f;
            SpriteRenderer rayGunSr = rayGun.AddComponent<SpriteRenderer>();
            rayGunSr.sprite = sprRayGun;
            rayGunSr.sortingOrder = 13;
            GameObject muzzle = CreateChild(rayGun.transform, "Muzzle", new Vector3(0.8f, 0f, 0f));

            GameObject attackPoint = CreateChild(visual.transform, "AttackPoint", new Vector3(1.1f, 0f, 0f));
            GameObject groundCheck = CreateChild(misifu.transform, "GroundCheck", new Vector3(0f, -0.95f, 0f));

            Player.PlayerMisifu player = misifu.AddComponent<Player.PlayerMisifu>();
            Player.MeleeWeapon melee = misifu.AddComponent<Player.MeleeWeapon>();
            Player.RangedWeapon ranged = misifu.AddComponent<Player.RangedWeapon>();
            Player.DashAbility dash = misifu.AddComponent<Player.DashAbility>();

            SerializedObject soPlayer = new SerializedObject(player);
            soPlayer.FindProperty("visualRoot").objectReferenceValue = visual.transform;
            soPlayer.FindProperty("bodyRenderer").objectReferenceValue = bodySr;
            soPlayer.FindProperty("baseSprite").objectReferenceValue = sprBase;
            soPlayer.FindProperty("madridSprite").objectReferenceValue = sprMadrid;
            soPlayer.FindProperty("daytonaRenderer").objectReferenceValue = daytonaSr;
            soPlayer.FindProperty("groundCheck").objectReferenceValue = groundCheck.transform;
            // Todo cuenta como suelo excepto Misifu, enemigos y proyectiles (funciona aunque el nivel use Default o Ground)
            soPlayer.FindProperty("groundLayer").intValue =
                Physics2D.AllLayers & ~LayerMask.GetMask("Player", "Enemy", "Projectile", "Ignore Raycast");
            soPlayer.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject soMelee = new SerializedObject(melee);
            soMelee.FindProperty("saberPivot").objectReferenceValue = saberPivot.transform;
            soMelee.FindProperty("saberRenderer").objectReferenceValue = saberSr;
            soMelee.FindProperty("attackPoint").objectReferenceValue = attackPoint.transform;
            soMelee.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject soRanged = new SerializedObject(ranged);
            soRanged.FindProperty("rayGunRenderer").objectReferenceValue = rayGunSr;
            soRanged.FindProperty("muzzle").objectReferenceValue = muzzle.transform;
            soRanged.FindProperty("projectilePrefab").objectReferenceValue = bulletPrefab.GetComponent<Combat.Projectile>();
            soRanged.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject soDash = new SerializedObject(dash);
            soDash.FindProperty("troncoPrefab").objectReferenceValue = troncoPrefab.GetComponent<Player.TroncoDecoy>();
            soDash.ApplyModifiedPropertiesWithoutUndo();

            SavePrefab(misifu, $"{prefabDir}/PFB_Misifu.prefab");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Misifu Setup] Prefabs PFB_Misifu, PFB_TroncoDash y PFB_RayGunBullet creados en Prefabs/Player/.");
        }

        #region Prefab Helpers

        private static GameObject CreateChild(Transform parent, string name, Vector3 localPosition)
        {
            GameObject child = new GameObject(name);
            child.transform.SetParent(parent, false);
            child.transform.localPosition = localPosition;
            return child;
        }

        private static GameObject SavePrefab(GameObject instance, string assetPath)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, assetPath);
            Object.DestroyImmediate(instance);
            return prefab;
        }

        private static PhysicsMaterial2D CreateOrLoadNoFrictionMaterial()
        {
            // Sin fricción para que Misifu no se pegue a las paredes al saltar contra ellas
            string path = $"{ProjectRoot}/Prefabs/Player/PHM_Misifu_SinFriccion.physicsMaterial2D";
            PhysicsMaterial2D mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
            if (mat != null) return mat;
            mat = new PhysicsMaterial2D("PHM_Misifu_SinFriccion") { friction = 0f, bounciness = 0f };
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        private static void SafeSetTag(GameObject go, string tag)
        {
            try { go.tag = tag; }
            catch (UnityException) { Debug.LogWarning($"[Misifu Setup] El tag '{tag}' no existe; ejecuta el paso 3."); }
        }

        private static void SafeSetLayer(GameObject go, string layerName)
        {
            int layer = LayerMask.NameToLayer(layerName);
            if (layer >= 0) go.layer = layer;
        }

        #endregion

        #region Folder & Tag/Layer Setup

        private static void EnsureFolderExists(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath)) return;

            string parent = Path.GetDirectoryName(assetPath)?.Replace("\\", "/");
            string name = Path.GetFileName(assetPath);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                EnsureFolderExists(parent);

            if (!string.IsNullOrEmpty(parent))
                AssetDatabase.CreateFolder(parent, name);
        }

        private static void ConfigureTagsAndLayers()
        {
            Object[] asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (asset == null || asset.Length == 0) return;

            SerializedObject tagManager = new SerializedObject(asset[0]);
            SerializedProperty tagsProp = tagManager.FindProperty("tags");
            SerializedProperty layersProp = tagManager.FindProperty("layers");

            string[] requiredTags = { "Enemy", "Projectile", "Collectible", "Ground", "Checkpoint" };
            foreach (string tag in requiredTags)
                AddTagIfMissing(tagsProp, tag);

            string[] requiredLayers = { "Ground", "Player", "Enemy", "Projectile" };
            foreach (string layer in requiredLayers)
                AddLayerIfMissing(layersProp, layer);

            tagManager.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
        }

        private static void AddTagIfMissing(SerializedProperty tagsProp, string tagName)
        {
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tagName)
                    return;
            }
            int idx = tagsProp.arraySize;
            tagsProp.InsertArrayElementAtIndex(idx);
            tagsProp.GetArrayElementAtIndex(idx).stringValue = tagName;
        }

        private static void AddLayerIfMissing(SerializedProperty layersProp, string layerName)
        {
            for (int i = 0; i < layersProp.arraySize; i++)
            {
                if (layersProp.GetArrayElementAtIndex(i).stringValue == layerName)
                    return;
            }
            for (int i = 8; i < layersProp.arraySize; i++)
            {
                SerializedProperty sp = layersProp.GetArrayElementAtIndex(i);
                if (string.IsNullOrEmpty(sp.stringValue))
                {
                    sp.stringValue = layerName;
                    return;
                }
            }
        }

        #endregion

        #region Sprite & Tileset Generation

        private static void GenerateAllSprites()
        {
            // Player
            SaveSprite(ProceduralAssetBuilder.CreateMisifuTexture(false), $"{ProjectRoot}/Art/Sprites/Player/SPR_Misifu_Base.png", 32f, FilterMode.Point);
            SaveSprite(ProceduralAssetBuilder.CreateMisifuTexture(true), $"{ProjectRoot}/Art/Sprites/Player/SPR_Misifu_Madrid.png", 32f, FilterMode.Point);
            SaveSprite(ProceduralAssetBuilder.CreateDaytonaWatchTexture(), $"{ProjectRoot}/Art/Sprites/Player/SPR_Daytona.png", 32f, FilterMode.Point);
            SaveSprite(ProceduralAssetBuilder.CreateLightsaberTexture(false), $"{ProjectRoot}/Art/Sprites/Player/SPR_SableLaser.png", 32f, FilterMode.Point);
            SaveSprite(ProceduralAssetBuilder.CreateRayGunTexture(), $"{ProjectRoot}/Art/Sprites/Player/SPR_RayGun.png", 32f, FilterMode.Point);
            SaveSprite(ProceduralAssetBuilder.CreateTroncoDashTexture(), $"{ProjectRoot}/Art/Sprites/Player/SPR_TroncoDash.png", 32f, FilterMode.Point);
            if (!IsHighResExternalAsset($"{ProjectRoot}/Art/Sprites/Player/SPR_RayGunBullet.png", 4000))
                SaveSprite(ProceduralAssetBuilder.CreateRayGunBulletTexture(), $"{ProjectRoot}/Art/Sprites/Player/SPR_RayGunBullet.png", 32f, FilterMode.Bilinear);

            // Enemies (conserva sprites reales si ya existen)
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), $"{ProjectRoot}/Art/Sprites/Enemies/SPR_GatoATR_Walk_01.png")))
                SaveSprite(ProceduralAssetBuilder.CreateGatoAtrTexture(), $"{ProjectRoot}/Art/Sprites/Enemies/SPR_GatoATR.png", 32f, FilterMode.Point);
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), $"{ProjectRoot}/Art/Sprites/Enemies/SPR_Cholo_Idle.png")))
            {
                SaveSprite(ProceduralAssetBuilder.CreateCholoTexture(), $"{ProjectRoot}/Art/Sprites/Enemies/SPR_Cholo.png", 32f, FilterMode.Point);
                SaveSprite(ProceduralAssetBuilder.CreatePiedraTexture(), $"{ProjectRoot}/Art/Sprites/Enemies/SPR_Piedra.png", 32f, FilterMode.Point);
            }
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), $"{ProjectRoot}/Art/Sprites/Enemies/SPR_PerroManopla_Walk_01.png")))
                SaveSprite(ProceduralAssetBuilder.CreatePerroManoplaTexture(), $"{ProjectRoot}/Art/Sprites/Enemies/SPR_PerroManopla.png", 32f, FilterMode.Point);
            if (!File.Exists(Path.Combine(Directory.GetCurrentDirectory(), $"{ProjectRoot}/Art/Sprites/Enemies/SPR_GatoTuerca_Walk_01.png")))
                SaveSprite(ProceduralAssetBuilder.CreateGatoTuercaBossTexture(), $"{ProjectRoot}/Art/Sprites/Enemies/SPR_GatoTuerca_Barca.png", 32f, FilterMode.Point);
            SaveSprite(ProceduralAssetBuilder.CreateLightsaberTexture(true), $"{ProjectRoot}/Art/Sprites/Enemies/SPR_SableRojo.png", 32f, FilterMode.Point);

            // Environments (conserva los fondos CraftPix reales de alta resolución si ya existen)
            if (!IsHighResExternalAsset($"{ProjectRoot}/Art/Sprites/Environments/SPR_Bg_LaCantera.png"))
                SaveSprite(ProceduralAssetBuilder.CreateBackgroundTexture(1), $"{ProjectRoot}/Art/Sprites/Environments/SPR_Bg_LaCantera.png", 32f, FilterMode.Bilinear);
            if (!IsHighResExternalAsset($"{ProjectRoot}/Art/Sprites/Environments/SPR_Bg_2DeAgosto.png"))
                SaveSprite(ProceduralAssetBuilder.CreateBackgroundTexture(2), $"{ProjectRoot}/Art/Sprites/Environments/SPR_Bg_2DeAgosto.png", 32f, FilterMode.Bilinear);
            if (!IsHighResExternalAsset($"{ProjectRoot}/Art/Sprites/Environments/SPR_Bg_TierraYLibertad.png"))
                SaveSprite(ProceduralAssetBuilder.CreateBackgroundTexture(3), $"{ProjectRoot}/Art/Sprites/Environments/SPR_Bg_TierraYLibertad.png", 32f, FilterMode.Bilinear);
            SaveSprite(ProceduralAssetBuilder.CreateLightHaloTexture(), $"{ProjectRoot}/Art/Sprites/Environments/SPR_FarosLuz.png", 32f, FilterMode.Bilinear);

            // Props
            SaveSprite(ProceduralAssetBuilder.CreateHeartTexture(), $"{ProjectRoot}/Art/Sprites/Props/SPR_Corazon.png", 32f, FilterMode.Point);
            SaveSprite(ProceduralAssetBuilder.CreateCollectibleTexture(), $"{ProjectRoot}/Art/Sprites/Props/SPR_Coleccionable.png", 32f, FilterMode.Point);
            SaveSprite(ProceduralAssetBuilder.CreateCheckpointFlagTexture(), $"{ProjectRoot}/Art/Sprites/Props/SPR_Checkpoint.png", 32f, FilterMode.Point);
            SaveSprite(ProceduralAssetBuilder.CreateBusStopShelterTexture(), $"{ProjectRoot}/Art/Sprites/Props/SPR_ParadaCamion.png", 32f, FilterMode.Point);
            SaveSprite(ProceduralAssetBuilder.CreateUrbanBusTexture(), $"{ProjectRoot}/Art/Sprites/Props/SPR_CamionUrbano.png", 32f, FilterMode.Point);
            SaveSprite(ProceduralAssetBuilder.CreateAlexanderTexture(), $"{ProjectRoot}/Art/Sprites/Props/SPR_Alexander.png", 32f, FilterMode.Point);

            // Cutscenes (Viñetas estilo Cuphead)
            SaveSprite(ProceduralAssetBuilder.CreateCutscenePanelTexture(new Color(0.86f, 0.56f, 0.36f), ProceduralAssetBuilder.MisifuFur, ProceduralAssetBuilder.BarcaBlue),
                $"{ProjectRoot}/Art/Sprites/Cutscenes/SPR_Cut_Cap1_AvisoTuerca.png", 32f, FilterMode.Bilinear);
            SaveSprite(ProceduralAssetBuilder.CreateCutscenePanelTexture(new Color(0.24f, 0.34f, 0.62f), ProceduralAssetBuilder.MadridWhite, ProceduralAssetBuilder.MadridGold),
                $"{ProjectRoot}/Art/Sprites/Cutscenes/SPR_Cut_Cap1_CamisaMadrid.png", 32f, FilterMode.Bilinear);
            SaveSprite(ProceduralAssetBuilder.CreateCutscenePanelTexture(new Color(0.54f, 0.24f, 0.32f), ProceduralAssetBuilder.RayGunRed, ProceduralAssetBuilder.RayGunGreen),
                $"{ProjectRoot}/Art/Sprites/Cutscenes/SPR_Cut_Cap2_RayGun.png", 32f, FilterMode.Bilinear);
            SaveSprite(ProceduralAssetBuilder.CreateCutscenePanelTexture(new Color(0.26f, 0.28f, 0.40f), ProceduralAssetBuilder.AtrAmber, ProceduralAssetBuilder.MisifuFur),
                $"{ProjectRoot}/Art/Sprites/Cutscenes/SPR_Cut_Cap2_PistaCholo.png", 32f, FilterMode.Bilinear);
            SaveSprite(ProceduralAssetBuilder.CreateCutscenePanelTexture(new Color(0.10f, 0.10f, 0.20f), ProceduralAssetBuilder.SaberCyanGlow, ProceduralAssetBuilder.SaberRedGlow),
                $"{ProjectRoot}/Art/Sprites/Cutscenes/SPR_Cut_Cap3_TraicionTuerca.png", 32f, FilterMode.Bilinear);
            SaveSprite(ProceduralAssetBuilder.CreateCutscenePanelTexture(new Color(0.20f, 0.44f, 0.58f), ProceduralAssetBuilder.MisifuFur, ProceduralAssetBuilder.MadridGold),
                $"{ProjectRoot}/Art/Sprites/Cutscenes/SPR_Cut_Cap3_RescateAlexander.png", 32f, FilterMode.Bilinear);

            // Tilesets (conserva tiles CraftPix reales si ya existen)
            if (!IsHighResExternalAsset($"{ProjectRoot}/Art/Tilesets/TIL_LaCantera_Obra.png", 4000))
                SaveSprite(ProceduralAssetBuilder.CreateTilesetTexture(1), $"{ProjectRoot}/Art/Tilesets/TIL_LaCantera_Obra.png", 64f, FilterMode.Point);
            if (!IsHighResExternalAsset($"{ProjectRoot}/Art/Tilesets/TIL_2DeAgosto_Calle.png", 4000))
                SaveSprite(ProceduralAssetBuilder.CreateTilesetTexture(2), $"{ProjectRoot}/Art/Tilesets/TIL_2DeAgosto_Calle.png", 64f, FilterMode.Point);
            if (!IsHighResExternalAsset($"{ProjectRoot}/Art/Tilesets/TIL_TierraYLibertad_Noche.png", 4000))
                SaveSprite(ProceduralAssetBuilder.CreateTilesetTexture(3), $"{ProjectRoot}/Art/Tilesets/TIL_TierraYLibertad_Noche.png", 64f, FilterMode.Point);

            // UI
            if (!IsHighResExternalAsset($"{ProjectRoot}/Art/UI/UI_Bg_MenuPrincipal.png"))
                SaveSprite(ProceduralAssetBuilder.CreateMainMenuBgTexture(), $"{ProjectRoot}/Art/UI/UI_Bg_MenuPrincipal.png", 32f, FilterMode.Bilinear);
            SaveSprite(ProceduralAssetBuilder.CreateHeartTexture(), $"{ProjectRoot}/Art/UI/UI_Icono_Vida.png", 32f, FilterMode.Point);
            SaveSprite(ProceduralAssetBuilder.CreateRayGunTexture(), $"{ProjectRoot}/Art/UI/UI_Icono_RayGun.png", 32f, FilterMode.Point);
            SaveSprite(ProceduralAssetBuilder.CreateMapFrameTexture(), $"{ProjectRoot}/Art/UI/UI_Mapa_Marco.png", 32f, FilterMode.Point);
            SaveSprite(ProceduralAssetBuilder.CreatePs5ControllerTexture(), $"{ProjectRoot}/Art/UI/UI_Control_PS5.png", 32f, FilterMode.Bilinear);
        }

        private static bool IsHighResExternalAsset(string assetPath, long minBytes = 25000)
        {
            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), assetPath);
            return File.Exists(fullPath) && new FileInfo(fullPath).Length >= minBytes;
        }

        private static void SaveSprite(Texture2D texture, string assetPath, float pixelsPerUnit, FilterMode filterMode)
        {
            byte[] png = texture.EncodeToPNG();
            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), assetPath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            File.WriteAllBytes(fullPath, png);
            Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = pixelsPerUnit;
                importer.filterMode = filterMode;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
        }

        #endregion

        #region Audio Generation

        private static void GenerateAllAudio()
        {
            // Música por capítulo (loops cortos sintetizados)
            SaveWav(ProceduralAssetBuilder.CreateMusicClip("BGM_Menu", new[] { 261.6f, 329.6f, 392f, 523.2f, 440f, 392f, 329.6f, 392f }, 118f, 8f, 0.35f),
                $"{ProjectRoot}/Audio/Music/BGM_Menu.wav");
            SaveWav(ProceduralAssetBuilder.CreateMusicClip("BGM_Cap1_Cantera", new[] { 293.7f, 349.2f, 440f, 392f, 349.2f, 329.6f, 293.7f, 220f }, 126f, 8f, 0.40f),
                $"{ProjectRoot}/Audio/Music/BGM_Cap1_Cantera.wav");
            SaveWav(ProceduralAssetBuilder.CreateMusicClip("BGM_Cap2_2DeAgosto", new[] { 220f, 261.6f, 293.7f, 311.1f, 293.7f, 261.6f, 196f, 220f }, 134f, 8f, 0.65f),
                $"{ProjectRoot}/Audio/Music/BGM_Cap2_2DeAgosto.wav");
            SaveWav(ProceduralAssetBuilder.CreateMusicClip("BGM_Cap3_TierraLibertad", new[] { 196f, 207.7f, 246.9f, 233.1f, 196f, 174.6f, 185f, 196f }, 110f, 8f, 0.55f),
                $"{ProjectRoot}/Audio/Music/BGM_Cap3_TierraLibertad.wav");
            SaveWav(ProceduralAssetBuilder.CreateMusicClip("BGM_Boss_GatoTuerca", new[] { 220f, 233.1f, 293.7f, 329.6f, 349.2f, 329.6f, 293.7f, 233.1f }, 156f, 8f, 0.85f),
                $"{ProjectRoot}/Audio/Music/BGM_Boss_GatoTuerca.wav");

            // SFX de acciones y combate
            SaveWav(ProceduralAssetBuilder.CreateSfxClip("SFX_SableSlash", "slash"), $"{ProjectRoot}/Audio/SFX/SFX_SableSlash.wav");
            SaveWav(ProceduralAssetBuilder.CreateSfxClip("SFX_RayGun", "raygun"), $"{ProjectRoot}/Audio/SFX/SFX_RayGun.wav");
            SaveWav(ProceduralAssetBuilder.CreateSfxClip("SFX_DashTronco", "dash"), $"{ProjectRoot}/Audio/SFX/SFX_DashTronco.wav");
            SaveWav(ProceduralAssetBuilder.CreateSfxClip("SFX_Piedra", "stone"), $"{ProjectRoot}/Audio/SFX/SFX_Piedra.wav");
            SaveWav(ProceduralAssetBuilder.CreateSfxClip("SFX_Manopla", "manopla"), $"{ProjectRoot}/Audio/SFX/SFX_Manopla.wav");
            SaveWav(ProceduralAssetBuilder.CreateSfxClip("SFX_Pickup", "pickup"), $"{ProjectRoot}/Audio/SFX/SFX_Pickup.wav");
            SaveWav(ProceduralAssetBuilder.CreateSfxClip("SFX_Damage", "damage"), $"{ProjectRoot}/Audio/SFX/SFX_Damage.wav");
        }

        private static void SaveWav(AudioClip clip, string assetPath)
        {
            byte[] wav = ProceduralAssetBuilder.EncodeClipToWavBytes(clip);
            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), assetPath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            File.WriteAllBytes(fullPath, wav);
            Object.DestroyImmediate(clip);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        }

        #endregion

        #region AnimationClip Generation

        private static void GenerateAllAnimationClips()
        {
            // Animaciones de Misifu (squash & stretch ágil estilo Rayman)
            CreateSquashAnim($"{ProjectRoot}/Animations/Player/ANM_Misifu_Idle.anim", true, 0.8f, 1.04f, 0.96f, 0.03f);
            CreateSquashAnim($"{ProjectRoot}/Animations/Player/ANM_Misifu_Run.anim", true, 0.32f, 1.12f, 0.90f, 0.10f);
            CreateSquashAnim($"{ProjectRoot}/Animations/Player/ANM_Misifu_Jump.anim", false, 0.25f, 0.85f, 1.22f, 0.08f);
            CreateSlashAnim($"{ProjectRoot}/Animations/Player/ANM_Misifu_Slash.anim", 0.20f, -18f, 22f);
            CreateSquashAnim($"{ProjectRoot}/Animations/Player/ANM_Misifu_Shoot.anim", false, 0.16f, 0.90f, 1.08f, 0.02f);
            CreateSquashAnim($"{ProjectRoot}/Animations/Player/ANM_Misifu_Dash.anim", false, 0.18f, 1.35f, 0.72f, 0f);

            // Animaciones de Enemigos
            CreateSquashAnim($"{ProjectRoot}/Animations/Enemies/ANM_GatoATR_Walk.anim", true, 0.45f, 1.08f, 0.93f, 0.06f);
            CreateSlashAnim($"{ProjectRoot}/Animations/Enemies/ANM_GatoATR_Attack.anim", 0.28f, -14f, 20f);
            CreateSquashAnim($"{ProjectRoot}/Animations/Enemies/ANM_Cholo_Idle.anim", true, 0.9f, 1.03f, 0.97f, 0.02f);
            CreateSlashAnim($"{ProjectRoot}/Animations/Enemies/ANM_Cholo_Throw.anim", 0.35f, -20f, 26f);
            CreateSquashAnim($"{ProjectRoot}/Animations/Enemies/ANM_PerroManopla_Walk.anim", true, 0.65f, 1.08f, 0.92f, 0.05f);
            CreateSlashAnim($"{ProjectRoot}/Animations/Enemies/ANM_PerroManopla_Smash.anim", 0.45f, -24f, 30f);
            CreateSquashAnim($"{ProjectRoot}/Animations/Enemies/ANM_GatoTuerca_Idle.anim", true, 0.7f, 1.05f, 0.96f, 0.04f);
            CreateSlashAnim($"{ProjectRoot}/Animations/Enemies/ANM_GatoTuerca_Slash.anim", 0.26f, -25f, 28f);

            // Animaciones narrativas estilo Cuphead
            CreateSquashAnim($"{ProjectRoot}/Animations/Cutscenes/ANM_CupheadPanel_Bounce.anim", true, 1.2f, 1.03f, 0.98f, 0.04f);
            CreateSlashAnim($"{ProjectRoot}/Animations/Cutscenes/ANM_CupheadPanel_Shake.anim", 0.30f, -4f, 4f);
        }

        private static void CreateSquashAnim(string assetPath, bool loop, float duration, float peakScaleX, float peakScaleY, float bobY)
        {
            AnimationClip clip = new AnimationClip { frameRate = 30f };
            float half = duration * 0.5f;

            AnimationCurve scaleX = new AnimationCurve(
                new Keyframe(0f, 1f),
                new Keyframe(half, peakScaleX),
                new Keyframe(duration, 1f));
            AnimationCurve scaleY = new AnimationCurve(
                new Keyframe(0f, 1f),
                new Keyframe(half, peakScaleY),
                new Keyframe(duration, 1f));
            AnimationCurve posY = new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(half, bobY),
                new Keyframe(duration, 0f));

            clip.SetCurve("", typeof(Transform), "localScale.x", scaleX);
            clip.SetCurve("", typeof(Transform), "localScale.y", scaleY);
            clip.SetCurve("", typeof(Transform), "localPosition.y", posY);

            if (loop)
            {
                AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
                settings.loopTime = true;
                AnimationUtility.SetAnimationClipSettings(clip, settings);
            }

            SaveAnimationClip(clip, assetPath);
        }

        private static void CreateSlashAnim(string assetPath, float duration, float windupAngle, float followThroughAngle)
        {
            AnimationClip clip = new AnimationClip { frameRate = 30f };
            AnimationCurve rotZ = new AnimationCurve(
                new Keyframe(0f, 0f),
                new Keyframe(duration * 0.35f, windupAngle),
                new Keyframe(duration * 0.70f, followThroughAngle),
                new Keyframe(duration, 0f));
            AnimationCurve scaleX = new AnimationCurve(
                new Keyframe(0f, 1f),
                new Keyframe(duration * 0.65f, 1.18f),
                new Keyframe(duration, 1f));

            clip.SetCurve("", typeof(Transform), "localEulerAnglesRaw.z", rotZ);
            clip.SetCurve("", typeof(Transform), "localScale.x", scaleX);
            SaveAnimationClip(clip, assetPath);
        }

        private static void SaveAnimationClip(AnimationClip clip, string assetPath)
        {
            if (AssetDatabase.LoadAssetAtPath<AnimationClip>(assetPath) != null)
                AssetDatabase.DeleteAsset(assetPath);
            AssetDatabase.CreateAsset(clip, assetPath);
        }

        #endregion
    }
}
#endif
