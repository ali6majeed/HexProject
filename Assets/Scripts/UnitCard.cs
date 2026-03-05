using UnityEngine;

public enum UnitTier
{
    Common = 0,
    Rare = 1,
    Epic = 2
}

[CreateAssetMenu(menuName = "HEX/Cards/Unit Card", fileName = "UnitCard_")]
public class UnitCard : ScriptableObject
{
    [Header("Identity")]
    public string cardId = "unit_001";
    public string displayName = "Unit";

    [Header("UI")]
    public Sprite icon;

    [Header("Tier & Cost")]
    public UnitTier tier = UnitTier.Common;

    // Common = 50 / Rare = 100 / Epic = 250
    public int requiredTilePrice = 50;

    [Header("Prefabs")]
    public GameObject unitPrefab;
    public GameObject barracksPrefab;

    [Header("Barracks Spawn")]
    public float spawnInterval = 2.0f;

    [Header("Base Unit Stats (Level 1)")]
    public int hp = 30;
    public int defense = 0;
    public int attack = 10;

    [Header("Movement")]
    public float moveSpeed = 2.2f;

    [Header("Combat")]
    public float aggroRange = 4.5f;
    public float attackRange = 0.9f;
    public float attackEverySeconds = 0.6f;

    // ----------------------------
    // Progression / Upgrade
    // ----------------------------
    [Header("Progression")]
    [Range(1, 50)] public int maxLevel = 20;

    [Tooltip("Increase per level in percent. Example: 6 = +6% each level.")]
    [Range(0f, 50f)] public float attackPercentPerLevel = 6f;
    [Range(0f, 50f)] public float defensePercentPerLevel = 5f;
    [Range(0f, 50f)] public float hpPercentPerLevel = 8f;

    [Header("Upgrade Cost (Gold)")]
    public int goldCostBase = 50;
    [Tooltip("1.18 means cost grows 18% each level.")]
    public float goldCostGrowth = 1.18f;

    [Header("Upgrade Cost (Shards) - Optional")]
    public bool requireShards = false;
    public int shardsCostBase = 5;
    public int shardsCostStep = 5;

    [Header("Unlock - Optional")]
    public bool startsUnlocked = true;
    public int unlockShardsRequired = 0;

    public int ClampLevel(int level) => Mathf.Clamp(level, 1, Mathf.Max(1, maxLevel));

    private int ScaleInt(int baseValue, float pctPerLevel, int level)
    {
        level = ClampLevel(level);
        if (level <= 1) return baseValue;

        float mul = Mathf.Pow(1f + (pctPerLevel / 100f), level - 1);
        return Mathf.Max(0, Mathf.RoundToInt(baseValue * mul));
    }

    public int GetAttackAtLevel(int level) => ScaleInt(attack, attackPercentPerLevel, level);
    public int GetDefenseAtLevel(int level) => ScaleInt(defense, defensePercentPerLevel, level);
    public int GetHpAtLevel(int level) => ScaleInt(hp, hpPercentPerLevel, level);

    /// <summary>Cost to upgrade from currentLevel -> currentLevel+1</summary>
    public int GetUpgradeGoldCost(int currentLevel)
    {
        currentLevel = ClampLevel(currentLevel);
        if (currentLevel >= maxLevel) return 0;

        float cost = goldCostBase * Mathf.Pow(Mathf.Max(1.01f, goldCostGrowth), currentLevel - 1);
        return Mathf.Max(0, Mathf.RoundToInt(cost));
    }

    public int GetUpgradeShardsCost(int currentLevel)
    {
        currentLevel = ClampLevel(currentLevel);
        if (currentLevel >= maxLevel) return 0;

        // linear: base + step*(level-1)
        return Mathf.Max(0, shardsCostBase + shardsCostStep * (currentLevel - 1));
    }
}