using UnityEngine;

public class BattleTopHUDDefaultsAsset : ScriptableObject
{
    public BattleTopHUDSettingsData settings = BattleTopHUDSettingsData.CreateDefault();

    public BattleTopHUDSettingsData GetRuntimeCopy()
    {
        if (settings == null)
            settings = BattleTopHUDSettingsData.CreateDefault();
        BattleTopHUDSettingsData copy = settings.Clone();
        copy.Sanitize();
        return copy;
    }
}
