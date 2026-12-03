using UnityEngine;

public class HighlightOutline : MonoBehaviour
{
    [Header("Overlay Settings")]
    public Color overlayColor = new Color(1f, 1f, 0f, 0.5f); // Yellow with 50% transparency
    public float overlayScale = 1.02f; // Slightly larger than the original mesh to prevent Z-fighting

    private GameObject overlayObject;

    void Awake()
    {
        MeshFilter sourceMesh = GetComponent<MeshFilter>();
        if (sourceMesh == null) return;

        // Create the overlay object
        overlayObject = new GameObject("HighlightOverlay");
        overlayObject.transform.SetParent(transform, false);
        
        // Scale it slightly up so it renders on top of the original mesh
        overlayObject.transform.localScale = Vector3.one * overlayScale;

        // Copy the mesh
        MeshFilter mf = overlayObject.AddComponent<MeshFilter>();
        mf.sharedMesh = sourceMesh.sharedMesh;

        // Add the transparent material
        MeshRenderer mr = overlayObject.AddComponent<MeshRenderer>();
        
        // Use the Unlit Transparent shader
        Material mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")); 
        
        // Set the color (with alpha)
        mat.SetColor("_BaseColor", overlayColor);
        
        // Setup the material for transparency
        mat.SetFloat("_Surface", 1); // 0 = Opaque, 1 = Transparent
        mat.SetFloat("_Blend", 0);   // 0 = Alpha, 1 = Premultiply, etc.
        mat.renderQueue = 3000;      // Render after opaque objects
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);    // Don't write to depth buffer
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");

        mr.material = mat;

        overlayObject.SetActive(false); // off until triggered
    }

    public void SetHighlight(bool state)
    {
        if (overlayObject != null)
            overlayObject.SetActive(state);
    }
}