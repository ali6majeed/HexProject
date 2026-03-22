using TMPro;
using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class HomeMenuSkinApplier : MonoBehaviour
{
    [System.Serializable]
    public class BottomButtonRefs
    {
        public Button button;
        public Image selection;
        public Image icon;
        public TMP_Text label;
    }

    [Header("Profile")]
    public HomeMenuSkinProfile profile;

    [Header("Roots")]
    public Canvas canvas;
    public Transform topMenuRoot;
    public Transform panelsRoot;
    public Transform panelHomeRoot;
    public Transform panelCustomsRoot;
    public Transform bottomMenuRoot;

    [Header("Layout Targets")]
    public RectTransform topSettingsRoot;
    public RectTransform topMailRoot;
    public RectTransform gemsRoot;
    public RectTransform coinsRoot;
    public RectTransform freeCoinsButtonRoot;
    public RectTransform giftsButtonRoot;
    public RectTransform mode1Root;
    public RectTransform mode2Root;
    public RectTransform mode3Root;

    [Header("Top Bar Refs")]
    public Image topBarBackground;
    public Image topSettingsImage;
    public Image topMailImage;
    public Image gemsIcon;
    public Image addGemsButtonIcon;
    public Image coinsIcon;
    public Image addCoinsButtonIcon;

    [Header("Home Panel Refs")]
    public Image homeBackground;
    public Image logo;
    public Image portraitAvatar;
    public Image optionConfigIcon;
    public Image optionNotificationIcon;
    public Image freeCoinsButtonBackground;
    public Image freeCoinsIcon;
    public Image giftsButtonBackground;
    public Image giftsIcon;
    public Image giftsNotificationIcon;

    [Header("Mode Buttons Refs")]
    public Image mode1Background;
    public Image mode1Icon;
    public TMP_Text mode1Label;
    public Image mode2Background;
    public Image mode2Icon;
    public TMP_Text mode2Label;
    public Image mode3Background;
    public Image mode3Icon;
    public TMP_Text mode3LabelMain;
    public TMP_Text mode3LabelSub;

    [Header("Bottom Menu Refs")]
    public Image bottomBarBackground;
    public BottomButtonRefs marketButton = new BottomButtonRefs();
    public BottomButtonRefs myTeamButtonBottom = new BottomButtonRefs();
    public BottomButtonRefs homeButtonBottom = new BottomButtonRefs();
    public BottomButtonRefs friendsButtonBottom = new BottomButtonRefs();
    public BottomButtonRefs rankingButtonBottom = new BottomButtonRefs();

    [Header("Custom Panel Refs")]
    public Image panelCustomBackground;
    public TMP_Text customHeaderTitle;
    public HexMyTeamPanel8 myTeamPanelLogic;
    public Button myTeamTabButton;
    public Image myTeamTabImage;
    public TMP_Text myTeamTabText;
    public Button myHeroTabButton;
    public Image myHeroTabImage;
    public TMP_Text myHeroTabText;

    private bool _lastMyTeamInteractable;
    private bool _lastMyHeroInteractable;

    private void Reset()
    {
        AutoFindReferences();
    }

    private void OnEnable()
    {
        if (canvas == null)
            canvas = GetComponent<Canvas>();

        if (canvas == null || !IsUsableRootCanvas(canvas))
            canvas = FindBestRootCanvas();

        if (profile != null)
            ApplySkin();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode && profile != null)
            ApplySkin();
    }
#endif

    private void LateUpdate()
    {
        if (profile == null)
            return;

        if (myTeamTabButton == null || myHeroTabButton == null)
            return;

        if (_lastMyTeamInteractable != myTeamTabButton.interactable || _lastMyHeroInteractable != myHeroTabButton.interactable)
            RefreshTabState();
    }

    [ContextMenu("Auto Find References")]
    public void AutoFindReferences()
    {
        if (canvas == null)
            canvas = GetComponent<Canvas>();

        if (canvas == null || !IsUsableRootCanvas(canvas))
            canvas = FindBestRootCanvas();

        if (canvas == null)
            return;

        Transform root = canvas.transform;

        topMenuRoot = FindDeep(root, "TopMenu");
        panelsRoot = FindDeep(root, "Panels");
        panelHomeRoot = FindPath(root, "Panels/Panel_Home");
        panelCustomsRoot = FindPath(root, "Panels/Panel_Customs");
        bottomMenuRoot = FindDeep(root, "BottomMenu");

        topBarBackground = GetImage(root, "TopMenu/background_top");
        gemsIcon = GetImage(root, "TopMenu/Gems/IconMoney");
        addGemsButtonIcon = GetImage(root, "TopMenu/Gems/ButtonAddGems");
        coinsIcon = GetImage(root, "TopMenu/Coins/IconMoney");
        addCoinsButtonIcon = GetImage(root, "TopMenu/Coins/ButtonAddCoins");

        topSettingsRoot = FindRectByNames(topMenuRoot, "settings", "config", "option", "options", "gear");
        topMailRoot = FindRectByNames(topMenuRoot, "mail", "message", "messages", "email", "letter");
        EnsureTopOverlayTargets();
        topSettingsImage = GetDirectOrChildImage(topSettingsRoot);
        topMailImage = GetDirectOrChildImage(topMailRoot);
        gemsRoot = GetRect(root, "TopMenu/Gems");
        coinsRoot = GetRect(root, "TopMenu/Coins");

        homeBackground = GetImage(root, "Panels/Panel_Home/Background");
        logo = GetImage(root, "Panels/Panel_Home/Logo");
        portraitAvatar = GetImage(root, "Panels/Panel_Home/Portrait/avatar");
        optionConfigIcon = GetImage(root, "Panels/Panel_Home/IconsOption/Config");
        optionNotificationIcon = GetImage(root, "Panels/Panel_Home/IconsOption/Notification");
        freeCoinsButtonBackground = GetImage(root, "Panels/Panel_Home/FreeCoinsButton");
        freeCoinsIcon = GetImage(root, "Panels/Panel_Home/FreeCoinsButton/IconMoney");
        giftsButtonBackground = GetImage(root, "Panels/Panel_Home/GiftsButton");
        giftsIcon = GetImage(root, "Panels/Panel_Home/GiftsButton/Image");
        giftsNotificationIcon = GetImage(root, "Panels/Panel_Home/GiftsButton/Notif");

        freeCoinsButtonRoot = GetRect(root, "Panels/Panel_Home/FreeCoinsButton");
        giftsButtonRoot = GetRect(root, "Panels/Panel_Home/GiftsButton");
        mode1Root = GetRect(root, "Panels/Panel_Home/MainButton1");
        mode2Root = GetRect(root, "Panels/Panel_Home/MainButton2");
        mode3Root = GetRect(root, "Panels/Panel_Home/MainButton3");

        mode1Background = GetImage(root, "Panels/Panel_Home/MainButton1/Image (1)");
        mode1Icon = GetImage(root, "Panels/Panel_Home/MainButton1/Image");
        mode1Label = GetTmp(root, "Panels/Panel_Home/MainButton1/Text (TMP)");
        mode2Background = GetImage(root, "Panels/Panel_Home/MainButton2/Image (1)");
        mode2Icon = GetImage(root, "Panels/Panel_Home/MainButton2/Image");
        mode2Label = GetTmp(root, "Panels/Panel_Home/MainButton2/Text (TMP)");
        mode3Background = GetImage(root, "Panels/Panel_Home/MainButton3/Image (1)");
        mode3Icon = GetImage(root, "Panels/Panel_Home/MainButton3/Image");
        mode3LabelMain = GetTmp(root, "Panels/Panel_Home/MainButton3/Text");
        mode3LabelSub = GetTmp(root, "Panels/Panel_Home/MainButton3/Text (1)");

        bottomBarBackground = GetImage(root, "BottomMenu/background_bottom");
        CaptureBottomButton(root, "BottomMenu/Buttons/Btn_Market", marketButton);
        CaptureBottomButton(root, "BottomMenu/Buttons/Btn_Custom", myTeamButtonBottom);
        CaptureBottomButton(root, "BottomMenu/Buttons/Btn_Home", homeButtonBottom);
        CaptureBottomButton(root, "BottomMenu/Buttons/Btn_Friends", friendsButtonBottom);
        CaptureBottomButton(root, "BottomMenu/Buttons/Btn_Ranking", rankingButtonBottom);

        panelCustomBackground = GetImage(root, "Panels/Panel_Customs/background");
        customHeaderTitle = GetTmp(root, "Panels/Panel_Customs/Title");
        myTeamTabButton = GetButton(root, "Panels/Panel_Customs/Btn_Tab_MyTeam");
        myTeamTabImage = GetImage(root, "Panels/Panel_Customs/Btn_Tab_MyTeam");
        myTeamTabText = GetTmp(root, "Panels/Panel_Customs/Btn_Tab_MyTeam/Text (TMP)");
        myHeroTabButton = GetButton(root, "Panels/Panel_Customs/Btn_Tab_MyHero");
        myHeroTabImage = GetImage(root, "Panels/Panel_Customs/Btn_Tab_MyHero");
        myHeroTabText = GetTmp(root, "Panels/Panel_Customs/Btn_Tab_MyHero/Text (TMP)");
        myTeamPanelLogic = FindObjectOfType<HexMyTeamPanel8>(true);
    }

    [ContextMenu("Apply Skin")]
    public void ApplySkin()
    {
        if (profile == null)
            return;

        if (canvas == null)
            AutoFindReferences();

        ApplyTopBar();
        ApplyHomePanel();
        ApplyModeButtons();
        ApplyBottomMenu();
        ApplyCustomPanel();
        ApplyTabsLayout();
        ApplyAllLayoutsFromProfile();
        RefreshTabState();
    }

    private void ApplyTopBar()
    {
        if (!profile.applyTopBar)
            return;

        ApplySprite(topBarBackground, profile.topBarBackground);
        ApplySprite(topSettingsImage, profile.topSettingsIcon);
        ApplySprite(topMailImage, profile.topMailIcon);
        ApplySprite(gemsIcon, profile.gemsIcon);
        ApplySprite(addGemsButtonIcon, profile.addGemsButtonIcon);
        ApplySprite(coinsIcon, profile.coinsIcon);
        ApplySprite(addCoinsButtonIcon, profile.addCoinsButtonIcon);
    }

    private void ApplyHomePanel()
    {
        if (!profile.applyHomePanel)
            return;

        ApplySprite(homeBackground, profile.homeBackground);
        ApplySprite(logo, profile.logo);
        ApplySprite(portraitAvatar, profile.portraitAvatar);
        ApplySprite(optionConfigIcon, profile.optionConfigIcon);
        ApplySprite(optionNotificationIcon, profile.optionNotificationIcon);
        ApplySprite(freeCoinsButtonBackground, profile.freeCoinsButtonBackground);
        ApplySprite(freeCoinsIcon, profile.freeCoinsIcon);
        ApplySprite(giftsButtonBackground, profile.giftsButtonBackground);
        ApplySprite(giftsIcon, profile.giftsIcon);
        ApplySprite(giftsNotificationIcon, profile.giftsNotificationIcon);
    }

    private void ApplyModeButtons()
    {
        if (!profile.applyModeButtons)
            return;

        ApplySprite(mode1Background, profile.mode1Background);
        ApplySprite(mode1Icon, profile.mode1Icon);
        ApplySprite(mode2Background, profile.mode2Background);
        ApplySprite(mode2Icon, profile.mode2Icon);
        ApplySprite(mode3Background, profile.mode3Background);
        ApplySprite(mode3Icon, profile.mode3Icon);
    }

    private void ApplyBottomMenu()
    {
        if (!profile.applyBottomMenu)
            return;

        ApplySprite(bottomBarBackground, profile.bottomBarBackground);
        ApplyBottomButton(marketButton, profile.marketIcon);
        ApplyBottomButton(myTeamButtonBottom, profile.myTeamIcon);
        ApplyBottomButton(homeButtonBottom, profile.homeIcon);
        ApplyBottomButton(friendsButtonBottom, profile.friendsIcon);
        ApplyBottomButton(rankingButtonBottom, profile.rankingIcon);

        if (profile.bottomSelectionBackground != null)
        {
            ApplySprite(marketButton.selection, profile.bottomSelectionBackground);
            ApplySprite(myTeamButtonBottom.selection, profile.bottomSelectionBackground);
            ApplySprite(homeButtonBottom.selection, profile.bottomSelectionBackground);
            ApplySprite(friendsButtonBottom.selection, profile.bottomSelectionBackground);
            ApplySprite(rankingButtonBottom.selection, profile.bottomSelectionBackground);
        }

        if (profile.applyBottomLabelColors)
        {
            ApplyTextColor(marketButton.label, profile.bottomLabelColor);
            ApplyTextColor(myTeamButtonBottom.label, profile.bottomLabelColor);
            ApplyTextColor(homeButtonBottom.label, profile.bottomLabelColor);
            ApplyTextColor(friendsButtonBottom.label, profile.bottomLabelColor);
            ApplyTextColor(rankingButtonBottom.label, profile.bottomLabelColor);
        }
    }

    private void ApplyCustomPanel()
    {
        if (!profile.applyCustomPanel)
            return;

        ApplySprite(panelCustomBackground, profile.panelCustomBackground);
        if (customHeaderTitle != null && !string.IsNullOrEmpty(profile.customHeaderTitle))
            customHeaderTitle.text = profile.customHeaderTitle;
    }

    private void ApplyTabsLayout()
    {
        if (!profile.applyTabs)
            return;

        SetRectSize(myTeamTabButton, profile.myTeamTabSize);
        SetRectSize(myHeroTabButton, profile.myHeroTabSize);
        SetRectPosition(myTeamTabButton, profile.myTeamTabAnchoredPosition);
        SetRectPosition(myHeroTabButton, profile.myHeroTabAnchoredPosition);
        SetTextVisuals(myTeamTabText, profile.tabFontSize, profile.myTeamTextOffset);
        SetTextVisuals(myHeroTabText, profile.tabFontSize, profile.myHeroTextOffset);

        if (myTeamPanelLogic != null)
        {
            myTeamPanelLogic.activeTabTextColor = profile.activeTabTextColor;
            myTeamPanelLogic.inactiveTabTextColor = profile.inactiveTabTextColor;
        }
    }

    public void RefreshTabState()
    {
        if (profile == null)
            return;

        bool isMyTeamActive = ResolveIsMyTeamActive();
        bool isMyHeroActive = !isMyTeamActive;

        if (profile.applyTabs)
        {
            if (isMyTeamActive)
            {
                ApplySprite(myTeamTabImage, profile.myTeamTabActive);
                ApplySprite(myHeroTabImage, profile.myHeroTabInactive);
            }
            else
            {
                ApplySprite(myTeamTabImage, profile.myTeamTabInactive);
                ApplySprite(myHeroTabImage, profile.myHeroTabActive);
            }
        }

        ApplyTextColor(myTeamTabText, isMyTeamActive ? profile.activeTabTextColor : profile.inactiveTabTextColor);
        ApplyTextColor(myHeroTabText, isMyHeroActive ? profile.activeTabTextColor : profile.inactiveTabTextColor);

        if (profile.syncHeaderTitleWithTabs && customHeaderTitle != null)
            customHeaderTitle.text = isMyTeamActive ? profile.myTeamHeaderTitle : profile.myHeroHeaderTitle;

        _lastMyTeamInteractable = myTeamTabButton != null && myTeamTabButton.interactable;
        _lastMyHeroInteractable = myHeroTabButton != null && myHeroTabButton.interactable;
    }

    public RectTransform GetLayoutTarget(HomeMenuLayoutSlot slot)
    {
        switch (slot)
        {
            case HomeMenuLayoutSlot.TopSettings: return topSettingsRoot;
            case HomeMenuLayoutSlot.TopMail: return topMailRoot;
            case HomeMenuLayoutSlot.TopGems: return gemsRoot;
            case HomeMenuLayoutSlot.TopCoins: return coinsRoot;
            case HomeMenuLayoutSlot.FreeCoins: return freeCoinsButtonRoot;
            case HomeMenuLayoutSlot.Gifts: return giftsButtonRoot;
            case HomeMenuLayoutSlot.Mode1: return mode1Root;
            case HomeMenuLayoutSlot.Mode2: return mode2Root;
            case HomeMenuLayoutSlot.Mode3: return mode3Root;
            case HomeMenuLayoutSlot.BottomMarket: return marketButton != null && marketButton.button != null ? marketButton.button.transform as RectTransform : null;
            case HomeMenuLayoutSlot.BottomMyTeam: return myTeamButtonBottom != null && myTeamButtonBottom.button != null ? myTeamButtonBottom.button.transform as RectTransform : null;
            case HomeMenuLayoutSlot.BottomHome: return homeButtonBottom != null && homeButtonBottom.button != null ? homeButtonBottom.button.transform as RectTransform : null;
            case HomeMenuLayoutSlot.BottomFriends: return friendsButtonBottom != null && friendsButtonBottom.button != null ? friendsButtonBottom.button.transform as RectTransform : null;
            case HomeMenuLayoutSlot.BottomRanking: return rankingButtonBottom != null && rankingButtonBottom.button != null ? rankingButtonBottom.button.transform as RectTransform : null;
            case HomeMenuLayoutSlot.TabMyTeam: return myTeamTabButton != null ? myTeamTabButton.transform as RectTransform : null;
            case HomeMenuLayoutSlot.TabMyHero: return myHeroTabButton != null ? myHeroTabButton.transform as RectTransform : null;
            default: return null;
        }
    }

    public HomeMenuLayoutData GetLayoutData(HomeMenuLayoutSlot slot)
    {
        if (profile == null)
            return null;

        switch (slot)
        {
            case HomeMenuLayoutSlot.TopSettings: return profile.topSettingsLayout;
            case HomeMenuLayoutSlot.TopMail: return profile.topMailLayout;
            case HomeMenuLayoutSlot.TopGems: return profile.topGemsLayout;
            case HomeMenuLayoutSlot.TopCoins: return profile.topCoinsLayout;
            case HomeMenuLayoutSlot.FreeCoins: return profile.freeCoinsLayout;
            case HomeMenuLayoutSlot.Gifts: return profile.giftsLayout;
            case HomeMenuLayoutSlot.Mode1: return profile.mode1Layout;
            case HomeMenuLayoutSlot.Mode2: return profile.mode2Layout;
            case HomeMenuLayoutSlot.Mode3: return profile.mode3Layout;
            case HomeMenuLayoutSlot.BottomMarket: return profile.bottomMarketLayout;
            case HomeMenuLayoutSlot.BottomMyTeam: return profile.bottomMyTeamLayout;
            case HomeMenuLayoutSlot.BottomHome: return profile.bottomHomeLayout;
            case HomeMenuLayoutSlot.BottomFriends: return profile.bottomFriendsLayout;
            case HomeMenuLayoutSlot.BottomRanking: return profile.bottomRankingLayout;
            case HomeMenuLayoutSlot.TabMyTeam: return profile.tabMyTeamLayout;
            case HomeMenuLayoutSlot.TabMyHero: return profile.tabMyHeroLayout;
            default: return null;
        }
    }

    public void CaptureLayoutSlotToProfile(HomeMenuLayoutSlot slot)
    {
        RectTransform target = GetLayoutTarget(slot);
        HomeMenuLayoutData data = GetLayoutData(slot);
        if (target == null || data == null)
            return;

        CaptureLayout(target, data);
    }

    public void CaptureAllLayoutsToProfile()
    {
        if (profile == null)
            return;

        foreach (HomeMenuLayoutSlot slot in System.Enum.GetValues(typeof(HomeMenuLayoutSlot)))
            CaptureLayoutSlotToProfile(slot);
    }

    public void EnsureAllLayoutsCapturedToProfile()
    {
        if (profile == null)
            return;

        foreach (HomeMenuLayoutSlot slot in System.Enum.GetValues(typeof(HomeMenuLayoutSlot)))
            EnsureLayoutSlotCaptured(slot);
    }

    public void ApplyLayoutSlotFromProfile(HomeMenuLayoutSlot slot)
    {
        if (profile == null || !profile.applyLayout)
            return;

        RectTransform target = GetLayoutTarget(slot);
        HomeMenuLayoutData data = GetLayoutData(slot);
        if (target == null || data == null || !data.useCustomLayout)
            return;

        if (!data.hasCapturedSceneValues)
            CaptureLayout(target, data);

        ApplyLayout(target, data);
    }

    public void ApplyAllLayoutsFromProfile()
    {
        if (profile == null || !profile.applyLayout)
            return;

        foreach (HomeMenuLayoutSlot slot in System.Enum.GetValues(typeof(HomeMenuLayoutSlot)))
            ApplyLayoutSlotFromProfile(slot);
    }

    public void ResetLayoutSlotInProfile(HomeMenuLayoutSlot slot)
    {
        HomeMenuLayoutData data = GetLayoutData(slot);
        if (data == null)
            return;

        data.useCustomLayout = false;
        data.hasCapturedSceneValues = false;
        data.anchoredPosition = Vector2.zero;
        data.sizeDelta = Vector2.zero;
        data.localScale = Vector3.one;
        data.rotationZ = 0f;
        data.anchorMin = new Vector2(0.5f, 0.5f);
        data.anchorMax = new Vector2(0.5f, 0.5f);
        data.pivot = new Vector2(0.5f, 0.5f);
    }

    public void EnsureLayoutSlotCaptured(HomeMenuLayoutSlot slot)
    {
        RectTransform target = GetLayoutTarget(slot);
        HomeMenuLayoutData data = GetLayoutData(slot);
        if (target == null || data == null || data.hasCapturedSceneValues)
            return;

        CaptureLayout(target, data);
    }

    private bool ResolveIsMyTeamActive()
    {
        if (myTeamTabButton != null && myHeroTabButton != null)
        {
            if (!myTeamTabButton.interactable && myHeroTabButton.interactable)
                return true;
            if (myTeamTabButton.interactable && !myHeroTabButton.interactable)
                return false;
        }

        return true;
    }

    private static void ApplyBottomButton(BottomButtonRefs refs, Sprite icon)
    {
        if (refs == null)
            return;

        ApplySprite(refs.icon, icon);
    }

    private static void ApplySprite(Image image, Sprite sprite)
    {
        if (image == null || sprite == null)
            return;

        image.sprite = sprite;
        image.preserveAspect = true;
    }

    private static void ApplyTextColor(TMP_Text text, Color color)
    {
        if (text != null)
            text.color = color;
    }

    private static void SetRectSize(Behaviour behaviour, Vector2 size)
    {
        if (behaviour == null)
            return;

        RectTransform rt = behaviour.transform as RectTransform;
        if (rt != null)
            rt.sizeDelta = size;
    }

    private static void SetRectPosition(Behaviour behaviour, Vector2 position)
    {
        if (behaviour == null)
            return;

        RectTransform rt = behaviour.transform as RectTransform;
        if (rt != null)
            rt.anchoredPosition = position;
    }

    private static void SetTextVisuals(TMP_Text text, int fontSize, Vector2 anchoredOffset)
    {
        if (text == null)
            return;

        text.fontSize = fontSize;
        RectTransform rt = text.transform as RectTransform;
        if (rt != null)
            rt.anchoredPosition = anchoredOffset;
    }

    private static void CaptureBottomButton(Transform root, string path, BottomButtonRefs refs)
    {
        if (refs == null)
            return;

        refs.button = GetButton(root, path);
        refs.selection = GetImage(root, path + "/Opacity");
        refs.icon = GetImage(root, path + "/Icons");
        refs.label = GetTmp(root, path + "/Title");
    }

    private static void CaptureLayout(RectTransform target, HomeMenuLayoutData data)
    {
        if (target == null || data == null)
            return;

        data.useCustomLayout = true;
        data.hasCapturedSceneValues = true;
        data.anchoredPosition = target.anchoredPosition;
        data.sizeDelta = target.sizeDelta;
        data.localScale = target.localScale;
        data.rotationZ = target.localEulerAngles.z;
        data.anchorMin = target.anchorMin;
        data.anchorMax = target.anchorMax;
        data.pivot = target.pivot;
    }

    private static void ApplyLayout(RectTransform target, HomeMenuLayoutData data)
    {
        if (target == null || data == null)
            return;

        target.anchorMin = data.anchorMin;
        target.anchorMax = data.anchorMax;
        target.pivot = data.pivot;
        target.anchoredPosition = data.anchoredPosition;
        target.sizeDelta = data.sizeDelta;
        target.localScale = data.localScale;
        Vector3 angles = target.localEulerAngles;
        angles.z = data.rotationZ;
        target.localEulerAngles = angles;
    }

    private void EnsureTopOverlayTargets()
    {
        if (topMenuRoot == null)
            return;

        if (topSettingsRoot == null)
            topSettingsRoot = EnsureOverlayRect(topMenuRoot, "HEX_Tool_TopSettings", new Vector2(30f, -28f), new Vector2(34f, 34f));

        if (topMailRoot == null)
            topMailRoot = EnsureOverlayRect(topMenuRoot, "HEX_Tool_TopMail", new Vector2(83f, -28f), new Vector2(42f, 28f));
    }

    private static RectTransform EnsureOverlayRect(Transform parent, string name, Vector2 anchoredPosition, Vector2 sizeDelta)
    {
        if (parent == null)
            return null;

        Transform existing = parent.Find(name);
        RectTransform rt = existing as RectTransform;
        if (rt == null)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.layer = parent.gameObject.layer;
            rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
        }

        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPosition;
        rt.sizeDelta = sizeDelta;
        rt.SetAsLastSibling();

        Image img = rt.GetComponent<Image>();
        if (img == null)
            img = rt.gameObject.AddComponent<Image>();
        img.preserveAspect = true;
        img.raycastTarget = false;
        img.color = Color.white;

        return rt;
    }

    private static Image GetDirectOrChildImage(RectTransform rt)
    {
        if (rt == null)
            return null;

        Image direct = rt.GetComponent<Image>();
        if (direct != null)
            return direct;

        return rt.GetComponentInChildren<Image>(true);
    }

    private static bool IsUsableRootCanvas(Canvas c)
    {
        if (c == null)
            return false;

        if (!c.isRootCanvas && c.transform.parent != null && c.transform.parent.GetComponentInParent<Canvas>() != null)
            return false;

        return true;
    }

    private static Canvas FindBestRootCanvas()
    {
        Canvas[] canvases = FindObjectsOfType<Canvas>(true);
        Canvas fallbackRoot = null;
        Canvas fallbackAny = null;

        for (int i = 0; i < canvases.Length; i++)
        {
            Canvas c = canvases[i];
            if (c == null)
                continue;

            if (fallbackAny == null)
                fallbackAny = c;

            bool isRoot = c.isRootCanvas || c.transform.parent == null || c.transform.parent.GetComponentInParent<Canvas>() == null;
            if (c.gameObject.name == "Canvas" && isRoot)
                return c;

            if (isRoot && fallbackRoot == null)
                fallbackRoot = c;
        }

        return fallbackRoot != null ? fallbackRoot : fallbackAny;
    }

    private static Transform FindDeep(Transform parent, string name)
    {
        if (parent == null)
            return null;

        if (parent.name == name)
            return parent;

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform result = FindDeep(parent.GetChild(i), name);
            if (result != null)
                return result;
        }

        return null;
    }

    private static Transform FindPath(Transform root, string path)
    {
        if (root == null || string.IsNullOrEmpty(path))
            return null;

        string[] parts = path.Split('/');
        Transform current = root;
        for (int i = 0; i < parts.Length; i++)
        {
            current = current.Find(parts[i]);
            if (current == null)
                return null;
        }

        return current;
    }

    private static RectTransform FindRectByNames(Transform root, params string[] names)
    {
        if (root == null || names == null || names.Length == 0)
            return null;

        for (int i = 0; i < root.childCount; i++)
        {
            RectTransform found = FindRectByNamesRecursive(root.GetChild(i), names);
            if (found != null)
                return found;
        }

        return null;
    }

    private static RectTransform FindRectByNamesRecursive(Transform current, string[] names)
    {
        if (current == null)
            return null;

        string lower = current.name.ToLowerInvariant();
        for (int i = 0; i < names.Length; i++)
        {
            if (lower.Contains(names[i].ToLowerInvariant()))
                return current as RectTransform;
        }

        for (int i = 0; i < current.childCount; i++)
        {
            RectTransform found = FindRectByNamesRecursive(current.GetChild(i), names);
            if (found != null)
                return found;
        }

        return null;
    }

    private static RectTransform GetRect(Transform root, string path)
    {
        Transform t = FindPath(root, path);
        return t as RectTransform;
    }

    private static Image GetImage(Transform root, string path)
    {
        Transform t = FindPath(root, path);
        return t != null ? t.GetComponent<Image>() : null;
    }

    private static Button GetButton(Transform root, string path)
    {
        Transform t = FindPath(root, path);
        return t != null ? t.GetComponent<Button>() : null;
    }

    private static TMP_Text GetTmp(Transform root, string path)
    {
        Transform t = FindPath(root, path);
        if (t == null)
            return null;

        TMP_Text tmp = t.GetComponent<TMP_Text>();
        if (tmp != null)
            return tmp;

        return t.GetComponentInChildren<TMP_Text>(true);
    }
}
