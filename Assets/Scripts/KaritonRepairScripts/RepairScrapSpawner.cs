using System.Collections.Generic;
using UnityEngine;

public class RepairScrapSpawner : MonoBehaviour
{
    [Header("Scrap References")]
    [SerializeField] private ItemData plywood;
    [SerializeField] private ItemData woodLong;
    [SerializeField] private ItemData woodShort;

    [Header("Spawn Parents")]
    [SerializeField] private Transform plywoodSpawnParent;
    [SerializeField] private Transform woodLongSpawnParent;
    [SerializeField] private Transform woodShortSpawnParent;

    private readonly List<GameObject> spawnedObjects = new();

    private void Start()
    {
        RefreshScraps();
    }

    public void RefreshScraps()
    {
        ClearCurrent();

        SpawnScrapType(plywood, plywoodSpawnParent);
        SpawnScrapType(woodLong, woodLongSpawnParent);
        SpawnScrapType(woodShort, woodShortSpawnParent);
    }

    private void SpawnScrapType(ItemData scrap, Transform spawnParent)
    {
        if (scrap == null)
        {
            Debug.LogWarning("Missing scrap ItemData reference.");
            return;
        }

        if (spawnParent == null)
        {
            Debug.LogWarning($"No spawn parent assigned for {scrap.itemName}");
            return;
        }

        int inventoryCount =
            GlobalInventory.Instance.GetCount(scrap);

        int visibleCount =
            Mathf.Min(3, inventoryCount);

        for (int i = 0; i < visibleCount; i++)
        {
            if (i >= spawnParent.childCount)
                break;

            Transform spawnPoint =
                spawnParent.GetChild(i);

            GameObject obj =
                Instantiate(
                    scrap.worldPrefab,
                    spawnPoint.position,
                    spawnPoint.rotation);

            SetupRepairScrap(obj, scrap);

            spawnedObjects.Add(obj);
        }
    }

    private void SetupRepairScrap(
        GameObject obj,
        ItemData itemData)
    {
        // Disable normal pickup behavior
        WorldItem worldItem =
            obj.GetComponent<WorldItem>();

        if (worldItem != null)
            worldItem.enabled = false;

        // Enable repair-scene behavior
        RepairSceneScrap repairScrap =
            obj.GetComponent<RepairSceneScrap>();

        if (repairScrap == null)
            repairScrap = obj.AddComponent<RepairSceneScrap>();

        repairScrap.itemData = itemData;
        repairScrap.enabled = true;
    }

    private void ClearCurrent()
    {
        foreach (GameObject obj in spawnedObjects)
        {
            if (obj != null)
                Destroy(obj);
        }

        spawnedObjects.Clear();
    }
}