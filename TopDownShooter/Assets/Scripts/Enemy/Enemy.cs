using UnityEngine;

/// <summary>
/// Handles basic enemy behavior in a 2D space game.
/// The enemy moves toward the player, takes damage, and notifies the GameManager when destroyed.
/// </summary>
public class Enemy : MonoBehaviour
{
    [Header("Enemy Settings")]
    [Tooltip("Movement speed of the enemy in units per second")]
    public float moveSpeed = 3f;

    [Tooltip("Health points of the enemy")]
    public int health = 1;

    // Reference to the player's transform to move toward
    private Transform player;

    // Reference to GameManager to update score when enemy dies
    private GameManager gameManager;

    void Start()
    {
        /*
         * Find the player in the scene using the Player tag.
         * This allows enemies to track the player's position.
         */
        player = GameObject.FindWithTag("Player")?.transform;

        /*
         * Find the GameManager in the scene.
         * Using FindFirstObjectByType (modern Unity) is recommended instead of deprecated FindObjectOfType.
         */
        gameManager = FindFirstObjectByType<GameManager>();
    }

    void Update()
    {
        // If player doesn't exist (e.g., has been destroyed), do nothing
        if (player == null) return;

        // Calculate normalized direction vector toward the player
        Vector2 direction = (player.position - transform.position).normalized;

        // Move enemy toward the player each frame
        transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);
    }

    /// <summary>
    /// Called when the enemy takes damage.
    /// </summary>
    /// <param name="amount">Amount of damage to apply</param>
    public void TakeDamage(int amount)
    {
        health -= amount;

        if (health <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// Handles enemy death: increases score and destroys the GameObject.
    /// </summary>
    void Die()
    {
        if (gameManager != null)
        {
            gameManager.AddScore(1); // Increment score by 1
        }

        Destroy(gameObject); // Remove enemy from scene
    }

    /// <summary>
    /// Handles collision with bullets.
    /// </summary>
    /// <param name="other">Collider2D of the other object</param>
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            TakeDamage(1);           // Reduce health by 1
            Destroy(other.gameObject); // Remove the bullet
        }
    }
}