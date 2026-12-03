using UnityEngine;

public class OpenWebsiteLink : MonoBehaviour
{
    public string url = "https://handurawstudios.infinityfreeapp.com";

    public void OpenLink()
    {
        Application.OpenURL(url);
    }
}