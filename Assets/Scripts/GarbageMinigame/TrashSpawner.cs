using UnityEngine;
using System.Collections;

public class TrashSpawner : MonoBehaviour
{
    [Header("Trash Prefabs")]
    [Tooltip("Add your Small, Medium, and Large Trash prefabs here")]
    public GameObject[] trashPrefabs; 

    [Header("Spawn Layout Locations")]
    [Tooltip("Drag your KaritonBasuraSpawn empty transforms here")]
    public Transform[] spawnPoints;

    [Header("Spawn Timing")]
    [Tooltip("Time in seconds between each item spawn")]
    public float spawnInterval = 5f;

    void Start()
    {
        // Start the repeating spawn cycle timer loop
        StartCoroutine(SpawnGarbageRoutine());
    }

    IEnumerator SpawnGarbageRoutine()
    {
        // This creates an infinite loop that runs in the background of your game scene
        while (true)
        {
            if (trashPrefabs.Length > 0 && spawnPoints.Length > 0)
            {
                // 1. Select a completely random spawn point from your array list
                Transform randomPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

                // 2. Safety check: Only spawn if the point doesn't already have an active trash item sitting there
                if (randomPoint.childCount == 0)
                {
                    // Choose a random trash size prefab (Small, Medium, or Large)
                    GameObject randomTrashPrefab = trashPrefabs[Random.Range(0, trashPrefabs.Length)];

                    // Instantiate it at the selected spawn point
                    GameObject spawnedTrash = Instantiate(randomTrashPrefab, randomPoint.position, randomPoint.rotation);
                    
                    // Make it a child of the spawn point so childCount goes to 1
                    spawnedTrash.transform.SetParent(randomPoint); 
                    
                    Debug.Log($"Spawned new trash at {randomPoint.name}");
                }
            }

            // 3. Pause execution right here and wait for 5 seconds before restarting the loop block
            yield return new WaitForSeconds(spawnInterval);
        }
    }
}