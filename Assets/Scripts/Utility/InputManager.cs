using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager inst;

    [Header("Action References")]
    public InputActionReference LookAction;
    public InputActionReference MoveAction;
    public InputActionReference JumpAction;
    public InputActionReference StyleAction;
    public InputActionReference[] StyleSwitch;
    public InputActionReference PauseAction;
    public InputActionReference RestartAction;

    public bool IsMoving()
    {
        if (MoveAction.action.ReadValue<Vector2>() != Vector2.zero)
        {
            return true;
        }
        return false;
    }

    public Vector3 GetMoveVector()
    {
        Vector2 input = MoveAction.action.ReadValue<Vector2>();
        Vector3 value = new Vector3(input.x, 0, input.y);
        return value;
    }

    public bool IsLooking()
    {
        if (LookAction.action.ReadValue<Vector2>() != Vector2.zero)
        {
            return true;
        }
        return false;
    }

    public Vector3 GetLookVector()
    {
        Vector2 temp = LookAction.action.ReadValue<Vector2>();
        Vector3 value = new Vector3(-temp.y, temp.x, 0);
        return value;
    }

    public bool IsJumpPressed()
    {
        return JumpAction.action.triggered;
    }

    public bool IsStyleActionPressed()
    {
        return StyleAction.action.triggered;
    }

    public bool IsStyleActionHeld()
    {
        return StyleAction.action.IsPressed();
    }

    public int GetStyleSwitchNumber()
    {
        for (int i = 0; i < StyleSwitch.Length; i++)
        {
            if (StyleSwitch[i].action.triggered)
            {
                return i;
            }
        }
        return -1;
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Awake()
    {
        inst = this;
    }

    void Start()
    {
        inst = this;
    }

    private void OnEnable()
    {
        LookAction.action.Enable();
        MoveAction.action.Enable();
        JumpAction.action.Enable();
        StyleAction.action.Enable();
        for (int i = 0; i < StyleSwitch.Length; i++)
        {
            StyleSwitch[i].action.Enable();
        }
        PauseAction.action.Enable();
    }

    private void OnDisable()
    {
        LookAction.action.Disable();
        MoveAction.action.Disable();
        JumpAction.action.Disable();
        StyleAction.action.Disable();
        for (int i = 0; i < StyleSwitch.Length; i++)
        {
            StyleSwitch[i].action.Disable();
        }
        PauseAction.action.Disable();
    }

    void Update()
    {
        if (GameManager.inst.State == GameState.Game && PauseAction.action.triggered)
        {
            LevelManager.inst.PauseGame();
        }

        if (GameManager.inst.State == GameState.Game && RestartAction.action.triggered)
        {
            LevelManager.inst.RestartLevel();
        }
    }
}
