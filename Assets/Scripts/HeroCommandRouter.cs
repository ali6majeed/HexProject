using UnityEngine;

/// <summary>
/// Single command path for heroes.
/// Player UI and Enemy AI both use the same Request* methods.
/// This keeps the architecture ready for future online authority sync.
/// </summary>
public class HeroCommandRouter : MonoBehaviour
{
    public static HeroCommandRouter I { get; private set; }

    public static HeroCommandRouter GetOrCreate()
    {
        if (I != null) return I;

        HeroCommandRouter[] all = Object.FindObjectsByType<HeroCommandRouter>(FindObjectsSortMode.None);
        if (all != null && all.Length > 0)
            return all[0];

        GameObject go = new GameObject("HeroCommandRouter");
        return go.AddComponent<HeroCommandRouter>();
    }

    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }
        I = this;
    }

    public HeroCard GetHeroCard(Team team)
    {
        return BattleLoadoutRuntime.I != null ? BattleLoadoutRuntime.I.GetSelectedHero(team) : null;
    }

    public MainBaseHeroSpawner FindSpawner(Team team)
    {
        MainBaseHeroSpawner[] all = Object.FindObjectsByType<MainBaseHeroSpawner>(FindObjectsSortMode.None);
        for (int i = 0; i < all.Length; i++)
        {
            MainBaseHeroSpawner s = all[i];
            if (s != null && s.ownerTeam == team)
                return s;
        }
        return null;
    }

    public HeroController GetLiveHero(Team team)
    {
        MainBaseHeroSpawner spawner = FindSpawner(team);
        if (spawner == null) return null;

        HeroController hero = spawner.CurrentHero;
        if (hero == null) return null;
        if (!hero.IsAlive) return null;
        return hero;
    }

    public bool IsHeroDeployed(Team team)
    {
        MainBaseHeroSpawner spawner = FindSpawner(team);
        return spawner != null && spawner.HasDeployedOnce;
    }

    public bool IsHeroAlive(Team team)
    {
        return GetLiveHero(team) != null;
    }

    public bool IsHeroAbilityReady(Team team)
    {
        HeroController hero = GetLiveHero(team);
        return hero != null && hero.AbilityReady;
    }

    public float GetHeroAbilityCharge01(Team team)
    {
        HeroController hero = GetLiveHero(team);
        if (hero == null) return 0f;
        return hero.AbilityChargeNormalized;
    }

    public HeroController RequestDeployHero(Team team)
    {
        HeroCard card = GetHeroCard(team);
        if (card == null)
        {
            Debug.LogWarning($"[HeroCommandRouter] No hero card for {team}.");
            return null;
        }

        MainBaseHeroSpawner spawner = FindSpawner(team);
        if (spawner == null)
        {
            Debug.LogWarning($"[HeroCommandRouter] No MainBaseHeroSpawner found for team {team}.");
            return null;
        }

        HeroController hero = spawner.Deploy(card);
        if (hero != null)
            Debug.Log($"[HeroCommandRouter] DEPLOY {team} -> {hero.name}");

        return hero;
    }

    public bool RequestCastHeroAbility(Team team)
    {
        HeroController hero = GetLiveHero(team);
        if (hero == null) return false;

        bool result = hero.UseAbility();
        if (result)
            Debug.Log($"[HeroCommandRouter] CAST {team} -> {hero.name}");

        return result;
    }
}
