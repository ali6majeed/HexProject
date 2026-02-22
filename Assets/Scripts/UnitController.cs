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

    [Header("Facing")]
    [Tooltip("Rotation speed when turning to face the target")]
    public float turnSpeed = 12f;

    [Tooltip("If your model faces the wrong way, set this to 180 (or -180)")]
    public float modelYawOffset = 0f; // جرّب 180 إذا يطلع بظهره

    [Header("Combat")]
    public float aggroRange = 4.5f;
    public float attackRange = 0.9f;
    public float attackEverySeconds = 0.6f;

    private CombatHealth myHealth;
    private CombatHealth currentTarget;
    private Transform enemyMainBase;
    private float attackTimer;

    private UnitAnimationDriver animDriver;

    private void Awake()
    {
        myHealth = GetComponent<CombatHealth>();
        animDriver = GetComponent<UnitAnimationDriver>();
    }

    private void Start()
    {
        myHealth.maxHP = hp;
        myHealth.defense = defense;
        myHealth.ResetHP();

        string enemyBaseName = (myHealth.ownerTeam == Team.A) ? "MainBase_B" : "MainBase_A";
        var baseObj = GameObject.Find(enemyBaseName);
        if (baseObj != null) enemyMainBase = baseObj.transform;

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (myHealth.IsDead) return;

        // 1) التقط هدف قريب
        if (currentTarget == null || currentTarget.IsDead)
            currentTarget = FindNearestEnemyTargetWithinAggro();

        // 2) إذا ما فيه هدف: امشِ للـMainBase
        if (currentTarget == null)
        {
            MoveTowardsEnemyMainBase();
            return;
        }

        float dist = Vector3.Distance(transform.position, currentTarget.transform.position);

        // إذا ابتعد الهدف عن نطاق الاهتمام
        if (dist > aggroRange)
        {
            currentTarget = null;
            MoveTowardsEnemyMainBase();
            return;
        }

        // اقترب من الهدف
        if (dist > attackRange)
        {
            MoveTowards(currentTarget.transform.position);
            return;
        }

        // داخل مدى الضربة: لا تتحرك، فقط اضرب كل مدة
        attackTimer += Time.deltaTime;
        if (attackTimer >= attackEverySeconds)
        {
            attackTimer = 0f;

            // شغل أنميشن الهجوم فقط وقت الضربة
            if (animDriver != null)
                animDriver.PlayAttack();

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
        // ثبّت الارتفاع
        targetPos.y = transform.position.y;

        Vector3 dir = targetPos - transform.position;

        // لفّ الوجه باتجاه الحركة
        if (dir.sqrMagnitude > 0.0001f)
        {
            Quaternion look = Quaternion.LookRotation(dir.normalized, Vector3.up);
            look *= Quaternion.Euler(0f, modelYawOffset, 0f); // استخدم 180 إذا طالع بالعكس

            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
        }

        // الحركة
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
    }

    public void SetTeam(Team t)
    {
        myHealth.ownerTeam = t;
    }
}