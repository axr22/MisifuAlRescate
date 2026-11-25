using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MisifuAlRescate.Player
{
    /// <summary>
    /// Capa de entrada unificada: funciona con el Input System nuevo (Unity 6 por defecto)
    /// o con el Input Manager clásico (2022.3), teclado y gamepad.
    /// </summary>
    public static class MisifuInput
    {
        /// <summary>Texto para la sección "Controles" del menú de pausa.</summary>
        public const string ControlsDescription =
            "A / D  o  ← / →  : Moverse\n" +
            "Espacio / W / ↑  : Saltar (mantén para saltar más alto)\n" +
            "J  o  Clic izquierdo  : Sable láser (recarga la Ray Gun)\n" +
            "K  o  Clic derecho  : Disparar Ray Gun\n" +
            "L  o  Shift  : Dash de sustitución (tronco)\n" +
            "Esc / P  : Pausa\n" +
            "Gamepad: Stick/Cruceta mover · A saltar · X sable · Y Ray Gun · B/RB dash · Start pausa";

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

        public static bool SlashPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                Mouse m = Mouse.current;
                return (k != null && k.jKey.wasPressedThisFrame)
                       || (m != null && m.leftButton.wasPressedThisFrame)
                       || (g != null && g.buttonWest.wasPressedThisFrame);
#else
                return Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.JoystickButton2);
#endif
            }
        }

        public static bool ShootPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                Mouse m = Mouse.current;
                return (k != null && k.kKey.wasPressedThisFrame)
                       || (m != null && m.rightButton.wasPressedThisFrame)
                       || (g != null && g.buttonNorth.wasPressedThisFrame);
#else
                return Input.GetKeyDown(KeyCode.K) || Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.JoystickButton3);
#endif
            }
        }

        public static bool DashPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current;
                Gamepad g = Gamepad.current;
                return (k != null && (k.lKey.wasPressedThisFrame || k.leftShiftKey.wasPressedThisFrame || k.rightShiftKey.wasPressedThisFrame))
                       || (g != null && (g.buttonEast.wasPressedThisFrame || g.rightShoulder.wasPressedThisFrame));
#else
                return Input.GetKeyDown(KeyCode.L) || Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift)
                       || Input.GetKeyDown(KeyCode.JoystickButton1) || Input.GetKeyDown(KeyCode.JoystickButton5);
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
