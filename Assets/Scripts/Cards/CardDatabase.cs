using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "HEX/Cards/Card Database", fileName = "CardDatabase")]
public class CardDatabase : ScriptableObject
{
    public List<UnitCard> allCards = new List<UnitCard>();

    public List<UnitCard> GetByTier(UnitTier tier)
    {
        var result = new List<UnitCard>();
        for (int i = 0; i < allCards.Count; i++)
        {
            var c = allCards[i];
            if (c != null && c.tier == tier)
                result.Add(c);
        }
        return result;
    }
}