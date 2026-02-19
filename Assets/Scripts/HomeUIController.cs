using TMPro;
using UnityEngine;

public class HomeUIController : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text goldText;
    public TMP_Text modeText;
    public TMP_Text deckText;

    private void Awake()
    {
        // Ensure wallet exists and loaded
        AccountWallet.EnsureExists();
        RefreshStaticTexts();
        UpdateGold(AccountWallet.I.Gold);
    }

    private void OnEnable()
    {
        AccountWallet.EnsureExists();
        AccountWallet.I.OnGoldChanged += UpdateGold;
    }

    private void OnDisable()
    {
        if (AccountWallet.I != null)
            AccountWallet.I.OnGoldChanged -= UpdateGold;
    }

    public void SetModeAI()
    {
        PlayerSelection.SelectedMode = PlayerSelection.Mode.AI;
        RefreshStaticTexts();
    }

    public void NextDeck()
    {
        PlayerSelection.SelectedDeckId++;
        if (PlayerSelection.SelectedDeckId > 2) PlayerSelection.SelectedDeckId = 0; // 3 decks placeholder
        RefreshStaticTexts();
    }

    public void PrevDeck()
    {
        PlayerSelection.SelectedDeckId--;
        if (PlayerSelection.SelectedDeckId < 0) PlayerSelection.SelectedDeckId = 2;
        RefreshStaticTexts();
    }

    private void RefreshStaticTexts()
    {
        if (modeText != null)
            modeText.text = "VS AI";

        if (deckText != null)
            deckText.text = $"Deck {PlayerSelection.SelectedDeckId + 1}";
    }

    private void UpdateGold(int value)
    {
        if (goldText != null)
            goldText.text = value.ToString();
    }
}