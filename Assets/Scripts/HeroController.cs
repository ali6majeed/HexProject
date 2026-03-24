using UnityEngine;

[RequireComponent(typeof(CombatHealth))]
public class HeroController : MonoBehaviour
{
    [Header("Hero Data")]
    public HeroCard heroCard;

    [Header("Animation")]
    public RuntimeAnimatorController heroAnimatorController;
    public string isMovingParam = "IsMoving";
    public string attackTriggerParam = "Attack";
    public string castTriggerParam = "Cast";
    public float moveEpsilon = 0.001f;
    public float turnSpeed = 12f;
    public float modelYawOffset = 0f;

    [Header("Runtime State")]
    [SerializeField] private bool abilityReady;
    [SerializeField] private float abilityCooldownTimer;

    private CombatHealth myHealth;
    private CombatHealth currentTarget;
    private Transform enemyMainBase;
    private float attackTimer;
    private Animator cachedAnimator;
    private Vector3 lastAnimatedPosition;

    public bool IsAlive => myHealth != null && !myHealth.IsDead;
    public bool AbilityReady => abilityReady;
    public Team OwnerTeam => myHealth != null ? myHealth.ownerTeam : Team.None;

    public float AbilityChargeNormalized
    {
        get
        {
            if (heroCard == null) return 0f;
            if (heroCard.abilityCooldown <= 0f) return 1f;
            return Mathf.Clamp01(abilityCooldownTimer / heroCard.abilityCooldown);
        }
    }

    private void Awake()
    {
        myHealth = GetComponent<CombatHealth>();
        RebindAnimator();
        lastAnimatedPosition = transform.position;
    }

    private void Start()
    {
        ApplyHeroData();
        CacheEnemyMainBase();
        ResetAbilityCooldown();
        RebindAnimator();
        lastAnimatedPosition = transform.position;
        UpdateMovementAnimation(true);
    }

    private void Update()
    {
        if (myHealth == null || myHealth.IsDead || heroCard == null)
        {
            UpdateMovementAnimation(false);
            return;
        }

        TickAbilityCooldown();

        if (currentTarget == null || currentTarget.IsDead)
            currentTarget = FindNearestEnemyTargetWithinAggro();

        if (currentTarget == null)
        {
            MoveTowardsEnemyMainBase();
            UpdateMovementAnimation();
            return;
        }

        float dist = Vector3.Distance(transform.position, currentTarget.transform.position);

        if (dist > heroCard.aggroRange)
        {
            currentTarget = null;
            MoveTowardsEnemyMainBase();
            UpdateMovementAnimation();
            return;
        }

        if (dist > heroCard.attackRange)
        {
            MoveTowards(currentTarget.transform.position);
            UpdateMovementAnimation();
            return;
        }

        FaceTowards(currentTarget.transform.position - transform.position);

        attackTimer += Time.deltaTime;
        if (attackTimer >= heroCard.attackEverySeconds)
        {
            attackTimer = 0f;
            TriggerAnimator(attackTriggerParam);
            currentTarget.TakeDamage(heroCard.attack);
        }

        UpdateMovementAnimation(false);
    }

    public void Initialize(HeroCard card, Team team)
    {
        heroCard = card;

        if (myHealth == null)
            myHealth = GetComponent<CombatHealth>();

        myHealth.ownerTeam = team;
        ApplyHeroData();
        CacheEnemyMainBase();
        ResetAbilityCooldown();
        RebindAnimator();
        lastAnimatedPosition = transform.position;
        UpdateMovementAnimation(true);
    }

    public bool CanUseAbility()
    {
        return IsAlive && heroCard != null && abilityReady;
    }

    public bool HasEnemyInAbilityRange()
    {
        if (myHealth == null || heroCard == null) return false;

        float radius = Mathf.Max(0.1f, heroCard.abilityRadius);
        CombatHealth[] all = Object.FindObjectsByType<CombatHealth>(FindObjectsSortMode.None);
        for (int i = 0; i < all.Length; i++)
        {
            CombatHealth h = all[i];
            if (h == null || h.IsDead) continue;
            if (h == myHealth) continue;
            if (h.ownerTeam == myHealth.ownerTeam) continue;

            if (Vector3.Distance(transform.position, h.transform.position) <= radius)
                return true;
        }

        return false;
    }

    public bool UseAbility()
    {
        if (!CanUseAbility()) return false;

        if (currentTarget != null && !currentTarget.IsDead)
            FaceTowards(currentTarget.transform.position - transform.position);

        TriggerAnimator(castTriggerParam);

        abilityReady = false;
        abilityCooldownTimer = 0f;

        Vector3 center = transform.position;
        float radius = Mathf.Max(0.1f, heroCard.abilityRadius);
        int damage = Mathf.Max(1, heroCard.abilityDamage);
        int hits = 0;

        CombatHealth[] all = Object.FindObjectsByType<CombatHealth>(FindObjectsSortMode.None);
        for (int i = 0; i < all.Length; i++)
        {
            CombatHealth h = all[i];
            if (h == null || h.IsDead) continue;
            if (h == myHealth) continue;
            if (h.ownerTeam == myHealth.ownerTeam) continue;

            float d = Vector3.Distance(center, h.transform.position);
            if (d <= radius)
            {
                h.TakeDamage(damage);
                hits++;
            }
        }

        if (heroCard.abilityVfxPrefab != null)
        {
            GameObject vfx = Instantiate(
                heroCard.abilityVfxPrefab,
                transform.position + heroCard.abilityVfxLocalOffset,
                Quaternion.identity);

            Destroy(vfx, Mathf.Max(0.1f, heroCard.abilityVfxLifeTime));
        }
        else
        {
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ring.name = "HeroAbilityDebugSphere";
            ring.transform.position = center;
            ring.transform.localScale = Vector3.one * (radius * 2f);

            Collider col = ring.GetComponent<Collider>();
            if (col != null) Object.Destroy(col);

            Renderer r = ring.GetComponent<Renderer>();
            if (r != null)
            {
                Material m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                m.color = new Color(1f, 0.85f, 0.1f, 0.35f);
                r.sharedMaterial = m;
            }

            Destroy(ring, 0.3f);
        }

        Debug.Log($"[HeroController] CAST {name} | team={OwnerTeam} | hits={hits} | radius={radius} | damage={damage}");
        return true;
    }

    private void TickAbilityCooldown()
    {
        if (abilityReady || heroCard == null) return;

        if (heroCard.abilityCooldown <= 0f)
        {
            abilityCooldownTimer = 0f;
            abilityReady = true;
            return;
        }

        abilityCooldownTimer += Time.deltaTime;
        if (abilityCooldownTimer >= heroCard.abilityCooldown)
        {
            abilityCooldownTimer = heroCard.abilityCooldown;
            abilityReady = true;
        }
    }

    private void ResetAbilityCooldown()
    {
        abilityCooldownTimer = 0f;
        abilityReady = false;
    }

    private void ApplyHeroData()
    {
        if (heroCard == null || myHealth == null) return;

        myHealth.maxHP = heroCard.hp;
        myHealth.defense = heroCard.defense;
        myHealth.ResetHP();
    }

    private void CacheEnemyMainBase()
    {
        if (myHealth == null) return;

        string enemyBaseName = (myHealth.ownerTeam == Team.A) ? "MainBase_B" : "MainBase_A";
        var baseObj = GameObject.Find(enemyBaseName);
        enemyMainBase = baseObj != null ? baseObj.transform : null;
    }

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
            if (d > heroCard.aggroRange) continue;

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

        return bestUnit != null ? bestUnit : bestBase;
    }

    private void MoveTowardsEnemyMainBase()
    {
        if (enemyMainBase == null) return;
        MoveTowards(enemyMainBase.position);
    }

    private void MoveTowards(Vector3 targetPos)
    {
        Vector3 dir = targetPos - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.0001f) return;

        FaceTowards(dir);
        transform.position += dir.normalized * heroCard.moveSpeed * Time.deltaTime;
    }

    private void RebindAnimator()
    {
        cachedAnimator = GetComponentInChildren<Animator>(true);
        if (cachedAnimator != null && heroAnimatorController != null && cachedAnimator.runtimeAnimatorController != heroAnimatorController)
            cachedAnimator.runtimeAnimatorController = heroAnimatorController;
    }

    private void FaceTowards(Vector3 worldDirection)
    {
        if (worldDirection.sqrMagnitude < 0.0001f) return;

        Vector3 flat = new Vector3(worldDirection.x, 0f, worldDirection.z);
        if (flat.sqrMagnitude < 0.0001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(flat.normalized, Vector3.up) * Quaternion.Euler(0f, modelYawOffset, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Mathf.Max(0.01f, turnSpeed) * Time.deltaTime);
    }

    private void UpdateMovementAnimation()
    {
        Vector3 delta = transform.position - lastAnimatedPosition;
        bool isMoving = delta.sqrMagnitude > (moveEpsilon * moveEpsilon);
        UpdateMovementAnimation(isMoving);
    }

    private void UpdateMovementAnimation(bool isMoving)
    {
        if (cachedAnimator == null)
            RebindAnimator();

        if (cachedAnimator == null)
        {
            lastAnimatedPosition = transform.position;
            return;
        }

        SetAnimatorBool(isMovingParam, isMoving);
        lastAnimatedPosition = transform.position;
    }

    private void SetAnimatorBool(string paramName, bool value)
    {
        if (cachedAnimator == null || string.IsNullOrEmpty(paramName) || !HasAnimatorParameter(paramName, AnimatorControllerParameterType.Bool))
            return;

        cachedAnimator.SetBool(paramName, value);
    }

    private void TriggerAnimator(string paramName)
    {
        if (cachedAnimator == null)
            RebindAnimator();

        if (cachedAnimator == null || string.IsNullOrEmpty(paramName) || !HasAnimatorParameter(paramName, AnimatorControllerParameterType.Trigger))
            return;

        cachedAnimator.ResetTrigger(paramName);
        cachedAnimator.SetTrigger(paramName);
    }

    private bool HasAnimatorParameter(string paramName, AnimatorControllerParameterType type)
    {
        if (cachedAnimator == null) return false;

        AnimatorControllerParameter[] parameters = cachedAnimator.parameters;
        for (int i = 0; i < parameters.Length; i++)
        {
            if (parameters[i].type == type && parameters[i].name == paramName)
                return true;
        }

        return false;
    }
}
