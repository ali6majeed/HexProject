using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CombatHealth))]
public class UnitController : MonoBehaviour
{
    public enum AttackMode { Melee, Ranged }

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

    [Header("Attack Type")]
    public AttackMode attackMode = AttackMode.Melee;

    [Header("Ranged (Spell)")]
    public SpellProjectile spellPrefab;     // Assign prefab here (for Amy)
    public Transform spellSpawnPoint;       // Optional (hand point)
    public float spellSpeed = 10f;
    public float spellLifeTime = 2.5f;
    public float spellHitDistance = 0.2f;
    public float spellAimHeight = 0.9f;

    [Tooltip("Delay to match the cast animation moment")]
    public float castDelay = 0.15f;

    [Tooltip("0 = single target, >0 = AOE radius")]
    public float spellAoeRadius = 0f;

    private CombatHealth myHealth;
    private CombatHealth currentTarget;
    private Transform enemyMainBase;
    private float attackTimer;
    private bool isCasting;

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

        // خلّ الوجه دايمًا على الهدف أثناء القتال (حتى لو واقف)
        FaceTowards(currentTarget.transform.position);

        // اقترب من الهدف
        if (dist > attackRange)
        {
            MoveTowards(currentTarget.transform.position);
            return;
        }

        // داخل مدى الهجوم/الكاست
        attackTimer += Time.deltaTime;
        if (attackTimer >= attackEverySeconds && !isCasting)
        {
            attackTimer = 0f;

            // شغل أنميشن الهجوم
            if (animDriver != null)
                animDriver.PlayAttack();

            if (attackMode == AttackMode.Melee)
            {
                currentTarget.TakeDamage(attack);
            }
            else
            {
                StartCoroutine(CastSpell());
            }
        }
    }

    private IEnumerator CastSpell()
    {
        isCasting = true;

        if (castDelay > 0f)
            yield return new WaitForSeconds(castDelay);

        if (myHealth == null || myHealth.IsDead)
        {
            isCasting = false;
            yield break;
        }

        if (currentTarget == null || currentTarget.IsDead)
        {
            isCasting = false;
            yield break;
        }

        // لو ما ربطت prefab للحين، نخليه يضرب instant عشان ما يخرب
        if (spellPrefab == null)
        {
            currentTarget.TakeDamage(attack);
            isCasting = false;
            yield break;
        }

        Vector3 spawnPos = (spellSpawnPoint != null)
            ? spellSpawnPoint.position
            : (transform.position + Vector3.up * 1.1f);

        SpellProjectile p = Instantiate(spellPrefab, spawnPos, transform.rotation);
        p.Init(
            myHealth.ownerTeam,
            currentTarget,
            attack,
            spellSpeed,
            spellLifeTime,
            spellHitDistance,
            spellAimHeight,
            spellAoeRadius
        );

        isCasting = false;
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
        FaceDirection(dir);

        // الحركة
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
    }

    private void FaceTowards(Vector3 worldPos)
    {
        Vector3 dir = worldPos - transform.position;
        dir.y = 0f;
        FaceDirection(dir);
    }

    private void FaceDirection(Vector3 dir)
    {
        if (dir.sqrMagnitude <= 0.0001f) return;

        Quaternion look = Quaternion.LookRotation(dir.normalized, Vector3.up);
        look *= Quaternion.Euler(0f, modelYawOffset, 0f);

        transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
    }

    public void SetTeam(Team t)
    {
        myHealth.ownerTeam = t;
    }
}