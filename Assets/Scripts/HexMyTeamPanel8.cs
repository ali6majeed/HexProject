using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HexMyTeamPanel8 : MonoBehaviour
{
    [Header("Data")]
    public CardDatabase database;
    public DeckLoadout deck;

    [Header("UI")]
    public ScrollRect scrollRect;
    public GameObject contentCategoryPrefab; // ContentCategory.prefab
    public GameObject cardPrefab;            // Card.prefab

    [Header("Details Panel (Upgrade/Equip)")]
    public HexUnitDetailsPanel detailsPanel;

    [Header("Behavior")]
    public bool rebuildOnEnable = true;
    public bool clearContentChildren = true;

    private int selectedSlotIndex = -1;

    private Transform ContentRoot => scrollRect != null ? scrollRect.content : null;

    private readonly List<GameObject> spawned = new List<GameObject>();

    private void OnEnable()
    {
        HexUnitProgression.EnsureExists();
        AccountWallet.EnsureExists();

        if (rebuildOnEnable)
            Rebuild();
    }

    [ContextMenu("Rebuild")]
    public void Rebuild()
    {
        if (database == null || deck == null || scrollRect == null || contentCategoryPrefab == null || cardPrefab == null)
        {
            Debug.LogWarning("[HexMyTeamPanel8] Missing references.", this);
            return;
        }

        deck.EnsureSlots();
        deck.LoadSlotsFromPrefs(database);

        if (detailsPanel != null)
        {
            detailsPanel.deck = deck;
            detailsPanel.database = database;
            detailsPanel.myTeamPanel = this;
        }

        ClearUI();

        BuildTeamSlotsSection();
        BuildTierSection(UnitTier.Common, "COMMON");
        BuildTierSection(UnitTier.Rare, "RARE");
        BuildTierSection(UnitTier.Epic, "EPIC");

        if (ContentRoot is RectTransform rt)
            LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
    }

    private void ClearUI()
    {
        var root = ContentRoot;
        if (root == null) return;

        for (int i = 0; i < spawned.Count; i++)
            if (spawned[i] != null) Destroy(spawned[i]);
        spawned.Clear();

        if (!clearContentChildren) return;

        for (int i = root.childCount - 1; i >= 0; i--)
            Destroy(root.GetChild(i).gameObject);
    }

    private void BuildTeamSlotsSection()
    {
        var section = Instantiate(contentCategoryPrefab, ContentRoot);
        section.name = "Section_MY_TEAM";
        spawned.Add(section);

        SetSectionTitle(section, "MY TEAM");

        // ÷»ÿ Grid ⁄‘«‰ Ì’Ì— 4 √⁄„œ… ◊ 2 ’›
        var grid = section.GetComponent<GridLayoutGroup>();
        if (grid != null)
        {
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 4;
            grid.cellSize = new Vector2(110, 180);
            grid.spacing = new Vector2(-5, -25);
        }

        for (int i = 0; i < 8; i++)
        {
            var c = deck.GetSlot(i);
            SpawnTeamSlotCard(section.transform, i, c);
        }
    }

    private void BuildTierSection(UnitTier tier, string title)
    {
        var section = Instantiate(contentCategoryPrefab, ContentRoot);
        section.name = $"Section_{title}";
        spawned.Add(section);

        SetSectionTitle(section, title);

        var cards = database.GetByTier(tier);
        for (int i = 0; i < cards.Count; i++)
            SpawnLibraryCard(section.transform, cards[i]);
    }

    private void SetSectionTitle(GameObject section, string title)
    {
        var tmps = section.GetComponentsInChildren<TextMeshProUGUI>(true);
        for (int i = 0; i < tmps.Length; i++)
        {
            if (tmps[i] != null && tmps[i].gameObject.name == "CatName")
            {
                tmps[i].text = title;
                return;
            }
        }
        if (tmps.Length > 0 && tmps[0] != null) tmps[0].text = title;
    }

    private void SpawnTeamSlotCard(Transform parent, int slotIndex, UnitCard card)
    {
        var go = Instantiate(cardPrefab, parent);
        go.name = $"TeamSlot_{slotIndex}";
        spawned.Add(go);

        var init = go.GetComponent<InitCards>();
        if (init == null) return;

        init.enabled = false; // Ì„‰⁄ Listener Õﬁ «·»ﬂÃ

        init.BtnCard.onClick.RemoveAllListeners();
        init.BtnCard.onClick.AddListener(() =>
        {
            selectedSlotIndex = slotIndex;
            if (card != null && detailsPanel != null)
                detailsPanel.Show(card, slotIndex);
            Rebuild(); // ⁄‘«‰ ‰Õœ¯À «·Â«Ì·«Ì 
        });

        bool isSelectedSlot = (selectedSlotIndex == slotIndex);
        init.Stroke.SetActive(isSelectedSlot);
        init.TitleStroke.SetActive(isSelectedSlot);
        if (isSelectedSlot && init.StrokeTitle != null) init.StrokeTitle.text = "SELECT";

        init.isPrenium.SetActive(false);

        if (card == null)
        {
            init.Title.text = "EMPTY";
            init.ObjLevel.SetActive(false);
            init.Stats.SetActive(false);
            init.isLoked.SetActive(false);
            init.RequireUnlock.text = "";
            init.Counting.text = "";
            init.ImgObj.sprite = null;
            return;
        }

        HexUnitProgression.EnsureExists();
        int lvl = HexUnitProgression.I.GetLevel(card.cardId, 1);

        init.Title.text = card.displayName;
        init.ObjLevel.SetActive(true);
        init.Level.text = lvl.ToString();

        // ‰⁄—÷ ATK/DEF »‘ﬂ· »”Ìÿ ›Ì Counting
        int atk = card.GetAttackAtLevel(lvl);
        int def = card.GetDefenseAtLevel(lvl);
        init.Counting.text = $"ATK {atk} / DEF {def}";

        init.BarLevel.fillAmount = (card.maxLevel <= 1) ? 1f : Mathf.Clamp01((lvl - 1f) / (card.maxLevel - 1f));

        init.ImgObj.sprite = card.icon;
        init.isLoked.SetActive(false);
        init.Stats.SetActive(false);
    }

    private void SpawnLibraryCard(Transform parent, UnitCard card)
    {
        var go = Instantiate(cardPrefab, parent);
        go.name = card != null ? $"Card_{card.displayName}" : "Card_Null";
        spawned.Add(go);

        var init = go.GetComponent<InitCards>();
        if (init == null) return;

        init.enabled = false;

        init.isPrenium.SetActive(false);

        if (card == null)
        {
            init.Title.text = "NULL";
            init.BtnCard.interactable = false;
            return;
        }

        HexUnitProgression.EnsureExists();

        bool unlocked = HexUnitProgression.I.IsUnlocked(card);
        int lvl = HexUnitProgression.I.GetLevel(card.cardId, 1);

        init.Title.text = card.displayName;
        init.ImgObj.sprite = card.icon;

        init.ObjLevel.SetActive(true);
        init.Level.text = lvl.ToString();
        init.BarLevel.fillAmount = (card.maxLevel <= 1) ? 1f : Mathf.Clamp01((lvl - 1f) / (card.maxLevel - 1f));

        init.Stats.SetActive(false);

        init.isLoked.SetActive(!unlocked);
        init.RequireUnlock.text = (!unlocked && card.unlockShardsRequired > 0) ? $"Need {card.unlockShardsRequired} shards" : "";

        init.BtnCard.interactable = unlocked;
        init.BtnCard.onClick.RemoveAllListeners();
        init.BtnCard.onClick.AddListener(() =>
        {
            if (detailsPanel != null)
                detailsPanel.Show(card, selectedSlotIndex);
        });

        // Â«Ì·«Ì  ≈–« Â–« «·ﬂ—  „ÊÃÊœ ÷„‰ «·›—Ìﬁ
        bool inTeam = false;
        for (int i = 0; i < 8; i++)
        {
            if (deck.GetSlot(i) == card) { inTeam = true; break; }
        }
        init.Stroke.SetActive(inTeam);
        init.TitleStroke.SetActive(inTeam);
        if (inTeam && init.StrokeTitle != null) init.StrokeTitle.text = "IN TEAM";
    }
}