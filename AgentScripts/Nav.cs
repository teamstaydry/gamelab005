using UnityEngine;
using UnityEngine.AI;
using System.Threading.Tasks;
public static class Nav
{
    public static string Comps()
    {
        var c = Object.FindAnyObjectByType<ClickToMoveAnimated>();
        if (c == null) return "no ClickToMoveAnimated in scene";
        var sb = new System.Text.StringBuilder();
        foreach (var x in c.GetComponents<Component>()) sb.AppendLine(x == null ? "MISSING" : $"{x.GetType().Name} enabled={(x is Behaviour b ? b.enabled.ToString() : "-")}");
        return sb.ToString();
    }
    public static async Task<string> Walk()
    {
        var c = Object.FindAnyObjectByType<ClickToMoveAnimated>();
        var agent = c.GetComponent<NavMeshAgent>();
        var anim = c.GetComponentInChildren<Animator>();
        var start = c.transform.position;
        bool set = agent.isOnNavMesh && agent.SetDestination(start + c.transform.forward * 4f);
        await Task.Delay(800);
        bool walkingMid = anim.GetBool("walk");
        float speedMid = agent.velocity.magnitude;
        await Task.Delay(6000);
        bool walkingEnd = anim.GetBool("walk");
        return $"onNavMesh={agent.isOnNavMesh} set={set} walkMid={walkingMid} speedMid={speedMid:F2} moved={(c.transform.position - start).magnitude:F2} walkEnd={walkingEnd}";
    }
}
