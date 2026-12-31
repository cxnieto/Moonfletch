using UnityEngine;
using UnityEngine.InputSystem;

public static class Controls
{
    static Keyboard K => Keyboard.current;
    static Mouse M => Mouse.current;
    static Gamepad G => Gamepad.current;
    static float buzz;

    /// The gamepad was the last thing touched, so the signs name its buttons.
    public static bool OnPad { get; private set; }
    /// The gamepad in use was unplugged or ran out of battery a moment ago.
    public static bool Lost { get; private set; }

    public static void Tick()
    {
        Lost = OnPad && G == null;
        if (Lost || K?.anyKey.wasPressedThisFrame == true || M is { } m && (m.leftButton.wasPressedThisFrame || m.rightButton.wasPressedThisFrame || m.delta.ReadValue().sqrMagnitude > 9f)) OnPad = false;
        else if (G is { } g && (g.leftStick.ReadValue().sqrMagnitude > 0.25f || g.rightStick.ReadValue().sqrMagnitude > 0.25f || g.dpad.ReadValue() != Vector2.zero || g.buttonSouth.isPressed || g.startButton.isPressed || g.leftTrigger.isPressed || g.rightTrigger.isPressed)) OnPad = true;
        if (buzz > 0f && (buzz -= Time.unscaledDeltaTime) <= 0f) G?.ResetHaptics();
    }

    public static void Buzz(float low, float high, float seconds)
    {
        if (!Save.Buzz || !OnPad || G == null) return;
        G.SetMotorSpeeds(low, high);
        buzz = seconds;
    }

    public static void Still() { buzz = 0f; G?.ResetHaptics(); }

    /// The stick slows down when there is a mark in the middle, so that a thumb can stay on it.
    public static float Grip { get; set; } = 1f;

    /// Degrees to turn in this frame.
    public static Vector2 Look
    {
        get
        {
            Vector2 v = Vector2.zero;
            if (M != null) v += M.delta.ReadValue() * 0.04f;
            if (G != null) { Vector2 s = G.rightStick.ReadValue(); v += s * (s.magnitude * 110f * Grip * Time.deltaTime); }
            return v;
        }
    }

    public static bool Aim => M is { } m && m.rightButton.isPressed || G is { } g && g.leftTrigger.ReadValue() > 0.3f || K is { } k && k.leftShiftKey.isPressed;
    public static bool Draw => M is { } m && m.leftButton.isPressed || G is { } g && g.rightTrigger.ReadValue() > 0.3f || K is { } k && k.spaceKey.isPressed;
    public static bool Swap => K is { } k && k.qKey.wasPressedThisFrame || G is { } g && g.buttonNorth.wasPressedThisFrame || M is { } m && Mathf.Abs(m.scroll.ReadValue().y) > 0.5f;
    /// Let the cord down without shooting.
    public static bool Ease => K is { } k && k.eKey.wasPressedThisFrame || G is { } g && g.buttonEast.wasPressedThisFrame;
    public static bool Skip => M is { } m && m.leftButton.wasPressedThisFrame || K is { } k && k.spaceKey.wasPressedThisFrame || G is { } g && (g.buttonSouth.wasPressedThisFrame || g.rightTrigger.wasPressedThisFrame);
    public static bool Pause => K is { } k && k.escapeKey.wasPressedThisFrame || G is { } g && g.startButton.wasPressedThisFrame;
    public static bool Back => K is { } k && k.escapeKey.wasPressedThisFrame || G is { } g && g.buttonEast.wasPressedThisFrame;
}
