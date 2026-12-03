using UnityEngine;

public class CameraHandheldWobble : MonoBehaviour
{
    [Header("Wobble Settings")]
    [Range(0f, 1f), Tooltip("How far the camera moves (Translational wobble)")]
    public float positionAmount = 0.05f;
    
    [Range(0f, 5f), Tooltip("How far the camera rotates (Rotational wobble)")]
    public float rotationAmount = 0.5f;

    [Tooltip("How fast the wobble moves. Higher = shaky, Lower = slow/floaty")]
    public float wobbleSpeed = 1.5f;

    // Track original transform baselines
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    
    // Seed trackers for Perlin Noise spaces
    private float offsetX;
    private float offsetY;
    private float offsetZ;

    void Start()
    {
        // Save the camera's exact starting position and angle
        initialPosition = transform.localPosition;
        initialRotation = transform.localRotation;

        // Generate random start offsets so the movement pattern is unique
        offsetX = Random.Range(0f, 1000f);
        offsetY = Random.Range(0f, 1000f);
        offsetZ = Random.Range(0f, 1000f);
    }

    void Update()
    {
        // Progress time based on speed setting
        float timeSpace = Time.time * wobbleSpeed;

        // --- 1. CALCULATE POSITION WOBBLE ---
        // Mathf.PerlinNoise returns a 0 to 1 value, subtracting 0.5 centers it around 0 (-0.5 to 0.5)
        float moveX = (Mathf.PerlinNoise(timeSpace + offsetX, 0f) - 0.5f) * positionAmount;
        float moveY = (Mathf.PerlinNoise(0f, timeSpace + offsetY) - 0.5f) * positionAmount;
        
        transform.localPosition = initialPosition + new Vector3(moveX, moveY, 0f);

        // --- 2. CALCULATE ROTATION WOBBLE (TILT) ---
        float tiltX = (Mathf.PerlinNoise(timeSpace - offsetX, timeSpace + offsetY) - 0.5f) * rotationAmount;
        float tiltY = (Mathf.PerlinNoise(timeSpace + offsetY, timeSpace - offsetZ) - 0.5f) * rotationAmount;
        float tiltZ = (Mathf.PerlinNoise(timeSpace - offsetZ, timeSpace + offsetX) - 0.5f) * rotationAmount;

        Quaternion wobbleRotation = Quaternion.Euler(tiltX, tiltY, tiltZ);
        transform.localRotation = initialRotation * wobbleRotation;
    }

    // Optional: Reset baseline when camera turns on/off if it moves dynamically
    void OnEnable()
    {
        initialPosition = transform.localPosition;
        initialRotation = transform.localRotation;
    }
}