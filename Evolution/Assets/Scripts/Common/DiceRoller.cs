using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiceRoller : MonoBehaviour
{
    [SerializeField] private Dice dicePrefab;
    [SerializeField] private float spawnRange;
    [SerializeField] private float throwForce = 5f;
    [SerializeField] private float torqueForce = 10f;

    private List<Dice> spawnedDice = new List<Dice>();

    public void RollDice()
    {
        foreach (var dice in spawnedDice)
        {
            if (dice != null) Destroy(dice.gameObject);
        }
        spawnedDice.Clear();

        for (int i = 0; i < 2; i++)
        {
            Vector3 randomOffset = Random.insideUnitSphere * spawnRange;
            Vector3 spawnPosition = transform.position + randomOffset;

            Dice dice = Instantiate(dicePrefab, spawnPosition, Random.rotation);
            spawnedDice.Add(dice);

            Rigidbody rb = dice.RB;
            Vector3 throwDirection = (Vector3.up + Random.insideUnitSphere).normalized;
            rb.AddForce(throwDirection * throwForce, ForceMode.Impulse);

            Vector3 randomTorque = new Vector3(
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f),
                Random.Range(-1f, 1f)
            ).normalized * torqueForce;

            rb.AddTorque(randomTorque, ForceMode.Impulse);
        }
    }

    public int[] GetResults()
    {
        int[] results = new int[spawnedDice.Count];
        for (int i = 0; i < spawnedDice.Count; i++)
        {
            if (spawnedDice[i] != null)
                results[i] = spawnedDice[i].GetValue();
        }
        return results;
    }
}