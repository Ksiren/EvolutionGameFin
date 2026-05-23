using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Deck : MonoBehaviour
{
	[SerializeField] private Card[] allCards;
	[SerializeField] private Vector3 endPosition;
	private Vector3 startPosition;
	private float startCardsCount;

	private Queue<Card> cards = new Queue<Card>();

	private void Start()
	{
		Shuffle();
		startCardsCount = allCards.Length;
		startPosition = transform.position;
	}

	public Card GetCard()
	{
		if (cards.Count == 0)
		{
			gameObject.SetActive(false);
			return null;
		}

		transform.position = Vector3.Lerp(endPosition, startPosition,
			((float)(cards.Count - 1)) / startCardsCount);

		return cards.Dequeue();
	}

    private void Shuffle()
    {
        cards.Clear();

        int n = allCards.Length;
		for (int i = 0; i < n - 1; i++)
		{
			int randomIndex = Random.Range(i, n);

			Card temp = allCards[i];
			allCards[i] = allCards[randomIndex];
			allCards[randomIndex] = temp;
		}

		foreach (Card card in allCards)
            cards.Enqueue(card);
    }
}
