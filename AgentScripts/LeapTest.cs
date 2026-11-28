using UnityEngine;
using System.Threading.Tasks;
public static class LeapTest
{
    public static async Task<string> Run()
    {
        var m = GameObject.Find("Mutant");
        var agent = m.GetComponent<UnityEngine.AI.NavMeshAgent>();
        var erika = GameObject.Find("Erika Archer");
        var h = erika.GetComponent<Health>();
        var anim = m.GetComponent<Animator>();
        await Task.Delay(5000);
        agent.Warp(erika.transform.position + new Vector3(0, 0, -8f)); h.Heal(100f);
        var sb = new System.Text.StringBuilder();
        bool near = false; float tAtk = -1;
        for (int i = 0; i < 120; i++)
        {
            await Task.Delay(100);
            float d = Vector3.Distance(m.transform.position, erika.transform.position);
            bool atk = anim.GetCurrentAnimatorStateInfo(0).IsName("JumpAttack") && !anim.IsInTransition(0);
            if (d < 3.2) near = true;
            if (near && atk && tAtk < 0) { tAtk = Time.time; sb.AppendLine($"attack begins, dist={d:F2}"); }
            if (tAtk >= 0) { sb.AppendLine($"  +{Time.time - tAtk:F1}s dist={d:F2} y={m.transform.position.y:F2} hp={h.CurrentHealth}"); if (Time.time - tAtk > 3f) break; }
        }
        sb.AppendLine("erika=" + erika.transform.position);
        return sb.ToString();
    }
}
