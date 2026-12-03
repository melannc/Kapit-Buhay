using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

public class DemolitionInventory : MonoBehaviour
{
    public static DemolitionInventory Instance;

    [Header("Capacity Settings")]
    public int carryCapacity = 1000;
    public int goalPoints = 5000;

    [Header("Reward Settings")]
    public int maxMoneyReward = 300;

    [Header("Timer Settings")]
    public float timeLimit = 120f; // 2 minutes
    private float timeRemaining;
    private bool timerRunning = false;
    public bool TimeIsUp { get; private set; } = false;
    public UnityEvent onTimeUp;

    [Header("UI - Progress Bars")]
    public Slider carriedSlider;   // set Min=0, Max=1 (we set value as a 0-1 fraction), or Max=carryCapacity if you prefer whole numbers
    public Slider bankedSlider;    // same as above but against goalPoints
    public TextMeshProUGUI carriedText; // optional, shows "Carried: X/Y"
    public TextMeshProUGUI bankedText;  // optional, shows "Banked: X/Y"
    public TextMeshProUGUI timerText;

    [Header("Bar Smoothing")]
    [Tooltip("Higher = snappier. 2 is slow and soft, 8 is quick.")]
    public float barSmoothSpeed = 3f;

    [Header("UI (optional)")]
    public TextMeshProUGUI fullMessageText;

    [Header("Game End UI")]
    public GameObject gameEndPanel;

    private bool jobEnded = false;

    private Dictionary<ItemData, int> debrisCollected = new Dictionary<ItemData, int>();
    private int carriedPoints = 0;
    private int bankedPoints = 0;

    // what the bars/text currently show (eases toward the real values above)
    private float displayedCarried = 0f;
    private float displayedBanked = 0f;

    public int CarriedPoints => carriedPoints;
    public int BankedPoints => bankedPoints;
    public bool IsGoalComplete => bankedPoints >= goalPoints;

    // how many points of space are left in the wheelbarrow
    public int RemainingCapacity => Mathf.Max(0, carryCapacity - carriedPoints);

    // true if this debris would still fit under the capacity limit
    public bool CanFit(ItemData item)
    {
        return item != null && carriedPoints + item.debrisPoints <= carryCapacity;
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    void Start()
    {
        if (fullMessageText != null)
            fullMessageText.gameObject.SetActive(false);

        if (carriedSlider != null)
        {
            carriedSlider.minValue = 0f;
            carriedSlider.maxValue = carryCapacity;
        }
        if (bankedSlider != null)
        {
            bankedSlider.minValue = 0f;
            bankedSlider.maxValue = goalPoints;
        }

        SnapBars();
        StartTimer();
    }

    void Update()
    {
        // bars animate every frame, even after the timer stops
        AnimateBars();

        if (!timerRunning) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            timerRunning = false;
            TimeIsUp = true;

            CompleteDemolitionJob();

            onTimeUp?.Invoke();
        }

        UpdateTimerUI();
    }

    // ── Timer Controls ────────────────────────────────────────

    public void StartTimer()
    {
        timeRemaining = timeLimit;
        timerRunning = true;
        TimeIsUp = false;
        UpdateTimerUI();
    }

    public void StopTimer()
    {
        timerRunning = false;
    }

    public void ResetTimer()
    {
        timeRemaining = timeLimit;
        timerRunning = false;
        TimeIsUp = false;
        UpdateTimerUI();
    }

    void UpdateTimerUI()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    // ── Inventory ─────────────────────────────────────────────

    // Returns true if added, false if it would exceed carry capacity
    public bool TryAddDebris(ItemData item)
    {
        if (item == null) return false;

        int points = item.debrisPoints;

        if (carriedPoints + points > carryCapacity)
        {
            ShowFullMessage();
            return false;
        }

        carriedPoints += points;

        if (debrisCollected.ContainsKey(item))
            debrisCollected[item]++;
        else
            debrisCollected[item] = 1;

        Debug.Log($"Collected {item.itemName} (+{points}pts). Carrying {carriedPoints}/{carryCapacity}");

        return true;
    }

    // Moves all carried points into the banked total, freeing up carry capacity
    public int DeliverCarried()
    {
        int delivered = carriedPoints;
        bankedPoints += carriedPoints;
        carriedPoints = 0;

        Debug.Log($"Delivered {delivered}pts. Banked total: {bankedPoints}/{goalPoints}");

        return delivered;
    }

    public void GiveMoneyReward()
    {
        float percentComplete = (float)bankedPoints / goalPoints;
        percentComplete = Mathf.Clamp01(percentComplete);

        int moneyEarned = Mathf.RoundToInt(percentComplete * maxMoneyReward);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.money += moneyEarned;
        }

        Debug.Log($"Demolition reward: {moneyEarned} pesos from {bankedPoints}/{goalPoints} points.");
    }

    // ── Bar UI ────────────────────────────────────────────────

    // Jump straight to the real values (used on start so bars don't slide up from 0)
    void SnapBars()
    {
        displayedCarried = carriedPoints;
        displayedBanked = bankedPoints;
        ApplyBars();
    }

    // Ease the displayed values toward the real ones
    void AnimateBars()
    {
        // frame-rate independent ease; unscaled so it still finishes when timeScale is 0
        float t = 1f - Mathf.Exp(-barSmoothSpeed * Time.unscaledDeltaTime);

        displayedCarried = Mathf.Lerp(displayedCarried, carriedPoints, t);
        displayedBanked = Mathf.Lerp(displayedBanked, bankedPoints, t);

        // snap when basically there so it doesn't crawl forever
        if (Mathf.Abs(displayedCarried - carriedPoints) < 0.5f) displayedCarried = carriedPoints;
        if (Mathf.Abs(displayedBanked - bankedPoints) < 0.5f) displayedBanked = bankedPoints;

        ApplyBars();
    }

    void ApplyBars()
    {
        if (carriedSlider != null)
            carriedSlider.value = displayedCarried;

        if (carriedText != null)
            carriedText.text = $"Carried: {Mathf.RoundToInt(displayedCarried)}/{carryCapacity}";

        if (bankedSlider != null)
            bankedSlider.value = displayedBanked;

        if (bankedText != null)
            bankedText.text = $"Total Progress: {Mathf.RoundToInt(displayedBanked)}/{goalPoints}";
    }

    // message is optional, so existing ShowFullMessage() calls still work
    public void ShowFullMessage(string message = "Inventory full! Deliver your debris first.")
    {
        if (fullMessageText == null) return;
        fullMessageText.text = message;
        fullMessageText.gameObject.SetActive(true);
        CancelInvoke(nameof(HideFullMessage));
        Invoke(nameof(HideFullMessage), 2f);
    }

    void HideFullMessage()
    {
        if (fullMessageText != null)
            fullMessageText.gameObject.SetActive(false);
    }

    public void ClearAll()
    {
        debrisCollected.Clear();
        carriedPoints = 0;
        bankedPoints = 0;
    }

    void CompleteDemolitionJob()
    {
        if (jobEnded) return;

        jobEnded = true;

        Debug.Log($"Demolition job done! Banked {bankedPoints}/{goalPoints} points.");

        GiveMoneyReward();

        if (gameEndPanel != null)
            gameEndPanel.SetActive(true);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        TotoMovementSc player = FindFirstObjectByType<TotoMovementSc>();
        if (player != null)
            player.enabled = false;
    }
}