using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject root;         // Panel root (enable/disable)
    public TMP_Text titleText;      // "Victory" / "Defeat"
    public Button restartButton;

    private Action onRestart;

    private void Awake()
    {
        if (root != null) root.SetActive(false);

        if (restartButton != null)
            restartButton.onClick.AddListener(() =>
            {
                if (onRestart != null) onRestart.Invoke();
            });
    }

    public void Show(bool playerWon, Action restartCallback)
    {
        onRestart = restartCallback;

        if (titleText != null)
            titleText.text = playerWon ? "VICTORY" : "DEFEAT";

        if (root != null) root.SetActive(true);
        else gameObject.SetActive(true);
    }
}