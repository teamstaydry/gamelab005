using UnityEngine;
public static class Comps
{
    public static string Go()
    {
        var go = Object.FindAnyObjectByType<PlayerController>().gameObject;
        var sb = new System.Text.StringBuilder();
        foreach (var c in go.GetComponents<Component>()) sb.AppendLine(c == null ? "MISSING" : c.GetType().Name);
        return sb.ToString();
    }
}
