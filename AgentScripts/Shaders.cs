using UnityEngine;
using UnityEngine.Rendering;
public static class Shaders
{
    public static string Go()
    {
        var sb = new System.Text.StringBuilder("pipeline=" + (GraphicsSettings.currentRenderPipeline ? GraphicsSettings.currentRenderPipeline.name : "builtin") + "\n");
        foreach (var n in new[]{"Universal Render Pipeline/Particles/Unlit","Universal Render Pipeline/Particles/Simple Lit","Particles/Standard Unlit"})
            sb.AppendLine(n + " -> " + (Shader.Find(n) != null));
        return sb.ToString();
    }
}
