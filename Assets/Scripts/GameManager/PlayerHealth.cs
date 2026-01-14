using UnityEngine;

/// <summary>
/// Handles the player's health and detects collisions with enemies.
/// When the player collides with an enemy, triggers Game Over and destroys the player.
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    // Reference to the GameManager to notify when the player dies
    private GameManager gameManager;

    // Tracks whether the player is already dead to prevent multiple triggers
    private bool isDead = false;

    void Start()
    {
        /*
         * Find the GameManager in the scene.
         * Using FindFirstObjectByType is the modern Unity approach instead of deprecated FindObjectOfType.
         */
        gameManager = FindFirstObjectByType<GameManager>();
    }

    /// <summary>
    /// Detect collisions with enemy objects.
    /// </summary>
    /// <param name="other">The Collider2D that entered the trigger</param>
    void OnTriggerEnter2D(Collider2D other)
    {
        // If player is already dead, do nothing
        if (isDead) return;

        // Check if the collided object is an enemy
        if (other.CompareTag("Enemy"))
        {
            isDead = true;               // Mark the player as dead
            gameManager.GameOver();      // Notify GameManager to trigger Game Over UI
            Destroy(gameObject);         // Remove player from the scene
        }
    }
}