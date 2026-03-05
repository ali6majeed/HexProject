using UnityEngine;

public static class HexUnitProgressStore
{
    // ÇáÂä ãÌÑÏ ÊÎÒíä ÈÓíØ (Placeholder) áíä äÓæí äÙÇã ÇáßÑæÊ/ÇáÕäÇÏíÞ ÝÚáíðÇ
    public const int MaxLevel = 20;
    private const string Prefix = "HEX_UNIT_";

    public static int GetLevel(string cardId, int defaultLevel = 1)
    {
        if (string.IsNullOrWhiteSpace(cardId)) return defaultLevel;
        int v = PlayerPrefs.GetInt(Prefix + cardId + "_LVL", defaultLevel);
        return Mathf.Clamp(v, 1, MaxLevel);
    }

    public static int GetShards(string cardId)
    {
        if (string.IsNullOrWhiteSpace(cardId)) return 0;
        return Mathf.Max(0, PlayerPrefs.GetInt(Prefix + cardId + "_SHARDS", 0));
    }

    // ãËÇá ÈÓíØ: ÇÍÊíÇÌ ÇáÔÙÇíÇ íÒíÏ ãÚ ÇáãÓÊæì
    public static int ShardsNeededForNextLevel(int currentLevel)
    {
        currentLevel = Mathf.Clamp(currentLevel, 1, MaxLevel);
        if (currentLevel >= MaxLevel) return 0;
        return 5 + (currentLevel * 5); // 10,15,20...
    }

    public static void SetLevel(string cardId, int level)
    {
        if (string.IsNullOrWhiteSpace(cardId)) return;
        level = Mathf.Clamp(level, 1, MaxLevel);
        PlayerPrefs.SetInt(Prefix + cardId + "_LVL", level);
        PlayerPrefs.Save();
    }

    public static void SetShards(string cardId, int shards)
    {
        if (string.IsNullOrWhiteSpace(cardId)) return;
        shards = Mathf.Max(0, shards);
        PlayerPrefs.SetInt(Prefix + cardId + "_SHARDS", shards);
        PlayerPrefs.Save();
    }
}