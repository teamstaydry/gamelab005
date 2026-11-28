using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class Clean
{
    public static string Go()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include))
        {
            int n = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
            if (n > 0) sb.AppendLine($"{go.name}: removed {n}");
        }
        var s = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(s); EditorSceneManager.SaveScene(s);
        return sb.Length > 0 ? sb.ToString() : "none";
    }
}
