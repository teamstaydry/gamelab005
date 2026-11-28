using UnityEngine;
using UnityEditor;
public static class DiveClip
{
    public static string Go()
    {
        AnimationClip clip = null;
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath("Assets/Player/Animations/Standing Dive Forward.fbx")) if (o is AnimationClip c && !c.name.StartsWith("__")) clip = c;
        var sb = new System.Text.StringBuilder($"clip={clip.name} len={clip.length}\n");
        foreach (var b in AnimationUtility.GetCurveBindings(clip))
            if (b.propertyName == "RootT.y" || b.propertyName == "RootT.z")
            {
                var curve = AnimationUtility.GetEditorCurve(clip, b);
                sb.Append(b.propertyName + ": ");
                for (float t = 0; t <= clip.length; t += 0.2f) sb.Append($"{t:F1}={curve.Evaluate(t):F2} ");
                sb.AppendLine();
            }
        return sb.ToString();
    }
}
