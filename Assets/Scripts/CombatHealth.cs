using UnityEngine;

public class CombatHealth : MonoBehaviour
{
    [Header("Team")]
    public Team ownerTeam = Team.None;

    [Header("Stats")]
    public int maxHP = 100;
    public int defense = 0;

    [Header("Runtime")]
    public int currentHP;

    public bool IsDead => currentHP <= 0;

    private void Awake()
    {
        if (currentHP <= 0) currentHP = maxHP;
    }

    public void SetTeam(Team t) => ownerTeam = t;

    public void ResetHP()
    {
        currentHP = maxHP;
    }

    public void TakeDamage(int rawDamage)
    {
        if (IsDead) return;

        int dmg = Mathf.Max(1, rawDamage - defense);
        currentHP -= dmg;

        if (currentHP <= 0)
        {
            currentHP = 0;
            Die();
        }
    }

    private void Die()
    {
        // áÇÍÞðÇ: ÃäíãíÔä/FX/äÞÇØ.. ÇáÎ
        Destroy(gameObject);
    }
}