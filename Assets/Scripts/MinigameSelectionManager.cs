using UnityEngine;

public class MinigameSelectionManager : MonoBehaviour
{
    public GameObject selectionUI;
    public GameObject minigame1Assets;
    public GameObject minigame2Assets;

    private void Awake()
    {
        minigame1Assets.SetActive(false);
        minigame2Assets.SetActive(false);
    }

    public void SelectEat()
    {
        Debug.Log("SELECT EAT CLICKED");
        selectionUI.SetActive(false);
        minigame1Assets.SetActive(true);
    }

    public void SelectKR()
    {
        selectionUI.SetActive(false);
        minigame2Assets.SetActive(true);
    }
}