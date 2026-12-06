using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    // Adjustable health and fall boundary settings
    public int maxHealth = 6;
    public int currentHealth;
    // public float fallLimit = -20f;
    
    public bool Immune {get; set;} = true;

    private Vector3 spawnPosition;

    void Start()
    {
        // Initialize health and remember the starting position
        currentHealth = maxHealth;
        spawnPosition = transform.position;
    }

    void Update()
    {
        // Respawn if the player falls below the map
        /*
        // NOTE: Falling is handled by core PlayerController
        if (transform.position.y < fallLimit)
        {
            Respawn();
        }
        */
    }

    // Called by enemy projectiles and obstacles
    public void TakeDamage(int damage)
    {
        // Do not take damage if the player is immune
        if (Immune) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        // Respawn when health reaches zero
        if (currentHealth <= 0)
        {
            Respawn();
        }
    }

    // NOTE: This respawn script will likely be replaced with the LevelManager's respawn script.
    void Respawn()
    {
        CharacterController controller =
            GetComponent<CharacterController>();

        PlayerController player =
            GetComponent<PlayerController>();

        // Temporarily disable the controller to teleport safely
        controller.enabled = false;
        transform.position = spawnPosition;
        controller.enabled = true;

        // Reset movement and restore style abilities
        player.VerticalSpeed = 0f;
        player.CurrentSpeed = 0f;
        player.LaunchVelocity = Vector3.zero;
        player.SwitchState(new PlayerFalling());
        player.RefreshAirUses();

        // Restore full health
        currentHealth = maxHealth;

        // Reset and randomize enemies and obstacles
        EnemySpawner spawner = FindAnyObjectByType<EnemySpawner>();

        if (spawner != null)
        {
            spawner.ResetEnemies();
        }
    }
}