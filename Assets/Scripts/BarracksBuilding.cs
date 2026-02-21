using System.Collections;
using UnityEngine;

public class BarracksBuilding : MonoBehaviour
{
    [Header("Owner")]
    public Team ownerTeam = Team.None;

    [Header("Card")]
    public UnitCard card;

    [Header("Spawn Point (optional)")]
    public Transform spawnPoint;

    private Coroutine loop;

    private void OnEnable()
    {
        if (loop == null)
            loop = StartCoroutine(SpawnLoop());
    }

    private void OnDisable()
    {
        if (loop != null)
        {
            StopCoroutine(loop);
            loop = null;
        }
    }

    public void Init(Team team, UnitCard unitCard)
    {
        ownerTeam = team;
        card = unitCard;
    }

    private IEnumerator SpawnLoop()
    {
        yield return null;

        while (true)
        {
            if (ownerTeam == Team.None || card == null || card.unitPrefab == null)
            {
                yield return new WaitForSeconds(0.5f);
                continue;
            }

            SpawnUnitFromCard();
            yield return new WaitForSeconds(Mathf.Max(0.1f, card.spawnInterval));
        }
    }

    private void SpawnUnitFromCard()
    {
        Vector3 pos = spawnPoint != null ? spawnPoint.position : (transform.position + transform.forward * 1.2f);
        Quaternion rot = spawnPoint != null ? spawnPoint.rotation : transform.rotation;

        GameObject u = Instantiate(card.unitPrefab, pos, rot);

        // team -> CombatHealth
        var ch = u.GetComponent<CombatHealth>();
        if (ch != null) ch.ownerTeam = ownerTeam;

        // stats -> UnitController
        var uc = u.GetComponent<UnitController>();
        if (uc != null)
        {
            uc.hp = card.hp;
            uc.defense = card.defense;
            uc.attack = card.attack;

            uc.moveSpeed = card.moveSpeed;
            uc.aggroRange = card.aggroRange;
            uc.attackRange = card.attackRange;
            uc.attackEverySeconds = card.attackEverySeconds;
        }
    }
}