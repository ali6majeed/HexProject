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

    [Header("Tier & Cost")]
    public UnitTier tier = UnitTier.Common;

    // Â–« Ì—»ÿ ”⁄— «·»·«ÿ… »›∆… «·ﬂ— 
    // Common = 50 / Rare = 100 / Epic = 250
    public int requiredTilePrice = 50;

    [Header("Prefabs")]
    public GameObject unitPrefab;      // «·Ã‰œÌ
    public GameObject barracksPrefab;  // «·Àﬂ‰… (‘ﬂ· Œ«’ ·Â–« «·Ã‰œÌ)

    [Header("Barracks Spawn")]
    public float spawnInterval = 2.0f;

    [Header("Unit Stats (UnitController)")]
    public int hp = 30;
    public int defense = 0;
    public int attack = 10;

    [Header("Movement")]
    public float moveSpeed = 2.2f;

    [Header("Combat")]
    public float aggroRange = 4.5f;
    public float attackRange = 0.9f;
    public float attackEverySeconds = 0.6f;
}