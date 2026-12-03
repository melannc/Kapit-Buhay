using UnityEngine;
using TMPro;

public class ScrapMinigameTimer : MonoBehaviour
{
    [Header("Timer")]
    public float timeRemaining = 180f; // 3 minutes

    [Header("UI")]
    public TextMeshProUGUI timerText;
    public GameObject endPanel;

    [Header("Results")]
    public TextMeshProUGUI plywoodText;
    public TextMeshProUGUI longWoodText;
    public TextMeshProUGUI shortWoodText;
    // public TextMeshProUGUI totalScrapsText;

    [Header("Scrap References")]
    public ItemData plywoodItem;
    public ItemData longWoodItem;
    public ItemData shortWoodItem;

    private bool gameEnded = false;

    // Inventory counts when minigame starts
    private int startingPlywood;
    private int startingLongWood;
    private int startingShortWood;

    void Start()
    {
        if (endPanel != null)
            endPanel.SetActive(false);

        RecordStartingInventory();
        UpdateTimerUI();
    }

    void Update()
    {
        if (gameEnded)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            EndMinigame();
        }

        UpdateTimerUI();
    }

    void RecordStartingInventory()
    {
        if (GlobalInventory.Instance == null)
            return;

        startingPlywood = GlobalInventory.Instance.GetCount(plywoodItem);
        startingLongWood = GlobalInventory.Instance.GetCount(longWoodItem);
        startingShortWood = GlobalInventory.Instance.GetCount(shortWoodItem);
    }

    public void EndMinigame()
    {
        gameEnded = true;

        int finalPlywood = GlobalInventory.Instance.GetCount(plywoodItem);
        int finalLongWood = GlobalInventory.Instance.GetCount(longWoodItem);
        int finalShortWood = GlobalInventory.Instance.GetCount(shortWoodItem);

        int collectedPlywood = finalPlywood - startingPlywood;
        int collectedLongWood = finalLongWood - startingLongWood;
        int collectedShortWood = finalShortWood - startingShortWood;

        int totalCollected =
            collectedPlywood +
            collectedLongWood +
            collectedShortWood;

        if (plywoodText != null)
            plywoodText.text = collectedPlywood.ToString();

        if (longWoodText != null)
            longWoodText.text = collectedLongWood.ToString();

        if (shortWoodText != null)
            shortWoodText.text = collectedShortWood.ToString();

        // if (totalScrapsText != null)
        //     totalScrapsText.text = totalCollected.ToString();

        if (endPanel != null)
            endPanel.SetActive(true);

        // Pause everything
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Scrap collection minigame ended.");
    }

    void UpdateTimerUI()
    {
        if (timerText == null)
            return;

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);

        timerText.text = string.Format("{0:0}:{1:00}", minutes, seconds);
    }
}