using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
public static class WireDive
{
    public static string Go()
    {
        var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Player/Animations/PlayerAnimController.controller");
        var sm = ctrl.layers[0].stateMachine;
        var sb = new System.Text.StringBuilder();
        foreach (var t in sm.anyStateTransitions) sb.AppendLine($"existing any->{t.destinationState.name} exit={t.hasExitTime} conds={t.conditions.Length}");
        bool has = false; foreach (var p in ctrl.parameters) if (p.name == "dive") has = true;
        if (!has)
        {
            ctrl.AddParameter("dive", AnimatorControllerParameterType.Trigger);
            AnimatorState dive = null, idle = null;
            foreach (var s in sm.states) { if (s.state.name == "diveForward") dive = s.state; if (s.state.name == "idle") idle = s.state; }
            var t1 = sm.AddAnyStateTransition(dive);
            t1.hasExitTime = false; t1.duration = 0.1f; t1.canTransitionToSelf = false;
            t1.AddCondition(AnimatorConditionMode.If, 0, "dive");
            var t2 = dive.AddTransition(idle);
            t2.hasExitTime = true; t2.exitTime = 0.9f; t2.duration = 0.15f;
            EditorUtility.SetDirty(ctrl); AssetDatabase.SaveAssets();
            sb.AppendLine("wired dive");
        }
        var erika = GameObject.Find("Erika Archer");
        if (erika.GetComponent<DodgeDive>() == null) erika.AddComponent<DodgeDive>();
        EditorSceneManager.MarkSceneDirty(erika.scene); EditorSceneManager.SaveScene(erika.scene);
        return sb.ToString();
    }
}
