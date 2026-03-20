using UnityEngine;

[RequireComponent(typeof(CombatHealth))]
public class MainBaseDefense : MonoBehaviour
{
    [Header("Team")]
    public Team ownerTeam = Team.None;

    [Header("Base Stats")]
    public int baseHP = 400;
    public int baseDefense = 6;

    [Header("Attack")]
    public int attackDamage = 18;
    public float attackRange = 3.5f;
    public float attackEverySeconds = 0.75f;

    private float timer;
    private CombatHealth health;

    private void Awake()
    {
        health = GetComponent<CombatHealth>();
    }

    private void Start()
    {
        if (health == null) return;

        health.ownerTeam = ownerTeam;
        health.maxHP = baseHP;
        health.defense = baseDefense;
        health.ResetHP();
    }

    private void Update()
    {
        if (health == null || health.IsDead) return;

        timer += Time.deltaTime;
        if (timer < attackEverySeconds) return;
        timer = 0f;

        CombatHealth target = FindNearestEnemyTarget();
        if (target == null) return;

        target.TakeDamage(attackDamage);
    }

    private CombatHealth FindNearestEnemyTarget()
    {
        CombatHealth bestUnitOrHero = null;
        float bestUnitOrHeroDist = float.MaxValue;

        CombatHealth bestBase = null;
        float bestBaseDist = float.MaxValue;

        CombatHealth[] all = Object.FindObjectsByType<CombatHealth>(FindObjectsSortMode.None);
        Vector3 p = transform.position;

        for (int i = 0; i < all.Length; i++)
        {
            CombatHealth h = all[i];
            if (h == null || h.IsDead) continue;
            if (h == health) continue;
            if (h.ownerTeam == ownerTeam) continue;

            float d = Vector3.Distance(p, h.transform.position);
            if (d > attackRange) continue;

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
                if (d < bestUnitOrHeroDist)
                {
                    bestUnitOrHeroDist = d;
                    bestUnitOrHero = h;
                }
            }
        }

        return bestUnitOrHero != null ? bestUnitOrHero : bestBase;
    }
}
