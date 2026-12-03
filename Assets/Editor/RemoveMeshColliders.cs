using UnityEngine;
using UnityEditor;

public class RemoveMeshColliders : EditorWindow
{
    [MenuItem("Tools/Remove All Mesh Colliders In Hierarchy")]
    static void RemoveAllMeshColliders()
    {
        MeshCollider[] allColliders = GameObject.FindObjectsByType<MeshCollider>(FindObjectsSortMode.None);
        int count = allColliders.Length;

        foreach (MeshCollider mc in allColliders)
        {
            DestroyImmediate(mc);
        }

        Debug.Log($"Removed {count} Mesh Colliders!");
    }
}