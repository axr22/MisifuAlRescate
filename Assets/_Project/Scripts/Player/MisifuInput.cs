using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MisifuAlRescate.Player
{
    /// <summary>
    /// Capa de entrada unificada (Input System nuevo y clásico, teclado y gamepad).
    /// Habilidades agrupadas de forma cómoda en la fila C–M del teclado:
    /// C = Combo de 3 golpes | V = Ataque fuerte | B = Ray Gun | N / M = Dash con tronco.
    /// </summary>
    public static class MisifuInput
    {
        /// <summary>Texto para la sección "Controles" del menú de pausa.</summary>
        public const string ControlsDescription =
            "A / D  o  ← / →  : Moverse\n" +
            "Espacio / W / ↑  : Saltar y Doble Salto en el aire\n" +
            "C  o  Clic izquierdo  : Combo de 3 golpes con sable láser (recarga Ray Gun)\n" +
            "V  : Ataque fuerte con sable láser (más daño y empuje)\n" +
            "B  o  Clic derecho  : Disparar Ray Gun\n" +
            "N  o  Shift  : Dash largo de sustitución (deja tronco de madera)\n" +
            "M  (mantener)  : Bloquear ataques (máx. 2 golpes seguidos)\n" +
            "Esc / P  : Pausa\n" +
            "Gamepad: Stick mover · A saltar · X combo · LB fuerte · Y Ray Gun · B/RB dash · LT bloqueo · Start pausa";

        /// <summary>Guía corta siempre visible en el HUD.</summary>
        public const string HudControlsHint = "C: Combo(x3) | V: Fuerte | B: Ray Gun | N: Dash Tronco | M: Bloqueo(x2) | Esc: Pausa";

        public static float Horizontal
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                float value = 0f;
                Keyboard k = Keyboard.current;
                if (k != null)
                {
                    if (k.aKey.isPressed || k.leftArrowKey.isPressed) value -= 1f;
                    if (k.dKey.isPressed || k.rightArrowKey.isPressed) value += 1f;
                }
                Gamepad g = Gamepad.current;
                if (g != null)
                {
                    float stick = g.leftStick.x.ReadValue();
                    if (Mathf.Abs(stick) > 0.2f) value = stick;
                    if (g.dpad.left.isPressed) value = -1f;
                    if (g.dpad.right.isPressed) value = 1f;
                }
                return Mathf.Clamp(value, -1f, 1f);
#else
                return Input.GetAxisRaw("Horizontal");
#endif
            }
        }

        public static bool JumpPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                return (k != null && (k.spaceKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame))
                       || (g != null && g.buttonSouth.wasPressedThisFrame);
#else
                return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)
                       || Input.GetKeyDown(KeyCode.JoystickButton0);
#endif
            }
        }

        public static bool JumpHeld
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                return (k != null && (k.spaceKey.isPressed || k.wKey.isPressed || k.upArrowKey.isPressed))
                       || (g != null && g.buttonSouth.isPressed);
#else
                return Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)
                       || Input.GetKey(KeyCode.JoystickButton0);
#endif
            }
        }

        /// <summary>Ataque rápido / Combo de 3 golpes (C o Clic izquierdo).</summary>
        public static bool SlashPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                Mouse m = Mouse.current;
                return (k != null && k.cKey.wasPressedThisFrame)
                       || (m != null && m.leftButton.wasPressedThisFrame)
                       || (g != null && g.buttonWest.wasPressedThisFrame);
#else
                return Input.GetKeyDown(KeyCode.C) || Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.JoystickButton2);
#endif
            }
        }

        /// <summary>Ataque fuerte / pesado con sable láser (V o LB en gamepad).</summary>
        public static bool HeavyAttackPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                return (k != null && k.vKey.wasPressedThisFrame)
                       || (g != null && g.leftShoulder.wasPressedThisFrame);
#else
                return Input.GetKeyDown(KeyCode.V) || Input.GetKeyDown(KeyCode.JoystickButton4);
#endif
            }
        }

        /// <summary>Disparo de Ray Gun (B o Clic derecho).</summary>
        public static bool ShootPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                Mouse m = Mouse.current;
                return (k != null && k.bKey.wasPressedThisFrame)
                       || (m != null && m.rightButton.wasPressedThisFrame)
                       || (g != null && g.buttonNorth.wasPressedThisFrame);
#else
                return Input.GetKeyDown(KeyCode.B) || Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.JoystickButton3);
#endif
            }
        }

        /// <summary>Dash largo de sustitución con tronco de madera (N o Shift).</summary>
        public static bool DashPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                return (k != null && (k.nKey.wasPressedThisFrame || k.leftShiftKey.wasPressedThisFrame || k.rightShiftKey.wasPressedThisFrame))
                       || (g != null && (g.buttonEast.wasPressedThisFrame || g.rightShoulder.wasPressedThisFrame));
#else
                return Input.GetKeyDown(KeyCode.N)
                       || Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift)
                       || Input.GetKeyDown(KeyCode.JoystickButton1) || Input.GetKeyDown(KeyCode.JoystickButton5);
#endif
            }
        }

        /// <summary>Bloqueo defensivo (mantener M o LT en gamepad) — máximo 2 golpes seguidos.</summary>
        public static bool BlockHeld
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                return (k != null && k.mKey.isPressed)
                       || (g != null && g.leftTrigger.ReadValue() > 0.35f);
#else
                return Input.GetKey(KeyCode.M);
#endif
            }
        }

        public static bool PausePressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                return (k != null && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame))
                       || (g != null && g.startButton.wasPressedThisFrame);
#else
                return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.JoystickButton7);
#endif
            }
        }
    }
}
