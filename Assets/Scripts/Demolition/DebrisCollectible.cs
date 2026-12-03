using System.Collections;
using UnityEngine;

public class DebrisCollectible : MonoBehaviour, IInteractable
{
    public ItemData itemData;
    public string promptPanelName = "InteractDemolition";
    public float failCooldown = 3f;

    private GameObject promptPanel;
    private HighlightOutline highlight;
    private bool onCooldown = false;

    void Start()
    {
        promptPanel = FindPromptPanel();
        if (promptPanel != null)
            promptPanel.SetActive(false);

        highlight = GetComponent<HighlightOutline>();
    }

    public void OnPlayerEnter()
    {
        if (onCooldown) return;
        if (IsInventoryFull())
        {
            DemolitionInventory.Instance.ShowFullMessage();
            return;
        }

        if (promptPanel == null)
            promptPanel = FindPromptPanel();

        if (promptPanel != null)
            promptPanel.SetActive(true);

        if (highlight != null)
            highlight.SetHighlight(true);
    }

    public void OnPlayerExit()
    {
        if (promptPanel != null)
            promptPanel.SetActive(false);

        if (highlight != null)
            highlight.SetHighlight(false);
    }

    public void Interact()
    {
        if (onCooldown || itemData == null) return;
        if (IsInventoryFull())
        {
            DemolitionInventory.Instance.ShowFullMessage();
            return;
        }

        DemolitionMinigameManager manager = FindFirstObjectByType<DemolitionMinigameManager>();
        if (manager == null)
        {
            Debug.LogWarning("No DemolitionMinigameManager found in scene!");
            return;
        }

        if (promptPanel != null)
            promptPanel.SetActive(false);

        manager.StartMinigame(this);
    }

    public void OnMinigameSuccess(Transform holdPoint)
    {
        if (holdPoint == null)
        {
            Debug.LogWarning("DebrisHoldPoint is not assigned on DemolitionMinigameManager.");
            return;
        }

        if (highlight != null)
            highlight.SetHighlight(false);

        foreach (Collider debrisCollider in GetComponentsInChildren<Collider>())
            debrisCollider.enabled = false;

        foreach (Rigidbody debrisRigidbody in GetComponentsInChildren<Rigidbody>())
        {
            debrisRigidbody.linearVelocity = Vector3.zero;
            debrisRigidbody.angularVelocity = Vector3.zero;
            debrisRigidbody.isKinematic = true;
            debrisRigidbody.useGravity = false;
        }

        transform.SetParent(holdPoint, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }

    public void OnMinigameFail()
    {
        StartCoroutine(CooldownRoutine());
    }

    private IEnumerator CooldownRoutine()
    {
        onCooldown = true;
        yield return new WaitForSeconds(failCooldown);
        onCooldown = false;
    }

    private bool IsInventoryFull()
    {
        if (DemolitionInventory.Instance == null) return false;
        return DemolitionInventory.Instance.CarriedPoints >= DemolitionInventory.Instance.carryCapacity;
    }

    private GameObject FindPromptPanel()
    {
        GameObject found = GameObject.Find(promptPanelName);
        if (found != null) return found;

        foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (t.name == promptPanelName && t.gameObject.scene.isLoaded)
                return t.gameObject;
        }

        return null;
    }
}