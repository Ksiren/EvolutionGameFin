using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Perk", menuName = "Perk", order = 1)]
public class Perk : ScriptableObject
{
	//Ќе нужно, т.к. вс€ информаци€ на изображении карты, и изображение прикреплено к карте
	//public string title;
	//[TextArea(3, 12)]
	//public string description;
	//public Sprite sprite;
	public Skill skill;
	public int addedHunger;

	public bool oneTarget = true;
}
