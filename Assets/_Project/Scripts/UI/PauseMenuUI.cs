using UnityEngine;
using UnityEngine.UI;
using MisifuAlRescate.Core;
using MisifuAlRescate.Player;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.UI
{
    /// <summary>
    /// Menú de Pausa de "Misifu al rescate" (Criterio 2 de la lista de cotejo):
    /// Pausa/Reanuda el juego e incluye Mapa del nivel en vivo, Controles de movimiento
    /// de Misifu y botón para Regresar al menú de inicio.
    /// </summary>
    public class PauseMenuUI : MonoBehaviour
    {
        [SerializeField] private Sprite mapFrameSprite;

        private GameObject _rootPanel;
        private GameObject _buttonsGroup;
        private GameObject _mapPanel;
        private GameObject _controlsPanel;

        private Text _mapChapterText;
        private Text _mapPercentText;
        private RectTransform _playerMapMarker;

        private void Start()
        {
            MainMenuUI.EnsureEventSystem();
            BuildPauseUI();

            if (GameManager.Instance != null)
                GameManager.Instance.OnPauseChanged += HandlePauseChanged;

            HandlePauseChanged(false);
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnPauseChanged -= HandlePauseChanged;
        }

        private void BuildPauseUI()
        {
            Canvas canvas = MainMenuUI.CreateScreenCanvas("Canvas_PauseMenu", 30);
            canvas.gameObject.AddComponent<GamepadMenuNavigator>();
            Font font = MainMenuUI.GetSafeFont();

            _rootPanel = new GameObject("Panel_Pausa", typeof(RectTransform), typeof(Image));
            _rootPanel.transform.SetParent(canvas.transform, false);
            MainMenuUI.StretchFull(_rootPanel.GetComponent<RectTransform>());
            _rootPanel.GetComponent<Image>().color = new Color(0.03f, 0.04f, 0.09f, 0.78f);

            // Caja central amplia para alojar también el diagrama visual del control estilo Cuphead
            GameObject box = new GameObject("Box_Pausa", typeof(RectTransform), typeof(Image));
            box.transform.SetParent(_rootPanel.transform, false);
            RectTransform boxRt = box.GetComponent<RectTransform>();
            boxRt.sizeDelta = new Vector2(880f, 540f);
            box.GetComponent<Image>().color = new Color(0.10f, 0.12f, 0.20f, 0.96f);

            MainMenuUI.CreateText(box.transform, "PauseTitle", "JUEGO EN PAUSA", font, 36, FontStyle.Bold,
                ProceduralAssetBuilder.MadridGold, new Vector2(0f, 224f), new Vector2(760f, 50f));

            // Grupo de botones principales de pausa
            _buttonsGroup = new GameObject("ButtonsGroup", typeof(RectTransform));
            _buttonsGroup.transform.SetParent(box.transform, false);
            MainMenuUI.StretchFull(_buttonsGroup.GetComponent<RectTransform>());

            MainMenuUI.CreateButton(_buttonsGroup.transform, "Btn_Reanudar", "REANUDAR", font,
                new Vector2(0f, 80f), new Vector2(340f, 52f), new Color(0.14f, 0.62f, 0.36f),
                () => GameManager.Instance?.SetPaused(false));

            MainMenuUI.CreateButton(_buttonsGroup.transform, "Btn_Mapa", "MAPA DEL NIVEL", font,
                new Vector2(0f, 12f), new Vector2(340f, 52f), new Color(0.16f, 0.48f, 0.80f),
                () => ShowSubPanel(showMap: true, showControls: false));

            MainMenuUI.CreateButton(_buttonsGroup.transform, "Btn_Controles", "CONTROLES DE MISIFU", font,
                new Vector2(0f, -56f), new Vector2(340f, 52f), new Color(0.76f, 0.52f, 0.14f),
                () => ShowSubPanel(showMap: false, showControls: true));

            MainMenuUI.CreateButton(_buttonsGroup.transform, "Btn_MenuInicio", "REGRESAR AL MENÚ DE INICIO", font,
                new Vector2(0f, -124f), new Vector2(340f, 52f), new Color(0.68f, 0.18f, 0.22f),
                () => GameManager.Instance?.LoadMainMenu());

            // Subpanel: MAPA DEL NIVEL
            _mapPanel = new GameObject("Panel_Mapa", typeof(RectTransform));
            _mapPanel.transform.SetParent(box.transform, false);
            MainMenuUI.StretchFull(_mapPanel.GetComponent<RectTransform>());

            _mapChapterText = MainMenuUI.CreateText(_mapPanel.transform, "MapChapter", "Capítulo actual", font, 24, FontStyle.Bold,
                Color.white, new Vector2(0f, 108f), new Vector2(540f, 36f));

            GameObject mapFrame = new GameObject("UI_Mapa_Marco", typeof(RectTransform), typeof(Image));
            mapFrame.transform.SetParent(_mapPanel.transform, false);
            RectTransform mfRt = mapFrame.GetComponent<RectTransform>();
            mfRt.anchoredPosition = new Vector2(0f, 10f);
            mfRt.sizeDelta = new Vector2(480f, 120f);
            Image mfImg = mapFrame.GetComponent<Image>();
            mfImg.sprite = mapFrameSprite != null
                ? mapFrameSprite
                : ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateMapFrameTexture());

            // Marcador de Misifu sobre la ruta del mapa (-200..+200 px)
            GameObject marker = new GameObject("PlayerMarker", typeof(RectTransform), typeof(Image));
            marker.transform.SetParent(mapFrame.transform, false);
            _playerMapMarker = marker.GetComponent<RectTransform>();
            _playerMapMarker.sizeDelta = new Vector2(26f, 26f);
            _playerMapMarker.anchoredPosition = new Vector2(-200f, 0f);
            marker.GetComponent<Image>().color = ProceduralAssetBuilder.MisifuFur;

            MainMenuUI.CreateText(mapFrame.transform, "StartLbl", "INICIO", font, 14, FontStyle.Bold,
                Color.white, new Vector2(-195f, -38f), new Vector2(80f, 24f));
            MainMenuUI.CreateText(mapFrame.transform, "EndLbl", "META / JEFE", font, 14, FontStyle.Bold,
                ProceduralAssetBuilder.MadridGold, new Vector2(180f, -38f), new Vector2(120f, 24f));

            _mapPercentText = MainMenuUI.CreateText(_mapPanel.transform, "MapPercent", "Avance: 0%", font, 20, FontStyle.Normal,
                new Color(0.75f, 0.92f, 1f), new Vector2(0f, -72f), new Vector2(460f, 30f));

            MainMenuUI.CreateButton(_mapPanel.transform, "Btn_CerrarMapa", "VOLVER A PAUSA", font,
                new Vector2(0f, -150f), new Vector2(240f, 44f), new Color(0.32f, 0.36f, 0.44f),
                () => ShowSubPanel(false, false));

            // Subpanel: CONTROLES (Diagrama visual del control PS5 estilo Cuphead + Xbox One/360 + Teclado)
            _controlsPanel = new GameObject("Panel_Controles", typeof(RectTransform));
            _controlsPanel.transform.SetParent(box.transform, false);
            MainMenuUI.StretchFull(_controlsPanel.GetComponent<RectTransform>());

            MainMenuUI.CreateText(_controlsPanel.transform, "ControlsHeader",
                "CONTROLES — PS5 (DUALSENSE)  |  XBOX ONE / 360  |  TECLADO", font, 21, FontStyle.Bold,
                ProceduralAssetBuilder.SaberCyanCore, new Vector2(0f, 168f), new Vector2(820f, 34f));

            // Ilustración central del control de PlayStation 5
            GameObject padGo = new GameObject("UI_Control_PS5", typeof(RectTransform), typeof(Image));
            padGo.transform.SetParent(_controlsPanel.transform, false);
            RectTransform padRt = padGo.GetComponent<RectTransform>();
            padRt.anchoredPosition = new Vector2(0f, 12f);
            padRt.sizeDelta = new Vector2(360f, 225f);
            Image padImg = padGo.GetComponent<Image>();
            padImg.sprite = ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreatePs5ControllerTexture());
            padImg.preserveAspect = true;

            // Etiquetas con líneas guía estilo Cuphead apuntando a cada botón del control PS5
            AddCallout(_controlsPanel.transform, font, new Vector2(-295f, 108f), new Vector2(-110f, 92f),
                "L2 / L1  (Xbox LT/LB · Tecla M)", "BLOQUEO (máx. 2)", ProceduralAssetBuilder.SaberCyanCore, TextAnchor.MiddleRight);

            AddCallout(_controlsPanel.transform, font, new Vector2(-295f, 24f), new Vector2(-115f, 28f),
                "CRUCETA / STICK IZQ.", "MOVERSE  [A/D · ←/→]", Color.white, TextAnchor.MiddleRight);

            AddCallout(_controlsPanel.transform, font, new Vector2(0f, 130f), new Vector2(56f, 68f),
                "OPTIONS  (Xbox Start · Esc/P)", "PAUSA", ProceduralAssetBuilder.MadridGold, TextAnchor.MiddleCenter);

            AddCallout(_controlsPanel.transform, font, new Vector2(295f, 114f), new Vector2(110f, 92f),
                "R2 / R1  (Xbox RT/RB · Tecla B)", "DISPARAR RAY GUN", ProceduralAssetBuilder.RayGunGreen, TextAnchor.MiddleLeft);

            AddCallout(_controlsPanel.transform, font, new Vector2(295f, 52f), new Vector2(102f, 56f),
                "△  (Xbox Y · Tecla V)", "ATAQUE FUERTE", new Color(0.24f, 0.92f, 0.65f), TextAnchor.MiddleLeft);

            AddCallout(_controlsPanel.transform, font, new Vector2(295f, -6f), new Vector2(124f, 34f),
                "○  (Xbox B · Tecla N)", "DASH TRONCO", new Color(1f, 0.42f, 0.42f), TextAnchor.MiddleLeft);

            AddCallout(_controlsPanel.transform, font, new Vector2(295f, -64f), new Vector2(82f, 34f),
                "□  (Xbox X · Tecla C)", "COMBO x3 (Sable)", new Color(0.96f, 0.56f, 0.84f), TextAnchor.MiddleLeft);

            AddCallout(_controlsPanel.transform, font, new Vector2(295f, -122f), new Vector2(102f, 14f),
                "✕  (Xbox A · Espacio/W)", "SALTAR / DOBLE SALTO", new Color(0.46f, 0.72f, 1f), TextAnchor.MiddleLeft);

            MainMenuUI.CreateText(_controlsPanel.transform, "KeyboardFooter",
                "Teclado rápido: A/D mover · Espacio saltar · C combo · V fuerte · B Ray Gun · N dash · M bloqueo",
                font, 15, FontStyle.Italic, new Color(0.84f, 0.88f, 0.96f), new Vector2(0f, -168f), new Vector2(820f, 26f));

            MainMenuUI.CreateButton(_controlsPanel.transform, "Btn_CerrarControles", "VOLVER A PAUSA", font,
                new Vector2(0f, -218f), new Vector2(240f, 44f), new Color(0.32f, 0.36f, 0.44f),
                () => ShowSubPanel(false, false));

            ShowSubPanel(false, false);
        }

        private static void AddCallout(Transform parent, Font font, Vector2 labelPos, Vector2 targetOnPad,
            string buttonTitle, string actionDesc, Color accent, TextAnchor align)
        {
            // Línea guía estilo Cuphead desde la etiqueta hasta el botón del mando
            Vector2 lineStart = align == TextAnchor.MiddleRight
                ? labelPos + new Vector2(118f, 0f)
                : (align == TextAnchor.MiddleLeft ? labelPos + new Vector2(-118f, 0f) : labelPos + new Vector2(0f, -22f));

            Vector2 diff = targetOnPad - lineStart;
            float dist = diff.magnitude;
            if (dist > 4f)
            {
                GameObject line = new GameObject("GuideLine", typeof(RectTransform), typeof(Image));
                line.transform.SetParent(parent, false);
                RectTransform lrt = line.GetComponent<RectTransform>();
                lrt.anchoredPosition = (lineStart + targetOnPad) * 0.5f;
                lrt.sizeDelta = new Vector2(dist, 2.5f);
                lrt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg);
                Image lImg = line.GetComponent<Image>();
                lImg.color = new Color(accent.r, accent.g, accent.b, 0.75f);
                lImg.raycastTarget = false;
            }

            // Punto de anclaje sobre el botón del control
            GameObject dot = new GameObject("GuideDot", typeof(RectTransform), typeof(Image));
            dot.transform.SetParent(parent, false);
            RectTransform drt = dot.GetComponent<RectTransform>();
            drt.anchoredPosition = targetOnPad;
            drt.sizeDelta = new Vector2(8f, 8f);
            Image dImg = dot.GetComponent<Image>();
            dImg.color = accent;
            dImg.raycastTarget = false;

            // Etiqueta de botón + acción
            MainMenuUI.CreateText(parent, "BtnLbl", $"{buttonTitle}\n{actionDesc}", font, 15, FontStyle.Bold,
                accent, labelPos, new Vector2(230f, 44f), align);
        }

        private void HandlePauseChanged(bool paused)
        {
            if (_rootPanel == null) return;
            _rootPanel.SetActive(paused);
            if (paused)
            {
                ShowSubPanel(false, false);
                RefreshMap();
            }
        }

        private void ShowSubPanel(bool showMap, bool showControls)
        {
            if (_buttonsGroup != null) _buttonsGroup.SetActive(!showMap && !showControls);
            if (_mapPanel != null) _mapPanel.SetActive(showMap);
            if (_controlsPanel != null) _controlsPanel.SetActive(showControls);
            if (showMap) RefreshMap();
        }

        private void RefreshMap()
        {
            float progress = LevelManager.Instance != null ? LevelManager.Instance.PlayerProgress01 : 0f;
            string title = LevelManager.Instance != null ? LevelManager.Instance.ChapterTitle : "Nivel actual";

            if (_mapChapterText != null) _mapChapterText.text = title;
            if (_mapPercentText != null) _mapPercentText.text = $"Avance de Misifu: {Mathf.RoundToInt(progress * 100f)}%";
            if (_playerMapMarker != null)
                _playerMapMarker.anchoredPosition = new Vector2(Mathf.Lerp(-200f, 200f, progress), 0f);
        }
    }
}
