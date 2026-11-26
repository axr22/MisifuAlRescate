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

        private readonly List<Image> _heartIcons = new List<Image>();
        private Transform _heartsContainer;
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
        private GatoTuercaBoss _trackedBoss;

        private void Start()
        {
            MainMenuUI.EnsureEventSystem();
            _resolvedHeart = heartIconSprite != null
                ? heartIconSprite
                : ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateHeartTexture());

            BuildHUD();
            SubscribeEvents();
            GameManager.Instance?.BroadcastAllState();
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnHealthChanged -= UpdateHearts;
                GameManager.Instance.OnScoreChanged -= UpdateScore;
                GameManager.Instance.OnAmmoChanged -= UpdateAmmo;
                GameManager.Instance.OnRayGunUnlocked -= UpdateRayGunVisible;
                GameManager.Instance.OnGameOverTriggered -= ShowGameOver;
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
                GameManager.Instance.OnRayGunUnlocked += UpdateRayGunVisible;
                GameManager.Instance.OnGameOverTriggered += ShowGameOver;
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

            // Panel compartido de Game Over / Victoria
            _endPanel = new GameObject("Panel_Fin", typeof(RectTransform), typeof(Image));
            _endPanel.transform.SetParent(canvas.transform, false);
            MainMenuUI.StretchFull(_endPanel.GetComponent<RectTransform>());
            _endPanel.GetComponent<Image>().color = new Color(0.03f, 0.04f, 0.08f, 0.84f);

            _endTitle = MainMenuUI.CreateText(_endPanel.transform, "EndTitle", "", font, 48, FontStyle.Bold,
                ProceduralAssetBuilder.MadridGold, new Vector2(0f, 110f), new Vector2(820f, 70f));
            _endBody = MainMenuUI.CreateText(_endPanel.transform, "EndBody", "", font, 24, FontStyle.Normal,
                Color.white, new Vector2(0f, 36f), new Vector2(720f, 60f));

            Button primaryBtn = MainMenuUI.CreateButton(_endPanel.transform, "Btn_Revivir", "REVIVIR", font,
                new Vector2(0f, -45f), new Vector2(340f, 54f), new Color(0.14f, 0.62f, 0.36f),
                OnPrimaryEndButtonClicked);
            _primaryActionLabel = primaryBtn.GetComponentInChildren<Text>();

            MainMenuUI.CreateButton(_endPanel.transform, "Btn_MenuPrincipal", "MENÚ PRINCIPAL", font,
                new Vector2(0f, -112f), new Vector2(340f, 54f), new Color(0.66f, 0.22f, 0.24f),
                () => GameManager.Instance?.LoadMainMenu());

            _endPanel.SetActive(false);
        }

        private void OnPrimaryEndButtonClicked()
        {
            if (_endPanel != null) _endPanel.SetActive(false);
            GameManager gm = GameManager.Instance;
            if (gm == null) return;

            if (gm.IsVictory)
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

        private void ShowGameOver()
        {
            if (_endPanel == null) return;
            _endPanel.SetActive(true);
            _endTitle.text = "MORISTE";
            _endTitle.color = ProceduralAssetBuilder.SaberRedGlow;

            bool hasCp = GameManager.Instance != null && GameManager.Instance.HasActiveCheckpoint;
            _endBody.text = hasCp
                ? $"Los enemigos vencieron a Misifú.\nPuntaje acumulado: {GameManager.Instance.Score}"
                : $"Los enemigos vencieron a Misifú.\nPuntaje acumulado: {GameManager.Instance?.Score ?? 0}";
            if (_primaryActionLabel != null)
                _primaryActionLabel.text = hasCp ? "REVIVIR (CHECKPOINT)" : "REVIVIR";
        }

        private void ShowVictory()
        {
            if (_endPanel == null) return;
            _endPanel.SetActive(true);
            _endTitle.text = "¡ALEXANDER RESCATADO!";
            _endTitle.color = ProceduralAssetBuilder.MadridGold;
            _endBody.text = $"Derrotaste al Gato Tuerca y salvaste Tepic.\nPuntaje Final: {GameManager.Instance?.Score ?? 0}";
            if (_primaryActionLabel != null)
                _primaryActionLabel.text = "JUGAR DE NUEVO";
        }
    }
}
