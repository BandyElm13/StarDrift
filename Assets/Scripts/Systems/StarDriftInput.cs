using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Reads the project-wide InputSystem_Actions asset (Move, Look, Jump, Sprint, Attack)
/// and adds the StarDrift-specific actions on top, with a legacy Input fallback.
/// </summary>
public static class StarDriftInput
{
    static InputAction move;
    static InputAction look;
    static InputAction jump;
    static InputAction sprint;
    static InputAction attack;
    static InputAction reload;
    static InputAction gravityAim;
    static InputAction gravityShift;
    static InputAction pause;
    static InputAction hub;
    static InputAction dialog1;
    static InputAction dialog2;
    static InputAction dialogClear;
    static InputActionMap extras;
    static bool usingLegacy = true;

    public static Vector2 Move { get; private set; }
    public static Vector2 Look { get; private set; }
    public static bool JumpPressed { get; private set; }
    public static bool JumpHeld { get; private set; }
    public static bool SprintHeld { get; private set; }
    public static bool AttackPressed { get; private set; }
    public static bool AttackHeld { get; private set; }
    public static bool ReloadPressed { get; private set; }
    public static bool GravityAimHeld { get; private set; }
    public static bool GravityShiftPressed { get; private set; }
    public static bool PausePressed { get; private set; }
    public static bool HubPressed { get; private set; }
    public static bool DialogControls { get; private set; }
    public static bool DialogGravity { get; private set; }
    public static bool DialogClear { get; private set; }

    public static InputAction JumpAction => jump;
    public static InputAction SprintAction => sprint;
    public static InputAction AttackAction => attack;
    public static InputAction ReloadAction => reload;
    public static InputAction GravityAction => gravityShift;
    public static InputAction PauseAction => pause;
    public static InputAction HubAction => hub;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot()
    {
        try
        {
            InputActionAsset asset = InputSystem.actions;
            if (asset != null)
            {
                asset.Enable();
                move = asset.FindAction("Player/Move", false);
                look = asset.FindAction("Player/Look", false);
                jump = asset.FindAction("Player/Jump", false);
                sprint = asset.FindAction("Player/Sprint", false);
                attack = asset.FindAction("Player/Attack", false);
                dialog1 = asset.FindAction("Player/Previous", false);
                dialog2 = asset.FindAction("Player/Next", false);
                usingLegacy = move == null;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("StarDrift input asset unavailable, using legacy Input. " + e.Message);
            usingLegacy = true;
        }

        extras = new InputActionMap("StarDrift");
        reload = extras.AddAction("Reload", InputActionType.Button);
        reload.AddBinding("<Keyboard>/r");
        reload.AddBinding("<Gamepad>/leftShoulder");
        gravityAim = extras.AddAction("GravityAim", InputActionType.Button);
        gravityAim.AddBinding("<Mouse>/rightButton");
        gravityAim.AddBinding("<Gamepad>/leftTrigger");
        gravityShift = extras.AddAction("GravityShift", InputActionType.Button);
        gravityShift.AddBinding("<Keyboard>/e");
        gravityShift.AddBinding("<Gamepad>/buttonNorth");
        pause = extras.AddAction("Pause", InputActionType.Button);
        pause.AddBinding("<Keyboard>/escape");
        pause.AddBinding("<Gamepad>/startButton");
        hub = extras.AddAction("Hub", InputActionType.Button);
        hub.AddBinding("<Keyboard>/h");
        hub.AddBinding("<Gamepad>/selectButton");
        dialogClear = extras.AddAction("DialogClear", InputActionType.Button);
        dialogClear.AddBinding("<Keyboard>/0");
        dialogClear.AddBinding("<Gamepad>/dpad/down");
        extras.Enable();

        ApplySavedBindings();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void ApplySavedBindings()
    {
        try
        {
            if (extras != null && !string.IsNullOrEmpty(SaveGame.Data.bindingOverrides))
                extras.LoadBindingOverridesFromJson(SaveGame.Data.bindingOverrides);
            if (InputSystem.actions != null && !string.IsNullOrEmpty(SaveGame.Data.assetBindingOverrides))
                InputSystem.actions.LoadBindingOverridesFromJson(SaveGame.Data.assetBindingOverrides);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Could not apply saved bindings. " + e.Message);
        }
    }

    public static void Tick()
    {
        if (!usingLegacy && move != null)
        {
            Move = move.ReadValue<Vector2>();
            Look = look != null ? look.ReadValue<Vector2>() : Vector2.zero;
            JumpPressed = jump != null && jump.WasPressedThisFrame();
            JumpHeld = jump != null && jump.IsPressed();
            SprintHeld = sprint != null && sprint.IsPressed();
            AttackPressed = attack != null && attack.WasPressedThisFrame();
            AttackHeld = attack != null && attack.IsPressed();
            DialogControls = dialog1 != null && dialog1.WasPressedThisFrame();
            DialogGravity = dialog2 != null && dialog2.WasPressedThisFrame();
        }
        else
        {
            Move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            Look = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 20f;
            JumpPressed = Input.GetButtonDown("Jump");
            JumpHeld = Input.GetButton("Jump");
            SprintHeld = Input.GetKey(KeyCode.LeftShift);
            AttackPressed = Input.GetMouseButtonDown(0);
            AttackHeld = Input.GetMouseButton(0);
            DialogControls = Input.GetKeyDown(KeyCode.Alpha1);
            DialogGravity = Input.GetKeyDown(KeyCode.Alpha2);
        }

        ReloadPressed = Pressed(reload, KeyCode.R);
        GravityAimHeld = Held(gravityAim, KeyCode.Mouse1);
        GravityShiftPressed = Pressed(gravityShift, KeyCode.E);
        PausePressed = Pressed(pause, KeyCode.Escape);
        HubPressed = Pressed(hub, KeyCode.H);
        DialogClear = Pressed(dialogClear, KeyCode.Alpha0);

        if (SaveGame.Data.invertY)
            Look = new Vector2(Look.x, -Look.y);
    }

    static bool Pressed(InputAction action, KeyCode legacy)
    {
        if (action != null && action.WasPressedThisFrame())
            return true;
        return usingLegacy && Input.GetKeyDown(legacy);
    }

    static bool Held(InputAction action, KeyCode legacy)
    {
        if (action != null && action.IsPressed())
            return true;
        return usingLegacy && Input.GetKey(legacy);
    }

    public static void SaveBindings()
    {
        if (extras != null)
            SaveGame.Data.bindingOverrides = extras.SaveBindingOverridesAsJson();
        if (InputSystem.actions != null)
            SaveGame.Data.assetBindingOverrides = InputSystem.actions.SaveBindingOverridesAsJson();
        SaveGame.Write();
    }
}
