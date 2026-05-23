using System.Collections.Generic;
using UnityEngine;

public class PlayerGameField : MonoBehaviour
{
    [SerializeField] private float cardSpacing = 1.5f; // Расстояние между картами
    [SerializeField] private float cardHeight = 0.1f;  // Высота над полем
    [SerializeField] private Vector3 lineDirection = Vector3.right; // Направление линии (в локальных координатах)

    private List<Transform> cards = new List<Transform>();
    public int CardCount => cards.Count;

    public void AddCard(Transform card)
    {
        if (card == null || cards.Contains(card)) return;

        cards.Add(card);
        card.SetParent(transform);
        UpdateAllPositions();
    }

    public void AddCardAt(Transform card, int index)
    {
        if (card == null || cards.Contains(card)) return;

        index = Mathf.Clamp(index, 0, cards.Count);
        cards.Insert(index, card);
        card.SetParent(transform);
        UpdateAllPositions();
    }

    public void RemoveCard(Transform card)
    {
        if (cards.Remove(card))
        {
            card.SetParent(null);
            UpdateAllPositions();
        }
    }

    public void RemoveCardAt(int index)
    {
        if (index < 0 || index >= cards.Count) return;

        Transform card = cards[index];
        cards.RemoveAt(index);
        card.SetParent(null);
        UpdateAllPositions();
    }

    public void SwapCards(int indexA, int indexB)
    {
        if (indexA < 0 || indexA >= cards.Count ||
            indexB < 0 || indexB >= cards.Count ||
            indexA == indexB) return;

        Transform temp = cards[indexA];
        cards[indexA] = cards[indexB];
        cards[indexB] = temp;

        UpdateAllPositions();
    }

    public void SwapCards(Transform cardA, Transform cardB)
    {
        int indexA = cards.IndexOf(cardA);
        int indexB = cards.IndexOf(cardB);

        if (indexA != -1 && indexB != -1)
        {
            SwapCards(indexA, indexB);
        }
    }

    private void UpdateAllPositions()
    {
        float totalWidth = (cards.Count - 1) * cardSpacing;
        Vector3 localStartPosition = -lineDirection.normalized * (totalWidth / 2f);
        localStartPosition.y = cardHeight;

        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i] != null)
            {
                Vector3 localPosition = localStartPosition + lineDirection.normalized * (i * cardSpacing);
                cards[i].localPosition = localPosition;

                cards[i].localRotation = Quaternion.Euler(Vector3.right * 90);
            }
        }
    }


    public Transform GetCard(int index)
    {
        if (index >= 0 && index < cards.Count)
            return cards[index];
        return null;
    }
}