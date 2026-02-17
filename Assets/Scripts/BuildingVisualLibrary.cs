using UnityEngine;

public class BuildingVisualLibrary : MonoBehaviour
{
    public static BuildingVisualLibrary Instance { get; private set; }

    [Header("Main Base Prefabs")]
    public GameObject mainBasePrefabA;
    public GameObject mainBasePrefabB;

    [Header("Normal Building Prefabs (25 / 100)")]
    public GameObject buildingPrefabA;
    public GameObject buildingPrefabB;

    [Header("COMMON Barracks Deck (Price 50) - pick random on build")]
    public GameObject[] commonBarracksPrefabsA; // ÷⁄ 3 Àﬂ‰«  Â‰«
    public GameObject[] commonBarracksPrefabsB; // ÷⁄ 3 Àﬂ‰«  Â‰«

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