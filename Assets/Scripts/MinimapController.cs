using UnityEngine;
using UnityEngine.UI;

public class MinimapController : MonoBehaviour
{
    [Header("References")]
    public RectTransform minimapRect;
    public RectTransform fullMapRect;
    public RawImage minimapImage;
    public RawImage fullMapImage;
    public RectTransform playerMarker;

    [Header("Minimap Size")]
    public Vector2 minimapSize = new Vector2(150f, 150f);

    [Header("Full Map Size")]
    public Vector2 fullMapSize = new Vector2(600f, 600f);

    [Header("Map Bounds — match your world")]
    public Vector2 mapWorldMin = new Vector2(-100f, -100f);
    public Vector2 mapWorldMax = new Vector2(100f, 100f);

    [Header("Zoom")]
    public float zoomSpeed = 5f;
    public float minZoom = 50f;
    public float maxZoom = 500f;

    private Transform player;
    private TotoMovementSc playerMovement;
    private bool isFullMap = false;
    private Camera minimapCamera;

    void Start()
    {
        playerMovement = FindFirstObjectByType<TotoMovementSc>();
        player = playerMovement.transform;
        minimapCamera = FindFirstObjectByType<MinimapCameraScript>().GetComponent<Camera>();
        fullMapRect.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
            ToggleMap();

        if (isFullMap)
        {
            UpdatePlayerMarker();
            HandleZoom();
        }
    }

    void ToggleMap()
    {
        isFullMap = !isFullMap;
        fullMapRect.gameObject.SetActive(isFullMap);
        minimapRect.gameObject.SetActive(!isFullMap);

        if (isFullMap)
        {
            // Disable movement, show cursor
            if (playerMovement != null) playerMovement.enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            // Re-enable movement, hide cursor
            if (playerMovement != null) playerMovement.enabled = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll == 0f) return;

        if (minimapCamera != null)
        {
            minimapCamera.orthographicSize -= scroll * zoomSpeed;
            minimapCamera.orthographicSize = Mathf.Clamp(minimapCamera.orthographicSize, minZoom, maxZoom);
        }
    }

    void UpdatePlayerMarker()
    {
        if (player == null || playerMarker == null) return;

        float normalizedX = Mathf.InverseLerp(mapWorldMin.x, mapWorldMax.x, player.position.x);
        float normalizedY = Mathf.InverseLerp(mapWorldMin.y, mapWorldMax.y, player.position.z);

        float markerX = Mathf.Lerp(-fullMapSize.x / 2f, fullMapSize.x / 2f, normalizedX);
        float markerY = Mathf.Lerp(-fullMapSize.y / 2f, fullMapSize.y / 2f, normalizedY);

        playerMarker.anchoredPosition = new Vector2(markerX, markerY);
        playerMarker.rotation = Quaternion.Euler(0, 0, -player.eulerAngles.y);
    }
}