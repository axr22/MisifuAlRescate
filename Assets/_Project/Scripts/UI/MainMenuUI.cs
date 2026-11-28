using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MisifuAlRescate.Core;
using MisifuAlRescate.Tools;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace MisifuAlRescate.UI
{
    /// <summary>
    /// Menú Principal de "Misifu al rescate" (Criterio 1 de la lista de cotejo):
    /// Título temático, fondo a pantalla completa y botones funcionales de
    /// Iniciar, Niveles (selector de los 3 capítulos) y Salir.
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private Sprite backgroundSprite;
        [SerializeField] private Sprite logoSprite;
        [SerializeField] private Sprite starIconSprite;
        [SerializeField] private Sprite btnIniciarSprite;
        [SerializeField] private Sprite btnNivelesSprite;
        [SerializeField] private Sprite btnSalirSprite;

        private GameObject _mainPanel;
        private GameObject _levelsPanel;
        private RectTransform _logoRect;
        private Text _totalStarsText;
        private readonly Image[,] _chapterStarIcons = new Image[3, 3];
        private readonly Text[] _chapterStarLabels = new Text[3];
        private Sprite _resolvedStar;

        private void Start()
        {
            EnsureEventSystem();
            BuildMenuUI();
            AudioManager.Instance?.PlayMenuMusic();
        }

        private void Update()
        {
            if (_logoRect != null && _logoRect.gameObject.activeInHierarchy)
            {
                float s = 1f + Mathf.Sin(Time.unscaledTime * 2.2f) * 0.025f;
                _logoRect.localScale = new Vector3(s, s, 1f);
            }
        }

        private void BuildMenuUI()
        {
            Canvas canvas = CreateScreenCanvas("Canvas_MainMenu", 10);
            canvas.gameObject.AddComponent<GamepadMenuNavigator>();
            Font font = GetSafeFont();

            // Fondo temático a pantalla completa (mantiene proporción real sin deformar la portada)
            GameObject bgGo = new GameObject("UI_Bg_MenuPrincipal", typeof(RectTransform), typeof(Image), typeof(AspectRatioFitter));
            bgGo.transform.SetParent(canvas.transform, false);
            StretchFull(bgGo.GetComponent<RectTransform>());
            Image bgImg = bgGo.GetComponent<Image>();
            bgImg.sprite = backgroundSprite != null
                ? backgroundSprite
                : ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateMainMenuBgTexture());
            bgImg.preserveAspect = true;
            AspectRatioFitter bgFitter = bgGo.GetComponent<AspectRatioFitter>();
            bgFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            if (bgImg.sprite != null && bgImg.sprite.rect.height > 0f)
                bgFitter.aspectRatio = bgImg.sprite.rect.width / bgImg.sprite.rect.height;

            // Viñeta oscura sutil para legibilidad sin opacar la portada
            GameObject overlay = new GameObject("Overlay", typeof(RectTransform), typeof(Image));
            overlay.transform.SetParent(canvas.transform, false);
            StretchFull(overlay.GetComponent<RectTransform>());
            overlay.GetComponent<Image>().color = new Color(0.04f, 0.04f, 0.08f, 0.24f);

            // Logo principal del juego (o título de respaldo si no hay logo asignado)
            if (logoSprite != null)
            {
                GameObject logoGo = new GameObject("UI_Logo_MisifuAlRescate", typeof(RectTransform), typeof(Image));
                logoGo.transform.SetParent(canvas.transform, false);
                _logoRect = logoGo.GetComponent<RectTransform>();
                _logoRect.anchoredPosition = new Vector2(0f, 168f);
                _logoRect.sizeDelta = new Vector2(540f, 350f);
                Image logoImg = logoGo.GetComponent<Image>();
                logoImg.sprite = logoSprite;
                logoImg.preserveAspect = true;
                logoImg.raycastTarget = false;
            }
            else
            {
                Text title = CreateText(canvas.transform, "Title", "MISIFU AL RESCATE", font, 58, FontStyle.Bold,
                    ProceduralAssetBuilder.MadridGold, new Vector2(0f, 185f), new Vector2(820f, 90f));
                Outline titleOutline = title.gameObject.AddComponent<Outline>();
                titleOutline.effectColor = ProceduralAssetBuilder.OutlineDark;
                titleOutline.effectDistance = new Vector2(3f, -3f);

                CreateText(canvas.transform, "Subtitle", "Aventura 2D en Tepic — Rescata a Alexander", font, 22, FontStyle.Italic,
                    new Color(0.85f, 0.94f, 1f), new Vector2(0f, 125f), new Vector2(720f, 40f));
            }

            // Panel de botones principales (debajo del logo)
            _mainPanel = new GameObject("Panel_Principal", typeof(RectTransform));
            _mainPanel.transform.SetParent(canvas.transform, false);
            StretchFull(_mainPanel.GetComponent<RectTransform>());

            float btnBaseY = logoSprite != null ? -64f : 25f;
            if (btnIniciarSprite != null)
                CreateSpriteButton(_mainPanel.transform, "Btn_Iniciar", btnIniciarSprite,
                    new Vector2(0f, btnBaseY), new Vector2(360f, 84f), () => GameManager.Instance?.StartNewGame());
            else
                CreateButton(_mainPanel.transform, "Btn_Iniciar", "INICIAR AVENTURA", font,
                    new Vector2(0f, btnBaseY), new Vector2(330f, 56f), new Color(0.12f, 0.56f, 0.86f),
                    () => GameManager.Instance?.StartNewGame());

            if (btnNivelesSprite != null)
                CreateSpriteButton(_mainPanel.transform, "Btn_Niveles", btnNivelesSprite,
                    new Vector2(0f, btnBaseY - 84f), new Vector2(360f, 84f), () => ShowLevelsPanel(true));
            else
                CreateButton(_mainPanel.transform, "Btn_Niveles", "NIVELES (3 CAPÍTULOS)", font,
                    new Vector2(0f, btnBaseY - 70f), new Vector2(330f, 56f), new Color(0.82f, 0.56f, 0.14f),
                    () => ShowLevelsPanel(true));

            if (btnSalirSprite != null)
                CreateSpriteButton(_mainPanel.transform, "Btn_Salir", btnSalirSprite,
                    new Vector2(0f, btnBaseY - 166f), new Vector2(225f, 76f), () => GameManager.Instance?.QuitGame());
            else
                CreateButton(_mainPanel.transform, "Btn_Salir", "SALIR", font,
                    new Vector2(0f, btnBaseY - 140f), new Vector2(330f, 56f), new Color(0.66f, 0.16f, 0.22f),
                    () => GameManager.Instance?.QuitGame());

            // Panel selector de los 3 capítulos con estrellas guardadas
            _resolvedStar = starIconSprite != null ? starIconSprite : CreateMenuStarSprite();

            _levelsPanel = new GameObject("Panel_Niveles", typeof(RectTransform), typeof(Image));
            _levelsPanel.transform.SetParent(canvas.transform, false);
            RectTransform lpRect = _levelsPanel.GetComponent<RectTransform>();
            lpRect.sizeDelta = new Vector2(740f, 390f);
            lpRect.anchoredPosition = new Vector2(0f, -28f);
            _levelsPanel.GetComponent<Image>().color = new Color(0.08f, 0.10f, 0.18f, 0.94f);

            CreateText(_levelsPanel.transform, "LevelsHeader", "SELECCIONA UN CAPÍTULO", font, 28, FontStyle.Bold,
                ProceduralAssetBuilder.MadridGold, new Vector2(0f, 152f), new Vector2(640f, 40f));

            _totalStarsText = CreateText(_levelsPanel.transform, "TotalStarsText", "ESTRELLAS TOTALES: 0 / 9", font, 18, FontStyle.Bold,
                new Color(1f, 0.92f, 0.55f), new Vector2(0f, 118f), new Vector2(420f, 28f));

            BuildChapterRow(_levelsPanel.transform, 1, "Capítulo 1: La Cantera (Obra en construcción)",
                56f, new Color(0.68f, 0.34f, 0.20f), font);
            BuildChapterRow(_levelsPanel.transform, 2, "Capítulo 2: 2 de Agosto (Barrio de Cholos)",
                -14f, new Color(0.20f, 0.54f, 0.50f), font);
            BuildChapterRow(_levelsPanel.transform, 3, "Capítulo 3: Tierra y Libertad (Noche y Jefe Final)",
                -84f, new Color(0.22f, 0.20f, 0.46f), font);

            CreateButton(_levelsPanel.transform, "Btn_Volver", "VOLVER", font,
                new Vector2(0f, -152f), new Vector2(220f, 44f), new Color(0.35f, 0.36f, 0.42f),
                () => ShowLevelsPanel(false));

            RefreshLevelStarsDisplay();
            ShowLevelsPanel(false);
        }

        private void BuildChapterRow(Transform parent, int chapter, string label, float posY, Color btnColor, Font font)
        {
            CreateButton(parent, $"Btn_Cap{chapter}", label, font,
                new Vector2(-95f, posY), new Vector2(490f, 54f), btnColor,
                () => GameManager.Instance?.LoadChapter(chapter));

            // 3 Estrellas guardadas a la derecha del botón
            int rowIdx = chapter - 1;
            for (int s = 0; s < 3; s++)
            {
                GameObject st = new GameObject($"Cap{chapter}_Star_{s}", typeof(RectTransform), typeof(Image));
                st.transform.SetParent(parent, false);
                RectTransform stRt = st.GetComponent<RectTransform>();
                stRt.anchoredPosition = new Vector2(186f + s * 42f, posY);
                stRt.sizeDelta = new Vector2(38f, 38f);
                Image img = st.GetComponent<Image>();
                img.sprite = _resolvedStar;
                _chapterStarIcons[rowIdx, s] = img;
            }

            _chapterStarLabels[rowIdx] = CreateText(parent, $"Cap{chapter}_StarCount", "0/3", font, 17, FontStyle.Bold,
                ProceduralAssetBuilder.MadridGold, new Vector2(326f, posY), new Vector2(56f, 32f));
        }

        private void RefreshLevelStarsDisplay()
        {
            for (int c = 1; c <= 3; c++)
            {
                int best = GameManager.GetBestStarsForChapter(c);
                int rowIdx = c - 1;
                for (int s = 0; s < 3; s++)
                {
                    if (_chapterStarIcons[rowIdx, s] != null)
                    {
                        _chapterStarIcons[rowIdx, s].color = s < best
                            ? Color.white
                            : new Color(0.22f, 0.22f, 0.28f, 0.42f);
                    }
                }
                if (_chapterStarLabels[rowIdx] != null)
                {
                    _chapterStarLabels[rowIdx].text = $"{best}/3";
                    _chapterStarLabels[rowIdx].color = best >= 3
                        ? ProceduralAssetBuilder.MadridGold
                        : new Color(0.78f, 0.80f, 0.86f);
                }
            }

            if (_totalStarsText != null)
                _totalStarsText.text = $"ESTRELLAS TOTALES: {GameManager.GetTotalBestStars()} / 9";
        }

        private void ShowLevelsPanel(bool showLevels)
        {
            if (showLevels) RefreshLevelStarsDisplay();
            if (_mainPanel != null) _mainPanel.SetActive(!showLevels);
            if (_logoRect != null) _logoRect.gameObject.SetActive(!showLevels);
            if (_levelsPanel != null) _levelsPanel.SetActive(showLevels);
        }

        private static Sprite CreateMenuStarSprite()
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

        #region Helpers UI Compartidos

        public static Font GetSafeFont()
        {
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (f == null) f = Font.CreateDynamicFontFromOSFont("Arial", 24);
            return f;
        }

        public static void EnsureEventSystem()
        {
#if UNITY_2023_1_OR_NEWER
            if (FindFirstObjectByType<EventSystem>() != null) return;
#else
            if (FindObjectOfType<EventSystem>() != null) return;
#endif
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }

        public static Canvas CreateScreenCanvas(string name, int sortOrder)
        {
            GameObject go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas c = go.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = sortOrder;

            CanvasScaler scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;
            return c;
        }

        public static void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        public static Text CreateText(Transform parent, string name, string content, Font font, int size,
            FontStyle style, Color color, Vector2 anchoredPos, Vector2 sizeDelta, TextAnchor align = TextAnchor.MiddleCenter)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;

            Text txt = go.GetComponent<Text>();
            txt.text = content;
            txt.font = font;
            txt.fontSize = size;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = align;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            return txt;
        }

        public static Button CreateSpriteButton(Transform parent, string name, Sprite sprite,
            Vector2 anchoredPos, Vector2 sizeDelta, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;

            Image img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.color = Color.white;

            Button btn = go.GetComponent<Button>();
            ColorBlock colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colors.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            btn.colors = colors;
            btn.onClick.AddListener(onClick);
            return btn;
        }

        public static Button CreateButton(Transform parent, string name, string label, Font font,
            Vector2 anchoredPos, Vector2 sizeDelta, Color bgColor, UnityEngine.Events.UnityAction onClick)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;

            Image img = go.GetComponent<Image>();
            img.color = bgColor;

            Button btn = go.GetComponent<Button>();
            ColorBlock colors = btn.colors;
            colors.highlightedColor = bgColor * 1.18f;
            colors.pressedColor = bgColor * 0.82f;
            btn.colors = colors;
            btn.onClick.AddListener(onClick);

            Text txt = CreateText(go.transform, "Label", label, font, 20, FontStyle.Bold, Color.white, Vector2.zero, sizeDelta);
            txt.raycastTarget = false;
            return btn;
        }

        #endregion
    }
}
