using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Player : MonoBehaviour
{
	[SerializeField] private string nickname;
	private List<Card> hand = new List<Card>();
	private List<Creature> creatures = new List<Creature>();
	private UnityEvent onChangeCards = new UnityEvent();
	private PlayerGameField field;
	private bool endRound = false;

	public UnityEvent OnChangeCards => onChangeCards;
	public string Nickname => nickname;
	public List<Card> Hand => hand;
	public bool EndRound => endRound;
	public int CreatureCount => creatures.Count;

	public void ResetRound()
	{
		endRound = false;
	}

	public void Pass()
	{
		endRound = true;
	}

	public void SetNickName(string nick)
	{
		nickname = nick;
	}

	public void SetGameField(PlayerGameField field)
	{
		this.field = field;
	}

	public void CreateCreature()
	{
		field.AddCard(Instantiate(GameManager.CreatureCardPrefab));
	}

	public void GiveCard(Card card)
	{
		hand.Add(card);
		onChangeCards.Invoke();
	}

	public void RemoveCard(Card card)
	{
		hand.Remove(card);
		onChangeCards.Invoke();

		if (hand.Count == 0)
			Pass();
	}
}
