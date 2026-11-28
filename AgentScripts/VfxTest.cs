using UnityEngine;
using System.Threading.Tasks;
public static class VfxTest
{
    static bool landed; static Vector3 pos; static bool hit;
    public static async Task<string> Arm()
    {
        landed = false;
        await Task.Delay(5500);
        var erika = GameObject.Find("Erika Archer"); var mut = GameObject.Find("Mutant");
        mut.GetComponent<UnityEngine.AI.NavMeshAgent>().Warp(erika.transform.position + new Vector3(0, 0, -7));
        System.Action<AttackLandedEvent> h = null;
        h = e => { landed = true; pos = e.Position; hit = e.Hit; };
        EventBus<AttackLandedEvent>.Subscribe(h);
        // wait for the landing, then slow time so the effect can be captured
        for (int i = 0; i < 150 && !landed; i++) await Task.Delay(50);
        if (!landed) return "no landing";
        await Task.Delay(120);
        Time.timeScale = 0.03f;
        EventBus<AttackLandedEvent>.Unsubscribe(h);
        int count = Object.FindObjectsByType<ParticleSystem>().Length;
        return $"landed at {pos} hit={hit} particleSystems={count}";
    }
    public static string Restore() { Time.timeScale = 1f; return "ok"; }
}
