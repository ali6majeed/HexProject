using UnityEngine;

public enum HomeMenuLayoutSlot
{
    TopSettings,
    TopMail,
    TopGems,
    TopCoins,
    FreeCoins,
    Gifts,
    Mode1,
    Mode2,
    Mode3,
    BottomMarket,
    BottomMyTeam,
    BottomHome,
    BottomFriends,
    BottomRanking,
    TabMyTeam,
    TabMyHero
}

[System.Serializable]
public class HomeMenuLayoutData
{
    public bool useCustomLayout = false;
    public bool hasCapturedSceneValues = false;
    public Vector2 anchoredPosition;
    public Vector2 sizeDelta;
    public Vector3 localScale = Vector3.one;
    public float rotationZ = 0f;
    public Vector2 anchorMin = new Vector2(0.5f, 0.5f);
    public Vector2 anchorMax = new Vector2(0.5f, 0.5f);
    public Vector2 pivot = new Vector2(0.5f, 0.5f);
}

[CreateAssetMenu(fileName = "HomeMenuSkinProfile", menuName = "HEX/Home Menu Skin Profile")]
public class HomeMenuSkinProfile : ScriptableObject
{
    [Header("Top Bar")]
    public bool applyTopBar = true;
    public Sprite topBarBackground;
    public Sprite topSettingsIcon;
    public Sprite topMailIcon;
    public Sprite gemsIcon;
    public Sprite addGemsButtonIcon;
    public Sprite coinsIcon;
    public Sprite addCoinsButtonIcon;

    [Header("Home Panel")]
    public bool applyHomePanel = true;
    public Sprite homeBackground;
    public Sprite logo;
    public Sprite portraitAvatar;
    public Sprite optionConfigIcon;
    public Sprite optionNotificationIcon;
    public Sprite freeCoinsButtonBackground;
    public Sprite freeCoinsIcon;
    public Sprite giftsButtonBackground;
    public Sprite giftsIcon;
    public Sprite giftsNotificationIcon;

    [Header("Mode Buttons")]
    public bool applyModeButtons = true;
    public Sprite mode1Background;
    public Sprite mode1Icon;
    public Sprite mode2Background;
    public Sprite mode2Icon;
    public Sprite mode3Background;
    public Sprite mode3Icon;

    [Header("Bottom Menu")]
    public bool applyBottomMenu = true;
    public Sprite bottomBarBackground;
    public Sprite bottomSelectionBackground;
    public Sprite marketIcon;
    public Sprite myTeamIcon;
    public Sprite homeIcon;
    public Sprite friendsIcon;
    public Sprite rankingIcon;

    [Header("Custom / My Team Panel")]
    public bool applyCustomPanel = true;
    public Sprite panelCustomBackground;
    public string customHeaderTitle = "MY TEAM";

    [Header("My Team / My Hero Tabs")]
    public bool applyTabs = true;
    public Sprite myTeamTabActive;
    public Sprite myTeamTabInactive;
    public Sprite myHeroTabActive;
    public Sprite myHeroTabInactive;
    public Vector2 myTeamTabSize = new Vector2(150f, 52f);
    public Vector2 myHeroTabSize = new Vector2(150f, 52f);
    public Vector2 myTeamTabAnchoredPosition = new Vector2(-84f, -74f);
    public Vector2 myHeroTabAnchoredPosition = new Vector2(84f, -74f);
    public Vector2 myTeamTextOffset = new Vector2(0f, 0f);
    public Vector2 myHeroTextOffset = new Vector2(0f, 0f);
    public int tabFontSize = 24;
    public Color activeTabTextColor = Color.white;
    public Color inactiveTabTextColor = new Color(0.78f, 0.88f, 1f, 1f);
    public string myTeamHeaderTitle = "MY TEAM";
    public string myHeroHeaderTitle = "MY HERO";
    public bool syncHeaderTitleWithTabs = true;

    [Header("Bottom Label Colors")]
    public bool applyBottomLabelColors = false;
    public Color bottomLabelColor = Color.white;

    [Header("Layout / Position Tool")]
    public bool applyLayout = true;
    public HomeMenuLayoutData topSettingsLayout = new HomeMenuLayoutData();
    public HomeMenuLayoutData topMailLayout = new HomeMenuLayoutData();
    public HomeMenuLayoutData topGemsLayout = new HomeMenuLayoutData();
    public HomeMenuLayoutData topCoinsLayout = new HomeMenuLayoutData();
    public HomeMenuLayoutData freeCoinsLayout = new HomeMenuLayoutData();
    public HomeMenuLayoutData giftsLayout = new HomeMenuLayoutData();
    public HomeMenuLayoutData mode1Layout = new HomeMenuLayoutData();
    public HomeMenuLayoutData mode2Layout = new HomeMenuLayoutData();
    public HomeMenuLayoutData mode3Layout = new HomeMenuLayoutData();
    public HomeMenuLayoutData bottomMarketLayout = new HomeMenuLayoutData();
    public HomeMenuLayoutData bottomMyTeamLayout = new HomeMenuLayoutData();
    public HomeMenuLayoutData bottomHomeLayout = new HomeMenuLayoutData();
    public HomeMenuLayoutData bottomFriendsLayout = new HomeMenuLayoutData();
    public HomeMenuLayoutData bottomRankingLayout = new HomeMenuLayoutData();
    public HomeMenuLayoutData tabMyTeamLayout = new HomeMenuLayoutData();
    public HomeMenuLayoutData tabMyHeroLayout = new HomeMenuLayoutData();
}
