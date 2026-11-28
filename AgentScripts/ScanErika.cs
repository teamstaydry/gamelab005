using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
public static class ScanErika
{
    public static string Go()
    {
        var go = GameObject.Find("Erika Archer");
        var sb = new System.Text.StringBuilder();
        foreach (var c in go.GetComponents<Component>()) sb.AppendLine("- " + (c == null ? "MISSING" : c.GetType().Name + (c is Behaviour b ? " enabled=" + b.enabled : "")));
        var a = go.GetComponentInChildren<Animator>();
        sb.AppendLine($"avatar={(a.avatar? a.avatar.name+" human="+a.avatar.isHuman:"none")} rootMotion={a.applyRootMotion}");
        var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(AssetDatabase.GetAssetPath(a.runtimeAnimatorController));
        foreach (var p in ctrl.parameters) sb.AppendLine($"param {p.name} ({p.type})");
        foreach (var s in ctrl.layers[0].stateMachine.states)
        {
            var clip = s.state.motion as AnimationClip;
            sb.AppendLine($"state {s.state.name}{(ctrl.layers[0].stateMachine.defaultState == s.state ? " [default]" : "")} clip={(clip? clip.name+" len="+clip.length.ToString("F2")+" loop="+clip.isLooping+" human="+clip.isHumanMotion:"none")}");
            foreach (var t in s.state.transitions) sb.AppendLine($"    -> {(t.destinationState? t.destinationState.name:"exit")} [{string.Join(",", System.Array.ConvertAll(t.conditions, c => c.parameter+" "+c.mode+" "+c.threshold))}] exit={t.hasExitTime}");
        }
        foreach (var t in ctrl.layers[0].stateMachine.anyStateTransitions) sb.AppendLine($"any -> {t.destinationState.name} [{string.Join(",", System.Array.ConvertAll(t.conditions, c => c.parameter+" "+c.mode))}]");
        sb.AppendLine("controllerPath=" + AssetDatabase.GetAssetPath(a.runtimeAnimatorController));
        return sb.ToString();
    }
}
