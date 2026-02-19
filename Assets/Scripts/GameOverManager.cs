using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("References")]
    public GameOverUI gameOverUI;

    [Header("MainBase Names (must match scene objects)")]
    public string mainBaseAName = "MainBase_A";
    public string mainBaseBName = "MainBase_B";

    [Header("Account Reward")]
    public int winRewardGold = 20;

    private bool ended;
    private bool lastResultWon;
    private bool rewardClaimed;

    private void Awake()
    {
        Time.timeScale = 1f;
        AccountWallet.EnsureExists();
    }

    private void Update()
    {
        if (ended) return;

        bool aAlive = GameObject.Find(mainBaseAName) != null;
        bool bAlive = GameObject.Find(mainBaseBName) != null;

        if (!aAlive && bAlive)
            EndGame(playerWon: false);
        else if (!bAlive && aAlive)
            EndGame(playerWon: true);
        else if (!aAlive && !bAlive)
            EndGame(playerWon: false);
    }

    private void EndGame(bool playerWon)
    {
        ended = true;
        lastResultWon = playerWon;
        rewardClaimed = false;

        Time.timeScale = 0f;

        if (gameOverUI != null)
            gameOverUI.Show(playerWon, Restart, BackHome);
        else
            Debug.LogWarning("GameOverUI is not assigned in GameOverManager.");
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex);
    }

    public void BackHome()
    {
        // Ì„‰⁄ «· ﬂ—«—
        if (!rewardClaimed && lastResultWon)
        {
            rewardClaimed = true;
            AccountWallet.EnsureExists();
            AccountWallet.I.AddGold(winRewardGold);
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene("HomeScene");
    }
}