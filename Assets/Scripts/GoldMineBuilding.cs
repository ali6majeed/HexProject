using UnityEngine;

public class GoldMineBuilding : MonoBehaviour
{
    [Header("Mine Settings")]
    public Team ownerTeam = Team.None;

    [Tooltip("Gold per second added while this mine is alive (Linear stacking).")]
    public int incomePerSecond = 1;

    private bool registered = false;

    public void Init(Team team)
    {
        ownerTeam = team;
        Register();
    }

    private void OnEnable()
    {
        // Safety: if it got enabled again while already has a team
        if (!registered && ownerTeam != Team.None)
            Register();
    }

    private void Register()
    {
        if (registered) return;
        registered = true;

        if (GameManager.Instance != null)
            GameManager.Instance.RegisterGoldMine(this);
    }

    private void OnDestroy()
    {
        // When destroyed (building destructible) → remove income immediately
        if (GameManager.Instance != null)
            GameManager.Instance.UnregisterGoldMine(this);
    }
}