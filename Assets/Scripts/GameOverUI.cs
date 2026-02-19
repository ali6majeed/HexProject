using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject root;         // Panel root (enable/disable)
    public TMP_Text titleText;      // "VICTORY" / "DEFEAT"
    public Button restartButton;

    [Header("Optional")]
    public Button backHomeButton;   // “— «·—ÃÊ⁄ ··ÂÊ„

    private Action onRestart;
    private Action onBackHome;

    private void Awake()
    {
        if (root != null) root.SetActive(false);

        if (restartButton != null)
            restartButton.onClick.AddListener(() => onRestart?.Invoke());

        if (backHomeButton != null)
            backHomeButton.onClick.AddListener(() => onBackHome?.Invoke());
    }

    public void Show(bool playerWon, Action restartCallback, Action backHomeCallback)
    {
        onRestart = restartCallback;
        onBackHome = backHomeCallback;

        if (titleText != null)
            titleText.text = playerWon ? "VICTORY" : "DEFEAT";

        if (root != null) root.SetActive(true);
        else gameObject.SetActive(true);

        // backHomeButton ÌŸÂ— œ«∆„« (√‰   ﬁœ—  Œ·ÌÂ ÌŸÂ— ›ﬁÿ ›Ì «·›Ê“ ·Ê  »€Ï)
        if (backHomeButton != null)
            backHomeButton.gameObject.SetActive(true);
    }
}