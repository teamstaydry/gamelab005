using UnityEngine;
public static class Comps2
{
    public static string Go()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("scene=" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().path);
        var go = GameObject.Find("Erika Archer");
        if (go == null) return "no Erika";
        foreach (var c in go.GetComponents<Component>()) sb.AppendLine(c == null ? "MISSING" : $"{c.GetType().FullName} enabled={(c is Behaviour b ? b.enabled.ToString() : "-")}");
        return sb.ToString();
    }
}
