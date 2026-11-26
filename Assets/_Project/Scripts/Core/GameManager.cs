using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MisifuAlRescate.Core
{
    /// <summary>
    /// Controlador global persistente del estado de "Misifu al rescate":
    /// capítulos, corazones, puntaje, camisa del Real Madrid, Ray Gun, pausa y escenas.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public const string SceneMainMenu = "SCN_00_MainMenu";
        public const string SceneChapter1 = "SCN_01_LaCantera";
        public const string SceneChapter2 = "SCN_02_2DeAgosto";
        public const string SceneChapter3 = "SCN_03_TierraYLibertad";

        [Header("Estado de Misifu")]
        [SerializeField] private int baseMaxHealth = 3;
        [SerializeField] private int absoluteMaxHealth = 4;
        [SerializeField] private int maxRayGunAmmo = 12;

        public int CurrentChapter { get; private set; } = 1;
        public int CurrentHealth { get; private set; } = 3;
        public int MaxHealth { get; private set; } = 3;
        public int Score { get; private set; }
        public int RayGunAmmo { get; private set; }
        public int MaxRayGunAmmo => maxRayGunAmmo;

        public bool HasRealMadridShirt { get; private set; }
        public bool HasRayGun { get; private set; }
        public bool IsPaused { get; private set; }
        public bool IsCutsceneActive { get; private set; }
        public bool IsGameOver { get; private set; }
        public bool IsVictory { get; private set; }

        public Vector3 ActiveCheckpointPosition { get; private set; }
        public bool HasActiveCheckpoint { get; private set; }

        public event Action<int, int> OnHealthChanged;
        public event Action<int> OnScoreChanged;
        public event Action<int, int> OnAmmoChanged;
        public event Action<bool> OnRealMadridChanged;
        public event Action<bool> OnRayGunUnlocked;
        public event Action<bool> OnPauseChanged;
        public event Action<int> OnChapterChanged;
        public event Action OnGameOverTriggered;
        public event Action OnVictoryTriggered;
        public event Action OnCheckpointRespawn;

        /// <summary>Garantiza que exista un GameManager aunque se dé Play directamente en un nivel.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            if (Instance != null) return;
            GameObject go = new GameObject("GameManager");
            go.AddComponent<GameManager>();
            if (AudioManager.Instance == null)
                go.AddComponent<AudioManager>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            ResetStatsForNewGame();
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Time.timeScale = 1f;
            IsPaused = false;
            IsGameOver = false;
            IsVictory = false;
            HasActiveCheckpoint = false;

            switch (scene.name)
            {
                case SceneMainMenu:
                    AudioManager.Instance?.PlayMenuMusic();
                    break;
                case SceneChapter1:
                    CurrentChapter = 1;
                    ResetHealthAndAmmoForChapter(hasRayGunAtStart: false);
                    AudioManager.Instance?.PlayChapterMusic(1);
                    OnChapterChanged?.Invoke(1);
                    break;
                case SceneChapter2:
                    CurrentChapter = 2;
                    UnlockRealMadridShirt(); // Ganada al cerrar el Capítulo 1
                    ResetHealthAndAmmoForChapter(hasRayGunAtStart: false);
                    AudioManager.Instance?.PlayChapterMusic(2);
                    OnChapterChanged?.Invoke(2);
                    break;
                case SceneChapter3:
                    CurrentChapter = 3;
                    UnlockRealMadridShirt();
                    ResetHealthAndAmmoForChapter(hasRayGunAtStart: true); // Empieza con Ray Gun y munición reiniciada
                    AudioManager.Instance?.PlayChapterMusic(3);
                    OnChapterChanged?.Invoke(3);
                    break;
            }

            BroadcastAllState();
        }

        /// <summary>
        /// Al cambiar de nivel reinicia la vida (3 corazones iniciales) y la munición del arma.
        /// </summary>
        private void ResetHealthAndAmmoForChapter(bool hasRayGunAtStart)
        {
            MaxHealth = baseMaxHealth;
            CurrentHealth = baseMaxHealth;
            HasRayGun = hasRayGunAtStart;
            RayGunAmmo = hasRayGunAtStart ? maxRayGunAmmo : 0;
        }

        public void ResetStatsForNewGame()
        {
            CurrentChapter = 1;
            MaxHealth = baseMaxHealth;
            CurrentHealth = baseMaxHealth;
            Score = 0;
            RayGunAmmo = 0;
            HasRealMadridShirt = false;
            HasRayGun = false;
            IsPaused = false;
            IsCutsceneActive = false;
            IsGameOver = false;
            IsVictory = false;
            HasActiveCheckpoint = false;
            BroadcastAllState();
        }

        public void BroadcastAllState()
        {
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
            OnScoreChanged?.Invoke(Score);
            OnAmmoChanged?.Invoke(RayGunAmmo, maxRayGunAmmo);
            OnRealMadridChanged?.Invoke(HasRealMadridShirt);
            OnRayGunUnlocked?.Invoke(HasRayGun);
            OnPauseChanged?.Invoke(IsPaused);
        }

        #region Navegación

        public void StartNewGame()
        {
            ResetStatsForNewGame();
            LoadSceneSafe(SceneChapter1);
        }

        public void LoadChapter(int chapterIndex)
        {
            if (CurrentHealth <= 0) CurrentHealth = MaxHealth;

            switch (chapterIndex)
            {
                case 1: LoadSceneSafe(SceneChapter1); break;
                case 2: LoadSceneSafe(SceneChapter2); break;
                case 3: LoadSceneSafe(SceneChapter3); break;
                default: LoadMainMenu(); break;
            }
        }

        public void LoadNextChapter()
        {
            if (CurrentChapter == 1) { UnlockRealMadridShirt(); LoadChapter(2); }
            else if (CurrentChapter == 2) LoadChapter(3);
            else TriggerVictory();
        }

        public void RestartCurrentChapter()
        {
            CurrentHealth = MaxHealth;
            if (HasRayGun && RayGunAmmo < 4) RayGunAmmo = 4;
            LoadSceneSafe(SceneManager.GetActiveScene().name);
        }

        public void LoadMainMenu()
        {
            IsCutsceneActive = false;
            LoadSceneSafe(SceneMainMenu);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void LoadSceneSafe(string sceneName)
        {
            Time.timeScale = 1f;
            IsPaused = false;
            if (Application.CanStreamedLevelBeLoaded(sceneName))
                SceneManager.LoadScene(sceneName);
            else
                Debug.LogWarning($"[GameManager] La escena '{sceneName}' no está agregada en Build Settings.");
        }

        #endregion

        #region Vida, puntaje, armas y progreso

        public void ModifyHealth(int delta)
        {
            if (IsGameOver || IsVictory) return;
            CurrentHealth = Mathf.Clamp(CurrentHealth + delta, 0, MaxHealth);
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
            if (CurrentHealth <= 0)
            {
                // Siempre muestra la pantalla "Moriste" con opción de Revivir o ir al Menú Principal
                TriggerGameOver();
            }
        }

        /// <summary>
        /// Revive a Misifú desde la pantalla "Moriste": si hay checkpoint activado reaparece ahí
        /// sin reiniciar el nivel; si no, reinicia el capítulo desde el inicio.
        /// </summary>
        public void RevivePlayer()
        {
            if (HasActiveCheckpoint)
            {
                IsGameOver = false;
                IsPaused = false;
                Time.timeScale = 1f;
                CurrentHealth = MaxHealth;
                OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
                OnCheckpointRespawn?.Invoke();
            }
            else
            {
                RestartCurrentChapter();
            }
        }

        /// <summary>
        /// Corazón recolectable: máximo 4 corazones en total (3 iniciales + 1 extra).
        /// Si ya tiene 4 corazones máximos, solo recupera vida si está dañado.
        /// </summary>
        public void AddExtraHeartContainer(int extraContainers = 1, bool healAdded = true)
        {
            if (MaxHealth < absoluteMaxHealth)
            {
                MaxHealth = Mathf.Clamp(MaxHealth + extraContainers, baseMaxHealth, absoluteMaxHealth);
                if (healAdded) CurrentHealth = Mathf.Clamp(CurrentHealth + extraContainers, 0, MaxHealth);
            }
            else if (CurrentHealth < MaxHealth)
            {
                // Ya alcanzó el tope de 4 corazones: solo cura si está dañado
                CurrentHealth = Mathf.Clamp(CurrentHealth + Mathf.Max(1, extraContainers), 0, MaxHealth);
            }

            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        }

        public void AddScore(int points)
        {
            if (points == 0) return;
            Score = Mathf.Max(0, Score + points);
            OnScoreChanged?.Invoke(Score);
        }

        public void UnlockRealMadridShirt()
        {
            if (HasRealMadridShirt) return;
            HasRealMadridShirt = true;
            OnRealMadridChanged?.Invoke(true);
        }

        public void UnlockRayGun(int startingAmmo = 8)
        {
            HasRayGun = true;
            RayGunAmmo = Mathf.Clamp(Mathf.Max(RayGunAmmo, startingAmmo), 0, maxRayGunAmmo);
            OnRayGunUnlocked?.Invoke(true);
            OnAmmoChanged?.Invoke(RayGunAmmo, maxRayGunAmmo);
        }

        public bool ConsumeRayGunAmmo(int amount = 1)
        {
            if (!HasRayGun || RayGunAmmo < amount) return false;
            RayGunAmmo -= amount;
            OnAmmoChanged?.Invoke(RayGunAmmo, maxRayGunAmmo);
            return true;
        }

        /// <summary>Recarga la Ray Gun al golpear enemigos con el sable láser.</summary>
        public void RechargeRayGunFromMelee(int amount = 2)
        {
            if (!HasRayGun || amount <= 0) return;
            int previous = RayGunAmmo;
            RayGunAmmo = Mathf.Clamp(RayGunAmmo + amount, 0, maxRayGunAmmo);
            if (RayGunAmmo != previous) OnAmmoChanged?.Invoke(RayGunAmmo, maxRayGunAmmo);
        }

        public void SetCheckpoint(Vector3 worldPos)
        {
            ActiveCheckpointPosition = worldPos;
            HasActiveCheckpoint = true;
        }

        #endregion

        #region Pausa, cinemáticas y finales

        public void TogglePause()
        {
            if (IsGameOver || IsVictory || IsCutsceneActive) return;
            SetPaused(!IsPaused);
        }

        public void SetPaused(bool paused)
        {
            if (IsPaused == paused) return;
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            OnPauseChanged?.Invoke(paused);
        }

        public void SetCutsceneActive(bool active) => IsCutsceneActive = active;

        public void TriggerGameOver()
        {
            if (IsGameOver) return;
            IsGameOver = true;
            Time.timeScale = 0f;
            OnGameOverTriggered?.Invoke();
        }

        public void TriggerVictory()
        {
            if (IsVictory) return;
            IsVictory = true;
            OnVictoryTriggered?.Invoke();
        }

        #endregion
    }
}
