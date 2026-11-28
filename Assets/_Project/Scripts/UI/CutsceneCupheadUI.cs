using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MisifuAlRescate.Core;
using MisifuAlRescate.Player;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.UI
{
    /// <summary>
    /// Sistema de cinemática narrativa estilo páginas/viñetas de Cuphead:
    /// - Modo Pantalla Completa Real (100% viewport) para las ilustraciones secuenciales del Nivel 1,
    ///   con debounce anti-doble pulsación (~0.25s), opción de saltar, ocultamiento del HUD,
    ///   bloqueo total de física/controles y transición limpia sin input fantasma al iniciar el nivel.
    /// - Modo Viñeta Vintage de respaldo para capítulos sin páginas ilustradas asignadas.
    /// </summary>
    public class CutsceneCupheadUI : MonoBehaviour
    {
        [Header("Páginas Ilustradas Pantalla Completa")]
        [SerializeField] private Sprite[] fullscreenIntroSlides;
        [SerializeField] private Sprite[] bossIntroSlides;
        [SerializeField] private Sprite[] victorySlides;
        [SerializeField] private float advanceDebounceSeconds = 0.25f;
        [SerializeField] private float pageFadeDuration = 0.14f;

        [Serializable]
        private struct CutsceneSlide
        {
            public string Speaker;
            public string Dialogue;
            public Color PanelTint;
            public Color AccentA;
            public Color AccentB;

            public CutsceneSlide(string speaker, string dialogue, Color tint, Color a, Color b)
            {
                Speaker = speaker;
                Dialogue = dialogue;
                PanelTint = tint;
                AccentA = a;
                AccentB = b;
            }
        }

        // Capa pantalla completa real (100% viewport)
        private Canvas _cutsceneCanvas;
        private GameObject _fullscreenRoot;
        private Image _fullscreenArt;
        private AspectRatioFitter _fullscreenFitter;
        private Image _fadeCurtain;
        private Text _pageCounterText;

        // Capa viñeta vintage de respaldo (Cap. 2 y 3)
        private GameObject _cardRoot;
        private RectTransform _cardRect;
        private Image _panelArt;
        private Text _speakerText;
        private Text _dialogueText;

        private Coroutine _activeRoutine;
        private Action _onFinishCallback;
        private bool _isPlaying;
        private bool _isClosing;
        private bool _advanceRequested;
        private bool _skipRequested;
        private float _lastAdvanceTime = -10f;

        private readonly Dictionary<string, CutsceneSlide[]> _storyBook = new Dictionary<string, CutsceneSlide[]>();

        private void Awake()
        {
            BuildStoryBook();
        }

        private void Start()
        {
            MainMenuUI.EnsureEventSystem();
            BuildUI();

            if (LevelManager.Instance != null)
                LevelManager.Instance.RegisterCutsceneHandler(PlayCutscene);
        }

        private void Update()
        {
            if (!_isPlaying || _isClosing) return;

            // Animación elástica sutil solo en el modo tarjeta vintage (Cap. 2 y 3)
            if (_cardRoot != null && _cardRoot.activeSelf && _cardRect != null)
            {
                float t = Time.unscaledTime;
                float sx = 1f + Mathf.Sin(t * 5.2f) * 0.025f;
                float sy = 1f - Mathf.Sin(t * 5.2f) * 0.025f;
                float rot = Mathf.Sin(t * 2.6f) * 1.4f;
                _cardRect.localScale = new Vector3(sx, sy, 1f);
                _cardRect.localRotation = Quaternion.Euler(0f, 0f, rot);
            }

            // Opción de saltar toda la cinemática (ESC / Start en mando)
            if (Input.GetKeyDown(KeyCode.Escape) || MisifuInput.PausePressed)
            {
                _skipRequested = true;
                return;
            }

            // Avance de página con debounce real (Time.unscaledTime) para evitar saltarse 2 imágenes
            bool advancePressed =
                Input.GetKeyDown(KeyCode.Space) ||
                Input.GetKeyDown(KeyCode.Return) ||
                Input.GetKeyDown(KeyCode.KeypadEnter) ||
                Input.GetMouseButtonDown(0) ||
                MisifuInput.JumpPressed ||
                MisifuInput.SlashPressed;

            if (advancePressed && Time.unscaledTime - _lastAdvanceTime >= advanceDebounceSeconds)
            {
                _lastAdvanceTime = Time.unscaledTime;
                _advanceRequested = true;
            }
        }

        public void PlayCutscene(string key, Action onFinished = null)
        {
            if (_cutsceneCanvas == null)
                BuildUI();

            if (_activeRoutine != null)
                StopCoroutine(_activeRoutine);

            _onFinishCallback = onFinished;

            // Selección de páginas pantalla completa según la clave (intro de nivel, pre-jefe o final tras vencer al jefe)
            if (key == "cap3_boss_intro" && bossIntroSlides != null && bossIntroSlides.Length > 0)
            {
                _activeRoutine = StartCoroutine(PlayFullscreenPagesRoutine(bossIntroSlides, "¡A luchar!", playBossMusic: true));
                return;
            }

            if (key == "cap3_victory" && victorySlides != null && victorySlides.Length > 0)
            {
                _activeRoutine = StartCoroutine(PlayFullscreenPagesRoutine(victorySlides, "Ver resultados", playBossMusic: false));
                return;
            }

            if ((key == "cap1_intro" || key == "cap2_intro" || key == "cap3_intro")
                && fullscreenIntroSlides != null && fullscreenIntroSlides.Length > 0)
            {
                int ch = LevelManager.Instance != null ? LevelManager.Instance.ChapterNumber : 1;
                _activeRoutine = StartCoroutine(PlayFullscreenPagesRoutine(fullscreenIntroSlides, $"Comenzar Nivel {ch}", playBossMusic: false));
                return;
            }

            if (!_storyBook.TryGetValue(key, out CutsceneSlide[] slides) || slides.Length == 0)
            {
                onFinished?.Invoke();
                return;
            }

            _activeRoutine = StartCoroutine(PlayVintageSlidesRoutine(slides));
        }

        public void SkipCutscene()
        {
            if (!_isPlaying || _isClosing) return;
            _skipRequested = true;
        }

        #region Modo Pantalla Completa Real (Páginas Ilustradas)

        private IEnumerator PlayFullscreenPagesRoutine(Sprite[] pages, string finalPageHint, bool playBossMusic)
        {
            _isPlaying = true;
            _isClosing = false;
            _skipRequested = false;
            _advanceRequested = false;
            _lastAdvanceTime = Time.unscaledTime;

            // Bloquea controles, física y oculta el HUD, manteniendo sonando la música de fondo
            GameManager.Instance?.SetCutsceneActive(true);
            if (playBossMusic)
                AudioManager.Instance?.PlayBossMusic();
            else
            {
                int chapterNum = LevelManager.Instance != null ? LevelManager.Instance.ChapterNumber : (GameManager.Instance != null ? GameManager.Instance.CurrentChapter : 1);
                AudioManager.Instance?.PlayChapterMusic(chapterNum);
            }

            _cutsceneCanvas.enabled = true;
            _cardRoot.SetActive(false);
            _fullscreenRoot.SetActive(true);

            for (int i = 0; i < pages.Length; i++)
            {
                if (_skipRequested) break;
                Sprite page = pages[i];
                if (page == null) continue;

                // Fade rápido a negro entre páginas (salvo en la primera que aparece directo)
                if (i > 0)
                    yield return FadeCurtain(0f, 1f, pageFadeDuration * 0.7f);

                if (_skipRequested) break;

                ApplyFullscreenPage(page, i + 1, pages.Length, finalPageHint);
                yield return FadeCurtain(1f, 0f, pageFadeDuration);

                // Debounce inicial de página para que un toque largo no la salte al instante
                _lastAdvanceTime = Time.unscaledTime;
                _advanceRequested = false;

                while (!_advanceRequested && !_skipRequested)
                    yield return null;

                _advanceRequested = false;
            }

            // Cierre limpio con fade-out y espera de 1 frame anti-input-fantasma
            yield return CloseCutsceneCleanRoutine(useFadeOut: true);
        }

        private void ApplyFullscreenPage(Sprite page, int currentNumber, int totalPages, string finalPageHint)
        {
            _fullscreenArt.sprite = page;
            if (_fullscreenFitter != null && page.rect.height > 0f)
            {
                float ratio = page.rect.width / page.rect.height;
                _fullscreenFitter.aspectRatio = ratio;
                // Imágenes ultrawide (>1.85:1) usan FitInParent (cine) para no recortar texto lateral; 16:9 llenan 100%
                _fullscreenFitter.aspectMode = ratio > 1.85f
                    ? AspectRatioFitter.AspectMode.FitInParent
                    : AspectRatioFitter.AspectMode.EnvelopeParent;
            }

            if (_pageCounterText != null)
            {
                string nextHint = currentNumber < totalPages ? "Siguiente" : finalPageHint;
                _pageCounterText.text = $"{currentNumber} / {totalPages}   •   [ESPACIO / ENTER / CLIC / A] {nextHint}   •   [ESC / START] Saltar";
            }
        }

        private IEnumerator FadeCurtain(float fromAlpha, float toAlpha, float duration)
        {
            if (_fadeCurtain == null || duration <= 0.001f)
            {
                if (_fadeCurtain != null) _fadeCurtain.color = new Color(0f, 0f, 0f, toAlpha);
                yield break;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float a = Mathf.Lerp(fromAlpha, toAlpha, Mathf.Clamp01(elapsed / duration));
                _fadeCurtain.color = new Color(0f, 0f, 0f, a);
                yield return null;
            }
            _fadeCurtain.color = new Color(0f, 0f, 0f, toAlpha);
        }

        #endregion

        #region Modo Viñeta Vintage (Capítulos 2 y 3)

        private IEnumerator PlayVintageSlidesRoutine(CutsceneSlide[] slides)
        {
            _isPlaying = true;
            _isClosing = false;
            _skipRequested = false;
            _advanceRequested = false;
            _lastAdvanceTime = Time.unscaledTime;

            GameManager.Instance?.SetCutsceneActive(true);
            _cutsceneCanvas.enabled = true;
            _fullscreenRoot.SetActive(false);
            _cardRoot.SetActive(true);

            foreach (CutsceneSlide slide in slides)
            {
                if (_skipRequested) break;
                _advanceRequested = false;
                _speakerText.text = slide.Speaker;
                _panelArt.sprite = ProceduralAssetBuilder.TextureToSprite(
                    ProceduralAssetBuilder.CreateCutscenePanelTexture(slide.PanelTint, slide.AccentA, slide.AccentB));

                _dialogueText.text = "";
                for (int i = 0; i < slide.Dialogue.Length; i++)
                {
                    if (_skipRequested) break;
                    if (_advanceRequested)
                    {
                        _dialogueText.text = slide.Dialogue;
                        _advanceRequested = false;
                        break;
                    }
                    _dialogueText.text += slide.Dialogue[i];
                    yield return new WaitForSecondsRealtime(0.022f);
                }

                if (_skipRequested) break;
                yield return new WaitForSecondsRealtime(0.18f);
                _advanceRequested = false;
                while (!_advanceRequested && !_skipRequested)
                    yield return null;
            }

            yield return CloseCutsceneCleanRoutine(useFadeOut: false);
        }

        #endregion

        /// <summary>
        /// Cierra por completo la capa de cinemática y espera 1 frame antes de devolver el control
        /// al jugador para garantizar que la pulsación final NO dispare un salto ni un ataque accidental.
        /// </summary>
        private IEnumerator CloseCutsceneCleanRoutine(bool useFadeOut)
        {
            _isClosing = true;

            if (useFadeOut)
                yield return FadeCurtain(0f, 1f, 0.18f);

            if (_fullscreenRoot != null) _fullscreenRoot.SetActive(false);
            if (_cardRoot != null) _cardRoot.SetActive(false);
            if (_fadeCurtain != null) _fadeCurtain.color = new Color(0f, 0f, 0f, 0f);
            if (_cutsceneCanvas != null) _cutsceneCanvas.enabled = false;

            // Espera 1 frame completo para consumir el GetKeyDown / GetMouseButtonDown del cierre
            yield return null;

            _isPlaying = false;
            _isClosing = false;
            _activeRoutine = null;

            // Restaura física, controles y muestra el HUD del Nivel 1
            GameManager.Instance?.SetCutsceneActive(false);

            Action cb = _onFinishCallback;
            _onFinishCallback = null;
            cb?.Invoke();
        }

        #region Construcción de UI

        private void BuildUI()
        {
            _cutsceneCanvas = MainMenuUI.CreateScreenCanvas("Canvas_CutsceneCuphead", 50);
            Font font = MainMenuUI.GetSafeFont();

            // 1) Capa Pantalla Completa Real (100% viewport sin recuadros chicos)
            _fullscreenRoot = new GameObject("FullscreenCutsceneRoot", typeof(RectTransform), typeof(Image));
            _fullscreenRoot.transform.SetParent(_cutsceneCanvas.transform, false);
            MainMenuUI.StretchFull(_fullscreenRoot.GetComponent<RectTransform>());
            _fullscreenRoot.GetComponent<Image>().color = Color.black;

            GameObject imgGo = new GameObject("FullscreenPageArt", typeof(RectTransform), typeof(Image), typeof(AspectRatioFitter));
            imgGo.transform.SetParent(_fullscreenRoot.transform, false);
            MainMenuUI.StretchFull(imgGo.GetComponent<RectTransform>());
            _fullscreenArt = imgGo.GetComponent<Image>();
            _fullscreenArt.preserveAspect = true;
            _fullscreenArt.raycastTarget = false;
            _fullscreenFitter = imgGo.GetComponent<AspectRatioFitter>();
            _fullscreenFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            _fullscreenFitter.aspectRatio = 16f / 9f;

            // Barra inferior discreta para número de página y controles (no estorba el arte)
            GameObject footer = new GameObject("FooterBar", typeof(RectTransform), typeof(Image));
            footer.transform.SetParent(_fullscreenRoot.transform, false);
            RectTransform fRt = footer.GetComponent<RectTransform>();
            fRt.anchorMin = new Vector2(0f, 0f);
            fRt.anchorMax = new Vector2(1f, 0f);
            fRt.pivot = new Vector2(0.5f, 0f);
            fRt.anchoredPosition = Vector2.zero;
            fRt.sizeDelta = new Vector2(0f, 44f);
            footer.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.58f);

            _pageCounterText = MainMenuUI.CreateText(footer.transform, "PageCounter", "", font, 17, FontStyle.Bold,
                new Color(1f, 0.96f, 0.85f), new Vector2(-60f, 0f), new Vector2(960f, 34f), TextAnchor.MiddleCenter);
            _pageCounterText.raycastTarget = false;

            Button skipBtn = MainMenuUI.CreateButton(footer.transform, "Btn_SkipIntro", "SALTAR", font,
                new Vector2(560f, 0f), new Vector2(120f, 32f), new Color(0.28f, 0.24f, 0.24f, 0.9f), SkipCutscene);
            Text skipTxt = skipBtn.GetComponentInChildren<Text>();
            if (skipTxt != null) skipTxt.fontSize = 15;

            // Cortina negra de transición entre páginas
            GameObject fadeGo = new GameObject("FadeCurtain", typeof(RectTransform), typeof(Image));
            fadeGo.transform.SetParent(_fullscreenRoot.transform, false);
            MainMenuUI.StretchFull(fadeGo.GetComponent<RectTransform>());
            _fadeCurtain = fadeGo.GetComponent<Image>();
            _fadeCurtain.color = new Color(0f, 0f, 0f, 0f);
            _fadeCurtain.raycastTarget = false;

            _fullscreenRoot.SetActive(false);

            // 2) Capa Viñeta Vintage de respaldo (Capítulos 2 y 3)
            _cardRoot = new GameObject("VintageCardRoot", typeof(RectTransform), typeof(Image));
            _cardRoot.transform.SetParent(_cutsceneCanvas.transform, false);
            MainMenuUI.StretchFull(_cardRoot.GetComponent<RectTransform>());
            _cardRoot.GetComponent<Image>().color = new Color(0.04f, 0.03f, 0.05f, 0.88f);

            GameObject card = new GameObject("CupheadCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(_cardRoot.transform, false);
            _cardRect = card.GetComponent<RectTransform>();
            _cardRect.anchoredPosition = new Vector2(0f, 35f);
            _cardRect.sizeDelta = new Vector2(780f, 430f);
            card.GetComponent<Image>().color = new Color(0.96f, 0.91f, 0.78f);

            GameObject artGo = new GameObject("PanelArt", typeof(RectTransform), typeof(Image));
            artGo.transform.SetParent(card.transform, false);
            RectTransform artRt = artGo.GetComponent<RectTransform>();
            artRt.anchoredPosition = new Vector2(0f, 52f);
            artRt.sizeDelta = new Vector2(720f, 270f);
            _panelArt = artGo.GetComponent<Image>();

            _speakerText = MainMenuUI.CreateText(card.transform, "Speaker", "", font, 24, FontStyle.Bold,
                new Color(0.54f, 0.14f, 0.14f), new Vector2(0f, -104f), new Vector2(710f, 34f), TextAnchor.MiddleLeft);

            _dialogueText = MainMenuUI.CreateText(card.transform, "Dialogue", "", font, 21, FontStyle.Normal,
                ProceduralAssetBuilder.OutlineDark, new Vector2(0f, -158f), new Vector2(710f, 84f), TextAnchor.UpperLeft);

            MainMenuUI.CreateButton(_cardRoot.transform, "Btn_Siguiente", "SIGUIENTE (ESPACIO)", font,
                new Vector2(210f, -245f), new Vector2(280f, 46f), new Color(0.14f, 0.56f, 0.84f),
                () => _advanceRequested = true);

            MainMenuUI.CreateButton(_cardRoot.transform, "Btn_Saltar", "SALTAR", font,
                new Vector2(-240f, -245f), new Vector2(180f, 46f), new Color(0.40f, 0.36f, 0.34f),
                SkipCutscene);

            _cardRoot.SetActive(false);
            _cutsceneCanvas.enabled = false;
        }

        private void BuildStoryBook()
        {
            _storyBook["cap1_intro"] = new[]
            {
                new CutsceneSlide("CAPÍTULO 1 — LA CANTERA",
                    "Misifu descansaba tranquilo en casa cuando escuchó un ruido extraño afuera...",
                    new Color(0.86f, 0.58f, 0.38f), ProceduralAssetBuilder.MisifuFur, ProceduralAssetBuilder.DaytonaRoseGold)
            };

            _storyBook["cap2_intro"] = new[]
            {
                new CutsceneSlide("CAPÍTULO 2 — 2 DE AGOSTO",
                    "Tras vencer en La Cantera, Misifu llega a los callejones densos de la 2 de Agosto.",
                    new Color(0.20f, 0.30f, 0.56f), ProceduralAssetBuilder.MadridWhite, ProceduralAssetBuilder.MadridGold),
                new CutsceneSlide("¡A POR LA RAY GUN!",
                    "Entre los puestos hallarás una Ray Gun (dispara con B y recarga golpeando con C/V). ¡Esquiva las piedras de los cholos!",
                    new Color(0.22f, 0.38f, 0.30f), ProceduralAssetBuilder.RayGunRed, ProceduralAssetBuilder.RayGunGreen)
            };

            _storyBook["cap3_intro"] = new[]
            {
                new CutsceneSlide("CAPÍTULO 3 — TIERRA Y LIBERTAD (NOCHE)",
                    "Un cholo confesó dónde tienen a Alexander. Noche cerrada bajo los faros de luz: cuidado con los Perros con manoplas.",
                    new Color(0.08f, 0.10f, 0.22f), ProceduralAssetBuilder.MadridGold, ProceduralAssetBuilder.SaberCyanGlow),
                new CutsceneSlide("¡LA TRAICIÓN DEL GATO TUERCA!",
                    "Al fondo te espera el verdadero culpable: el Gato Tuerca, con camisa del Barça y sable rojo, buscando ser Rey de Tepic. ¡Rescata a Alexander!",
                    new Color(0.24f, 0.08f, 0.14f), ProceduralAssetBuilder.BarcaGarnet, ProceduralAssetBuilder.SaberRedGlow)
            };
        }

        #endregion
    }
}
