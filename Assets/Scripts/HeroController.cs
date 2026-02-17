using UnityEngine;

[RequireComponent(typeof(CombatHealth))]
public class HeroController : MonoBehaviour
{
    [Header("Hero Stats")]
    public int attack = 25;
    public int defense = 6;
    public int hp = 220;

    [Header("Movement")]
    public float moveSpeed = 2.0f;

    [Header("Combat")]
    public float aggroRange = 6.0f;
    public float attackRange = 1.0f;
    public float attackEverySeconds = 0.55f;

    private CombatHealth myHealth;
    private CombatHealth currentTarget;
    private Transform enemyMainBase;
    private float attackTimer;

    private void Awake()
    {
        myHealth = GetComponent<CombatHealth>();
    }

    private void Start()
    {
        myHealth.maxHP = hp;
        myHealth.defense = defense;
        myHealth.ResetHP();

        string enemyBaseName = (myHealth.ownerTeam == Team.A) ? "MainBase_B" : "MainBase_A";
        var baseObj = GameObject.Find(enemyBaseName);
        if (baseObj != null) enemyMainBase = baseObj.transform;
    }

    private void Update()
    {
        if (myHealth.IsDead) return;

        if (currentTarget == null || currentTarget.IsDead)
            currentTarget = FindNearestEnemyTargetWithinAggro();

        if (currentTarget == null)
        {
            MoveTowardsEnemyMainBase();
            return;
        }

        float dist = Vector3.Distance(transform.position, currentTarget.transform.position);

        if (dist > aggroRange)
        {
            currentTarget = null;
            MoveTowardsEnemyMainBase();
            return;
        }

        if (dist > attackRange)
        {
            MoveTowards(currentTarget.transform.position);
            return;
        }

        attackTimer += Time.deltaTime;
        if (attackTimer >= attackEverySeconds)
        {
            attackTimer = 0f;
            currentTarget.TakeDamage(attack);
        }
    }

    private CombatHealth FindNearestEnemyTargetWithinAggro()
    {
        CombatHealth best = null;
        float bestDist = float.MaxValue;
        Vector3 p = transform.position;

        CombatHealth[] all = Object.FindObjectsByType<CombatHealth>(FindObjectsSortMode.None);
        for (int i = 0; i < all.Length; i++)
        {
            CombatHealth h = all[i];
            if (h == null || h.IsDead) continue;
            if (h == myHealth) continue;
            if (h.ownerTeam == myHealth.ownerTeam) continue;

            float d = Vector3.Distance(p, h.transform.position);
            if (d > aggroRange) continue;

            if (d < bestDist)
            {
                bestDist = d;
                best = h;
            }
        }
        return best;
    }

    private void MoveTowardsEnemyMainBase()
    {
        if (enemyMainBase == null) return;
        MoveTowards(enemyMainBase.position);
    }

    private void MoveTowards(Vector3 targetPos)
    {
        targetPos.y = transform.position.y;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
    }

    public void SetTeam(Team t)
    {
        myHealth.ownerTeam = t;
    }
}