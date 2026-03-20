#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public class BattleUIStyleManagerWindow : EditorWindow
{
    private static readonly string StyleFolder = "Assets/HEXBattleUIAnchored/Resources/BattleUI/Style";
    private Vector2 scroll;

    [MenuItem("Tools/HEX Battle UI/Style Manager")]
    public static void Open()
    {
        GetWindow<BattleUIStyleManagerWindow>("HEX Battle UI Style");
    }

    private void OnGUI()
    {
        GUILayout.Space(8f);
        EditorGUILayout.LabelField("HEX Battle UI Style Manager", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Replace any style image quickly. Click Replace From PNG on any slot, choose a PNG from your computer, and the tool will copy it into the correct style folder automatically.", MessageType.Info);

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Ping Style Folder", GUILayout.Height(28f)))
            PingStyleFolder();
        if (GUILayout.Button("Reveal In Explorer", GUILayout.Height(28f)))
            EditorUtility.RevealInFinder(Path.GetFullPath(StyleFolder));
        GUILayout.EndHorizontal();

        GUILayout.Space(10f);
        scroll = EditorGUILayout.BeginScrollView(scroll);
        DrawSlot("panel_frame_left", "Player Panel Left");
        DrawSlot("panel_frame_right", "Player Panel Right");
        DrawSlot("panel_badge_ring", "Badge Ring");
        DrawSlot("bar_frame_main", "Main Base Bar Frame");
        DrawSlot("bar_fill_main", "Main Base Bar Fill");
        DrawSlot("bar_frame_small", "Unit/Building Bar Frame");
        DrawSlot("bar_fill_small", "Unit/Building Bar Fill");
        DrawSlot("hero_button_bg", "Hero Button Background");
        DrawSlot("hero_button_frame", "Hero Button Frame");
        DrawSlot("hero_label_plate", "Hero Label Plate");
        DrawSlot("damage_popup_glow", "Damage Popup Glow");
        EditorGUILayout.EndScrollView();

        GUILayout.Space(8f);
        EditorGUILayout.HelpBox("After replacing an image, wait for Unity to finish importing it, then enter Play Mode. No code changes are needed.", MessageType.None);
    }

    private void DrawSlot(string slotName, string label)
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField(label, EditorStyles.boldLabel);

        Texture2D current = AssetDatabase.LoadAssetAtPath<Texture2D>(StyleFolder + "/" + slotName + ".png");
        EditorGUILayout.ObjectField("Current", current, typeof(Texture2D), false);

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Ping", GUILayout.Height(24f)) && current != null)
            EditorGUIUtility.PingObject(current);
        if (GUILayout.Button("Replace From PNG", GUILayout.Height(24f)))
            ReplaceSlot(slotName);
        GUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();
        GUILayout.Space(4f);
    }

    private void ReplaceSlot(string slotName)
    {
        string source = EditorUtility.OpenFilePanel("Choose PNG for " + slotName, "", "png");
        if (string.IsNullOrEmpty(source))
            return;

        if (!Directory.Exists(StyleFolder))
            Directory.CreateDirectory(StyleFolder);

        string assetPath = Path.Combine(StyleFolder, slotName + ".png");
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
        EditorUtility.DisplayDialog("Done", slotName + " was replaced successfully.", "OK");
    }

    private void PingStyleFolder()
    {
        DefaultAsset folder = AssetDatabase.LoadAssetAtPath<DefaultAsset>(StyleFolder);
        if (folder != null)
            EditorGUIUtility.PingObject(folder);
    }
}
#endif
