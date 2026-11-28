using UnityEngine;
using System.Reflection;
using System.Threading.Tasks;
public static class DodgeTest2
{
    static string Clip(Animator a) { var i = a.GetCurrentAnimatorClipInfo(0); return i.Length > 0 ? i[0].clip.name : "none"; }
    static async Task<string> Dive(DodgeDive d, Vector2 screen, string label)
    {
        var erika = d.gameObject; var anim = erika.GetComponent<Animator>();
        var choose = typeof(DodgeDive).GetMethod("ChooseDirection", BindingFlags.NonPublic | BindingFlags.Instance);
        var dive = typeof(DodgeDive).GetMethod("Dive", BindingFlags.NonPublic | BindingFlags.Instance);
        var dir = (Vector3)choose.Invoke(d, new object[] { screen });
        var start = erika.transform.position;
        d.StartCoroutine((System.Collections.IEnumerator)dive.Invoke(d, new object[] { dir }));
        var sb = new System.Text.StringBuilder($"{label}: dir={dir}\n");
        bool sawDive = false;
        for (int i = 0; i < 12; i++)
        {
            await Task.Delay(200);
            if (Clip(anim) == "diveForward") sawDive = true;
            if (i == 5 || i == 11) sb.AppendLine($"  t={(i+1)*0.2:F1} clip={Clip(anim)} moved={(erika.transform.position - start).magnitude:F2}");
        }
        sb.AppendLine($"  sawDiveClip={sawDive}");
        return sb.ToString();
    }
    public static async Task<string> Run()
    {
        var erika = GameObject.Find("Erika Archer");
        var d = erika.GetComponent<DodgeDive>();
        var cam = Camera.main;
        var mut = GameObject.Find("Mutant");
        mut.GetComponent<UnityEngine.AI.NavMeshAgent>().Warp(erika.transform.position + new Vector3(0, 0, -25));
        mut.GetComponent<ChaseAndAttack>().enabled = false;
        await Task.Delay(300);
        var sb = new System.Text.StringBuilder();

        // 1. No incoming attack: dive toward the clicked point (+X).
        var p1 = cam.WorldToScreenPoint(erika.transform.position + new Vector3(4, 0, 0));
        sb.Append(await Dive(d, new Vector2(p1.x, p1.y), "no attack, click +X"));
        await Task.Delay(1500);

        // 2. Attack incoming from +X side; click toward the attacker (+X) -> must dive away (-X).
        var pos = erika.transform.position;
        var attacker = pos + new Vector3(3, 0, 0);
        EventBus<AttackStartedEvent>.Publish(new AttackStartedEvent(mut.GetEntityId(), erika.GetEntityId(), attacker, pos, Time.time + 1.7f));
        var p2 = cam.WorldToScreenPoint(pos + new Vector3(4, 0, 0));
        sb.Append(await Dive(d, new Vector2(p2.x, p2.y), "attack from +X, click toward attacker"));
        return sb.ToString();
    }
}
