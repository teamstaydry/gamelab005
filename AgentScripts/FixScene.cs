using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
public static class FixScene
{
    public static string Go()
    {
        var m = GameObject.Find("Mutant");
        var a = m.GetComponent<Animator>();
        var humanAvatar = AssetDatabase.LoadAssetAtPath<Avatar>("Assets/Mutant/Mutant Walking.fbx");
        a.avatar = humanAvatar;

        // Wire Idle: default state, Idle<->Walk on speed, Idle->Attack.
        var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Mutant/MutantAnimator.controller");
        var sm = ctrl.layers[0].stateMachine;
        AnimatorState idle = null, walk = null, atk = null;
        foreach (var s in sm.states)
        {
            if (s.state.name == "Idle") idle = s.state;
            else if (s.state.name == "MutantWalk") walk = s.state;
            else if (s.state.name == "JumpAttack") atk = s.state;
        }
        if (idle.transitions.Length == 0)
        {
            sm.defaultState = idle;
            var i2w = idle.AddTransition(walk); i2w.hasExitTime = false; i2w.duration = 0.15f;
            i2w.AddCondition(AnimatorConditionMode.Greater, 0.1f, "speed");
            var w2i = walk.AddTransition(idle); w2i.hasExitTime = false; w2i.duration = 0.15f;
            w2i.AddCondition(AnimatorConditionMode.Less, 0.1f, "speed");
            var i2a = idle.AddTransition(atk); i2a.hasExitTime = false; i2a.duration = 0.1f;
            i2a.AddCondition(AnimatorConditionMode.If, 0, "attack");
            // Attack returns to idle; idle then flows into walk if the mutant is moving.
            foreach (var t in atk.transitions) atk.RemoveTransition(t);
            var a2i = atk.AddTransition(idle); a2i.hasExitTime = true; a2i.exitTime = 0.95f; a2i.duration = 0.15f;
            // Idle must not freeze with the walk speed multiplier: idle has none.
            EditorUtility.SetDirty(ctrl); AssetDatabase.SaveAssets();
        }
        EditorSceneManager.MarkSceneDirty(m.scene); EditorSceneManager.SaveScene(m.scene);
        return $"avatar={a.avatar.name} valid={a.avatar.isValid} human={a.avatar.isHuman} default={sm.defaultState.name}";
    }
}
