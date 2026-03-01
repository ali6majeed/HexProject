using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[DisallowMultipleComponent]
[RequireComponent(typeof(UIDocument))]
public class HomeMenuControllerUITK : MonoBehaviour
{
    [Header("UXML Names")]
    public string goldValueLabelName = "GoldValue";

    [Tooltip("“— «·”ÌÊ›")]
    public string swordsButtonName = "BattleButton";

    [Tooltip("«·»«— «··Ì ›ÌÂ “— «·”ÌÊ› („ÊÃÊœ ⁄‰œﬂ »«”„ BattleBar)")]
    public string landingPanelName = "BattleBar";

    [Tooltip("’›Õ… «·„‰ÌÊ «·—∆Ì”Ì…")]
    public string mainPanelName = "MainPanel";

    [Tooltip("“— PvP œ«Œ· MainPanel")]
    public string pvpButtonName = "PvpButton";

    [Tooltip("“— —ÃÊ⁄ œ«Œ· MainPanel («Œ Ì«—Ì)")]
    public string backButtonName = "BackButton";

    [Header("Scene")]
    public string battleSceneName = "BattleScene";

    [Header("Battle Animation")]
    public float swordsAnimDelay = 0.22f;

    [Header("Gold Format")]
    public bool useThousandsSeparator = false;

    private UIDocument uiDoc;

    private Label goldLabel;
    private Button swordsButton;
    private Button pvpButton;
    private Button backButton;

    private VisualElement landingPanel;
    private VisualElement mainPanel;

    private bool swordsClicked;

    private void Awake()
    {
        AccountWallet.EnsureExists();
        uiDoc = GetComponent<UIDocument>();
    }

    private void OnEnable()
    {
        AccountWallet.EnsureExists();
        CacheUI();

        // Gold
        if (AccountWallet.I != null)
        {
            UpdateGold(AccountWallet.I.Gold);
            AccountWallet.I.OnGoldChanged += UpdateGold;
        }

        // Buttons
        if (swordsButton != null) swordsButton.clicked += OnSwordsClicked;
        if (pvpButton != null) pvpButton.clicked += OnPvpClicked;
        if (backButton != null) backButton.clicked += OnBackClicked;

        ShowLanding();
    }

    private void OnDisable()
    {
        if (AccountWallet.I != null)
            AccountWallet.I.OnGoldChanged -= UpdateGold;

        if (swordsButton != null) swordsButton.clicked -= OnSwordsClicked;
        if (pvpButton != null) pvpButton.clicked -= OnPvpClicked;
        if (backButton != null) backButton.clicked -= OnBackClicked;
    }

    private void CacheUI()
    {
        var root = uiDoc.rootVisualElement;

        goldLabel = root.Q<Label>(goldValueLabelName);

        swordsButton = root.Q<Button>(swordsButtonName);
        pvpButton = root.Q<Button>(pvpButtonName);
        backButton = root.Q<Button>(backButtonName);

        landingPanel = root.Q<VisualElement>(landingPanelName);
        mainPanel = root.Q<VisualElement>(mainPanelName);

        if (landingPanel == null)
            Debug.LogWarning($"HomeMenuControllerUITK: Can't find '{landingPanelName}' (Landing Panel).");

        if (mainPanel == null)
            Debug.LogWarning($"HomeMenuControllerUITK: Can't find '{mainPanelName}' (Main Panel).");
    }

    private void UpdateGold(int value)
    {
        if (goldLabel == null) return;
        goldLabel.text = useThousandsSeparator ? value.ToString("N0") : value.ToString();
    }

    private void ShowLanding()
    {
        swordsClicked = false;

        if (landingPanel != null) landingPanel.style.display = DisplayStyle.Flex;
        if (mainPanel != null) mainPanel.style.display = DisplayStyle.None;

        if (swordsButton != null)
        {
            swordsButton.RemoveFromClassList("open");
            swordsButton.SetEnabled(true);
        }
    }

    private void ShowMainMenu()
    {
        if (landingPanel != null) landingPanel.style.display = DisplayStyle.None;
        if (mainPanel != null) mainPanel.style.display = DisplayStyle.Flex;
    }

    private void OnSwordsClicked()
    {
        if (swordsButton == null) return;
        if (swordsClicked) return;

        swordsClicked = true;

        // ‘€· Õ—ﬂ… ì› Õ «·”ÌÊ›î
        swordsButton.AddToClassList("open");
        swordsButton.SetEnabled(false);

        // »⁄œ «·«‰Ì„Ì‘‰ «› Õ «·’›Õ… «·—∆Ì”Ì…
        swordsButton.schedule.Execute(() =>
        {
            ShowMainMenu();
        }).ExecuteLater(Mathf.RoundToInt(swordsAnimDelay * 1000f));
    }

    private void OnBackClicked()
    {
        ShowLanding();
    }

    private void OnPvpClicked()
    {
        SceneManager.LoadScene(battleSceneName);
    }
}