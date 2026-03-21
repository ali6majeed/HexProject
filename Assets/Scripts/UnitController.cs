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
    public float lifeTime = 30f; // لم يعد مستخدمًا - موجود فقط حتى لا تنكسر البريفابات القديمة

    [Header("Facing")]
    public float turnSpeed = 12f;
    public float modelYawOffset = 0f;

    [Header("Combat")]
    public float aggroRange = 4.5f;
    public float attackRange = 0.9f;
    public float attackEverySeconds = 0.6f;

    [Tooltip("Prevents jitter at the edge of attack range (0.1 - 0.3 is good)")]
    public float rangeHysteresis = 0.15f;

    [Tooltip("If very close, don't rotate to avoid tiny direction flips")]
    public float faceMinDistance = 0.08f;

    [Header("Attack Type")]
    public AttackMode attackMode = AttackMode.Melee;

    [Header("Ranged (Spell)")]
    public SpellProjectile spellPrefab;
    public Transform spellSpawnPoint;
    public float spellSpeed = 10f;
    public float spellLifeTime = 2.5f;
    public float spellHitDistance = 0.2f;
    public float spellAimHeight = 0.9f;
    public float castDelay = 0.15f;
    public float spellAoeRadius = 0f;

    [Header("Ranged (Cast VFX)")]
    public GameObject castVfxPrefab;
    public float castVfxLifeTime = 0.8f;
    public Vector3 castVfxLocalOffset = Vector3.zero;
    public float castVfxScale = 1f;
    public bool parentCastVfxToSpawnPoint = true;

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
        GameObject baseObj = GameObject.Find(enemyBaseName);
        if (baseObj != null)
            enemyMainBase = baseObj.transform;

        // تم حذف منطق الحذف التلقائي:
        // Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (myHealth == null || myHealth.IsDead)
            return;

        // أثناء الكاست: لا تغيّر هدف/حركة
        if (isCasting)
        {
            if (currentTarget != null && !currentTarget.IsDead)
                FaceTowards(currentTarget.transform.position);

            return;
        }

        // تأكد من الهدف
        if (currentTarget == null || currentTarget.IsDead)
        {
            currentTarget = FindNearestEnemyTargetWithinAggro();
            attackTimer = 0f;
        }

        // إذا ما فيه هدف: امشِ للقاعدة
        if (currentTarget == null)
        {
            attackTimer = 0f;
            MoveTowardsEnemyMainBase();
            return;
        }

        float dist = Vector3.Distance(transform.position, currentTarget.transform.position);

        // لو خرج بعيد عن الأجرو، ارجع للقاعدة
        if (dist > aggroRange)
        {
            currentTarget = null;
            attackTimer = 0f;
            MoveTowardsEnemyMainBase();
            return;
        }

        // واجه الهدف
        FaceTowards(currentTarget.transform.position);

        // إذا مو داخل مدى الهجوم -> طارد الهدف
        if (dist > attackRange)
        {
            attackTimer = 0f;
            MoveTowards(currentTarget.transform.position);
            return;
        }

        // داخل مدى الهجوم
        attackTimer += Time.deltaTime;
        if (attackTimer < attackEverySeconds)
            return;

        attackTimer = 0f;

        if (attackMode == AttackMode.Melee)
        {
            if (animDriver != null)
                animDriver.PlayAttack();

            currentTarget.TakeDamage(attack);
        }
        else
        {
            StartCoroutine(CastSpellRoutine(currentTarget));
        }
    }

    private IEnumerator CastSpellRoutine(CombatHealth target)
    {
        if (isCasting)
            yield break;

        isCasting = true;

        if (animDriver != null)
            animDriver.PlayAttack();

        Transform sp = (spellSpawnPoint != null) ? spellSpawnPoint : transform;

        // Cast VFX
        if (castVfxPrefab != null)
        {
            GameObject vfx;

            if (parentCastVfxToSpawnPoint)
            {
                vfx = Instantiate(castVfxPrefab, sp);
                vfx.transform.localPosition = castVfxLocalOffset;
                vfx.transform.localRotation = Quaternion.identity;

                if (castVfxScale != 1f)
                    vfx.transform.localScale *= castVfxScale;
            }
            else
            {
                Vector3 pos = sp.TransformPoint(castVfxLocalOffset);
                vfx = Instantiate(castVfxPrefab, pos, sp.rotation);

                if (castVfxScale != 1f)
                    vfx.transform.localScale *= castVfxScale;
            }

            Destroy(vfx, Mathf.Max(0.05f, castVfxLifeTime));
        }

        if (castDelay > 0f)
            yield return new WaitForSeconds(castDelay);

        if (myHealth == null || myHealth.IsDead || target == null || target.IsDead)
        {
            isCasting = false;
            yield break;
        }

        if (spellPrefab == null)
        {
            Debug.LogWarning($"{name}: attackMode=Ranged لكن Spell Prefab مو متعيّن!");
            isCasting = false;
            yield break;
        }

        SpellProjectile proj = Instantiate(spellPrefab, sp.position, Quaternion.identity);

        proj.ownerTeam = myHealth.ownerTeam;
        proj.target = target;
        proj.damage = attack;

        proj.speed = spellSpeed;
        proj.lifeTime = spellLifeTime;
        proj.hitDistance = spellHitDistance;
        proj.targetAimHeight = spellAimHeight;
        proj.aoeRadius = spellAoeRadius;

        isCasting = false;
    }

    // يفضّل الوحدات أولاً ثم الـ MainBase
    private CombatHealth FindNearestEnemyTargetWithinAggro()
    {
        CombatHealth bestUnit = null;
        float bestUnitDist = float.MaxValue;

        CombatHealth bestBase = null;
        float bestBaseDist = float.MaxValue;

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

            bool isMainBase = h.name.StartsWith("MainBase");

            if (isMainBase)
            {
                if (d < bestBaseDist)
                {
                    bestBaseDist = d;
                    bestBase = h;
                }
            }
            else
            {
                if (d < bestUnitDist)
                {
                    bestUnitDist = d;
                    bestUnit = h;
                }
            }
        }

        return (bestUnit != null) ? bestUnit : bestBase;
    }

    private void MoveTowardsEnemyMainBase()
    {
        if (enemyMainBase == null)
            return;

        MoveTowards(enemyMainBase.position);
    }

    private void MoveTowards(Vector3 targetPos)
    {
        Vector3 dir = targetPos - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.0001f)
            return;

        transform.position += dir.normalized * moveSpeed * Time.deltaTime;
    }

    private void FaceTowards(Vector3 targetPos)
    {
        Vector3 dir = targetPos - transform.position;
        dir.y = 0f;

        if (dir.magnitude < faceMinDistance)
            return;

        Quaternion look = Quaternion.LookRotation(dir.normalized, Vector3.up);
        Quaternion offset = Quaternion.Euler(0f, modelYawOffset, 0f);
        Quaternion desired = look * offset;

        transform.rotation = Quaternion.Slerp(transform.rotation, desired, turnSpeed * Time.deltaTime);
    }
}