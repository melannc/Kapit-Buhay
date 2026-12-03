using System.Collections.Generic;
using UnityEngine;

public class FoodCollectionManager : MonoBehaviour
{
    public static FoodCollectionManager Instance;

    public List<string> collectedFoods = new List<string>();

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

    public void AddFood(string foodName)
    {
        collectedFoods.Add(foodName);

        Debug.Log("Collected: " + foodName);

        Debug.Log("=== FOOD INVENTORY ===");

        foreach (string food in collectedFoods)
        {
            Debug.Log(food);
        }

        Debug.Log("=====================");
    }
}