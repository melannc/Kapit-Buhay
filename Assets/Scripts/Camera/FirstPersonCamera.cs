using UnityEngine;

public class FirstPersonCamera : MonoBehaviour
{
    [Header("References")]
    public CameraController thirdPersonController;
    public Transform playerHead;
    public float mouseSensitivity = 100f;

    private float xRotation = 0f;
    private bool isFirstPerson = false;
    private bool cameraLocked = false;
    private Camera cam;
    private TotoMovementSc playerMovement;

    [Header("Cart Look Target")]
    public Transform cartLookTarget; // assign the cart transform in Inspector

    void Awake()
    {
        cam = GetComponent<Camera>();
        playerMovement = FindFirstObjectByType<TotoMovementSc>();
    }

    void Update()
    {
        if (!isFirstPerson) return;
        if (cameraLocked) return; // no mouse look during minigame

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerHead.Rotate(Vector3.up * mouseX);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    void LateUpdate()
    {
        if (!isFirstPerson) return;
        transform.position = playerHead.position;
    }

    public void EnterFirstPerson()
    {
        isFirstPerson = true;
        cameraLocked = true;
        thirdPersonController.enabled = false;
        transform.position = playerHead.position;

        // Look down at the cart
        if (cartLookTarget != null)
        {
            Vector3 directionToCart = cartLookTarget.position - playerHead.position;
            transform.rotation = Quaternion.LookRotation(directionToCart);
        }
        else
        {
            transform.rotation = playerHead.rotation;
        }

        Cursor.lockState = CursorLockMode.Locked;

        if (playerMovement != null) playerMovement.enabled = false;

        FindFirstObjectByType<RepairMinigameScript>().StartMinigame();

        Debug.Log("Entered first person — minigame started");
    }

    public void ExitFirstPerson()
    {
        isFirstPerson = false;
        cameraLocked = false;
        thirdPersonController.enabled = true;
        Cursor.lockState = CursorLockMode.None;

        if (playerMovement != null) playerMovement.enabled = true;

        Debug.Log("Exited first person");
    }
}