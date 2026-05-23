using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class CardButtonUI : MonoBehaviour
{
    [SerializeField] private Transform cardMain;
    [SerializeField] private Image image;

	private Card card;
	private bool rotateNow = false;

	public void SetCard(Card card)
	{
		this.card = card;
		image.sprite = card.sprite;
	}

	public void CreateCreature()
	{
		GameManager.CreateCreature(card);
	}

	public void Use()
	{
		GameManager.UseCard(card, true);
	}

	public void SecondUse()
	{
		GameManager.UseCard(card, !card.have2perk);
	}

    public void Rotate()
	{
		float rotation;
		if(rotateNow)
			rotation = 0;
		else
			rotation = 180;

		cardMain.DORotate(Vector3.forward * rotation, 0.5f);
		rotateNow = !rotateNow;
	}
}
