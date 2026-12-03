using UnityEngine;
using System.Collections;

public class WheelbarrowInteractable : MonoBehaviour, IInteractable
{
    [Header("References")]
    public Transform carryPoint;
    public GameObject promptPanel;      // "Press F to carry" — shown when nearby, not carrying
    public GameObject letGoPromptPanel; // "Press Z to let go" — shown while carrying
    public GameObject depositPromptPanel; // “Press F to put debris”

    [Header("Lift Animation Timing")]
    public float liftAnimationDuration = 1.2f;

    private bool isCarried = false;
    private bool isBusy = false;
    private TotoMovementSc movementScript;
    private Transform originalParent;
    public Transform debrisCargoPoint;

    void Awake()
    {
        originalParent = transform.parent;

        if (letGoPromptPanel != null)
            letGoPromptPanel.SetActive(false); // NEW — hidden by default
    }

    void Update()
    {
        if (isCarried && !isBusy && Input.GetKeyDown(KeyCode.Z))
        {
            PutDown();
        }
    }

    public void OnPlayerEnter()
    {
        if (isBusy || isCarried) return;

        if (movementScript == null)
            movementScript = FindFirstObjectByType<TotoMovementSc>();

        bool isHoldingDebris = movementScript != null &&
                            movementScript.isCarryingDebris;

        if (promptPanel != null)
            promptPanel.SetActive(!isHoldingDebris);

        if (depositPromptPanel != null)
            depositPromptPanel.SetActive(isHoldingDebris);
    }

    public void OnPlayerExit()
    {
        if (promptPanel != null)
            promptPanel.SetActive(false);

        if (depositPromptPanel != null)
            depositPromptPanel.SetActive(false);
    }

    public void Interact()
    {
        if (isBusy) return;

        if (movementScript == null)
            movementScript = FindFirstObjectByType<TotoMovementSc>();

        if (movementScript == null) return;

        // Holding debris: place it in the wheelbarrow instead of picking it up.
        if (movementScript.isCarryingDebris && movementScript.carriedDebris != null)
        {
            if (PlaceDebrisInWheelbarrow())
            {
                if (depositPromptPanel != null)
                    depositPromptPanel.SetActive(false);

                if (promptPanel != null)
                    promptPanel.SetActive(true);
            }

            return;
        }
        // Empty hands: retain the existing wheelbarrow pickup behavior.
        if (isCarried) return;

        StartCoroutine(PickUpRoutine());
    }

    IEnumerator PickUpRoutine()
    {
        if (movementScript == null)
            movementScript = FindFirstObjectByType<TotoMovementSc>();

        if (movementScript == null || carryPoint == null) yield break;

        isBusy = true;

        if (promptPanel != null)
            promptPanel.SetActive(false);

        movementScript.isLiftingWB = true;

        yield return new WaitForSeconds(liftAnimationDuration);

        movementScript.isLiftingWB = false;
        isCarried = true;
        movementScript.isPushingWB = true;

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        transform.SetParent(carryPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        isBusy = false;

        // NEW — show the "let go" hint now that carrying has started
        if (letGoPromptPanel != null)
            letGoPromptPanel.SetActive(true);
    }

    void PutDown()
    {
        isCarried = false;

        if (movementScript != null)
            movementScript.isPushingWB = false;

        transform.SetParent(originalParent);

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        // NEW — hide the "let go" hint once dropped
        if (letGoPromptPanel != null)
            letGoPromptPanel.SetActive(false);
    }

    private bool PlaceDebrisInWheelbarrow()
    {
        if (debrisCargoPoint == null)
        {
            Debug.LogWarning("DebrisCargoPoint is not assigned on the wheelbarrow.");
            return false;
        }

        DebrisCollectible debris = movementScript.carriedDebris;
        if (debris == null) return false;

        // Points update only when debris is successfully placed in the wheelbarrow.
        if (DemolitionInventory.Instance == null ||
            !DemolitionInventory.Instance.TryAddDebris(debris.itemData))
        {
            return false;
        }

        debris.transform.SetParent(debrisCargoPoint, false);
        debris.transform.localPosition = Vector3.zero;
        debris.transform.localRotation = Quaternion.identity;

        movementScript.carriedDebris = null;
        movementScript.isCarryingDebris = false;

        return true;
    }

    public void ClearCargoVisual()
{
    if (debrisCargoPoint == null) return;

    for (int i = debrisCargoPoint.childCount - 1; i >= 0; i--)
    {
        Destroy(debrisCargoPoint.GetChild(i).gameObject);
    }
}
}