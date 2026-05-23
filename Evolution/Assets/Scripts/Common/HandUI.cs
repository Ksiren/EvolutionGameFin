using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandUI : MonoBehaviour
{
	[SerializeField] private Transform cardUIContainer;
	[SerializeField] private CardButtonUI cardUIPrefab;
	[SerializeField] private GameObject buttonShow;
	[SerializeField] private GameObject buttonHide;
	[SerializeField] private GameObject uiRoot;

    private Player currentClayer;

    public void SetPlayer(Player player)
	{
		if (currentClayer != null)
			currentClayer.OnChangeCards.RemoveListener(UpdateCards);

		currentClayer = player;
		currentClayer.OnChangeCards.AddListener(UpdateCards);
	}

	public void UpdateCards()
	{
		//Clear cards
		for (int i = cardUIContainer.childCount - 1; i >= 0; i--)
			Destroy(cardUIContainer.GetChild(i).gameObject);

		//Add all
		foreach (Card card in currentClayer.Hand)
			Instantiate(cardUIPrefab, cardUIContainer).SetCard(card);
	}

	public void SetVisible(bool flag)
	{
		uiRoot.SetActive(flag);
		buttonShow.SetActive(!flag);
		buttonHide.SetActive(flag);
	}
}
