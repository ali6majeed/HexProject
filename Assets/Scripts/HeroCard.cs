using UnityEngine;

[CreateAssetMenu(menuName = "HEX/Heroes/Hero Card", fileName = "HeroCard_")]
public class HeroCard : ScriptableObject
{
    [Header("Identity")]
    public string heroId = "";
    public string displayName = "Hero";

    [Header("UI")]
    public Sprite portrait;
    [TextArea(2, 5)] public string description = "Deploys from the Main Base. After deployment, the same button becomes the ability button.";
    [TextArea(2, 5)] public string abilityDescription = "Shockwave: damages enemies around the hero.";

    [Header("Prefab")]
    public GameObject heroPrefab;

    [Header("Base Stats")]
    public int hp = 220;
    public int defense = 6;
    public int attack = 25;

    [Header("Movement")]
    public float moveSpeed = 2.0f;

    [Header("Combat")]
    public float aggroRange = 6.0f;
    public float attackRange = 1.0f;
    public float attackEverySeconds = 0.55f;

    [Header("Special Ability")]
    public float abilityCooldown = 12f;
    public int abilityDamage = 45;
    public float abilityRadius = 2.6f;
    public GameObject abilityVfxPrefab;
    public float abilityVfxLifeTime = 1.0f;
    public Vector3 abilityVfxLocalOffset = new Vector3(0f, 0.1f, 0f);
}
