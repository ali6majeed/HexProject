using UnityEngine;

public static class BattleTopHUDSettingsProvider
{
    public const string DefaultsAssetPath = "Assets/HEXBattleUIRoyal/Resources/BattleTopHUDDefaults.asset";
    public const string DefaultsResourcesPath = "BattleTopHUDDefaults";

    public static BattleTopHUDSettingsData LoadRuntimeSettings()
    {
        BattleTopHUDSceneConfig sceneConfig = Object.FindFirstObjectByType<BattleTopHUDSceneConfig>();
        if (sceneConfig != null)
            return sceneConfig.GetRuntimeCopy();

        BattleTopHUDDefaultsAsset defaults = Resources.Load<BattleTopHUDDefaultsAsset>(DefaultsResourcesPath);
        if (defaults != null)
            return defaults.GetRuntimeCopy();

        return BattleTopHUDSettingsData.CreateDefault();
    }
}
