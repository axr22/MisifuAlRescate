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
    /// Escenas narrativas estilo Cuphead (Criterio 3): paneles/viñetas vintage animadas con
    /// movimiento elástico expresivo, texto máquina de escribir y soporte para todas las
    /// transiciones clave de la historia de "Misifu al rescate".
    /// </summary>
    public class CutsceneCupheadUI : MonoBehaviour
    {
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

        private GameObject _rootPanel;
        private RectTransform _cardRect;
        private Image _panelArt;
        private Text _speakerText;
        private Text _dialogueText;

        private Coroutine _activeRoutine;
        private Action _onFinishCallback;
        private bool _advanceRequested;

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
            if (_rootPanel == null || !_rootPanel.activeSelf) return;

            // Movimiento expresivo estilo Cuphead (squash & stretch elástico + leve balanceo vintage)
            if (_cardRect != null)
            {
                float t = Time.unscaledTime;
                float sx = 1f + Mathf.Sin(t * 5.2f) * 0.025f;
                float sy = 1f - Mathf.Sin(t * 5.2f) * 0.025f;
                float rot = Mathf.Sin(t * 2.6f) * 1.4f;
                _cardRect.localScale = new Vector3(sx, sy, 1f);
                _cardRect.localRotation = Quaternion.Euler(0f, 0f, rot);
            }

            if (MisifuInput.JumpPressed || MisifuInput.SlashPressed)
                _advanceRequested = true;
        }

        public void PlayCutscene(string key, Action onFinished = null)
        {
            if (!_storyBook.TryGetValue(key, out CutsceneSlide[] slides) || slides.Length == 0)
            {
                onFinished?.Invoke();
                return;
            }

            if (_activeRoutine != null)
                StopCoroutine(_activeRoutine);

            _onFinishCallback = onFinished;
            _activeRoutine = StartCoroutine(PlaySlidesRoutine(slides));
        }

        public void SkipCutscene()
        {
            if (_activeRoutine != null)
            {
                StopCoroutine(_activeRoutine);
                _activeRoutine = null;
            }
            CloseCutscene();
        }

        private IEnumerator PlaySlidesRoutine(CutsceneSlide[] slides)
        {
            GameManager.Instance?.SetCutsceneActive(true);
            _rootPanel.SetActive(true);

            foreach (CutsceneSlide slide in slides)
            {
                _advanceRequested = false;
                _speakerText.text = slide.Speaker;
                _panelArt.sprite = ProceduralAssetBuilder.TextureToSprite(
                    ProceduralAssetBuilder.CreateCutscenePanelTexture(slide.PanelTint, slide.AccentA, slide.AccentB));

                // Efecto máquina de escribir
                _dialogueText.text = "";
                for (int i = 0; i < slide.Dialogue.Length; i++)
                {
                    if (_advanceRequested)
                    {
                        _dialogueText.text = slide.Dialogue;
                        _advanceRequested = false;
                        break;
                    }
                    _dialogueText.text += slide.Dialogue[i];
                    yield return new WaitForSecondsRealtime(0.022f);
                }

                // Esperar confirmación del jugador para pasar a la siguiente viñeta
                yield return new WaitForSecondsRealtime(0.18f);
                _advanceRequested = false;
                while (!_advanceRequested)
                    yield return null;
            }

            _activeRoutine = null;
            CloseCutscene();
        }

        private void CloseCutscene()
        {
            if (_rootPanel != null) _rootPanel.SetActive(false);
            GameManager.Instance?.SetCutsceneActive(false);

            Action cb = _onFinishCallback;
            _onFinishCallback = null;
            cb?.Invoke();
        }

        private void BuildUI()
        {
            Canvas canvas = MainMenuUI.CreateScreenCanvas("Canvas_CutsceneCuphead", 40);
            Font font = MainMenuUI.GetSafeFont();

            _rootPanel = new GameObject("CutsceneRoot", typeof(RectTransform), typeof(Image));
            _rootPanel.transform.SetParent(canvas.transform, false);
            MainMenuUI.StretchFull(_rootPanel.GetComponent<RectTransform>());
            _rootPanel.GetComponent<Image>().color = new Color(0.04f, 0.03f, 0.05f, 0.88f);

            // Tarjeta animada estilo viñeta vintage
            GameObject card = new GameObject("CupheadCard", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(_rootPanel.transform, false);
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

            MainMenuUI.CreateButton(_rootPanel.transform, "Btn_Siguiente", "SIGUIENTE (ESPACIO)", font,
                new Vector2(210f, -245f), new Vector2(280f, 46f), new Color(0.14f, 0.56f, 0.84f),
                () => _advanceRequested = true);

            MainMenuUI.CreateButton(_rootPanel.transform, "Btn_Saltar", "SALTAR", font,
                new Vector2(-240f, -245f), new Vector2(180f, 46f), new Color(0.40f, 0.36f, 0.34f),
                SkipCutscene);

            _rootPanel.SetActive(false);
        }

        private void BuildStoryBook()
        {
            _storyBook["cap1_intro"] = new[]
            {
                new CutsceneSlide("CAPÍTULO 1 — LA CANTERA",
                    "Misifu descansaba tranquilo en casa cuando escuchó un ruido extraño afuera...",
                    new Color(0.86f, 0.58f, 0.38f), ProceduralAssetBuilder.MisifuFur, ProceduralAssetBuilder.DaytonaRoseGold),
                new CutsceneSlide("GATO TUERCA (PISTA FALSA)",
                    "¡Misifu! Unos tipos con placas se acaban de llevar a Alexander rumbo a La Cantera. ¡Corre!",
                    new Color(0.32f, 0.36f, 0.58f), ProceduralAssetBuilder.BarcaBlue, ProceduralAssetBuilder.MisifuFur),
                new CutsceneSlide("MISIFU AL RESCATE",
                    "Misifu toma el sable láser de Alexander, ajusta su Daytona rose gold y sale a toda velocidad.",
                    new Color(0.24f, 0.44f, 0.68f), ProceduralAssetBuilder.SaberCyanGlow, ProceduralAssetBuilder.DaytonaRoseGold)
            };

            _storyBook["cap1_outro"] = new[]
            {
                new CutsceneSlide("¡LA CANTERA SUPERADA!",
                    "Los Gatos de ATR cayeron ante el sable láser. Misifu se pone la camisa del Real Madrid y sigue el rastro hacia la 2 de Agosto.",
                    new Color(0.20f, 0.30f, 0.56f), ProceduralAssetBuilder.MadridWhite, ProceduralAssetBuilder.MadridGold)
            };

            _storyBook["cap2_intro"] = new[]
            {
                new CutsceneSlide("CAPÍTULO 2 — 2 DE AGOSTO",
                    "Callejones densos, puestos callejeros y cholos vigilando cada esquina. ¡Esquiva sus piedras con tu dash de tronco!",
                    new Color(0.58f, 0.30f, 0.32f), ProceduralAssetBuilder.AtrAmber, ProceduralAssetBuilder.MisifuFur)
            };

            _storyBook["cap2_raygun"] = new[]
            {
                new CutsceneSlide("¡RAY GUN ENCONTRADA!",
                    "Misifu encuentra una Ray Gun brillante entre los puestos. Dispara con K / Clic derecho y recarga munición golpeando enemigos con el sable láser.",
                    new Color(0.22f, 0.38f, 0.30f), ProceduralAssetBuilder.RayGunRed, ProceduralAssetBuilder.RayGunGreen)
            };

            _storyBook["cap2_outro"] = new[]
            {
                new CutsceneSlide("LA PISTA DEL CHOLO",
                    "«¡Ya párale, gato! A Alexander se lo llevaron a Tierra y Libertad... pero de noche esa colonia está pesada.»",
                    new Color(0.24f, 0.24f, 0.38f), ProceduralAssetBuilder.MisifuFur, ProceduralAssetBuilder.AtrAmber)
            };

            _storyBook["cap3_intro"] = new[]
            {
                new CutsceneSlide("CAPÍTULO 3 — TIERRA Y LIBERTAD",
                    "Noche cerrada iluminada solo por faros de luz. Cuidado con los Perros con manoplas y junta corazones extra en el camino.",
                    new Color(0.08f, 0.10f, 0.22f), ProceduralAssetBuilder.MadridGold, ProceduralAssetBuilder.SaberCyanGlow)
            };

            _storyBook["cap3_boss_betrayal"] = new[]
            {
                new CutsceneSlide("¡TRAICIÓN DEL GATO TUERCA!",
                    "«¡Caíste redondo, Misifu! Yo planeé todo desde el inicio. Con la camisa del Barça y mi sable rojo seré el único Rey de Tepic.»",
                    new Color(0.24f, 0.08f, 0.14f), ProceduralAssetBuilder.BarcaGarnet, ProceduralAssetBuilder.SaberRedGlow)
            };

            _storyBook["cap3_rescue"] = new[]
            {
                new CutsceneSlide("¡ALEXANDER RESCATADO!",
                    "El Gato Tuerca cae derrotado bajo los faros de Tierra y Libertad. Misifu libera a Alexander y ambos regresan victoriosos a casa.",
                    new Color(0.18f, 0.46f, 0.56f), ProceduralAssetBuilder.MisifuFur, ProceduralAssetBuilder.MadridGold)
            };
        }
    }
}
