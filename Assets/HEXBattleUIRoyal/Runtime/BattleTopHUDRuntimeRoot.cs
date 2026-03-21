using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleTopHUDRuntimeRoot : MonoBehaviour
{
    private static Sprite sFallbackRounded;

    private BattleTopHUDSettingsData settings;
    private Canvas canvas;
    private RectTransform safeAreaRoot;

    private RoyalWidget timerWidget;
    private RoyalWidget goldWidget;
    private RoyalWidget playerPowerWidget;
    private RoyalWidget enemyPowerWidget;

    private float timeRemaining;
    private float nextPowerRefreshTime;
    private bool timeoutTriggered;

    private void Awake()
    {
        settings = BattleTopHUDSettingsProvider.LoadRuntimeSettings();
        settings.Sanitize();
        timeRemaining = settings.matchDurationSeconds;
        RebuildVisualTree();
        RefreshAllImmediate();
    }

    private void Update()
    {
        if (settings == null || !settings.hudEnabled)
            return;

        if (BattleTopHUDGameOverBridge.IsBattleEnded())
        {
            UpdateTimerValueText();
            UpdateGoldVisual();
            UpdatePowerVisual(false);
            return;
        }

        UpdateTimerLogicAndVisual();
        UpdateGoldVisual();
        UpdatePowerVisual(false);
    }

    public void ApplySettings(BattleTopHUDSettingsData newSettings)
    {
        if (newSettings == null)
            newSettings = BattleTopHUDSettingsData.CreateDefault();

        float normalized = settings != null && settings.matchDurationSeconds > 0f
            ? Mathf.Clamp01(timeRemaining / settings.matchDurationSeconds)
            : 1f;

        settings = newSettings.Clone();
        settings.Sanitize();
        timeRemaining = Mathf.Clamp(settings.matchDurationSeconds * normalized, 0f, settings.matchDurationSeconds);
        timeoutTriggered = false;
        RebuildVisualTree();
        RefreshAllImmediate();
    }

    private void RebuildVisualTree()
    {
        if (safeAreaRoot != null)
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                DestroyImmediate(safeAreaRoot.gameObject);
            else
#endif
                Destroy(safeAreaRoot.gameObject);
        }

        timerWidget = null;
        goldWidget = null;
        playerPowerWidget = null;
        enemyPowerWidget = null;

        BuildCanvas();
        BuildWidgets();
    }

    private void BuildCanvas()
    {
        gameObject.layer = 5;

        canvas = gameObject.GetComponent<Canvas>();
        if (canvas == null) canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = settings.sortingOrder;
        canvas.pixelPerfect = false;

        GraphicRaycaster raycaster = gameObject.GetComponent<GraphicRaycaster>();
        if (raycaster == null) raycaster = gameObject.AddComponent<GraphicRaycaster>();
        raycaster.enabled = false;

        CanvasScaler scaler = gameObject.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = settings.referenceResolution;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = settings.matchWidthOrHeight;

        safeAreaRoot = CreateRect("SafeArea", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        safeAreaRoot.gameObject.AddComponent<BattleTopHUDSafeArea>();
    }

    private void BuildWidgets()
    {
        timerWidget = CreateTimerWidget();
        goldWidget = CreateGoldWidget();
        playerPowerWidget = CreatePowerWidget("PlayerPower", true, settings.playerPowerOffset, settings.powerChipSize, settings.playerPowerTextColor, "royal_power_chip_left");
        enemyPowerWidget = CreatePowerWidget("EnemyPower", false, settings.enemyPowerOffset, settings.powerChipSize, settings.enemyPowerTextColor, "royal_power_chip_right");
    }

    private RoyalWidget CreateTimerWidget()
    {
        RectTransform root = CreateRect("TimerCrest", safeAreaRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), settings.timerOffset, settings.timerCrestSize);
        root.pivot = new Vector2(0.5f, 1f);

        Image frame = root.gameObject.AddComponent<Image>();
        Sprite crest = BattleUIStyleRuntime.LoadSimpleSprite("royal_timer_crest");
        frame.sprite = crest != null ? crest : GetFallbackRounded();
        frame.type = crest != null ? Image.Type.Simple : Image.Type.Sliced;
        frame.preserveAspect = true;
        frame.raycastTarget = false;
        frame.color = Color.white;

        Shadow shadow = root.gameObject.AddComponent<Shadow>();
        shadow.effectColor = settings.panelShadowColor;
        shadow.effectDistance = new Vector2(0f, -4f);
        shadow.useGraphicAlpha = true;

        TMP_Text value = CreateText("TimerValue", root, settings.timerTextColor, settings.timerValueFontSize, FontStyles.Bold);
        value.alignment = TextAlignmentOptions.Center;
        value.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        value.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        value.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        value.rectTransform.anchoredPosition = new Vector2(0f, settings.timerTextYOffset);
        value.rectTransform.sizeDelta = new Vector2(settings.timerCrestSize.x * 0.36f, settings.timerCrestSize.y * 0.28f);

        return new RoyalWidget { root = root, frame = frame, valueText = value };
    }

    private RoyalWidget CreateGoldWidget()
    {
        RectTransform root = CreateRect("GoldChip", safeAreaRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), settings.goldOffset, settings.goldChipSize);
        root.pivot = new Vector2(0.5f, 1f);

        Image glow = CreateImage("Glow", root, "royal_gold_glow", settings.goldChipSize * 1.95f);
        glow.color = Color.white;

        Image frame = CreateImage("Frame", root, "royal_gold_chip", settings.goldChipSize);
        frame.color = Color.white;

        TMP_Text value = CreateText("GoldValue", root, settings.goldTextColor, settings.goldValueFontSize, FontStyles.Bold);
        value.alignment = TextAlignmentOptions.Center;
        value.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        value.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        value.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        value.rectTransform.anchoredPosition = new Vector2(0f, settings.goldTextYOffset);
        value.rectTransform.sizeDelta = new Vector2(settings.goldChipSize.x * 0.82f, settings.goldChipSize.y * 0.74f);

        return new RoyalWidget { root = root, frame = frame, glow = glow, valueText = value };
    }

    private RoyalWidget CreatePowerWidget(string name, bool anchorLeft, Vector2 offset, Vector2 size, Color textColor, string spriteSlot)
    {
        Vector2 anchor = anchorLeft ? new Vector2(0f, 1f) : new Vector2(1f, 1f);
        RectTransform root = CreateRect(name, safeAreaRoot, anchor, anchor, offset, size);
        root.pivot = anchorLeft ? new Vector2(0f, 1f) : new Vector2(1f, 1f);

        Image frame = root.gameObject.AddComponent<Image>();
        Sprite chip = BattleUIStyleRuntime.LoadSimpleSprite(spriteSlot);
        frame.sprite = chip != null ? chip : GetFallbackRounded();
        frame.type = chip != null ? Image.Type.Simple : Image.Type.Sliced;
        frame.preserveAspect = true;
        frame.raycastTarget = false;
        frame.color = Color.white;

        Shadow shadow = root.gameObject.AddComponent<Shadow>();
        shadow.effectColor = settings.panelShadowColor;
        shadow.effectDistance = new Vector2(0f, -3f);
        shadow.useGraphicAlpha = true;

        TMP_Text value = CreateText("PowerValue", root, textColor, settings.powerValueFontSize, FontStyles.Bold);
        value.alignment = TextAlignmentOptions.Center;
        value.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        value.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        value.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        value.rectTransform.anchoredPosition = new Vector2(0f, settings.powerTextYOffset);
        value.rectTransform.sizeDelta = new Vector2(size.x * 0.74f, size.y * 0.68f);

        return new RoyalWidget { root = root, frame = frame, valueText = value };
    }

    private void RefreshAllImmediate()
    {
        UpdateTimerValueText();
        UpdateGoldVisual();
        UpdatePowerVisual(true);
    }

    private void UpdateTimerLogicAndVisual()
    {
        if (!settings.timeoutEnabled || timeoutTriggered)
        {
            UpdateTimerValueText();
            return;
        }

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            UpdateTimerValueText();
            TriggerTimeoutEnd();
            return;
        }

        UpdateTimerValueText();
    }

    private void UpdateTimerValueText()
    {
        if (timerWidget == null || timerWidget.valueText == null) return;

        int totalSeconds = Mathf.Max(0, Mathf.CeilToInt(timeRemaining));
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        timerWidget.valueText.text = string.Format("{0:0}:{1:00}", minutes, seconds);
        timerWidget.root.gameObject.SetActive(settings.showTimer);
    }

    private void UpdateGoldVisual()
    {
        if (goldWidget == null || goldWidget.valueText == null) return;
        goldWidget.root.gameObject.SetActive(settings.showGold);
        if (!settings.showGold) return;

        int gold = BattleTopHUDPowerCalculator.GetTeamGold(settings.playerTeam);
        goldWidget.valueText.text = FormatDisplay(settings.goldPrefix, gold);
    }

    private void UpdatePowerVisual(bool force)
    {
        if (playerPowerWidget == null || enemyPowerWidget == null) return;

        bool visible = settings.showPower;
        playerPowerWidget.root.gameObject.SetActive(visible);
        enemyPowerWidget.root.gameObject.SetActive(visible);
        if (!visible) return;

        if (!force && Time.unscaledTime < nextPowerRefreshTime)
            return;

        nextPowerRefreshTime = Time.unscaledTime + settings.powerRefreshInterval;

        int playerPower = BattleTopHUDPowerCalculator.CalculateTeamPower(settings.playerTeam, settings);
        int enemyPower = BattleTopHUDPowerCalculator.CalculateTeamPower(settings.enemyTeam, settings);

        playerPowerWidget.valueText.text = FormatDisplay(settings.playerPowerPrefix, playerPower);
        enemyPowerWidget.valueText.text = FormatDisplay(settings.enemyPowerPrefix, enemyPower);
    }

    private void TriggerTimeoutEnd()
    {
        if (timeoutTriggered) return;
        timeoutTriggered = true;

        Team winner = BattleTopHUDPowerCalculator.ResolveTimeoutWinner(settings);
        bool playerWon = winner == settings.playerTeam;
        BattleTopHUDGameOverBridge.EndBattleByTimeout(playerWon);
        UpdatePowerVisual(true);
    }

    private static string FormatDisplay(string prefix, int value)
    {
        return string.IsNullOrWhiteSpace(prefix) ? value.ToString() : (prefix.Trim() + " " + value);
    }

    private static RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
        return rt;
    }

    private static TMP_Text CreateText(string name, RectTransform parent, Color color, float fontSize, FontStyles styles)
    {
        RectTransform rt = CreateRect(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        TextMeshProUGUI text = rt.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset;
        text.fontSize = fontSize;
        text.fontStyle = styles;
        text.color = color;
        text.enableWordWrapping = false;
        text.overflowMode = TextOverflowModes.Overflow;
        text.raycastTarget = false;

        Outline outline = rt.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.72f);
        outline.effectDistance = new Vector2(1f, -1f);
        return text;
    }

    private static Image CreateImage(string name, RectTransform parent, string spriteSlot, Vector2 size)
    {
        RectTransform rt = CreateRect(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);
        rt.pivot = new Vector2(0.5f, 0.5f);
        Image image = rt.gameObject.AddComponent<Image>();
        image.sprite = BattleUIStyleRuntime.LoadSimpleSprite(spriteSlot);
        image.type = Image.Type.Simple;
        image.preserveAspect = true;
        image.raycastTarget = false;
        return image;
    }

    private static Sprite GetFallbackRounded()
    {
        if (sFallbackRounded != null)
            return sFallbackRounded;

        const int size = 64;
        const float radius = 14f;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.name = "HEX_BattleHUD_FallbackRounded";
        tex.hideFlags = HideFlags.HideAndDontSave;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float alpha = GetRoundedAlpha(x + 0.5f, y + 0.5f, size, size, radius);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply(false, true);
        sFallbackRounded = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
        return sFallbackRounded;
    }

    private static float GetRoundedAlpha(float x, float y, float width, float height, float radius)
    {
        float dx = Mathf.Min(x, width - x);
        float dy = Mathf.Min(y, height - y);
        if (dx >= radius || dy >= radius)
            return 1f;

        float px = radius - dx;
        float py = radius - dy;
        float dist = Mathf.Sqrt(px * px + py * py);
        if (dist <= radius - 1f) return 1f;
        return Mathf.Clamp01(radius - dist);
    }

    private class RoyalWidget
    {
        public RectTransform root;
        public Image frame;
        public Image glow;
        public TMP_Text valueText;
    }
}
