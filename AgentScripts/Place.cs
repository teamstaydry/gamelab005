using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class Place
{
    public static string Go()
    {
        var p = Object.FindAnyObjectByType<PlayerController>();
        var t = GameObject.Find("TestPowerUp");
        string before = $"player={p.transform.position}";
        t.transform.position = p.transform.position + p.transform.forward * 3f + Vector3.up * 0.8f;
        EditorSceneManager.MarkSceneDirty(t.scene); EditorSceneManager.SaveScene(t.scene);
        return before + " pickup=" + t.transform.position;
    }
}
