using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles restarting the current scene when the player clicks the "Play Again" button.
/// Ensures the game time is reset so the game runs normally after restart.
/// </summary>
public class RestartGame : MonoBehaviour
{
    /// <summary>
    /// Restart the current scene.
    /// </summary>
    public void Restart()
    {
        // Reset time scale in case the game was paused (Time.timeScale = 0 during Game Over)
        Time.timeScale = 1f;

        // Reload the currently active scene to start a new game
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}