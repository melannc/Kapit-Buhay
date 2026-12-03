using UnityEngine;

public class RepairSceneScrap : MonoBehaviour, IInteractable
{
    [HideInInspector]
    public ItemData itemData;

    private bool isCarried;
    [SerializeField] private RepairCarryManager carryManager;

    public void OnPlayerEnter()
    {
        if (isCarried) return;
    }

    public void OnPlayerExit()
    {
    }

    public void Interact()
    {
        if (isCarried) return;

        if (carryManager == null)
            return;

        if (carryManager.HasItem())
            return;

        carryManager.Pickup(this);
    }

    public void AttachToPlayer(
        Transform carryPoint)
    {
        isCarried = true;

        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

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
    }
}