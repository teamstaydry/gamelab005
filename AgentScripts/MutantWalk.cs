using UnityEngine;
using System.Threading.Tasks;
public static class MutantWalk
{
    static string St(Animator a) { var i = a.GetCurrentAnimatorStateInfo(0); return i.IsName("MutantWalk") ? "Walk" : i.IsName("JumpAttack") ? "Attack" : i.IsName("MutantDie") ? "Die" : "?"; }
    public static async Task<string> Run()
    {
        var m = GameObject.Find("Mutant");
        var agent = m.GetComponent<UnityEngine.AI.NavMeshAgent>();
        var a = m.GetComponentInChildren<Animator>();
        var erika = GameObject.Find("Erika Archer");
        agent.Warp(erika.transform.position + new Vector3(0, 0, -8f));
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < 10; i++)
        {
            await Task.Delay(500);
            sb.Append($"t={(i+1)*0.5:F1} {St(a)} speed={a.GetFloat("speed"):F2} dist={Vector3.Distance(m.transform.position, erika.transform.position):F1} normTime={a.GetCurrentAnimatorStateInfo(0).normalizedTime:F2}\n");
        }
        return sb.ToString();
    }
}
