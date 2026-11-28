using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MisifuAlRescate.Player;

namespace MisifuAlRescate.UI
{
    /// <summary>
    /// Navegador universal de menús para Mando (Xbox One/360, PS5 DualSense — Joystick y Cruz/D-Pad)
    /// y Teclado. Resalta claramente el botón seleccionado con borde dorado y escala suave,
    /// y permite confirmar con A / X / Enter / Espacio y volver con B / Círculo.
    /// Funciona incluso con Time.timeScale == 0 (Pausa, Derrota, Nivel Completado).
    /// </summary>
    public class GamepadMenuNavigator : MonoBehaviour
    {
        private readonly List<Button> _visibleButtons = new List<Button>();
        private Button _selectedButton;
        private Outline _selectionOutline;
        private Vector3 _selectedBaseScale = Vector3.one;

        private float _nextNavTime;
        private float _nextSubmitTime;
        private const float NavRepeatDelay = 0.20f;
        private const float SubmitCooldown = 0.22f;

        private void OnDisable()
        {
            ClearSelectionVisual();
        }

        private void Update()
        {
            RefreshVisibleButtons();
            if (_visibleButtons.Count == 0)
            {
                ClearSelectionVisual();
                return;
            }

            // Si no hay botón seleccionado o el anterior se ocultó, selecciona el primero de arriba
            if (_selectedButton == null || !_visibleButtons.Contains(_selectedButton))
            {
                SelectButton(_visibleButtons[0]);
            }

            // Pulso sutil de escala en el botón seleccionado para máxima visibilidad con mando
            if (_selectedButton != null)
            {
                float pulse = 1.055f + Mathf.Sin(Time.unscaledTime * 6f) * 0.015f;
                _selectedButton.transform.localScale = _selectedBaseScale * pulse;
            }

            // Navegación arriba/abajo con Cruz (D-Pad), Joystick izquierdo o Flechas/W/S
            float v = MisifuInput.MenuVertical;
            if (Mathf.Abs(v) > 0.45f && Time.unscaledTime >= _nextNavTime)
            {
                _nextNavTime = Time.unscaledTime + NavRepeatDelay;
                int idx = _visibleButtons.IndexOf(_selectedButton);
                if (idx < 0) idx = 0;
                int dir = v > 0f ? -1 : 1; // Arriba = índice anterior, Abajo = índice siguiente
                int nextIdx = (idx + dir + _visibleButtons.Count) % _visibleButtons.Count;
                SelectButton(_visibleButtons[nextIdx]);
            }
            else if (Mathf.Abs(v) < 0.2f)
            {
                // Permite toques rápidos consecutivos en la cruz sin esperar todo el delay
                _nextNavTime = Mathf.Min(_nextNavTime, Time.unscaledTime + 0.03f);
            }

            // Confirmar opción con A (Xbox) / X (PS5) / Enter / Espacio
            if (MisifuInput.MenuSubmitPressed && Time.unscaledTime >= _nextSubmitTime && _selectedButton != null)
            {
                _nextSubmitTime = Time.unscaledTime + SubmitCooldown;
                Button target = _selectedButton;
                target.onClick?.Invoke();
                return;
            }

            // Volver / Cancelar con B (Xbox) / Círculo (PS5)
            if (MisifuInput.MenuCancelPressed && Time.unscaledTime >= _nextSubmitTime)
            {
                Button backBtn = FindBackButton();
                if (backBtn != null)
                {
                    _nextSubmitTime = Time.unscaledTime + SubmitCooldown;
                    backBtn.onClick?.Invoke();
                }
            }
        }

        private void RefreshVisibleButtons()
        {
            _visibleButtons.Clear();
            Button[] all = GetComponentsInChildren<Button>(false);
            for (int i = 0; i < all.Length; i++)
            {
                Button b = all[i];
                if (b != null && b.isActiveAndEnabled && b.interactable && b.gameObject.activeInHierarchy)
                {
                    // Ignorar botones de un Canvas desactivado (ej. HUD oculto en cinemática)
                    Canvas c = b.GetComponentInParent<Canvas>();
                    if (c != null && !c.enabled) continue;
                    _visibleButtons.Add(b);
                }
            }

            // Ordenar de arriba hacia abajo en pantalla (mayor Y primero)
            _visibleButtons.Sort((a, b) => b.transform.position.y.CompareTo(a.transform.position.y));
        }

        private void SelectButton(Button btn)
        {
            if (_selectedButton == btn) return;
            ClearSelectionVisual();

            _selectedButton = btn;
            if (_selectedButton == null) return;

            _selectedBaseScale = _selectedButton.transform.localScale;
            _selectionOutline = _selectedButton.GetComponent<Outline>();
            if (_selectionOutline == null)
                _selectionOutline = _selectedButton.gameObject.AddComponent<Outline>();

            _selectionOutline.effectColor = new Color(1f, 0.88f, 0.25f, 1f);
            _selectionOutline.effectDistance = new Vector2(4f, -4f);
            _selectionOutline.enabled = true;
        }

        private void ClearSelectionVisual()
        {
            if (_selectedButton != null)
                _selectedButton.transform.localScale = _selectedBaseScale;
            if (_selectionOutline != null)
                _selectionOutline.enabled = false;
            _selectedButton = null;
            _selectionOutline = null;
        }

        private Button FindBackButton()
        {
            for (int i = 0; i < _visibleButtons.Count; i++)
            {
                string n = _visibleButtons[i].name.ToLowerInvariant();
                if (n.Contains("volver") || n.Contains("cerrar") || n.Contains("reanudar"))
                    return _visibleButtons[i];
            }
            return null;
        }
    }
}
