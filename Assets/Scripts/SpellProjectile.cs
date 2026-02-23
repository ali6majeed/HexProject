using System.Collections.Generic;
using UnityEngine;

public class SpellProjectile : MonoBehaviour
{
    [Header("Runtime")]
    public Team ownerTeam = Team.None;
    public CombatHealth target;

    [Header("Tuning")]
    public int damage = 10;
    public float speed = 10f;
    public float lifeTime = 2.5f;

    [Tooltip("How close before we consider it a hit")]
    public float hitDistance = 0.2f;

    [Tooltip("Aim a bit above target pivot")]
    public float targetAimHeight = 0.9f;

    [Header("Optional AOE")]
    [Tooltip("0 = single target, >0 = AOE radius")]
    public float aoeRadius = 0f;

    [Tooltip("اختياري: خلي الضرر بس على لير الوحدات (إذا ما تبي، خله Everything)")]
    public LayerMask damageLayers = ~0;

    [Header("VFX")]
    public GameObject impactPrefab;      // انفجار عند الاصطدام
    public float impactLifeTime = 2.0f;  // وقت حذف الانفجار

    [Tooltip("يكبّر الانفجار حسب الـAOE (0 = لا تكبير)")]
    public float impactScaleByAoe = 0.35f;

    private float alive;

    public void Init(Team owner, CombatHealth tgt, int dmg, float spd, float lt, float hitDist, float aimHeight, float aoe)
    {
        ownerTeam = owner;
        target = tgt;
        damage = dmg;
        speed = spd;
        lifeTime = lt;
        hitDistance = hitDist;
        targetAimHeight = aimHeight;
        aoeRadius = aoe;
    }

    private void Update()
    {
        alive += Time.deltaTime;
        if (alive >= lifeTime)
        {
            Destroy(gameObject);
            return;
        }

        if (target == null || target.IsDead)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 aimPos = target.transform.position + Vector3.up * targetAimHeight;

        transform.position = Vector3.MoveTowards(transform.position, aimPos, speed * Time.deltaTime);

        Vector3 dir = (aimPos - transform.position);
        if (dir.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);

        if (Vector3.Distance(transform.position, aimPos) <= hitDistance)
            Impact(aimPos);
    }

    private void Impact(Vector3 point)
    {
        // Spawn impact VFX
        if (impactPrefab != null)
        {
            GameObject fx = Instantiate(impactPrefab, point, Quaternion.identity);

            // ✅ تكبير بصري لو AoE
            if (aoeRadius > 0f && impactScaleByAoe > 0f)
            {
                float s = 1f + (aoeRadius * impactScaleByAoe);
                fx.transform.localScale *= s;
            }

            Destroy(fx, impactLifeTime);
        }

        if (aoeRadius <= 0f)
        {
            if (target != null && !target.IsDead && target.ownerTeam != ownerTeam)
                target.TakeDamage(damage);

            Destroy(gameObject);
            return;
        }

        // ✅ AoE damage (مع منع تكرار الضربة)
        Collider[] hits = Physics.OverlapSphere(point, aoeRadius, damageLayers, QueryTriggerInteraction.Ignore);

        HashSet<CombatHealth> unique = new HashSet<CombatHealth>();
        for (int i = 0; i < hits.Length; i++)
        {
            var h = hits[i].GetComponentInParent<CombatHealth>();
            if (h == null || h.IsDead) continue;
            if (h.ownerTeam == ownerTeam) continue;

            if (unique.Add(h))
                h.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}