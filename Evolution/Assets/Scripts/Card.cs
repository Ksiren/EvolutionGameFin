using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Card", menuName = "Card", order = 0)]
public class Card : ScriptableObject
{
    public Sprite sprite;
	public Perk perk1;
    public bool have2perk = false;
    public Perk perk2;
}
