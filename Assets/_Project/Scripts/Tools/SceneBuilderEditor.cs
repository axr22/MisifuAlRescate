#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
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
    /// Construye automáticamente todos los Prefabs de enemigos, entorno y coleccionables,
    /// ensambla las 4 escenas completas (SCN_00_MainMenu, SCN_01_LaCantera, SCN_02_2DeAgosto,
    /// SCN_03_TierraYLibertad) y las registra en Build Settings.
    /// </summary>
    public static class SceneBuilderEditor
    {
        private const string Root = "Assets/_Project";

        [MenuItem("Tools/Misifu al Rescate/5. Crear Todos los Prefabs (Enemigos, Entorno, Coleccionables)")]
        public static void CreateAllRemainingPrefabs()
        {
            ProjectSetupEditor.GenerateInitialAssets();
            ProjectSetupEditor.CreatePlayerPrefabs();
            // Si el usuario tiene los sprites reales de Misifú, re-aplica el Animator y los sprites reales a PFB_Misifu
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

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Misifu Setup] Todos los prefabs de Enemigos, Entorno y Coleccionables fueron creados en Assets/_Project/Prefabs/.");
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

            EditorSceneManager.OpenScene(s0, OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
            Debug.Log("[Misifu Setup] Las 4 escenas (SCN_00_MainMenu a SCN_03_TierraYLibertad) fueron creadas y agregadas a Build Settings.");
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
            rb.gravityScale = 1.4f;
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
            halo.transform.localScale = Vector3.one * 4.5f;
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
                box.size = new Vector2(1.4f, 2.2f);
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

        #region Scene Builders

        private static void BuildMainMenuScene(string scenePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.05f, 0.06f, 0.14f));

            GameObject menuGo = new GameObject("MainMenuUI");
            MainMenuUI ui = menuGo.AddComponent<MainMenuUI>();
            Sprite bg = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/UI/UI_Bg_MenuPrincipal.png");
            AssignSerializedObjectRef(ui, "backgroundSprite", bg);

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void BuildChapter1Scene(string scenePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.32f, 0.42f, 0.68f));
            CreateGameplaySystems(1, "Capítulo 1 — La Cantera", "cap1_intro", 0f, 88f);
            SpawnBackgroundRow($"{Root}/Art/Sprites/Environments/SPR_Bg_LaCantera.png", -8f, 102f, 16f, 2.5f);

            GameObject plat = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Plataforma_Cantera.prefab");
            GameObject atr = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_GatoATR.prefab");
            GameObject extraHeart = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_CorazonExtra.prefab");
            GameObject coin = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_PuntosItem.prefab");
            GameObject cp = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Checkpoint.prefab");
            GameObject shirt = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_CamisaMadrid.prefab");
            GameObject light = LoadPrefab($"{Root}/Prefabs/Environment/PFB_FaroLuz2D.prefab");

            SpawnMisifu(new Vector3(0f, 1.5f, 0f));

            // Suelo base de obra con huecos y andamios escalonados
            PlacePlatform(plat, new Vector3(10f, -1.5f, 0f), 26f, 1.5f);
            PlacePlatform(plat, new Vector3(32f, -1.5f, 0f), 14f, 1.5f);
            PlacePlatform(plat, new Vector3(53f, -1.5f, 0f), 22f, 1.5f);
            PlacePlatform(plat, new Vector3(79f, -1.5f, 0f), 24f, 1.5f);

            // Andamios elevados de construcción
            PlacePlatform(plat, new Vector3(14f, 1.4f, 0f), 5f, 0.7f);
            PlacePlatform(plat, new Vector3(24f, 2.8f, 0f), 6f, 0.7f);
            PlacePlatform(plat, new Vector3(44f, 1.6f, 0f), 5f, 0.7f);
            PlacePlatform(plat, new Vector3(60f, 2.2f, 0f), 6f, 0.7f);
            PlacePlatform(plat, new Vector3(72f, 3.2f, 0f), 5f, 0.7f);

            // Iluminación cálida de atardecer en obra
            for (float x = 8f; x <= 84f; x += 24f)
            {
                GameObject l = Spawn(light, new Vector3(x, 5.2f, 0f));
                l.GetComponent<StreetLight2D>()?.Configure(new Color(1f, 0.78f, 0.48f), 1.1f, 9f, false);
            }

            // Enemigos tutorial: Gatos de ATR
            float[] atrXs = { 16f, 31f, 36f, 50f, 58f, 70f, 78f };
            foreach (float x in atrXs) Spawn(atr, new Vector3(x, 0.5f, 0f));

            // Coleccionables, Checkpoint y Camisa del Real Madrid al cierre
            float[] coinXs = { 8f, 14f, 24f, 34f, 44f, 55f, 60f, 72f, 82f };
            for (int i = 0; i < coinXs.Length; i++)
                Spawn(coin, new Vector3(coinXs[i], (i % 2 == 0) ? 1.0f : 3.8f, 0f));

            // Vidas recolectables y 1 Checkpoint (sobre de Whiskas + agua) exactamente a la mitad de La Cantera
            Spawn(extraHeart, new Vector3(24f, 4.0f, 0f));
            Spawn(extraHeart, new Vector3(60f, 3.4f, 0f));
            Spawn(cp, new Vector3(44f, 0.25f, 0f));
            Spawn(shirt, new Vector3(84f, 0.6f, 0f));
            CreatePortal(new Vector3(88f, 0.8f, 0f), false, false, "", $"{Root}/Art/Sprites/Props/SPR_Coleccionable.png");

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void BuildChapter2Scene(string scenePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.24f, 0.20f, 0.38f));
            CreateGameplaySystems(2, "Capítulo 2 — 2 de Agosto", "cap2_intro", 0f, 110f);
            SpawnBackgroundRow($"{Root}/Art/Sprites/Environments/SPR_Bg_2DeAgosto.png", -8f, 124f, 16f, 2.5f);

            GameObject plat = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Plataforma_2DeAgosto.prefab");
            GameObject atr = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_GatoATR.prefab");
            GameObject cholo = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_Cholo.prefab");
            GameObject rayGun = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_RayGunPickup.prefab");
            GameObject extraHeart = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_CorazonExtra.prefab");
            GameObject coin = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_PuntosItem.prefab");
            GameObject cp = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Checkpoint.prefab");
            GameObject light = LoadPrefab($"{Root}/Prefabs/Environment/PFB_FaroLuz2D.prefab");

            SpawnMisifu(new Vector3(0f, 1.5f, 0f));
            // Misifu encuentra la Ray Gun al inicio del barrio 2 de Agosto
            Spawn(rayGun, new Vector3(6.5f, 0.7f, 0f));

            // Calles y techos de puestos (vibra Tepito)
            PlacePlatform(plat, new Vector3(12f, -1.5f, 0f), 30f, 1.5f);
            PlacePlatform(plat, new Vector3(44f, -1.5f, 0f), 28f, 1.5f);
            PlacePlatform(plat, new Vector3(77f, -1.5f, 0f), 30f, 1.5f);
            PlacePlatform(plat, new Vector3(104f, -1.5f, 0f), 20f, 1.5f);

            // Techos de puestos y balcones
            PlacePlatform(plat, new Vector3(18f, 1.8f, 0f), 6f, 0.7f);
            PlacePlatform(plat, new Vector3(31f, 2.6f, 0f), 5f, 0.7f);
            PlacePlatform(plat, new Vector3(48f, 2.0f, 0f), 7f, 0.7f);
            PlacePlatform(plat, new Vector3(64f, 3.0f, 0f), 5f, 0.7f);
            PlacePlatform(plat, new Vector3(82f, 2.2f, 0f), 7f, 0.7f);
            PlacePlatform(plat, new Vector3(95f, 2.8f, 0f), 6f, 0.7f);

            for (float x = 10f; x <= 106f; x += 22f)
            {
                GameObject l = Spawn(light, new Vector3(x, 5.0f, 0f));
                l.GetComponent<StreetLight2D>()?.Configure(new Color(1f, 0.84f, 0.52f), 1.3f, 8.5f, true);
            }

            // Enemigos: combinación de Gatos de ATR y Cholos lanzando piedras
            Spawn(atr, new Vector3(15f, 0.5f, 0f));
            Spawn(cholo, new Vector3(24f, 0.5f, 0f));
            Spawn(atr, new Vector3(38f, 0.5f, 0f));
            Spawn(cholo, new Vector3(49f, 3.3f, 0f));
            Spawn(atr, new Vector3(56f, 0.5f, 0f));
            Spawn(cholo, new Vector3(70f, 0.5f, 0f));
            Spawn(atr, new Vector3(79f, 0.5f, 0f));
            Spawn(cholo, new Vector3(88f, 0.5f, 0f));
            Spawn(cholo, new Vector3(96f, 4.1f, 0f));
            Spawn(atr, new Vector3(101f, 0.5f, 0f));

            for (float x = 12f; x <= 102f; x += 10f)
                Spawn(coin, new Vector3(x, ((int)x % 20 == 0) ? 3.8f : 1.0f, 0f));

            // Vidas recolectables y 1 Checkpoint (sobre de Whiskas + agua) exactamente a la mitad de 2 de Agosto
            Spawn(extraHeart, new Vector3(31f, 3.8f, 0f));
            Spawn(extraHeart, new Vector3(82f, 3.4f, 0f));
            Spawn(cp, new Vector3(55f, 0.25f, 0f));
            CreatePortal(new Vector3(109f, 0.8f, 0f), false, false, "", $"{Root}/Art/Sprites/Props/SPR_Coleccionable.png");

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void BuildChapter3Scene(string scenePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.03f, 0.04f, 0.09f));
            CreateGameplaySystems(3, "Capítulo 3 — Tierra y Libertad (Noche)", "cap3_intro", 0f, 134f);
            SpawnBackgroundRow($"{Root}/Art/Sprites/Environments/SPR_Bg_TierraYLibertad.png", -8f, 152f, 16f, 2.5f);

            GameObject plat = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Plataforma_TierraLibertad.prefab");
            GameObject atr = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_GatoATR.prefab");
            GameObject cholo = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_Cholo.prefab");
            GameObject dog = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_PerroManopla.prefab");
            GameObject bossPrefab = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_GatoTuercaBoss.prefab");
            GameObject extraHeart = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_CorazonExtra.prefab");
            GameObject coin = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_PuntosItem.prefab");
            GameObject cp = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Checkpoint.prefab");
            GameObject light = LoadPrefab($"{Root}/Prefabs/Environment/PFB_FaroLuz2D.prefab");

            SpawnMisifu(new Vector3(0f, 1.5f, 0f));

            // Tramo largo nocturno + Arena del Jefe Final (x = 110..140)
            PlacePlatform(plat, new Vector3(14f, -1.5f, 0f), 34f, 1.5f);
            PlacePlatform(plat, new Vector3(50f, -1.5f, 0f), 32f, 1.5f);
            PlacePlatform(plat, new Vector3(86f, -1.5f, 0f), 34f, 1.5f);
            PlacePlatform(plat, new Vector3(124f, -1.5f, 0f), 38f, 1.5f); // Arena de Gato Tuerca

            // Plataformas tácticas nocturnas
            PlacePlatform(plat, new Vector3(22f, 2.0f, 0f), 6f, 0.7f);
            PlacePlatform(plat, new Vector3(40f, 2.8f, 0f), 5f, 0.7f);
            PlacePlatform(plat, new Vector3(60f, 2.2f, 0f), 6f, 0.7f);
            PlacePlatform(plat, new Vector3(78f, 3.0f, 0f), 6f, 0.7f);
            PlacePlatform(plat, new Vector3(96f, 2.2f, 0f), 6f, 0.7f);
            PlacePlatform(plat, new Vector3(119f, 2.4f, 0f), 5f, 0.7f);
            PlacePlatform(plat, new Vector3(131f, 2.4f, 0f), 5f, 0.7f);

            // Faros de luz nocturnos 2D contrastando la oscuridad de Tierra y Libertad
            for (float x = 6f; x <= 138f; x += 14f)
            {
                GameObject l = Spawn(light, new Vector3(x, 4.4f, 0f));
                l.GetComponent<StreetLight2D>()?.Configure(new Color(1f, 0.90f, 0.56f), 1.8f, 8f, true);
            }

            // Enemigos del Capítulo 3: Gatos de ATR, Cholos y Perros con manoplas
            Spawn(atr, new Vector3(16f, 0.5f, 0f));
            Spawn(cholo, new Vector3(24f, 3.3f, 0f));
            Spawn(dog, new Vector3(36f, 0.6f, 0f));
            Spawn(atr, new Vector3(48f, 0.5f, 0f));
            Spawn(cholo, new Vector3(58f, 0.5f, 0f));
            Spawn(dog, new Vector3(70f, 0.6f, 0f));
            Spawn(cholo, new Vector3(79f, 4.3f, 0f));
            Spawn(atr, new Vector3(88f, 0.5f, 0f));
            Spawn(dog, new Vector3(98f, 0.6f, 0f));

            // Corazones extra repartidos para equilibrar el alto daño de Perros con manoplas y el jefe
            Spawn(extraHeart, new Vector3(22f, 3.2f, 0f));
            Spawn(extraHeart, new Vector3(60f, 3.4f, 0f));
            Spawn(extraHeart, new Vector3(104f, 0.9f, 0f));

            for (float x = 10f; x <= 100f; x += 12f)
                Spawn(coin, new Vector3(x, 1.1f, 0f));

            // 1 Checkpoint (sobre de Whiskas + agua) en la mitad de Tierra y Libertad (sobre suelo firme)
            Spawn(cp, new Vector3(64f, 0.25f, 0f));

            // Jefe Final: Gato Tuerca + Alexander esperando ser rescatado al fondo de la arena
            Spawn(bossPrefab, new Vector3(128f, 0.8f, 0f));
            CreatePortal(new Vector3(138f, 0.9f, 0f), true, true, "", $"{Root}/Art/Sprites/Props/SPR_Alexander.png");

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        #endregion

        #region Scene Helpers

        private static void CreateCamera(Color bgColor)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 1.4f, -10f);
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6.2f;
            cam.backgroundColor = bgColor;
            camGo.AddComponent<AudioListener>();
        }

        private static void CreateGameplaySystems(int chapter, string title, string introKey, float startX, float endX)
        {
            GameObject systems = new GameObject("LevelSystems");
            LevelManager lm = systems.AddComponent<LevelManager>();
            lm.Configure(chapter, title, introKey, startX, endX);
            systems.AddComponent<HUDController>();
            systems.AddComponent<PauseMenuUI>();
            systems.AddComponent<CutsceneCupheadUI>();
        }

        private static void SpawnBackgroundRow(string spritePath, float startX, float endX, float step, float y)
        {
            Sprite bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            GameObject parent = new GameObject("Backgrounds");
            for (float x = startX; x <= endX; x += step)
            {
                GameObject bg = new GameObject($"Bg_{x:0}");
                bg.transform.SetParent(parent.transform, false);
                bg.transform.position = new Vector3(x, y, 5f);
                bg.transform.localScale = new Vector3(1.1f, 1.75f, 1f);
                SpriteRenderer sr = bg.AddComponent<SpriteRenderer>();
                sr.sprite = bgSprite;
                sr.sortingOrder = -20;
            }
        }

        private static void SpawnMisifu(Vector3 pos)
        {
            GameObject prefab = LoadPrefab($"{Root}/Prefabs/Player/PFB_Misifu.prefab");
            Spawn(prefab, pos);
        }

        private static void PlacePlatform(GameObject prefab, Vector3 pos, float width, float height)
        {
            GameObject go = Spawn(prefab, pos);
            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            if (sr != null) sr.size = new Vector2(width, height);
            BoxCollider2D col = go.GetComponent<BoxCollider2D>();
            if (col != null) col.size = new Vector2(width, height);
        }

        private static void CreatePortal(Vector3 pos, bool isAlexander, bool requireBoss, string cutsceneKey, string spritePath)
        {
            GameObject go = new GameObject(isAlexander ? "Alexander_Rescate" : "LevelPortal");
            go.transform.position = pos;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            sr.sortingOrder = 11;
            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.6f, 2.2f);
            LevelPortal portal = go.AddComponent<LevelPortal>();
            portal.Configure(isAlexander, requireBoss, cutsceneKey);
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
