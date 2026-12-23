using UnityEngine;
using UnityEngine.InputSystem;

public static class Controls
{
    static Keyboard K => Keyboard.current;
    static Mouse M => Mouse.current;
    static Gamepad G => Gamepad.current;

    /// Degrees to turn in this frame.
    public static Vector2 Look
    {
        get
        {
            Vector2 v = Vector2.zero;
            if (M != null) v += M.delta.ReadValue() * 0.04f;
            if (G != null) { Vector2 s = G.rightStick.ReadValue(); v += s * (s.magnitude * 110f * Time.deltaTime); }
            return v;
        }
    }

    public static bool Aim => M is { } m && m.rightButton.isPressed || G is { } g && g.leftTrigger.ReadValue() > 0.3f || K is { } k && k.leftShiftKey.isPressed;
    public static bool Draw => M is { } m && m.leftButton.isPressed || G is { } g && g.rightTrigger.ReadValue() > 0.3f || K is { } k && k.spaceKey.isPressed;
    public static bool Swap => K is { } k && k.qKey.wasPressedThisFrame || G is { } g && g.buttonNorth.wasPressedThisFrame || M is { } m && Mathf.Abs(m.scroll.ReadValue().y) > 0.5f;
    public static bool Skip => M is { } m && m.leftButton.wasPressedThisFrame || K is { } k && k.spaceKey.wasPressedThisFrame || G is { } g && (g.buttonSouth.wasPressedThisFrame || g.rightTrigger.wasPressedThisFrame);
    public static bool Pause => K is { } k && k.escapeKey.wasPressedThisFrame || G is { } g && g.startButton.wasPressedThisFrame;
    public static bool Back => K is { } k && k.escapeKey.wasPressedThisFrame || G is { } g && g.buttonEast.wasPressedThisFrame;
}
