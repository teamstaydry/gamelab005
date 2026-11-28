using UnityEngine;
using System.Threading.Tasks;
public static class Diag2
{
    public static async Task<string> Run()
    {
        var m = GameObject.Find("Mutant");
        var a = m.GetComponent<Animator>();
        var smr = m.GetComponentInChildren<SkinnedMeshRenderer>();
        var erika = GameObject.Find("Erika Archer");
        m.GetComponent<UnityEngine.AI.NavMeshAgent>().Warp(erika.transform.position + new Vector3(0, 0, -10f));
        var sb = new System.Text.StringBuilder();
        System.Func<float> pose = () => { float s = 0; foreach (var b in smr.bones) if (b) s += b.localRotation.x + b.localRotation.y * 2 + b.localRotation.z * 3; return s; };
        for (int i = 0; i < 14; i++)
        {
            var info = a.GetCurrentAnimatorClipInfo(0);
            sb.AppendLine($"t={i*0.5:F1} clip={(info.Length>0?info[0].clip.name:"none")} speed={a.GetFloat("speed"):F2} poseSum={pose():F3}");
            await Task.Delay(500);
        }
        return sb.ToString();
    }
}
