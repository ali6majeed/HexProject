using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HexMyTeamPanel8 : MonoBehaviour
{
    private enum ViewMode
    {
        MyTeam = 0,
        MyHero = 1
    }

    [Header("Data")]
    public CardDatabase database;
    public HeroDatabase heroDatabase;
    public DeckLoadout deck;

    [Header("UI")]
    public ScrollRect scrollRect;
    public GameObject contentCategoryPrefab; // ContentCategory.prefab
    public GameObject cardPrefab;            // Card.prefab

    [Header("Top Tabs (Optional)")]
    public Button tabMyTeamButton;
    public TMP_Text tabMyTeamText;
    public Button tabMyHeroButton;
    public TMP_Text tabMyHeroText;

    [Header("Tab Colors")]
    public Color activeTabTextColor = Color.white;
    public Color inactiveTabTextColor = new Color(0.75f, 0.75f, 0.75f, 1f);

    [Header("Details Panel (Units Only)")]
    public HexUnitDetailsPanel detailsPanel;

    [Header("Behavior")]
    public bool rebuildOnEnable = true;
    public bool clearContentChildren = true;
    public bool startOnHeroTab = false;

    [Header("Debug")]
    [SerializeField] private string currentView = "MyTeam";

    private ViewMode currentMode = ViewMode.MyTeam;
    private int selectedSlotIndex = -1;

    private Transform ContentRoot => scrollRect != null ? scrollRect.content : null;
    private readonly List<GameObject> spawned = new List<GameObject>();

    private void Awake()
    {
        WireTopTabs();
        currentMode = startOnHeroTab ? ViewMode.MyHero : ViewMode.MyTeam;
        currentView = currentMode.ToString();
    }

    private void OnEnable()
    {
        HexUnitProgression.EnsureExists();
        AccountWallet.EnsureExists();

        WireTopTabs();
        currentMode = startOnHeroTab ? ViewMode.MyHero : ViewMode.MyTeam;
        currentView = currentMode.ToString();
        UpdateTopTabVisuals();

        if (rebuildOnEnable)
            Rebuild();
    }

    private void WireTopTabs()
    {
        if (tabMyTeamButton != null)
        {
            tabMyTeamButton.onClick.RemoveListener(OpenMyTeam);
            tabMyTeamButton.onClick.AddListener(OpenMyTeam);
        }

        if (tabMyHeroButton != null)
        {
            tabMyHeroButton.onClick.RemoveListener(OpenMyHero);
            tabMyHeroButton.onClick.AddListener(OpenMyHero);
        }
    }

    public void OpenMyTeam()
    {
        currentMode = ViewMode.MyTeam;
        currentView = currentMode.ToString();
        UpdateTopTabVisuals();
        Rebuild();
    }

    public void OpenMyHero()
    {
        currentMode = ViewMode.MyHero;
        currentView = currentMode.ToString();
        UpdateTopTabVisuals();
        Rebuild();
    }

    [ContextMenu("Open My Team + Rebuild")]
    public void OpenMyTeamContext()
    {
        OpenMyTeam();
    }

    [ContextMenu("Open My Hero + Rebuild")]
    public void OpenMyHeroContext()
    {
        OpenMyHero();
    }

    private void UpdateTopTabVisuals()
    {
        bool isTeam = currentMode == ViewMode.MyTeam;

        if (tabMyTeamButton != null)
            tabMyTeamButton.interactable = !isTeam;

        if (tabMyHeroButton != null)
            tabMyHeroButton.interactable = isTeam;

        if (tabMyTeamText != null)
            tabMyTeamText.color = isTeam ? activeTabTextColor : inactiveTabTextColor;

        if (tabMyHeroText != null)
            tabMyHeroText.color = isTeam ? inactiveTabTextColor : activeTabTextColor;
    }

    [ContextMenu("Rebuild")]
    public void Rebuild()
    {
        if (deck == null || scrollRect == null || contentCategoryPrefab == null || cardPrefab == null)
        {
            Debug.LogWarning("[HexMyTeamPanel8] Missing references.", this);
            return;
        }

        deck.EnsureSlots();

        if (database != null)
            deck.LoadSlotsFromPrefs(database);

        if (heroDatabase != null)
            deck.LoadSelectedHeroFromPrefs(heroDatabase);

        if (detailsPanel != null)
        {
            detailsPanel.deck = deck;
            detailsPanel.database = database;
            detailsPanel.myTeamPanel = this;
        }

        ClearUI();

        if (currentMode == ViewMode.MyHero)
        {
            BuildSelectedHeroSection();
            BuildHeroLibrarySection();
        }
        else
        {
            BuildTeamSlotsSection();
            BuildTierSection(UnitTier.Common, "COMMON");
            BuildTierSection(UnitTier.Rare, "RARE");
            BuildTierSection(UnitTier.Epic, "EPIC");
        }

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

    // =========================
    // MY TEAM
    // =========================
    private void BuildTeamSlotsSection()
    {
        var section = Instantiate(contentCategoryPrefab, ContentRoot);
        section.name = "Section_MY_TEAM";
        spawned.Add(section);

        SetSectionTitle(section, "MY TEAM");
        ConfigureGrid(section, 4, new Vector2(110f, 180f), new Vector2(-5f, -25f));

        for (int i = 0; i < 8; i++)
        {
            var c = deck.GetSlot(i);
            SpawnTeamSlotCard(section.transform, i, c);
        }
    }

    private void BuildTierSection(UnitTier tier, string title)
    {
        if (database == null) return;

        var section = Instantiate(contentCategoryPrefab, ContentRoot);
        section.name = $"Section_{title}";
        spawned.Add(section);

        SetSectionTitle(section, title);

        var cards = database.GetByTier(tier);
        for (int i = 0; i < cards.Count; i++)
            SpawnLibraryCard(section.transform, cards[i]);
    }

    private void SpawnTeamSlotCard(Transform parent, int slotIndex, UnitCard card)
    {
        var go = Instantiate(cardPrefab, parent);
        go.name = $"TeamSlot_{slotIndex}";
        spawned.Add(go);

        var init = go.GetComponent<InitCards>();
        if (init == null) return;

        init.enabled = false;
        init.BtnCard.onClick.RemoveAllListeners();
        init.BtnCard.onClick.AddListener(() =>
        {
            selectedSlotIndex = slotIndex;
            if (card != null && detailsPanel != null)
                detailsPanel.Show(card, slotIndex);

            Rebuild();
        });

        bool isSelectedSlot = (selectedSlotIndex == slotIndex);
        SetupCardBase(init);

        init.Stroke.SetActive(isSelectedSlot);
        init.TitleStroke.SetActive(isSelectedSlot);
        if (isSelectedSlot && init.StrokeTitle != null) init.StrokeTitle.text = "SELECT";

        if (card == null)
        {
            init.Title.text = "EMPTY";
            init.ObjLevel.SetActive(false);
            init.Counting.text = "Tap a unit below";
            init.RequireUnlock.text = "";
            init.ImgObj.sprite = null;
            init.BtnCard.interactable = false;
            return;
        }

        HexUnitProgression.EnsureExists();
        int lvl = HexUnitProgression.I.GetLevel(card.cardId, 1);

        init.Title.text = card.displayName;
        init.ObjLevel.SetActive(true);
        init.Level.text = lvl.ToString();

        int atk = card.GetAttackAtLevel(lvl);
        int def = card.GetDefenseAtLevel(lvl);
        init.Counting.text = $"ATK {atk} / DEF {def}";

        init.BarLevel.fillAmount = (card.maxLevel <= 1) ? 1f : Mathf.Clamp01((lvl - 1f) / (card.maxLevel - 1f));
        init.ImgObj.sprite = card.icon;
        init.BtnCard.interactable = true;
    }

    private void SpawnLibraryCard(Transform parent, UnitCard card)
    {
        var go = Instantiate(cardPrefab, parent);
        go.name = card != null ? $"Card_{card.displayName}" : "Card_Null";
        spawned.Add(go);

        var init = go.GetComponent<InitCards>();
        if (init == null) return;

        init.enabled = false;
        SetupCardBase(init);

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

        init.isLoked.SetActive(!unlocked);
        init.RequireUnlock.text = (!unlocked && card.unlockShardsRequired > 0) ? $"Need {card.unlockShardsRequired} shards" : "";

        init.BtnCard.interactable = unlocked;
        init.BtnCard.onClick.RemoveAllListeners();
        init.BtnCard.onClick.AddListener(() =>
        {
            if (detailsPanel != null)
                detailsPanel.Show(card, selectedSlotIndex);
        });

        bool inTeam = false;
        for (int i = 0; i < 8; i++)
        {
            if (deck.GetSlot(i) == card) { inTeam = true; break; }
        }

        init.Stroke.SetActive(inTeam);
        init.TitleStroke.SetActive(inTeam);
        if (inTeam && init.StrokeTitle != null) init.StrokeTitle.text = "IN TEAM";
    }

    // =========================
    // MY HERO
    // =========================
    private void BuildSelectedHeroSection()
    {
        var section = Instantiate(contentCategoryPrefab, ContentRoot);
        section.name = "Section_MY_HERO";
        spawned.Add(section);

        SetSectionTitle(section, "MY HERO");
        ConfigureGrid(section, 1, new Vector2(140f, 180f), new Vector2(0f, -10f));

        SpawnSelectedHeroCard(section.transform, deck.GetSelectedHero());
    }

    private void BuildHeroLibrarySection()
    {
        var section = Instantiate(contentCategoryPrefab, ContentRoot);
        section.name = "Section_HEROES";
        spawned.Add(section);

        SetSectionTitle(section, "HEROES");
        ConfigureGrid(section, 3, new Vector2(110f, 180f), new Vector2(-5f, -25f));

        if (heroDatabase == null || heroDatabase.allHeroes == null) return;

        for (int i = 0; i < heroDatabase.allHeroes.Count; i++)
            SpawnHeroLibraryCard(section.transform, heroDatabase.allHeroes[i]);
    }

    private void SpawnSelectedHeroCard(Transform parent, HeroCard hero)
    {
        var go = Instantiate(cardPrefab, parent);
        go.name = hero != null ? $"SelectedHero_{hero.displayName}" : "SelectedHero_Empty";
        spawned.Add(go);

        var init = go.GetComponent<InitCards>();
        if (init == null) return;

        init.enabled = false;
        SetupCardBase(init);

        init.BtnCard.onClick.RemoveAllListeners();
        init.BtnCard.interactable = hero != null;
        init.BtnCard.onClick.AddListener(() =>
        {
            if (hero == null) return;

            deck.SetSelectedHero(null);
            Rebuild();
        });

        if (hero == null)
        {
            init.Title.text = "EMPTY HERO";
            init.ObjLevel.SetActive(false);
            init.Counting.text = "Pick a hero below";
            init.RequireUnlock.text = "";
            init.ImgObj.sprite = null;
            init.Stroke.SetActive(false);
            init.TitleStroke.SetActive(false);
            return;
        }

        init.Title.text = hero.displayName;
        init.ObjLevel.SetActive(true);
        init.Level.text = "H";
        init.BarLevel.fillAmount = 1f;
        init.Counting.text = $"CD {hero.abilityCooldown:0.#}s";
        init.RequireUnlock.text = "";
        init.ImgObj.sprite = hero.portrait;

        init.Stroke.SetActive(true);
        init.TitleStroke.SetActive(true);
        if (init.StrokeTitle != null) init.StrokeTitle.text = "EQUIPPED";
    }

    private void SpawnHeroLibraryCard(Transform parent, HeroCard hero)
    {
        var go = Instantiate(cardPrefab, parent);
        go.name = hero != null ? $"Hero_{hero.displayName}" : "Hero_Null";
        spawned.Add(go);

        var init = go.GetComponent<InitCards>();
        if (init == null) return;

        init.enabled = false;
        SetupCardBase(init);

        if (hero == null)
        {
            init.Title.text = "NULL HERO";
            init.BtnCard.interactable = false;
            return;
        }

        init.Title.text = hero.displayName;
        init.ImgObj.sprite = hero.portrait;
        init.ObjLevel.SetActive(true);
        init.Level.text = "H";
        init.BarLevel.fillAmount = 1f;
        init.Counting.text = $"CD {hero.abilityCooldown:0.#}s";
        init.RequireUnlock.text = "";
        init.BtnCard.interactable = true;

        init.BtnCard.onClick.RemoveAllListeners();
        init.BtnCard.onClick.AddListener(() =>
        {
            deck.SetSelectedHero(hero);
            Rebuild();
        });

        bool isSelected = deck.GetSelectedHero() == hero;
        init.Stroke.SetActive(isSelected);
        init.TitleStroke.SetActive(isSelected);
        if (isSelected && init.StrokeTitle != null) init.StrokeTitle.text = "SELECTED";
    }

    // =========================
    // Helpers
    // =========================
    private void SetupCardBase(InitCards init)
    {
        if (init == null) return;

        init.isPrenium.SetActive(false);
        init.isLoked.SetActive(false);
        init.Stats.SetActive(false);

        if (init.RequireUnlock != null)
            init.RequireUnlock.text = "";

        if (init.Stroke != null)
            init.Stroke.SetActive(false);

        if (init.TitleStroke != null)
            init.TitleStroke.SetActive(false);

        if (init.BarLevel != null)
            init.BarLevel.fillAmount = 1f;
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

        if (tmps.Length > 0 && tmps[0] != null)
            tmps[0].text = title;
    }

    private void ConfigureGrid(GameObject section, int columns, Vector2 cellSize, Vector2 spacing)
    {
        var grid = section.GetComponent<GridLayoutGroup>();
        if (grid == null) return;

        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = Mathf.Max(1, columns);
        grid.cellSize = cellSize;
        grid.spacing = spacing;
    }
}
