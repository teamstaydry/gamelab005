using UnityEngine;
public static class Missing
{
    public static string Go()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include))
            if (GameObjectUtility_Count(go) > 0) sb.AppendLine(go.name + " missing=" + GameObjectUtility_Count(go));
        var t = GameObject.Find("TestPowerUp");
        sb.AppendLine("TestPowerUp exists=" + (t != null) + (t != null ? " pickup=" + (t.GetComponent<PowerUpPickup>() != null) + " scale=" + t.transform.localScale : ""));
        return sb.ToString();
    }
    static int GameObjectUtility_Count(GameObject g) => UnityEditor.GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(g);
}
