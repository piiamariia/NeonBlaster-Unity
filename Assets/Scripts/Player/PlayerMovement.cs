using UnityEngine;

/// Handles player movement using Rigidbody2D physics.
/// Reads keyboard input and moves the player smoothly in 2D space.


public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Movement speed of the player in units per second")]
    public float moveSpeed = 5f;

    // Reference to the player's Rigidbody2D component
    private Rigidbody2D rb;

    // Stores the current input direction (x = horizontal, y = vertical)
    private Vector2 movement;

    void Awake()
    {
        // Cache the Rigidbody2D component for better performance
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        /*
         * Read player input every frame.
         * We use Update() because input should be checked as often as possible,
         * not tied to the physics update rate.
         */

        movement.x = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right arrows
        movement.y = Input.GetAxisRaw("Vertical");   // W/S or Up/Down arrows

        // Normalize to prevent faster diagonal movement
        movement = movement.normalized;
    }

    void FixedUpdate()
    {
        /*
         * Move the player using physics.
         * Rigidbody movement must be done in FixedUpdate for stable and smooth results.
         */

        Vector2 newPosition = rb.position + movement * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);
    }
}