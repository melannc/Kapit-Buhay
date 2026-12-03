using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float holdDuration = 3f;

    private GameObject currentHighlighted;
    private GameObject selectedObject;

    private bool isHolding;
    private float holdTimer;

    private GameObject failedObject;
    private float failedTimer;
    private const float failDuration = 2f;

    [SerializeField] private RadialHoldFill radialFillUI;
    [SerializeField] private float uiYOffset = 0.3f;    
    public event Action<FoodItem> FoodCollected;

    void Update()
    {
        UpdateHover();
        UpdateHold();
        UpdateFailedState();
    }

    // ----------------------------
    // HOVER SYSTEM
    // ----------------------------
    private void UpdateHover()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePos);

        GameObject hitObject = null;

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            hitObject = hit.collider.gameObject;
            Debug.Log(hitObject.name);
        }

        if (hitObject != currentHighlighted)
        {
            // remove old hover ONLY if not selected
            if (currentHighlighted != null && currentHighlighted != selectedObject)
                SetHighlight(currentHighlighted, Color.black);

            currentHighlighted = hitObject;

            // apply hover only if not selected
            if (currentHighlighted != null &&
                IsFood(currentHighlighted) &&
                currentHighlighted != selectedObject)
            {
                SetHighlight(currentHighlighted, Color.yellow);
            }
        }
    }

    // ----------------------------
    // INPUT (NEW INPUT SYSTEM)
    // ----------------------------
    public void OnClick(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            TrySelect();
        }

        if (context.canceled)
        {
            CancelHold();
        }
    }

    private void TrySelect()
    {
        if (currentHighlighted == null || !IsFood(currentHighlighted))
            return;

        selectedObject = currentHighlighted;

        SetHighlight(selectedObject, new Color(1f, 0.5f, 0f)); // Orange

        isHolding = true;
        holdTimer = 0f;

        if (radialFillUI != null)
        {
            radialFillUI.Show();
        }
    }

    private void CancelHold()
    {
        if (selectedObject == null)
            return;

        if (radialFillUI != null)
        {
            radialFillUI.Hide();
        }

        if (holdTimer < holdDuration)
        {
            SetHighlight(selectedObject, Color.red);

            failedObject = selectedObject;
            failedTimer = failDuration;
        }

        selectedObject = null;
        isHolding = false;
        holdTimer = 0f;
    }

    // ----------------------------
    // HOLD SYSTEM
    // ----------------------------
    private void UpdateHold()
    {
        if (!isHolding || selectedObject == null)
            return;

        if (radialFillUI != null && selectedObject != null)
        {
            Renderer r = selectedObject.GetComponentInChildren<Renderer>();

            if (r != null)
            {
                radialFillUI.transform.position =
                    r.bounds.center + Vector3.up * uiYOffset;
            }

            radialFillUI.SetProgress(holdTimer / holdDuration);
        }

        SetHighlight(selectedObject, new Color(1f, 0.5f, 0f));

        holdTimer += Time.deltaTime;

        if (holdTimer >= holdDuration)
        {
            if (radialFillUI != null)
            {
                radialFillUI.Hide();
            }

            SetHighlight(selectedObject, Color.green);

            FoodItem food = selectedObject.GetComponent<FoodItem>();

            if (food != null && food.itemData != null)
            {
                GlobalInventory.Instance.AddItem(food.itemData);
                Debug.Log($"Collected {food.itemData.itemName}");
                GlobalInventory.Instance.PrintInventory();

                FoodCollected?.Invoke(food);
            }
            else
            {
                Debug.LogWarning($"No FoodItem or ItemData assigned on {selectedObject.name}");
            }

            Destroy(selectedObject);

            selectedObject = null;
            isHolding = false;
            holdTimer = 0f;
        }
    }

    private void UpdateFailedState()
    {
        if (failedObject == null)
            return;

        failedTimer -= Time.deltaTime;

        if (failedTimer <= 0f)
        {
            SetHighlight(failedObject, Color.black);

            failedObject = null;
        }
    }

    // ----------------------------
    // TAG CHECK
    // ----------------------------
    private bool IsFood(GameObject obj)
    {
        return obj.GetComponent<FoodItem>() != null;
    }

    // ----------------------------
    // EMISSION HIGHLIGHT
    // ----------------------------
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

    public void SetInteractionCamera(Camera newCamera)
    {
        if (newCamera == null)
            return;

        mainCamera = newCamera;
    }
}
