using UnityEngine;

public class BattleLoadoutRuntime : MonoBehaviour
{
    public static BattleLoadoutRuntime I { get; private set; }

    [Header("Assign from Home before loading Battle (or keep default here)")]
    public DeckLoadout deck;

    [Header("Enemy / AI Hero")]
    [Tooltip("Optional explicit hero for Team B. If empty, Team B can reuse the player's selected hero.")]
    public HeroCard enemyHeroOverride;
    public bool enemyUsesPlayerHeroIfEmpty = true;

    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    public UnitCard GetCardByPrice(int price)
    {
        if (deck == null) return null;
        return deck.GetCardByPrice(price);
    }

    public HeroCard GetSelectedHero()
    {
        return GetSelectedHero(Team.A);
    }

    public HeroCard GetSelectedHero(Team team)
    {
        if (team == Team.B)
        {
            if (enemyHeroOverride != null)
                return enemyHeroOverride;

            if (enemyUsesPlayerHeroIfEmpty && deck != null)
                return deck.GetSelectedHero();

            return null;
        }

        if (deck == null) return null;
        return deck.GetSelectedHero();
    }
}
