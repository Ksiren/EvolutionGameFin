using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Creature : MonoBehaviour
{
	[SerializeField] private Vector3 perkOffset;
	private List<Perk> perks = new List<Perk>();
	private int currentFood = 0;

	public void Feed(int value)
	{
		currentFood += value;
	}

	public void ApplyPerk(Perk perk, Card card, bool firstPerk = true)
	{
		perks.Add(perk);
		SpriteRenderer perkCard = Instantiate(GameManager.PerkCard, transform);
		perkCard.transform.localPosition = perkOffset * perks.Count;
		perkCard.sprite = card.sprite;

		if (!firstPerk)
			perkCard.transform.localRotation = Quaternion.Euler(Vector3.forward * 180);
	}

	private void OnMouseDown()
	{
		GameManager.ApplyCard(this);
	}

	public bool HunderDie()
	{
		return currentFood >= FoodNeed();
	}

	private int FoodNeed()
	{
		int result = 1;

		foreach (var perk in perks)
			result += perk.addedHunger;

		return result;
	}
}
