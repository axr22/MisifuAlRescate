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

        private GameObject _mainPanel;
        private GameObject _levelsPanel;

        private void Start()
        {
            EnsureEventSystem();
            BuildMenuUI();
            AudioManager.Instance?.PlayMenuMusic();
        }

        private void BuildMenuUI()
        {
            Canvas canvas = CreateScreenCanvas("Canvas_MainMenu", 10);
            Font font = GetSafeFont();

            // Fondo temático a pantalla completa
            GameObject bgGo = new GameObject("UI_Bg_MenuPrincipal", typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(canvas.transform, false);
            StretchFull(bgGo.GetComponent<RectTransform>());
            Image bgImg = bgGo.GetComponent<Image>();
            bgImg.sprite = backgroundSprite != null
                ? backgroundSprite
                : ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateMainMenuBgTexture());
            bgImg.preserveAspect = false;

            // Viñeta oscura sutil para legibilidad
            GameObject overlay = new GameObject("Overlay", typeof(RectTransform), typeof(Image));
            overlay.transform.SetParent(canvas.transform, false);
            StretchFull(overlay.GetComponent<RectTransform>());
            overlay.GetComponent<Image>().color = new Color(0.04f, 0.04f, 0.08f, 0.42f);

            // Título principal
            Text title = CreateText(canvas.transform, "Title", "MISIFU AL RESCATE", font, 58, FontStyle.Bold,
                ProceduralAssetBuilder.MadridGold, new Vector2(0f, 185f), new Vector2(820f, 90f));
            Outline titleOutline = title.gameObject.AddComponent<Outline>();
            titleOutline.effectColor = ProceduralAssetBuilder.OutlineDark;
            titleOutline.effectDistance = new Vector2(3f, -3f);

            CreateText(canvas.transform, "Subtitle", "Aventura 2D en Tepic — Rescata a Alexander", font, 22, FontStyle.Italic,
                new Color(0.85f, 0.94f, 1f), new Vector2(0f, 125f), new Vector2(720f, 40f));

            // Panel de botones principales
            _mainPanel = new GameObject("Panel_Principal", typeof(RectTransform));
            _mainPanel.transform.SetParent(canvas.transform, false);
            StretchFull(_mainPanel.GetComponent<RectTransform>());

            CreateButton(_mainPanel.transform, "Btn_Iniciar", "INICIAR AVENTURA", font,
                new Vector2(0f, 25f), new Vector2(320f, 58f), new Color(0.12f, 0.56f, 0.86f),
                () => GameManager.Instance?.StartNewGame());

            CreateButton(_mainPanel.transform, "Btn_Niveles", "NIVELES (3 CAPÍTULOS)", font,
                new Vector2(0f, -50f), new Vector2(320f, 58f), new Color(0.82f, 0.56f, 0.14f),
                () => ShowLevelsPanel(true));

            CreateButton(_mainPanel.transform, "Btn_Salir", "SALIR", font,
                new Vector2(0f, -125f), new Vector2(320f, 58f), new Color(0.66f, 0.16f, 0.22f),
                () => GameManager.Instance?.QuitGame());

            // Panel selector de los 3 capítulos
            _levelsPanel = new GameObject("Panel_Niveles", typeof(RectTransform), typeof(Image));
            _levelsPanel.transform.SetParent(canvas.transform, false);
            RectTransform lpRect = _levelsPanel.GetComponent<RectTransform>();
            lpRect.sizeDelta = new Vector2(560f, 340f);
            lpRect.anchoredPosition = new Vector2(0f, -30f);
            _levelsPanel.GetComponent<Image>().color = new Color(0.08f, 0.10f, 0.18f, 0.92f);

            CreateText(_levelsPanel.transform, "LevelsHeader", "SELECCIONA UN CAPÍTULO", font, 28, FontStyle.Bold,
                ProceduralAssetBuilder.MadridGold, new Vector2(0f, 128f), new Vector2(500f, 44f));

            CreateButton(_levelsPanel.transform, "Btn_Cap1", "Capítulo 1: La Cantera (Obra en construcción)", font,
                new Vector2(0f, 58f), new Vector2(480f, 50f), new Color(0.68f, 0.34f, 0.20f),
                () => GameManager.Instance?.LoadChapter(1));

            CreateButton(_levelsPanel.transform, "Btn_Cap2", "Capítulo 2: 2 de Agosto (Barrio de Cholos)", font,
                new Vector2(0f, -4f), new Vector2(480f, 50f), new Color(0.20f, 0.54f, 0.50f),
                () => GameManager.Instance?.LoadChapter(2));

            CreateButton(_levelsPanel.transform, "Btn_Cap3", "Capítulo 3: Tierra y Libertad (Noche y Jefe Final)", font,
                new Vector2(0f, -66f), new Vector2(480f, 50f), new Color(0.22f, 0.20f, 0.46f),
                () => GameManager.Instance?.LoadChapter(3));

            CreateButton(_levelsPanel.transform, "Btn_Volver", "VOLVER", font,
                new Vector2(0f, -128f), new Vector2(220f, 44f), new Color(0.35f, 0.36f, 0.42f),
                () => ShowLevelsPanel(false));

            ShowLevelsPanel(false);
        }

        private void ShowLevelsPanel(bool showLevels)
        {
            if (_mainPanel != null) _mainPanel.SetActive(!showLevels);
            if (_levelsPanel != null) _levelsPanel.SetActive(showLevels);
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
