using UnityEngine;

[CreateAssetMenu(menuName = "HEX/Deck/Deck Loadout", fileName = "DeckLoadout")]
public class DeckLoadout : ScriptableObject
{
    [Header("Selected Cards for Battle (Before Match)")]
    public UnitCard selectedCommon;
    public UnitCard selectedRare;
    public UnitCard selectedEpic;

    public UnitCard GetCardByPrice(int tilePrice)
    {
        if (tilePrice == 50) return selectedCommon;
        if (tilePrice == 100) return selectedRare;
        if (tilePrice == 250) return selectedEpic;
        return null;
    }
}