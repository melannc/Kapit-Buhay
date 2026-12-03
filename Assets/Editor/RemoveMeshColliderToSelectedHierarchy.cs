using UnityEditor;
using UnityEngine;

public class RemoveMeshColliderToSelectedHierarchy : EditorWindow
{
    [MenuItem("Tools/Remove Mesh Colliders From Selected Hierarchy")]
    static void RemoveCollidersFromSelectedHierarchy()
    {
        if (Selection.activeGameObject == null)
        {
            Debug.LogWarning("Please select a GameObject first.");
            return;
        }

        GameObject parent = Selection.activeGameObject;

        MeshCollider[] meshColliders = parent.GetComponentsInChildren<MeshCollider>(true);

        int count = 0;

        foreach (MeshCollider mc in meshColliders)
        {
            Undo.DestroyObjectImmediate(mc);
            count++;
        }

        Debug.Log($"Removed {count} Mesh Colliders under '{parent.name}'.");
    }
}