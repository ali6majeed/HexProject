using UnityEngine;

[RequireComponent(typeof(CombatHealth))]
public class UnitController : MonoBehaviour
{
    [Header("Stats")]
    public int attack = 10;
    public int defense = 0;
    public int hp = 30;

    public float moveSpeed = 2.2f;
    public float lifeTime = 30f;

    private CombatHealth health;
    private Transform target;

    private void Awake()
    {
        health = GetComponent<CombatHealth>();
    }

    private void Start()
    {
        // ØÈŞ ÇáÓÊÇÊ Úáì CombatHealth
        health.maxHP = hp;
        health.defense = defense;
        health.ResetHP();

        // ÇÈÍË Úä MainBase ÇáÎÕã (ãÄŞÊğÇ ÈÇáÇÓã Çááí ÈäÓãíå İí Tile)
        string enemyBaseName = (health.ownerTeam == Team.A) ? "MainBase_B" : "MainBase_A";
        GameObject enemyBase = GameObject.Find(enemyBaseName);
        if (enemyBase != null) target = enemyBase.transform;

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (target == null) return;

        Vector3 to = target.position;
        to.y = transform.position.y; // áÇ íØáÚ İæŞ/ÊÍÊ
        transform.position = Vector3.MoveTowards(transform.position, to, moveSpeed * Time.deltaTime);
    }

    public void SetTeam(Team t)
    {
        health.ownerTeam = t;
    }
}