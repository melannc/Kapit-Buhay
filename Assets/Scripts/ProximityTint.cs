using UnityEngine;

public class ProximityTint : MonoBehaviour
{
    [Header("Detection")]
    [Tooltip("How close the player has to be (horizontal distance)")]
    public float triggerRadius = 2f;
    [Tooltip("Optional: measure from this point instead of the object's pivot")]
    public Transform measurePoint;

    [Header("Look")]
    [Tooltip("A transparent material. Recommended: assign your own (see setup).")]
    public Material overlayMaterial;
    public Color tintColor = new Color(1f, 0.9f, 0.2f, 0.45f);
    [Tooltip("Slightly bigger than the object so it doesn't flicker on top of it")]
    public float overlayScale = 1.02f;
    public float fadeSpeed = 6f;

    [Header("Pulse")]
    public bool pulse = true;
    [Range(0f, 0.5f)] public float pulseAmount = 0.15f;
    public float pulseSpeed = 4f;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // URP
    private static readonly int ColorId = Shader.PropertyToID("_Color");         // built-in / sprites

    // shared by every item so we only search for the player once in a while
    private static Transform cachedPlayer;
    private static float nextPlayerSearch;

    private MeshRenderer overlayRenderer;
    private Material overlayInstance;
    private int colorId;
    private float amount;

    void Awake()
    {
        MeshFilter source = GetComponentInChildren<MeshFilter>();
        if (source == null || source.sharedMesh == null)
        {
            Debug.LogWarning("ProximityTint: no mesh found on " + name);
            enabled = false;
            return;
        }

        Material baseMat = overlayMaterial != null ? overlayMaterial : CreateFallbackMaterial();
        if (baseMat == null)
        {
            Debug.LogWarning("ProximityTint: assign an Overlay Material on " + name);
            enabled = false;
            return;
        }

        // build the overlay as a child, with the same mesh
        GameObject go = new GameObject("ProximityTintOverlay");
        go.layer = source.gameObject.layer;
        go.transform.SetParent(source.transform, false);
        go.transform.localScale = Vector3.one * overlayScale;

        go.AddComponent<MeshFilter>().sharedMesh = source.sharedMesh;

        overlayRenderer = go.AddComponent<MeshRenderer>();
        overlayRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        overlayRenderer.receiveShadows = false;

        // own copy, so the material asset itself is never changed
        overlayInstance = new Material(baseMat);
        colorId = overlayInstance.HasProperty(BaseColorId) ? BaseColorId : ColorId;

        Material[] mats = new Material[source.sharedMesh.subMeshCount];
        for (int i = 0; i < mats.Length; i++)
            mats[i] = overlayInstance;
        overlayRenderer.sharedMaterials = mats;

        overlayRenderer.enabled = false;
    }

    void OnDestroy()
    {
        if (overlayInstance != null)
            Destroy(overlayInstance);
    }

    void Update()
    {
        Transform player = GetPlayer();

        float target = 0f;
        if (player != null)
        {
            Vector3 center = measurePoint != null ? measurePoint.position : transform.position;
            Vector3 delta = player.position - center;
            delta.y = 0f;

            if (delta.sqrMagnitude <= triggerRadius * triggerRadius)
                target = 1f;
        }

        amount = Mathf.MoveTowards(amount, target, fadeSpeed * Time.unscaledDeltaTime);

        bool visible = amount > 0.001f;
        if (overlayRenderer.enabled != visible)
            overlayRenderer.enabled = visible;

        if (!visible) return;

        float pulseFactor = pulse
            ? 1f + Mathf.Sin(Time.unscaledTime * pulseSpeed) * pulseAmount
            : 1f;

        Color c = tintColor;
        c.a = Mathf.Clamp01(tintColor.a * amount * pulseFactor);
        overlayInstance.SetColor(colorId, c);
    }

    static Transform GetPlayer()
    {
        if (cachedPlayer != null) return cachedPlayer;
        if (Time.unscaledTime < nextPlayerSearch) return null;

        nextPlayerSearch = Time.unscaledTime + 1f; // try again in a second if it's missing

        TotoMovementSc toto = FindFirstObjectByType<TotoMovementSc>();
        if (toto != null)
            cachedPlayer = toto.transform;

        return cachedPlayer;
    }

    // Testing convenience only. Shader.Find can be stripped from a build,
    // so assign a real Overlay Material before you ship.
    Material CreateFallbackMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader == null) return null;

        Material m = new Material(shader);

        if (m.HasProperty("_Surface")) // URP Unlit: switch to transparent
        {
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = 3000;
        }

        return m;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.9f, 0.2f, 0.8f);
        Vector3 center = measurePoint != null ? measurePoint.position : transform.position;
        Gizmos.DrawWireSphere(center, triggerRadius);
    }
}