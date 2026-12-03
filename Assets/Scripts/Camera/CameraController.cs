using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Distance & Offset (The Shoulder Cam)")]
    public float distance = 3.5f;         
    public float height = 1.6f;           
    public float shoulderOffset = 0.7f;   

    [Header("Hide Zoom")]
    public float normalDistance = 3.5f;
    public float normalHeight = 1.6f;
    public float hideDistance = 6f;       
    public float hideHeight = 2.5f;
    public float zoomSpeed = 3f;

    private float targetDistance;
    private float targetHeight;

    [Header("Look Sensitivity")]
    public float sensitivityX = 3f;
    public float sensitivityY = 3f;

    [Header("Pitch Limits")]
    public float minPitch = -30f;         
    public float maxPitch = 60f;

    [Header("Smoothing")]
    public float pivotFollowSpeed = 15f;
    [Tooltip("0 = instant (twitchy). 0.05 = slight smoothing (AAA feel). 0.2+ = laggy/dizzy.")]
    public float rotationSmoothTime = 0.05f; 

    [Header("Spring Arm Collision")]
    public float springArmRadius = 0.2f;
    public LayerMask collisionLayers;
    public float collisionMargin = 0.15f;
    public float springReturnSpeed = 5f;
    public float minArmLength = 0.5f;

    private float currentArmLength;
    private float yaw = 0f;
    private float pitch = 10f;            
    private Vector3 smoothedPivot;
    private Vector3 pivotVelocity;
    private Vector3 rotationVelocity; // For SmoothDamp

    void Start()
    {
        targetDistance = normalDistance;
        targetHeight = normalHeight;
        distance = normalDistance;
        height = normalHeight;
        currentArmLength = normalDistance;

        if (target != null)
        {
            yaw = target.eulerAngles.y;
            smoothedPivot = target.position;
        }
    }

    public void ZoomOut()
    {
        targetDistance = hideDistance;
        targetHeight = hideHeight;
    }

    public void ZoomIn()
    {
        targetDistance = normalDistance;
        targetHeight = normalHeight;
    }

    private static float SmoothFactor(float speed, float dt)
    {
        return 1f - Mathf.Exp(-speed * dt);
    }

    void LateUpdate()
    {
        if (target == null) return;

        // paused (settings open): don't spin the camera while the player drags the slider
        if (Time.timeScale == 0f) return;

        // 1. Zoom Smoothing
        float zt = SmoothFactor(zoomSpeed, Time.deltaTime);
        distance = Mathf.Lerp(distance, targetDistance, zt);
        height = Mathf.Lerp(height, targetHeight, zt);

        // 2. Mouse Input (Instant), scaled by the player's sensitivity setting
        float sens = SensitivitySettings.Multiplier;
        yaw += Input.GetAxis("Mouse X") * sensitivityX * sens;
        pitch -= Input.GetAxis("Mouse Y") * sensitivityY * sens;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0);

        // 3. Smooth the follow point
        Vector3 rawPivot = target.position + Vector3.up * height;
        smoothedPivot = Vector3.SmoothDamp(
            smoothedPivot,
            rawPivot,
            ref pivotVelocity,
            1f / Mathf.Max(0.01f, pivotFollowSpeed)
        );

        // 4. Calculate final camera position
        Vector3 rightDir = orbitRotation * Vector3.right;
        Vector3 backDir = orbitRotation * Vector3.back;
        
        Vector3 desiredPosition = smoothedPivot + (rightDir * shoulderOffset) + (backDir * distance);

        // 5. Spring Arm Collision
        Vector3 castDir = (desiredPosition - smoothedPivot).normalized;
        float castDist = (desiredPosition - smoothedPivot).magnitude;
        float actualLength = castDist;

        if (Physics.SphereCast(smoothedPivot, springArmRadius, castDir, out RaycastHit hit, castDist, collisionLayers))
        {
            actualLength = Mathf.Max(minArmLength, hit.distance - collisionMargin);
        }

        // Softened Spring Arm: Snap in fast (to prevent clipping), but ease out slowly
        if (actualLength < currentArmLength)
            currentArmLength = Mathf.Lerp(currentArmLength, actualLength, SmoothFactor(20f, Time.deltaTime)); // Fast snap
        else
            currentArmLength = Mathf.Lerp(currentArmLength, actualLength, SmoothFactor(springReturnSpeed, Time.deltaTime));

        // Apply the final position
        Vector3 finalCameraPos = smoothedPivot + (rightDir * shoulderOffset) + (backDir * currentArmLength);
        transform.position = finalCameraPos;

        // 6. LOOK FORWARD + ROTATION SMOOTHING
        // Calculate the raw rotation we want
        Vector3 lookTarget = finalCameraPos + (orbitRotation * Vector3.forward);
        Quaternion targetRotation = Quaternion.LookRotation(lookTarget - transform.position);

        // Apply the rotation. If smooth time is 0, it snaps instantly.
        if (rotationSmoothTime > 0f)
        {
            // SmoothDamp works on Vector3s, so we convert rotation to euler and back
            Vector3 currentEuler = transform.rotation.eulerAngles;
            Vector3 targetEuler = targetRotation.eulerAngles;
            
            // Handle wrap-around for angles
            float newX = Mathf.SmoothDampAngle(currentEuler.x, targetEuler.x, ref rotationVelocity.x, rotationSmoothTime);
            float newY = Mathf.SmoothDampAngle(currentEuler.y, targetEuler.y, ref rotationVelocity.y, rotationSmoothTime);
            float newZ = Mathf.SmoothDampAngle(currentEuler.z, targetEuler.z, ref rotationVelocity.z, rotationSmoothTime);
            
            transform.rotation = Quaternion.Euler(newX, newY, newZ);
        }
        else
        {
            transform.rotation = targetRotation;
        }
    }
}

//---------------------------------Deepseek (without smoothing)

// using UnityEngine;

// public class CameraController : MonoBehaviour
// {
//     [Header("Target")]
//     public Transform target;

//     [Header("Distance & Offset (The Shoulder Cam)")]
//     public float distance = 3.5f;         // Pull this in closer (try 2.5 - 4)
//     public float height = 1.6f;           // Height of the camera (roughly head level)
//     public float shoulderOffset = 0.7f;   // Push right (try 0.5 - 1.0)

//     [Header("Hide Zoom")]
//     public float normalDistance = 3.5f;
//     public float normalHeight = 1.6f;
//     public float hideDistance = 6f;       // Zoomed out distance
//     public float hideHeight = 2.5f;
//     public float zoomSpeed = 3f;

//     private float targetDistance;
//     private float targetHeight;

//     [Header("Look Sensitivity")]
//     public float sensitivityX = 3f;
//     public float sensitivityY = 3f;

//     [Header("Pitch Limits")]
//     public float minPitch = -30f;         // Allow looking down a bit more
//     public float maxPitch = 60f;

//     [Header("Pivot Follow Smoothing")]
//     public float pivotFollowSpeed = 15f;

//     [Header("Spring Arm Collision")]
//     public float springArmRadius = 0.2f;
//     public LayerMask collisionLayers;
//     public float collisionMargin = 0.15f;
//     public float springReturnSpeed = 5f;
//     public float minArmLength = 0.5f;

//     private float currentArmLength;
//     private float yaw = 0f;
//     private float pitch = 10f;            // Slight downward tilt
//     private Vector3 smoothedPivot;
//     private Vector3 pivotVelocity;

//     void Start()
//     {
//         targetDistance = normalDistance;
//         targetHeight = normalHeight;
//         distance = normalDistance;
//         height = normalHeight;
//         currentArmLength = normalDistance;

//         if (target != null)
//         {
//             yaw = target.eulerAngles.y;
//             smoothedPivot = target.position;
//         }
//     }

//     public void ZoomOut()
//     {
//         targetDistance = hideDistance;
//         targetHeight = hideHeight;
//     }

//     public void ZoomIn()
//     {
//         targetDistance = normalDistance;
//         targetHeight = normalHeight;
//     }

//     private static float SmoothFactor(float speed, float dt)
//     {
//         return 1f - Mathf.Exp(-speed * dt);
//     }

//     void LateUpdate()
//     {
//         if (target == null) return;

//         // 1. Zoom Smoothing
//         float zt = SmoothFactor(zoomSpeed, Time.deltaTime);
//         distance = Mathf.Lerp(distance, targetDistance, zt);
//         height = Mathf.Lerp(height, targetHeight, zt);

//         // 2. Mouse Input (Instant)
//         yaw += Input.GetAxis("Mouse X") * sensitivityX;
//         pitch -= Input.GetAxis("Mouse Y") * sensitivityY;
//         pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

//         // We use this rotation to determine which way is "Right" for the character
//         Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0);

//         // 3. Smooth the follow point
//         Vector3 rawPivot = target.position + Vector3.up * height;
//         smoothedPivot = Vector3.SmoothDamp(
//             smoothedPivot,
//             rawPivot,
//             ref pivotVelocity,
//             1f / Mathf.Max(0.01f, pivotFollowSpeed)
//         );

//         // 4. Calculate final camera position
//         // Start at pivot, push right, then push back by distance.
//         Vector3 rightDir = orbitRotation * Vector3.right;
//         Vector3 backDir = orbitRotation * Vector3.back;
        
//         Vector3 desiredPosition = smoothedPivot + (rightDir * shoulderOffset) + (backDir * distance);

//         // 5. Spring Arm Collision (fires from pivot to desired position)
//         Vector3 castDir = (desiredPosition - smoothedPivot).normalized;
//         float castDist = (desiredPosition - smoothedPivot).magnitude;
//         float actualLength = castDist;

//         if (Physics.SphereCast(smoothedPivot, springArmRadius, castDir, out RaycastHit hit, castDist, collisionLayers))
//         {
//             actualLength = Mathf.Max(minArmLength, hit.distance - collisionMargin);
//         }

//         if (actualLength < currentArmLength)
//             currentArmLength = actualLength;
//         else
//             currentArmLength = Mathf.Lerp(currentArmLength, actualLength, SmoothFactor(springReturnSpeed, Time.deltaTime));

//         // Apply the final position (re-calculate with collision length)
//         Vector3 finalCameraPos = smoothedPivot + (rightDir * shoulderOffset) + (backDir * currentArmLength);
//         transform.position = finalCameraPos;

//         // 6. LOOK FORWARD (This is the magic part for your screenshot)
//         // The camera looks parallel to the player's facing direction, 
//         // not back at the player. This creates the off-center framing.
//         Vector3 lookTarget = finalCameraPos + (orbitRotation * Vector3.forward);
        
//         transform.rotation = Quaternion.LookRotation(lookTarget - transform.position);
//     }
// }

//=========WORKING CAMERA=====================================

// using UnityEngine;

// public class CameraController : MonoBehaviour
// {
//     [Header("Target")]
//     public Transform target;

//     [Header("Hide Zoom")]
//     public float normalDistance = 5f;
//     public float normalHeight = 2f;
//     public float hideDistance = 10f;
//     public float hideHeight = 4f;
//     public float zoomSpeed = 3f;

//     private float targetDistance;
//     private float targetHeight;

//     [Header("Distance")]
//     public float distance = 5f;
//     public float height = 20f;

//     // Hardcoded sensitivity (was 1f, which felt way too slow)
//     private float sensitivityX = 3f;
//     private float sensitivityY = 3f;

//     [Header("Pitch Limits")]
//     public float minPitch = -10f;
//     public float maxPitch = 60f;

//     [Header("Smoothing")]
//     public float positionSmoothSpeed = 10f;
//     public float rotationSmoothSpeed = 10f;

//     [Header("Spring Arm")]
//     public float springArmRadius = 0.2f;
//     public LayerMask collisionLayers;
//     public float collisionMargin = 0.15f;
//     public float springReturnSpeed = 5f;

//     private float currentArmLength;
//     private float yaw = 0f;
//     private float pitch = 20f;
//     private Vector3 currentVelocity;

//     void Start()
//     {
//         targetDistance = normalDistance;
//         targetHeight = normalHeight;
//         distance = normalDistance;
//         height = normalHeight;

//         currentArmLength = normalDistance;

//         if (target != null)
//             yaw = target.eulerAngles.y;
//     }

//     public void ZoomOut()
//     {
//         targetDistance = hideDistance;
//         targetHeight = hideHeight;
//     }

//     public void ZoomIn()
//     {
//         targetDistance = normalDistance;
//         targetHeight = normalHeight;
//     }

//     void LateUpdate()
//     {
//         distance = Mathf.Lerp(distance, targetDistance, zoomSpeed * Time.deltaTime);
//         height = Mathf.Lerp(height, targetHeight, zoomSpeed * Time.deltaTime);

//         yaw += Input.GetAxis("Mouse X") * sensitivityX;
//         pitch -= Input.GetAxis("Mouse Y") * sensitivityY;
//         pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

//         Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
//         Vector3 pivotPoint = target.position + Vector3.up * height;

//         // Desired offset — same formula as the original script
//         Vector3 desiredOffset = rotation * new Vector3(0.5f, 0, -distance);
//         float desiredLength = desiredOffset.magnitude;
//         Vector3 desiredDirection = desiredOffset.normalized;

//         // ── Spring Arm Collision ───────────────────────────────
//         float actualLength = desiredLength;

//         RaycastHit hit;
//         if (Physics.SphereCast(
//             pivotPoint,
//             springArmRadius,
//             desiredDirection,
//             out hit,
//             desiredLength,
//             collisionLayers))
//         {
//             actualLength = Mathf.Max(0f, hit.distance - collisionMargin);
//         }

//         // Snap in instantly when blocked (no clipping), ease back out when clear
//         if (actualLength < currentArmLength)
//             currentArmLength = actualLength;
//         else
//             currentArmLength = Mathf.Lerp(currentArmLength, actualLength, springReturnSpeed * Time.deltaTime);

//         // ── Position ───────────────────────────────────────────
//         Vector3 offset = desiredDirection * currentArmLength;
//         Vector3 targetPosition = pivotPoint + offset;

//         transform.position = Vector3.SmoothDamp(
//             transform.position,
//             targetPosition,
//             ref currentVelocity,
//             1f / positionSmoothSpeed
//         );

//         // ── Rotation ───────────────────────────────────────────
//         Vector3 lookTarget = pivotPoint + (rotation * Vector3.right) * 0.5f;
//         Vector3 lookDirection = lookTarget - transform.position;

//         if (lookDirection.sqrMagnitude > 0.0001f)
//         {
//             Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
//             transform.rotation = Quaternion.Lerp(
//                 transform.rotation,
//                 targetRotation,
//                 rotationSmoothSpeed * Time.deltaTime
//             );
//         }
//     }
// }

//----------------------------------------------------------------------------------------------------------------
// using UnityEngine;

// public class CameraController : MonoBehaviour
// {
//     [Header("Target")]
//     public Transform target;

//     [Header("Hide Zoom")]
//     public float normalDistance = 5f;
//     public float normalHeight = 2f;
//     public float hideDistance = 10f;
//     public float hideHeight = 4f;
//     public float zoomSpeed = 3f;

//     private float targetDistance;
//     private float targetHeight;

//     [Header("Distance")]
//     public float distance = 5f;
//     public float height = 20f;

//     // [Header("Sensitivity")]
//     // public float sensitivityX = 3f;
//     // public float sensitivityY = 3f;

//     private float sensitivityX = 1f;
//     private float sensitivityY = 1f;

//     [Header("Pitch Limits")]
//     public float minPitch = -10f;
//     public float maxPitch = 60f;

//     [Header("Smoothing")]
//     public float positionSmoothSpeed = 10f;
//     public float rotationSmoothSpeed = 10f;

//     private float yaw = 0f;
//     private float pitch = 20f;
//     private Vector3 currentVelocity;

//     void Start()
//     {
//         targetDistance = normalDistance;
//         targetHeight = normalHeight;
//         distance = normalDistance;
//         height = normalHeight;

//         // Start yaw behind the character
//         if (target != null)
//             yaw = target.eulerAngles.y;
//     }

//     public void ZoomOut()
//     {
//         targetDistance = hideDistance;
//         targetHeight = hideHeight;
//     }

//     public void ZoomIn()
//     {
//         targetDistance = normalDistance;
//         targetHeight = normalHeight;
//     }

//     void LateUpdate()
//     {
//         // Smooth zoom FIRST so distance and height are updated before use
//         distance = Mathf.Lerp(distance, targetDistance, zoomSpeed * Time.deltaTime);
//         height = Mathf.Lerp(height, targetHeight, zoomSpeed * Time.deltaTime);

//         yaw += Input.GetAxis("Mouse X") * sensitivityX;
//         pitch -= Input.GetAxis("Mouse Y") * sensitivityY;
//         pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

//         Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
//         Vector3 offset = rotation * new Vector3(0.5f, 0, -distance);
//         Vector3 targetPosition = target.position + Vector3.up * height + offset;

//         transform.position = Vector3.SmoothDamp(
//             transform.position,
//             targetPosition,
//             ref currentVelocity,
//             1f / positionSmoothSpeed
//         );

//         Vector3 lookTarget = target.position + Vector3.up * height + transform.right * 0.5f;
//         Vector3 lookDirection = lookTarget - transform.position;
//         Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
//         transform.rotation = Quaternion.Lerp(
//             transform.rotation,
//             targetRotation,
//             rotationSmoothSpeed * Time.deltaTime
//         );
//     }
// }

