using UnityEngine;
using System.Collections;

public class Food : MonoBehaviour
{
    [Header("Emission Colors")]
    [SerializeField] private Color hoverColor = Color.yellow;
    [SerializeField] private Color holdColor = new Color(1f, 0.5f, 0f);
    [SerializeField] private Color successColor = Color.green;
    [SerializeField] private Color failColor = Color.red;

    private Renderer rend;
    private Material mat;

    private Color originalEmission;
    private bool hasEmission;

    private void Awake()
    {
        rend = GetComponentInChildren<Renderer>();
        mat = rend.material;

        // SAFE: emission check only (no _Color usage)
        if (mat.HasProperty("_EmissionColor"))
        {
            hasEmission = true;

            originalEmission = mat.GetColor("_EmissionColor");

            mat.EnableKeyword("_EMISSION");
        }
    }

    private void SetEmission(Color color)
    {
        if (!hasEmission) return;

        mat.SetColor("_EmissionColor", color * 2f);
    }

    public void SetHover()
    {
        SetEmission(hoverColor);
    }

    public void SetHolding()
    {
        SetEmission(holdColor);
    }

    public void SetSuccess()
    {
        StartCoroutine(SuccessRoutine());
    }

    public void SetFail()
    {
        StartCoroutine(FailRoutine());
    }

    public void ResetHighlight()
    {
        if (!hasEmission) return;

        mat.SetColor("_EmissionColor", originalEmission);
    }

    private IEnumerator SuccessRoutine()
    {
        SetEmission(successColor);

        yield return new WaitForSeconds(0.25f);

        Destroy(gameObject);
    }

    private IEnumerator FailRoutine()
    {
        SetEmission(failColor);

        yield return new WaitForSeconds(0.25f);

        ResetHighlight();
    }
}