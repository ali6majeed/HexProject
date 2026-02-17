using UnityEngine;

[RequireComponent(typeof(CombatHealth))]
public class BarracksBuilding : MonoBehaviour
{
    [Header("Team")]
    public Team ownerTeam = Team.None;

    [Header("Building Stats")]
    public int buildingHP = 160;
    public int buildingDefense = 3;

    [Header("Spawn")]
    public GameObject unitPrefab;           // Õÿ Â‰« prefab «·Ã‰œÌ Õﬁ Â«·Àﬂ‰…
    public float spawnEverySeconds = 3f;
    public int maxAliveUnits = 15;

    [Header("Unit Stats (applied on spawn)")]
    public int unitHP = 30;
    public int unitAttack = 10;
    public int unitDefense = 0;
    public float unitMoveSpeed = 2.2f;

    private float timer;
    private CombatHealth health;

    private void Awake()
    {
        health = GetComponent<CombatHealth>();
    }

    private void Start()
    {
        // ÿ»ﬁ ” «  «·„»‰Ï
        health.ownerTeam = ownerTeam;
        health.maxHP = buildingHP;
        health.defense = buildingDefense;
        health.ResetHP();
    }

    private void Update()
    {
        if (unitPrefab == null) return;

        timer += Time.deltaTime;
        if (timer < spawnEverySeconds) return;
        timer = 0f;

        if (CountAliveMyUnits() >= maxAliveUnits) return;

        SpawnUnit();
    }

    private int CountAliveMyUnits()
    {
        int count = 0;
        UnitController[] all = Object.FindObjectsByType<UnitController>(FindObjectsSortMode.None);
        for (int i = 0; i < all.Length; i++)
        {
            var h = all[i].GetComponent<CombatHealth>();
            if (h != null && h.ownerTeam == ownerTeam) count++;
        }
        return count;
    }

    private void SpawnUnit()
    {
        Vector3 pos = transform.position + new Vector3(0f, 0.15f, -0.35f);
        GameObject go = Instantiate(unitPrefab, pos, Quaternion.identity);

        //  √ﬂœ ≈‰Â ⁄‰œÂ CombatHealth + UnitController
        var ch = go.GetComponent<CombatHealth>();
        if (ch == null) ch = go.AddComponent<CombatHealth>();
        ch.ownerTeam = ownerTeam;

        var uc = go.GetComponent<UnitController>();
        if (uc == null) uc = go.AddComponent<UnitController>();

        uc.hp = unitHP;
        uc.attack = unitAttack;
        uc.defense = unitDefense;
        uc.moveSpeed = unitMoveSpeed;

        uc.SetTeam(ownerTeam);
    }
}