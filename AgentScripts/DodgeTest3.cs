using UnityEngine;
using System.Reflection;
using System.Threading.Tasks;
public static class DodgeTest3
{
    public static async Task<string> Run()
    {
        var erika = GameObject.Find("Erika Archer");
        var d = erika.GetComponent<DodgeDive>();
        var h = erika.GetComponent<Health>();
        var mut = GameObject.Find("Mutant");
        var cam = Camera.main;
        bool got = false; AttackStartedEvent ev = default;
        System.Action<AttackStartedEvent> handler = e => { got = true; ev = e; };
        await Task.Delay(5500); h.Heal(100f);
        mut.GetComponent<UnityEngine.AI.NavMeshAgent>().Warp(erika.transform.position + new Vector3(0, 0, -7));
        EventBus<AttackStartedEvent>.Subscribe(handler);
        for (int i = 0; i < 100 && !got; i++) await Task.Delay(100);
        EventBus<AttackStartedEvent>.Unsubscribe(handler);
        if (!got) return "no attack event";
        var sp = cam.WorldToScreenPoint(mut.transform.position); // click straight at the mutant
        var choose = typeof(DodgeDive).GetMethod("ChooseDirection", BindingFlags.NonPublic | BindingFlags.Instance);
        var dive = typeof(DodgeDive).GetMethod("Dive", BindingFlags.NonPublic | BindingFlags.Instance);
        var dir = (Vector3)choose.Invoke(d, new object[] { new Vector2(sp.x, sp.y) });
        d.StartCoroutine((System.Collections.IEnumerator)dive.Invoke(d, new object[] { dir }));
        float hp0 = h.CurrentHealth;
        await Task.Delay(3500);
        return $"event target matches={ev.TargetId == erika.GetEntityId()} impactIn={ev.ImpactTime - Time.time:F1}s(after wait) dir={dir} dirAlongAttackAxis(+=away from attacker, since landing is on Erika)={Vector3.Dot(dir, (ev.LandingPosition - ev.AttackerPosition).normalized) > 0} hp {hp0}->{h.CurrentHealth}";
    }
}
