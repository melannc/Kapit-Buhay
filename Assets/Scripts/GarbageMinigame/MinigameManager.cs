using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // 👈 ADD THIS LINE TO THE VERY TOP!
using System.Collections;

public class GarbageMinigameManager : MonoBehaviour
{
    public static GarbageMinigameManager Instance { get; private set; }

    [Header("UI References")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI capacityText;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI earningsText;
    public GameObject gameEndPanel;
    public TextMeshProUGUI gameEndMessage;
    public GameObject pressQtoExitGuide;
    public GameObject truckMarker;
    public GameObject areaMarker;
    public GameObject karitonOverloadUI;

    [Header("End Screen Stats")]
    [SerializeField] private TextMeshProUGUI smallTrashCountText;
    [SerializeField] private TextMeshProUGUI mediumTrashCountText;
    [SerializeField] private TextMeshProUGUI largeTrashCountText;
    [SerializeField] private TextMeshProUGUI totalEarnedText;

    [Header("Scripts & Controls")]
    public GarbageMovement autoMovementScript;
    public TotoMovementSc manualMovementScript;
    public Camera minigameCamera; 

    [Header("Camera POV Toggle Settings")]
    public GameObject firstPersonCamObj;  
    public GameObject thirdPersonCamObj;  

    [Header("Money Popup & SFX")]
    public MoneyPopup moneyPopupPrefab;   // The popup prefab
    public RectTransform popupAnchor;     // The empty object next to the money counter
    public AudioClip coinsSFX;            // The coin sound

    [Header("World Interaction Zones")]
    public GameObject enterGarbageCollectZone; 

    [Header("Bailout Teleport Destination")]
    public Transform qExitDestination; 

    [Header("Game Balances")]
    public float timeRemaining = 180f; // 3 minutes
    public float karitonMaxHp = 100f;
    
    private float currentHp;
    private int currentCapacityUsed = 0;
    private int accumulatedValue = 0;
    private bool isAutoLoopActive = true;
    private bool minigameEnded = false;

    // Current load in the kariton
    private int currentLoadSmall;
    private int currentLoadMedium;
    private int currentLoadLarge;

    // Total successfully dumped during this minigame
    private int deliveredSmall;
    private int deliveredMedium;
    private int deliveredLarge;
    private int deliveredMoney;

    [Header("Kariton Visual Load")]
    public Transform trashDropPoint;
    public Transform trashHolder;
    public float trashSettleDelay = 0.7f;
    public PhysicsMaterial trashPhysicsMaterial; // optional, high friction / zero bounce

    [Header("Fumble UI")]
    public TextMeshProUGUI fumbleText;

    public enum TrashSize { Small, Medium, Large }

    private List<GameObject> collectedTrash = new List<GameObject>();

    public bool IsAutoLoopActive => isAutoLoopActive;
    
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if(karitonOverloadUI != null) karitonOverloadUI.SetActive(false);
    }

    void Start()
    {
        truckMarker.SetActive(true);
        areaMarker.SetActive(true);
        gameEndPanel.SetActive(false);
        
        // LINK TO GLOBAL STATE: Sync minigame starting health with the GameManager's tracked status
        if (GameManager.Instance != null)
        {
            currentHp = GameManager.Instance.karitonHP;
        }
        else
        {
            currentHp = karitonMaxHp; // Fallback safety
        }

        SetGameplayMode(false);
        UpdateUI();
    }

    void Update()
    {
        if (minigameEnded) return;

        HandleTimer();

        if (isAutoLoopActive && Input.GetKeyDown(KeyCode.Q))
        {
            if (qExitDestination != null && manualMovementScript != null)
            {
                CharacterController cc = manualMovementScript.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;

                manualMovementScript.transform.position = qExitDestination.position;
                manualMovementScript.transform.rotation = qExitDestination.rotation;

                if (cc != null) cc.enabled = true;
                Debug.Log("Toto bailed out and safely teleported to the exit drop zone!");
            }

            SetGameplayMode(false);
        }

        HandleKaritonHp();
    }

    void HandleTimer()
    {
        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            EndMinigameTimeOut();
        }
    }

    void HandleKaritonHp()
    {
        float hpDrain = 0.2f * Time.deltaTime;

        if (currentCapacityUsed > (int)karitonMaxHp)
        {
            hpDrain += 8f * Time.deltaTime; 
        }

        currentHp -= hpDrain;

        // 🔄 LINK TO GLOBAL STATE: Push the real-time damage values back into your main GameManager tracking
        if (GameManager.Instance != null)
        {
            GameManager.Instance.karitonHP = currentHp;
        }

        if (currentHp <= 0)
        {
            currentHp = 0;

            if (GameManager.Instance != null)
                GameManager.Instance.karitonHP = 0f;

            EndMinigameHp();
        }

        UpdateUI();
    }
    
    // NEW — add near HandleKaritonHp()
    public void DamageKariton(float amount)
    {
        if (minigameEnded) return;

        currentHp -= amount;

        if (GameManager.Instance != null)
            GameManager.Instance.karitonHP = currentHp;

        if (currentHp <= 0)
        {
            currentHp = 0;
            if (GameManager.Instance != null)
                GameManager.Instance.karitonHP = 0f;

            EndMinigameHp();
        }

        UpdateUI();
    }

    void EndMinigameHp()
    {
        if (minigameEnded) return;

        minigameEnded = true;
        SetGameplayMode(false);

        Debug.Log("Kariton broke!");

        UpdateEndScreenStats();

        if (gameEndMessage != null)
        {
            gameEndMessage.text = "Your Kariton Broke!";
        }

        if (gameEndPanel != null)
        {
            gameEndPanel.SetActive(true);
        }

        // StartCoroutine(LoadNextSceneAfterDelay());
    }

    private IEnumerator LoadNextSceneAfterDelay()
    {
        yield return new WaitForSeconds(3f);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadNextScene();
        }
        else
        {
            Debug.LogError("GameManager not found.");
        }
    }

    public void AddTrash(TrashSize size)
    {
        int space = 0;
        int cashValue = 0;

        switch (size)
        {
            case TrashSize.Small:
                space = 1;
                cashValue = 5;
                break;

            case TrashSize.Medium:
                space = 2;
                cashValue = 10;
                break;

            case TrashSize.Large:
                space = 4;
                cashValue = 15;
                break;
        }

        currentCapacityUsed += space;
        accumulatedValue += cashValue;
        UpdateUI();
    }

    public void AddTrashItem(ItemData data)
    {
        if (data == null) return;

        currentCapacityUsed += data.capacityCost;
        accumulatedValue += data.cashValue;

        // Count the collected trash based on its value
        switch (data.cashValue)
        {
            case 5:
                currentLoadSmall++;
                break;

            case 10:
                currentLoadMedium++;
                break;

            case 15:
                currentLoadLarge++;
                break;
        }

        UpdateUI();
    }

    private void UpdateEndScreenStats()
    {
        smallTrashCountText.text = deliveredSmall.ToString("00");
        mediumTrashCountText.text = deliveredMedium.ToString("00");
        largeTrashCountText.text = deliveredLarge.ToString("00");

        totalEarnedText.text = deliveredMoney.ToString("000");
    }

    public void SetGameplayMode(bool autoLoop)
    {
        isAutoLoopActive = autoLoop;
        truckMarker.SetActive(!autoLoop);
        areaMarker.SetActive(!autoLoop);
        autoMovementScript.enabled = autoLoop;
        manualMovementScript.enabled = !autoLoop;

        if (firstPersonCamObj != null && thirdPersonCamObj != null)
        {
            firstPersonCamObj.SetActive(autoLoop);
            thirdPersonCamObj.SetActive(!autoLoop);
        }

        if (enterGarbageCollectZone != null)
        {
            enterGarbageCollectZone.SetActive(!autoLoop);
        }

        if (manualMovementScript != null)
        {
            manualMovementScript.isPushingKariton = !autoLoop;

            MonoBehaviour animatorScript = manualMovementScript.GetComponent("TotoAnimatorSc") as MonoBehaviour;
            if (animatorScript != null)
            {
                animatorScript.enabled = !autoLoop; 
            }
        }
        if (pressQtoExitGuide != null)
        {
            pressQtoExitGuide.SetActive(autoLoop);
        }
    }

    public void UnloadAtTruck() 
    {
        if (accumulatedValue <= 0) return;

        int moneyEarnedThisTrip = accumulatedValue; // Store this before it gets reset!

        if (GameManager.Instance != null)
        {
            GameManager.Instance.money += moneyEarnedThisTrip;
            GameManager.Instance.DrainHunger(15f);
        }

        // Permanently record this truck delivery
        deliveredSmall += currentLoadSmall;
        deliveredMedium += currentLoadMedium;
        deliveredLarge += currentLoadLarge;
        deliveredMoney += moneyEarnedThisTrip;

        // Destroy the physical trash in the cart
        foreach (GameObject trash in collectedTrash)
        {
            if (trash != null)
                Destroy(trash);
        }
        collectedTrash.Clear();

        // Empty the kariton counters
        currentLoadSmall = 0;
        currentLoadMedium = 0;
        currentLoadLarge = 0;

        accumulatedValue = 0;
        currentCapacityUsed = 0;
        UpdateUI();

        // --- NEW: SHOW POPUP AND PLAY SFX ---
        ShowMoneyPopup(moneyEarnedThisTrip);

        if (AudioManager.Instance != null && coinsSFX != null)
            AudioManager.Instance.PlaySFX(coinsSFX);
    }

    void ShowMoneyPopup(int amount)
    {
        if (amount <= 0 || moneyPopupPrefab == null || popupAnchor == null) return;

        MoneyPopup popup = Instantiate(moneyPopupPrefab, popupAnchor);
        ((RectTransform)popup.transform).anchoredPosition = Vector2.zero;
        popup.Show($"+₱{amount}");
    }

    void UpdateUI()
    {
        if (timerText)
        {
            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            timerText.text = string.Format("{0:0}:{1:00}", minutes, seconds);
        }

        if (capacityText) capacityText.text = $"Weight: {currentCapacityUsed} / {karitonMaxHp}";
        if (hpText) hpText.text = $"Kariton HP: {Mathf.CeilToInt(currentHp)}%";
        if (earningsText) earningsText.text = $"Cart Value: PHP {accumulatedValue}";
        
        if (currentCapacityUsed >= karitonMaxHp && !gameEndPanel.activeInHierarchy && karitonOverloadUI != null)
        {
            karitonOverloadUI.SetActive(true);
        } else
        {
            karitonOverloadUI.SetActive(false);
        }
    }

    // void RestartDay()
    // {
    //     minigameEnded = true;
    //     Debug.LogError("Kariton broke completely! Handing over control to GameManager to trigger failure...");
        
    //     // 🔄 LINK TO GLOBAL STATE: Let your central GameManager process day failure routine safely
    //     if (GameManager.Instance != null)
    //     {
    //         GameManager.Instance.FailDay();
    //     }
    //     else
    //     {
    //         // Safety fallback if testing in scene isolation without a core bootstrapper
    //         SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    //     }
    // }

    void EndMinigameTimeOut()
    {
        minigameEnded = true;
        SetGameplayMode(false);
        
        Debug.Log("Game Over! The trash gathering shift duration has expired.");

        UpdateEndScreenStats();

        if (gameEndMessage != null)
        {
            gameEndMessage.text = "Done Collecting Garbage!";
        }

        // Visual feedback flash
        if (gameEndPanel != null)
        {
            gameEndPanel.SetActive(true);
        }

        // Wait 2 seconds for feedback screen to display, then jump scenes
        // Invoke(nameof(ReturnToMainWorld), 4f); --go to next scene
    }

    // void ReturnToMainWorld()
    // {

    //     // 🔄 LINK TO GLOBAL STATE: Automatically utilize previous scene names stored safely during load initialization
    //     if (GameManager.Instance != null)
    //     {
    //         GameManager.Instance.LoadNextScene();
    //     }
    //     else
    //     {
    //         Debug.LogError("Critical Error: GameManager instance lost. Falling back to Scene 0.");
    //         SceneManager.LoadScene(0);
    //     }
    // }

    public void DropTrashIntoKariton(GameObject trashPrefab)
    {
        if (trashDropPoint == null || trashHolder == null || trashPrefab == null) return;

        // random spin around Y only, so it starts upright instead of at a random tilt
        GameObject droppedTrash = Instantiate(
            trashPrefab,
            trashDropPoint.position,
            Quaternion.Euler(0f, Random.Range(0f, 360f), 0f)
        );

        Trash trashScript = droppedTrash.GetComponent<Trash>();
        if (trashScript != null)
        {
            trashScript.enabled = false;
        }

        Canvas[] canvases = droppedTrash.GetComponentsInChildren<Canvas>(true);
        foreach (Canvas canvas in canvases)
        {
            canvas.gameObject.SetActive(false);
        }

        Transform ui = droppedTrash.transform.Find("Garbage1canvas");
        if (ui != null)
        {
            ui.gameObject.SetActive(false);
        }

        Collider col = droppedTrash.GetComponent<Collider>();
        if (col == null)
        {
            col = droppedTrash.AddComponent<BoxCollider>();
        }

        col.isTrigger = false;

        if (trashPhysicsMaterial != null)
            col.sharedMaterial = trashPhysicsMaterial;

        Rigidbody rb = droppedTrash.GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = droppedTrash.AddComponent<Rigidbody>();
        }

        rb.isKinematic = false;
        rb.useGravity = true;

        // slow it down so it settles instead of rolling
        rb.linearDamping = 1.5f;
        rb.angularDamping = 10f;
        rb.maxAngularVelocity = 5f;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        StartCoroutine(SettleTrashInKariton(droppedTrash));
    }

    private IEnumerator SettleTrashInKariton(GameObject droppedTrash)
    {
        yield return new WaitForSeconds(trashSettleDelay);

        if (droppedTrash == null) yield break;

        Rigidbody rb = droppedTrash.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        droppedTrash.transform.SetParent(trashHolder, true);

        collectedTrash.Add(droppedTrash);
    }

    public void ShowFumbleMessage(string message, float duration)
    {
        if (fumbleText == null) return;
        StopCoroutine(nameof(FumbleMessageRoutine)); // in case one is already running
        StartCoroutine(FumbleMessageRoutine(message, duration));
    }

    private IEnumerator FumbleMessageRoutine(string message, float duration)
    {
        fumbleText.text = message;
        fumbleText.gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        fumbleText.gameObject.SetActive(false);
    }
}