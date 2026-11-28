using UnityEngine;
public static class Scan
{
    public static string Go()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include))
        {
            if (go.transform.parent != null) continue;
            sb.AppendLine($"{go.name} pos={go.transform.position}");
            if (go.name.ToLower().Contains("robot"))
                foreach (var c in go.GetComponents<Component>()) sb.AppendLine("   - " + (c == null ? "MISSING" : c.GetType().FullName));
        }
        return sb.ToString();
    }
}
