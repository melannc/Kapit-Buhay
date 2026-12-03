using UnityEngine;

public class FamilyHungerManager : MonoBehaviour
{
    public static FamilyHungerManager Instance { get; private set; }

    [System.Serializable]
    public class FamilyHunger
    {
        public FamilyMemberId member;
        [Range(0f, 100f)] public float hunger = 50f;
        public float dailyDrainAmount = 10f;
    }

    public FamilyHunger[] familyMembers;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public float GetHunger(FamilyMemberId member)
    {
        FamilyHunger data = FindMember(member);
        return data != null ? data.hunger : 0f;
    }

    public void RestoreHunger(FamilyMemberId member, float amount)
    {
        FamilyHunger data = FindMember(member);
        if (data == null) return;

        data.hunger = Mathf.Clamp(data.hunger + amount, 0f, 100f);
    }

    public void DrainAllForNewDay()
    {
        foreach (FamilyHunger data in familyMembers)
            data.hunger = Mathf.Clamp(data.hunger - data.dailyDrainAmount, 0f, 100f);
    }

    private FamilyHunger FindMember(FamilyMemberId member)
    {
        foreach (FamilyHunger data in familyMembers)
            if (data.member == member)
                return data;

        return null;
    }
}