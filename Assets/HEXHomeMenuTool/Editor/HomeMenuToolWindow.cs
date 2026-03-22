#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeMenuToolWindow : EditorWindow
{
    private const string ToolRoot = "Assets/HEXHomeMenuTool";
    private const string ArtFolder = ToolRoot + "/Art";
    private const string ResourcesFolder = ToolRoot + "/Resources";
    private const string DefaultProfilePath = ResourcesFolder + "/HomeMenu_DefaultSkin.asset";

    private Vector2 _scroll;
    private HomeMenuSkinApplier _applier;
    private HomeMenuLayoutSlot _selectedLayoutSlot = HomeMenuLayoutSlot.TopGems;
    private float _nudgeStep = 10f;

    [MenuItem("Tools/HEX Home Menu/Menu Tool")]
    public static void Open()
    {
        HomeMenuToolWindow window = GetWindow<HomeMenuToolWindow>(false, "HEX Home Menu Tool", true);
        window.minSize = new Vector2(680f, 680f);
        window.Show();
    }

    private void OnEnable()
    {
        RefreshApplierReference();
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(6f);
        EditorGUILayout.HelpBox("This version keeps your current HomeScene menu alive and adds a layout tool so you can swap sprites and move UI elements faster from one place.", MessageType.None);

        _scroll = EditorGUILayout.BeginScrollView(_scroll);
        DrawSceneSection();
        DrawInstallSection();
        DrawQuickActionsSection();
        DrawApplierSection();
        DrawProfileSection();
        DrawLayoutSection();
        DrawArtSection();
        EditorGUILayout.EndScrollView();
    }

    private void DrawSceneSection()
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Scene", EditorStyles.boldLabel);
        Scene scene = SceneManager.GetActiveScene();
        EditorGUILayout.LabelField("Open Scene", string.IsNullOrEmpty(scene.path) ? "Unsaved Scene" : scene.path);

        if (EditorApplication.isPlaying)
            EditorGUILayout.HelpBox("You are in Play Mode. Stop Play Mode before installing or saving tool changes.", MessageType.Warning);

        EditorGUILayout.HelpBox("Use this on Assets/Scenes/HomeScene.unity only.", MessageType.Info);
        EditorGUILayout.EndVertical();
    }

    private void DrawInstallSection()
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Install / Refresh", EditorStyles.boldLabel);

        if (GUILayout.Button("Install / Refresh On Current Scene", GUILayout.Height(34f)))
            InstallOrRefresh();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Auto Find References", GUILayout.Height(26f)))
            AutoFindOnly();
        if (GUILayout.Button("Apply Profile Now", GUILayout.Height(26f)))
            ApplyOnly();
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Select Tool On Canvas", GUILayout.Height(26f)))
        {
            RefreshApplierReference();
            if (_applier != null)
                Selection.activeObject = _applier;
        }
        if (GUILayout.Button("Reattach Tool To Canvas", GUILayout.Height(26f)))
            ReattachToolToCanvas();
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
    }

    private void DrawQuickActionsSection()
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Quick Actions", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Art = change sprites. Layout = change position, size, anchor and scale. Config / Notification now use the real scene objects under Panel_Home/IconsOption.", MessageType.None);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Ping Art Folder", GUILayout.Height(26f)))
        {
            Object folder = AssetDatabase.LoadAssetAtPath<Object>(ArtFolder);
            if (folder != null)
                EditorGUIUtility.PingObject(folder);
        }

        if (GUILayout.Button("Reveal Art Folder", GUILayout.Height(26f)))
            EditorUtility.RevealInFinder(Path.GetFullPath(ArtFolder));
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
    }

    private void DrawApplierSection()
    {
        RefreshApplierReference();
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Current Tool Component", EditorStyles.boldLabel);
        _applier = (HomeMenuSkinApplier)EditorGUILayout.ObjectField("HomeMenuSkinApplier", _applier, typeof(HomeMenuSkinApplier), true);

        if (_applier == null)
        {
            EditorGUILayout.HelpBox("Install the tool first.", MessageType.Warning);
            EditorGUILayout.EndVertical();
            return;
        }

        SerializedObject so = new SerializedObject(_applier);
        EditorGUILayout.PropertyField(so.FindProperty("profile"));
        EditorGUILayout.Space(4f);
        EditorGUILayout.PropertyField(so.FindProperty("canvas"));
        EditorGUILayout.PropertyField(so.FindProperty("topMenuRoot"));
        EditorGUILayout.PropertyField(so.FindProperty("panelHomeRoot"));
        EditorGUILayout.PropertyField(so.FindProperty("panelCustomsRoot"));
        EditorGUILayout.PropertyField(so.FindProperty("bottomMenuRoot"));
        EditorGUILayout.Space(4f);
        EditorGUILayout.PropertyField(so.FindProperty("topSettingsRoot"));
        EditorGUILayout.PropertyField(so.FindProperty("topMailRoot"));
        EditorGUILayout.PropertyField(so.FindProperty("gemsRoot"));
        EditorGUILayout.PropertyField(so.FindProperty("coinsRoot"));
        EditorGUILayout.PropertyField(so.FindProperty("freeCoinsButtonRoot"));
        EditorGUILayout.PropertyField(so.FindProperty("giftsButtonRoot"));
        so.ApplyModifiedProperties();
        EditorGUILayout.EndVertical();
    }

    private void DrawProfileSection()
    {
        RefreshApplierReference();
        if (_applier == null || _applier.profile == null)
            return;

        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Art Profile", EditorStyles.boldLabel);
        SerializedObject so = new SerializedObject(_applier.profile);
        DrawGroup(so, "Top Bar", "applyTopBar", new[] { "topBarBackground", "topSettingsIcon", "topMailIcon", "gemsIcon", "addGemsButtonIcon", "coinsIcon", "addCoinsButtonIcon" });
        DrawGroup(so, "Home Panel", "applyHomePanel", new[] { "homeBackground", "logo", "portraitAvatar", "optionConfigIcon", "optionNotificationIcon", "freeCoinsButtonBackground", "freeCoinsIcon", "giftsButtonBackground", "giftsIcon", "giftsNotificationIcon" });
        DrawGroup(so, "Mode Buttons", "applyModeButtons", new[] { "mode1Background", "mode1Icon", "mode2Background", "mode2Icon", "mode3Background", "mode3Icon" });
        DrawGroup(so, "Bottom Menu", "applyBottomMenu", new[] { "bottomBarBackground", "bottomSelectionBackground", "marketIcon", "myTeamIcon", "homeIcon", "friendsIcon", "rankingIcon", "applyBottomLabelColors", "bottomLabelColor" });
        DrawGroup(so, "Custom Panel", "applyCustomPanel", new[] { "panelCustomBackground", "customHeaderTitle" });
        DrawGroup(so, "Tabs", "applyTabs", new[] { "myTeamTabActive", "myTeamTabInactive", "myHeroTabActive", "myHeroTabInactive", "myTeamTabSize", "myHeroTabSize", "myTeamTabAnchoredPosition", "myHeroTabAnchoredPosition", "myTeamTextOffset", "myHeroTextOffset", "tabFontSize", "activeTabTextColor", "inactiveTabTextColor", "syncHeaderTitleWithTabs", "myTeamHeaderTitle", "myHeroHeaderTitle" });
        so.ApplyModifiedProperties();
        EditorGUILayout.EndVertical();
    }

    private void DrawLayoutSection()
    {
        RefreshApplierReference();
        if (_applier == null || _applier.profile == null)
            return;

        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Layout Tool", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Pick an element, then capture its current scene location, nudge it, or edit its RectTransform values from here.", MessageType.None);

        SerializedObject so = new SerializedObject(_applier.profile);
        SerializedProperty applyLayoutProp = so.FindProperty("applyLayout");
        if (applyLayoutProp != null)
            EditorGUILayout.PropertyField(applyLayoutProp);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Capture Current Scene Layout", GUILayout.Height(26f)))
            CaptureAllLayouts();
        if (GUILayout.Button("Apply All Layout Now", GUILayout.Height(26f)))
            ApplyAllLayouts();
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(4f);
        _selectedLayoutSlot = (HomeMenuLayoutSlot)EditorGUILayout.EnumPopup("Selected Element", _selectedLayoutSlot);
        RectTransform target = _applier.GetLayoutTarget(_selectedLayoutSlot);
        EditorGUILayout.ObjectField("Scene Target", target, typeof(RectTransform), true);

        string propertyName = GetLayoutPropertyName(_selectedLayoutSlot);
        SerializedProperty layoutProp = string.IsNullOrEmpty(propertyName) ? null : so.FindProperty(propertyName);

        if (target == null)
            EditorGUILayout.HelpBox("This target was not found in the scene yet. Press Auto Find References first.", MessageType.Warning);

        if (layoutProp != null)
        {
            SerializedProperty useCustomProp = layoutProp.FindPropertyRelative("useCustomLayout");
            SerializedProperty capturedProp = layoutProp.FindPropertyRelative("hasCapturedSceneValues");
            if (useCustomProp != null && capturedProp != null && !capturedProp.boolValue)
                EditorGUILayout.HelpBox("This slot has not captured its real scene layout yet. Use Install / Refresh once, or press Capture Selected From Scene before editing size/anchors.", MessageType.Info);

            EditorGUILayout.Space(4f);
            EditorGUILayout.LabelField("Quick Move", EditorStyles.miniBoldLabel);
            _nudgeStep = EditorGUILayout.FloatField("Nudge Step", Mathf.Max(1f, _nudgeStep));

            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("↑", GUILayout.Width(40f), GUILayout.Height(24f)))
                NudgeSelected(0f, _nudgeStep);
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("←", GUILayout.Width(40f), GUILayout.Height(24f)))
                NudgeSelected(-_nudgeStep, 0f);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("→", GUILayout.Width(40f), GUILayout.Height(24f)))
                NudgeSelected(_nudgeStep, 0f);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("↓", GUILayout.Width(40f), GUILayout.Height(24f)))
                NudgeSelected(0f, -_nudgeStep);
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Capture Selected From Scene", GUILayout.Height(24f)))
                CaptureSelectedLayout();
            if (GUILayout.Button("Apply Selected To Scene", GUILayout.Height(24f)))
                ApplySelectedLayout();
            if (GUILayout.Button("Reset Selected Layout", GUILayout.Height(24f)))
                ResetSelectedLayout();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(4f);
            EditorGUILayout.PropertyField(layoutProp, true);
            so.ApplyModifiedProperties();
        }

        EditorGUILayout.EndVertical();
    }

    private static void DrawGroup(SerializedObject so, string label, string toggleName, string[] propertyNames)
    {
        EditorGUILayout.Space(2f);
        EditorGUILayout.LabelField(label, EditorStyles.miniBoldLabel);
        SerializedProperty toggle = so.FindProperty(toggleName);
        if (toggle != null)
            EditorGUILayout.PropertyField(toggle);

        for (int i = 0; i < propertyNames.Length; i++)
        {
            SerializedProperty p = so.FindProperty(propertyNames[i]);
            if (p != null)
                EditorGUILayout.PropertyField(p);
        }
    }

    private void DrawArtSection()
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Included Placeholder Art", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Replace the PNG files in Assets/HEXHomeMenuTool/Art with your own art later. The profile and layout tool will keep pointing at the live HomeScene menu.", MessageType.None);
        EditorGUILayout.EndVertical();
    }

    private void InstallOrRefresh()
    {
        Canvas canvas = FindBestCanvasInActiveScene();
        if (canvas == null)
        {
            EditorUtility.DisplayDialog("HEX Home Menu Tool", "No Canvas found in the open scene.", "OK");
            return;
        }

        EnsureToolFolders();
        EnsureSpriteImports();

        _applier = canvas.GetComponent<HomeMenuSkinApplier>();
        if (_applier == null)
            _applier = Undo.AddComponent<HomeMenuSkinApplier>(canvas.gameObject);

        _applier.canvas = canvas;
        _applier.profile = _applier.profile != null ? _applier.profile : LoadOrCreateDefaultProfile();
        _applier.AutoFindReferences();
        CaptureCurrentSceneSpritesIntoEmptyProfileSlots(_applier);
        FillMissingProfileArt(_applier.profile);
        _applier.EnsureAllLayoutsCapturedToProfile();
        _applier.ApplySkin();

        EditorUtility.SetDirty(_applier);
        if (_applier.profile != null)
            EditorUtility.SetDirty(_applier.profile);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Selection.activeObject = _applier;
    }

    private void AutoFindOnly()
    {
        RefreshApplierReference();
        if (_applier == null)
            return;

        Undo.RecordObject(_applier, "Auto Find Home Menu References");
        _applier.AutoFindReferences();
        CaptureCurrentSceneSpritesIntoEmptyProfileSlots(_applier);
        EditorUtility.SetDirty(_applier);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    private void ApplyOnly()
    {
        RefreshApplierReference();
        if (_applier == null)
            return;

        _applier.ApplySkin();
        EditorUtility.SetDirty(_applier);
        if (_applier.profile != null)
            EditorUtility.SetDirty(_applier.profile);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
    }

    private void CaptureAllLayouts()
    {
        RefreshApplierReference();
        if (_applier == null || _applier.profile == null)
            return;

        Undo.RecordObject(_applier.profile, "Capture Home Menu Layouts");
        _applier.AutoFindReferences();
        _applier.CaptureAllLayoutsToProfile();
        EditorUtility.SetDirty(_applier.profile);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
    }

    private void ApplyAllLayouts()
    {
        RefreshApplierReference();
        if (_applier == null || _applier.profile == null)
            return;

        _applier.ApplyAllLayoutsFromProfile();
        EditorUtility.SetDirty(_applier);
        EditorUtility.SetDirty(_applier.profile);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
    }

    private void CaptureSelectedLayout()
    {
        RefreshApplierReference();
        if (_applier == null || _applier.profile == null)
            return;

        Undo.RecordObject(_applier.profile, "Capture Home Menu Layout Slot");
        _applier.CaptureLayoutSlotToProfile(_selectedLayoutSlot);
        EditorUtility.SetDirty(_applier.profile);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
    }

    private void ApplySelectedLayout()
    {
        RefreshApplierReference();
        if (_applier == null || _applier.profile == null)
            return;

        _applier.EnsureLayoutSlotCaptured(_selectedLayoutSlot);
        _applier.ApplyLayoutSlotFromProfile(_selectedLayoutSlot);
        EditorUtility.SetDirty(_applier);
        EditorUtility.SetDirty(_applier.profile);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
    }

    private void ResetSelectedLayout()
    {
        RefreshApplierReference();
        if (_applier == null || _applier.profile == null)
            return;

        Undo.RecordObject(_applier.profile, "Reset Home Menu Layout Slot");
        _applier.ResetLayoutSlotInProfile(_selectedLayoutSlot);
        EditorUtility.SetDirty(_applier.profile);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
    }

    private void NudgeSelected(float deltaX, float deltaY)
    {
        RefreshApplierReference();
        if (_applier == null || _applier.profile == null)
            return;

        SerializedObject so = new SerializedObject(_applier.profile);
        SerializedProperty layoutProp = so.FindProperty(GetLayoutPropertyName(_selectedLayoutSlot));
        if (layoutProp == null)
            return;

        SerializedProperty useCustom = layoutProp.FindPropertyRelative("useCustomLayout");
        SerializedProperty anchoredPosition = layoutProp.FindPropertyRelative("anchoredPosition");
        if (useCustom == null || anchoredPosition == null)
            return;

        if (!useCustom.boolValue && _applier != null)
            _applier.EnsureLayoutSlotCaptured(_selectedLayoutSlot);

        so.Update();
        useCustom = layoutProp.FindPropertyRelative("useCustomLayout");
        anchoredPosition = layoutProp.FindPropertyRelative("anchoredPosition");
        useCustom.boolValue = true;
        anchoredPosition.vector2Value += new Vector2(deltaX, deltaY);
        so.ApplyModifiedProperties();

        _applier.ApplyLayoutSlotFromProfile(_selectedLayoutSlot);
        EditorUtility.SetDirty(_applier.profile);
        EditorUtility.SetDirty(_applier);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }

    private void ReattachToolToCanvas()
    {
        Canvas canvas = FindBestCanvasInActiveScene();
        if (canvas == null)
            return;

        HomeMenuSkinApplier target = canvas.GetComponent<HomeMenuSkinApplier>();
        if (target == null)
            target = Undo.AddComponent<HomeMenuSkinApplier>(canvas.gameObject);

        HomeMenuSkinApplier[] all = Object.FindObjectsOfType<HomeMenuSkinApplier>(true);
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i] == null || all[i] == target)
                continue;
            Undo.DestroyObjectImmediate(all[i]);
        }

        target.profile = target.profile != null ? target.profile : LoadOrCreateDefaultProfile();
        FillMissingProfileArt(target.profile);
        target.canvas = canvas;
        target.AutoFindReferences();
        target.EnsureAllLayoutsCapturedToProfile();
        target.ApplySkin();
        EditorUtility.SetDirty(target);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        _applier = target;
        Selection.activeObject = target;
    }

    private void RefreshApplierReference()
    {
        Canvas canvas = FindBestCanvasInActiveScene();
        _applier = canvas != null ? canvas.GetComponent<HomeMenuSkinApplier>() : null;
    }

    private static string GetLayoutPropertyName(HomeMenuLayoutSlot slot)
    {
        switch (slot)
        {
            case HomeMenuLayoutSlot.Config: return "topSettingsLayout";
            case HomeMenuLayoutSlot.Notification: return "topMailLayout";
            case HomeMenuLayoutSlot.TopGems: return "topGemsLayout";
            case HomeMenuLayoutSlot.TopCoins: return "topCoinsLayout";
            case HomeMenuLayoutSlot.FreeCoins: return "freeCoinsLayout";
            case HomeMenuLayoutSlot.Gifts: return "giftsLayout";
            case HomeMenuLayoutSlot.Mode1: return "mode1Layout";
            case HomeMenuLayoutSlot.Mode2: return "mode2Layout";
            case HomeMenuLayoutSlot.Mode3: return "mode3Layout";
            case HomeMenuLayoutSlot.BottomMarket: return "bottomMarketLayout";
            case HomeMenuLayoutSlot.BottomMyTeam: return "bottomMyTeamLayout";
            case HomeMenuLayoutSlot.BottomHome: return "bottomHomeLayout";
            case HomeMenuLayoutSlot.BottomFriends: return "bottomFriendsLayout";
            case HomeMenuLayoutSlot.BottomRanking: return "bottomRankingLayout";
            case HomeMenuLayoutSlot.TabMyTeam: return "tabMyTeamLayout";
            case HomeMenuLayoutSlot.TabMyHero: return "tabMyHeroLayout";
            default: return string.Empty;
        }
    }

    private static Canvas FindBestCanvasInActiveScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid())
            return null;

        Canvas[] canvases = Object.FindObjectsOfType<Canvas>(true);
        Canvas fallbackRoot = null;
        Canvas fallbackAny = null;

        for (int i = 0; i < canvases.Length; i++)
        {
            Canvas c = canvases[i];
            if (c == null || c.gameObject.scene != scene)
                continue;

            if (fallbackAny == null)
                fallbackAny = c;

            bool isRootCanvas = c.isRootCanvas || c.transform.parent == null || c.transform.parent.GetComponentInParent<Canvas>() == null;

            if (c.gameObject.name == "Canvas" && isRootCanvas)
                return c;

            if (isRootCanvas && fallbackRoot == null)
                fallbackRoot = c;
        }

        return fallbackRoot != null ? fallbackRoot : fallbackAny;
    }


    private static void CaptureCurrentSceneSpritesIntoEmptyProfileSlots(HomeMenuSkinApplier target)
    {
        if (target == null || target.profile == null)
            return;

        HomeMenuSkinProfile p = target.profile;

        AssignSpriteIfNull(ref p.topBarBackground, target.topBarBackground);
        AssignSpriteIfNull(ref p.topSettingsIcon, target.topSettingsImage);
        AssignSpriteIfNull(ref p.topMailIcon, target.topMailImage);
        AssignSpriteIfNull(ref p.gemsIcon, target.gemsIcon);
        AssignSpriteIfNull(ref p.addGemsButtonIcon, target.addGemsButtonIcon);
        AssignSpriteIfNull(ref p.coinsIcon, target.coinsIcon);
        AssignSpriteIfNull(ref p.addCoinsButtonIcon, target.addCoinsButtonIcon);

        AssignSpriteIfNull(ref p.homeBackground, target.homeBackground);
        AssignSpriteIfNull(ref p.logo, target.logo);
        AssignSpriteIfNull(ref p.portraitAvatar, target.portraitAvatar);
        AssignSpriteIfNull(ref p.optionConfigIcon, target.optionConfigIcon);
        AssignSpriteIfNull(ref p.optionNotificationIcon, target.optionNotificationIcon);
        AssignSpriteIfNull(ref p.freeCoinsButtonBackground, target.freeCoinsButtonBackground);
        AssignSpriteIfNull(ref p.freeCoinsIcon, target.freeCoinsIcon);
        AssignSpriteIfNull(ref p.giftsButtonBackground, target.giftsButtonBackground);
        AssignSpriteIfNull(ref p.giftsIcon, target.giftsIcon);
        AssignSpriteIfNull(ref p.giftsNotificationIcon, target.giftsNotificationIcon);

        AssignSpriteIfNull(ref p.mode1Background, target.mode1Background);
        AssignSpriteIfNull(ref p.mode1Icon, target.mode1Icon);
        AssignSpriteIfNull(ref p.mode2Background, target.mode2Background);
        AssignSpriteIfNull(ref p.mode2Icon, target.mode2Icon);
        AssignSpriteIfNull(ref p.mode3Background, target.mode3Background);
        AssignSpriteIfNull(ref p.mode3Icon, target.mode3Icon);

        AssignSpriteIfNull(ref p.bottomBarBackground, target.bottomBarBackground);
        AssignSpriteIfNull(ref p.bottomSelectionBackground, target.marketButton != null ? target.marketButton.selection : null);
        AssignSpriteIfNull(ref p.marketIcon, target.marketButton != null ? target.marketButton.icon : null);
        AssignSpriteIfNull(ref p.myTeamIcon, target.myTeamButtonBottom != null ? target.myTeamButtonBottom.icon : null);
        AssignSpriteIfNull(ref p.homeIcon, target.homeButtonBottom != null ? target.homeButtonBottom.icon : null);
        AssignSpriteIfNull(ref p.friendsIcon, target.friendsButtonBottom != null ? target.friendsButtonBottom.icon : null);
        AssignSpriteIfNull(ref p.rankingIcon, target.rankingButtonBottom != null ? target.rankingButtonBottom.icon : null);

        AssignSpriteIfNull(ref p.panelCustomBackground, target.panelCustomBackground);
        AssignSpriteIfNull(ref p.myTeamTabActive, target.myTeamTabImage);
        AssignSpriteIfNull(ref p.myTeamTabInactive, target.myTeamTabImage);
        AssignSpriteIfNull(ref p.myHeroTabActive, target.myHeroTabImage);
        AssignSpriteIfNull(ref p.myHeroTabInactive, target.myHeroTabImage);

        EditorUtility.SetDirty(p);
    }

    private static void AssignSpriteIfNull(ref Sprite field, UnityEngine.UI.Image image)
    {
        if (field != null || image == null)
            return;

        field = image.sprite;
    }

    private static void FillMissingProfileArt(HomeMenuSkinProfile profile)
    {
        if (profile == null)
            return;

        // Keep this conservative so we do not unexpectedly replace the user's current look.
        AssignIfNull(ref profile.topSettingsIcon, "settings_icon");
        AssignIfNull(ref profile.topMailIcon, "mail_icon");
    }

    private static void AssignIfNull(ref Sprite field, string fileNameWithoutExtension)
    {
        if (field != null)
            return;

        field = AssetDatabase.LoadAssetAtPath<Sprite>(ArtFolder + "/" + fileNameWithoutExtension + ".png");
    }

    private static HomeMenuSkinProfile LoadOrCreateDefaultProfile()
    {
        EnsureToolFolders();
        HomeMenuSkinProfile profile = AssetDatabase.LoadAssetAtPath<HomeMenuSkinProfile>(DefaultProfilePath);
        if (profile != null)
            return profile;

        profile = ScriptableObject.CreateInstance<HomeMenuSkinProfile>();
        AssetDatabase.CreateAsset(profile, DefaultProfilePath);
        AssetDatabase.SaveAssets();
        return profile;
    }

    private static void EnsureToolFolders()
    {
        if (!AssetDatabase.IsValidFolder(ToolRoot))
            AssetDatabase.CreateFolder("Assets", "HEXHomeMenuTool");
        if (!AssetDatabase.IsValidFolder(ResourcesFolder))
            AssetDatabase.CreateFolder(ToolRoot, "Resources");
    }

    private static void EnsureSpriteImports()
    {
        if (!Directory.Exists(Path.GetFullPath(ArtFolder)))
            return;

        string[] files = Directory.GetFiles(Path.GetFullPath(ArtFolder), "*.png", SearchOption.TopDirectoryOnly);
        for (int i = 0; i < files.Length; i++)
        {
            string assetPath = "Assets" + files[i].Replace(Path.GetFullPath(Application.dataPath), string.Empty).Replace('\\', '/');
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
                continue;
            if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
        }
    }
}
#endif
