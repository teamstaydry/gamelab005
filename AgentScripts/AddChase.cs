using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class AddChase
{
    public static string Go()
    {
        var robot = GameObject.Find("Robot");
        var erika = GameObject.Find("Erika Archer");
        var c = robot.GetComponent<ChaseAndAttack>() ?? robot.AddComponent<ChaseAndAttack>();
        var so = new SerializedObject(c);
        so.FindProperty("target").objectReferenceValue = erika.transform;
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(robot.scene); EditorSceneManager.SaveScene(robot.scene);
        var a = robot.GetComponent<UnityEngine.AI.NavMeshAgent>();
        return $"ok robotSpeed={a.speed} robotPos={robot.transform.position} erika={erika.transform.position}";
    }
}
