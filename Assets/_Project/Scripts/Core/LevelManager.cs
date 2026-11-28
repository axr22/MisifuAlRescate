using System;
using UnityEngine;
using MisifuAlRescate.Enemies;
using MisifuAlRescate.Environment;
using MisifuAlRescate.Player;

namespace MisifuAlRescate.Core
{
    /// <summary>
    /// Controla el capítulo activo: seguimiento de cámara 2D estilo Rayman con look-ahead,
    /// progreso para el Mapa del menú de pausa, cinemáticas de entrada/salida y evento del jefe final.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [Header("Información del Capítulo")]
        [SerializeField] private int chapterNumber = 1;
        [SerializeField] private string chapterTitle = "Capítulo 1 — La Cantera";
        [SerializeField] private string introCutsceneKey = "cap1_intro";
        [SerializeField] private float levelStartX = 0f;
        [SerializeField] private float levelEndX = 90f;

        [Header("Cámara 2D Estilo Rayman")]
        [SerializeField] private Camera followCamera;
        [SerializeField] private float cameraSmooth = 7.5f;
        [SerializeField] private float lookAheadDistance = 2.4f;
        [SerializeField] private Vector2 cameraOffset = new Vector2(0f, 1.8f);
        [SerializeField] private float minCameraX = 0f;
        [SerializeField] private float maxCameraX = 270f;
        [SerializeField] private float minCameraY = -2f;
        [SerializeField] private float maxCameraY = 18f;

        [Header("Referencias de Escena")]
        [SerializeField] private PlayerMisifu player;
        [SerializeField] private GatoTuercaBoss boss;
        [SerializeField] private LevelPortal endPortal;
        [SerializeField] private BusStopGoal endBusStop;

        private float _currentLookAhead;
        private Action<string, Action> _cutsceneHandler;
        private string _pendingCutsceneKey;
        private Action _pendingCutsceneCallback;
        private readonly System.Collections.Generic.List<Vector3> _checkpointPositions = new System.Collections.Generic.List<Vector3>();
        private int _highestActivatedCheckpoint = -1;
        private float _shakeTimer;
        private float _shakeIntensity;

        public int ChapterNumber => chapterNumber;
        public string ChapterTitle => chapterTitle;
        public GatoTuercaBoss ActiveBoss => boss;

        public float PlayerProgress01
        {
            get
            {
                if (player == null) return 0f;
                return Mathf.Clamp01(Mathf.InverseLerp(levelStartX, levelEndX, player.transform.position.x));
            }
        }

        public void Configure(int chapter, string title, string introKey, float startX, float endX)
        {
            chapterNumber = chapter;
            chapterTitle = title;
            introCutsceneKey = introKey;
            levelStartX = startX;
            levelEndX = endX;
            minCameraX = startX + 2f;
            maxCameraX = endX + 4f;
        }

        public void RegisterCutsceneHandler(Action<string, Action> handler)
        {
            _cutsceneHandler = handler;
            if (_cutsceneHandler != null && !string.IsNullOrEmpty(_pendingCutsceneKey))
            {
                string key = _pendingCutsceneKey;
                Action cb = _pendingCutsceneCallback;
                _pendingCutsceneKey = null;
                _pendingCutsceneCallback = null;
                _cutsceneHandler.Invoke(key, cb);
            }
        }

        private void Awake()
        {
            Instance = this;
            if (followCamera == null) followCamera = Camera.main;
        }

        private void Start()
        {
            if (player == null)
            {
#if UNITY_2023_1_OR_NEWER
                player = FindFirstObjectByType<PlayerMisifu>();
                if (boss == null) boss = FindFirstObjectByType<GatoTuercaBoss>();
                if (endPortal == null) endPortal = FindFirstObjectByType<LevelPortal>();
                if (endBusStop == null) endBusStop = FindFirstObjectByType<BusStopGoal>();
#else
                player = FindObjectOfType<PlayerMisifu>();
                if (boss == null) boss = FindObjectOfType<GatoTuercaBoss>();
                if (endPortal == null) endPortal = FindObjectOfType<LevelPortal>();
                if (endBusStop == null) endBusStop = FindObjectOfType<BusStopGoal>();
#endif
            }

            if (boss != null)
            {
                boss.OnBossFightStarted += HandleBossStarted;
                boss.OnBossDefeated += HandleBossDefeated;
            }

            // Registra y ordena todos los checkpoints de Whiskas/agua del nivel por posición X
            Collectible[] collectibles;
#if UNITY_2023_1_OR_NEWER
            collectibles = FindObjectsByType<Collectible>(FindObjectsSortMode.None);
#else
            collectibles = FindObjectsOfType<Collectible>();
#endif
            _checkpointPositions.Clear();
            foreach (Collectible c in collectibles)
            {
                if (c != null && c.Type == CollectibleType.Checkpoint)
                    _checkpointPositions.Add(c.transform.position + Vector3.up * 0.8f);
            }
            _checkpointPositions.Sort((a, b) => a.x.CompareTo(b.x));

            if (!string.IsNullOrEmpty(introCutsceneKey))
                PlayStoryCutscene(introCutsceneKey);
        }

        private void OnDestroy()
        {
            if (boss != null)
            {
                boss.OnBossFightStarted -= HandleBossStarted;
                boss.OnBossDefeated -= HandleBossDefeated;
            }
        }

        public void TriggerCameraShake(float intensity = 0.16f, float duration = 0.14f)
        {
            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
        }

        private void LateUpdate()
        {
            if (followCamera == null || player == null) return;

            // Activa automáticamente cada checkpoint del nivel a medida que Misifú lo supera
            if (GameManager.Instance != null)
            {
                for (int i = _highestActivatedCheckpoint + 1; i < _checkpointPositions.Count; i++)
                {
                    if (player.transform.position.x >= _checkpointPositions[i].x)
                    {
                        _highestActivatedCheckpoint = i;
                        GameManager.Instance.SetCheckpoint(_checkpointPositions[i]);
                    }
                }
            }

            float targetLook = player.FacingDirection * lookAheadDistance;
            _currentLookAhead = Mathf.Lerp(_currentLookAhead, targetLook, Time.deltaTime * 4f);

            Vector3 desired = new Vector3(
                Mathf.Clamp(player.transform.position.x + cameraOffset.x + _currentLookAhead, minCameraX, maxCameraX),
                Mathf.Clamp(player.transform.position.y + cameraOffset.y, minCameraY, maxCameraY),
                followCamera.transform.position.z);

            Vector3 smoothed = Vector3.Lerp(followCamera.transform.position, desired, Time.deltaTime * cameraSmooth);

            // Sutil camera shake para dar impacto al ataque fuerte y al daño
            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.deltaTime;
                Vector2 jitter = UnityEngine.Random.insideUnitCircle * _shakeIntensity;
                smoothed += new Vector3(jitter.x, jitter.y, 0f);
                if (_shakeTimer <= 0f) _shakeIntensity = 0f;
            }

            followCamera.transform.position = smoothed;
        }

        public void PlayStoryCutscene(string cutsceneKey, Action onFinished = null)
        {
            if (string.IsNullOrEmpty(cutsceneKey))
            {
                onFinished?.Invoke();
                return;
            }

            if (_cutsceneHandler != null)
                _cutsceneHandler.Invoke(cutsceneKey, onFinished);
            else
            {
                _pendingCutsceneKey = cutsceneKey;
                _pendingCutsceneCallback = onFinished;
            }
        }

        private void HandleBossStarted(GatoTuercaBoss b)
        {
            // Al llegar a la arena del Gato Tuerca, reproduce las escenas 10 y 11 antes del combate
            PlayStoryCutscene("cap3_boss_intro");
        }

        private void HandleBossDefeated(GatoTuercaBoss b)
        {
            endPortal?.UnlockPortal();
            endBusStop?.UnlockBus();
            TriggerCameraShake(0.28f, 0.35f);
            StartCoroutine(BossVictorySequenceRoutine());
        }

        private System.Collections.IEnumerator BossVictorySequenceRoutine()
        {
            // Deja ver la animación de derrota del Gato Tuerca antes de mostrar las escenas finales 12..15
            yield return new WaitForSecondsRealtime(1.65f);
            PlayStoryCutscene("cap3_victory", () =>
            {
                GameManager.Instance?.TriggerLevelComplete(isFinalVictory: true);
            });
        }
    }
}
