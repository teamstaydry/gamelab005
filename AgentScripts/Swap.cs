using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class Swap
{
    public static string Go()
    {
        var go = GameObject.Find("Erika Archer");
        var old = go.GetComponent<Unity.AI.Navigation.Samples.ClickToMove>();
        if (old != null) Object.DestroyImmediate(old);
        if (go.GetComponent<ClickToMoveAnimated>() == null) go.AddComponent<ClickToMoveAnimated>();
        EditorSceneManager.MarkSceneDirty(go.scene); EditorSceneManager.SaveScene(go.scene);
        return "ok";
    }
}
