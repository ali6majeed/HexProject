using UnityEngine;

public class BattleLoadoutRuntime : MonoBehaviour
{
    public static BattleLoadoutRuntime I { get; private set; }

    [Header("Assign from Home before loading Battle (or keep default here)")]
    public DeckLoadout deck;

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
        if (deck == null) return null;
        return deck.GetSelectedHero();
    }
}
