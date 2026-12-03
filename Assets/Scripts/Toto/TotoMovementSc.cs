using UnityEngine;
using UnityEngine.InputSystem;

public class TotoMovementSc : MonoBehaviour
{
    private float walkSpeed = 2f;
    private float sprintSpeed = 4f;
    public float jumpBufferTime = 0.15f;
    public float coyoteTime = 0.1f;
    CharacterController totoController;
    float gravity = 30f;
    float jumpForce = 7.5f;
    float verticalVelocity;
    Vector2 moveInput;
    bool isJumping;
    float jumpBufferCounter;
    float coyoteCounter;

    public Transform cameraTransform;
    public float rotationSpeed = 10f;

    [Header("Kariton Collision")]
    [Tooltip("The colliders on the Kariton (add BoxColliders or MeshColliders to the Kariton object itself)")]
    public Collider[] karitonColliders; 
    public LayerMask wallLayer; // Set this to the layer your walls are on

    [Header("Crouch")]
    public bool isCrouched = false;
    [SerializeField] private PlayerStealthState stealthState;

    // --- NEW: GARBAGE JOB CONFIGURATIONS ---
    [Header("Garbage Job Modifiers")]
    [Tooltip("Managed automatically by the GarbageMinigameManager")]
    public bool isPushingKariton = false; 

    [Header("Wheelbarrow Modifiers")]
    [Tooltip("Managed automatically by WheelbarrowInteractable")]
    public bool isPushingWB = false;
    public bool isLiftingWB = false; // NEW — freezes movement during the lift animation

    [Header("Debris Modifiers")]
    [Tooltip("Managed automatically by DemolitionMinigameManager")]
    public bool isPickingDebris = false; // freezes movement during pickup animation
    public bool isCarryingDebris = false; // true while holding debris, drives walk-with-debris blend
    public DebrisCollectible carriedDebris;

    [Header("Wheelbarrow Load Speed")]
    [SerializeField] private float wheelbarrowEmptySpeed = 2f;
    [SerializeField] private float wheelbarrowFullSpeed = 1f;

    [Header("Footstep SFX")]
    [Tooltip("Random footstep sounds. Add one or more short clips.")]
    public AudioClip[] footstepClips;
    [Tooltip("Optional: used instead of footsteps while pushing the kariton or wheelbarrow")]
    public AudioClip[] pushClips;
    [Tooltip("Distance covered between steps. Smaller = faster steps.")]
    public float stepDistance = 1f;

    private float distanceSinceStep = 0f;
    private int lastStepIndex = -1;

    void Start()
    {
        totoController = GetComponent<CharacterController>();

        if (stealthState == null)
            stealthState = GetComponent<PlayerStealthState>();

        if (stealthState == null)
            stealthState = gameObject.AddComponent<PlayerStealthState>();

        if (stealthState != null)
            stealthState.SetCrouching(isCrouched);
    }

    void OnEnable()
    {
        InputSystem.actions.FindAction("Jump").performed += Jump_performed;
        InputSystem.actions.FindAction("Crouch").performed += Crouch_performed;
    }

    void OnDisable()
    {
        InputSystem.actions.FindAction("Jump").performed -= Jump_performed;
        InputSystem.actions.FindAction("Crouch").performed -= Crouch_performed;
    }

    private void Jump_performed(InputAction.CallbackContext obj)
    {
        if (isPushingKariton || isPushingWB || isLiftingWB || isPickingDebris) return;
        jumpBufferCounter = jumpBufferTime;
    }

    private void Crouch_performed(InputAction.CallbackContext obj)
    {
        if (isPushingKariton || isPushingWB || isLiftingWB || isPickingDebris) return;
        ToggleCrouch();
    }

    void ToggleCrouch()
    {
        isCrouched = !isCrouched;

        if (isCrouched)
        {
            walkSpeed = 1.5f;
            sprintSpeed = 3f;
        }
        else
        {
            walkSpeed = 2f;        
            sprintSpeed = 4f;      
        }

        if (stealthState != null)
            stealthState.SetCrouching(isCrouched);
    }

    void Update()
    {
        // NEW — completely freeze movement during the lift animation
        if (isLiftingWB || isPickingDebris) // UPDATED — also freeze during debris pickup
        {
            moveInput = Vector2.zero;
            distanceSinceStep = 0f;
            if (totoController.isGrounded)
                verticalVelocity = -9.8f;
            else
                verticalVelocity -= gravity * Time.deltaTime;

            totoController.Move(new Vector3(0, verticalVelocity, 0) * Time.deltaTime);
            return;
        }
        InputAction move = InputSystem.actions.FindAction("Move");
        moveInput = move.ReadValue<Vector2>();

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveVector = (camForward * moveInput.y + camRight * moveInput.x);

        // --- REQUIREMENT: DISABLE SPRINT COMPLETELY ---
        float run = 0f;
        if (!isPushingKariton && !isPushingWB) // UPDATED
        {
            run = InputSystem.actions.FindAction("Sprint").ReadValue<float>();
        }

        float currentWalkSpeed = walkSpeed;

        if (isPushingWB && DemolitionInventory.Instance != null)
        {
            float loadPercent = Mathf.Clamp01(
                (float)DemolitionInventory.Instance.CarriedPoints /
                DemolitionInventory.Instance.carryCapacity
            );

            currentWalkSpeed = Mathf.Lerp(
                wheelbarrowEmptySpeed,
                wheelbarrowFullSpeed,
                loadPercent
            );
        }

        moveVector *= run > 0 ? sprintSpeed : currentWalkSpeed;

        if (moveVector.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveVector);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        if (totoController.isGrounded)
        {
            coyoteCounter = coyoteTime;

            if (jumpBufferCounter > 0f && coyoteCounter > 0f)
            {
                verticalVelocity = jumpForce;
                isJumping = true;
                jumpBufferCounter = 0f;
                coyoteCounter = 0f;
            }
            else if (!isJumping)
            {
                verticalVelocity = -9.8f;
            }
            else
            {
                isJumping = false;
            }
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
            verticalVelocity -= gravity * Time.deltaTime;
        }

        if (jumpBufferCounter > 0f)
            jumpBufferCounter -= Time.deltaTime;

        // moveVector is still purely horizontal here (y is set below)
        HandleFootsteps(moveVector);

        moveVector.y = verticalVelocity;
        totoController.Move(moveVector * Time.deltaTime);

        // NEW: Push the player back if the Kariton clips into a wall
        if (isPushingKariton && karitonColliders != null)
        {
            ResolveKaritonCollisions();
        }
    }

    // Add this new method inside TotoMovementSc
    private void ResolveKaritonCollisions()
    {
        foreach (Collider karitonCol in karitonColliders)
        {
            if (karitonCol == null || !karitonCol.enabled) continue;

            // Find all walls overlapping the Kariton
            Collider[] walls = Physics.OverlapBox(
                karitonCol.bounds.center, 
                karitonCol.bounds.extents, 
                karitonCol.transform.rotation, 
                wallLayer
            );

            foreach (Collider wall in walls)
            {
                // Ask Unity how to un-overlap them
                if (Physics.ComputePenetration(
                    karitonCol, karitonCol.transform.position, karitonCol.transform.rotation,
                    wall, wall.transform.position, wall.transform.rotation,
                    out Vector3 direction, out float distance))
                {
                    // Push the player (CharacterController) back by that distance
                    totoController.Move(direction * distance);
                }
            }
        }
    }

    // Plays a step every time Toto covers stepDistance on the ground
    void HandleFootsteps(Vector3 horizontalMove)
    {
        float speed = horizontalMove.magnitude;

        if (!totoController.isGrounded || speed < 0.1f)
        {
            // standing still or in the air: the next step plays right when walking starts again
            distanceSinceStep = stepDistance;
            return;
        }

        distanceSinceStep += speed * Time.deltaTime;

        if (distanceSinceStep < stepDistance) return;

        distanceSinceStep = 0f;

        bool pushing = isPushingKariton || isPushingWB;
        AudioClip[] pool = (pushing && pushClips != null && pushClips.Length > 0)
            ? pushClips
            : footstepClips;

        PlayRandomStep(pool);
    }

    void PlayRandomStep(AudioClip[] pool)
    {
        if (pool == null || pool.Length == 0) return;

        int index = Random.Range(0, pool.Length);

        // avoid the same clip twice in a row when there is a choice
        if (pool.Length > 1 && index == lastStepIndex)
            index = (index + 1) % pool.Length;

        lastStepIndex = index;
        AudioManager.Instance?.PlaySFX(pool[index]);
    }

    public void ClearBufferedJump()
    {
        jumpBufferCounter = 0f;
        isJumping = false;
    }
}