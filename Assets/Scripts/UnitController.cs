using UnityEngine;

[RequireComponent(typeof(CombatHealth))]
public class UnitController : MonoBehaviour
{
    [Header("Stats")]
    public int attack = 10;
    public int defense = 0;
    public int hp = 30;

    [Header("Movement")]
    public float moveSpeed = 2.2f;
    public float lifeTime = 30f;

    [Header("Combat")]
    public float aggroRange = 4.5f;         // íÈÍË Úä ÃŞÑÈ åÏİ ÏÇÎáåÇ
    public float attackRange = 0.9f;        // ãÏì ÇáÖÑÈÉ (Melee)
    public float attackEverySeconds = 0.6f; // ÓÑÚÉ ÇáÖÑÈ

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
        // ØÈŞ ÇáÓÊÇÊ Úáì CombatHealth
        myHealth.maxHP = hp;
        myHealth.defense = defense;
        myHealth.ResetHP();

        // åÏİ äåÇÆí: MainBase ÇáÎÕã (ÅĞÇ ãÇ İíå ÃåÏÇİ ŞÑíÈÉ)
        string enemyBaseName = (myHealth.ownerTeam == Team.A) ? "MainBase_B" : "MainBase_A";
        var baseObj = GameObject.Find(enemyBaseName);
        if (baseObj != null) enemyMainBase = baseObj.transform;

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (myHealth.IsDead) return;

        // 1) ÇãÓß åÏİ
        if (currentTarget == null || currentTarget.IsDead)
            currentTarget = FindNearestEnemyTargetWithinAggro();

        // 2) ÅĞÇ ãÇ İíå åÏİ ŞÑíÈ -> ÇÊÌå ááÜMainBase
        if (currentTarget == null)
        {
            MoveTowardsEnemyMainBase();
            return;
        }

        // 3) ÅĞÇ İíå åÏİ -> ÇŞÊÑÈ æÇÖÑÈ
        float dist = Vector3.Distance(transform.position, currentTarget.transform.position);

        if (dist > aggroRange)
        {
            // ÎÑÌ ãä äØÇŞ ÇáÇåÊãÇã -> ÑÌøÚ ááÜMainBase
            currentTarget = null;
            MoveTowardsEnemyMainBase();
            return;
        }

        if (dist > attackRange)
        {
            MoveTowards(currentTarget.transform.position);
            return;
        }

        // ÏÇÎá ãÏì ÇáÖÑÈ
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

        // ÈÓíØ ÇáÂä (æÈÚÏíä äØæÑå Layers/Pooling)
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
        targetPos.y = transform.position.y; // ËÈøÊ ÇáÇÑÊİÇÚ
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
    }

    public void SetTeam(Team t)
    {
        myHealth.ownerTeam = t;
    }
}