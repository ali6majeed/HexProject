using System;
using UnityEngine;

[Serializable]
public class BattleTopHUDSettingsData
{
    public const int CurrentSchemaVersion = 11;

    [HideInInspector] public int schemaVersion = CurrentSchemaVersion;

    [Header("General")]
    public bool hudEnabled = true;
    public Team playerTeam = Team.A;
    public Team enemyTeam = Team.B;

    [Header("Canvas")]
    public Vector2 referenceResolution = new Vector2(1170f, 2532f);
    [Range(0f, 1f)] public float matchWidthOrHeight = 0.55f;
    public int sortingOrder = 4680;
    public int battleUiSortingOrder = 4500;

    [Header("Timer")]
    public bool showTimer = true;
    public bool timeoutEnabled = true;
    public float matchDurationSeconds = 180f;
    public bool tiesFavorPlayer = true;
    public bool compareMainBaseHpFirst = true;

    [Header("Visibility")]
    public bool showGold = true;
    public bool showPower = true;
    public bool showWorldHpBars = true;
    public bool showMainBaseHpBars = true;
    public bool showBuildingHpBars = true;
    public bool showHeroHpBars = true;
    public bool showUnitHpBars = true;
    public bool showDamagePopups = true;

    [Header("Labels")]
    public string goldPrefix = string.Empty;
    public string playerPowerPrefix = "Power";
    public string enemyPowerPrefix = "Power";

    [Header("Top HUD Layout")]
    public Vector2 timerOffset = new Vector2(0f, -2f);
    public Vector2 goldOffset = new Vector2(0f, -88f);
    public Vector2 playerPowerOffset = new Vector2(36f, -124f);
    public Vector2 enemyPowerOffset = new Vector2(-36f, -124f);

    [Header("Top HUD Sizes")]
    public Vector2 timerCrestSize = new Vector2(360f, 126f);
    public Vector2 goldChipSize = new Vector2(164f, 52f);
    public Vector2 powerChipSize = new Vector2(248f, 56f);

    [Header("Top HUD Text Nudge")]
    public float timerTextYOffset = 12f;
    public float goldTextYOffset = -1f;
    public float powerTextYOffset = 0f;

    [Header("Top HUD Fonts")]
    public float timerValueFontSize = 48f;
    public float goldValueFontSize = 28f;
    public float powerValueFontSize = 22f;

    [Header("Top HUD Colors")]
    public Color panelShadowColor = new Color(0f, 0f, 0f, 0.34f);
    public Color timerTextColor = new Color(1f, 0.97f, 0.89f, 1f);
    public Color goldTextColor = new Color(1f, 0.90f, 0.36f, 1f);
    public Color playerPowerTextColor = new Color(1f, 0.96f, 0.88f, 1f);
    public Color enemyPowerTextColor = new Color(1f, 0.96f, 0.88f, 1f);

    [Header("Power Calculation")]
    public bool includeUnitsInPower = true;
    public bool includeHeroesInPower = true;
    public bool includeMainBasesInPower = false;
    public bool includeBuildingsInPower = false;
    public bool useCurrentHpForPower = true;
    public float hpWeight = 1f;
    public float attackWeight = 4f;
    public float defenseWeight = 2f;
    public float heroAbilityWeight = 0.75f;
    public float powerRefreshInterval = 0.25f;

    [Header("Hero Button")]
    public Vector2 heroButtonOffset = Vector2.zero;
    public float heroButtonScale = 1f;
    public float heroPortraitScale = 1f;
    public float heroPortraitYOffset = 36f;
    public float heroStateTextYOffset = -18f;
    public float heroLabelYOffset = -54f;
    public float heroLabelFontSize = 17f;

    [Header("World HP Bars")]
    public float mainBaseBarScale = 1f;
    public float buildingBarScale = 1f;
    public float heroBarScale = 1f;
    public float unitBarScale = 1f;
    public Vector2 mainBaseBarScreenOffset = Vector2.zero;
    public Vector2 buildingBarScreenOffset = Vector2.zero;
    public Vector2 heroBarScreenOffset = Vector2.zero;
    public Vector2 unitBarScreenOffset = Vector2.zero;
    public bool showMainBaseValueText = true;
    public bool showNonBaseValueText = false;

    [Header("Damage Popups")]
    public float damagePopupScale = 1f;
    public float damagePopupRisePixels = 78f;

    public void CopyFrom(BattleTopHUDSettingsData other)
    {
        if (other == null) return;
        schemaVersion = other.schemaVersion;
        hudEnabled = other.hudEnabled;
        playerTeam = other.playerTeam;
        enemyTeam = other.enemyTeam;
        referenceResolution = other.referenceResolution;
        matchWidthOrHeight = other.matchWidthOrHeight;
        sortingOrder = other.sortingOrder;
        battleUiSortingOrder = other.battleUiSortingOrder;
        showTimer = other.showTimer;
        timeoutEnabled = other.timeoutEnabled;
        matchDurationSeconds = other.matchDurationSeconds;
        tiesFavorPlayer = other.tiesFavorPlayer;
        compareMainBaseHpFirst = other.compareMainBaseHpFirst;
        showGold = other.showGold;
        showPower = other.showPower;
        showWorldHpBars = other.showWorldHpBars;
        showMainBaseHpBars = other.showMainBaseHpBars;
        showBuildingHpBars = other.showBuildingHpBars;
        showHeroHpBars = other.showHeroHpBars;
        showUnitHpBars = other.showUnitHpBars;
        showDamagePopups = other.showDamagePopups;
        goldPrefix = other.goldPrefix;
        playerPowerPrefix = other.playerPowerPrefix;
        enemyPowerPrefix = other.enemyPowerPrefix;
        timerOffset = other.timerOffset;
        goldOffset = other.goldOffset;
        playerPowerOffset = other.playerPowerOffset;
        enemyPowerOffset = other.enemyPowerOffset;
        timerCrestSize = other.timerCrestSize;
        goldChipSize = other.goldChipSize;
        powerChipSize = other.powerChipSize;
        timerTextYOffset = other.timerTextYOffset;
        goldTextYOffset = other.goldTextYOffset;
        powerTextYOffset = other.powerTextYOffset;
        timerValueFontSize = other.timerValueFontSize;
        goldValueFontSize = other.goldValueFontSize;
        powerValueFontSize = other.powerValueFontSize;
        panelShadowColor = other.panelShadowColor;
        timerTextColor = other.timerTextColor;
        goldTextColor = other.goldTextColor;
        playerPowerTextColor = other.playerPowerTextColor;
        enemyPowerTextColor = other.enemyPowerTextColor;
        includeUnitsInPower = other.includeUnitsInPower;
        includeHeroesInPower = other.includeHeroesInPower;
        includeMainBasesInPower = other.includeMainBasesInPower;
        includeBuildingsInPower = other.includeBuildingsInPower;
        useCurrentHpForPower = other.useCurrentHpForPower;
        hpWeight = other.hpWeight;
        attackWeight = other.attackWeight;
        defenseWeight = other.defenseWeight;
        heroAbilityWeight = other.heroAbilityWeight;
        powerRefreshInterval = other.powerRefreshInterval;
        heroButtonOffset = other.heroButtonOffset;
        heroButtonScale = other.heroButtonScale;
        heroPortraitScale = other.heroPortraitScale;
        heroPortraitYOffset = other.heroPortraitYOffset;
        heroStateTextYOffset = other.heroStateTextYOffset;
        heroLabelYOffset = other.heroLabelYOffset;
        heroLabelFontSize = other.heroLabelFontSize;
        mainBaseBarScale = other.mainBaseBarScale;
        buildingBarScale = other.buildingBarScale;
        heroBarScale = other.heroBarScale;
        unitBarScale = other.unitBarScale;
        mainBaseBarScreenOffset = other.mainBaseBarScreenOffset;
        buildingBarScreenOffset = other.buildingBarScreenOffset;
        heroBarScreenOffset = other.heroBarScreenOffset;
        unitBarScreenOffset = other.unitBarScreenOffset;
        showMainBaseValueText = other.showMainBaseValueText;
        showNonBaseValueText = other.showNonBaseValueText;
        damagePopupScale = other.damagePopupScale;
        damagePopupRisePixels = other.damagePopupRisePixels;
    }

    public BattleTopHUDSettingsData Clone()
    {
        BattleTopHUDSettingsData copy = new BattleTopHUDSettingsData();
        copy.CopyFrom(this);
        return copy;
    }

    public void ApplyExactRoyalPreset()
    {
        referenceResolution = new Vector2(1170f, 2532f);
        matchWidthOrHeight = 0.55f;
        sortingOrder = 4680;
        battleUiSortingOrder = 4500;
        showTimer = true;
        timeoutEnabled = true;
        matchDurationSeconds = 180f;
        showGold = true;
        showPower = true;
        showWorldHpBars = true;
        showMainBaseHpBars = true;
        showBuildingHpBars = true;
        showHeroHpBars = true;
        showUnitHpBars = true;
        showDamagePopups = true;
        goldPrefix = string.Empty;
        playerPowerPrefix = "Power";
        enemyPowerPrefix = "Power";
        timerOffset = new Vector2(0f, -2f);
        goldOffset = new Vector2(0f, -88f);
        playerPowerOffset = new Vector2(36f, -124f);
        enemyPowerOffset = new Vector2(-36f, -124f);
        timerCrestSize = new Vector2(360f, 126f);
        goldChipSize = new Vector2(164f, 52f);
        powerChipSize = new Vector2(248f, 56f);
        timerTextYOffset = 12f;
        goldTextYOffset = -1f;
        powerTextYOffset = 0f;
        timerValueFontSize = 48f;
        goldValueFontSize = 28f;
        powerValueFontSize = 22f;
        panelShadowColor = new Color(0f, 0f, 0f, 0.34f);
        timerTextColor = new Color(1f, 0.97f, 0.89f, 1f);
        goldTextColor = new Color(1f, 0.90f, 0.36f, 1f);
        playerPowerTextColor = new Color(1f, 0.96f, 0.88f, 1f);
        enemyPowerTextColor = new Color(1f, 0.96f, 0.88f, 1f);
        includeUnitsInPower = true;
        includeHeroesInPower = true;
        includeMainBasesInPower = false;
        includeBuildingsInPower = false;
        useCurrentHpForPower = true;
        hpWeight = 1f;
        attackWeight = 4f;
        defenseWeight = 2f;
        heroAbilityWeight = 0.75f;
        powerRefreshInterval = 0.25f;
        heroButtonOffset = Vector2.zero;
        heroButtonScale = 1f;
        heroPortraitScale = 1f;
        heroPortraitYOffset = 36f;
        heroStateTextYOffset = -18f;
        heroLabelYOffset = -54f;
        heroLabelFontSize = 17f;
        mainBaseBarScale = 1f;
        buildingBarScale = 1f;
        heroBarScale = 1f;
        unitBarScale = 1f;
        mainBaseBarScreenOffset = Vector2.zero;
        buildingBarScreenOffset = Vector2.zero;
        heroBarScreenOffset = Vector2.zero;
        unitBarScreenOffset = Vector2.zero;
        showMainBaseValueText = true;
        showNonBaseValueText = false;
        damagePopupScale = 1f;
        damagePopupRisePixels = 78f;
    }

    public void Sanitize()
    {
        if (schemaVersion < CurrentSchemaVersion)
        {
            ApplyExactRoyalPreset();
            schemaVersion = CurrentSchemaVersion;
        }

        if (playerTeam == Team.None) playerTeam = Team.A;
        if (enemyTeam == Team.None || enemyTeam == playerTeam)
            enemyTeam = playerTeam == Team.A ? Team.B : Team.A;

        referenceResolution.x = Mathf.Max(320f, referenceResolution.x);
        referenceResolution.y = Mathf.Max(568f, referenceResolution.y);
        matchWidthOrHeight = Mathf.Clamp01(matchWidthOrHeight);
        sortingOrder = Mathf.Clamp(sortingOrder, -32768, 32767);
        battleUiSortingOrder = Mathf.Clamp(battleUiSortingOrder, -32768, 32767);

        matchDurationSeconds = Mathf.Max(1f, matchDurationSeconds);
        timerCrestSize.x = Mathf.Max(120f, timerCrestSize.x);
        timerCrestSize.y = Mathf.Max(40f, timerCrestSize.y);
        goldChipSize.x = Mathf.Max(70f, goldChipSize.x);
        goldChipSize.y = Mathf.Max(20f, goldChipSize.y);
        powerChipSize.x = Mathf.Max(90f, powerChipSize.x);
        powerChipSize.y = Mathf.Max(20f, powerChipSize.y);

        timerValueFontSize = Mathf.Max(8f, timerValueFontSize);
        goldValueFontSize = Mathf.Max(8f, goldValueFontSize);
        powerValueFontSize = Mathf.Max(8f, powerValueFontSize);
        heroButtonScale = Mathf.Max(0.2f, heroButtonScale);
        heroPortraitScale = Mathf.Max(0.2f, heroPortraitScale);
        heroLabelFontSize = Mathf.Max(8f, heroLabelFontSize);
        mainBaseBarScale = Mathf.Max(0.2f, mainBaseBarScale);
        buildingBarScale = Mathf.Max(0.2f, buildingBarScale);
        heroBarScale = Mathf.Max(0.2f, heroBarScale);
        unitBarScale = Mathf.Max(0.2f, unitBarScale);
        damagePopupScale = Mathf.Max(0.2f, damagePopupScale);
        damagePopupRisePixels = Mathf.Max(5f, damagePopupRisePixels);

        hpWeight = Mathf.Max(0f, hpWeight);
        attackWeight = Mathf.Max(0f, attackWeight);
        defenseWeight = Mathf.Max(0f, defenseWeight);
        heroAbilityWeight = Mathf.Max(0f, heroAbilityWeight);
        powerRefreshInterval = Mathf.Max(0.05f, powerRefreshInterval);

        goldPrefix = goldPrefix == null ? string.Empty : goldPrefix.Trim();
        playerPowerPrefix = playerPowerPrefix == null ? string.Empty : playerPowerPrefix.Trim();
        enemyPowerPrefix = enemyPowerPrefix == null ? string.Empty : enemyPowerPrefix.Trim();
    }

    public static BattleTopHUDSettingsData CreateDefault()
    {
        BattleTopHUDSettingsData data = new BattleTopHUDSettingsData();
        data.schemaVersion = CurrentSchemaVersion;
        data.ApplyExactRoyalPreset();
        data.Sanitize();
        return data;
    }
}
