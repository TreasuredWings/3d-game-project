using System.Collections;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer), typeof(Collider))]
public class DisappearingPlatform : MonoBehaviour
{
    [Header("Timer Settings")]
    public float visibleDuration = 3f;   // Seconds platform stays solid
    public float hiddenDuration = 2f;    // Seconds platform stays invisible
    public float startDelay = 0f;        // Offset timing between multiple platforms

    [Header("Warning Flash (Optional)")]
    public bool flashBeforeDisappearing = true;
    public float warningTime = 1f;       // Starts blinking 1s before vanishing

    [Header("Flash Type Settings")]
    public bool FlashWithMats = true;
    public Material StdMat;
    public Material FlashMat;

    private MeshRenderer meshRenderer;
    private Collider platformCollider;
    private bool _cycleFlag = false;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        platformCollider = GetComponent<Collider>();
    }

    void Start()
    {
        StartCoroutine(PlatformCycle());
    }

    private IEnumerator PlatformCycle()
    {
        if (startDelay > 0f)
        {
            yield return new WaitForSeconds(startDelay);
        }

        while (true)
        {
            // 1. Platform is solid and visible
            meshRenderer.enabled = true;
            if (FlashWithMats)
            {
                meshRenderer.sharedMaterial = StdMat;
                _cycleFlag = false;
            }
            platformCollider.enabled = true;

            if (flashBeforeDisappearing && visibleDuration > warningTime)
            {
                yield return new WaitForSeconds(visibleDuration - warningTime);

                // Blink visibility rapidly as a warning
                float time = 0f;
                while (time < warningTime)
                {
                    if (FlashWithMats && _cycleFlag)
                    {
                        meshRenderer.sharedMaterial = StdMat;
                        _cycleFlag = false;
                    }
                    else if (FlashWithMats && !_cycleFlag)
                    {
                        meshRenderer.sharedMaterial = FlashMat;
                        _cycleFlag = true;
                    }
                    else
                    {
                        meshRenderer.enabled = !meshRenderer.enabled;
                    }
                    
                    yield return new WaitForSeconds(0.15f);
                    time += 0.15f;
                }
            }
            else
            {
                yield return new WaitForSeconds(visibleDuration);
            }

            // 2. Platform disappears (invisible & non-solid)
            meshRenderer.enabled = false;
            platformCollider.enabled = false;
            yield return new WaitForSeconds(hiddenDuration);
        }
    }
}
