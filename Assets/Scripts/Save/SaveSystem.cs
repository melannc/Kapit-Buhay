using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SaveSystem
{
    public const int MaxSlots = 3;
    public const int AutosaveSlot = 1;

    static string GetSavePath(int slot)
    {
        if (slot < 1 || slot > MaxSlots) return null;
        return Path.Combine(Application.persistentDataPath, $"save_slot_{slot}.json");
    }

    public static bool HasSaveFile(int slot)
    {
        string path = GetSavePath(slot);
        return !string.IsNullOrEmpty(path) && File.Exists(path);
    }

    public static SaveData GetSaveInfo(int slot)
    {
        string path = GetSavePath(slot);
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
        return JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
    }

    public static void SaveGame(int slot)
    {
        GameManager gm = GameManager.Instance;
        string path = GetSavePath(slot);
        if (gm == null || string.IsNullOrEmpty(path)) return;

        SaveData data = new SaveData
        {
            slotNumber = slot,
            savedAt = DateTime.Now.ToString("MMM dd, yyyy - hh:mm tt"),
            sceneName = SceneManager.GetActiveScene().name,
            currentSceneIndex = gm.GetCurrentSceneIndex(),
            currentDay = gm.currentDay,
            currentPhase = gm.currentPhase,
            hunger = gm.hunger,
            karitonHP = gm.karitonHP,
            morality = gm.morality,
            money = gm.money,
            hasEaten = gm.hasEaten,
            karitonRepaired = gm.karitonRepaired
        };

        TotoMovementSc player = UnityEngine.Object.FindFirstObjectByType<TotoMovementSc>();
        if (player != null)
        {
            data.playerPosition = player.transform.position;
            data.playerYRotation = player.transform.eulerAngles.y;
        }

        if (GlobalInventory.Instance != null)
            data.inventory = GlobalInventory.Instance.GetSaveItems();

        File.WriteAllText(path, JsonUtility.ToJson(data, true));
        Debug.Log($"Saved Slot {slot}: {path}");
    }

    public static void LoadGame(int slot)
    {
        string path = GetSavePath(slot);
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;

        SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path));
        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        gm.SetCurrentSceneIndex(data.currentSceneIndex);
        gm.currentDay = data.currentDay;
        gm.currentPhase = data.currentPhase;
        gm.hunger = data.hunger;
        gm.karitonHP = data.karitonHP;
        gm.morality = data.morality;
        gm.money = data.money;
        gm.hasEaten = data.hasEaten;
        gm.karitonRepaired = data.karitonRepaired;

        if (GlobalInventory.Instance != null)
            GlobalInventory.Instance.LoadSaveItems(data.inventory);

        Time.timeScale = 1f;
        SceneManager.sceneLoaded += ApplyLoadedPosition;
        SceneManager.LoadScene(data.sceneName);

        void ApplyLoadedPosition(Scene scene, LoadSceneMode mode)
        {
            SceneManager.sceneLoaded -= ApplyLoadedPosition;

            TotoMovementSc player = UnityEngine.Object.FindFirstObjectByType<TotoMovementSc>();
            if (player == null) return;

            CharacterController controller = player.GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;

            player.transform.position = data.playerPosition;
            player.transform.rotation = Quaternion.Euler(0f, data.playerYRotation, 0f);

            if (controller != null) controller.enabled = true;
        }
    }

    public static void DeleteSave(int slot)
    {
        string path = GetSavePath(slot);

        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            Debug.LogWarning("No save file to delete in slot " + slot);
            return;
        }

        File.Delete(path);
        Debug.Log("Deleted save slot " + slot);
    }
}