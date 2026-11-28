using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class Rewire
{
    public static string Go()
    {
        var player = Object.FindAnyObjectByType<PlayerController>().gameObject;
        var ui = Object.FindAnyObjectByType<PowerUpToastUI>();
        var so = new SerializedObject(ui);
        so.FindProperty("player").objectReferenceValue = player;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(player.scene); EditorSceneManager.SaveScene(player.scene);
        return "ok";
    }
}
