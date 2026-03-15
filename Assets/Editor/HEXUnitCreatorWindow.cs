#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public class HEXUnitCreatorWindow : EditorWindow
{
    private enum ToolAttackType
    {
        Melee,
        Ranged,
        Magic
    }

    private string unitName = "Goblin";
    private GameObject baseTemplatePrefab;
    private GameObject characterModelPrefab;
    private RuntimeAnimatorController animatorController;

    private UnitTier tier = UnitTier.Common;
    private ToolAttackType attackType = ToolAttackType.Melee;

    private bool disableOldVisuals = true;
    private bool resetLocalTransform = true;
    private Vector3 modelLocalPosition = Vector3.zero;
    private Vector3 modelLocalRotation = Vector3.zero;
    private Vector3 modelLocalScale = Vector3.one;
    private float modelYawOffset = 0f;

    private string unitSaveFolder = "Assets/Prefabs/Units/Generated";

    private bool createOrUpdateCard = false;
    private bool updateExistingCard = false;
    private UnitCard existingCard;
    private string cardId = "";
    private string displayName = "";
    private Sprite cardIcon;
    private GameObject barracksPrefab;
    private float spawnInterval = 2f;
    private string cardSaveFolder = "Assets/Data/Cards/Generated";

    private Vector2 scroll;

    [MenuItem("Tools/HEX/Unit Creator")]
    public static void Open()
    {
        HEXUnitCreatorWindow window = GetWindow<HEXUnitCreatorWindow>("HEX Unit Creator");
        window.minSize = new Vector2(420f, 620f);
        window.Show();
    }

    private void OnGUI()
    {
        scroll = EditorGUILayout.BeginScrollView(scroll);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("HEX Unit Creator", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "This tool creates a new working unit prefab from a tested template. " +
            "In your current project, Magic is not a third attack mode in UnitController; it is treated as Ranged and should use a ranged/magic template.",
            MessageType.Info);

        DrawBasicInfo();
        DrawVisualSetup();
        DrawTypeSetup();
        DrawCardSetup();
        DrawOutputSetup();
        DrawCreateButton();

        EditorGUILayout.EndScrollView();
    }

    private void DrawBasicInfo()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("1) Basic Info", EditorStyles.boldLabel);

        unitName = EditorGUILayout.TextField("Unit Name", unitName);
        baseTemplatePrefab = (GameObject)EditorGUILayout.ObjectField("Base Template Prefab", baseTemplatePrefab, typeof(GameObject), false);
        characterModelPrefab = (GameObject)EditorGUILayout.ObjectField("Character Model Prefab", characterModelPrefab, typeof(GameObject), false);
        animatorController = (RuntimeAnimatorController)EditorGUILayout.ObjectField("Animator Controller (optional)", animatorController, typeof(RuntimeAnimatorController), false);
    }

    private void DrawVisualSetup()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("2) Visual Setup", EditorStyles.boldLabel);

        disableOldVisuals = EditorGUILayout.Toggle("Disable Old Visuals", disableOldVisuals);
        resetLocalTransform = EditorGUILayout.Toggle("Reset Local Transform", resetLocalTransform);
        modelLocalPosition = EditorGUILayout.Vector3Field("Model Local Position", modelLocalPosition);
        modelLocalRotation = EditorGUILayout.Vector3Field("Model Local Rotation", modelLocalRotation);
        modelLocalScale = EditorGUILayout.Vector3Field("Model Local Scale", modelLocalScale);
        modelYawOffset = EditorGUILayout.FloatField("Model Yaw Offset", modelYawOffset);
    }

    private void DrawTypeSetup()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("3) Unit Type", EditorStyles.boldLabel);

        tier = (UnitTier)EditorGUILayout.EnumPopup("Tier", tier);
        attackType = (ToolAttackType)EditorGUILayout.EnumPopup("Attack Type", attackType);

        if (attackType == ToolAttackType.Magic)
        {
            EditorGUILayout.HelpBox(
                "Magic will be written to UnitController as Ranged, because your current UnitController only supports Melee and Ranged.",
                MessageType.Warning);
        }
    }

    private void DrawCardSetup()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("4) Unit Card (Optional)", EditorStyles.boldLabel);

        createOrUpdateCard = EditorGUILayout.Toggle("Create / Update UnitCard", createOrUpdateCard);
        if (!createOrUpdateCard) return;

        updateExistingCard = EditorGUILayout.Toggle("Update Existing Card", updateExistingCard);
        if (updateExistingCard)
        {
            existingCard = (UnitCard)EditorGUILayout.ObjectField("Existing Card", existingCard, typeof(UnitCard), false);
        }

        cardId = EditorGUILayout.TextField("Card ID", cardId);
        displayName = EditorGUILayout.TextField("Display Name", displayName);
        cardIcon = (Sprite)EditorGUILayout.ObjectField("Card Icon", cardIcon, typeof(Sprite), false);
        barracksPrefab = (GameObject)EditorGUILayout.ObjectField("Barracks Prefab", barracksPrefab, typeof(GameObject), false);
        spawnInterval = EditorGUILayout.FloatField("Spawn Interval", spawnInterval);
        cardSaveFolder = EditorGUILayout.TextField("Card Save Folder", cardSaveFolder);
    }

    private void DrawOutputSetup()
    {
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("5) Output", EditorStyles.boldLabel);
        unitSaveFolder = EditorGUILayout.TextField("Unit Save Folder", unitSaveFolder);
    }

    private void DrawCreateButton()
    {
        EditorGUILayout.Space();

        GUI.enabled = baseTemplatePrefab != null && characterModelPrefab != null && !string.IsNullOrWhiteSpace(unitName);

        if (GUILayout.Button("Create Unit Prefab", GUILayout.Height(36)))
        {
            CreateUnitPrefab();
        }

        GUI.enabled = true;
    }

    private void CreateUnitPrefab()
    {
        string safeUnitName = SanitizeName(unitName);
        string prefabName = $"Unit_{tier}_{safeUnitName}";

        string templatePath = AssetDatabase.GetAssetPath(baseTemplatePrefab);
        if (string.IsNullOrEmpty(templatePath))
        {
            EditorUtility.DisplayDialog("HEX Unit Creator", "Base Template Prefab is not a valid prefab asset.", "OK");
            return;
        }

        string modelPath = AssetDatabase.GetAssetPath(characterModelPrefab);
        if (string.IsNullOrEmpty(modelPath))
        {
            EditorUtility.DisplayDialog("HEX Unit Creator", "Character Model Prefab is not a valid prefab asset.", "OK");
            return;
        }

        EnsureFolder(unitSaveFolder);
        if (createOrUpdateCard && !updateExistingCard)
            EnsureFolder(cardSaveFolder);

        GameObject root = PrefabUtility.LoadPrefabContents(templatePath);

        try
        {
            root.name = prefabName;

            Transform visualRoot = FindChildRecursive(root.transform, "Visual");
            if (visualRoot == null)
            {
                throw new System.Exception("Could not find a child named 'Visual' inside the template prefab.");
            }

            UnitAnimationDriver animDriver = root.GetComponent<UnitAnimationDriver>();
            RuntimeAnimatorController controllerToUse = animatorController;

            if (controllerToUse == null && animDriver != null && animDriver.animator != null)
                controllerToUse = animDriver.animator.runtimeAnimatorController;

            if (disableOldVisuals)
            {
                for (int i = 0; i < visualRoot.childCount; i++)
                    visualRoot.GetChild(i).gameObject.SetActive(false);
            }

            GameObject modelInstance = PrefabUtility.InstantiatePrefab(characterModelPrefab, root.scene) as GameObject;
            if (modelInstance == null)
                modelInstance = Instantiate(characterModelPrefab);

            modelInstance.name = characterModelPrefab.name;
            modelInstance.transform.SetParent(visualRoot, false);

            if (resetLocalTransform)
            {
                modelInstance.transform.localPosition = modelLocalPosition;
                modelInstance.transform.localRotation = Quaternion.Euler(modelLocalRotation);
            }

            modelInstance.transform.localScale = modelLocalScale;

            Animator newAnimator = modelInstance.GetComponentInChildren<Animator>(true);
            if (newAnimator == null)
            {
                throw new System.Exception("The selected Character Model Prefab does not contain an Animator.");
            }

            if (controllerToUse != null)
                newAnimator.runtimeAnimatorController = controllerToUse;

            newAnimator.applyRootMotion = false;

            if (animDriver != null)
                animDriver.animator = newAnimator;

            UnitController unitController = root.GetComponent<UnitController>();
            if (unitController != null)
            {
                unitController.attackMode = attackType == ToolAttackType.Melee
                    ? UnitController.AttackMode.Melee
                    : UnitController.AttackMode.Ranged;

                unitController.modelYawOffset = modelYawOffset;
            }

            string prefabPath = AssetDatabase.GenerateUniqueAssetPath(Path.Combine(unitSaveFolder, prefabName + ".prefab").Replace("\\", "/"));
            GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);

            UnitCard savedOrUpdatedCard = null;
            if (createOrUpdateCard)
                savedOrUpdatedCard = CreateOrUpdateUnitCard(savedPrefab, safeUnitName);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorGUIUtility.PingObject(savedOrUpdatedCard != null ? (Object)savedOrUpdatedCard : savedPrefab);
            Selection.activeObject = savedOrUpdatedCard != null ? (Object)savedOrUpdatedCard : savedPrefab;

            string successMessage = $"Created unit prefab:\n{prefabPath}";
            if (savedOrUpdatedCard != null)
                successMessage += $"\n\nUnitCard ready: {savedOrUpdatedCard.name}";

            if (attackType == ToolAttackType.Magic && unitController != null && unitController.spellPrefab == null)
            {
                successMessage += "\n\nNote: You chose Magic, but spellPrefab on the template is empty. Fill it on the new prefab if this unit should really cast spells.";
            }

            EditorUtility.DisplayDialog("HEX Unit Creator", successMessage, "OK");
        }
        catch (System.Exception ex)
        {
            Debug.LogException(ex);
            EditorUtility.DisplayDialog("HEX Unit Creator", "Failed:\n" + ex.Message, "OK");
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private UnitCard CreateOrUpdateUnitCard(GameObject unitPrefab, string safeUnitName)
    {
        UnitCard card;
        bool isUpdating = updateExistingCard && existingCard != null;

        if (isUpdating)
        {
            card = existingCard;
        }
        else
        {
            card = ScriptableObject.CreateInstance<UnitCard>();
            string cardAssetName = $"Card_{tier}_{safeUnitName}.asset";
            string cardPath = AssetDatabase.GenerateUniqueAssetPath(Path.Combine(cardSaveFolder, cardAssetName).Replace("\\", "/"));
            AssetDatabase.CreateAsset(card, cardPath);
        }

        string finalCardId = string.IsNullOrWhiteSpace(cardId) ? BuildDefaultCardId(safeUnitName, tier) : cardId.Trim();
        string finalDisplayName = string.IsNullOrWhiteSpace(displayName) ? unitName.Trim() : displayName.Trim();

        card.cardId = finalCardId;
        card.displayName = finalDisplayName;
        card.icon = cardIcon;
        card.tier = tier;
        card.requiredTilePrice = GetTilePriceFromTier(tier);
        card.unitPrefab = unitPrefab;
        card.barracksPrefab = barracksPrefab;
        card.spawnInterval = Mathf.Max(0.1f, spawnInterval);

        UnitController unitController = unitPrefab != null ? unitPrefab.GetComponent<UnitController>() : null;
        if (unitController != null)
        {
            card.hp = unitController.hp;
            card.defense = unitController.defense;
            card.attack = unitController.attack;
            card.moveSpeed = unitController.moveSpeed;
            card.aggroRange = unitController.aggroRange;
            card.attackRange = unitController.attackRange;
            card.attackEverySeconds = unitController.attackEverySeconds;
        }

        EditorUtility.SetDirty(card);
        return card;
    }

    private static int GetTilePriceFromTier(UnitTier unitTier)
    {
        switch (unitTier)
        {
            case UnitTier.Common:
                return 50;
            case UnitTier.Rare:
                return 100;
            case UnitTier.Epic:
                return 250;
            default:
                return 50;
        }
    }

    private static string BuildDefaultCardId(string safeUnitName, UnitTier unitTier)
    {
        return $"{unitTier.ToString().ToLowerInvariant()}_{safeUnitName.ToLowerInvariant()}";
    }

    private static Transform FindChildRecursive(Transform parent, string childName)
    {
        if (parent.name == childName)
            return parent;

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            Transform found = FindChildRecursive(child, childName);
            if (found != null)
                return found;
        }

        return null;
    }

    private static string SanitizeName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "NewUnit";

        string clean = value.Trim();
        foreach (char c in Path.GetInvalidFileNameChars())
            clean = clean.Replace(c.ToString(), "");

        clean = clean.Replace(" ", "_");
        return string.IsNullOrWhiteSpace(clean) ? "NewUnit" : clean;
    }

    private static void EnsureFolder(string folderPath)
    {
        folderPath = folderPath.Replace("\\", "/");

        if (AssetDatabase.IsValidFolder(folderPath))
            return;

        string[] parts = folderPath.Split('/');
        if (parts.Length == 0 || parts[0] != "Assets")
            throw new System.Exception("Folder path must start with 'Assets'.");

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
