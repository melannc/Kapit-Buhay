using System.Collections.Generic;
using UnityEngine;

public class TrashHighlight : MonoBehaviour
{
    public Color highlightColor = new Color(0.45f, 1f, 0.45f);
    [Range(0f, 1f)] public float strength = 0.7f;
    public float pulseSpeed = 4f;

    private struct Target
    {
        public Renderer renderer;
        public int materialIndex;
        public int propertyId;
        public Color baseColor;
    }

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // URP Lit
    private static readonly int ColorId = Shader.PropertyToID("_Color");         // Built-in / Unlit

    private readonly List<Target> targets = new List<Target>();
    private MaterialPropertyBlock block;

    void Awake()
    {
        block = new MaterialPropertyBlock();

        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
        {
            if (!(r is MeshRenderer) && !(r is SkinnedMeshRenderer)) continue;

            Material[] mats = r.sharedMaterials;

            for (int i = 0; i < mats.Length; i++)
            {
                if (mats[i] == null) continue;

                int id = mats[i].HasProperty(BaseColorId) ? BaseColorId
                       : mats[i].HasProperty(ColorId) ? ColorId
                       : -1;

                if (id == -1) continue;

                targets.Add(new Target
                {
                    renderer = r,
                    materialIndex = i,
                    propertyId = id,
                    baseColor = mats[i].GetColor(id)
                });
            }
        }

        enabled = false; // Update only runs while highlighted
    }

    public void Set(bool on)
    {
        if (!on)
            Apply(0f);

        enabled = on;
    }

    void Update()
    {
        // soft pulse between a faint and a strong tint
        float pulse = 0.6f + 0.4f * Mathf.Sin(Time.unscaledTime * pulseSpeed);
        Apply(strength * pulse);
    }

    void Apply(float amount)
    {
        foreach (Target t in targets)
        {
            if (t.renderer == null) continue;

            t.renderer.GetPropertyBlock(block, t.materialIndex);
            block.SetColor(t.propertyId, Color.Lerp(t.baseColor, highlightColor, amount));
            t.renderer.SetPropertyBlock(block, t.materialIndex);
        }
    }
}