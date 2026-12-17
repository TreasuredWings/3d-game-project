using UnityEngine;
using UnityEngine.Events;

public class PlayerController : MonoBehaviour
{
    // Singleton
    public static PlayerController inst;

    [Header("Health Parameters")]
    public int MaxHealth = 3;
    public bool Immune = false;

    [Header("Movement Parameters")]
    public float TopSpeed = 10f;
    public float Acceleration = 1f;
    public float Deceleration = 2f;

    [Header("Jumping and Falling Parameters")]
    public float JumpHeight = 5f;
    public float RisingGravity = 50f;
    public float FallingGravity = 80f;
    public float AirDeceleration = 30f;
    public float TerminalVelocity = 80f;

    [Header("Hurt Parameters")]
    public float HurtTime = 0.5f;
    public float HurtKnockup = 2.5f;
    public float HurtKnockback = 10f;

    [Header("Style Parameters")]
    public int CurrentStageNumber = 1;
    public bool[] UsableStyles = {true, false, false, false};
    public int AirUses = 1;
    public bool RefreshOnGround = true;

    [Header("Super Jump Parameters")]
    public float SuperJumpHeight = 20f;
    public float SuperJumpSpeedReduction = 0.5f;

    [Header("Dash Parameters")]
    public float DashDistance = 15f;
    public float DashSpeed = 60f;

    [Header("Glide Parameters")]
    public float GlideMaxDuration = 3f;
    public float GlideGravity = 5f;

    [Header("Stomp Parameters")]
    public float StompSpeed = 100f;

    [Header("Grapple Hook Parameters")]
    public LayerMask GrappleableLayer;
    public LayerMask EnemyLayer;
    public float GrappleMaxDistance = 50f;
    public float GrappleSpeed = 35f;
    public float GrappleStopDistance = 1.5f;
    public float GrappleAimRadius = 0.5f;
    public float MomentumCarryMultiplier = 1.0f;
    public float MomentumDrag = 2.5f;

    [Header("Component References")]
    public Transform Camera;
    public CharacterController Controller;
    public LineRenderer GrappleLine;
    public TrailRenderer Trail;
    public GameObject Body;
    public ColorSetSO StyleColors;
    public GameObject StompWave;

    [Header("Audio References")]
    public AudioClip JumpSfx;
    public AudioClip SuperJumpSfx;
    public AudioClip DashSfx;
    public AudioClip StompSfx;
    public AudioClip StompLandSfx;
    public Animator ModelAnimator;

    [Header("Events")]
    public StyleEventSO StyleEvent;
    public UnityEvent<ScoringActions> ScoreAction = new UnityEvent<ScoringActions>();
    public UnityEvent<ScoringActions> ScoreActionPerSecond = new UnityEvent<ScoringActions>();


    // Private variables

    private IPlayerState _state;
    private IPlayerState _subState;
    private IPlayerState _lastState;

    // Getters and setters

    // State-related variables
    public IPlayerState State {get {return _state;}}
    public IPlayerState SubState {get {return _subState;}}
    public IPlayerState LastState {get {return _lastState;}}

    // General player status variables
    public int Health {get; private set;}
    public bool Dead {get; private set;}

    // Input-related variables
    public bool MoveInputActive {get; set;} = false;
    public Vector3 IncomingMovement {get; set;} = new Vector3();
    public bool JumpActive {get; set;} = false;
    public int CurrentStyle {get; set;} = 0;
    public bool StyleActionPressed {get; set;} = false;
    public bool StyleActionHeld {get; set;} = false;

    // Movement-related variables
    public Vector3 HorizontalMovement {get; set;} = new Vector3();
    public float VerticalSpeed {get; set;} = 0f;
    public Vector3 AppliedMovement {get; set;} = new Vector3();
    public float CurrentSpeed {get; set;} = 0f;
    public float SpeedModifier {get; set;} = 1f;
    public int SuperJumpCount {get; set;}
    public int DashCount {get; set;}
    public int StompCount {get; set;}
    public float GlideTime {get; set;}
    public int GrappleCount {get; set;}
    public Vector3 LaunchVelocity {get; set;} = Vector3.zero;

    // Functions

    public void SwitchState(IPlayerState newState)
    {
        _state.StateExit(this);
        _lastState = _state;
        _state = newState;
        _subState = null;
        _state.StateEnter(this);

        if (ModelAnimator != null)
    {
        if (newState is PlayerDashing)
            ModelAnimator.SetTrigger("Dash");
        else if (newState is PlayerGrappling)
            ModelAnimator.SetTrigger("Grapple");
        else if (newState is PlayerSuperJumping)
            ModelAnimator.SetTrigger("Jump");
        else if (newState is PlayerJumping && !(_lastState is PlayerGrappling))
            ModelAnimator.SetTrigger("Jump");
    }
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

    public void RefreshAirUses()
    {
        SuperJumpCount = AirUses;
        DashCount = AirUses;
        StompCount = AirUses;
        GlideTime = GlideMaxDuration;
        GrappleCount = AirUses;
    }

    public Vector3 TryStartGrapple()
    {
        RaycastHit hit;
        if (Physics.SphereCast(Camera.position, GrappleAimRadius, Camera.forward, out hit, GrappleMaxDistance, GrappleableLayer, QueryTriggerInteraction.Collide))
        {
            return hit.collider.bounds.center;
        }
        if (Physics.SphereCast(Camera.position, GrappleAimRadius, Camera.forward, out hit, GrappleMaxDistance, EnemyLayer, QueryTriggerInteraction.Collide))
        {
            return hit.collider.bounds.center;
        }
        return Vector3.zero;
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
        if (newStyle != -1 && newStyle < UsableStyles.Length && UsableStyles[newStyle])
        {
            CurrentStyle = newStyle;
            Trail.sharedMaterial.color = StyleColors.Color[newStyle + 1];
        }

        // Style action input
        StyleActionPressed = InputManager.inst.IsStyleActionPressed();
        StyleActionHeld = InputManager.inst.IsStyleActionHeld();
    }

    public void ApplyMoves()
    {
        if (ModelAnimator != null)
        {
            ModelAnimator.SetBool("IsWalking", MoveInputActive && Controller.isGrounded && State is PlayerGrounded);
        }
        if (HorizontalMovement != Vector3.zero)
        {
            transform.forward = HorizontalMovement;
        }

        Vector3 horizontalMomentum = new Vector3(LaunchVelocity.x, 0f, LaunchVelocity.z);
        AppliedMovement = ( HorizontalMovement * CurrentSpeed ) + horizontalMomentum + ( Vector3.up * VerticalSpeed );
        Controller.Move(AppliedMovement * Time.deltaTime);

        if (LaunchVelocity.magnitude > 0.1f)
        {
            LaunchVelocity = Vector3.Lerp(LaunchVelocity, Vector3.zero, MomentumDrag * Time.deltaTime);
        }
        else
        {
            LaunchVelocity = Vector3.zero;
        }
    }

    public void ResetHorizontalSpeed()
    {
        CurrentSpeed = Mathf.Clamp(CurrentSpeed, 0f, TopSpeed);
    }

    public void SignalScoreAction(ScoringActions action)
    {
        StyleEvent?.SignalAction(action);
    }

    public void SignalScoreActionPerSecond(ScoringActions action)
    {
        StyleEvent?.SignalPerSecond(action);
    }

    public void SpawnObject(GameObject obj)
    {
        Instantiate(obj, transform.position, transform.rotation);
    }

    public void Hurt(int damage, Vector3 fromDir)
    {
        if (!Immune)
        {
            // Take damage
            Health -= damage;
            SignalScoreAction(ScoringActions.Hit);
            // Choose a state to enter: if still alive, enter Hurt. if dead, enter Death
            if (Health <= 0)
            {
                // Player died
                Die();
            }
            else
            {
                // Switch state to PlayerHurt
                SwitchState(new PlayerHurt(fromDir));
            }
        }
    }

    public void Die()
    {
        SwitchState(new PlayerDying());
        LevelManager.inst.Failed();
    }
    
    public void EnablePlayer()
    {
        // Initialize unassigned variables
        RefreshAirUses();

        CurrentStyle = -1;
        for (int i = 0; i < UsableStyles.Length; i++)
        {
            if (UsableStyles[i])
            {
                CurrentStyle = i;
                Trail.sharedMaterial.color = StyleColors.Color[CurrentStyle + 1];
                break;
            }
        }

        if (GrappleLine != null)
        {
            GrappleLine.positionCount = 0;
        }

        SwitchState(new PlayerFalling());
    }

    public void DisablePlayer()
    {
        SwitchState(new PlayerInactive());
    }

    // MonoBehavior fuctions
    void Awake()
    {
        inst = this;

        Health = MaxHealth;
        RefreshAirUses();
        _state = new PlayerInactive();
        _state.StateEnter(this);
    }

    // Update
    // NOTE: Only put things that happen regardless of state into the update function raw
    // All other functionality must be within its own state
    void Update()
    {
        // Process inputs from the player
        if (GameManager.inst.State == GameState.Game)
        {
            HandleInput();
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

    void LateUpdate()
    {
        // If the player is below y = 0, they must die
        if (transform.position.y < 0)
        {
            // Shut up player. Die.
            Die();
        }
    }
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // Trigger shattering platforms when the player lands on top of them
        if (hit.normal.y > 0.5f)
        {
            ShatteringPlatforms platform = hit.collider.GetComponent<ShatteringPlatforms>();
            if (platform != null)
            {
                platform.TriggerShatter();
            }
        }
    }

}
