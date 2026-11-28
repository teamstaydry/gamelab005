using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class FixPickup
{
    public static string Go()
    {
        var t = GameObject.Find("TestPowerUp");
        GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t);
        if (t.GetComponent<PowerUpPickup>() == null) t.AddComponent<PowerUpPickup>();
        EditorSceneManager.MarkSceneDirty(t.scene); EditorSceneManager.SaveScene(t.scene);
        return "ok pickup=" + (t.GetComponent<PowerUpPickup>() != null);
    }
}
