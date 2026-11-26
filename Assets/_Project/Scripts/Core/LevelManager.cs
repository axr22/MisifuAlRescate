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
        [SerializeField] private float lookAheadDistance = 2.0f;
        [SerializeField] private Vector2 cameraOffset = new Vector2(0f, 1.4f);
        [SerializeField] private float minCameraX = 0f;
        [SerializeField] private float maxCameraX = 95f;
        [SerializeField] private float minCameraY = -2f;
        [SerializeField] private float maxCameraY = 12f;

        [Header("Referencias de Escena")]
        [SerializeField] private PlayerMisifu player;
        [SerializeField] private GatoTuercaBoss boss;
        [SerializeField] private LevelPortal endPortal;

        private float _currentLookAhead;
        private Action<string, Action> _cutsceneHandler;
        private Vector3 _midpointRespawnPos;
        private bool _midpointCheckpointFound;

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
#else
                player = FindObjectOfType<PlayerMisifu>();
                if (boss == null) boss = FindObjectOfType<GatoTuercaBoss>();
                if (endPortal == null) endPortal = FindObjectOfType<LevelPortal>();
#endif
            }

            if (boss != null)
            {
                boss.OnBossFightStarted += HandleBossStarted;
                boss.OnBossDefeated += HandleBossDefeated;
            }

            // Localiza el checkpoint de Whiskas/agua en la mitad del nivel para activarlo automáticamente al cruzar la mitad
            Collectible[] collectibles;
#if UNITY_2023_1_OR_NEWER
            collectibles = FindObjectsByType<Collectible>(FindObjectsSortMode.None);
#else
            collectibles = FindObjectsOfType<Collectible>();
#endif
            foreach (Collectible c in collectibles)
            {
                if (c != null && c.Type == CollectibleType.Checkpoint)
                {
                    _midpointRespawnPos = c.transform.position + Vector3.up * 0.8f;
                    _midpointCheckpointFound = true;
                    break;
                }
            }
            if (!_midpointCheckpointFound)
            {
                _midpointRespawnPos = new Vector3((levelStartX + levelEndX) * 0.5f, 1.2f, 0f);
                _midpointCheckpointFound = true;
            }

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

        private void LateUpdate()
        {
            if (followCamera == null || player == null) return;

            // A partir de la mitad del nivel, activa automáticamente el checkpoint central (Whiskas/agua)
            // para que si Misifu muere más adelante siempre reaparezca exactamente en la mitad del nivel.
            if (_midpointCheckpointFound && GameManager.Instance != null && !GameManager.Instance.HasActiveCheckpoint
                && player.transform.position.x >= _midpointRespawnPos.x)
            {
                GameManager.Instance.SetCheckpoint(_midpointRespawnPos);
            }

            float targetLook = player.FacingDirection * lookAheadDistance;
            _currentLookAhead = Mathf.Lerp(_currentLookAhead, targetLook, Time.deltaTime * 4f);

            Vector3 desired = new Vector3(
                Mathf.Clamp(player.transform.position.x + cameraOffset.x + _currentLookAhead, minCameraX, maxCameraX),
                Mathf.Clamp(player.transform.position.y + cameraOffset.y, minCameraY, maxCameraY),
                followCamera.transform.position.z);

            followCamera.transform.position = Vector3.Lerp(followCamera.transform.position, desired, Time.deltaTime * cameraSmooth);
        }

        public void PlayStoryCutscene(string cutsceneKey, Action onFinished = null)
        {
            if (_cutsceneHandler != null && !string.IsNullOrEmpty(cutsceneKey))
                _cutsceneHandler.Invoke(cutsceneKey, onFinished);
            else
                onFinished?.Invoke();
        }

        private void HandleBossStarted(GatoTuercaBoss b)
        {
            // Las cinemáticas solo se reproducen al inicio del nivel para no interrumpir el combate.
        }

        private void HandleBossDefeated(GatoTuercaBoss b)
        {
            endPortal?.UnlockPortal();
        }
    }
}
