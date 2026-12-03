using UnityEngine;
using UnityEngine.InputSystem;

public class TotoAnimatorSc : MonoBehaviour
{
    Animator totoAnim;
    TotoMovementSc movementScript; 
    bool isCrouching = false;

    void Start()
    {
        totoAnim = GetComponent<Animator>();
        movementScript = GetComponent<TotoMovementSc>(); 
    }

    void OnEnable()
    {
        InputSystem.actions.FindAction("Crouch").performed += Crouch_performed;
        InputSystem.actions.FindAction("Jump").performed += Jump_performed;
    }

    void OnDisable()
    {
        InputSystem.actions.FindAction("Crouch").performed -= Crouch_performed;
        InputSystem.actions.FindAction("Jump").performed -= Jump_performed;
    }

    private void Crouch_performed(InputAction.CallbackContext obj)
    {
        if (movementScript != null && (movementScript.isPushingKariton || movementScript.isPushingWB)) return; // UPDATED

        isCrouching = !isCrouching;
        totoAnim.SetBool("Crouch", isCrouching);
    }

    private void Jump_performed(InputAction.CallbackContext obj)
    {
        if (movementScript != null &&
            (movementScript.isPushingKariton ||
            movementScript.isPushingWB ||
            movementScript.isLiftingWB ||
            movementScript.isPickingDebris))
        {
            return;
        }

        totoAnim.SetTrigger("Jump");
    }

    void Update()
    {
        Vector2 move = InputSystem.actions.FindAction("Move").ReadValue<Vector2>();
        float speed = move.magnitude * 5f;

        // Picking up debris — highest priority, freezes on this animation
        if (movementScript != null && movementScript.isPickingDebris)
        {
            totoAnim.speed = 1f;
            totoAnim.SetBool("IsPickingDebris", true);
            totoAnim.SetBool("IsPushing", false);
            totoAnim.SetBool("IsPushingWB", false);
            totoAnim.SetBool("IsLiftingWB", false);
            totoAnim.SetBool("WalkWithDebris", false);
            totoAnim.SetBool("Run", false);
            totoAnim.SetFloat("Speed", 0f);
            return;
        }
        else
        {
            totoAnim.SetBool("IsPickingDebris", false);
        }

        if (movementScript != null && movementScript.isLiftingWB)
        {
            totoAnim.speed = 1f;
            totoAnim.SetBool("IsLiftingWB", true);
            totoAnim.SetBool("IsPushing", false);
            totoAnim.SetBool("IsPushingWB", false);
            totoAnim.SetBool("WalkWithDebris", false);
            totoAnim.SetBool("Run", false);
            totoAnim.SetFloat("Speed", 0f);
            return;
        }
        else
        {
            totoAnim.SetBool("IsLiftingWB", false);
        }

        if (movementScript != null && movementScript.isPushingKariton)
        {
            totoAnim.speed = 1f;
            totoAnim.SetBool("Run", false);
            totoAnim.SetBool("IsPushingWB", false);
            totoAnim.SetBool("WalkWithDebris", false);
            totoAnim.SetFloat("Speed", speed);
            totoAnim.SetBool("IsPushing", speed > 0.1f); 
            return; 
        }

        if (movementScript != null && movementScript.isPushingWB)
        {
            totoAnim.SetBool("Run", false);
            totoAnim.SetBool("IsPushing", false);
            totoAnim.SetBool("WalkWithDebris", false);
            totoAnim.SetFloat("Speed", speed);
            totoAnim.SetBool("IsPushingWB", true);
            totoAnim.speed = (speed > 0.1f) ? 1f : 0f;
            return;
        }

        // NEW — carrying debris, walk animation replaced same style as Kariton (blends with speed)
        if (movementScript != null && movementScript.isCarryingDebris)
        {
            totoAnim.speed = speed > 0.1f ? 1f : 0f;

            totoAnim.SetBool("IsPushing", false);
            totoAnim.SetBool("IsPushingWB", false);
            totoAnim.SetFloat("Speed", speed);
            totoAnim.SetBool("WalkWithDebris", true);
            totoAnim.SetBool("Run", false);
            return;
        }

        // Normal exploration
        totoAnim.speed = 1f;
        totoAnim.SetBool("IsPushing", false);
        totoAnim.SetBool("IsPushingWB", false);
        totoAnim.SetBool("WalkWithDebris", false);
        totoAnim.SetFloat("Speed", speed);

        if (speed > 0)
            totoAnim.SetBool("Run", InputSystem.actions.FindAction("Sprint").ReadValue<float>() > 0);
        else
            totoAnim.SetBool("Run", false);
    }
}