using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HexUnitDetailsPanel : MonoBehaviour
{
    [Header("Auto-Wire (finds by NAME in your hierarchy)")]
    public bool autoWireOnAwake = true;

    [Header("UI References (optional)")]
    public Image iconImage;       // ImageObj
    public TMP_Text nameText;     // Title
    public TMP_Text levelText;    // Level (inside Iconlvl)
    public Image levelBarFill;    // Bar (Image fill)
    public TMP_Text countingText; // Counting
    public TMP_Text statsText;    // StatsText
    public TMP_Text costText;     // CostText
    public Button equipButton;    // EquipButton
    public Button upgradeButton;  // UpgradeButton
    public Button closeButton;    // CloseButton

    [Header("Runtime")]
    public DeckLoadout deck;
    public CardDatabase database;
    public HexMyTeamPanel8 myTeamPanel;

    private UnitCard currentCard;
    private int targetSlot = -1;

    private void Awake()
    {
        if (autoWireOnAwake)
            TryAutoWireByName();

        if (closeButton != null) closeButton.onClick.AddListener(Hide);
        if (equipButton != null) equipButton.onClick.AddListener(OnEquip);
        if (upgradeButton != null) upgradeButton.onClick.AddListener(OnUpgrade);

        gameObject.SetActive(false);

        AccountWallet.EnsureExists();
        HexUnitProgression.EnsureExists();
    }

    private void TryAutoWireByName()
    {
        var popup = transform.Find("Popup");
        if (popup == null) popup = transform;

        var header = popup.Find("Header") ?? popup;
        var body = popup.Find("Body") ?? popup;
        var footer = popup.Find("Footer") ?? popup;

        iconImage ??= FindDeep<Image>(header, "ImageObj");
        nameText ??= FindDeep<TMP_Text>(header, "Title");
        levelText ??= FindDeep<TMP_Text>(header, "Level");
        countingText ??= FindDeep<TMP_Text>(header, "Counting");
        closeButton ??= FindDeep<Button>(header, "CloseButton");

        // أول Image اسمه Bar داخل الهيدر (غالباً هو fill)
        levelBarFill ??= FindDeep<Image>(header, "Bar");

        statsText ??= FindDeep<TMP_Text>(body, "StatsText");
        costText ??= FindDeep<TMP_Text>(body, "CostText");

        equipButton ??= FindDeep<Button>(footer, "EquipButton");
        upgradeButton ??= FindDeep<Button>(footer, "UpgradeButton");
    }

    private static T FindDeep<T>(Transform root, string name) where T : Component
    {
        if (root == null) return null;

        // BFS search
        var q = new System.Collections.Generic.Queue<Transform>();
        q.Enqueue(root);

        while (q.Count > 0)
        {
            var t = q.Dequeue();
            if (t.name == name)
            {
                var c = t.GetComponent<T>();
                if (c != null) return c;
            }

            for (int i = 0; i < t.childCount; i++)
                q.Enqueue(t.GetChild(i));
        }

        return null;
    }

    public void Show(UnitCard card, int slotIndex)
    {
        if (card == null) return;

        currentCard = card;
        targetSlot = slotIndex;

        HexUnitProgression.EnsureExists();
        AccountWallet.EnsureExists();

        int lvl = HexUnitProgression.I.GetLevel(card.cardId, 1);
        lvl = card.ClampLevel(lvl);

        if (iconImage != null) iconImage.sprite = card.icon;
        if (nameText != null) nameText.text = card.displayName;
        if (levelText != null) levelText.text = lvl.ToString();

        if (levelBarFill != null)
        {
            float fill = (card.maxLevel <= 1) ? 1f : Mathf.Clamp01((lvl - 1f) / (card.maxLevel - 1f));
            levelBarFill.fillAmount = fill;
        }

        int nextLvl = Mathf.Min(card.maxLevel, lvl + 1);
        int atk = card.GetAttackAtLevel(lvl);
        int def = card.GetDefenseAtLevel(lvl);
        int hp = card.GetHpAtLevel(lvl);

        int atkN = card.GetAttackAtLevel(nextLvl);
        int defN = card.GetDefenseAtLevel(nextLvl);
        int hpN = card.GetHpAtLevel(nextLvl);

        if (statsText != null)
        {
            statsText.text =
                $"Level {lvl}/{card.maxLevel}\n" +
                $"ATK: {atk}  → {atkN}\n" +
                $"DEF: {def}  → {defN}\n" +
                $"HP : {hp}   → {hpN}";
        }

        int goldCost = card.GetUpgradeGoldCost(lvl);
        int shardCost = card.GetUpgradeShardsCost(lvl);
        int shardsHave = HexUnitProgression.I.GetShards(card.cardId);

        if (costText != null)
        {
            string shardsLine = card.requireShards ? $" | Shards: {shardsHave}/{shardCost}" : "";
            costText.text = (lvl >= card.maxLevel) ? "MAX LEVEL" : $"Upgrade Cost: {goldCost} Gold{shardsLine}";
        }

        if (countingText != null)
            countingText.text = (lvl >= card.maxLevel) ? "MAX" : $"{goldCost}G";

        if (upgradeButton != null)
            upgradeButton.interactable = (lvl < card.maxLevel);

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        currentCard = null;
        targetSlot = -1;
        gameObject.SetActive(false);
    }

    private void OnEquip()
    {
        if (deck == null || currentCard == null) return;

        deck.EnsureSlots();

        int slot = targetSlot;
        if (slot < 0 || slot >= 8)
        {
            slot = deck.FindFirstEmptySlot();
            if (slot < 0) slot = 0;
        }

        deck.SetSlot(slot, currentCard);
        myTeamPanel?.Rebuild();
        Hide();
    }

    private void OnUpgrade()
    {
        if (currentCard == null) return;

        HexUnitProgression.EnsureExists();
        if (HexUnitProgression.I.TryUpgrade(currentCard, out string reason))
        {
            myTeamPanel?.Rebuild();
            Show(currentCard, targetSlot);
        }
        else
        {
            Debug.Log($"Upgrade failed: {reason}");
        }
    }
}