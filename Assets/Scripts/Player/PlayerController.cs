using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Parameters")]
    public float TopSpeed = 10f;
    public float Acceleration = 1f;
    public float Deceleration = 2f;

    [Header("Jumping and Falling Parameters")]
    public float JumpHeight = 5f;
    public float RisingGravity = 50f;
    public float FallingGravity = 80f;
    public float AirDeceleration = 30f;

    [Header("Style Parameters")]
    public int AirUses = 1;
    

    [Header("Dash Parameters")]
    public float DashDistance = 15f;
    public float DashSpeed = 60f;

    [Header("Glide Parameters")]
    public float GlideMaxDuration = 3f;
    public float GlideGravity = 5f;

    [Header("Wallrun Parameters")]
    public float WallrunDuration = 1.5f;

    [Header("Grapple Hook Parameters")]
    public LayerMask GrappleableLayer;
    public float GrappleMaxDistance = 50f;
    public float GrappleSpeed = 35f;
    public float GrappleStopDistance = 1.5f;
    public float GrappleAimRadius = 0.5f;
    public float MomentumCarryMultiplier = 1.0f;
    public float MomentumDrag = 2.5f;


    [Header("Component References")]
    public CharacterController Controller;
    public Transform Camera;
    public LineRenderer GrappleLine;


    // Private variables

    private IPlayerState _state;
    private IPlayerState _subState;

    // Getters and setters

    // State-related variables
    public IPlayerState State {get {return _state;}}
    public IPlayerState SubState {get {return _subState;}}

    // Input-related variables
    public bool MoveInputActive {get; set;} = false;
    public Vector3 IncomingMovement {get; set;} = new Vector3();
    public bool JumpActive {get; set;} = false;
    public int CurrentStyle {get; set;} = 0;
    public bool StyleActionPressed {get; set;} = false;
    public bool StyleActionHeld {get; set;} = false;
    public bool GrapplePressed {get; set;} = false;
    public bool GrappleHeld {get; set;} = false;

    // Movement-related variables
    public Vector3 HorizontalMovement {get; set;} = new Vector3();
    public float VerticalSpeed {get; set;} = 0f;
    public Vector3 AppliedMovement {get; set;} = new Vector3();
    public float CurrentSpeed {get; set;} = 0f;
    public int DashCount {get; set;}
    public float GlideTime {get; set;}
    public Vector3 LaunchVelocity {get; set;} = Vector3.zero;

    // Functions

    public void SwitchState(IPlayerState newState)
    {
        _state.StateExit(this);
        _state = newState;
        _subState = null;
        _state.StateEnter(this);
    }

    public void SwitchSubState(IPlayerState newSubState)
    {
        if (_subState != null)
        {
            _subState.StateExit(this);
        }
        _subState = newSubState;
        if (_subState != null)
        {
            _subState.StateEnter(this);
        }
    }

    public bool TryStartGrapple()
    {
        if (Physics.SphereCast(Camera.position, GrappleAimRadius, Camera.forward, out RaycastHit hit, GrappleMaxDistance, GrappleableLayer, QueryTriggerInteraction.Collide))
        {
            SwitchState(new PlayerGrappling(hit.collider.bounds.center));
            return true;
        }
        return false;
    }

    public void HandleInput()
    {
        // Player movement input
        // Set bool
        MoveInputActive = InputManager.inst.IsMoving();
        // Get movement with post-processing from InputManager
        Vector3 move = InputManager.inst.GetMoveVector();
        // Get camera rotation, projected on a horizontal plane
        Vector3 flatCameraDirection = Vector3.ProjectOnPlane(Camera.forward, Vector3.up);
        // Convert the camera direction vector to a quaternion
        Quaternion cameraRotation = Quaternion.LookRotation(flatCameraDirection, Vector3.up);
        // Rotate the move vector to face away from the camera (forwards is forwards now)
        IncomingMovement = cameraRotation * move;

        // Player jump input
        // NOTE: Input buffer is going to be handled by InputManager
        JumpActive = InputManager.inst.IsJumpPressed();

        // Handle style changes
        int newStyle = InputManager.inst.GetStyleSwitchNumber();
        if (newStyle != -1)
        {
            CurrentStyle = newStyle;
            UIManager.inst.ChangeStyle(CurrentStyle);
        }

        // Style action input
        StyleActionPressed = InputManager.inst.IsStyleActionPressed();
        StyleActionHeld = InputManager.inst.IsStyleActionHeld();

        // Grapple hook input
        GrapplePressed = Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
        GrappleHeld = Mouse.current != null && Mouse.current.rightButton.isPressed;
    }

    public void ApplyMoves()
    {
        if (HorizontalMovement != Vector3.zero)
        {
            transform.forward = HorizontalMovement;
        }

        Vector3 horizontalMomentum = new Vector3(LaunchVelocity.x, 0f, LaunchVelocity.z);
        AppliedMovement = (HorizontalMovement * CurrentSpeed) + horizontalMomentum + (Vector3.up * VerticalSpeed);
        Controller.Move(AppliedMovement * Time.deltaTime);

        if (LaunchVelocity.magnitude > 0.1f)
        {
            LaunchVelocity = Vector3.Lerp(LaunchVelocity, Vector3.zero, MomentumDrag * Time.deltaTime);
        }
        else
        {
            LaunchVelocity = Vector3.zero;
        }

        UIManager.inst.UpdateSpeedometer(CurrentSpeed);
    }

    // MonoBehavior fuctions

    void Start()
    {
        Debug.Log("Starting");
        // Initialize unassigned variables
        DashCount = AirUses;
        GlideTime = GlideMaxDuration;
        CurrentStyle = 0;
        UIManager.inst.ChangeStyle(CurrentStyle);

        if (GrappleLine != null)
        {
            GrappleLine.positionCount = 0;
        }

        _state = new PlayerFalling();
        _state.StateEnter(this);
        Debug.Log("Started");
    }

    // Update
    // NOTE: Only put things that happen regardless of state into the update function raw
    // All other functionality must be within its own state
    void Update()
    {
        // Process inputs from the player
        HandleInput();

        // Trigger grapple from any state when pressed
        if (GrapplePressed && !(_state is PlayerGrappling))
        {
            TryStartGrapple();
        }

        // Check for any needed state transitions based on player input
        _state.StateCheck(this);
        if (_subState != null)
        {
            _subState.StateCheck(this);
        }

        // Handle each state from Super -> Sub
        _state.StateUpdate(this);
        if (_subState != null)
        {
            _subState.StateUpdate(this);
        }

        // Finalize movement and apply it
        ApplyMoves();
    }
}
