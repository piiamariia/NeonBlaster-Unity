using UnityEngine;

/// <summary>
/// Handles player shooting in a 2D space game.
/// Rotates the player to face the mouse and shoots bullets toward the cursor with a fire rate limit.
/// </summary>
public class PlayerShooting : MonoBehaviour
{
    [Header("Bullet Settings")]
    [Tooltip("Bullet prefab to spawn when shooting")]
    public GameObject bulletPrefab;

    [Tooltip("Speed at which the bullet moves")]
    public float bulletSpeed = 10f;

    [Tooltip("Time interval (seconds) between shots")]
    public float fireRate = 0.25f;

    // Tracks when the player can fire next
    private float nextFireTime = 0f;

    void Update()
    {
        // 1️⃣ Rotate the player to face the mouse cursor
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f; // Ensure we're on the 2D plane
        Vector3 direction = (mousePos - transform.position).normalized;

        // Set the player's "up" vector to point towards the mouse
        transform.up = direction;

        // 2️⃣ Shoot when left mouse button is pressed and cooldown has passed
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot(direction);
            nextFireTime = Time.time + fireRate; // Reset cooldown timer
        }
    }

    /// <summary>
    /// Spawns a bullet and sets its velocity in the given direction.
    /// </summary>
    /// <param name="direction">Normalized direction vector toward which the bullet moves</param>
    void Shoot(Vector3 direction)
    {
        // Instantiate a new bullet at the player's position with no rotation
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);

        // Set bullet's velocity using Rigidbody2D
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * bulletSpeed;
        }
    }
}