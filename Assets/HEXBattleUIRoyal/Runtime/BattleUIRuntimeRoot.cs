using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleUIRuntimeRoot : MonoBehaviour
{
    private const float ScanInterval = 0.40f;
    private const float NonBaseBarVisibleSeconds = 1.8f;

    private Canvas canvas;
    private RectTransform safeAreaRoot;
    private RectTransform overlayRoot;
    private RectTransform headerLayer;
    private RectTransform worldBarLayer;
    private RectTransform popupLayer;

    private readonly Dictionary<int, TrackedHealthUI> tracked = new Dictionary<int, TrackedHealthUI>();
    private readonly List<DamagePopup> popups = new List<DamagePopup>();

    private float nextScanTime;
    private Sprite cachedRoundedSprite;
    private Sprite cachedCircleSprite;
    private BattleUIProfiles profiles;
    private Camera cachedCamera;
    private BattleUIHeroButtonPolish heroButtonPolish;
    private BattleTopHUDSettingsData settings;

    private void Awake()
    {
        settings = BattleTopHUDSettingsProvider.LoadRuntimeSettings();
        settings.Sanitize();
        BuildCanvas();
        BuildPlayerPanels();
        heroButtonPolish = gameObject.AddComponent<BattleUIHeroButtonPolish>();
        heroButtonPolish.ApplySettings(settings);
        profiles = BattleUIProfiles.LoadOrDefault();
    }

    private void Start()
    {
        BuildPlayerPanels();
        ScanNow();
    }

    private void Update()
    {
        if (Time.unscaledTime >= nextScanTime)
        {
            nextScanTime = Time.unscaledTime + ScanInterval;
            ScanNow();
        }

        UpdateTrackedEntries();
        UpdatePopups();
    }

    private void LateUpdate()
    {
        UpdateWorldPositions();
    }

    private void BuildCanvas()
    {
        gameObject.layer = 5;

        canvas = gameObject.GetComponent<Canvas>();
        if (canvas == null) canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = settings != null ? settings.battleUiSortingOrder : 4500;
        canvas.pixelPerfect = false;

        GraphicRaycaster raycaster = gameObject.GetComponent<GraphicRaycaster>();
        if (raycaster == null) raycaster = gameObject.AddComponent<GraphicRaycaster>();
        raycaster.enabled = false;

        CanvasScaler scaler = gameObject.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = settings != null ? settings.referenceResolution : new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = settings != null ? settings.matchWidthOrHeight : 1f;

        safeAreaRoot = CreateRect("SafeArea", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        safeAreaRoot.gameObject.AddComponent<BattleUISafeArea>();

        overlayRoot = CreateRect("Overlay", safeAreaRoot, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        headerLayer = CreateRect("HeaderLayer", overlayRoot, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        worldBarLayer = CreateRect("WorldBarLayer", overlayRoot, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        popupLayer = CreateRect("PopupLayer", overlayRoot, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        SetIgnoreRaycast(headerLayer.gameObject);
        SetIgnoreRaycast(worldBarLayer.gameObject);
        SetIgnoreRaycast(popupLayer.gameObject);
    }

    private void BuildPlayerPanels()
    {
        profiles = BattleUIProfiles.LoadOrDefault();

        RectTransform existingLeft = headerLayer != null ? headerLayer.Find("PlayerPanel_Left") as RectTransform : null;
        RectTransform existingRight = headerLayer != null ? headerLayer.Find("PlayerPanel_Right") as RectTransform : null;
        if (existingLeft != null) Destroy(existingLeft.gameObject);
        if (existingRight != null) Destroy(existingRight.gameObject);

        if (headerLayer == null) return;

        BuildPlayerPanel(
            panelName: "PlayerPanel_Left",
            anchorMin: new Vector2(0f, 1f),
            anchorMax: new Vector2(0f, 1f),
            anchoredPos: new Vector2(26f, -24f),
            teamColor: new Color(0.22f, 0.55f, 1f, 1f),
            iconTexture: LoadTexture("teamA_badge"),
            playerName: string.IsNullOrWhiteSpace(profiles.teamAName) ? "Ali" : profiles.teamAName,
            level: profiles.teamALevel <= 0 ? 1 : profiles.teamALevel,
            pivot: new Vector2(0f, 1f),
            alignRight: false);

        BuildPlayerPanel(
            panelName: "PlayerPanel_Right",
            anchorMin: new Vector2(1f, 1f),
            anchorMax: new Vector2(1f, 1f),
            anchoredPos: new Vector2(-26f, -24f),
            teamColor: new Color(0.92f, 0.25f, 0.25f, 1f),
            iconTexture: LoadTexture("teamB_badge"),
            playerName: string.IsNullOrWhiteSpace(profiles.teamBName) ? "Enemy AI" : profiles.teamBName,
            level: profiles.teamBLevel <= 0 ? 1 : profiles.teamBLevel,
            pivot: new Vector2(1f, 1f),
            alignRight: true);
    }

    private void BuildPlayerPanel(string panelName, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Color teamColor, Texture2D iconTexture, string playerName, int level, Vector2 pivot, bool alignRight)
    {
        RectTransform panel = CreateRect(panelName, headerLayer, anchorMin, anchorMax, anchoredPos, new Vector2(404f, 88f));
        panel.pivot = pivot;

        Image back = panel.gameObject.AddComponent<Image>();
        Sprite frameSprite = BattleUIStyleRuntime.LoadSlicedSprite(alignRight ? "panel_frame_right" : "panel_frame_left");
        back.sprite = frameSprite != null ? frameSprite : GetRoundedSprite();
        back.type = Image.Type.Sliced;
        back.color = frameSprite != null ? Color.white : new Color(0.10f, 0.12f, 0.16f, 0.92f);

        Shadow shadow = panel.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.42f);
        shadow.effectDistance = new Vector2(0f, -4f);

        RectTransform badgeHolder = CreateRect("BadgeHolder", panel, alignRight ? new Vector2(1f, 0.5f) : new Vector2(0f, 0.5f), alignRight ? new Vector2(1f, 0.5f) : new Vector2(0f, 0.5f), alignRight ? new Vector2(-12f, 0f) : new Vector2(12f, 0f), new Vector2(58f, 58f));
        badgeHolder.pivot = alignRight ? new Vector2(1f, 0.5f) : new Vector2(0f, 0.5f);

        Image badgeBack = badgeHolder.gameObject.AddComponent<Image>();
        Sprite badgeRing = BattleUIStyleRuntime.LoadSimpleSprite("panel_badge_ring");
        badgeBack.sprite = badgeRing != null ? badgeRing : GetCircleSprite();
        badgeBack.color = badgeRing != null ? Color.white : new Color(teamColor.r * 0.55f, teamColor.g * 0.55f, teamColor.b * 0.55f, 1f);
        badgeBack.preserveAspect = true;

        RectTransform badgeIcon = CreateRect("BadgeIcon", badgeHolder, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(34f, 34f));
        Image icon = badgeIcon.gameObject.AddComponent<Image>();
        icon.sprite = CreateSprite(iconTexture) ?? GetCircleSprite();
        icon.preserveAspect = true;
        icon.color = Color.white;

        float textWidth = 244f;
        RectTransform textGroup = CreateRect("TextGroup", panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), alignRight ? new Vector2(-18f, 0f) : new Vector2(18f, 0f), new Vector2(textWidth, 64f));
        textGroup.pivot = new Vector2(0.5f, 0.5f);

        TMP_Text nameText = CreateTmpText("Name", textGroup, playerName, 24f, FontStyles.Bold, Color.white);
        nameText.alignment = alignRight ? TextAlignmentOptions.Right : TextAlignmentOptions.Left;
        RectTransform nameRt = nameText.rectTransform;
        nameRt.anchorMin = new Vector2(0f, 0.5f);
        nameRt.anchorMax = new Vector2(1f, 1f);
        nameRt.offsetMin = new Vector2(0f, -2f);
        nameRt.offsetMax = new Vector2(0f, 0f);

        TMP_Text lvlText = CreateTmpText("Level", textGroup, "LVL " + level, 17f, FontStyles.Bold, new Color(1f, 0.93f, 0.66f, 1f));
        lvlText.alignment = alignRight ? TextAlignmentOptions.Right : TextAlignmentOptions.Left;
        RectTransform lvlRt = lvlText.rectTransform;
        lvlRt.anchorMin = new Vector2(0f, 0f);
        lvlRt.anchorMax = new Vector2(1f, 0.5f);
        lvlRt.offsetMin = new Vector2(0f, 0f);
        lvlRt.offsetMax = new Vector2(0f, 2f);

        SetIgnoreRaycast(panel.gameObject);
    }

    private void ScanNow()
    {
        CombatHealth[] all = UnityEngine.Object.FindObjectsByType<CombatHealth>(FindObjectsSortMode.None);
        HashSet<int> seen = new HashSet<int>();

        for (int i = 0; i < all.Length; i++)
        {
            CombatHealth health = all[i];
            if (health == null) continue;

            int id = health.GetInstanceID();
            seen.Add(id);

            TrackedHealthUI item;
            if (!tracked.TryGetValue(id, out item) || item == null || item.health == null)
            {
                item = CreateTrackedEntry(health);
                tracked[id] = item;
            }
        }

        List<int> toRemove = new List<int>();
        foreach (KeyValuePair<int, TrackedHealthUI> kv in tracked)
        {
            if (!seen.Contains(kv.Key) || kv.Value == null || kv.Value.health == null)
                toRemove.Add(kv.Key);
        }

        for (int i = 0; i < toRemove.Count; i++)
            RemoveTrackedEntry(toRemove[i]);
    }

    private TrackedHealthUI CreateTrackedEntry(CombatHealth health)
    {
        BattleUITargetType targetType = Classify(health);
        RectTransform root = CreateRect("HP_" + health.name, worldBarLayer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        root.pivot = new Vector2(0.5f, 0.5f);
        SetIgnoreRaycast(root.gameObject);

        CanvasGroup group = root.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;

        RectTransform shadowRt = CreateRect("Shadow", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -2f), Vector2.zero);
        Image shadow = shadowRt.gameObject.AddComponent<Image>();
        shadow.sprite = GetRoundedSprite();
        shadow.type = Image.Type.Sliced;
        shadow.color = new Color(0f, 0f, 0f, 0.30f);

        RectTransform fillMaskRt = CreateRect("FillMask", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Image fillMaskImage = fillMaskRt.gameObject.AddComponent<Image>();
        fillMaskImage.color = Color.white;
        fillMaskImage.sprite = GetRoundedSprite();
        fillMaskImage.type = Image.Type.Sliced;
        Mask mask = fillMaskRt.gameObject.AddComponent<Mask>();
        mask.showMaskGraphic = false;

        RectTransform fillRt = CreateRect("Fill", fillMaskRt, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
        fillRt.pivot = new Vector2(0f, 0.5f);
        Image fill = fillRt.gameObject.AddComponent<Image>();
        Sprite fillSprite = BattleUIStyleRuntime.LoadSlicedSprite(targetType == BattleUITargetType.MainBase ? "bar_fill_main" : "bar_fill_small");
        fill.sprite = fillSprite != null ? fillSprite : GetRoundedSprite();
        fill.type = fillSprite != null ? Image.Type.Sliced : Image.Type.Sliced;
        fill.color = GetFillColor(targetType, health.ownerTeam);

        RectTransform frameRt = CreateRect("Frame", root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Image frame = frameRt.gameObject.AddComponent<Image>();
        Sprite frameSprite = BattleUIStyleRuntime.LoadSlicedSprite(targetType == BattleUITargetType.MainBase ? "bar_frame_main" : "bar_frame_small");
        frame.sprite = frameSprite != null ? frameSprite : GetRoundedSprite();
        frame.type = Image.Type.Sliced;
        frame.color = frameSprite != null ? Color.white : new Color(0f, 0f, 0f, 0.72f);

        TMP_Text hpText = CreateTmpText("HPText", frameRt, string.Empty, targetType == BattleUITargetType.MainBase ? 19f : 14f, FontStyles.Bold, Color.white);
        hpText.alignment = TextAlignmentOptions.Center;
        RectTransform hpTextRt = hpText.rectTransform;
        hpTextRt.anchorMin = Vector2.zero;
        hpTextRt.anchorMax = Vector2.one;
        hpTextRt.offsetMin = Vector2.zero;
        hpTextRt.offsetMax = Vector2.zero;

        BattleUIAnchor anchor = health.GetComponent<BattleUIAnchor>();
        if (anchor == null) anchor = health.gameObject.AddComponent<BattleUIAnchor>();

        TrackedHealthUI item = new TrackedHealthUI();
        item.health = health;
        item.targetType = targetType;
        item.anchor = anchor;
        item.root = root;
        item.canvasGroup = group;
        item.frame = frameRt;
        item.shadow = shadowRt;
        item.fillMask = fillMaskRt;
        item.fill = fillRt;
        item.fillImage = fill;
        item.hpText = hpText;
        item.lastHP = Mathf.Max(0, health.currentHP);
        item.alwaysVisible = targetType == BattleUITargetType.MainBase;
        item.visibleUntil = item.alwaysVisible ? float.MaxValue : 0f;
        item.root.gameObject.SetActive(true);
        item.showValueText = targetType == BattleUITargetType.MainBase ? (settings == null || settings.showMainBaseValueText) : (settings != null && settings.showNonBaseValueText);

        SetIgnoreRaycast(root.gameObject);
        ApplySize(item);
        RefreshHealthVisual(item, item.alwaysVisible);

        return item;
    }

    private void RemoveTrackedEntry(int instanceId)
    {
        TrackedHealthUI item;
        if (!tracked.TryGetValue(instanceId, out item)) return;

        if (item != null && item.root != null)
            Destroy(item.root.gameObject);

        tracked.Remove(instanceId);
    }

    private void UpdateTrackedEntries()
    {
        List<int> remove = null;

        foreach (KeyValuePair<int, TrackedHealthUI> kv in tracked)
        {
            TrackedHealthUI item = kv.Value;
            if (item == null || item.health == null)
            {
                if (remove == null) remove = new List<int>();
                remove.Add(kv.Key);
                continue;
            }

            int currentHP = Mathf.Max(0, item.health.currentHP);
            if (currentHP < item.lastHP)
            {
                int damage = item.lastHP - currentHP;
                item.visibleUntil = Time.unscaledTime + NonBaseBarVisibleSeconds;
                SpawnDamagePopup(item, damage);
            }

            item.lastHP = currentHP;
            RefreshHealthVisual(item, false);
        }

        if (remove != null)
        {
            for (int i = 0; i < remove.Count; i++)
                RemoveTrackedEntry(remove[i]);
        }
    }

    private void RefreshHealthVisual(TrackedHealthUI item, bool forceShow)
    {
        if (item == null || item.health == null) return;

        int max = Mathf.Max(1, item.health.maxHP);
        float ratio = Mathf.Clamp01(item.health.currentHP / (float)max);

        if (item.fill != null)
            item.fill.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, item.innerWidth * ratio);

        if (item.showValueText && item.hpText != null)
            item.hpText.text = item.health.currentHP + " / " + max;
        else if (item.hpText != null)
            item.hpText.text = item.health.currentHP > 0 ? item.health.currentHP.ToString() : string.Empty;

        bool visible = item.alwaysVisible || forceShow || Time.unscaledTime <= item.visibleUntil;
        if (!ShouldShowType(item.targetType)) visible = false;
        if (item.health.currentHP <= 0) visible = false;

        if (item.canvasGroup != null)
            item.canvasGroup.alpha = visible ? 1f : 0f;
    }

    private void UpdateWorldPositions()
    {
        Camera cam = GetCamera();
        if (cam == null) return;

        foreach (KeyValuePair<int, TrackedHealthUI> kv in tracked)
        {
            TrackedHealthUI item = kv.Value;
            if (item == null || item.health == null || item.root == null) continue;

            Transform hpAnchor = item.anchor != null ? item.anchor.ResolveHpAnchor(true) : item.health.transform;
            Vector3 world = hpAnchor != null ? hpAnchor.position : item.health.transform.position;
            Vector3 screen = cam.WorldToScreenPoint(world);

            bool visible = screen.z > 0f && screen.x >= -60f && screen.x <= Screen.width + 60f && screen.y >= -60f && screen.y <= Screen.height + 60f;
            if (!visible)
            {
                if (item.canvasGroup != null) item.canvasGroup.alpha = 0f;
                continue;
            }

            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(overlayRoot, screen, null, out local);
            if (item.anchor != null)
                local += item.anchor.screenOffset;
            local += GetTypeScreenOffset(item.targetType);

            item.root.anchoredPosition = local;

            bool shouldShow = item.alwaysVisible || Time.unscaledTime <= item.visibleUntil;
            if (item.canvasGroup != null)
                item.canvasGroup.alpha = shouldShow ? 1f : 0f;
        }
    }

    private void SpawnDamagePopup(TrackedHealthUI item, int damage)
    {
        if (item == null || item.health == null || damage <= 0) return;
        if (settings != null && !settings.showDamagePopups) return;

        RectTransform root = CreateRect("DamagePopup", popupLayer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(118f, 54f));
        Image glow = root.gameObject.AddComponent<Image>();
        Sprite glowSprite = BattleUIStyleRuntime.LoadSimpleSprite("damage_popup_glow");
        glow.sprite = glowSprite;
        glow.color = glowSprite != null ? Color.white : new Color(1f, 0.6f, 0.15f, 0.12f);
        glow.raycastTarget = false;

        TMP_Text text = CreateTmpText("Text", root, damage.ToString(), 30f, FontStyles.Bold, new Color(1f, 0.87f, 0.32f, 1f));
        text.alignment = TextAlignmentOptions.Center;
        RectTransform textRt = text.rectTransform;
        textRt.anchorMin = Vector2.zero;
        textRt.anchorMax = Vector2.one;
        textRt.offsetMin = Vector2.zero;
        textRt.offsetMax = Vector2.zero;

        CanvasGroup group = root.gameObject.AddComponent<CanvasGroup>();
        group.alpha = 1f;
        SetIgnoreRaycast(root.gameObject);

        DamagePopup popup = new DamagePopup();
        popup.root = root;
        popup.canvasGroup = group;
        popup.target = item.health;
        popup.anchor = item.anchor;
        popup.createdAt = Time.unscaledTime;
        popup.life = 0.85f;
        popup.risePixels = settings != null ? settings.damagePopupRisePixels : 78f;
        popup.randomX = UnityEngine.Random.Range(-18f, 18f);
        popups.Add(popup);
    }

    private void UpdatePopups()
    {
        Camera cam = GetCamera();
        for (int i = popups.Count - 1; i >= 0; i--)
        {
            DamagePopup popup = popups[i];
            if (popup == null || popup.root == null)
            {
                popups.RemoveAt(i);
                continue;
            }

            float age = Time.unscaledTime - popup.createdAt;
            float t = popup.life <= 0f ? 1f : Mathf.Clamp01(age / popup.life);

            if (popup.target == null || cam == null || t >= 1f)
            {
                Destroy(popup.root.gameObject);
                popups.RemoveAt(i);
                continue;
            }

            Transform popupAnchor = popup.anchor != null ? popup.anchor.ResolvePopupAnchor(true) : popup.target.transform;
            Vector3 world = popupAnchor != null ? popupAnchor.position : popup.target.transform.position;
            Vector3 screen = cam.WorldToScreenPoint(world);
            if (screen.z <= 0f)
            {
                popup.canvasGroup.alpha = 0f;
                continue;
            }

            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(overlayRoot, screen, null, out local);
            float eased = 1f - Mathf.Pow(1f - t, 2f);
            popup.root.anchoredPosition = local + new Vector2(popup.randomX, eased * popup.risePixels);
            popup.canvasGroup.alpha = 1f - t;
            float popupScale = settings != null ? settings.damagePopupScale : 1f;
            popup.root.localScale = Vector3.one * popupScale * (1f + (0.08f * (1f - t)));
        }
    }

    private void ApplySize(TrackedHealthUI item)
    {
        float width = 110f;
        float height = 16f;
        float padding = 3f;

        if (item.targetType == BattleUITargetType.MainBase)
        {
            width = 264f;
            height = 28f;
            padding = 5f;
        }
        else if (item.targetType == BattleUITargetType.Barracks)
        {
            width = 128f;
            height = 18f;
            padding = 4f;
        }
        else if (item.targetType == BattleUITargetType.GoldMine)
        {
            width = 122f;
            height = 16f;
            padding = 4f;
        }
        else if (item.targetType == BattleUITargetType.Hero)
        {
            width = 122f;
            height = 16f;
            padding = 4f;
        }
        else if (item.targetType == BattleUITargetType.Unit)
        {
            width = 102f;
            height = 14f;
            padding = 3f;
        }

        float typeScale = GetTypeScale(item.targetType);
        width *= typeScale;
        height *= typeScale;

        if (item.anchor != null)
        {
            if (item.anchor.hpWidthOverride > 0f) width = item.anchor.hpWidthOverride;
            if (item.anchor.hpHeightOverride > 0f) height = item.anchor.hpHeightOverride;
            width *= Mathf.Max(0.5f, item.anchor.hpScale);
            height *= Mathf.Max(0.5f, item.anchor.hpScale);
        }

        item.width = width;
        item.height = height;
        item.innerWidth = Mathf.Max(8f, width - (padding * 2f));

        if (item.frame != null)
            item.frame.sizeDelta = new Vector2(width, height);
        if (item.shadow != null)
            item.shadow.sizeDelta = new Vector2(width - 2f, height - 2f);
        if (item.fillMask != null)
            item.fillMask.sizeDelta = new Vector2(width - (padding * 2f), height - (padding * 2f));
        if (item.fill != null)
            item.fill.sizeDelta = new Vector2(item.innerWidth, Mathf.Max(4f, height - (padding * 2f)));
    }

    private BattleUITargetType Classify(CombatHealth health)
    {
        if (health.GetComponent<MainBaseDefense>() != null) return BattleUITargetType.MainBase;
        if (health.GetComponent<HeroController>() != null) return BattleUITargetType.Hero;
        if (health.GetComponent<BarracksBuilding>() != null) return BattleUITargetType.Barracks;
        if (health.GetComponent<GoldMineBuilding>() != null) return BattleUITargetType.GoldMine;
        if (health.GetComponent<UnitController>() != null) return BattleUITargetType.Unit;
        return BattleUITargetType.GenericBuilding;
    }

    private Color GetFillColor(BattleUITargetType type, Team team)
    {
        if (type == BattleUITargetType.MainBase)
            return team == Team.B ? new Color(0.92f, 0.40f, 0.45f, 1f) : new Color(0.34f, 0.73f, 1f, 1f);

        if (type == BattleUITargetType.Hero)
            return team == Team.B ? new Color(1f, 0.56f, 0.42f, 1f) : new Color(0.52f, 0.88f, 1f, 1f);

        if (type == BattleUITargetType.Barracks || type == BattleUITargetType.GoldMine || type == BattleUITargetType.GenericBuilding)
            return team == Team.B ? new Color(0.94f, 0.38f, 0.45f, 1f) : new Color(0.33f, 0.74f, 1f, 1f);

        return team == Team.B ? new Color(0.96f, 0.44f, 0.45f, 1f) : new Color(0.42f, 0.78f, 1f, 1f);
    }

    private Camera GetCamera()
    {
        if (cachedCamera != null && cachedCamera.isActiveAndEnabled) return cachedCamera;

        cachedCamera = Camera.main;
        if (cachedCamera != null) return cachedCamera;

        Camera[] all = Camera.allCameras;
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i] != null && all[i].isActiveAndEnabled)
            {
                cachedCamera = all[i];
                break;
            }
        }

        return cachedCamera;
    }

    public void ApplySettings(BattleTopHUDSettingsData newSettings)
    {
        settings = newSettings != null ? newSettings.Clone() : BattleTopHUDSettingsData.CreateDefault();
        settings.Sanitize();

        if (canvas != null)
        {
            canvas.sortingOrder = settings.battleUiSortingOrder;
            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler != null)
            {
                scaler.referenceResolution = settings.referenceResolution;
                scaler.matchWidthOrHeight = settings.matchWidthOrHeight;
            }
        }

        if (heroButtonPolish != null)
            heroButtonPolish.ApplySettings(settings);

        foreach (KeyValuePair<int, TrackedHealthUI> kv in tracked)
        {
            if (kv.Value == null) continue;
            kv.Value.showValueText = kv.Value.targetType == BattleUITargetType.MainBase ? settings.showMainBaseValueText : settings.showNonBaseValueText;
            ApplySize(kv.Value);
            RefreshHealthVisual(kv.Value, true);
        }
    }

    private bool ShouldShowType(BattleUITargetType type)
    {
        if (settings != null && !settings.showWorldHpBars) return false;
        if (settings == null) return true;

        switch (type)
        {
            case BattleUITargetType.MainBase: return settings.showMainBaseHpBars;
            case BattleUITargetType.Hero: return settings.showHeroHpBars;
            case BattleUITargetType.Unit: return settings.showUnitHpBars;
            case BattleUITargetType.Barracks:
            case BattleUITargetType.GoldMine:
            case BattleUITargetType.GenericBuilding:
                return settings.showBuildingHpBars;
            default: return true;
        }
    }

    private float GetTypeScale(BattleUITargetType type)
    {
        if (settings == null) return 1f;
        switch (type)
        {
            case BattleUITargetType.MainBase: return settings.mainBaseBarScale;
            case BattleUITargetType.Hero: return settings.heroBarScale;
            case BattleUITargetType.Unit: return settings.unitBarScale;
            case BattleUITargetType.Barracks:
            case BattleUITargetType.GoldMine:
            case BattleUITargetType.GenericBuilding:
                return settings.buildingBarScale;
            default: return 1f;
        }
    }

    private Vector2 GetTypeScreenOffset(BattleUITargetType type)
    {
        if (settings == null) return Vector2.zero;
        switch (type)
        {
            case BattleUITargetType.MainBase: return settings.mainBaseBarScreenOffset;
            case BattleUITargetType.Hero: return settings.heroBarScreenOffset;
            case BattleUITargetType.Unit: return settings.unitBarScreenOffset;
            case BattleUITargetType.Barracks:
            case BattleUITargetType.GoldMine:
            case BattleUITargetType.GenericBuilding:
                return settings.buildingBarScreenOffset;
            default: return Vector2.zero;
        }
    }

    private RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = anchoredPosition;
        rt.sizeDelta = size;
        rt.localScale = Vector3.one;
        return rt;
    }

    private TMP_Text CreateTmpText(string name, Transform parent, string text, float size, FontStyles fontStyle, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = 5;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.localScale = Vector3.one;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.font = TMP_Settings.defaultFontAsset;
        tmp.fontSize = size;
        tmp.fontStyle = fontStyle;
        tmp.color = color;
        tmp.enableWordWrapping = false;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.raycastTarget = false;

        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.72f);
        outline.effectDistance = new Vector2(1f, -1f);

        return tmp;
    }

    private void SetIgnoreRaycast(GameObject go)
    {
        Graphic[] graphics = go.GetComponentsInChildren<Graphic>(true);
        for (int i = 0; i < graphics.Length; i++)
            graphics[i].raycastTarget = false;
    }

    private Sprite GetRoundedSprite()
    {
        if (cachedRoundedSprite != null) return cachedRoundedSprite;

        Texture2D tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        tex.name = "HEX_BattleUI_Rounded";
        Color clear = new Color(0f, 0f, 0f, 0f);
        Color white = Color.white;
        float radius = 7f;

        for (int y = 0; y < tex.height; y++)
        {
            for (int x = 0; x < tex.width; x++)
            {
                float dx = Mathf.Min(x, tex.width - 1 - x);
                float dy = Mathf.Min(y, tex.height - 1 - y);
                bool insideCorner = (dx >= radius || dy >= radius) || ((dx - radius) * (dx - radius) + (dy - radius) * (dy - radius) <= radius * radius);
                tex.SetPixel(x, y, insideCorner ? white : clear);
            }
        }
        tex.Apply();
        cachedRoundedSprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect, new Vector4(8f, 8f, 8f, 8f));
        return cachedRoundedSprite;
    }

    private Sprite GetCircleSprite()
    {
        if (cachedCircleSprite != null) return cachedCircleSprite;

        Texture2D tex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        tex.name = "HEX_BattleUI_Circle";
        Vector2 center = new Vector2((tex.width - 1) * 0.5f, (tex.height - 1) * 0.5f);
        float radius = tex.width * 0.5f - 1f;
        Color clear = new Color(0f, 0f, 0f, 0f);

        for (int y = 0; y < tex.height; y++)
        {
            for (int x = 0; x < tex.width; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center);
                tex.SetPixel(x, y, d <= radius ? Color.white : clear);
            }
        }
        tex.Apply();
        cachedCircleSprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
        return cachedCircleSprite;
    }

    private Texture2D LoadTexture(string resourceName)
    {
        return Resources.Load<Texture2D>("BattleUI/" + resourceName);
    }

    private Sprite CreateSprite(Texture2D texture)
    {
        if (texture == null) return null;
        return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
    }

    private enum BattleUITargetType
    {
        MainBase,
        Unit,
        Hero,
        Barracks,
        GoldMine,
        GenericBuilding
    }

    [Serializable]
    private class TrackedHealthUI
    {
        public CombatHealth health;
        public BattleUITargetType targetType;
        public BattleUIAnchor anchor;
        public RectTransform root;
        public RectTransform frame;
        public RectTransform shadow;
        public RectTransform fillMask;
        public RectTransform fill;
        public Image fillImage;
        public TMP_Text hpText;
        public CanvasGroup canvasGroup;
        public float width;
        public float height;
        public float innerWidth;
        public int lastHP;
        public float visibleUntil;
        public bool alwaysVisible;
        public bool showValueText;
    }

    [Serializable]
    private class DamagePopup
    {
        public RectTransform root;
        public CanvasGroup canvasGroup;
        public CombatHealth target;
        public BattleUIAnchor anchor;
        public float createdAt;
        public float life;
        public float risePixels;
        public float randomX;
    }
}

[Serializable]
public class BattleUIProfiles
{
    public string teamAName = "Ali";
    public int teamALevel = 18;
    public string teamBName = "Enemy AI";
    public int teamBLevel = 18;

    public static BattleUIProfiles LoadOrDefault()
    {
        TextAsset text = Resources.Load<TextAsset>("BattleUI/player_profiles");
        if (text == null)
            return new BattleUIProfiles();

        try
        {
            BattleUIProfiles data = JsonUtility.FromJson<BattleUIProfiles>(text.text);
            return data ?? new BattleUIProfiles();
        }
        catch (Exception)
        {
            return new BattleUIProfiles();
        }
    }
}
