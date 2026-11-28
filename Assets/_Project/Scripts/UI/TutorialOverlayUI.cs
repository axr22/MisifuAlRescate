using UnityEngine;
using UnityEngine.UI;
using MisifuAlRescate.Core;
using MisifuAlRescate.Player;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.UI
{
    /// <summary>
    /// Guía tutorial interactiva paso a paso (priorizando mando de Xbox One / 360 + respaldo teclado):
    /// - Nivel 1: guía en orden (Moverse -> Saltar/Doble Salto -> Combo X -> Fuerte Y -> Dash B -> Escudo LB/LT).
    /// - Nivel 2: indica cómo disparar la nueva Ray Gun con RB / RT (Teclado: B) y recargarla con X / Y.
    /// Se oculta automáticamente durante cinemáticas, pausa o pantallas de fin.
    /// </summary>
    public class TutorialOverlayUI : MonoBehaviour
    {
        [SerializeField] private int tutorialChapter = 1;

        private Canvas _canvas;
        private GameObject _bannerBox;
        private Text _stepBadgeText;
        private Text _titleText;
        private Text _detailText;
        private Image _bannerBg;

        private int _stepIndex;
        private float _stepProgressTimer;
        private float _completeFlashTimer;
        private bool _stepJustCompleted;
        private bool _finished;
        private float _finishHideAt;

        public void Configure(int chapter)
        {
            tutorialChapter = chapter;
        }

        private void Start()
        {
            if (tutorialChapter != 1 && tutorialChapter != 2)
            {
                enabled = false;
                return;
            }

            BuildUI();
            ApplyCurrentStepText();
        }

        private void Update()
        {
            if (_canvas == null || _finished)
            {
                if (_finished && _canvas != null && Time.time >= _finishHideAt)
                    _canvas.enabled = false;
                return;
            }

            GameManager gm = GameManager.Instance;
            bool shouldHide = gm != null && (gm.IsCutsceneActive || gm.IsPaused || gm.IsGameOver || gm.IsLevelComplete || gm.IsVictory);
            if (_canvas.enabled == shouldHide)
                _canvas.enabled = !shouldHide;

            if (shouldHide) return;

            // Breve destello verde de confirmación antes de pasar al siguiente paso
            if (_stepJustCompleted)
            {
                _completeFlashTimer -= Time.deltaTime;
                if (_completeFlashTimer <= 0f)
                {
                    _stepJustCompleted = false;
                    AdvanceStep();
                }
                return;
            }

            if (tutorialChapter == 1)
                EvaluateLevel1Step();
            else if (tutorialChapter == 2)
                EvaluateLevel2Step();
        }

        private void EvaluateLevel1Step()
        {
            switch (_stepIndex)
            {
                case 0: // Moverse (Stick o Cruz)
                    if (Mathf.Abs(MisifuInput.Horizontal) > 0.25f)
                    {
                        _stepProgressTimer += Time.deltaTime;
                        if (_stepProgressTimer >= 0.35f) MarkStepDone();
                    }
                    break;

                case 1: // Saltar / Doble salto (Xbox A)
                    if (MisifuInput.JumpPressed) MarkStepDone();
                    break;

                case 2: // Combo básico x3 (Xbox X)
                    if (MisifuInput.SlashPressed) MarkStepDone();
                    break;

                case 3: // Ataque fuerte (Xbox Y)
                    if (MisifuInput.HeavyAttackPressed) MarkStepDone();
                    break;

                case 4: // Dash con tronco (Xbox B)
                    if (MisifuInput.DashPressed) MarkStepDone();
                    break;

                case 5: // Escudo / Bloqueo (Xbox LB / LT)
                    if (MisifuInput.BlockHeld)
                    {
                        _stepProgressTimer += Time.deltaTime;
                        if (_stepProgressTimer >= 0.25f) MarkStepDone();
                    }
                    break;
            }
        }

        private void EvaluateLevel2Step()
        {
            GameManager gm = GameManager.Instance;
            bool hasGun = gm != null && gm.HasRayGun;

            // Paso 0: Disparar la Ray Gun (espera a que la recoja o ya la tenga, y al disparar completa)
            if (hasGun && MisifuInput.ShootPressed)
            {
                MarkStepDone();
            }
        }

        private void MarkStepDone()
        {
            _stepJustCompleted = true;
            _stepProgressTimer = 0f;
            _completeFlashTimer = 0.75f;
            if (_bannerBg != null) _bannerBg.color = new Color(0.08f, 0.36f, 0.20f, 0.92f);
            if (_stepBadgeText != null)
            {
                _stepBadgeText.text = "✓ ¡BIEN HECHO!";
                _stepBadgeText.color = new Color(0.45f, 1f, 0.58f);
            }
            AudioManager.Instance?.PlaySfx(SfxType.Pickup, 0.15f);
        }

        private void AdvanceStep()
        {
            _stepIndex++;
            int maxSteps = tutorialChapter == 1 ? 6 : 1;
            if (_stepIndex >= maxSteps)
            {
                _finished = true;
                _finishHideAt = Time.time + 2.6f;
                if (_bannerBg != null) _bannerBg.color = new Color(0.10f, 0.24f, 0.16f, 0.90f);
                if (_stepBadgeText != null)
                {
                    _stepBadgeText.text = "✓ TUTORIAL COMPLETADO";
                    _stepBadgeText.color = ProceduralAssetBuilder.MadridGold;
                }
                if (_titleText != null)
                    _titleText.text = tutorialChapter == 1
                        ? "¡Ya dominas a Misifú! Avanza por La Cantera."
                        : "¡Ray Gun lista! Recarga munición golpeando con [X] o [Y].";
                if (_detailText != null)
                    _detailText.text = "Puedes revisar todos los controles en cualquier momento en PAUSA (Start / Esc).";
                return;
            }

            if (_bannerBg != null) _bannerBg.color = new Color(0.06f, 0.08f, 0.15f, 0.88f);
            ApplyCurrentStepText();
        }

        private void ApplyCurrentStepText()
        {
            if (_stepBadgeText == null || _titleText == null || _detailText == null) return;
            _stepBadgeText.color = ProceduralAssetBuilder.MadridGold;

            if (tutorialChapter == 1)
            {
                _stepBadgeText.text = $"GUÍA DE CONTROLES ({_stepIndex + 1} / 6)  —  MANDO XBOX";
                switch (_stepIndex)
                {
                    case 0:
                        _titleText.text = "MOVERSE: Usa el Stick Izquierdo o la Cruz (D-Pad)";
                        _detailText.text = "Camina hacia adelante para continuar   |   Teclado: A / D o Flechas";
                        break;
                    case 1:
                        _titleText.text = "SALTAR Y DOBLE SALTO: Presiona el botón [A]";
                        _detailText.text = "Vuelve a presionar [A] en el aire para dar un Doble Salto 360°   |   Teclado: Espacio / W";
                        break;
                    case 2:
                        _titleText.text = "ATAQUE BÁSICO (COMBO x3): Presiona [X]";
                        _detailText.text = "Presiona [X] 3 veces seguidas para encadenar los 3 golpes del sable   |   Teclado: C / Clic Izq.";
                        break;
                    case 3:
                        _titleText.text = "ATAQUE FUERTE: Presiona [Y]";
                        _detailText.text = "Golpe pesado de mayor daño y alcance para enemigos duros   |   Teclado: V";
                        break;
                    case 4:
                        _titleText.text = "ESQUIVAR (DASH CON TRONCO): Presiona [B]";
                        _detailText.text = "Avanza rápido dejando un tronco señuelo e invulnerabilidad breve   |   Teclado: N / Shift";
                        break;
                    case 5:
                        _titleText.text = "ESCUDO DEFENSIVO: Mantén [LB] o [LT]";
                        _detailText.text = "Bloquea hasta 2 ataques seguidos (Azul -> Rojo -> Quiebre)   |   Teclado: M";
                        break;
                }
            }
            else if (tutorialChapter == 2)
            {
                _stepBadgeText.text = "NUEVA ARMA DESBLOQUEADA  —  MANDO XBOX";
                _titleText.text = "DISPARAR RAY GUN: Recógela adelante y presiona [RB] o [RT]";
                _detailText.text = "Recarga munición golpeando enemigos con el sable ([X] / [Y])   |   Teclado: B / Clic Der.";
            }
        }

        private void BuildUI()
        {
            _canvas = MainMenuUI.CreateScreenCanvas("Canvas_Tutorial", 18);
            Font font = MainMenuUI.GetSafeFont();

            _bannerBox = new GameObject("TutorialBanner", typeof(RectTransform), typeof(Image));
            _bannerBox.transform.SetParent(_canvas.transform, false);
            RectTransform rt = _bannerBox.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -64f);
            rt.sizeDelta = new Vector2(760f, 92f);

            _bannerBg = _bannerBox.GetComponent<Image>();
            _bannerBg.color = new Color(0.06f, 0.08f, 0.15f, 0.88f);
            Outline border = _bannerBox.AddComponent<Outline>();
            border.effectColor = new Color(1f, 0.84f, 0.25f, 0.75f);
            border.effectDistance = new Vector2(2f, -2f);

            _stepBadgeText = MainMenuUI.CreateText(_bannerBox.transform, "StepBadge", "", font, 14, FontStyle.Bold,
                ProceduralAssetBuilder.MadridGold, new Vector2(0f, 28f), new Vector2(720f, 22f));
            _titleText = MainMenuUI.CreateText(_bannerBox.transform, "StepTitle", "", font, 21, FontStyle.Bold,
                Color.white, new Vector2(0f, 2f), new Vector2(730f, 30f));
            _detailText = MainMenuUI.CreateText(_bannerBox.transform, "StepDetail", "", font, 14, FontStyle.Normal,
                new Color(0.80f, 0.90f, 1f), new Vector2(0f, -24f), new Vector2(730f, 24f));
        }
    }
}
