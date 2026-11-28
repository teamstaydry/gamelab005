using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class SetLeap
{
    public static string Go()
    {
        var m = GameObject.Find("Mutant");
        var so = new SerializedObject(m.GetComponent<ChaseAndAttack>());
        so.FindProperty("leapStartDelay").floatValue = 0.6f;
        so.FindProperty("leapDuration").floatValue = 1.1f;
        so.FindProperty("attackCooldown").floatValue = 4f;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(m.scene); EditorSceneManager.SaveScene(m.scene);
        return "ok";
    }
}
