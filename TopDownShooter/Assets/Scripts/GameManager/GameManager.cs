using UnityEngine;
using TMPro;
using System.Collections;

/// <summary>
/// Manages the core game state: score tracking, Game Over logic, and UI animations.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Text component to display the player's score")]
    public TMP_Text scoreText;

    [Tooltip("Panel displayed when the game is over")]
    public GameObject gameOverPanel;

    // Reference to CanvasGroup for controlling fade-in and interactivity
    private CanvasGroup gameOverCanvas;

    // Internal game state
    private int score = 0;
    private bool isGameOver = false;

    void Start()
    {
        /*
         * Cache the CanvasGroup component for Game Over panel.
         * Set initial state: invisible and non-interactable.
         */
        gameOverCanvas = gameOverPanel.GetComponent<CanvasGroup>();
        gameOverCanvas.alpha = 0f;
        gameOverCanvas.interactable = false;
        gameOverCanvas.blocksRaycasts = false;
    }

    /// <summary>
    /// Adds points to the player's score and updates the UI.
    /// </summary>
    /// <param name="amount">Points to add</param>
    public void AddScore(int amount)
    {
        if (isGameOver) return; // Prevent score changes after game over

        score += amount;
        scoreText.text = "Score: " + score;
    }

    /// <summary>
    /// Triggers the Game Over state and starts the UI animation.
    /// </summary>
    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        StartCoroutine(GameOverAnimation());
    }

    /// <summary>
    /// Coroutine to animate Game Over panel: fade-in and slide from bottom.
    /// Time is unscaled to allow animation even when Time.timeScale = 0.
    /// </summary>
    private IEnumerator GameOverAnimation()
    {
        // Pause the game
        Time.timeScale = 0f;

        float t = 0f;

        // Starting position (slightly below the final position)
        Vector3 startPos = gameOverPanel.transform.localPosition + new Vector3(0, -150, 0);
        Vector3 endPos = gameOverPanel.transform.localPosition;

        // Place panel at start position
        gameOverPanel.transform.localPosition = startPos;

        // Animate alpha and position over time
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * 2f; // Use unscaledDeltaTime so animation works while paused

            gameOverCanvas.alpha = t;
            gameOverPanel.transform.localPosition = Vector3.Lerp(startPos, endPos, t);

            yield return null;
        }

        // Ensure panel is fully visible and interactable
        gameOverCanvas.alpha = 1f;
        gameOverCanvas.interactable = true;
        gameOverCanvas.blocksRaycasts = true;
    }
}