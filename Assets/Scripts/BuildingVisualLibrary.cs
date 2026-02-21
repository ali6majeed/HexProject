using UnityEngine;

public class BuildingVisualLibrary : MonoBehaviour
{
    public static BuildingVisualLibrary Instance { get; private set; }

    [Header("Main Base Prefabs")]
    public GameObject mainBasePrefabA;
    public GameObject mainBasePrefabB;

    [Header("Gold Mine Prefabs (Price 25)")]
    public GameObject goldMinePrefabA;
    public GameObject goldMinePrefabB;

    [Header("Normal Building Prefabs (fallback)")]
    public GameObject buildingPrefabA;
    public GameObject buildingPrefabB;

    [Header("COMMON Barracks Deck (Price 50) - pick random on build")]
    public GameObject[] commonBarracksPrefabsA;
    public GameObject[] commonBarracksPrefabsB;

    [Header("RARE Barracks Deck (Price 100) - optional")]
    public GameObject[] rareBarracksPrefabsA;
    public GameObject[] rareBarracksPrefabsB;

    [Header("EPIC Barracks Deck (Price 250) - optional")]
    public GameObject[] epicBarracksPrefabsA;
    public GameObject[] epicBarracksPrefabsB;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public GameObject GetMainBase(Team team)
    {
        if (team == Team.A) return mainBasePrefabA;
        if (team == Team.B) return mainBasePrefabB;
        return null;
    }

    public GameObject GetGoldMine(Team team)
    {
        if (team == Team.A) return goldMinePrefabA;
        if (team == Team.B) return goldMinePrefabB;
        return null;
    }

    public GameObject GetNormalBuilding(Team team)
    {
        if (team == Team.A) return buildingPrefabA;
        if (team == Team.B) return buildingPrefabB;
        return null;
    }

    public GameObject GetRandomCommonBarracks50(Team team)
    {
        return GetRandomFromPool(team, commonBarracksPrefabsA, commonBarracksPrefabsB);
    }

    public GameObject GetRandomRareBarracks100(Team team)
    {
        // ·Ê „« —»ÿ  Rare pools° ‰Œ·ÌÂ«  —Ã⁄ common (⁄‘«‰ „« Ì’Ì— null)
        var p = GetRandomFromPool(team, rareBarracksPrefabsA, rareBarracksPrefabsB);
        return p != null ? p : GetRandomCommonBarracks50(team);
    }

    public GameObject GetRandomEpicBarracks250(Team team)
    {
        // ·Ê „« —»ÿ  Epic pools° ‰Œ·ÌÂ«  —Ã⁄ common
        var p = GetRandomFromPool(team, epicBarracksPrefabsA, epicBarracksPrefabsB);
        return p != null ? p : GetRandomCommonBarracks50(team);
    }

    private GameObject GetRandomFromPool(Team team, GameObject[] poolA, GameObject[] poolB)
    {
        GameObject[] pool = null;
        if (team == Team.A) pool = poolA;
        else if (team == Team.B) pool = poolB;

        if (pool == null || pool.Length == 0) return null;
        int idx = Random.Range(0, pool.Length);
        return pool[idx];
    }
}