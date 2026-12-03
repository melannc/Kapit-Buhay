using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlateFoodInteractor : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform selectedFoodSpawnPoint;
    [SerializeField] private float holdDuration = 3f;

    private GameObject currentHighlighted;
    private GameObject selectedObject;

    private bool isHolding;
    private float holdTimer;

    private bool isEating = false;
    private GameObject currentFoodOnPlate;

    public AudioClip chewSFX;

    [Header("Fullness Popup")]
    public MoneyPopup fullnessPopupPrefab;   // can be the same prefab as the money popup
    public RectTransform fullnessPopupAnchor; // empty UI object next to the fullness bar
    public float biteRestoreAmount = 4f;
    public string fullnessLabelEnglish = "Fullness";
    public string fullnessLabelTagalog = "Busog";

    private int remainingBites;

    [SerializeField] private TextMeshProUGUI fullSub;

    [SerializeField] private RadialHoldFill radialFillUI;
    [SerializeField] private Vector3 uiOffset = new Vector3(0, .3f, 0);
    public void SetEatingEnabled(bool state)
    {
        enabled = state;
    }
    private void Update()
    {
        UpdateHover();
        UpdateHold();
        CheckSkipKey();

        if (GameManager.Instance != null)
        {
            SetFullHungerUI(GameManager.Instance.IsHungerFull());
        }
    }

    private void UpdateHover()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePos);

        GameObject hitObject = null;

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            hitObject = hit.collider.gameObject;
        }

        if (hitObject != currentHighlighted)
        {
            if (currentHighlighted != null &&
                currentHighlighted != selectedObject)
            {
                SetHighlight(currentHighlighted, Color.black);
            }

            currentHighlighted = hitObject;

            if (currentHighlighted != null &&
                IsFood(currentHighlighted))
            {
                SetHighlight(currentHighlighted, Color.yellow);
            }
        }
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        // mouse released: stop filling the radial
        if (context.canceled)
        {
            if (isHolding)
                CancelHold();
            return;
        }

        if (!context.started)
            return;

        Debug.Log("CLICK RECEIVED");

        if (isEating)
        {
            BiteFood();
        }
        else
        {
            TrySelect();
        }
    }

    private void TrySelect()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsHungerFull())
        {
            Debug.Log("Cannot eat anymore. Hunger is full.");
            SetFullHungerUI(true);

            Invoke(nameof(LeaveEatingMinigame), 2.5f);
            return;
        }

        if (isEating)
            return;

        if (currentHighlighted == null || !IsFood(currentHighlighted))
            return;

        SetFullHungerUI(false);

        selectedObject = currentHighlighted;

        SetHighlight(selectedObject, new Color(1f, 0.5f, 0f));

        isHolding = true;
        holdTimer = 0f;

        if (radialFillUI != null)
        {
            radialFillUI.Show();
        }
    }

    private void CancelHold()
    {
        if (radialFillUI != null)
        {
            radialFillUI.Hide();
        }

        // put the highlight back: yellow if the mouse is still on it, otherwise off
        if (selectedObject != null)
        {
            SetHighlight(selectedObject,
                selectedObject == currentHighlighted ? Color.yellow : Color.black);
        }

        selectedObject = null;
        isHolding = false;
        holdTimer = 0f;
    }

    private void UpdateHold()
    {
        if (!isHolding || selectedObject == null)
            return;

        // the mouse moved off the food: cancel
        if (currentHighlighted != selectedObject)
        {
            CancelHold();
            return;
        }

        // Move UI above selected food
        if (radialFillUI != null)
        {
            Renderer r = selectedObject.GetComponentInChildren<Renderer>();

            if (r != null)
            {
                radialFillUI.transform.position =
                    r.bounds.center +
                    Vector3.up * (r.bounds.extents.y + 0.05f);
            }

            radialFillUI.SetProgress(holdTimer / holdDuration);
        }

        holdTimer += Time.deltaTime;

        if (holdTimer >= holdDuration)
        {
            if (radialFillUI != null)
            {
                radialFillUI.Hide();
            }

            PlaceFood(selectedObject);

            selectedObject = null;
            isHolding = false;
            holdTimer = 0f;
        }
    }
    private void PlaceFood(GameObject food)
    {
        if (radialFillUI != null)
        {
            radialFillUI.Hide();
        }

        food.transform.SetParent(selectedFoodSpawnPoint);

        food.transform.position = selectedFoodSpawnPoint.position;
        food.transform.rotation = selectedFoodSpawnPoint.rotation;

        SetHighlight(food, Color.green);

        FoodItem foodItem = food.GetComponent<FoodItem>();

        if (foodItem != null)
        {
            GlobalInventory.Instance.RemoveItem(foodItem.itemData);

            remainingBites = GetBiteCount(foodItem.itemData.itemName);

            currentFoodOnPlate = food;
            isEating = true;

            Debug.Log($"{foodItem.itemData.itemName} requires {remainingBites} bites.");
        }

        Collider col = food.GetComponent<Collider>();
        if (col != null)
            col.enabled = false;
    }

    private bool IsFood(GameObject obj)
    {
        return obj.GetComponent<FoodItem>() != null;
    }

    private void SetHighlight(GameObject obj, Color color)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();

        foreach (Renderer r in renderers)
        {
            foreach (Material mat in r.materials)
            {
                if (!mat.HasProperty("_EMISSION_COLOR"))
                    continue;

                mat.SetColor("_EMISSION_COLOR", color * 3f);
            }
        }
    }

    private int GetBiteCount(string foodName)
    {
        switch (foodName)
        {
            case "Apple": return 1;
            case "Chicken": return 3;
            case "Biscuit": return 4;
            case "BBQ1": return 5;
            default: return 1;
        }
    }

    private void BiteFood()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsHungerFull())
        {
            Debug.Log("Hunger is full — stopping bites.");
            SetFullHungerUI(true);
            Invoke(nameof(LeaveEatingMinigame), 2.5f);
            return;
        }

        if (!isEating || currentFoodOnPlate == null)
            return;

        remainingBites--;
        AudioManager.Instance?.PlaySFX(chewSFX);

        // restore hunger and work out how much was actually gained (the bar caps at 100)
        float before = GameManager.Instance.hunger;
        GameManager.Instance.RestoreHunger(biteRestoreAmount);
        float gained = GameManager.Instance.hunger - before;

        ShowFullnessPopup(Mathf.RoundToInt(gained));

        Debug.Log($"Bite! Remaining: {remainingBites}");

        if (GameManager.Instance != null && GameManager.Instance.IsHungerFull())
        {
            Debug.Log("Bite filled hunger bar completely! Initializing exit timer sequence...");
            SetFullHungerUI(true);
            Invoke(nameof(LeaveEatingMinigame), 2.5f);
            return;
        }

        if (remainingBites <= 0)
        {
            FinishEating();
        }
    }

    // Floating "+4 Fullness" next to the bar
    private void ShowFullnessPopup(int amount)
    {
        if (amount <= 0 || fullnessPopupPrefab == null || fullnessPopupAnchor == null) return;

        string label = (LanguageSettings.Current == Language.English)
            ? fullnessLabelEnglish
            : fullnessLabelTagalog;

        MoneyPopup popup = Instantiate(fullnessPopupPrefab, fullnessPopupAnchor);
        ((RectTransform)popup.transform).anchoredPosition = Vector2.zero;
        popup.Show($"+{amount} {label}");
    }

    private void FinishEating()
    {
        Destroy(currentFoodOnPlate);

        currentFoodOnPlate = null;
        isEating = false;

        FindFirstObjectByType<FoodSpawner>()?.RefillFoods();

        Debug.Log("Finished eating.");
    }

    private void SetFullHungerUI(bool state)
    {
        if (fullSub == null) return;

        fullSub.enabled = state;
    }

    private void LeaveEatingMinigame()
    {
        if (GameManager.Instance != null)
        {
            SetFullHungerUI(false);
            GameManager.Instance.LoadNextScene();
        }
        else
        {
            Debug.LogError("GameManager not found in scene context! Escape failed.");
        }
    }

    private void CheckSkipKey()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadNextScene();
            }
        }
    }
}