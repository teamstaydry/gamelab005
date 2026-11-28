using UnityEngine;
using System.Threading.Tasks;
public static class Dbg
{
    public static async Task<string> Go()
    {
        var p = Object.FindAnyObjectByType<PlayerController>();
        var t = GameObject.Find("TestPowerUp");
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"player={p.transform.position} entity={(p.GetComponent<GameEntity>()?.Id.ToString() ?? "NONE")} pickup={(t!=null?t.transform.position.ToString():"gone")} trig={(t!=null && t.GetComponent<Collider>().isTrigger)}");
        var cc = p.GetComponent<CharacterController>();
        for (int i = 0; i < 40; i++) { cc.Move(p.transform.forward * 0.1f); await Task.Delay(30); }
        t = GameObject.Find("TestPowerUp");
        sb.AppendLine($"after player={p.transform.position} pickup={(t!=null?"still":"gone")}");
        return sb.ToString();
    }
}
