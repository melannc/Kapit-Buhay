using UnityEngine;

public class TutorialPopup : MonoBehaviour
{
    public GameObject tutorialPanel;
    public string tutorialKey = "HasSeenTutorial_Minigame1"; // unique per minigame

    void Start()
    {
        // First time playing? Show tutorial
        if (PlayerPrefs.GetInt(tutorialKey, 0) == 0)
        {
            Cursor.visible = true;
            ShowTutorial();
        }
    }

    void ShowTutorial()
    {
        tutorialPanel.SetActive(true);
        Time.timeScale = 0f;    // pause game while tutorial shows
    }

    public void CloseTutorial()
    {
        tutorialPanel.SetActive(false);
        Time.timeScale = 1f;    // resume game

        // Remember that player has seen this tutorial
        PlayerPrefs.SetInt(tutorialKey, 1);
        PlayerPrefs.Save();
    }
}