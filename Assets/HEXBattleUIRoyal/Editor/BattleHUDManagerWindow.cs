#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleHUDManagerWindow : EditorWindow
{
    private const string WindowTitle = "Battle HUD Manager";
    private const string RoyalStyleFolder = "Assets/HEXBattleUIRoyal/Resources/BattleUI/Style";
    private const string BattleUiFolder = "Assets/HEXBattleUIRoyal/Resources/BattleUI";

    private Vector2 scroll;
    private BattleTopHUDSettingsData workingCopy;

    [MenuItem("Tools/HEX Battle UI/Battle HUD Manager")]
    public static void Open()
    {
        BattleHUDManagerWindow window = GetWindow<BattleHUDManagerWindow>(false, WindowTitle, true);
        window.minSize = new Vector2(520f, 720f);
        window.Show();
    }

    private void OnEnable()
    {
        workingCopy = LoadBestAvailableSettings();
        if (workingCopy == null)
            workingCopy = BattleTopHUDSettingsData.CreateDefault();
        workingCopy.Sanitize();
    }

    private void OnGUI()
    {
        if (workingCopy == null)
            workingCopy = BattleTopHUDSettingsData.CreateDefault();

        EditorGUILayout.Space(6f);
        EditorGUILayout.HelpBox("This tool now controls the royal Top HUD, hero button polish, world HP bars, and damage popups from one place. Gold Mine HP bars require the GoldMine object to already have CombatHealth.", MessageType.None);

        scroll = EditorGUILayout.BeginScrollView(scroll);
        DrawQuickActions();
        DrawGeneral();
        DrawLabels();
        DrawTopHud();
        DrawPower();
        DrawHeroButton();
        DrawWorldHpBars();
        DrawResources();
        EditorGUILayout.EndScrollView();
        DrawFooter();
    }

    private void DrawQuickActions()
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Quick Actions", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Use Exact Royal Layout", GUILayout.Height(28f)))
        {
            workingCopy.ApplyExactRoyalPreset();
            workingCopy.Sanitize();
            Repaint();
        }
        if (GUILayout.Button("Reload Current Settings", GUILayout.Height(28f)))
        {
            workingCopy = LoadBestAvailableSettings();
            workingCopy.Sanitize();
            Repaint();
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
    }

    private void DrawGeneral()
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("General", EditorStyles.boldLabel);
        workingCopy.hudEnabled = EditorGUILayout.Toggle("HUD Enabled", workingCopy.hudEnabled);
        workingCopy.playerTeam = (Team)EditorGUILayout.EnumPopup("Player Team", workingCopy.playerTeam);
        workingCopy.enemyTeam = (Team)EditorGUILayout.EnumPopup("Enemy Team", workingCopy.enemyTeam);
        workingCopy.referenceResolution = EditorGUILayout.Vector2Field("Reference Resolution", workingCopy.referenceResolution);
        workingCopy.matchWidthOrHeight = EditorGUILayout.Slider("Match Width/Height", workingCopy.matchWidthOrHeight, 0f, 1f);
        workingCopy.sortingOrder = EditorGUILayout.IntField("Top HUD Sorting Order", workingCopy.sortingOrder);
        workingCopy.battleUiSortingOrder = EditorGUILayout.IntField("Battle UI Sorting Order", workingCopy.battleUiSortingOrder);
        EditorGUILayout.EndVertical();
    }

    private void DrawLabels()
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Labels", EditorStyles.boldLabel);
        workingCopy.goldPrefix = EditorGUILayout.TextField("Gold Prefix", workingCopy.goldPrefix);
        workingCopy.playerPowerPrefix = EditorGUILayout.TextField("Player Power Prefix", workingCopy.playerPowerPrefix);
        workingCopy.enemyPowerPrefix = EditorGUILayout.TextField("Enemy Power Prefix", workingCopy.enemyPowerPrefix);
        EditorGUILayout.HelpBox("Keep Gold Prefix empty if you only want the number. For power, use 'Power' to get 'Power 594'.", MessageType.None);
        EditorGUILayout.EndVertical();
    }

    private void DrawTopHud()
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Top HUD", EditorStyles.boldLabel);
        workingCopy.showTimer = EditorGUILayout.Toggle("Show Timer", workingCopy.showTimer);
        workingCopy.timeoutEnabled = EditorGUILayout.Toggle("End Battle At 0:00", workingCopy.timeoutEnabled);
        workingCopy.matchDurationSeconds = EditorGUILayout.FloatField("Battle Duration (sec)", workingCopy.matchDurationSeconds);
        workingCopy.showGold = EditorGUILayout.Toggle("Show Gold", workingCopy.showGold);
        workingCopy.showPower = EditorGUILayout.Toggle("Show Power", workingCopy.showPower);
        workingCopy.timerOffset = EditorGUILayout.Vector2Field("Timer Offset", workingCopy.timerOffset);
        workingCopy.goldOffset = EditorGUILayout.Vector2Field("Gold Offset", workingCopy.goldOffset);
        workingCopy.playerPowerOffset = EditorGUILayout.Vector2Field("Player Power Offset", workingCopy.playerPowerOffset);
        workingCopy.enemyPowerOffset = EditorGUILayout.Vector2Field("Enemy Power Offset", workingCopy.enemyPowerOffset);
        workingCopy.timerCrestSize = EditorGUILayout.Vector2Field("Timer Crest Size", workingCopy.timerCrestSize);
        workingCopy.goldChipSize = EditorGUILayout.Vector2Field("Gold Chip Size", workingCopy.goldChipSize);
        workingCopy.powerChipSize = EditorGUILayout.Vector2Field("Power Chip Size", workingCopy.powerChipSize);
        workingCopy.timerTextYOffset = EditorGUILayout.FloatField("Timer Text Y Offset", workingCopy.timerTextYOffset);
        workingCopy.goldTextYOffset = EditorGUILayout.FloatField("Gold Text Y Offset", workingCopy.goldTextYOffset);
        workingCopy.powerTextYOffset = EditorGUILayout.FloatField("Power Text Y Offset", workingCopy.powerTextYOffset);
        workingCopy.timerValueFontSize = EditorGUILayout.FloatField("Timer Font Size", workingCopy.timerValueFontSize);
        workingCopy.goldValueFontSize = EditorGUILayout.FloatField("Gold Font Size", workingCopy.goldValueFontSize);
        workingCopy.powerValueFontSize = EditorGUILayout.FloatField("Power Font Size", workingCopy.powerValueFontSize);
        workingCopy.panelShadowColor = EditorGUILayout.ColorField("Shadow Color", workingCopy.panelShadowColor);
        workingCopy.timerTextColor = EditorGUILayout.ColorField("Timer Text Color", workingCopy.timerTextColor);
        workingCopy.goldTextColor = EditorGUILayout.ColorField("Gold Text Color", workingCopy.goldTextColor);
        workingCopy.playerPowerTextColor = EditorGUILayout.ColorField("Player Power Text Color", workingCopy.playerPowerTextColor);
        workingCopy.enemyPowerTextColor = EditorGUILayout.ColorField("Enemy Power Text Color", workingCopy.enemyPowerTextColor);
        EditorGUILayout.EndVertical();
    }

    private void DrawPower()
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Power Calculation", EditorStyles.boldLabel);
        workingCopy.includeUnitsInPower = EditorGUILayout.Toggle("Include Units", workingCopy.includeUnitsInPower);
        workingCopy.includeHeroesInPower = EditorGUILayout.Toggle("Include Heroes", workingCopy.includeHeroesInPower);
        workingCopy.includeMainBasesInPower = EditorGUILayout.Toggle("Include Main Bases", workingCopy.includeMainBasesInPower);
        workingCopy.includeBuildingsInPower = EditorGUILayout.Toggle("Include Buildings", workingCopy.includeBuildingsInPower);
        workingCopy.useCurrentHpForPower = EditorGUILayout.Toggle("Use Current HP", workingCopy.useCurrentHpForPower);
        workingCopy.hpWeight = EditorGUILayout.FloatField("HP Weight", workingCopy.hpWeight);
        workingCopy.attackWeight = EditorGUILayout.FloatField("Attack Weight", workingCopy.attackWeight);
        workingCopy.defenseWeight = EditorGUILayout.FloatField("Defense Weight", workingCopy.defenseWeight);
        workingCopy.heroAbilityWeight = EditorGUILayout.FloatField("Hero Ability Weight", workingCopy.heroAbilityWeight);
        workingCopy.powerRefreshInterval = EditorGUILayout.FloatField("Power Refresh Interval", workingCopy.powerRefreshInterval);
        EditorGUILayout.EndVertical();
    }

    private void DrawHeroButton()
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Hero Button", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("These settings polish the existing HeroButton_Right. They do not replace your hero logic.", MessageType.None);
        workingCopy.heroButtonOffset = EditorGUILayout.Vector2Field("Hero Button Offset", workingCopy.heroButtonOffset);
        workingCopy.heroButtonScale = EditorGUILayout.FloatField("Hero Button Scale", workingCopy.heroButtonScale);
        workingCopy.heroPortraitScale = EditorGUILayout.FloatField("Portrait Scale", workingCopy.heroPortraitScale);
        workingCopy.heroPortraitYOffset = EditorGUILayout.FloatField("Portrait Y Offset", workingCopy.heroPortraitYOffset);
        workingCopy.heroStateTextYOffset = EditorGUILayout.FloatField("State Text Y Offset", workingCopy.heroStateTextYOffset);
        workingCopy.heroLabelYOffset = EditorGUILayout.FloatField("Label Y Offset", workingCopy.heroLabelYOffset);
        workingCopy.heroLabelFontSize = EditorGUILayout.FloatField("Label Font Size", workingCopy.heroLabelFontSize);
        EditorGUILayout.EndVertical();
    }

    private void DrawWorldHpBars()
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("World HP Bars & Damage", EditorStyles.boldLabel);
        workingCopy.showWorldHpBars = EditorGUILayout.Toggle("Show World HP Bars", workingCopy.showWorldHpBars);
        workingCopy.showMainBaseHpBars = EditorGUILayout.Toggle("Show Main Base HP Bars", workingCopy.showMainBaseHpBars);
        workingCopy.showBuildingHpBars = EditorGUILayout.Toggle("Show Building / GoldMine HP Bars", workingCopy.showBuildingHpBars);
        workingCopy.showHeroHpBars = EditorGUILayout.Toggle("Show Hero HP Bars", workingCopy.showHeroHpBars);
        workingCopy.showUnitHpBars = EditorGUILayout.Toggle("Show Unit HP Bars", workingCopy.showUnitHpBars);
        workingCopy.showMainBaseValueText = EditorGUILayout.Toggle("Show Main Base Value Text", workingCopy.showMainBaseValueText);
        workingCopy.showNonBaseValueText = EditorGUILayout.Toggle("Show Non-Base Value Text", workingCopy.showNonBaseValueText);
        workingCopy.mainBaseBarScale = EditorGUILayout.FloatField("Main Base Bar Scale", workingCopy.mainBaseBarScale);
        workingCopy.buildingBarScale = EditorGUILayout.FloatField("Building / GoldMine Bar Scale", workingCopy.buildingBarScale);
        workingCopy.heroBarScale = EditorGUILayout.FloatField("Hero Bar Scale", workingCopy.heroBarScale);
        workingCopy.unitBarScale = EditorGUILayout.FloatField("Unit Bar Scale", workingCopy.unitBarScale);
        workingCopy.mainBaseBarScreenOffset = EditorGUILayout.Vector2Field("Main Base Screen Offset", workingCopy.mainBaseBarScreenOffset);
        workingCopy.buildingBarScreenOffset = EditorGUILayout.Vector2Field("Building / GoldMine Screen Offset", workingCopy.buildingBarScreenOffset);
        workingCopy.heroBarScreenOffset = EditorGUILayout.Vector2Field("Hero Screen Offset", workingCopy.heroBarScreenOffset);
        workingCopy.unitBarScreenOffset = EditorGUILayout.Vector2Field("Unit Screen Offset", workingCopy.unitBarScreenOffset);
        workingCopy.showDamagePopups = EditorGUILayout.Toggle("Show Damage Popups", workingCopy.showDamagePopups);
        workingCopy.damagePopupScale = EditorGUILayout.FloatField("Damage Popup Scale", workingCopy.damagePopupScale);
        workingCopy.damagePopupRisePixels = EditorGUILayout.FloatField("Damage Popup Rise Pixels", workingCopy.damagePopupRisePixels);
        EditorGUILayout.HelpBox("Gold Mine HP bars appear only if the GoldMine object already has CombatHealth. This tool styles and positions the bar; it does not add HP logic to objects that do not have health.", MessageType.Info);
        EditorGUILayout.EndVertical();
    }

    private void DrawResources()
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Resources", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Ping Style Folder", GUILayout.Height(24f)))
            PingFolder(RoyalStyleFolder);
        if (GUILayout.Button("Reveal In Explorer", GUILayout.Height(24f)))
            EditorUtility.RevealInFinder(Path.GetFullPath(RoyalStyleFolder));
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(4f);
        EditorGUILayout.LabelField("Top HUD", EditorStyles.miniBoldLabel);
        DrawResourceSlot(RoyalStyleFolder, "royal_timer_crest", "Timer Crest");
        DrawResourceSlot(RoyalStyleFolder, "royal_gold_chip", "Gold Chip");
        DrawResourceSlot(RoyalStyleFolder, "royal_gold_glow", "Gold Glow");
        DrawResourceSlot(RoyalStyleFolder, "royal_power_chip_left", "Player Power Chip");
        DrawResourceSlot(RoyalStyleFolder, "royal_power_chip_right", "Enemy Power Chip");

        EditorGUILayout.Space(4f);
        EditorGUILayout.LabelField("Player Banners", EditorStyles.miniBoldLabel);
        DrawResourceSlot(RoyalStyleFolder, "panel_frame_left", "Player Banner Left");
        DrawResourceSlot(RoyalStyleFolder, "panel_frame_right", "Enemy Banner Right");
        DrawResourceSlot(RoyalStyleFolder, "panel_badge_ring", "Badge Ring");
        DrawResourceSlot(BattleUiFolder, "teamA_badge", "Team A Badge");
        DrawResourceSlot(BattleUiFolder, "teamB_badge", "Team B Badge");

        EditorGUILayout.Space(4f);
        EditorGUILayout.LabelField("Hero Button", EditorStyles.miniBoldLabel);
        DrawResourceSlot(RoyalStyleFolder, "hero_button_bg", "Hero Button BG");
        DrawResourceSlot(RoyalStyleFolder, "hero_button_frame", "Hero Button Frame");
        DrawResourceSlot(RoyalStyleFolder, "hero_label_plate", "Hero Label Plate");

        EditorGUILayout.Space(4f);
        EditorGUILayout.LabelField("HP Bars & Damage", EditorStyles.miniBoldLabel);
        DrawResourceSlot(RoyalStyleFolder, "bar_frame_main", "Main Bar Frame");
        DrawResourceSlot(RoyalStyleFolder, "bar_fill_main", "Main Bar Fill");
        DrawResourceSlot(RoyalStyleFolder, "bar_frame_small", "Small Bar Frame");
        DrawResourceSlot(RoyalStyleFolder, "bar_fill_small", "Small Bar Fill");
        DrawResourceSlot(RoyalStyleFolder, "damage_popup_glow", "Damage Popup Glow");
        EditorGUILayout.EndVertical();
    }

    private void DrawResourceSlot(string folder, string slotName, string label)
    {
        EditorGUILayout.BeginHorizontal();
        Texture2D current = AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/" + slotName + ".png");
        EditorGUILayout.ObjectField(label, current, typeof(Texture2D), false);
        if (GUILayout.Button("Ping", GUILayout.Width(48f)) && current != null)
            EditorGUIUtility.PingObject(current);
        if (GUILayout.Button("Replace PNG", GUILayout.Width(92f)))
            ReplaceSlot(folder, slotName);
        EditorGUILayout.EndHorizontal();
    }

    private void DrawFooter()
    {
        GUILayout.Space(6f);
        EditorGUILayout.BeginHorizontal();
        GUI.backgroundColor = new Color(0.73f, 0.88f, 1f);
        if (GUILayout.Button("Apply To Current Scene", GUILayout.Height(34f)))
            ApplyToCurrentScene();
        GUI.backgroundColor = new Color(0.82f, 1f, 0.78f);
        if (GUILayout.Button("Save Defaults", GUILayout.Height(34f)))
            SaveDefaultsAsset();
        GUI.backgroundColor = Color.white;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Remove Scene Override", GUILayout.Height(28f)))
            RemoveSceneOverride();
        if (GUILayout.Button("Ping Defaults Asset", GUILayout.Height(28f)))
            PingDefaultsAsset();
        EditorGUILayout.EndHorizontal();
    }

    private BattleTopHUDSettingsData LoadBestAvailableSettings()
    {
        BattleTopHUDSceneConfig sceneConfig = FindSceneConfig();
        if (sceneConfig != null)
            return sceneConfig.GetRuntimeCopy();
        return LoadDefaultAssetSettings();
    }

    private BattleTopHUDSettingsData LoadDefaultAssetSettings()
    {
        BattleTopHUDDefaultsAsset asset = AssetDatabase.LoadAssetAtPath<BattleTopHUDDefaultsAsset>(BattleTopHUDSettingsProvider.DefaultsAssetPath);
        if (asset != null)
            return asset.GetRuntimeCopy();
        return BattleTopHUDSettingsData.CreateDefault();
    }

    private void ApplyToCurrentScene()
    {
        workingCopy.Sanitize();
        Scene activeScene = SceneManager.GetActiveScene();
        if (!activeScene.IsValid())
        {
            EditorUtility.DisplayDialog("HEX Battle HUD", "No valid open scene was found.", "OK");
            return;
        }

        BattleTopHUDSceneConfig config = FindSceneConfig();
        if (config == null)
        {
            GameObject go = new GameObject("HEX_BattleTopHUD_SceneConfig");
            Undo.RegisterCreatedObjectUndo(go, "Create BattleTopHUD Scene Config");
            config = go.AddComponent<BattleTopHUDSceneConfig>();
        }

        Undo.RecordObject(config, "Apply Battle HUD Settings To Scene");
        if (config.settings == null)
            config.settings = BattleTopHUDSettingsData.CreateDefault();
        config.settings.CopyFrom(workingCopy);
        config.settings.Sanitize();

        EditorUtility.SetDirty(config);
        EditorSceneManager.MarkSceneDirty(activeScene);
        Selection.activeObject = config.gameObject;

        if (Application.isPlaying)
        {
            BattleTopHUDRuntimeRoot topHud = Object.FindFirstObjectByType<BattleTopHUDRuntimeRoot>();
            if (topHud != null)
                topHud.ApplySettings(config.GetRuntimeCopy());

            BattleUIRuntimeRoot battleUi = Object.FindFirstObjectByType<BattleUIRuntimeRoot>();
            if (battleUi != null)
                battleUi.ApplySettings(config.GetRuntimeCopy());
        }

        EditorUtility.DisplayDialog("HEX Battle HUD", "Scene override applied. Save the scene, then test the runtime UI.", "OK");
    }

    private void SaveDefaultsAsset()
    {
        workingCopy.Sanitize();
        string folder = Path.GetDirectoryName(BattleTopHUDSettingsProvider.DefaultsAssetPath);
        if (!string.IsNullOrEmpty(folder) && !AssetDatabase.IsValidFolder(folder))
            CreateFolderRecursive(folder);

        BattleTopHUDDefaultsAsset asset = AssetDatabase.LoadAssetAtPath<BattleTopHUDDefaultsAsset>(BattleTopHUDSettingsProvider.DefaultsAssetPath);
        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<BattleTopHUDDefaultsAsset>();
            asset.settings = BattleTopHUDSettingsData.CreateDefault();
            AssetDatabase.CreateAsset(asset, BattleTopHUDSettingsProvider.DefaultsAssetPath);
        }

        Undo.RecordObject(asset, "Save Battle HUD Defaults");
        asset.settings.CopyFrom(workingCopy);
        asset.settings.Sanitize();
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorGUIUtility.PingObject(asset);
        EditorUtility.DisplayDialog("HEX Battle HUD", "Defaults asset saved successfully.", "OK");
    }

    private void RemoveSceneOverride()
    {
        BattleTopHUDSceneConfig config = FindSceneConfig();
        if (config == null)
        {
            EditorUtility.DisplayDialog("HEX Battle HUD", "No scene override exists in the current scene.", "OK");
            return;
        }

        if (!EditorUtility.DisplayDialog("HEX Battle HUD", "Delete the current scene override object?", "Delete", "Cancel"))
            return;

        Undo.DestroyObjectImmediate(config.gameObject);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    private void PingDefaultsAsset()
    {
        BattleTopHUDDefaultsAsset asset = AssetDatabase.LoadAssetAtPath<BattleTopHUDDefaultsAsset>(BattleTopHUDSettingsProvider.DefaultsAssetPath);
        if (asset != null)
            EditorGUIUtility.PingObject(asset);
        else
            EditorUtility.DisplayDialog("HEX Battle HUD", "Defaults asset does not exist yet. Use Save Defaults first.", "OK");
    }

    private static BattleTopHUDSceneConfig FindSceneConfig()
    {
        return Object.FindFirstObjectByType<BattleTopHUDSceneConfig>();
    }

    private static void PingFolder(string folderAssetPath)
    {
        DefaultAsset folder = AssetDatabase.LoadAssetAtPath<DefaultAsset>(folderAssetPath);
        if (folder != null)
            EditorGUIUtility.PingObject(folder);
    }

    private static void ReplaceSlot(string folder, string slotName)
    {
        string source = EditorUtility.OpenFilePanel("Choose PNG for " + slotName, "", "png");
        if (string.IsNullOrEmpty(source))
            return;

        if (!AssetDatabase.IsValidFolder(folder))
            CreateFolderRecursive(folder);

        string assetPath = Path.Combine(folder, slotName + ".png").Replace("\\", "/");
        string destination = Path.GetFullPath(assetPath);
        File.Copy(source, destination, true);
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Default;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
        }

        AssetDatabase.Refresh();
    }

    private static void CreateFolderRecursive(string assetFolderPath)
    {
        string normalized = assetFolderPath.Replace('\\', '/');
        string[] parts = normalized.Split('/');
        if (parts.Length == 0) return;

        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }
}
#endif
