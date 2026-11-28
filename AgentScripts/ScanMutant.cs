using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
public static class ScanMutant
{
    public static string Go()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include))
        {
            if (!go.name.ToLower().Contains("mutant")) continue;
            sb.AppendLine($"{go.name} parent={(go.transform.parent ? go.transform.parent.name : "-")} pos={go.transform.position}");
            foreach (var c in go.GetComponents<Component>()) sb.AppendLine("   - " + (c == null ? "MISSING" : c.GetType().FullName));
            var anim = go.GetComponentInChildren<Animator>();
            if (anim != null && anim.runtimeAnimatorController != null)
            {
                var path = AssetDatabase.GetAssetPath(anim.runtimeAnimatorController);
                sb.AppendLine("   controller=" + path + " rootMotion=" + anim.applyRootMotion);
                var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
                foreach (var p in ctrl.parameters) sb.AppendLine($"   param {p.name} ({p.type})");
                foreach (var l in ctrl.layers)
                    foreach (var s in l.stateMachine.states)
                    {
                        sb.AppendLine($"   state {s.state.name}{(l.stateMachine.defaultState == s.state ? " [default]" : "")}");
                        foreach (var t in s.state.transitions)
                        {
                            var conds = string.Join(", ", System.Array.ConvertAll(t.conditions, c => $"{c.parameter} {c.mode} {c.threshold}"));
                            sb.AppendLine($"      -> {(t.destinationState ? t.destinationState.name : "exit")} [{conds}] exitTime={t.hasExitTime}");
                        }
                    }
                foreach (var l in ctrl.layers)
                    foreach (var t in l.stateMachine.anyStateTransitions)
                        sb.AppendLine($"   any -> {t.destinationState.name} [{string.Join(", ", System.Array.ConvertAll(t.conditions, c => $"{c.parameter} {c.mode}"))}]");
            }
        }
        return sb.Length > 0 ? sb.ToString() : "no mutant in scene";
    }
}
