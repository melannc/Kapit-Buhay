using UnityEngine;

public class RadialSelector : MonoBehaviour
{
    private RadialHoldFill current;

    void Update()
    {
        // if (Input.GetMouseButtonDown(0))
        // {
        //     Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        //     if (Physics.Raycast(ray, out RaycastHit hit))
        //     {
        //         RadialHoldFill target = hit.collider.GetComponentInParent<RadialHoldFill>();

        //         if (target != null)
        //         {
        //             if (current != null)
        //                 current.SetActive(false);

        //             current = target;
        //             current.SetActive(true);
        //         }
        //     }
        // }
    }
}