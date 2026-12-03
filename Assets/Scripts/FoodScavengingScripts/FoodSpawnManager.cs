using System.Collections.Generic;
using UnityEngine;

public class FoodSpawnManager : MonoBehaviour
{
    [Header("Food Prefabs")]
    [SerializeField] private GameObject[] foodPrefabs;

    [Header("Spawn Point Container")]
    [SerializeField] private Transform spawnPointParent;

    [Header("Spawn Settings")]
    [SerializeField] private int foodCountToSpawn = 5;

    private Transform[] spawnPoints;

    private void Awake()
    {
        if (spawnPointParent == null)
        {
            Debug.LogError("Spawn Point Parent is not assigned!");
            return;
        }

        spawnPoints = new Transform[spawnPointParent.childCount];

        for (int i = 0; i < spawnPointParent.childCount; i++)
        {
            spawnPoints[i] = spawnPointParent.GetChild(i);
        }
    }

    private void Start()
    {
        SpawnFoods();
    }

    private void SpawnFoods()
    {
        if (foodPrefabs == null || foodPrefabs.Length == 0)
        {
            Debug.LogWarning("No food prefabs assigned.");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("No spawn points found.");
            return;
        }

        int spawnCount = Mathf.Min(foodCountToSpawn, spawnPoints.Length);

        // Create a temporary list so we don't reuse spawn points
        List<Transform> availablePoints = new List<Transform>(spawnPoints);

        for (int i = 0; i < spawnCount; i++)
        {
            // Pick random spawn point
            int pointIndex = Random.Range(0, availablePoints.Count);
            Transform selectedPoint = availablePoints[pointIndex];

            // Remove it so it can't be selected again
            availablePoints.RemoveAt(pointIndex);

            // Pick random food prefab
            int foodIndex = Random.Range(0, foodPrefabs.Length);
            GameObject selectedFood = foodPrefabs[foodIndex];

            // Spawn food
            Instantiate(
                selectedFood,
                selectedPoint.position,
                selectedPoint.rotation
            );
        }
    }
}