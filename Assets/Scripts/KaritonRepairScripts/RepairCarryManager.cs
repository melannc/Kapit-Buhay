using UnityEngine;

public class RepairCarryManager : MonoBehaviour
{
    [SerializeField]
    private Transform carryPoint;

    private RepairSceneScrap carriedScrap;

    public bool HasItem()
    {
        return carriedScrap != null;
    }

    public void Pickup(RepairSceneScrap scrap)
    {
        if (scrap == null) return;

        carriedScrap = scrap; // 🔥 THIS IS THE CRITICAL LINE

        scrap.AttachToPlayer(carryPoint);
    }

    public ItemData GetHeldScrap()
    {
        return carriedScrap != null
            ? carriedScrap.itemData
            : null;
    }

    public void DestroyHeldScrap()
    {
        if (carriedScrap != null)
        {
            Destroy(carriedScrap.gameObject);
            carriedScrap = null;
        }
    }
}