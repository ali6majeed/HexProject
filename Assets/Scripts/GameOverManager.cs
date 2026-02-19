using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("References")]
    public GameOverUI gameOverUI;

    [Header("MainBase Names (must match scene objects)")]
    public string mainBaseAName = "MainBase_A";
    public string mainBaseBName = "MainBase_B";

    private bool ended;

    private void Awake()
    {
        // Ensure normal speed when starting scene
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (ended) return;

        // MainBase objects are destroyed when HP reaches 0 (in your project they "disappear")
        bool aAlive = GameObject.Find(mainBaseAName) != null;
        bool bAlive = GameObject.Find(mainBaseBName) != null;

        if (!aAlive && bAlive)
        {
            EndGame(playerWon: false);
        }
        else if (!bAlive && aAlive)
        {
            EndGame(playerWon: true);
        }
        else if (!aAlive && !bAlive)
        {
            // Rare case: both destroyed same frame
            EndGame(playerWon: false);
        }
    }

    private void EndGame(bool playerWon)
    {
        ended = true;

        // Freeze the match
        Time.timeScale = 0f;

        if (gameOverUI != null)
            gameOverUI.Show(playerWon, Restart);
        else
            Debug.LogWarning("GameOverUI is not assigned in GameOverManager.");
    }

    public void Restart()
    {
        // Unfreeze before reloading
        Time.timeScale = 1f;

        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex);
    }
}