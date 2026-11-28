using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class StripEntity
{
    public static string Go()
    {
        int n = 0;
        foreach (var e in Object.FindObjectsByType<GameEntity>(FindObjectsInactive.Include)) { Object.DestroyImmediate(e); n++; }
        var s = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(s); EditorSceneManager.SaveScene(s);
        return "removed " + n;
    }
}
