using UnityEngine;
using UnityEngine.InputSystem;

namespace Modern{

public static class InputManager
{
    private static Player inputActions;
    private const float AxisDeadzone = 0.2f;

    private static Player Actions
    {
        get
        {
            if (inputActions == null)
            {
                inputActions = new Player();
                inputActions.movement.Enable();
                inputActions.UI.Enable();
            }
            return inputActions;
        }
    }

    /// Retorna el vector de movimiento 2D (Action: AnalogL)
    public static Vector2 GetMoveVector() => Actions.movement.AnalogL.ReadValue<Vector2>();

    /// Retorna el vector de cámara 2D (Action: AnalogR)
    public static Vector2 GetCameraVector() => Actions.movement.AnalogR.ReadValue<Vector2>();

    /// Compatibilidad con ejes clásicos con valores continuos.
    public static float GetAxis(string axisName)
    {
        Vector2 moveVector = GetMoveVector();
        Vector2 cameraVector = GetCameraVector();

        switch (axisName)
        {
            case "Horizontal": return moveVector.x;
            case "Vertical":   return moveVector.y;

            case "MouseX":
            case "CameraX":    return cameraVector.x;

            case "MouseY":
            case "CameraY":    return cameraVector.y;

            default:
                Debug.LogWarning($"[InputManager] El eje '{axisName}' no está mapeado.");
                return 0f;
        }
    }

    /// Compatibilidad con ejes clásicos sin suavizado (-1, 0 o 1).
    public static float GetAxisRaw(string axisName)
    {
        float value = GetAxis(axisName);
        if (Mathf.Abs(value) < AxisDeadzone) return 0f;
        return Mathf.Sign(value);
    }

    /// Detecta si el botón se presionó en el frame actual (WasPressedThisFrame).
    public static bool GetButtonDown(string buttonName)
    {
        InputAction action = GetAction(buttonName);
        return action != null && action.WasPressedThisFrame();
    }

    /// Detecta si el botón se mantiene presionado (IsPressed).
    public static bool GetButton(string buttonName)
    {
        InputAction action = GetAction(buttonName);
        return action != null && action.IsPressed();
    }

    /// Detecta si el botón se soltó en el frame actual (WasReleasedThisFrame).
    public static bool GetButtonUp(string buttonName)
    {
        InputAction action = GetAction(buttonName);
        return action != null && action.WasReleasedThisFrame();
    }

    /// Centraliza el mapeo de nombres de botones hacia la InputAction correspondiente.
    private static InputAction GetAction(string buttonName)
    {
        switch (buttonName)
        {
            // Gatillos / Disparo (Triggers)
            case "Fire1":
            case "Shoot1":
            case "ShootR":       return Actions.movement.ShootR;

            case "Fire2":
            case "Shoot2":
            case "ShootL":       return Actions.movement.ShootL;

            // Acciones primarias
            case "Action1":      return Actions.movement.Action1;
            case "Action2":      return Actions.movement.Action2;
            case "Action3":      return Actions.movement.Action3;
            case "Action4":      return Actions.movement.Action4;

            // Bumpers (antes Rotaciones / Adicionales)
            case "BumperL":
            case "RotateLeft":
            case "rotate_left":
            case "AditionalL":   return Actions.movement.BumperL;

            case "BumperR":
            case "RotateRight":
            case "rotate_right":
            case "AditionalR":   return Actions.movement.BumperR;

            // Menús / Vistas
            case "Inventory":    return Actions.movement.Inventory;
            case "Map":          return Actions.movement.map;
            case "Cancel":       return Actions.UI.Cancel;
            case "Submit":       return Actions.UI.Submit;

            default:
                Debug.LogWarning($"[InputManager] El botón '{buttonName}' no está mapeado.");
                return null;
        }
    }
}
}