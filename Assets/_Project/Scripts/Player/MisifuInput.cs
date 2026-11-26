using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MisifuAlRescate.Player
{
    /// <summary>
    /// Capa de entrada unificada para Teclado + Ratón, PlayStation 5 (DualSense) y Xbox 360.
    /// Compatible con el Input System nuevo (Unity 6) y el Input Manager clásico.
    /// </summary>
    public static class MisifuInput
    {
        /// <summary>Texto para la sección "Controles" del menú de pausa.</summary>
        public const string ControlsDescription =
            "TECLADO:\n" +
            "  A / D o ← / → : Moverse   |   Espacio / W / ↑ : Saltar y Doble Salto\n" +
            "  C (o Clic Izq.) : Combo x3   |   V : Ataque Fuerte\n" +
            "  B (o Clic Der.) : Ray Gun   |   N / Shift : Dash Tronco   |   M : Bloqueo (x2)\n" +
            "  Esc / P : Pausa\n\n" +
            "PLAYSTATION 5 (DualSense)  /  XBOX ONE & 360:\n" +
            "  Stick Izq. o Cruceta : Moverse   |   ✕ / A : Saltar y Doble Salto\n" +
            "  □ / X : Combo x3   |   △ / Y : Ataque Fuerte\n" +
            "  R2 o R1 / RT o RB : Ray Gun   |   ○ / B : Dash Tronco\n" +
            "  L2 o L1 / LT o LB (mantener) : Bloqueo (x2)   |   Options / Menu-Start : Pausa";

        /// <summary>Guía corta siempre visible en el HUD.</summary>
        public const string HudControlsHint = "C / □ / X: Combo  |  V / △ / Y: Fuerte  |  B / R2 / RT: Ray Gun  |  N / ○ / B: Dash  |  M / L2 / LT: Bloqueo";

#if ENABLE_INPUT_SYSTEM
        private static int _lastRtFrame = -1;
        private static bool _rtWasDown;
        private static bool _rtPressedThisFrame;

        private static bool IsRightTriggerPressedThisFrame(Gamepad g)
        {
            if (g == null) return false;
            if (Time.frameCount != _lastRtFrame)
            {
                _lastRtFrame = Time.frameCount;
                bool isDown = g.rightTrigger.ReadValue() > 0.45f;
                _rtPressedThisFrame = isDown && !_rtWasDown;
                _rtWasDown = isDown;
            }
            return _rtPressedThisFrame;
        }
#else
        private static bool IsDualSenseLegacy()
        {
            string[] names = Input.GetJoystickNames();
            for (int i = 0; i < names.Length; i++)
            {
                if (!string.IsNullOrEmpty(names[i]) &&
                    (names[i].IndexOf("DualSense", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                     names[i].IndexOf("Wireless Controller", System.StringComparison.OrdinalIgnoreCase) >= 0))
                    return true;
            }
            return false;
        }
#endif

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

        /// <summary>Saltar / Doble Salto (Espacio/W/↑ · PS5 ✕ · Xbox 360 A).</summary>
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
                bool pad = IsDualSenseLegacy() ? Input.GetKeyDown(KeyCode.JoystickButton1) : Input.GetKeyDown(KeyCode.JoystickButton0);
                return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || pad;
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
                bool pad = IsDualSenseLegacy() ? Input.GetKey(KeyCode.JoystickButton1) : Input.GetKey(KeyCode.JoystickButton0);
                return Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) || pad;
#endif
            }
        }

        /// <summary>Combo x3 con sable láser (C / Clic Izq. · PS5 □ · Xbox 360 X).</summary>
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
                bool pad = IsDualSenseLegacy() ? Input.GetKeyDown(KeyCode.JoystickButton0) : Input.GetKeyDown(KeyCode.JoystickButton2);
                return Input.GetKeyDown(KeyCode.C) || Input.GetMouseButtonDown(0) || pad;
#endif
            }
        }

        /// <summary>Ataque fuerte con sable láser (V · PS5 △ · Xbox 360 Y).</summary>
        public static bool HeavyAttackPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                return (k != null && k.vKey.wasPressedThisFrame)
                       || (g != null && g.buttonNorth.wasPressedThisFrame);
#else
                bool pad = Input.GetKeyDown(KeyCode.JoystickButton3);
                return Input.GetKeyDown(KeyCode.V) || pad;
#endif
            }
        }

        /// <summary>Disparo de Ray Gun (B / Clic Der. · PS5 R2 o R1 · Xbox 360 RT o RB).</summary>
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
                       || (g != null && (g.rightShoulder.wasPressedThisFrame || IsRightTriggerPressedThisFrame(g)));
#else
                bool pad = Input.GetKeyDown(KeyCode.JoystickButton5) || Input.GetKeyDown(KeyCode.JoystickButton7);
                return Input.GetKeyDown(KeyCode.B) || Input.GetMouseButtonDown(1) || pad;
#endif
            }
        }

        /// <summary>Dash de sustitución con tronco (N / Shift · PS5 ○ · Xbox 360 B).</summary>
        public static bool DashPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                return (k != null && (k.nKey.wasPressedThisFrame || k.leftShiftKey.wasPressedThisFrame || k.rightShiftKey.wasPressedThisFrame))
                       || (g != null && g.buttonEast.wasPressedThisFrame);
#else
                bool pad = IsDualSenseLegacy() ? Input.GetKeyDown(KeyCode.JoystickButton2) : Input.GetKeyDown(KeyCode.JoystickButton1);
                return Input.GetKeyDown(KeyCode.N) || Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift) || pad;
#endif
            }
        }

        /// <summary>Bloqueo defensivo máx. 2 golpes seguidos (mantener M · PS5 L2 o L1 · Xbox 360 LT o LB).</summary>
        public static bool BlockHeld
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                return (k != null && k.mKey.isPressed)
                       || (g != null && (g.leftTrigger.ReadValue() > 0.35f || g.leftShoulder.isPressed));
#else
                bool pad = Input.GetKey(KeyCode.JoystickButton4) || Input.GetKey(KeyCode.JoystickButton6);
                return Input.GetKey(KeyCode.M) || pad;
#endif
            }
        }

        /// <summary>Pausa (Esc / P · PS5 Options · Xbox 360 Start).</summary>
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
                bool pad = IsDualSenseLegacy() ? Input.GetKeyDown(KeyCode.JoystickButton9) : Input.GetKeyDown(KeyCode.JoystickButton7);
                return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P) || pad;
#endif
            }
        }
    }
}
