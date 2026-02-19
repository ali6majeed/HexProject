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

    [Header("Normal Building Prefabs (100 fallback etc.)")]
    public GameObject buildingPrefabA;
    public GameObject buildingPrefabB;

    [Header("COMMON Barracks Deck (Price 50) - pick random on build")]
    public GameObject[] commonBarracksPrefabsA;
    public GameObject[] commonBarracksPrefabsB;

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
        GameObject[] pool = null;
        if (team == Team.A) pool = commonBarracksPrefabsA;
        else if (team == Team.B) pool = commonBarracksPrefabsB;

        if (pool == null || pool.Length == 0) return null;
        int idx = Random.Range(0, pool.Length);
        return pool[idx];
    }
}