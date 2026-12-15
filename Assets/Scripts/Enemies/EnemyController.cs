using UnityEngine;
using UnityEngine.Events;

public class EnemyController : MonoBehaviour
{
    // Player and prefab references
    public Transform player;
    public GameObject projectilePrefab;
    public GameObject deathEffectPrefab;

    // Adjustable enemy settings in the Inspector
    public float shootInterval = 2f;
    public float projectileSpeed = 15f;
    public float detectionRange = 25f;

    public StyleEventSO StyleEvent;

    private float timer;
    private bool isDead;

    void Start()
    {
        if (player == null)
        {
            player = PlayerController.inst.transform;
        }
        timer = shootInterval / 2;
    }

    void Update()
    {
        if (player == null || isDead) return;

        // Stop shooting if the player is hidden or out of range
        if (!CanSeePlayer())
        {
            timer = shootInterval / 2;
            return;
        }

        // Rotate toward the player without tilting vertically
        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        // Shoot at regular intervals
        timer += Time.deltaTime;

        if (timer >= shootInterval)
        {
            Shoot();
            timer = 0f;
        }
    }

    // Check distance and line of sight using a raycast
    bool CanSeePlayer()
    {
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        Vector3 direction = player.position - origin;

        if (direction.magnitude > detectionRange)
            return false;

        // Solid walls and buildings block enemy vision
        if (Physics.Raycast(origin, direction.normalized,
            out RaycastHit hit, direction.magnitude,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            return hit.collider.CompareTag("Player");
        }

        return false;
    }

    // Spawn and launch a projectile toward the player
    void Shoot()
    {
        if (projectilePrefab == null) return;

        Vector3 spawnPosition = transform.position
            + transform.forward * 1.5f;

        Vector3 direction =
            (player.position - spawnPosition).normalized;

        GameObject bullet = Instantiate(
            projectilePrefab, spawnPosition, Quaternion.identity);

        bullet.GetComponent<Rigidbody>().linearVelocity =
            direction * projectileSpeed;

        bullet.GetComponent<EnemyProjectile>().MovingDirection = direction;

        // Remove unused bullets after 5 seconds
        Destroy(bullet, 5f);
    }

    // Enemies can only be killed by the player's dash ability
    void OnTriggerEnter(Collider other)
    {
        if (isDead) return;

        PlayerController playerController = null;
        bool directHit = false;

        if (other.CompareTag("Player"))
        {
            playerController = other.GetComponent<PlayerController>();
            if ( ( playerController.transform.position.y >= transform.position.y && playerController.State is PlayerFalling )
                || playerController.State is PlayerDashing
                || playerController.State is PlayerStomping
                || playerController.State is PlayerGrappling)
            {
                directHit = true;
                isDead = true;
            }
        }
        else if (other.CompareTag("Player Hitbox"))
        {
            isDead = true;
        }

        // TODO: Have a check for stomp effect radius

        if (isDead)
        {
            // Spawn the bubble effect at the enemy's position
            if (deathEffectPrefab != null)
            {
                Instantiate(deathEffectPrefab,
                    transform.position, Quaternion.identity);
            }

            // On stomping, restore the player's abilities and make the player jump
            if (directHit)
            {
                playerController.RefreshAirUses();
                if (!(playerController.State is PlayerStomping)) 
                {
                    playerController.SwitchState(new PlayerJumping());
                }
                else
                {
                    playerController.SwitchState(new PlayerStomping());
                }
                playerController.ResetHorizontalSpeed();
            }
            
            StyleEvent?.SignalAction(ScoringActions.Kill);
            LevelManager.inst.EnemyKilled();
            Destroy(gameObject);
        }
    }
}