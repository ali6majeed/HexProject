using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HomeDeckUIController : MonoBehaviour
{
    [Header("Data")]
    public DeckLoadout deck;                 // Deck_Default
    public CardDatabase cardDatabase;        // CardDatabase_Main

    [Header("Panels")]
    public GameObject deckPanel;             // DeckPanel
    public GameObject cardListPanel;         // CardListPanel (Active OFF)

    [Header("Main Buttons")]
    public Button openDeckButton;            // ÒÑ DECK 1
    public Button closeButton;               // CloseButton ÏÇÎá DeckPanel

    [Header("Choose Buttons (inside DeckPanel)")]
    public Button chooseCommonButton;
    public Button chooseRareButton;
    public Button chooseEpicButton;

    [Header("Card List UI")]
    public Transform listContent;            // ListContent ÏÇÎá CardListPanel
    public Button backButton;                // BackButton ÏÇÎá CardListPanel
    public Button cardButtonPrefab;          // UI_CardButton (Prefab)

    [Header("Texts")]
    public TMP_Text selectedCommonText;
    public TMP_Text selectedRareText;
    public TMP_Text selectedEpicText;

    [Header("Label Names")]
    public string commonLabel = "Common1";
    public string rareLabel = "Rare1";
    public string epicLabel = "Epic1";
    public string separator = ": ";

    private UnitTier pickingTier = UnitTier.Common;

    private void Awake()
    {
        if (openDeckButton != null) openDeckButton.onClick.AddListener(OpenDeck);
        if (closeButton != null) closeButton.onClick.AddListener(CloseDeck);

        if (chooseCommonButton != null) chooseCommonButton.onClick.AddListener(() => OpenCardList(UnitTier.Common));
        if (chooseRareButton != null) chooseRareButton.onClick.AddListener(() => OpenCardList(UnitTier.Rare));
        if (chooseEpicButton != null) chooseEpicButton.onClick.AddListener(() => OpenCardList(UnitTier.Epic));

        if (backButton != null) backButton.onClick.AddListener(CloseCardList);
    }

    private void Start()
    {
        if (deckPanel != null) deckPanel.SetActive(false);
        if (cardListPanel != null) cardListPanel.SetActive(false);
        RefreshTexts();
    }

    public void OpenDeck()
    {
        if (deckPanel != null) deckPanel.SetActive(true);
        if (cardListPanel != null) cardListPanel.SetActive(false);
        RefreshTexts();
    }

    public void CloseDeck()
    {
        if (deckPanel != null) deckPanel.SetActive(false);
        if (cardListPanel != null) cardListPanel.SetActive(false);
    }

    private void OpenCardList(UnitTier tier)
    {
        pickingTier = tier;
        if (cardListPanel != null) cardListPanel.SetActive(true);
        BuildCardButtonsForTier(tier);
    }

    private void CloseCardList()
    {
        if (cardListPanel != null) cardListPanel.SetActive(false);
    }

    private void BuildCardButtonsForTier(UnitTier tier)
    {
        if (listContent == null || cardButtonPrefab == null || cardDatabase == null) return;

        for (int i = listContent.childCount - 1; i >= 0; i--)
            Destroy(listContent.GetChild(i).gameObject);

        var cards = cardDatabase.GetByTier(tier);

        for (int i = 0; i < cards.Count; i++)
        {
            var c = cards[i];
            if (c == null) continue;

            var btn = Instantiate(cardButtonPrefab, listContent);
            var txt = btn.GetComponentInChildren<TMP_Text>();
            if (txt != null) txt.text = c.displayName;

            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => SelectCard(c));
        }
    }

    private void SelectCard(UnitCard card)
    {
        if (deck == null || card == null) return;

        if (pickingTier == UnitTier.Common) deck.selectedCommon = card;
        else if (pickingTier == UnitTier.Rare) deck.selectedRare = card;
        else if (pickingTier == UnitTier.Epic) deck.selectedEpic = card;

        RefreshTexts();
        CloseCardList();
    }

    public void RefreshTexts()
    {
        if (deck == null) return;

        if (selectedCommonText != null)
            selectedCommonText.text = commonLabel + separator + CardName(deck.selectedCommon);

        if (selectedRareText != null)
            selectedRareText.text = rareLabel + separator + CardName(deck.selectedRare);

        if (selectedEpicText != null)
            selectedEpicText.text = epicLabel + separator + CardName(deck.selectedEpic);
    }

    private string CardName(UnitCard c) => c == null ? "(None)" : c.displayName;
}