using System.Collections.Generic;
using UnityEngine;

public class ScrapSpawnManager : MonoBehaviour
{
    [Header("Scrap Prefabs")]
    [SerializeField] private GameObject[] scrapPrefabs;

    [Header("Spawn Point Container")]
    [SerializeField] private Transform spawnPointParent;

    [Header("Spawn Settings")]
    [SerializeField] private int scrapCountToSpawn = 5;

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
        SpawnScraps();
    }

    private void SpawnScraps()
    {
        if (scrapPrefabs == null || scrapPrefabs.Length == 0)
        {
            Debug.LogWarning("No scrap prefabs assigned.");
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("No spawn points found.");
            return;
        }

        int spawnCount = Mathf.Min(scrapCountToSpawn, spawnPoints.Length);

        // Create a temporary list so we don't reuse spawn points
        List<Transform> availablePoints = new List<Transform>(spawnPoints);

        for (int i = 0; i < spawnCount; i++)
        {
            // Pick random spawn point
            int pointIndex = Random.Range(0, availablePoints.Count);
            Transform selectedPoint = availablePoints[pointIndex];

            // Remove it so it can't be selected again
            availablePoints.RemoveAt(pointIndex);

            // Pick random scrap prefab
            int scrapIndex = Random.Range(0, scrapPrefabs.Length);
            GameObject selectedscrap = scrapPrefabs[scrapIndex];

            // Spawn scrap
            Instantiate(
                selectedscrap,
                selectedPoint.position,
                selectedPoint.rotation
            );
        }
    }
}