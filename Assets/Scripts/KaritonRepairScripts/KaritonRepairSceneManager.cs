using System.Collections.Generic;
using UnityEngine;

public class KaritonRepairSceneManager : MonoBehaviour
{
    [Header("Spawn Points")]
    public Transform[] spawnPoints; // empty GameObjects placed around the scene

    [Header("Leave")]
    public GameObject leaveButton; // button to return to freeroam

    [Header("Objective")]
    [Tooltip("Number of scrap deposits (win or lose) needed to finish this scene. Set to 0 or less to ignore this and instead end only when the player runs out of scraps entirely.")]
    public int scrapsRequiredToComplete = 3;

    private int scrapsDeposited = 0;

    private List<ItemData> scrapsInScene = new List<ItemData>();

    private ItemData depositedScrap;
    private bool endScheduled = false;

    public GameObject TotoEndDialogue;

    void Start()
    {
        TotoEndDialogue.SetActive(false);

        List<ItemData> scrapTypes = GlobalInventory.Instance.GetScrapItems();

        int totalScraps = 0;
        foreach (ItemData type in scrapTypes)
            totalScraps += GlobalInventory.Instance.GetCount(type);

        if (totalScraps == 0)
        {
            Debug.Log("No scraps in inventory!");
            if (leaveButton != null) leaveButton.SetActive(true);
            EndMinigameAfterDelay(5f);
            return;
        }

        if (spawnPoints.Length == 0)
        {
            Debug.LogWarning("No spawn points assigned!");
            return;
        }

        int spawnIndex = 0;

        foreach (ItemData scrap in scrapTypes)
        {
            int count = GlobalInventory.Instance.GetCount(scrap);

            if (scrap.worldPrefab == null)
            {
                Debug.LogWarning($"No world prefab for {scrap.itemName}!");
                continue;
            }

            for (int i = 0; i < count; i++)
            {
                int pointIndex = spawnIndex % spawnPoints.Length;
                Transform point = spawnPoints[pointIndex];

                Vector3 randomOffset = new Vector3(
                    Random.Range(-0.3f, 0.3f),
                    0f,
                    Random.Range(-0.3f, 0.3f)
                );

                GameObject spawned = Instantiate(scrap.worldPrefab, point.position + randomOffset, point.rotation);
                scrapsInScene.Add(scrap);

                WorldItem worldItem = spawned.GetComponent<WorldItem>();
                if (worldItem != null) Destroy(worldItem);

                PickupItem pickupItem = spawned.GetComponent<PickupItem>();
                if (pickupItem != null)
                {
                    pickupItem.enabled = true;
                    pickupItem.itemData = scrap;
                }

                Debug.Log($"Spawned {scrap.itemName} at spawn point {pointIndex}");

                spawnIndex++;
            }
        }
    }

    public void LeaveScene()
    {
        GameManager.Instance.LoadNextScene();
    }

    public void SetDepositedScrap(ItemData scrap)
    {
        depositedScrap = scrap;
        Debug.Log($"Deposited scrap: {scrap}");
    }

    void Update()
    {
        if (endScheduled) return;

        // Only use the "ran out of scraps" end condition if no fixed objective count is set
        if (scrapsRequiredToComplete > 0) return;

        if (GlobalInventory.Instance == null) return;

        List<ItemData> scrapTypes = GlobalInventory.Instance.GetScrapItems();
        int totalScraps = 0;
        foreach (ItemData type in scrapTypes)
            totalScraps += GlobalInventory.Instance.GetCount(type);

        if (totalScraps == 0)
        {
            Debug.Log("No scraps left in inventory. Ending repair minigame.");
            if (leaveButton != null) leaveButton.SetActive(true);
            EndMinigameAfterDelay(5f);
        }
    }

    void EndMinigameAfterDelay(float delay)
    {
        TotoEndDialogue.SetActive(true);
        if (endScheduled) return;
        endScheduled = true;
        Invoke(nameof(LeaveScene), delay);
    }

    // Called when repair minigame ends (win OR lose)
    public void ConsumeScrapsMaterials()
    {
        if (depositedScrap == null)
        {
            Debug.Log("No deposited scrap.");
            return;
        }

        GlobalInventory.Instance.RemoveItem(depositedScrap);
        depositedScrap = null;

        scrapsDeposited++;
        Debug.Log($"Scraps deposited: {scrapsDeposited}/{scrapsRequiredToComplete}");

        RepairScrapSpawner spawner = FindFirstObjectByType<RepairScrapSpawner>();
        if (spawner != null)
            spawner.RefreshScraps();

        if (scrapsRequiredToComplete > 0 && scrapsDeposited >= scrapsRequiredToComplete)
        {
            Debug.Log("Repair objective complete! Moving to next scene.");
            if (leaveButton != null) leaveButton.SetActive(true);
            EndMinigameAfterDelay(2f);
        }
    }
}