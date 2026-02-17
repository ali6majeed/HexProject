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
        // ÿ»ﬁ ” «  «·„»‰Ï «·—∆Ì”Ì
        health.ownerTeam = ownerTeam;
        health.maxHP = baseHP;
        health.defense = baseDefense;
        health.ResetHP();
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer < attackEverySeconds) return;
        timer = 0f;

        UnitController target = FindNearestEnemyUnit();
        if (target == null) return;

        var th = target.GetComponent<CombatHealth>();
        if (th == null) return;

        th.TakeDamage(attackDamage);
    }

    private UnitController FindNearestEnemyUnit()
    {
        UnitController best = null;
        float bestDist = float.MaxValue;

        // »”Ìÿ «·¬‰ (⁄œœ ÊÕœ«  ﬁ·Ì·). ·«Õﬁ« ‰»œ·Â »‹LayerMask/OverlapSphere
        UnitController[] all = Object.FindObjectsByType<UnitController>(FindObjectsSortMode.None);
        Vector3 p = transform.position;

        for (int i = 0; i < all.Length; i++)
        {
            var u = all[i];
            var uh = u.GetComponent<CombatHealth>();
            if (uh == null) continue;
            if (uh.ownerTeam == ownerTeam) continue; // ‰›” «·›—Ìﬁ

            float d = Vector3.Distance(p, u.transform.position);
            if (d > attackRange) continue;

            if (d < bestDist)
            {
                bestDist = d;
                best = u;
            }
        }

        return best;
    }
}