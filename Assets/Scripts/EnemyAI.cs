using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Economy / Expansion")]
    public float thinkEverySeconds = 3f;

    [Header("Hero AI")]
    public bool useHero = true;
    public float heroDeployDelay = 8f;
    public float heroThinkEverySeconds = 0.35f;
    public bool castOnlyWhenEnemyInRange = true;

    private float buildTimer;
    private float heroTimer;
    private float matchTimer;
    private HeroCommandRouter router;

    private void Awake()
    {
        router = HeroCommandRouter.GetOrCreate();
    }

    private void Update()
    {
        matchTimer += Time.deltaTime;

        TickBuildLogic();
        TickHeroLogic();
    }

    private void TickBuildLogic()
    {
        buildTimer += Time.deltaTime;
        if (buildTimer < thinkEverySeconds) return;
        buildTimer = 0f;

        if (HexGridManager.I == null || GameManager.Instance == null) return;

        List<Tile> options = HexGridManager.I.GetPurchasableTiles(Team.B);
        if (options == null || options.Count == 0) return;

        Tile pick = options[Random.Range(0, options.Count)];
        GameManager.Instance.RequestBuy(Team.B, pick);
    }

    private void TickHeroLogic()
    {
        if (!useHero) return;

        heroTimer += Time.deltaTime;
        if (heroTimer < heroThinkEverySeconds) return;
        heroTimer = 0f;

        if (router == null)
            router = HeroCommandRouter.GetOrCreate();

        if (router == null) return;
        if (BattleLoadoutRuntime.I == null) return;

        HeroCard enemyHero = router.GetHeroCard(Team.B);
        if (enemyHero == null) return;

        if (!router.IsHeroDeployed(Team.B))
        {
            if (matchTimer >= heroDeployDelay)
                router.RequestDeployHero(Team.B);

            return;
        }

        HeroController hero = router.GetLiveHero(Team.B);
        if (hero == null) return;
        if (!router.IsHeroAbilityReady(Team.B)) return;

        if (castOnlyWhenEnemyInRange && !hero.HasEnemyInAbilityRange())
            return;

        router.RequestCastHeroAbility(Team.B);
    }
}
