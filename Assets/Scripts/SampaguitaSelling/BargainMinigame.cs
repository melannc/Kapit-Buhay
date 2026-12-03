using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BargainMinigame : MonoBehaviour
{
    [Header("UI")]
    public GameObject bargainPanel;
    public GameObject quitButton;
    public Slider priceSlider;
    public TextMeshProUGUI priceText;
    public TextMeshProUGUI reactionText;
    public GameObject winPanel;
    public TextMeshProUGUI winPriceText;
    public GameObject losePanel;
    public GameObject onestar;
    public GameObject twostar;
    public GameObject threestar;
    public Button confirmButton;

    [Header("Money Popup")]
    public MoneyPopup moneyPopupPrefab;   // the popup prefab
    public RectTransform popupAnchor;     // empty object next to the money counter

    [Header("Animator")]    
    [SerializeField] private Animator playerAnimator;

    [Header("NPC View")]
    public CameraController cameraController;
    public Camera npcCamera;
    public RawImage npcViewport;

    [Header("Sampaguita Settings")]
    public float standardPrice = 20f;
    public float commission = 5f;

    [Header("Progress Tracking")]
    public int targetSuccessfulSales = 10;

    private int successfulSales = 0;

    private int maxAttempts = 3;
    private int attemptsUsed = 0;
    private float npcMinPrice;
    private float npcMaxPrice;
    private bool isRunning = false;
    private Transform npcTransform;

    public int sampaguitasPerSale = 1;

    private int totalSampaguitasSold = 0;

    [Header("Goal Complete")]
    public GameObject goalCompletePanel;

    [Header("Out of NPCs")]
    public GameObject outOfNPCsPanel;

    private bool goalCompleted = false;
    private bool shouldCompleteGoal = false;

    // money earned from the current sale, shown as a popup once the minigame closes
    private int pendingPopupAmount = 0;

    private BargainInteractable currentNPC;

    public AudioClip coinsSFX;

    private void OnEnable()
    {
        playerAnimator.SetBool("IdleSampaguita", true);
    }

    private void OnDisable()
    {
        playerAnimator.SetBool("IdleSampaguita", false);
    }

    void Update()
    {
        // Allow the player to press Q to exit the minigame early
        if (isRunning && Input.GetKeyDown(KeyCode.Q))
        {
            ExitMinigameEarly();
        }
    }

    public void StartMinigame(float minPrice, float maxPrice, float sliderMin, float sliderMax, Transform npc)
    {
        Debug.Log($"StartMinigame called — sliderMin: {sliderMin}, sliderMax: {sliderMax}");

        npcTransform = npc;
        currentNPC = npcTransform.GetComponent<BargainInteractable>();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        cameraController.enabled = false;

        npcCamera.gameObject.SetActive(true);
        npcCamera.transform.position = npcTransform.position + (npcTransform.forward * 1.5f) + Vector3.up * 1.2f;
        npcCamera.transform.LookAt(npcTransform.position + Vector3.up * 1.2f);

        npcMinPrice = minPrice;
        npcMaxPrice = maxPrice;

        attemptsUsed = 0;
        pendingPopupAmount = 0;
        isRunning = true;

        priceSlider.minValue = sliderMin;
        priceSlider.maxValue = sliderMax;
        priceSlider.value = (sliderMin + sliderMax) / 2f;

        bargainPanel.SetActive(true);
        quitButton.SetActive(true);
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        reactionText.text = "";
        confirmButton.onClick.RemoveAllListeners();
        confirmButton.onClick.AddListener(OnConfirmPrice);

        UpdateUI();
        Debug.Log($"Bargain started. NPC accepts {npcMinPrice} - {npcMaxPrice}");
    }

    public void OnSliderChanged()
    {
        priceText.text = $"₱{priceSlider.value:F0}";
    }

    void OnConfirmPrice()
    {
        if (!isRunning) return;

        float offeredPrice = priceSlider.value;
        attemptsUsed++;

        bool isSuccessful =
            offeredPrice >= npcMinPrice &&
            offeredPrice <= npcMaxPrice;

        // morality penalty
        if (offeredPrice > standardPrice)
        {
            GameManager.Instance?.subMorality();
        }

        // SUCCESS
        if (isSuccessful)
        {
            reactionText.text = currentNPC.GetResponse(attemptsUsed, true);

            currentNPC.PlayReaction(attemptsUsed, true);

            Win(offeredPrice);
            return;
        }

        // FAILURE
        reactionText.text = currentNPC.GetResponse(attemptsUsed, false);

        currentNPC.PlayReaction(attemptsUsed, false);

        if (attemptsUsed >= maxAttempts)
            Fail();

        UpdateUI();
    }

    void UpdateUI()
    {
        priceText.text = $"₱{priceSlider.value:F0}";
        UpdateStars();
    }

    void UpdateStars()
    {
        // Always reset first (important so only ONE state shows)
        if (onestar != null) onestar.SetActive(false);
        if (twostar != null) twostar.SetActive(false);
        if (threestar != null) threestar.SetActive(false);

        // 0–1 attempts → 3 stars
        if (attemptsUsed <= 1)
        {
            if (threestar != null) threestar.SetActive(true);
        }
        // 2 attempts → 2 stars
        else if (attemptsUsed == 2)
        {
            if (twostar != null) twostar.SetActive(true);
        }
        // 3+ attempts → 1 star
        else
        {
            if (onestar != null) onestar.SetActive(true);
        }
    }

    void Win(float price)
    {
        isRunning = false;

        successfulSales++;
        CheckSalesGoal();

        float moneyEarned = 0f;

        if (price == standardPrice)
        {
            moneyEarned = commission;
            GameManager.Instance.addMorality();
            Debug.Log($"Standard price sold! +{moneyEarned} money, +1 morality");
        }
        else if (price > standardPrice)
        {
            moneyEarned = (price - standardPrice) + commission;
            Debug.Log($"Overprice accepted! +{moneyEarned} money.");
        }

        GameManager.Instance.money += Mathf.RoundToInt(moneyEarned);

        // remember the amount; the popup is shown in CloseMinigame() after the delay
        pendingPopupAmount = Mathf.RoundToInt(moneyEarned);

        winPriceText.text = $"Sold for ₱{price:F0}!\n+₱{moneyEarned:F0}";
        winPanel.SetActive(true);
        UpdateStars();

        Debug.Log($"Money: {GameManager.Instance.money}, Morality: {GameManager.Instance.morality}");
        Invoke(nameof(CloseMinigame), 2f);

        totalSampaguitasSold += sampaguitasPerSale;

        if (totalSampaguitasSold >= targetSuccessfulSales)
        {
            shouldCompleteGoal = true;
        }
    }

    // Floating "+₱X" next to the money counter
    void ShowMoneyPopup(int amount)
    {
        if (amount <= 0 || moneyPopupPrefab == null || popupAnchor == null) return;

        MoneyPopup popup = Instantiate(moneyPopupPrefab, popupAnchor);
        ((RectTransform)popup.transform).anchoredPosition = Vector2.zero;
        popup.Show($"+₱{amount}");
    }

    void Fail()
    {
        isRunning = false;
        // reactionText.text = "No deal. The customer walked away.";
        losePanel.SetActive(true);
        UpdateStars();
        Debug.Log("Bargain failed!");
        Invoke(nameof(CloseMinigame), 2f);
    }

    void CloseMinigame()
    {
        GameManager.Instance.DrainHunger(5f);

        npcCamera.gameObject.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        cameraController.enabled = true;
        bargainPanel.SetActive(false);
        quitButton.SetActive(false);
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        FindFirstObjectByType<TotoMovementSc>().enabled = true;

        if (onestar != null) onestar.SetActive(false);
        if (twostar != null) twostar.SetActive(false);
        if (threestar != null) threestar.SetActive(false);

        // show the money popup now that the minigame has closed
        ShowMoneyPopup(pendingPopupAmount);

        if (pendingPopupAmount > 0)
        AudioManager.Instance?.PlaySFX(coinsSFX);
        
        pendingPopupAmount = 0;

        currentNPC?.MarkAsSold();

        if (currentNPC != null)
        {
            currentNPC.GetComponent<NPCRoam>()?.ResumeRoam();
        }
        
        if (shouldCompleteGoal)
        {
            shouldCompleteGoal = false;
            CompleteSalesGoal();
            return; // don't bother checking "out of NPCs" if the goal was just hit
        }

        CheckIfOutOfNPCs();
    }

    void ExitMinigameEarly()
    {
        // 1. Stop the minigame state
        isRunning = false; 
        CancelInvoke(nameof(CloseMinigame));

        // 2. Hide UI panels
        bargainPanel.SetActive(false);
        quitButton.SetActive(false);
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        reactionText.text = "";

        // 3. Reset Stars
        if (onestar != null) onestar.SetActive(false);
        if (twostar != null) twostar.SetActive(false);
        if (threestar != null) threestar.SetActive(false);

        // 4. Restore Camera & Cursor
        npcCamera.gameObject.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        cameraController.enabled = true;

        // 5. Restore Player Movement & Animation
        TotoMovementSc player = FindFirstObjectByType<TotoMovementSc>();
        if (player != null) player.enabled = true;
        playerAnimator.SetBool("IdleSampaguita", false);

        // 6. Handle the NPC
        if (currentNPC != null)
        {
            // If you want exiting early to count as a "failed sale" (NPC leaves),
            // UNCOMMENT the next line:
            // currentNPC.MarkAsSold(); 

            // If you want them to stay so the player can try again,
            // keep this line so they resume walking around:
            currentNPC.GetComponent<NPCRoam>()?.ResumeRoam();
        }

        // 7. Drain hunger (since time passed)
        GameManager.Instance.DrainHunger(5f);

        // 8. Check if there are no more NPCs left to talk to
        CheckIfOutOfNPCs();
        
        Debug.Log("Player exited the bargain early via Q.");
    }

    void CheckIfOutOfNPCs()
    {
        if (goalCompleted) return;
        if (successfulSales >= targetSuccessfulSales) return;

        BargainInteractable[] allNPCs = FindObjectsByType<BargainInteractable>(FindObjectsSortMode.None);

        foreach (BargainInteractable npc in allNPCs)
        {
            if (!npc.HasBeenSoldTo)
                return; // still at least one NPC left to try
        }

        // Every NPC has been sold to (win or lose), but quota wasn't reached
        ShowOutOfNPCsPanel();
    }

    void ShowOutOfNPCsPanel()
    {
        if (outOfNPCsPanel != null)
            outOfNPCsPanel.SetActive(true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        TotoMovementSc player = FindFirstObjectByType<TotoMovementSc>();
        if (player != null)
            player.enabled = false;
    }

    void CheckSalesGoal()
    {
        if (successfulSales >= targetSuccessfulSales)
        {
            Debug.Log($"Goal reached! Sold {successfulSales} sampaguitas.");

            // Put your next objective, quest completion,
            // tutorial progression, stage unlock, etc. here.
        }
    }

    void CompleteSalesGoal()
    {
        if (goalCompleted) return;

        goalCompleted = true;

        Debug.Log($"Goal reached! Sold {totalSampaguitasSold} sampaguitas.");

        // Show completion panel
        if (goalCompletePanel != null)
            goalCompletePanel.SetActive(true);

        // Pause game completely
        Time.timeScale = 0f;

        // Show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Disable player movement
        TotoMovementSc player = FindFirstObjectByType<TotoMovementSc>();
        if (player != null)
            player.enabled = false;
    }
}