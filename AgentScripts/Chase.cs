using UnityEngine;
using System.Threading.Tasks;
public static class Chase
{
    public static async Task<string> Run()
    {
        var robot = GameObject.Find("Robot");
        var erika = GameObject.Find("Erika Archer");
        var h = erika.GetComponent<Health>();
        var a = robot.GetComponent<UnityEngine.AI.NavMeshAgent>();
        float d0 = Vector3.Distance(robot.transform.position, erika.transform.position);
        await Task.Delay(6000);
        float d1 = Vector3.Distance(robot.transform.position, erika.transform.position);
        return $"onNavMesh={a.isOnNavMesh} dist {d0:F1}->{d1:F1} erikaHP={h.CurrentHealth}/{h.MaxHealth}";
    }
}
