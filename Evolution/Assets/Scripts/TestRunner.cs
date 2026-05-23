using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestRunner : MonoBehaviour
{
    [SerializeField] private GameManager manager;
    [SerializeField] private PlayerGameField field;
    [SerializeField] private Transform cardPrefab;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.5f);
        manager.StartGame(new List<string> {"Василий Пупкин", "Samorezz", "Dürcheinandermischmasch", "z12game" });
		//manager.StartGame(new List<string> {"Игрок 1", "Игрок 2","Игрок 3" });
		//manager.StartGame(new List<string> {"Василий Пупкин" });
	}

    public void GiveStartCards()
	{
        manager.StartCoroutine(manager.GiveStartCards());
    }

    public void Test()
	{
        field.AddCard(Instantiate(cardPrefab));
    }
}
