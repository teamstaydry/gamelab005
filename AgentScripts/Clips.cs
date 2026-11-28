using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
public static class Clips
{
    public static string Go()
    {
        var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Mutant/MutantAnimator.controller");
        var sb = new System.Text.StringBuilder();
        foreach (var s in ctrl.layers[0].stateMachine.states)
        {
            var clip = s.state.motion as AnimationClip;
            sb.AppendLine($"{s.state.name}: clip={(clip ? clip.name : "none")} len={(clip ? clip.length.ToString("F2") : "-")} loop={(clip ? clip.isLooping.ToString() : "-")} speed={s.state.speed}");
        }
        sb.AppendLine("layers=" + ctrl.layers.Length);
        var path = "Assets/Mutant";
        foreach (var f in new[]{"Mutant Jump Attack","Mutant Dying","Mutant Walking"})
        {
            var imp = (ModelImporter)AssetImporter.GetAtPath($"{path}/{f}.fbx");
            foreach (var c in imp.clipAnimations.Length > 0 ? imp.clipAnimations : imp.defaultClipAnimations)
                sb.AppendLine($"{f}: take={c.name} loop={c.loopTime} lockXZ={c.lockRootPositionXZ} bakeY={c.keepOriginalPositionY} events={c.events.Length}");
        }
        return sb.ToString();
    }
}
