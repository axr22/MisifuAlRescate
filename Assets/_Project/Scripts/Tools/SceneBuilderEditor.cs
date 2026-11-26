#if UNITY_EDITOR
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
    /// Construye todos los Prefabs y ensambla las 4 escenas completas de "Misifú al rescate"
    /// con diseño de niveles ampliado al doble de longitud y verticalidad, plataformas móviles,
    /// múltiples checkpoints proporcionales, cámara épica y la meta "La Parada del Camión".
    /// </summary>
    public static class SceneBuilderEditor
    {
        private const string Root = "Assets/_Project";

        [MenuItem("Tools/Misifu al Rescate/5. Crear Todos los Prefabs (Enemigos, Entorno, Coleccionables)")]
        public static void CreateAllRemainingPrefabs()
        {
            ProjectSetupEditor.GenerateInitialAssets();
            ProjectSetupEditor.CreatePlayerPrefabs();

            // Si existen las hojas reales de Misifú, re-aplica el Animator y el PPU calibrado sin romper nada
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
            Debug.Log("[Misifu Setup] Las 4 escenas ampliadas (con Parada del Camión, plataformas móviles y checkpoints) fueron creadas y agregadas a Build Settings.");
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

        #region Scene Builders (Doble Longitud, Verticalidad y Parada del Camión)

        private static void BuildMainMenuScene(string scenePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.05f, 0.06f, 0.14f), 6.5f);

            GameObject menuGo = new GameObject("MainMenuUI");
            MainMenuUI ui = menuGo.AddComponent<MainMenuUI>();
            Sprite bg = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/UI/UI_Bg_MenuPrincipal.png");
            AssignSerializedObjectRef(ui, "backgroundSprite", bg);

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        /// <summary>
        /// NIVEL 1 — LA CANTERA (0 → 180 u, doble de extenso):
        /// Tramo 1: Saltos amplios y tutorial de combo x3 contra Gatos ATR.
        /// Tramo 2: Rutas alta (andamios + Corazón Extra) y baja (combate) + Checkpoint #1.
        /// Tramo 3: Huecos largos (7.5–8.5 u) escalonados para lucir Salto + Dash + Checkpoint #2.
        /// Tramo 4: Mini-oleada entretenida de Gatos ATR, Camisa Real Madrid y Parada del Camión.
        /// </summary>
        private static void BuildChapter1Scene(string scenePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.32f, 0.42f, 0.68f), 7.4f);
            CreateGameplaySystems(1, "Capítulo 1 — La Cantera", "cap1_intro", 0f, 180f);
            SpawnBackgroundRow($"{Root}/Art/Sprites/Environments/SPR_Bg_LaCantera.png", -12f, 206f, 18f, 3.8f);

            GameObject plat = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Plataforma_Cantera.prefab");
            GameObject atr = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_GatoATR.prefab");
            GameObject extraHeart = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_CorazonExtra.prefab");
            GameObject coin = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_PuntosItem.prefab");
            GameObject cp = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Checkpoint.prefab");
            GameObject shirt = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_CamisaMadrid.prefab");
            GameObject light = LoadPrefab($"{Root}/Prefabs/Environment/PFB_FaroLuz2D.prefab");

            SpawnMisifu(new Vector3(0f, 1.5f, 0f));

            // --- TRAMO 1 (0..48): Introducción ágil en obra negra ---
            PlacePlatform(plat, new Vector3(11f, -1.5f, 0f), 28f, 1.5f);    // -3..25
            PlacePlatform(plat, new Vector3(38.5f, -1.5f, 0f), 19f, 1.5f);  // 29..48 (hueco 4u)
            PlacePlatform(plat, new Vector3(14f, 1.8f, 0f), 6f, 0.7f);
            PlacePlatform(plat, new Vector3(26.5f, 2.8f, 0f), 5f, 0.7f);

            // --- TRAMO 2 (48..96): Bifurcación vertical (andamios altos vs combate bajo) ---
            PlacePlatform(plat, new Vector3(68f, -1.5f, 0f), 32f, 1.5f);    // 52..84 (hueco 4u)
            PlacePlatform(plat, new Vector3(92f, -1.5f, 0f), 10f, 1.5f);    // 87..97 (hueco 3u)
            // Ruta alta de obra (recompensa: Corazón Extra + monedas)
            PlacePlatform(plat, new Vector3(58f, 2.2f, 0f), 6f, 0.7f);
            PlacePlatform(plat, new Vector3(68f, 4.6f, 0f), 7f, 0.7f);
            PlacePlatform(plat, new Vector3(79f, 6.6f, 0f), 7f, 0.7f);      // Corazón extra arriba
            PlacePlatform(plat, new Vector3(88f, 3.8f, 0f), 6f, 0.7f);

            // --- TRAMO 3 (97..142): Sección Salto + Dash con huecos amplios (7.5–8.5 u) ---
            PlacePlatform(plat, new Vector3(106f, -0.5f, 0f), 10f, 1.2f);   // 101..111 (hueco 4u)
            PlacePlatform(plat, new Vector3(122f, 1.2f, 0f), 7f, 0.8f);     // 118.5..125.5 (hueco 7.5u -> Salto + Dash!)
            PlacePlatform(plat, new Vector3(136f, 2.8f, 0f), 7f, 0.8f);     // 132.5..139.5 (hueco 7.0u -> Salto + Dash!)
            // Plataforma de seguridad inferior opcional
            PlacePlatform(plat, new Vector3(129f, -1.5f, 0f), 8f, 1.2f);

            // --- TRAMO 4 (142..192): Mini-oleada en explanada + Camisa Real Madrid + Parada del Camión ---
            PlacePlatform(plat, new Vector3(167f, -1.5f, 0f), 50f, 1.5f);   // 142..192
            PlacePlatform(plat, new Vector3(153f, 2.4f, 0f), 6f, 0.7f);
            PlacePlatform(plat, new Vector3(163f, 4.4f, 0f), 6f, 0.7f);

            // Iluminación cálida de atardecer
            for (float x = 10f; x <= 180f; x += 28f)
            {
                GameObject l = Spawn(light, new Vector3(x, 6.2f, 0f));
                l.GetComponent<StreetLight2D>()?.Configure(new Color(1f, 0.78f, 0.48f), 1.15f, 10f, false);
            }

            // Gatos ATR progresivos + mini-oleada final (x = 148..166)
            float[] atrXs = { 16f, 22f, 35f, 42f, 62f, 70f, 77f, 92f, 108f, 148f, 154f, 159f, 164f };
            foreach (float x in atrXs) Spawn(atr, new Vector3(x, 0.6f, 0f));

            // Monedas guiando arcos de salto y recompensando rutas altas
            float[] coinXs = { 8f, 14f, 26.5f, 38f, 58f, 68f, 78f, 88f, 114f, 122f, 129f, 136f, 153f, 163f };
            float[] coinYs = { 1.0f, 3.0f, 4.0f, 1.0f, 3.4f, 5.8f, 7.8f, 5.0f, 2.4f, 2.6f, 1.0f, 4.2f, 3.6f, 5.6f };
            for (int i = 0; i < coinXs.Length; i++) Spawn(coin, new Vector3(coinXs[i], coinYs[i], 0f));

            // Corazones estratégicos y 2 Checkpoints de Whiskas + agua
            Spawn(extraHeart, new Vector3(79f, 7.8f, 0f));
            Spawn(extraHeart, new Vector3(136f, 4.2f, 0f));
            Spawn(cp, new Vector3(56f, 0.25f, 0f));
            Spawn(cp, new Vector3(105f, 1.0f, 0f));

            // Premio del capítulo + Parada del Camión rumbo a 2 de Agosto
            Spawn(shirt, new Vector3(170f, 0.8f, 0f));
            CreateBusStopAndBus(new Vector3(181f, -0.75f, 0f), finalVictory: false, requireBoss: false);

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        /// <summary>
        /// NIVEL 2 — 2 DE AGOSTO (0 → 220 u, doble de extenso, verticalidad y plataformas móviles):
        /// Tramo 1: Ray Gun al inicio + primer dúo Gato ATR / Cholo en balcón.
        /// Tramo 2: Azoteas altas, plataformas móviles horizontales/verticales y Corazón Extra en ruta alta + Checkpoint #1.
        /// Tramo 3: Callejón táctico de dos pisos (recarga Ray Gun abajo, dispara a Cholos arriba) + Checkpoint #2.
        /// Tramo 4: Carrera dinámica por techos con plataformas móviles + Checkpoint #3 + Parada del Camión.
        /// </summary>
        private static void BuildChapter2Scene(string scenePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.24f, 0.20f, 0.38f), 7.4f);
            CreateGameplaySystems(2, "Capítulo 2 — 2 de Agosto", "cap2_intro", 0f, 220f);
            SpawnBackgroundRow($"{Root}/Art/Sprites/Environments/SPR_Bg_2DeAgosto.png", -12f, 246f, 18f, 3.8f);

            GameObject plat = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Plataforma_2DeAgosto.prefab");
            GameObject atr = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_GatoATR.prefab");
            GameObject cholo = LoadPrefab($"{Root}/Prefabs/Enemies/PFB_Cholo.prefab");
            GameObject rayGun = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_RayGunPickup.prefab");
            GameObject extraHeart = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_CorazonExtra.prefab");
            GameObject coin = LoadPrefab($"{Root}/Prefabs/Collectibles/PFB_PuntosItem.prefab");
            GameObject cp = LoadPrefab($"{Root}/Prefabs/Environment/PFB_Checkpoint.prefab");
            GameObject light = LoadPrefab($"{Root}/Prefabs/Environment/PFB_FaroLuz2D.prefab");

            SpawnMisifu(new Vector3(0f, 1.5f, 0f));
            Spawn(rayGun, new Vector3(7.5f, 0.8f, 0f));

            // --- TRAMO 1 (0..56): Calle urbana densa + primeros balcones ---
            PlacePlatform(plat, new Vector3(13f, -1.5f, 0f), 32f, 1.5f);    // -3..29
            PlacePlatform(plat, new Vector3(45f, -1.5f, 0f), 24f, 1.5f);    // 33..57 (hueco 4u)
            PlacePlatform(plat, new Vector3(22f, 2.4f, 0f), 7f, 0.7f);      // Balcón Cholo 1
            PlacePlatform(plat, new Vector3(42f, 3.2f, 0f), 7f, 0.7f);      // Balcón Cholo 2

            // --- TRAMO 2 (57..118): Verticalidad + Plataformas móviles + Ruta alta con Corazón Extra ---
            PlacePlatform(plat, new Vector3(70f, -1.5f, 0f), 20f, 1.5f);    // 60..80 (Checkpoint #1)
            PlaceMovingPlatform(plat, new Vector3(84f, 0.8f, 0f), 6f, 0.7f, new Vector2(8f, 0f), 0.55f);
            PlacePlatform(plat, new Vector3(106f, -1.5f, 0f), 20f, 1.5f);   // 96..116
            // Azoteas altas (riesgo/recompensa)
            PlacePlatform(plat, new Vector3(68f, 2.6f, 0f), 6f, 0.7f);
            PlaceMovingPlatform(plat, new Vector3(76f, 3.2f, 0f), 5f, 0.7f, new Vector2(0f, 4.2f), 0.6f); // Elevador vertical!
            PlacePlatform(plat, new Vector3(88f, 7.6f, 0f), 9f, 0.7f);      // Azotea alta con Corazón Extra
            PlacePlatform(plat, new Vector3(104f, 4.2f, 0f), 7f, 0.7f);     // Balcón Cholo

            // --- TRAMO 3 (116..168): Callejón de combate táctico de 2 pisos ---
            PlacePlatform(plat, new Vector3(134f, -1.5f, 0f), 28f, 1.5f);   // 120..148 (Checkpoint #2)
            PlacePlatform(plat, new Vector3(160f, -1.5f, 0f), 18f, 1.5f);   // 151..169
            PlacePlatform(plat, new Vector3(130f, 2.8f, 0f), 7f, 0.7f);
            PlacePlatform(plat, new Vector3(142f, 5.2f, 0f), 8f, 0.7f);     // Balcón alto con Cholo + Corazón
            PlacePlatform(plat, new Vector3(158f, 3.0f, 0f), 7f, 0.7f);

            // --- TRAMO 4 (169..232): Carrera por techos con plataformas móviles + Parada del Camión ---
            PlacePlatform(plat, new Vector3(178f, -1.5f, 0f), 14f, 1.5f);   // 171..185 (Checkpoint #3)
            PlaceMovingPlatform(plat, new Vector3(188f, 1.2f, 0f), 6f, 0.7f, new Vector2(7.5f, 1.5f), 0.6f);
            PlacePlatform(plat, new Vector3(215f, -1.5f, 0f), 34f, 1.5f);   // 198..232 (Parada del Camión)
            PlacePlatform(plat, new Vector3(204f, 2.8f, 0f), 6f, 0.7f);

            for (float x = 10f; x <= 222f; x += 26f)
            {
                GameObject l = Spawn(light, new Vector3(x, 6.2f, 0f));
                l.GetComponent<StreetLight2D>()?.Configure(new Color(1f, 0.84f, 0.52f), 1.3f, 9.5f, true);
            }

            // Enemigos tácticos: Gatos ATR abajo (para recargar Ray Gun) + Cholos arriba en balcones
            Spawn(atr, new Vector3(18f, 0.6f, 0f));
            Spawn(cholo, new Vector3(23f, 3.8f, 0f));
            Spawn(atr, new Vector3(39f, 0.6f, 0f));
            Spawn(cholo, new Vector3(43f, 4.6f, 0f));
            Spawn(atr, new Vector3(72f, 0.6f, 0f));
            Spawn(cholo, new Vector3(105f, 5.6f, 0f));
            Spawn(atr, new Vector3(108f, 0.6f, 0f));
            Spawn(atr, new Vector3(128f, 0.6f, 0f));
            Spawn(atr, new Vector3(138f, 0.6f, 0f));
            Spawn(cholo, new Vector3(131f, 4.2f, 0f));
            Spawn(cholo, new Vector3(143f, 6.6f, 0f));
            Spawn(atr, new Vector3(156f, 0.6f, 0f));
            Spawn(cholo, new Vector3(159f, 4.4f, 0f));
            Spawn(cholo, new Vector3(205f, 4.2f, 0f));
            Spawn(atr, new Vector3(208f, 0.6f, 0f));

            // Corazones estratégicos en zonas altas + 3 Checkpoints de Whiskas + agua
            Spawn(extraHeart, new Vector3(88f, 8.9f, 0f));
            Spawn(extraHeart, new Vector3(142f, 6.6f, 0f));
            Spawn(cp, new Vector3(64f, 0.25f, 0f));
            Spawn(cp, new Vector3(124f, 0.25f, 0f));
            Spawn(cp, new Vector3(176f, 0.25f, 0f));

            for (float x = 14f; x <= 204f; x += 14f)
                Spawn(coin, new Vector3(x, ((int)x % 28 == 0) ? 4.4f : 1.2f, 0f));

            // Parada del Camión rumbo a Tierra y Libertad
            CreateBusStopAndBus(new Vector3(220f, -0.75f, 0f), finalVictory: false, requireBoss: false);

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        /// <summary>
        /// NIVEL 3 — TIERRA Y LIBERTAD (0 → 270 u, clímax nocturno épico con faros 2D):
        /// Tramo 1: Noche con faros de luz 2D, Gatos ATR, Cholos y primer Pitbull con manoplas en zona amplia.
        /// Tramo 2: Emboscada nocturna + ruta vertical + plataforma móvil + Checkpoint #1.
        /// Tramo 3: Gran ascenso exigente pero justo con Pitbulls y Cholos + Checkpoint #2.
        /// Tramo 4: Checkpoint #3 obligatorio pre-jefe + Corazón Extra + Arena amplia del Gato Tuerca (3 plataformas)
        ///          + Alexander y el Camión de regreso a casa desbloqueados al vencer al jefe.
        /// </summary>
        private static void BuildChapter3Scene(string scenePath)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(new Color(0.03f, 0.04f, 0.09f), 7.6f);
            CreateGameplaySystems(3, "Capítulo 3 — Tierra y Libertad (Noche)", "cap3_intro", 0f, 270f);
            SpawnBackgroundRow($"{Root}/Art/Sprites/Environments/SPR_Bg_TierraYLibertad.png", -12f, 298f, 18f, 3.8f);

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

            // --- TRAMO 1 (0..68): Entrada nocturna y primer Pitbull en zona amplia ---
            PlacePlatform(plat, new Vector3(15f, -1.5f, 0f), 36f, 1.5f);    // -3..33
            PlacePlatform(plat, new Vector3(52f, -1.5f, 0f), 30f, 1.5f);    // 37..67 (hueco 4u, zona amplia para Pitbull)
            PlacePlatform(plat, new Vector3(24f, 2.8f, 0f), 7f, 0.7f);
            PlacePlatform(plat, new Vector3(50f, 3.2f, 0f), 7f, 0.7f);

            // --- TRAMO 2 (67..136): Emboscada nocturna + verticalidad + plataforma móvil ---
            PlacePlatform(plat, new Vector3(82f, -1.5f, 0f), 22f, 1.5f);    // 71..93 (Checkpoint #1)
            PlaceMovingPlatform(plat, new Vector3(96f, 1.0f, 0f), 6f, 0.7f, new Vector2(8.5f, 0f), 0.6f);
            PlacePlatform(plat, new Vector3(123f, -1.5f, 0f), 26f, 1.5f);   // 110..136
            PlacePlatform(plat, new Vector3(84f, 3.0f, 0f), 6f, 0.7f);
            PlacePlatform(plat, new Vector3(96f, 5.6f, 0f), 7f, 0.7f);      // Ruta alta con Corazón Extra
            PlacePlatform(plat, new Vector3(122f, 3.0f, 0f), 7f, 0.7f);

            // --- TRAMO 3 (136..202): Gran tramo final previo al jefe ---
            PlacePlatform(plat, new Vector3(155f, -1.5f, 0f), 28f, 1.5f);   // 141..169 (Checkpoint #2)
            PlaceMovingPlatform(plat, new Vector3(172f, 1.4f, 0f), 6f, 0.7f, new Vector2(7f, 2.2f), 0.65f);
            PlacePlatform(plat, new Vector3(195f, -1.5f, 0f), 22f, 1.5f);   // 184..206
            PlacePlatform(plat, new Vector3(158f, 3.4f, 0f), 7f, 0.7f);
            PlacePlatform(plat, new Vector3(194f, 3.2f, 0f), 6f, 0.7f);

            // --- TRAMO 4 (206..282): Checkpoint obligatorio pre-jefe + Arena dedicada del Gato Tuerca ---
            PlacePlatform(plat, new Vector3(244f, -1.5f, 0f), 76f, 1.5f);   // 206..282 (Explanada épica!)
            // 3 plataformas tácticas en la arena del jefe para esquivar sable rojo y ondas de plasma
            PlacePlatform(plat, new Vector3(226f, 2.6f, 0f), 6.5f, 0.7f);
            PlacePlatform(plat, new Vector3(239f, 4.8f, 0f), 7.5f, 0.7f);
            PlacePlatform(plat, new Vector3(252f, 2.6f, 0f), 6.5f, 0.7f);

            // Faros de luz 2D nocturnos contrastando la oscuridad a lo largo de toda Tierra y Libertad
            for (float x = 8f; x <= 274f; x += 16f)
            {
                GameObject l = Spawn(light, new Vector3(x, 5.4f, 0f));
                l.GetComponent<StreetLight2D>()?.Configure(new Color(1f, 0.90f, 0.56f), 1.9f, 9.5f, true);
            }

            // Enemigos balanceados (Pitbulls siempre en explanadas amplias para esquivar con Dash y castigar con V)
            Spawn(atr, new Vector3(16f, 0.6f, 0f));
            Spawn(cholo, new Vector3(25f, 4.2f, 0f));
            Spawn(dog, new Vector3(48f, 0.7f, 0f));
            Spawn(atr, new Vector3(58f, 0.6f, 0f));
            Spawn(atr, new Vector3(82f, 0.6f, 0f));
            Spawn(cholo, new Vector3(85f, 4.4f, 0f));
            Spawn(dog, new Vector3(120f, 0.7f, 0f));
            Spawn(cholo, new Vector3(123f, 4.4f, 0f));
            Spawn(atr, new Vector3(150f, 0.6f, 0f));
            Spawn(dog, new Vector3(158f, 0.7f, 0f));
            Spawn(cholo, new Vector3(159f, 4.8f, 0f));
            Spawn(atr, new Vector3(190f, 0.6f, 0f));
            Spawn(cholo, new Vector3(195f, 4.6f, 0f));

            // Corazones estratégicos + 3 Checkpoints (el #3 obligatorio justo antes del Jefe Final!)
            Spawn(extraHeart, new Vector3(50f, 4.5f, 0f));
            Spawn(extraHeart, new Vector3(96f, 6.9f, 0f));
            Spawn(extraHeart, new Vector3(158f, 4.7f, 0f));
            Spawn(extraHeart, new Vector3(214f, 0.9f, 0f)); // Corazón pre-jefe

            Spawn(cp, new Vector3(75f, 0.25f, 0f));
            Spawn(cp, new Vector3(144f, 0.25f, 0f));
            Spawn(cp, new Vector3(210f, 0.25f, 0f));        // Checkpoint obligatorio pre-jefe

            for (float x = 12f; x <= 200f; x += 16f)
                Spawn(coin, new Vector3(x, 1.2f, 0f));

            // Jefe Final: Gato Tuerca en el centro de la arena + Alexander y el Camión de regreso al fondo
            Spawn(bossPrefab, new Vector3(244f, 0.9f, 0f));

            GameObject alex = new GameObject("Alexander_Rescate");
            alex.transform.position = new Vector3(261f, 0.45f, 0f);
            SpriteRenderer alexSr = alex.AddComponent<SpriteRenderer>();
            alexSr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/Sprites/Props/SPR_Alexander.png");
            alexSr.sortingOrder = 11;

            CreateBusStopAndBus(new Vector3(269f, -0.75f, 0f), finalVictory: true, requireBoss: true);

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
                bg.transform.localScale = new Vector3(1.25f, 2.25f, 1f);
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

        private static GameObject PlacePlatform(GameObject prefab, Vector3 pos, float width, float height)
        {
            GameObject go = Spawn(prefab, pos);
            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            if (sr != null) sr.size = new Vector2(width, height);
            BoxCollider2D col = go.GetComponent<BoxCollider2D>();
            if (col != null) col.size = new Vector2(width, height);
            return go;
        }

        private static void PlaceMovingPlatform(GameObject prefab, Vector3 pos, float width, float height, Vector2 offset, float speed)
        {
            GameObject go = PlacePlatform(prefab, pos, width, height);
            MovingPlatform2D mp = go.AddComponent<MovingPlatform2D>();
            mp.Configure(offset, speed);
        }

        /// <summary>
        /// Crea la "Parada del Camión" (cobertizo + camión urbano estacionado + puerta Trigger).
        /// groundTopY es la altura de la superficie del suelo (-0.75f).
        /// </summary>
        private static void CreateBusStopAndBus(Vector3 groundPos, bool finalVictory, bool requireBoss)
        {
            GameObject root = new GameObject("LaParadaDelCamion");
            root.transform.position = groundPos;

            // Cobertizo de la parada (detrás/izquierda del camión)
            GameObject shelter = new GameObject("Parada_Cobertizo");
            shelter.transform.SetParent(root.transform, false);
            shelter.transform.localPosition = new Vector3(-4.2f, 1.35f, 0f);
            shelter.transform.localScale = new Vector3(1.1f, 1.1f, 1f);
            SpriteRenderer shSr = shelter.AddComponent<SpriteRenderer>();
            shSr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/Sprites/Props/SPR_ParadaCamion.png");
            shSr.sortingOrder = 4;

            // Camión urbano esperando (se mueve a la derecha al subir Misifú)
            GameObject bus = new GameObject("CamionUrbano");
            bus.transform.SetParent(root.transform, false);
            bus.transform.localPosition = new Vector3(1.5f, 1.85f, 0f);
            bus.transform.localScale = new Vector3(1.25f, 1.25f, 1f);
            SpriteRenderer busSr = bus.AddComponent<SpriteRenderer>();
            busSr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{Root}/Art/Sprites/Props/SPR_CamionUrbano.png");
            busSr.sortingOrder = 14;

            // Trigger justo en la puerta abierta del camión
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
