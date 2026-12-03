using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class Object_Interact : MonoBehaviour
{
    public GameObject offset;
    private TotoMovementSc _playerInput;
    GameObject targetObject;

    public bool isExamining = false;

    public GameObject interact_UI;

    public GameObject tableObject;
    public InteractableObjectInfoAnim objectInfoUi;

    public Camera firstPOVCam;
    public Camera thirdPOVCam;

    private Vector3 lastMousePosition;

    private Transform examinedObject; // Store the currently examined object
    public GameObject inspectionBlur;

    [SerializeField] private float inspectionRotationSpeed = 1f;
    [SerializeField] private float zoomSpeed = 0.5f;
    [SerializeField, Min(1f)] private float maxZoomMultiplier = 1.5f;

    [SerializeField] private float rotationSmoothness = 18f;
    [SerializeField, Range(0f, 89f)] private float maxVerticalTilt = 65f;

    private Quaternion inspectionStartRotation;
    private Vector3 inspectionUp;
    private Vector3 inspectionRight;

    private float inspectionYaw;
    private float inspectionPitch;

    private Vector3 originalInspectionScale;
    private float zoomMultiplier = 1f;

    private readonly HashSet<Collider> playerColliders = new HashSet<Collider>();

    //List of position and rotation of the interactble objects 
    private Dictionary<Transform, Vector3> originalPositions = new Dictionary<Transform, Vector3>();
    private Dictionary<Transform, Quaternion> originalRotations = new Dictionary<Transform, Quaternion>();

    private readonly Dictionary<GameObject, int> originalLayers = new Dictionary<GameObject, int>();

    //Player Movement
    // private TotoAnimatorSc playerAnimationInput;
    // private Animator playerAnimator;
    // private CameraController playerCameraController;

    // private bool animationInputWasEnabled;
    // private bool cameraControllerWasEnabled;
    // private float previousAnimatorSpeed;

    void Start()
    {
        firstPOVCam.enabled = false;
        interact_UI.SetActive(false);
        inspectionBlur.SetActive(false);

        _playerInput = FindFirstObjectByType<TotoMovementSc>();

        if (_playerInput == null)
        {
            Debug.LogError("Object_Interact: TotoMovementSc was not found.");
            enabled = false;
            return;
        }

        targetObject = _playerInput.gameObject;

        // playerAnimationInput = _playerInput.GetComponentInChildren<TotoAnimatorSc>();

        // playerAnimator = _playerInput.GetComponentInChildren<Animator>();

        // playerCameraController = thirdPOVCam.GetComponent<CameraController>();
    }

    void Update()
    {
        if (Time.timeScale == 0f)
            return;

        bool playerClose = CheckUserClose();

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (isExamining)
            {
                isExamining = false;
                StopExamination();
            }
            else if (playerClose)
            {
                // Inspect the object assigned to this interaction.
                examinedObject = tableObject.transform;

                originalPositions[examinedObject] =
                    examinedObject.position;

                originalRotations[examinedObject] =
                    examinedObject.rotation;

                lastMousePosition = Input.mousePosition;

                isExamining = true;
                StartExamination();
            }
        }

        interact_UI.SetActive(playerClose && !isExamining);

        if (isExamining)
            Examine();
        else
            NonExamine();
    }

    public void ToggleExamination()
    {
        isExamining = !isExamining;

    }
    
    // This method is called when the player starts examining an object. It locks the cursor,
       // makes it visible, and disables the PlayerInput component to prevent player movement during examination.

    void StartExamination()
    {
        originalInspectionScale = examinedObject.localScale;
        zoomMultiplier = 1f;
        lastMousePosition = Input.mousePosition;

        inspectionStartRotation = examinedObject.rotation;

        inspectionUp = firstPOVCam.transform.up;
        inspectionRight = firstPOVCam.transform.right;

        inspectionYaw = 0f;
        inspectionPitch = 0f;
        
        thirdPOVCam.enabled = false;
        firstPOVCam.enabled = true;
        EnableFrontRendering();  

        objectInfoUi.Show();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        _playerInput.ClearBufferedJump();
        _playerInput.enabled = false;

        // if (playerAnimationInput != null)
        // {
        //     animationInputWasEnabled = playerAnimationInput.enabled;
        //     playerAnimationInput.enabled = false;
        // }

        // if (playerAnimator != null)
        // {
        //     previousAnimatorSpeed = playerAnimator.speed;
        //     playerAnimator.speed = 0f;
        // }

        // if (playerCameraController != null)
        // {
        //     cameraControllerWasEnabled = playerCameraController.enabled;
        //     playerCameraController.enabled = false;
        // }

        inspectionBlur.SetActive(true);
    }

    //This method is called when the player stops examining an object. It locks the cursor again,
    //hides it, and re-enables the PlayerInput component to allow player movement.

    void StopExamination()
    {
        if (examinedObject != null)
            examinedObject.localScale = originalInspectionScale;    

        firstPOVCam.enabled = false;
        thirdPOVCam.enabled = true;
        RestoreNormalRendering();

        objectInfoUi.Hide();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        _playerInput.enabled = true;

        // if (playerAnimator != null)
        //     playerAnimator.speed = previousAnimatorSpeed;

        // if (playerAnimationInput != null)
        //     playerAnimationInput.enabled = animationInputWasEnabled;

        // if (playerCameraController != null)
        //     playerCameraController.enabled = cameraControllerWasEnabled;

        inspectionBlur.SetActive(false);
    }

   
    // This method is called when the player is examining an object.
    // It moves the examined object towards the offset object and allows the player to rotate it based on mouse movement.

    void Examine()
    {
        if (examinedObject == null)
            return;

        examinedObject.position = Vector3.Lerp(
            examinedObject.position,
            offset.transform.position,
            0.2f
        );

        Vector3 mousePosition = Input.mousePosition;

        if (Input.GetMouseButtonDown(0))
            lastMousePosition = mousePosition;

        if (Input.GetMouseButton(0))
        {
            Vector3 deltaMouse = mousePosition - lastMousePosition;

            inspectionYaw +=
                deltaMouse.x * inspectionRotationSpeed;

            inspectionPitch -=
                deltaMouse.y * inspectionRotationSpeed;

            inspectionPitch = Mathf.Clamp(
                inspectionPitch,
                -maxVerticalTilt,
                maxVerticalTilt
            );
        }

        lastMousePosition = mousePosition;

        // Build rotation from the starting pose rather than
        // repeatedly rotating the object's current orientation.
        Quaternion targetRotation =
            Quaternion.AngleAxis(inspectionYaw, inspectionUp) *
            Quaternion.AngleAxis(inspectionPitch, inspectionRight) *
            inspectionStartRotation;

        float smoothing =
            1f - Mathf.Exp(-rotationSmoothness * Time.deltaTime);

        examinedObject.rotation = Quaternion.Slerp(
            examinedObject.rotation,
            targetRotation,
            smoothing
        );

        // Keep the existing zoom behavior.
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        zoomMultiplier = Mathf.Clamp(
            zoomMultiplier + scroll * zoomSpeed,
            1f,
            maxZoomMultiplier
        );

        examinedObject.localScale =
            originalInspectionScale * zoomMultiplier;
    }

    //This method is called when the player is not examining an object.
    //It resets the position and rotation of the examined object to its original values stored in the dictionaries.

    void NonExamine()
    {
        if (examinedObject != null)
        {
            // Reset the position and rotation of the examined object to its original values
            if (originalPositions.ContainsKey(examinedObject))
            {
                examinedObject.position = Vector3.Lerp(examinedObject.position, originalPositions[examinedObject], 0.2f);
            }
            if (originalRotations.ContainsKey(examinedObject))
            {
                examinedObject.rotation = Quaternion.Slerp(examinedObject.rotation, originalRotations[examinedObject], 0.2f);
            }
        }
    }


   // This method calculates the distance between the player(targetObject) and 
   // an object called tableObject.If the distance is less than 2 units, it returns true, indicating that the player is close to the object.
    bool CheckUserClose()
    {
        return playerColliders.Count > 0;
    }

    void OnTriggerEnter(Collider other)
    {
        TotoMovementSc player =
            other.GetComponentInParent<TotoMovementSc>();

        if (player != null && player == _playerInput)
        {
            playerColliders.Add(other);
        }
    }

    void OnTriggerExit(Collider other)
    {
        playerColliders.Remove(other);
    }

    void EnableFrontRendering()
    {
        int layer = LayerMask.NameToLayer("InspectObject");

        if (layer == -1)
        {
            Debug.LogError("Create the InspectObject layer first.", this);
            return;
        }

        if (examinedObject == null)
            return;

        originalLayers.Clear();

        foreach (Renderer renderer in
            examinedObject.GetComponentsInChildren<Renderer>(true))
        {
            GameObject obj = renderer.gameObject;

            if (!originalLayers.ContainsKey(obj))
            {
                originalLayers.Add(obj, obj.layer);
                obj.layer = layer;
            }
        }
    }

    void RestoreNormalRendering()
    {
        foreach (KeyValuePair<GameObject, int> entry in originalLayers)
        {
            if (entry.Key != null)
                entry.Key.layer = entry.Value;
        }

        originalLayers.Clear();
    }
}