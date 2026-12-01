using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Target & Camera")]
    public Transform target;
    public Transform cameraTransform; // Drag your child Camera object here

    [Header("Look Settings")]
    public float lookSpeed = 3f;
    public float verticalLowerBoundAngle = -75f;
    public float verticalUpperBoundAngle = 80f;
    public InputActionReference lookAction;

    [Header("Collision Settings")]
    public LayerMask collisionLayers; // Set this to your Ground/Wall layers (exclude Player!)
    public float cameraRadius = 0.25f;
    public float minDistanceFromPivot = 0.5f;

    private Vector3 lookDelta;
    private Vector3 lookVector;
    private Vector3 defaultLocalPos;
    private float maxCameraDistance;

    void Start()
    {
        lookVector = Vector3.zero;
        LockCursor();

        // Automatically grab the child camera if not assigned in Inspector
        if (cameraTransform == null && transform.childCount > 0)
        {
            cameraTransform = transform.GetChild(0);
        }

        if (cameraTransform != null)
        {
            defaultLocalPos = cameraTransform.localPosition;
            maxCameraDistance = defaultLocalPos.magnitude;
        }
    }

    void Update()
    {
        // Re-lock the cursor if you pressed Escape in the Editor and clicked back into the game
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
        {
            LockCursor();
        }
    }

    void LateUpdate()
    {
        AdjustCameraOrientation();
        PreventCameraClipping();
    }

    private void AdjustCameraOrientation()
    {
        transform.position = target.transform.position;

        Vector2 look = lookAction.action.ReadValue<Vector2>();
        look = Vector2.ClampMagnitude(look, 1f) * lookSpeed;
        lookDelta = new Vector3(-look.y, look.x, 0) * Time.deltaTime;
        lookVector += lookDelta;
        lookVector.x = Mathf.Clamp(lookVector.x, verticalLowerBoundAngle, verticalUpperBoundAngle);

        if (lookVector.y > 180)
        {
            lookVector.y -= 360f;
        }
        else if (lookVector.y < -180)
        {
            lookVector.y += 360f;
        }

        transform.eulerAngles = lookVector;
    }

    private void PreventCameraClipping()
    {
        if (cameraTransform == null) return;

        // Direction from the pivot out to where the camera wants to be
        Vector3 desiredWorldPos = transform.TransformPoint(defaultLocalPos);
        Vector3 direction = (desiredWorldPos - transform.position).normalized;

        // Cast a sphere backward from the pivot to detect floors and walls
        if (Physics.SphereCast(transform.position, cameraRadius, direction, out RaycastHit hit, maxCameraDistance, collisionLayers))
        {
            // Pull the camera in just in front of the floor/wall
            float safeDistance = Mathf.Clamp(hit.distance, minDistanceFromPivot, maxCameraDistance);
            cameraTransform.localPosition = defaultLocalPos.normalized * safeDistance;
        }
        else
        {
            // No obstacle, return to normal offset
            cameraTransform.localPosition = defaultLocalPos;
        }
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
