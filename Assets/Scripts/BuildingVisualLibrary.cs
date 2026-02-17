using UnityEngine;

public class BuildingVisualLibrary : MonoBehaviour
{
    public static BuildingVisualLibrary Instance { get; private set; }

    [Header("Main Base Prefabs")]
    public GameObject mainBasePrefabA;
    public GameObject mainBasePrefabB;

    [Header("Normal Building Prefabs")]
    public GameObject buildingPrefabA;
    public GameObject buildingPrefabB;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        // ·«  ”ÊÌ DontDestroyOnLoad «·¬‰° ·√‰‰« »BattleScene Õ«·Ì«
        // DontDestroyOnLoad(gameObject);
    }

    public GameObject GetPrefab(Team team, bool isMainBase)
    {
        if (isMainBase)
        {
            if (team == Team.A) return mainBasePrefabA;
            if (team == Team.B) return mainBasePrefabB;
            return null;
        }
        else
        {
            if (team == Team.A) return buildingPrefabA;
            if (team == Team.B) return buildingPrefabB;
            return null;
        }
    }
}