using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SceneBooter : MonoBehaviour
{
    public TextMeshProUGUI sceneNameText;
    public TextMeshProUGUI crouchStatusText;
    public TextMeshProUGUI fpsText;
    public TextMeshProUGUI mouseLatencyText;
    public TextMeshProUGUI hungerText;
    
    [Header("New Debug Stats")]
    public TextMeshProUGUI moralityText;
    public TextMeshProUGUI moneyText;

    [Header("For Endings")]
    public GameObject addMoralityButton;
    public GameObject subtractMoralityButton;
    public GameObject addMoneyButton;
    public GameObject subtractMoneyButton;
    

    // --- NEW: ALWAYS-VISIBLE BUILD VERSION LABEL ---
    [Header("Build Version (always visible)")]
    public TextMeshProUGUI versionText;
    public string buildVersion = "Development Build v0.8";

    private TotoMovementSc playerMovement;
    private bool debugVisible = false;

    private float deltaTime = 0f;
    private float mouseLatency = 0f;
    private float lastMouseX;
    private float lastMouseY;

    void Awake()
    {
        if (FindObjectsByType<SceneBooter>(FindObjectsSortMode.None).Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
        SetDebugVisible(false);

        // NEW: set once, stays visible regardless of debug toggle
        // if (versionText != null)
        // {
        //     versionText.text = buildVersion;
        //     versionText.gameObject.SetActive(true);
        // }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (sceneNameText != null)
            sceneNameText.text = "Scene Name: " + scene.name;

        playerMovement = FindFirstObjectByType<TotoMovementSc>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            debugVisible = !debugVisible;
            SetDebugVisible(debugVisible);
        }

        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;

        float currentMouseX = Input.mousePosition.x;
        float currentMouseY = Input.mousePosition.y;
        if (currentMouseX != lastMouseX || currentMouseY != lastMouseY)
            mouseLatency = Time.unscaledDeltaTime * 1000f;
        lastMouseX = currentMouseX;
        lastMouseY = currentMouseY;

        if (!debugVisible) return;

        float fps = 1f / deltaTime;
        if (fpsText != null)
            fpsText.text = $"FPS: {Mathf.RoundToInt(fps)}";

        if (mouseLatencyText != null)
            mouseLatencyText.text = $"Latency: {mouseLatency:F1}ms";

        if (crouchStatusText != null)
        {
            if (playerMovement != null)
                crouchStatusText.text = "Crouching: " + playerMovement.isCrouched;
            else
                crouchStatusText.text = "Crouching: N/A";
        }

        if (hungerText != null && GameManager.Instance != null)
            hungerText.text = $"Hunger: {GameManager.Instance.hunger:F1}";

        if (GameManager.Instance != null)
        {
            if (moralityText != null)
                moralityText.text = $"Morality: {GameManager.Instance.morality:F1}";

            if (moneyText != null)
                moneyText.text = $"Money: PHP {GameManager.Instance.money}";
        }
    }

    void SetDebugVisible(bool visible)
    {
        if (sceneNameText != null) sceneNameText.gameObject.SetActive(visible);
        if (crouchStatusText != null) crouchStatusText.gameObject.SetActive(visible);
        if (fpsText != null) fpsText.gameObject.SetActive(visible);
        if (mouseLatencyText != null) mouseLatencyText.gameObject.SetActive(visible);
        if (hungerText != null) hungerText.gameObject.SetActive(visible);
        
        if (moralityText != null) moralityText.gameObject.SetActive(visible);
        if (moneyText != null) moneyText.gameObject.SetActive(visible);

        if (addMoralityButton != null) addMoralityButton.SetActive(visible);
        if (subtractMoralityButton != null) subtractMoralityButton.SetActive(visible);
        if (addMoneyButton != null) addMoneyButton.SetActive(visible);
        if (subtractMoneyButton != null) subtractMoneyButton.SetActive(visible);

        // versionText is intentionally NOT included here — stays visible always
    }
}