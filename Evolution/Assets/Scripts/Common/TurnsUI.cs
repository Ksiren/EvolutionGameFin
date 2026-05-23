using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TurnsUI : MonoBehaviour
{
	[SerializeField] private Transform playersTextsContainer;
	[SerializeField] private TextMeshProUGUI playerTitlePrefab;
	[SerializeField] private Color selectedColor;

	private int turnIndex = 0;
	private List<TextMeshProUGUI> players = new List<TextMeshProUGUI>();

	public void AddPlayer(Player player)
	{
		players.Add(Instantiate(playerTitlePrefab, playersTextsContainer));
		players[players.Count - 1].text = player.Nickname;
	}

	public void FirstTurn()
	{
		HightLight(players[0]);
	}

	public void NextTurn()
	{
		Fade(players[turnIndex% players.Count]);
		turnIndex += 1;
		HightLight(players[turnIndex % players.Count]);
	}

	private void HightLight(TextMeshProUGUI text)
	{
		text.fontSize *= 1.25f;
		text.color = selectedColor;
	}

	private void Fade(TextMeshProUGUI text)
	{
		text.fontSize /= 1.25f;
		text.color = Color.white;
	}
}
