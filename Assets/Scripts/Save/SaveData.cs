using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveData
{
    public int slotNumber;
    public string savedAt;
    public string sceneName;
    public int currentSceneIndex;

    public int currentDay;
    public string currentPhase;
    public float hunger;
    public float karitonHP;
    public float morality;
    public int money;

    public bool hasEaten;
    public bool karitonRepaired;

    public Vector3 playerPosition;
    public float playerYRotation;

    public List<SavedItem> inventory = new List<SavedItem>();
}

[Serializable]
public class SavedItem
{
    public string itemID;
    public int count;
}