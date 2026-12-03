using System.Collections.Generic;
using UnityEngine;

public class CollectedFoodSpawn : MonoBehaviour
{

    private List<string> collectedFoods = new List<string>()
    {
        "AppleKagat",
        "BBQ1"
    };
    [Header("Food Prefabs")]
    [SerializeField] private GameObject[] foodPrefabs; //for spawning foods on plates

    private Transform[] spawnPoints; // transforms of the spawn points

    void Start()
    {
        SpawnFoods();
    }

    private void SpawnFoods()
    {
        if (collectedFoods.Count == 0)
        {
            Debug.Log("No collected foods.");
            return;
        }

        int foodCount = Mathf.Min(
            collectedFoods.Count,
            spawnPoints.Length
        );

        for (int i = 0; i < foodCount; i++)
        {
            string foodName = collectedFoods[i];

            GameObject prefabToSpawn = null;

            foreach (GameObject prefab in foodPrefabs)
            {
                if (prefab.name == foodName)
                {
                    prefabToSpawn = prefab;
                    break;
                }
            }

            if (prefabToSpawn == null)
            {
                Debug.LogWarning($"No prefab found for {foodName}");
                continue;
            }

            Instantiate(
                prefabToSpawn,
                spawnPoints[i].position,
                spawnPoints[i].rotation
            );

            Debug.Log($"Spawned {foodName}");
        }
    }
}
