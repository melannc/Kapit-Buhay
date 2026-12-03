using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuSc : MonoBehaviour
{
    public void OnClikNewGame()
    {
        SceneManager.LoadScene("TotoMovementAnimation");
    }
}
