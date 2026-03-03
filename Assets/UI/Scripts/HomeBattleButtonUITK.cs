using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[DisallowMultipleComponent]
[RequireComponent(typeof(UIDocument))]
public class HomeMenuControllerUITK : MonoBehaviour
{
    [Header("UXML Names")]
    public string goldValueLabelName = "GoldValue";
    public string swordsButtonName = "BattleButton";
    public string landingPanelName = "BattleBar";
    public string mainPanelName = "MainPanel";
    public string pvpButtonName = "PvpButton";
    public string backButtonName = "BackButton";

    [Header("Scene")]
    public string battleSceneName = "BattleScene";

    [Header("Battle Animation")]
    public float swordsAnimDelay = 0.22f;

    [Header("Gold Format")]
    public bool useThousandsSeparator = false;

    [Header("Behavior")]
    [Tooltip("إذا ON: BattleBar (السيوف) ما يختفي حتى في MainPanel. يختفي فقط عند دخول المعركة.")]
    public bool keepBattleBarVisible = true;

    private UIDocument uiDoc;

    private Label goldLabel;
    private Button swordsButton;
    private Button pvpButton;
    private Button backButton;

    private VisualElement landingPanel;
    private VisualElement mainPanel;

    private Coroutine animRoutine;
    private bool mainOpenedOnce;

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

        if (animRoutine != null)
        {
            StopCoroutine(animRoutine);
            animRoutine = null;
        }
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
        mainOpenedOnce = false;

        if (landingPanel != null) landingPanel.style.display = DisplayStyle.Flex;
        if (mainPanel != null) mainPanel.style.display = DisplayStyle.None;

        // تأكد الزر قابل للضغط
        if (swordsButton != null)
        {
            swordsButton.RemoveFromClassList("open");
            swordsButton.SetEnabled(true);
        }
    }

    private void ShowMainMenu()
    {
        // BattleBar يبقى ظاهر إذا keepBattleBarVisible
        if (landingPanel != null)
            landingPanel.style.display = keepBattleBarVisible ? DisplayStyle.Flex : DisplayStyle.None;

        if (mainPanel != null)
        {
            mainPanel.style.display = DisplayStyle.Flex;

            // 🔥 مهم: خلي MainPanel ما يمسك الضغط (عشان ما يغطي السيوف)
            mainPanel.pickingMode = PickingMode.Ignore;
        }

        // وخلي أزرار MainPanel تمسك الضغط عادي
        if (pvpButton != null) pvpButton.pickingMode = PickingMode.Position;
        if (backButton != null) backButton.pickingMode = PickingMode.Position;

        // 🔥 خله قدام أي شيء
        if (landingPanel != null) landingPanel.BringToFront();
    }

    private void OnSwordsClicked()
    {
        if (swordsButton == null) return;

        // شغّل الأنميشن “كل مرة” حتى لو MainPanel مفتوح
        PlaySwordsAnimation();

        // أول مرة فقط: بعد الانميشن افتح MainPanel
        if (!mainOpenedOnce)
        {
            mainOpenedOnce = true;

            // افتح المين بعد نفس مدة الأنميشن
            StartCoroutine(OpenMainAfterDelay());
        }
        else
        {
            // لو المين مفتوح، تأكد البار قدام
            if (landingPanel != null) landingPanel.BringToFront();
        }
    }

    private void PlaySwordsAnimation()
    {
        // وقف أي أنميشن شغال وابدأ من جديد
        if (animRoutine != null)
        {
            StopCoroutine(animRoutine);
            animRoutine = null;
        }

        animRoutine = StartCoroutine(ReplayOpenClass());
    }

    private IEnumerator ReplayOpenClass()
    {
        // 1) شيل الكلاس (حتى لو مو موجود)
        swordsButton.RemoveFromClassList("open");

        // 2) انتظر فريم واحد عشان الـ UI يحس بالتغيير
        yield return null;

        // 3) أضف الكلاس من جديد => الترانزيشن يعيد التشغيل
        swordsButton.AddToClassList("open");

        // 4) بعد مدة الأنميشن رجعه لوضعه الطبيعي
        yield return new WaitForSecondsRealtime(swordsAnimDelay);
        swordsButton.RemoveFromClassList("open");

        animRoutine = null;
    }

    private IEnumerator OpenMainAfterDelay()
    {
        yield return new WaitForSecondsRealtime(swordsAnimDelay);
        ShowMainMenu();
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