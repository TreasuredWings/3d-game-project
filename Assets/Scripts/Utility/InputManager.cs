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

    void Start()
    {
        inst = this;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        MoveAction.action.Enable();
        JumpAction.action.Enable();
    }

    private void OnDisable()
    {
        MoveAction.action.Disable();
        JumpAction.action.Disable();
    }
}
