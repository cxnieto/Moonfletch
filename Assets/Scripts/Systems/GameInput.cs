using UnityEngine.InputSystem;

public static class GameInput
{
    public static readonly InputAction LookMouse = new("LookMouse", InputActionType.Value, "<Mouse>/delta");
    public static readonly InputAction LookStick = new("LookStick", InputActionType.Value, "<Gamepad>/rightStick");
    public static readonly InputAction Aim = Button("Aim", "<Mouse>/rightButton", "<Gamepad>/leftTrigger");
    public static readonly InputAction Draw = Button("Draw", "<Mouse>/leftButton", "<Gamepad>/rightTrigger");
    public static readonly InputAction Pause = Button("Pause", "<Keyboard>/escape", "<Gamepad>/start");
    public static readonly InputAction Skip = Button("Skip", "<Keyboard>/space", "<Mouse>/leftButton", "<Gamepad>/buttonSouth");

    private static bool lastWasGamepad;

    public static bool UsingGamepad => lastWasGamepad;

    static GameInput()
    {
        foreach (InputAction action in new[] { LookMouse, LookStick, Aim, Draw, Pause, Skip })
        {
            action.performed += Track;
            action.Enable();
        }
    }

    private static void Track(InputAction.CallbackContext context)
    {
        lastWasGamepad = context.control.device is Gamepad;
    }

    private static InputAction Button(string name, params string[] bindings)
    {
        var action = new InputAction(name, InputActionType.Button);
        foreach (string binding in bindings) action.AddBinding(binding);
        return action;
    }
}
