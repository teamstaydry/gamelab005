using UnityEngine;
using UnityEditor;
public static class Vals
{
    public static string Go()
    {
        var c = GameObject.Find("Mutant").GetComponent<ChaseAndAttack>();
        var so = new SerializedObject(c);
        var sb = new System.Text.StringBuilder();
        var it = so.GetIterator(); it.NextVisible(true);
        while (it.NextVisible(false)) sb.AppendLine($"{it.name}={(it.propertyType==SerializedPropertyType.Float?it.floatValue.ToString():it.propertyType==SerializedPropertyType.String?it.stringValue:"ref")}");
        var a = GameObject.Find("Mutant").GetComponent<UnityEngine.AI.NavMeshAgent>();
        sb.AppendLine($"agent stopDist={a.stoppingDistance} radius={a.radius} speed={a.speed}");
        return sb.ToString();
    }
}
