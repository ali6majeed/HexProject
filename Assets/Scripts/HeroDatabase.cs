using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "HEX/Heroes/Hero Database", fileName = "HeroDatabase")]
public class HeroDatabase : ScriptableObject
{
    public List<HeroCard> allHeroes = new List<HeroCard>();
}
