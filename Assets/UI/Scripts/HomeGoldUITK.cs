using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[DisallowMultipleComponent]
[RequireComponent(typeof(UIDocument))]
public class HomeUIRootUITK : MonoBehaviour
{
    [Header("UXML Names")]
    public string goldValueLabelName = "GoldValue";
    public string battleButtonName = "BattleButton";

    [Header("Scene")]
    public string battleSceneName = "BattleScene";

    [Header("Format")]
    public bool useThousandsSeparator = false;

    private UIDocument uiDoc;
    private Label goldLabel;
    private Button battleButton;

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

        // Battle button
        HookBattleButton(true);
    }

    private void OnDisable()
    {
        if (AccountWallet.I != null)
            AccountWallet.I.OnGoldChanged -= UpdateGold;

        HookBattleButton(false);
    }

    private void CacheUI()
    {
        var root = uiDoc.rootVisualElement;
        if (root == null) return;

        goldLabel = root.Q<Label>(goldValueLabelName);
        battleButton = root.Q<Button>(battleButtonName);

        if (goldLabel == null)
            Debug.LogWarning($"HomeUIRootUITK: Can't find Label '{goldValueLabelName}'.  √ﬂœ „‰ «”„ «·⁄‰’— ›Ì UXML.");

        if (battleButton == null)
            Debug.LogWarning($"HomeUIRootUITK: Can't find Button '{battleButtonName}'. √÷› “— ›Ì UXML Ê«”„Â BattleButton.");
    }

    private void UpdateGold(int value)
    {
        if (goldLabel == null) CacheUI();
        if (goldLabel == null) return;

        goldLabel.text = useThousandsSeparator ? value.ToString("N0") : value.ToString();
    }

    private void HookBattleButton(bool hook)
    {
        if (battleButton == null) CacheUI();
        if (battleButton == null) return;

        if (hook) battleButton.clicked += OnBattleClicked;
        else battleButton.clicked -= OnBattleClicked;
    }

    private void OnBattleClicked()
    {
        if (string.IsNullOrWhiteSpace(battleSceneName))
        {
            Debug.LogError("HomeUIRootUITK: battleSceneName ›«÷Ì.");
            return;
        }

        SceneManager.LoadScene(battleSceneName);
    }
}