using UnityEngine;
using System.Threading.Tasks;
public static class MutantTest
{
    static string St(Animator a) { var i = a.GetCurrentAnimatorStateInfo(0); return i.IsName("MutantWalk") ? "Walk" : i.IsName("JumpAttack") ? "Attack" : i.IsName("MutantDie") ? "Die" : "?"; }
    public static async Task<string> Run()
    {
        var m = GameObject.Find("Mutant");
        var a = m.GetComponentInChildren<Animator>();
        var erika = GameObject.Find("Erika Archer").GetComponent<Health>();
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < 14; i++)
        {
            await Task.Delay(500);
            sb.Append($"t={(i+1)*0.5:F1} {St(a)} speed={a.GetFloat("speed"):F2} erikaHP={erika.CurrentHealth}\n");
        }
        m.GetComponent<Health>().TakeDamage(1000f);
        await Task.Delay(1500);
        sb.Append($"after kill: {St(a)} agentEnabled={m.GetComponent<UnityEngine.AI.NavMeshAgent>().enabled}\n");
        return sb.ToString();
    }
}
