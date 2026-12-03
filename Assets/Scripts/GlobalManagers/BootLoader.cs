using UnityEngine;
using System.Collections;

public class BootLoader : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(Boot());
    }

    IEnumerator Boot()
    {
        yield return new WaitForSeconds(2f);  // wait half a second

        if (GameManager.Instance != null)
            GameManager.Instance.LoadNextScene();
        else
            Debug.LogError("GameManager not found! Is GameManager.cs attached to ThisManagesTheGame?");
    }
}