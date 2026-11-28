using UnityEngine;
using UnityEditor;
public static class Jump
{
    public static string Go()
    {
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Mutant/Mutant Jump Attack.fbx");
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath("Assets/Mutant/Mutant Jump Attack.fbx")) if (o is AnimationClip c && !c.name.StartsWith("__")) clip = c;
        var sb = new System.Text.StringBuilder($"clip={clip.name} len={clip.length}\n");
        foreach (var b in AnimationUtility.GetCurveBindings(clip))
            if (b.propertyName == "RootT.y" || b.propertyName == "RootT.z" || b.propertyName == "RootT.x")
            {
                var curve = AnimationUtility.GetEditorCurve(clip, b);
                sb.Append(b.propertyName + ": ");
                for (float t = 0; t <= clip.length; t += 0.25f) sb.Append($"{t:F2}={curve.Evaluate(t):F2} ");
                sb.AppendLine();
            }
        return sb.ToString();
    }
}
