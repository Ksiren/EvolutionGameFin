using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class GameManager : MonoBehaviour
{
	private static GameManager instance;

	[SerializeField] private Deck deck;
	[SerializeField] private TurnsUI turnsUI;
	[SerializeField] private HandUI handUI;
	[SerializeField] private Transform creatureCardPrefab;
	[SerializeField] private PlayerGameField[] playerGameFields;
	[SerializeField] private Transform GameFieldCenter;
	[SerializeField] private SpriteRenderer perkCard; 

	[Header("Visual tricks")]
	[SerializeField] private Transform cardVisualPrefab;
	[SerializeField] private Transform cardSpawnPoint;
	[SerializeField] private Transform[] playerdHandAnchors;
	[SerializeField] private float giveCardDelay = 0.25f;
	[SerializeField] private float giveCardTime = 0.25f;

	[Header("UI")]
	[SerializeField] private GameObject baseUI;
	[SerializeField] private GameObject cardUseUI;
	[SerializeField] private Image cardImage;
	[SerializeField] private TextMeshProUGUI[] stageTexts;

	private List<Player> players = new List<Player>();
	private int turnIndex = 0;
	private float[] yRotateCenterByPlayerIndex = {0, 180, 90, 270 };
	private Player currentPlayer;
	private Card currentCard;
	private bool currentCardMainPerk;
	private bool useCardNow = false;

	private int stageNum = 0;

	public static Transform CreatureCardPrefab => instance.creatureCardPrefab;
	public static SpriteRenderer PerkCard => instance.perkCard;

	public void StartGame(List<string> playersNames)
	{
		instance = this;

		int i = 0;
		foreach (string name in playersNames)
		{
			Player newPlayer = new GameObject(name).AddComponent<Player>();
			newPlayer.SetNickName(name);
			newPlayer.SetGameField(playerGameFields[i]);
			players.Add(newPlayer);
			turnsUI.AddPlayer(newPlayer);

			i++;
		}

		turnsUI.FirstTurn();

		StartCoroutine(GiveStartCards());

		turnIndex = 0;
		currentPlayer = players[0];
		handUI.SetPlayer(players[0]);
	}

	public IEnumerator GiveStartCards()
	{
		for(int j= 0; j < 6; j++)
		for(int i = 0; i < players.Count; i++)
		{
			GiveCard(i, deck.GetCard());
			yield return new WaitForSeconds(giveCardDelay);
		}
	}

	private void GiveCard(int playerIndex, Card card)
	{
		Transform fakeCard = Instantiate(cardVisualPrefab, cardSpawnPoint.position, cardSpawnPoint.rotation);

		Sequence sequence = DOTween.Sequence();
		sequence.Append(fakeCard.DOMove(playerdHandAnchors[playerIndex].position, giveCardTime));
		sequence.Join(fakeCard.DORotateQuaternion(playerdHandAnchors[playerIndex].rotation, giveCardTime));
		sequence.OnComplete(() => {
			Destroy(fakeCard.gameObject);
			players[playerIndex].GiveCard(card);
		});
	}

	public void PlayerPass()
	{
		currentPlayer.Pass();
	}

	public void NextTurn()
	{

		handUI.SetVisible(false);

		turnIndex = (turnIndex + 1) % players.Count;
		turnsUI.NextTurn();

		currentPlayer = players[turnIndex];
		if(currentPlayer.EndRound)
		{
			int passCount = 0;
			foreach (var player in players)
			{
				if (player.EndRound)
					passCount += 1;
			}
			if (passCount == players.Count)
			{
				EndRound();
				return;
			}

			NextTurn();
			return;
		}	


		handUI.SetPlayer(currentPlayer);
		handUI.UpdateCards();
		GameFieldCenter.DORotate(Vector3.up * yRotateCenterByPlayerIndex[turnIndex], 1);
	}

	private void EndRound()
	{
		foreach (var player in players)
			player.ResetRound();

		// 0 - развитие
		// 1 - кормление
		// 2 - вымирание
		stageTexts[stageNum].color = Color.gray;
		stageNum = (stageNum + 1) % 3;
		stageTexts[stageNum].color = Color.white;



		if(stageNum == 0)
		{
			GiveCardsNewRound();
		}
	}

	private void GiveCardsNewRound()
	{
		List<int> cardNeed = new List<int>();
		cardNeed.AddRange(new int[players.Count]);

		for (int i = 0; i < players.Count; i++)
			cardNeed[i] = players[i].CreatureCount;


	}

	public static void CreateCreature(Card card)
	{
		instance.currentPlayer.RemoveCard(card);
		instance.currentPlayer.CreateCreature();
	}

	public static void UseCard(Card card, bool main)
	{
		instance.useCardNow = true;

		instance.currentCard = card;
		instance.currentCardMainPerk = main;
		instance.baseUI.SetActive(false);
		instance.cardUseUI.SetActive(true);
		instance.cardImage.sprite = instance.currentCard.sprite;
		if (main)
			instance.cardImage.transform.rotation = Quaternion.identity;
		else
			instance.cardImage.transform.rotation = Quaternion.Euler(Vector3.forward * 180);
	}

	public static void ApplyCard(Creature creature)
	{
		if (!instance.useCardNow)
			return;

		Perk perk;
		if (instance.currentCardMainPerk)
			perk = instance.currentCard.perk1;
		else
			perk = instance.currentCard.perk2;

		creature.ApplyPerk(perk, instance.currentCard, instance.currentCardMainPerk);
		instance.currentPlayer.RemoveCard(instance.currentCard);
		instance.handUI.UpdateCards();

		instance.baseUI.SetActive(true);
		instance.cardUseUI.SetActive(false);
		instance.useCardNow = false;
	}

	public void CanselUseCard()
	{
		instance.baseUI.SetActive(true);
		instance.cardUseUI.SetActive(false);
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}
}
