using UnityEditor;
using UnityEngine;

public class AddMeshColliderToSelectedGameObjects : EditorWindow
{
    [MenuItem("Tools/Add Mesh Colliders To Selected Hierarchy")]
    static void AddCollidersToSelectedHierarchy()
    {
        if (Selection.activeGameObject == null)
        {
            Debug.LogWarning("Please select a parent GameObject first.");
            return;
        }

        GameObject parent = Selection.activeGameObject;

        MeshFilter[] meshFilters = parent.GetComponentsInChildren<MeshFilter>(true);

        int count = 0;

        foreach (MeshFilter mf in meshFilters)
        {
            // Skip if already has any collider
            if (mf.GetComponent<Collider>() != null)
                continue;

            if (mf.sharedMesh == null)
                continue;

            MeshCollider mc = mf.gameObject.AddComponent<MeshCollider>();
            mc.sharedMesh = mf.sharedMesh;

            count++;
        }

        Debug.Log($"Added {count} Mesh Colliders under '{parent.name}'.");
    }
}
