using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HexMyTeamPanel : MonoBehaviour
{
    [Header("Data")]
    public CardDatabase database;
    public DeckLoadout deck;

    [Header("UI References")]
    public ScrollRect scrollRect;

    [Tooltip("UI Mobile Menu Game/Prefabs/Custom/ContentCategory")]
    public GameObject contentCategoryPrefab;

    [Tooltip("UI Mobile Menu Game/Prefabs/Custom/Card")]
    public GameObject cardPrefab;

    [Header("Behavior")]
    public bool rebuildOnEnable = true;
    public bool clearContentChildren = true;

    [Header("Tier Colors (Optional)")]
    public Color commonColor = new Color(0.25f, 0.85f, 0.35f, 1f);
    public Color rareColor = new Color(0.35f, 0.55f, 1.00f, 1f);
    public Color epicColor = new Color(0.75f, 0.35f, 1.00f, 1f);

    private readonly List<GameObject> spawned = new List<GameObject>();

    private Transform ContentRoot => (scrollRect != null) ? scrollRect.content : null;

    private void Reset()
    {
        if (scrollRect == null)
            scrollRect = GetComponentInChildren<ScrollRect>(true);
    }

    private void OnEnable()
    {
        if (rebuildOnEnable)
            Rebuild();
    }

    [ContextMenu("Rebuild Now")]
    public void Rebuild()
    {
        if (database == null || deck == null || scrollRect == null || contentCategoryPrefab == null || cardPrefab == null)
        {
            Debug.LogWarning("[HexMyTeamPanel] Missing references. Assign Database/Deck/ScrollRect/Prefabs first.", this);
            return;
        }

        // „Â„:  √ﬂœ «·‹Runtime Ì” Œœ„ ‰›” «·‹Deck
        if (BattleLoadoutRuntime.I != null)
            BattleLoadoutRuntime.I.deck = deck;

        ClearUI();

        // 1) MY TEAM (Selected)
        BuildSection_TitlePlusCards(
            "MY TEAM",
            new List<(UnitCard card, UnitTier tier)>
            {
                (deck.selectedCommon, UnitTier.Common),
                (deck.selectedRare, UnitTier.Rare),
                (deck.selectedEpic, UnitTier.Epic)
            },
            clickable: false
        );

        // 2) By Tier
        BuildTierSection(UnitTier.Common, "COMMON");
        BuildTierSection(UnitTier.Rare, "RARE");
        BuildTierSection(UnitTier.Epic, "EPIC");

        //  ÕœÌÀ Layout »⁄œ «·»‰«¡
        if (ContentRoot is RectTransform rt)
            LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
    }

    private void ClearUI()
    {
        var root = ContentRoot;
        if (root == null) return;

        // «„”Õ «··Ì ”ÊÌ‰«Â ‰Õ‰
        for (int i = 0; i < spawned.Count; i++)
        {
            if (spawned[i] == null) continue;
#if UNITY_EDITOR
            if (!Application.isPlaying) DestroyImmediate(spawned[i]);
            else Destroy(spawned[i]);
#else
            Destroy(spawned[i]);
#endif
        }
        spawned.Clear();

        // ŒÌ«—: Ì„”Õ ﬂ· ‘Ì¡ œ«Œ· «·‹Content (⁄‘«‰  ” »œ· ‘«‘… My Team »«·ﬂ«„·)
        if (clearContentChildren)
        {
            for (int i = root.childCount - 1; i >= 0; i--)
            {
                var child = root.GetChild(i).gameObject;
#if UNITY_EDITOR
                if (!Application.isPlaying) DestroyImmediate(child);
                else Destroy(child);
#else
                Destroy(child);
#endif
            }
        }
    }

    private void BuildTierSection(UnitTier tier, string sectionTitle)
    {
        var list = database.GetByTier(tier);
        var pairs = new List<(UnitCard card, UnitTier tier)>();
        for (int i = 0; i < list.Count; i++)
            pairs.Add((list[i], tier));

        BuildSection_TitlePlusCards(sectionTitle, pairs, clickable: true);
    }

    private void BuildSection_TitlePlusCards(string title, List<(UnitCard card, UnitTier tier)> cards, bool clickable)
    {
        var root = ContentRoot;
        if (root == null) return;

        var sectionGO = Instantiate(contentCategoryPrefab, root);
        sectionGO.name = $"Section_{title}";
        spawned.Add(sectionGO);

        SetSectionTitle(sectionGO, title);

        // ‰÷Ì› «·ﬂ—Ê  ﬂ√»‰«¡ ··‹Section ‰›”Â (Â–« ‰›” „‰ÿﬁ «·»ﬂÃ)
        for (int i = 0; i < cards.Count; i++)
        {
            var c = cards[i].card;
            var t = cards[i].tier;
            SpawnCard(sectionGO.transform, c, t, clickable);
        }
    }

    private void SetSectionTitle(GameObject sectionGO, string title)
    {
        // «·√›÷·: «·‰’ «”„Â CatName œ«Œ· ContentCategory
        var tmps = sectionGO.GetComponentsInChildren<TextMeshProUGUI>(true);
        TextMeshProUGUI target = null;

        for (int i = 0; i < tmps.Length; i++)
        {
            if (tmps[i] != null && tmps[i].gameObject.name == "CatName")
            {
                target = tmps[i];
                break;
            }
        }

        if (target == null && tmps.Length > 0) target = tmps[0];
        if (target != null) target.text = title;
    }

    private void SpawnCard(Transform parent, UnitCard unitCard, UnitTier tier, bool clickable)
    {
        var go = Instantiate(cardPrefab, parent);
        go.name = unitCard != null ? $"Card_{unitCard.displayName}" : "Card_Empty";
        spawned.Add(go);

        var init = go.GetComponent<InitCards>();
        if (init == null) return;

        // √Êﬁ› ”ﬂ—»  «·»ﬂÃ ⁄‘«‰ „« Ì—ﬂ» Listener Õﬁ GenerateObjects
        init.enabled = false;

        // Visuals
        bool isEquipped = IsEquipped(unitCard, tier);
        ApplyTierColor(init, tier);

        init.Stroke.SetActive(isEquipped);
        init.TitleStroke.SetActive(isEquipped);
        if (isEquipped && init.StrokeTitle != null) init.StrokeTitle.text = "EQUIPPED";

        if (unitCard == null)
        {
            if (init.Title != null) init.Title.text = "EMPTY";
            init.ObjLevel.SetActive(false);
            init.Stats.SetActive(false);
            init.isLoked.SetActive(false);
            init.isPrenium.SetActive(false);

            init.BtnCard.onClick.RemoveAllListeners();
            init.BtnCard.interactable = false;
            return;
        }

        // Title
        if (init.Title != null) init.Title.text = unitCard.displayName;

        // Level + shards (placeholder)
        int lvl = HexUnitProgressStore.GetLevel(unitCard.cardId, 1);
        int shards = HexUnitProgressStore.GetShards(unitCard.cardId);
        int need = HexUnitProgressStore.ShardsNeededForNextLevel(lvl);

        init.ObjLevel.SetActive(true);
        if (init.Level != null) init.Level.text = lvl.ToString();
        if (init.Counting != null)
        {
            if (need <= 0) init.Counting.text = "MAX";
            else init.Counting.text = $"{shards}/{need}";
        }

        if (init.BarLevel != null)
        {
            float fill = (need <= 0) ? 1f : Mathf.Clamp01(need == 0 ? 0f : (float)shards / need);
            init.BarLevel.fillAmount = fill;
        }

        // Õ«·Ì« ‰Œ›Ì Stats ⁄‘«‰ „« ‰·Œ»ÿ (·Ì‰ ‰—»ÿÂ« »” « ” ›⁄·Ì)
        init.Stats.SetActive(false);

        // Lock/Premium placeholders
        init.isLoked.SetActive(false);
        init.isPrenium.SetActive(false);

        // Click
        init.BtnCard.onClick.RemoveAllListeners();
        init.BtnCard.interactable = clickable;

        if (clickable)
        {
            init.BtnCard.onClick.AddListener(() =>
            {
                Select(unitCard, tier);
            });
        }
    }

    private void Select(UnitCard unitCard, UnitTier tier)
    {
        if (unitCard == null || deck == null) return;

        switch (tier)
        {
            case UnitTier.Common: deck.selectedCommon = unitCard; break;
            case UnitTier.Rare: deck.selectedRare = unitCard; break;
            case UnitTier.Epic: deck.selectedEpic = unitCard; break;
        }

        if (BattleLoadoutRuntime.I != null)
            BattleLoadoutRuntime.I.deck = deck;

        Rebuild();
    }

    private bool IsEquipped(UnitCard unitCard, UnitTier tier)
    {
        if (unitCard == null || deck == null) return false;

        return tier switch
        {
            UnitTier.Common => deck.selectedCommon == unitCard,
            UnitTier.Rare => deck.selectedRare == unitCard,
            UnitTier.Epic => deck.selectedEpic == unitCard,
            _ => false
        };
    }

    private void ApplyTierColor(InitCards init, UnitTier tier)
    {
        if (init.Card == null) return;

        init.Card.color = tier switch
        {
            UnitTier.Common => commonColor,
            UnitTier.Rare => rareColor,
            UnitTier.Epic => epicColor,
            _ => Color.white
        };
    }
}