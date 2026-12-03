using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Scene Sequence")]
    public string[] sceneSequence;      // ← change to string[]
    private int currentSceneIndex = 0;
    private string previousScene;
    private bool autosaveAfterSceneLoad;

    [Header("Player State")]
    public int currentDay = 1;
    public string currentPhase = "Morning";

    [Header("Hunger, Kariton HP, Morality, Money")]
    public float hunger = 50f;
    public float karitonHP = 75f;
    public float morality = 0f;
    public int money = 0;

    [Header("Daily Task Flags")]
    public bool hasEaten = false;
    public bool karitonRepaired = false;

    [Header("Scene Names")]
    public string morningSceneName = "[D103]Morning-FR";

    [Header("UI Panels")]
    // Drag your Fail UI Panel into this slot in the Inspector
    public GameObject failDayUIPanel;  

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    public void LoadNextScene()
    {
        if (sceneSequence == null || sceneSequence.Length == 0)
        {
            Debug.LogWarning("No scene sequence assigned!");
            return;
        }

        if (currentSceneIndex >= sceneSequence.Length)
        {
            Debug.Log("No more scenes!");
            return;
        }

        string nextSceneName = sceneSequence[currentSceneIndex];
        autosaveAfterSceneLoad = IsSceneInSequence(nextSceneName);
        currentSceneIndex++;

        SceneManager.LoadScene(nextSceneName);
    }

    bool IsSceneInSequence(string sceneName)
    {
        if (sceneSequence == null) return false;

        for (int i = 0; i < sceneSequence.Length; i++)
        {
            if (sceneSequence[i] == sceneName)
                return true;
        }

        return false;
    }

    public void GoToSceneIndex(int index)
    {
        if (index < 0 || index >= sceneSequence.Length)
        {
            Debug.LogWarning($"Scene index {index} is out of range!");
            return;
        }

        SetCurrentSceneIndex(index + 1);
        SceneManager.LoadScene(sceneSequence[index]);
    }

    public void GoToMinigame(string minigameName)
    {
        previousScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(minigameName);
    }

    public void ReturnFromMinigame()
    {
        SceneManager.LoadScene(previousScene);
    }

    public void ResetSequence()
    {
        currentSceneIndex = 0;
    }

    public void ResetForNewGame()
    {
        currentSceneIndex = 1;

        currentDay = 1;
        currentPhase = "Morning";

        hunger = 50f;
        karitonHP = 75f;
        morality = 100f;
        money = 0;

        hasEaten = false;
        karitonRepaired = false;

        if(GlobalInventory.Instance != null)
            GlobalInventory.Instance.ResetToStartingInventory();

        Time.timeScale = 1f;

    }


// ── Hunger ────────────────────────────────────────────────

    public void RestoreHunger(float amount)
    {
        hunger = Mathf.Clamp(hunger + amount, 0f, 100f);
        CheckHunger();
    }

    public void DrainHunger(float amount)
    {
        hunger = Mathf.Clamp(hunger - amount, 0f, 100f);
        CheckHunger();
    }

    void CheckHunger()
    {
        if (hunger <= 0f)
            FailDay();
    }

    public void addMorality()
    {
            morality += 1f;
    }

    public void subMorality()    {
            morality -= 1f;
    }
    
    public bool IsHungerFull()
    {
        return hunger >= 100f;
    }

    // ── Kariton HP ────────────────────────────────────────────

    public void DamageKariton(float amount)
    {
        karitonHP = Mathf.Clamp(karitonHP - amount, 0f, 100f);
        Debug.Log($"Kariton HP: {karitonHP}");
    }

    public void RepairKaritonHP(float amount)
    {
        karitonHP = Mathf.Clamp(karitonHP + amount, 0f, 100f);
        Debug.Log($"Kariton HP: {karitonHP}");
    }

    // ── Day Management ────────────────────────────────────────

    public void FailDay()
    {
        // Instead of loading the scene instantly, start the timed sequence
        StartCoroutine(FailDaySequence());
    }

    private System.Collections.IEnumerator FailDaySequence()
    {
        Debug.Log($"Day {currentDay} failed! Displaying UI for 5 seconds.");

        // 1. Show the UI Panel
        if (failDayUIPanel != null)
        {
            failDayUIPanel.SetActive(true);
        }

        // 2. Adjust data states
        hunger = 25f;
        ResetDailyFlags();

        // 3. Pause execution right here for 5 real-time seconds
        yield return new WaitForSeconds(5f);

        // 4. Hide the panel right before changing scenes (good practice for persistent managers)
        if (failDayUIPanel != null)
        {
            failDayUIPanel.SetActive(false);
        }

        // 5. Load the morning scene
        SceneManager.LoadScene(morningSceneName);
    }

    public void StartNewDay()
    {
        currentDay++;
        currentPhase = "Morning";
        ResetDailyFlags();
        Debug.Log($"Day {currentDay} started. Hunger: {hunger}");
    }

    void ResetDailyFlags()
    {
        hasEaten = false;
        karitonRepaired = false;
    }

    // ── Tasks ─────────────────────────────────────────────────

    public void CompleteEating(float restoreAmount)
    {
        hasEaten = true;
        RestoreHunger(restoreAmount);
        Debug.Log($"Ate food. Hunger: {hunger}");
    }

    public void CompleteKaritonRepair()
    {
        karitonRepaired = true;
        DrainHunger(5f);
        RepairKaritonHP(15f);
        Debug.Log("Kariton repaired!");
    }

    public void CompleteTask(float hungerDrain, float moneyEarned = 0f)
    {
        DrainHunger(hungerDrain);
        if (moneyEarned > 0f)
        {
            money += Mathf.RoundToInt(moneyEarned);
            Debug.Log($"Earned {moneyEarned}. Total: {money}");
        }
    }

     // ── Legacy ────────────────────────────────────────────────

    public void EatFood(float amount) => RestoreHunger(amount);
    public void Work(float amount) => DrainHunger(amount);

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
        HandleCursor(scene.name);

        if (!autosaveAfterSceneLoad || !IsSceneInSequence(scene.name)) return;

        autosaveAfterSceneLoad = false;
        SaveSystem.SaveGame(SaveSystem.AutosaveSlot);
    }

    void HandleCursor(string sceneName)
    {
        if (sceneName == "Environment Build")
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            // 1. Confine the mouse so it cannot leave the game window edges
            Cursor.lockState = CursorLockMode.Confined;
            
            // 2. Keep it visible so the player can see where they are clicking
            Cursor.visible = true; 
        }
    }

    public int GetCurrentSceneIndex()
    {
        return currentSceneIndex;
    }

    public void SetCurrentSceneIndex(int index)
    {
        currentSceneIndex = Mathf.Clamp(index, 0, sceneSequence.Length);
    }

    public void EndingAddMorality()
    {
        morality += 100f;
    }

    public void EndingSubtractMorality()
    {
        morality -= 100f;
    }

    public void EndingAddMoney()
    {
        money += 1000;
    }

    public void EndingSubtractMoney()
    {
        money -= 1000;
    }
}
