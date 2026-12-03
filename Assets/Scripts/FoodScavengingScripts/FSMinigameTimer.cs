using UnityEngine;
using TMPro;

public class FSMinigameTimer : MonoBehaviour
{
    [Header("Timer")]
    public float timeRemaining = 90f; // 1 min 30 secs

    [Header("UI")]
    public TextMeshProUGUI timerText;
    public GameObject endPanel;

    [Header("Results")]
    public TextMeshProUGUI appleText;
    public TextMeshProUGUI biscuitText;
    public TextMeshProUGUI chickenText;
    public TextMeshProUGUI bbqText;

    [Header("Scrap References")]
    public ItemData appleItem;
    public ItemData biscuitItem;
    public ItemData chickenItem;
    public ItemData bbqItem;


    private bool gameEnded = false;

    // Inventory counts when minigame starts
    private int startingApple;
    private int startingBiscuit;
    private int startingChicken;
    private int startingBBQ;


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

        startingApple = GlobalInventory.Instance.GetCount(appleItem);
        startingBiscuit = GlobalInventory.Instance.GetCount(biscuitItem);
        startingChicken = GlobalInventory.Instance.GetCount(chickenItem);
        startingBBQ = GlobalInventory.Instance.GetCount(bbqItem);
    }

    public void EndMinigame()
    {
        gameEnded = true;

        int finalApple = GlobalInventory.Instance.GetCount(appleItem);
        int finalBiscuit = GlobalInventory.Instance.GetCount(biscuitItem);
        int finalChicken = GlobalInventory.Instance.GetCount(chickenItem);
        int finalBBQ = GlobalInventory.Instance.GetCount(bbqItem);

        int collectedApple = finalApple - startingApple;
        int collectedBiscuit = finalBiscuit - startingBiscuit;
        int collectedChicken = finalChicken - startingChicken;
        int collectedBBQ = finalBBQ - startingBBQ;

        int totalCollected =
            collectedApple +
            collectedBiscuit +
            collectedChicken +
            collectedBBQ;

        if (appleText != null)
            appleText.text = collectedApple.ToString();

        if (biscuitText != null)
            biscuitText.text = collectedBiscuit.ToString();

        if (chickenText != null)
            chickenText.text = collectedChicken.ToString();

        if (bbqText != null)
            bbqText.text = collectedChicken.ToString();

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