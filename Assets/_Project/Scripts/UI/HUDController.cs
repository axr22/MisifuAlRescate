using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MisifuAlRescate.Core;
using MisifuAlRescate.Enemies;
using MisifuAlRescate.Player;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.UI
{
    /// <summary>
    /// HUD en vivo (Criterio 6): muestra corazones/vidas dinámicos, puntaje en tiempo real,
    /// munición de la Ray Gun (al desbloquearse), nombre del capítulo, barra de vida del jefe
    /// Gato Tuerca y paneles funcionales de Game Over y Victoria.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private Sprite heartIconSprite;
        [SerializeField] private Sprite rayGunIconSprite;
        [SerializeField] private Sprite starIconSprite;

        private readonly List<Image> _heartIcons = new List<Image>();
        private readonly List<Image> _hudStarIcons = new List<Image>();
        private readonly List<Image> _endStarIcons = new List<Image>();
        private Canvas _hudCanvas;
        private Transform _heartsContainer;
        private GameObject _endStarRow;
        private Text _scoreText;
        private Text _chapterText;
        private GameObject _rayGunBox;
        private Text _ammoText;
        private GameObject _bossBarBox;
        private Image _bossBarFill;
        private GameObject _endPanel;
        private Text _endTitle;
        private Text _endBody;
        private Text _primaryActionLabel;

        private Sprite _resolvedHeart;
        private Sprite _resolvedStar;
        private GatoTuercaBoss _trackedBoss;

        private void Start()
        {
            MainMenuUI.EnsureEventSystem();
            _resolvedHeart = heartIconSprite != null
                ? heartIconSprite
                : ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateHeartTexture());
            _resolvedStar = starIconSprite != null
                ? starIconSprite
                : CreateFallbackStarSprite();

            BuildHUD();
            SubscribeEvents();
            GameManager.Instance?.BroadcastAllState();
            if (GameManager.Instance != null)
                HandleCutsceneChanged(GameManager.Instance.IsCutsceneActive);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnHealthChanged -= UpdateHearts;
                GameManager.Instance.OnScoreChanged -= UpdateScore;
                GameManager.Instance.OnAmmoChanged -= UpdateAmmo;
                GameManager.Instance.OnStarsChanged -= UpdateHudStars;
                GameManager.Instance.OnRayGunUnlocked -= UpdateRayGunVisible;
                GameManager.Instance.OnCutsceneChanged -= HandleCutsceneChanged;
                GameManager.Instance.OnGameOverTriggered -= ShowGameOver;
                GameManager.Instance.OnLevelCompleteTriggered -= ShowLevelComplete;
                GameManager.Instance.OnVictoryTriggered -= ShowVictory;
            }
            if (_trackedBoss != null)
            {
                _trackedBoss.OnBossFightStarted -= ShowBossBar;
                _trackedBoss.OnHealthChanged -= UpdateBossBar;
                _trackedBoss.OnBossDefeated -= HideBossBar;
            }
        }

        private void SubscribeEvents()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnHealthChanged += UpdateHearts;
                GameManager.Instance.OnScoreChanged += UpdateScore;
                GameManager.Instance.OnAmmoChanged += UpdateAmmo;
                GameManager.Instance.OnStarsChanged += UpdateHudStars;
                GameManager.Instance.OnRayGunUnlocked += UpdateRayGunVisible;
                GameManager.Instance.OnCutsceneChanged += HandleCutsceneChanged;
                GameManager.Instance.OnGameOverTriggered += ShowGameOver;
                GameManager.Instance.OnLevelCompleteTriggered += ShowLevelComplete;
                GameManager.Instance.OnVictoryTriggered += ShowVictory;
            }

            if (LevelManager.Instance != null && LevelManager.Instance.ActiveBoss != null)
            {
                _trackedBoss = LevelManager.Instance.ActiveBoss;
                _trackedBoss.OnBossFightStarted += ShowBossBar;
                _trackedBoss.OnHealthChanged += UpdateBossBar;
                _trackedBoss.OnBossDefeated += HideBossBar;
            }
        }

        private void BuildHUD()
        {
            Canvas canvas = MainMenuUI.CreateScreenCanvas("Canvas_HUD", 15);
            _hudCanvas = canvas;
            Font font = MainMenuUI.GetSafeFont();

            // Contenedor de corazones (arriba izquierda)
            GameObject heartsGo = new GameObject("HeartsContainer", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            heartsGo.transform.SetParent(canvas.transform, false);
            RectTransform hRt = heartsGo.GetComponent<RectTransform>();
            hRt.anchorMin = new Vector2(0f, 1f);
            hRt.anchorMax = new Vector2(0f, 1f);
            hRt.pivot = new Vector2(0f, 1f);
            hRt.anchoredPosition = new Vector2(24f, -20f);
            hRt.sizeDelta = new Vector2(360f, 44f);
            HorizontalLayoutGroup hlg = heartsGo.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8f;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            _heartsContainer = heartsGo.transform;

            // Indicador de Ray Gun (debajo de los corazones)
            _rayGunBox = new GameObject("RayGunHUD", typeof(RectTransform), typeof(Image));
            _rayGunBox.transform.SetParent(canvas.transform, false);
            RectTransform rgRt = _rayGunBox.GetComponent<RectTransform>();
            rgRt.anchorMin = new Vector2(0f, 1f);
            rgRt.anchorMax = new Vector2(0f, 1f);
            rgRt.pivot = new Vector2(0f, 1f);
            rgRt.anchoredPosition = new Vector2(24f, -72f);
            rgRt.sizeDelta = new Vector2(220f, 44f);
            _rayGunBox.GetComponent<Image>().color = new Color(0.06f, 0.12f, 0.14f, 0.78f);

            GameObject rgIcon = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            rgIcon.transform.SetParent(_rayGunBox.transform, false);
            RectTransform rgiRt = rgIcon.GetComponent<RectTransform>();
            rgiRt.anchoredPosition = new Vector2(-72f, 0f);
            rgiRt.sizeDelta = new Vector2(54f, 34f);
            rgIcon.GetComponent<Image>().sprite = rayGunIconSprite != null
                ? rayGunIconSprite
                : ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateRayGunTexture());

            _ammoText = MainMenuUI.CreateText(_rayGunBox.transform, "AmmoText", "0 / 12", font, 22, FontStyle.Bold,
                ProceduralAssetBuilder.RayGunGreen, new Vector2(28f, 0f), new Vector2(140f, 36f), TextAnchor.MiddleLeft);

            // Título del capítulo (arriba centro)
            string title = LevelManager.Instance != null ? LevelManager.Instance.ChapterTitle : "Misifu al rescate";
            _chapterText = MainMenuUI.CreateText(canvas.transform, "ChapterTitle", title, font, 22, FontStyle.Bold,
                new Color(0.95f, 0.96f, 1f), new Vector2(0f, 326f), new Vector2(560f, 36f));

            // Puntaje en vivo (arriba derecha)
            _scoreText = MainMenuUI.CreateText(canvas.transform, "ScoreText", "PUNTOS: 0", font, 26, FontStyle.Bold,
                ProceduralAssetBuilder.MadridGold, new Vector2(480f, 326f), new Vector2(280f, 40f), TextAnchor.MiddleRight);

            // 3 Estrellas del nivel (arriba derecha, debajo del puntaje)
            GameObject hudStarsGo = new GameObject("HudStarsContainer", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            hudStarsGo.transform.SetParent(canvas.transform, false);
            RectTransform hsRt = hudStarsGo.GetComponent<RectTransform>();
            hsRt.anchorMin = new Vector2(1f, 1f);
            hsRt.anchorMax = new Vector2(1f, 1f);
            hsRt.pivot = new Vector2(1f, 1f);
            hsRt.anchoredPosition = new Vector2(-24f, -66f);
            hsRt.sizeDelta = new Vector2(126f, 38f);
            HorizontalLayoutGroup hsHlg = hudStarsGo.GetComponent<HorizontalLayoutGroup>();
            hsHlg.spacing = 6f;
            hsHlg.childAlignment = TextAnchor.MiddleRight;
            hsHlg.childControlWidth = false;
            hsHlg.childControlHeight = false;
            _hudStarIcons.Clear();
            for (int i = 0; i < GameManager.MaxStarsPerLevel; i++)
            {
                GameObject st = new GameObject($"HudStar_{i}", typeof(RectTransform), typeof(Image));
                st.transform.SetParent(hudStarsGo.transform, false);
                st.GetComponent<RectTransform>().sizeDelta = new Vector2(36f, 36f);
                Image img = st.GetComponent<Image>();
                img.sprite = _resolvedStar;
                img.color = new Color(0.22f, 0.22f, 0.26f, 0.48f);
                _hudStarIcons.Add(img);
            }

            // Guía rápida de habilidades (fila C-M) siempre visible abajo
            GameObject hintBg = new GameObject("ControlsHintBg", typeof(RectTransform), typeof(Image));
            hintBg.transform.SetParent(canvas.transform, false);
            RectTransform hbRt = hintBg.GetComponent<RectTransform>();
            hbRt.anchorMin = new Vector2(0.5f, 0f);
            hbRt.anchorMax = new Vector2(0.5f, 0f);
            hbRt.anchoredPosition = new Vector2(0f, 16f);
            hbRt.sizeDelta = new Vector2(820f, 26f);
            hintBg.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.09f, 0.62f);

            MainMenuUI.CreateText(hintBg.transform, "ControlsHintText", MisifuInput.HudControlsHint, font, 15, FontStyle.Bold,
                new Color(0.92f, 0.96f, 1f), Vector2.zero, new Vector2(800f, 24f));

            // Barra de vida del Jefe Final Gato Tuerca (abajo centro)
            _bossBarBox = new GameObject("BossHealthBar", typeof(RectTransform), typeof(Image));
            _bossBarBox.transform.SetParent(canvas.transform, false);
            RectTransform bbRt = _bossBarBox.GetComponent<RectTransform>();
            bbRt.anchorMin = new Vector2(0.5f, 0f);
            bbRt.anchorMax = new Vector2(0.5f, 0f);
            bbRt.anchoredPosition = new Vector2(0f, 46f);
            bbRt.sizeDelta = new Vector2(540f, 34f);
            _bossBarBox.GetComponent<Image>().color = new Color(0.12f, 0.05f, 0.08f, 0.9f);

            GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(_bossBarBox.transform, false);
            RectTransform fillRt = fillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = new Vector2(0f, 0f);
            fillRt.anchorMax = new Vector2(1f, 1f);
            fillRt.offsetMin = new Vector2(4f, 4f);
            fillRt.offsetMax = new Vector2(-4f, -4f);
            _bossBarFill = fillGo.GetComponent<Image>();
            _bossBarFill.color = ProceduralAssetBuilder.SaberRedGlow;
            _bossBarFill.type = Image.Type.Filled;
            _bossBarFill.fillMethod = Image.FillMethod.Horizontal;

            MainMenuUI.CreateText(_bossBarBox.transform, "BossName", "GATO TUERCA — REY DE TEPIC (JEFE FINAL)", font, 16, FontStyle.Bold,
                Color.white, new Vector2(0f, 28f), new Vector2(520f, 26f));
            _bossBarBox.SetActive(false);

            // Panel compartido de Derrota / Nivel Completado / Victoria
            _endPanel = new GameObject("Panel_Fin", typeof(RectTransform), typeof(Image));
            _endPanel.transform.SetParent(canvas.transform, false);
            MainMenuUI.StretchFull(_endPanel.GetComponent<RectTransform>());
            _endPanel.GetComponent<Image>().color = new Color(0.03f, 0.04f, 0.08f, 0.86f);

            _endTitle = MainMenuUI.CreateText(_endPanel.transform, "EndTitle", "", font, 48, FontStyle.Bold,
                ProceduralAssetBuilder.MadridGold, new Vector2(0f, 155f), new Vector2(860f, 70f));

            // Fila grande de 3 estrellas al terminar el nivel
            _endStarRow = new GameObject("EndStarsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            _endStarRow.transform.SetParent(_endPanel.transform, false);
            RectTransform esRt = _endStarRow.GetComponent<RectTransform>();
            esRt.anchoredPosition = new Vector2(0f, 72f);
            esRt.sizeDelta = new Vector2(300f, 90f);
            HorizontalLayoutGroup esHlg = _endStarRow.GetComponent<HorizontalLayoutGroup>();
            esHlg.spacing = 22f;
            esHlg.childAlignment = TextAnchor.MiddleCenter;
            esHlg.childControlWidth = false;
            esHlg.childControlHeight = false;
            _endStarIcons.Clear();
            for (int i = 0; i < GameManager.MaxStarsPerLevel; i++)
            {
                GameObject st = new GameObject($"EndStar_{i}", typeof(RectTransform), typeof(Image));
                st.transform.SetParent(_endStarRow.transform, false);
                st.GetComponent<RectTransform>().sizeDelta = new Vector2(82f, 82f);
                Image img = st.GetComponent<Image>();
                img.sprite = _resolvedStar;
                _endStarIcons.Add(img);
            }
            _endStarRow.SetActive(false);

            _endBody = MainMenuUI.CreateText(_endPanel.transform, "EndBody", "", font, 24, FontStyle.Normal,
                Color.white, new Vector2(0f, -6f), new Vector2(760f, 70f));

            Button primaryBtn = MainMenuUI.CreateButton(_endPanel.transform, "Btn_Revivir", "ÚLTIMO PUNTO DE CONTROL", font,
                new Vector2(0f, -86f), new Vector2(380f, 56f), new Color(0.14f, 0.62f, 0.36f),
                OnPrimaryEndButtonClicked);
            _primaryActionLabel = primaryBtn.GetComponentInChildren<Text>();

            MainMenuUI.CreateButton(_endPanel.transform, "Btn_MenuPrincipal", "MENÚ PRINCIPAL", font,
                new Vector2(0f, -154f), new Vector2(380f, 56f), new Color(0.66f, 0.22f, 0.24f),
                () => GameManager.Instance?.LoadMainMenu());

            _endPanel.AddComponent<GamepadMenuNavigator>();
            _endPanel.SetActive(false);
        }

        private void OnPrimaryEndButtonClicked()
        {
            if (_endPanel != null) _endPanel.SetActive(false);
            GameManager gm = GameManager.Instance;
            if (gm == null) return;

            if (gm.IsLevelComplete)
                gm.ContinueAfterLevelComplete();
            else if (gm.IsVictory)
                gm.StartNewGame();
            else
                gm.RevivePlayer();
        }

        private void UpdateHearts(int current, int max)
        {
            if (_heartsContainer == null) return;

            while (_heartIcons.Count < max)
            {
                GameObject h = new GameObject($"Heart_{_heartIcons.Count}", typeof(RectTransform), typeof(Image));
                h.transform.SetParent(_heartsContainer, false);
                h.GetComponent<RectTransform>().sizeDelta = new Vector2(38f, 38f);
                Image img = h.GetComponent<Image>();
                img.sprite = _resolvedHeart;
                _heartIcons.Add(img);
            }

            for (int i = 0; i < _heartIcons.Count; i++)
            {
                _heartIcons[i].gameObject.SetActive(i < max);
                _heartIcons[i].color = i < current ? Color.white : new Color(0.25f, 0.25f, 0.28f, 0.45f);
            }
        }

        private void UpdateScore(int score)
        {
            if (_scoreText != null)
                _scoreText.text = $"PUNTOS: {score}";
        }

        private void UpdateRayGunVisible(bool unlocked)
        {
            if (_rayGunBox != null)
                _rayGunBox.SetActive(unlocked);
        }

        private void UpdateAmmo(int current, int max)
        {
            if (_ammoText == null) return;
            _ammoText.text = current > 0 ? $"{current} / {max}" : "0 (Usa sable)";
            _ammoText.color = current > 0 ? ProceduralAssetBuilder.RayGunGreen : ProceduralAssetBuilder.AtrAmber;
        }

        private void ShowBossBar(GatoTuercaBoss boss)
        {
            if (_bossBarBox != null) _bossBarBox.SetActive(true);
            UpdateBossBar(boss.Health, boss.MaxHealth);
        }

        private void UpdateBossBar(int current, int max)
        {
            if (_bossBarFill != null)
                _bossBarFill.fillAmount = Mathf.Clamp01((float)current / Mathf.Max(1, max));
        }

        private void HideBossBar(GatoTuercaBoss boss)
        {
            if (_bossBarBox != null) _bossBarBox.SetActive(false);
        }

        private void HandleCutsceneChanged(bool cutsceneActive)
        {
            if (_hudCanvas != null)
                _hudCanvas.enabled = !cutsceneActive;
        }

        private void UpdateHudStars(int collected, int max)
        {
            for (int i = 0; i < _hudStarIcons.Count; i++)
            {
                _hudStarIcons[i].color = i < collected
                    ? Color.white
                    : new Color(0.22f, 0.22f, 0.26f, 0.45f);
            }
        }

        private void ShowGameOver()
        {
            if (_endPanel == null) return;
            _endPanel.SetActive(true);
            if (_endStarRow != null) _endStarRow.SetActive(false);

            _endTitle.text = "¡MISIFÚ HA CAÍDO!";
            _endTitle.color = ProceduralAssetBuilder.SaberRedGlow;

            bool hasCp = GameManager.Instance != null && GameManager.Instance.HasActiveCheckpoint;
            _endBody.text = hasCp
                ? $"¿Listo para regresar al combate?\nPuntaje acumulado: {GameManager.Instance.Score}"
                : $"Los enemigos vencieron a Misifú.\nPuntaje acumulado: {GameManager.Instance?.Score ?? 0}";
            if (_primaryActionLabel != null)
                _primaryActionLabel.text = hasCp ? "ÚLTIMO PUNTO DE CONTROL" : "REINTENTAR NIVEL";
        }

        private void ShowLevelComplete(int chapter, int starsCollected, bool isFinalVictory)
        {
            if (_endPanel == null) return;
            _endPanel.SetActive(true);
            if (_endStarRow != null)
            {
                _endStarRow.SetActive(true);
                for (int i = 0; i < _endStarIcons.Count; i++)
                {
                    _endStarIcons[i].color = i < starsCollected
                        ? Color.white
                        : new Color(0.20f, 0.20f, 0.24f, 0.35f);
                }
            }

            string starMsg = starsCollected >= 3
                ? "¡PERFECTO! Conseguiste las 3 estrellas del nivel."
                : $"Conseguiste {starsCollected} de 3 estrellas.";

            if (isFinalVictory)
            {
                _endTitle.text = "¡NIVEL 3 COMPLETADO!";
                _endTitle.color = ProceduralAssetBuilder.MadridGold;
                _endBody.text = $"Derrotaste al Gato Tuerca y completaste la aventura.\n{starMsg}  |  Puntaje Final: {GameManager.Instance?.Score ?? 0}";
                if (_primaryActionLabel != null)
                    _primaryActionLabel.text = "REINICIAR NIVEL";
            }
            else
            {
                _endTitle.text = $"¡NIVEL {chapter} COMPLETADO!";
                _endTitle.color = ProceduralAssetBuilder.MadridGold;
                _endBody.text = $"{starMsg}\nPuntaje acumulado: {GameManager.Instance?.Score ?? 0}";
                if (_primaryActionLabel != null)
                    _primaryActionLabel.text = "SIGUIENTE NIVEL";
            }
        }

        private void ShowVictory()
        {
            ShowLevelComplete(3, GameManager.Instance != null ? GameManager.Instance.LevelStarsCollected : 0, true);
        }

        private static Sprite CreateFallbackStarSprite()
        {
            const int s = 64;
            Texture2D tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            float cx = s * 0.5f, cy = s * 0.5f;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Atan2(dy, dx) - Mathf.PI * 0.5f;
                    float starR = 24f + 10f * Mathf.Cos(5f * a);
                    if (r <= starR)
                        tex.SetPixel(x, y, Color.Lerp(new Color(1f, 0.96f, 0.55f), new Color(0.98f, 0.72f, 0.12f), r / 34f));
                    else
                        tex.SetPixel(x, y, Color.clear);
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 64f);
        }
    }
}
