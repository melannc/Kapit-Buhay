using UnityEngine;

public class PlayerStealthState : MonoBehaviour
{
    public bool IsCrouching { get; private set; }

    public void SetCrouching(bool crouching)
    {
        IsCrouching = crouching;
    }
}
