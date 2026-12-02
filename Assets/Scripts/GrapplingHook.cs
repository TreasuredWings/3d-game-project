using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(LineRenderer))]
public class GrapplingHook : MonoBehaviour
{
    [Header("References")]
    public Transform playerCamera;
    public LayerMask grappleableLayer;

    [Header("Grapple Settings")]
    public float maxDistance = 50f;
    public float grappleSpeed = 35f;
    public float stopDistance = 1.5f;
    public float aimRadius = 0.5f;

    [Header("Momentum Settings")]
    public float momentumCarryMultiplier = 1.0f; // Boost or trim launch speed
    public float momentumDrag = 2.5f;            // How fast air momentum fades

    [HideInInspector] public bool isGrappling;
    [HideInInspector] public Vector3 launchVelocity;

    private CharacterController controller;
    private LineRenderer lineRenderer;
    private Vector3 grapplePoint;
    private Vector3 currentGrappleDir;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 0;
    }

    void Update()
    {
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            StartGrapple();
        }
        else if (Mouse.current != null && Mouse.current.rightButton.wasReleasedThisFrame && isGrappling)
        {
            ReleaseWithMomentum();
        }

        if (isGrappling)
        {
            currentGrappleDir = (grapplePoint - transform.position).normalized;
            float distance = Vector3.Distance(transform.position, grapplePoint);

            if (distance > stopDistance)
            {
                controller.Move(currentGrappleDir * grappleSpeed * Time.deltaTime);
            }
            else
            {
                // Automatically sling past the trigger point with full momentum
                ReleaseWithMomentum();
            }
        }
        else if (launchVelocity.magnitude > 0.1f)
        {
            // Apply carried horizontal/forward momentum while Player.cs applies gravity
            Vector3 horizontalMomentum = new Vector3(launchVelocity.x, 0f, launchVelocity.z);
            controller.Move(horizontalMomentum * Time.deltaTime);

            // Smoothly bleed off momentum over time
            launchVelocity = Vector3.Lerp(launchVelocity, Vector3.zero, momentumDrag * Time.deltaTime);
        }
    }

    void LateUpdate()
    {
        if (!isGrappling) return;
        lineRenderer.SetPosition(0, transform.position);
        lineRenderer.SetPosition(1, grapplePoint);
    }

    void StartGrapple()
    {
        if (Physics.SphereCast(playerCamera.position, aimRadius, playerCamera.forward, out RaycastHit hit, maxDistance, grappleableLayer, QueryTriggerInteraction.Collide))
        {
            isGrappling = true;
            launchVelocity = Vector3.zero;
            grapplePoint = hit.collider.bounds.center; // Aims cleanly at the center of the orb/point
            lineRenderer.positionCount = 2;
        }
    }

    void ReleaseWithMomentum()
    {
        isGrappling = false;
        lineRenderer.positionCount = 0;
        launchVelocity = currentGrappleDir * grappleSpeed * momentumCarryMultiplier;
    }
}
