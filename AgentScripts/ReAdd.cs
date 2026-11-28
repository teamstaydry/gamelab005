using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class ReAdd
{
    public static string Go()
    {
        var go = Object.FindAnyObjectByType<PlayerController>().gameObject;
        GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
        if (go.GetComponent<HealthDebugKeys>() == null) go.AddComponent<HealthDebugKeys>();
        EditorSceneManager.MarkSceneDirty(go.scene); EditorSceneManager.SaveScene(go.scene);
        return "ok";
    }
}
