using UnityEngine;
using UnityEditor;
using System.IO;

public class SceneViewSnapshot
{
    [MenuItem("Tools/Capture Scene View")]
    static void CaptureSceneViewMenuItem()
    {
        SceneView sceneView = SceneView.lastActiveSceneView;

        if (sceneView == null)
        {
            Debug.LogError("No active Scene View found.");
            return;
        }

        // Enable scene lighting
        sceneView.sceneLighting = true;
        sceneView.Repaint();

        Camera sceneCamera = sceneView.camera;

        int width = 7680;
        int height = 4320;

        // Create Render Texture
        RenderTexture rt = new RenderTexture(width, height, 24);
        sceneCamera.targetTexture = rt;

        // Render the Scene View
        sceneCamera.Render();

        // Read pixels from Render Texture
        RenderTexture.active = rt;

        Texture2D capture = new Texture2D(width, height, TextureFormat.RGB24, false);
        capture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        capture.Apply();

        // Cleanup
        sceneCamera.targetTexture = null;
        RenderTexture.active = null;

        // Save image
        string filename = "FamilyPictureSnapshot2.png";
        string path = Path.Combine(Application.dataPath, filename);

        byte[] bytes = capture.EncodeToPNG();
        File.WriteAllBytes(path, bytes);

        Object.DestroyImmediate(capture);
        Object.DestroyImmediate(rt);

        AssetDatabase.Refresh();

        Debug.Log($"Scene View captured successfully!\nSaved to: {path}");
    }
}