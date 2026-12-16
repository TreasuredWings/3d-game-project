using UnityEngine;

public class RetractablePlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    public Vector3 slideOffset = new Vector3(0f, 0f, 0f); // Direction & distance into tower
    public float speed = 2f;
    public float pauseDuration = 1.5f;
    public float startDelay = 0f;

    private Vector3 extendedPos;
    private Vector3 retractedPos;
    private Vector3 targetPos;
    private float waitTimer;

    void Start()
    {
        extendedPos = transform.localPosition;
        retractedPos = extendedPos + slideOffset;
        targetPos = retractedPos;
        waitTimer = startDelay;
    }

    void Update()
    {
        // Wait at each end before sliding again
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        // Smoothly move toward the target position
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetPos, speed * Time.deltaTime);

        // Switch direction once reached
        if (Vector3.Distance(transform.localPosition, targetPos) < 0.01f)
        {
            targetPos = (targetPos == retractedPos) ? extendedPos : retractedPos;
            waitTimer = pauseDuration;
        }
    }
}
