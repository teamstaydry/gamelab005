using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
public static class RigAnim
{
    public static string Go()
    {
        // 1. Walk clip must loop.
        var imp = (ModelImporter)AssetImporter.GetAtPath("Assets/Mutant/Mutant Walking.fbx");
        var clips = imp.clipAnimations.Length > 0 ? imp.clipAnimations : imp.defaultClipAnimations;
        foreach (var c in clips) c.loopTime = true;
        imp.clipAnimations = clips;
        imp.SaveAndReimport();

        // 2. Controller: parameters + transitions.
        var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Mutant/MutantAnimator.controller");
        if (ctrl.parameters.Length == 0)
        {
            ctrl.AddParameter("speed", AnimatorControllerParameterType.Float);
            ctrl.AddParameter("attack", AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("die", AnimatorControllerParameterType.Trigger);

            var sm = ctrl.layers[0].stateMachine;
            AnimatorState walk = null, atk = null, die = null;
            foreach (var s in sm.states)
            {
                if (s.state.name == "MutantWalk") walk = s.state;
                else if (s.state.name == "JumpAttack") atk = s.state;
                else if (s.state.name == "MutantDie") die = s.state;
            }
            walk.speedParameterActive = true; walk.speedParameter = "speed";

            var t1 = walk.AddTransition(atk);
            t1.hasExitTime = false; t1.duration = 0.1f; t1.AddCondition(AnimatorConditionMode.If, 0, "attack");

            var t2 = atk.AddTransition(walk);
            t2.hasExitTime = true; t2.exitTime = 0.95f; t2.duration = 0.15f;

            var t3 = sm.AddAnyStateTransition(die);
            t3.hasExitTime = false; t3.duration = 0.1f; t3.canTransitionToSelf = false;
            t3.AddCondition(AnimatorConditionMode.If, 0, "die");
            EditorUtility.SetDirty(ctrl);
            AssetDatabase.SaveAssets();
        }

        // 3. Health on the Mutant so the death animation has a trigger.
        var mutant = GameObject.Find("Mutant");
        if (mutant.GetComponent<Health>() == null) mutant.AddComponent<Health>();
        EditorSceneManager.MarkSceneDirty(mutant.scene); EditorSceneManager.SaveScene(mutant.scene);
        return "ok params=" + ctrl.parameters.Length;
    }
}
