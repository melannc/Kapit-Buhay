using UnityEngine;
using UnityEditor;

public class AddMeshColliders : EditorWindow
{
    [MenuItem("Tools/Add Mesh Colliders To All In Hierarchy")]
    static void AddCollidersToAll()
    {
        MeshFilter[] allMeshFilters = GameObject.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None);
        int count = 0;

        foreach (MeshFilter mf in allMeshFilters)
        {
            // Skip if already has a collider
            if (mf.GetComponent<Collider>() != null) continue;

            MeshCollider mc = mf.gameObject.AddComponent<MeshCollider>();
            mc.sharedMesh = mf.sharedMesh;
            count++;
        }

        Debug.Log($"Added {count} Mesh Colliders!");
    }
}