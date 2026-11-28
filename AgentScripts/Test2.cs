using UnityEngine;
using System.Threading.Tasks;
public static class Test2
{
    public static async Task<string> Hurt()
    {
        var p = Object.FindAnyObjectByType<PlayerController>();
        p.GetComponent<Health>().TakeDamage(55f);
        await Task.Delay(1500);
        return "hurt";
    }
    public static async Task<string> Pick()
    {
        var p = Object.FindAnyObjectByType<PlayerController>();
        var cc = p.GetComponent<CharacterController>();
        for (int i = 0; i < 30; i++) { cc.Move(p.transform.forward * 0.1f); await Task.Delay(30); }
        return "picked";
    }
}
