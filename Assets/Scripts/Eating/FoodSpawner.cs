using System.Collections.Generic;
using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    [SerializeField] private List<FoodSpawnGroup> foodGroups;

    private void Start()
    {
        SpawnFoods();
    }

    public void SpawnFoods()
    {
        foreach (FoodSpawnGroup group in foodGroups)
        {
            if (group.itemData == null ||
                group.foodPrefab == null ||
                group.spawnPointParent == null)
                continue;

            int amount = GlobalInventory.Instance.GetCount(group.itemData);

            Transform[] spawnPoints =
                group.spawnPointParent.GetComponentsInChildren<Transform>();

            int spawned = 0;

            foreach (Transform point in spawnPoints)
            {
                if (point == group.spawnPointParent)
                    continue;

                if (spawned >= amount)
                    break;

                Instantiate(
                    group.foodPrefab,
                    point.position,
                    point.rotation,
                    point);

                spawned++;
            }
        }
    }

    public void RefillFoods()
    {
        foreach (FoodSpawnGroup group in foodGroups)
        {
            RefillGroup(group);
        }
    }

    private void RefillGroup(FoodSpawnGroup group)
    {
        int inventoryCount =
            GlobalInventory.Instance.GetCount(group.itemData);

        if (inventoryCount <= 0)
            return;

        Transform[] spawnPoints =
            group.spawnPointParent.GetComponentsInChildren<Transform>();

        bool allSlotsEmpty = true;

        foreach (Transform point in spawnPoints)
        {
            if (point == group.spawnPointParent)
                continue;

            if (point.childCount > 0)
            {
                allSlotsEmpty = false;
                break;
            }
        }

        if (!allSlotsEmpty)
            return;

        int maxSlots = spawnPoints.Length - 1;

        int amountToSpawn = Mathf.Min(inventoryCount, maxSlots);

        int spawned = 0;

        foreach (Transform point in spawnPoints)
        {
            if (point == group.spawnPointParent)
                continue;

            Instantiate(
                group.foodPrefab,
                point.position,
                point.rotation,
                point);

            spawned++;

            if (spawned >= amountToSpawn)
                break;
        }
    }

    public void RefreshFoodsFromInventory()
    {
        ClearSpawnedFoods();
        SpawnFoods();
    }

    private void ClearSpawnedFoods()
    {
        foreach (FoodSpawnGroup group in foodGroups)
        {
            if (group.spawnPointParent == null)
                continue;

            Transform[] spawnPoints = group.spawnPointParent.GetComponentsInChildren<Transform>();

            foreach (Transform point in spawnPoints)
            {
                if (point == group.spawnPointParent)
                    continue;

                for (int i = point.childCount - 1; i >= 0; i--)
                {
                    Destroy(point.GetChild(i).gameObject);
                }
            }
        }
    }
}