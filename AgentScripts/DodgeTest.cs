using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System.Threading.Tasks;
public static class DodgeTest
{
    static string Clip(Animator a) { var i = a.GetCurrentAnimatorClipInfo(0); return i.Length > 0 ? i[0].clip.name : "none"; }
    static void Press(Mouse m, float v)
    {
        using (StateEvent.From(m, out var ptr))
        {
            m.leftButton.WriteValueIntoEvent(v, ptr);
            InputSystem.QueueEvent(ptr);
        }
    }
    static async Task Click(Mouse m)
    {
        Press(m, 1f); await Task.Delay(80);
        Press(m, 0f); await Task.Delay(80);
    }
    public static async Task<string> Run()
    {
        var erika = GameObject.Find("Erika Archer");
        var anim = erika.GetComponent<Animator>();
        var mouse = Mouse.current ?? InputSystem.AddDevice<Mouse>();
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"idle clip={Clip(anim)}");
        // Place the mutant far so no attack; double-click on the floor in front of her.
        GameObject.Find("Mutant").GetComponent<UnityEngine.AI.NavMeshAgent>().Warp(erika.transform.position + new Vector3(0, 0, -25));
        var cam = Camera.main;
        var target = erika.transform.position + new Vector3(4, 0, 0);
        var sp = cam.WorldToScreenPoint(target);
        InputState.Change(mouse.position, new Vector2(sp.x, sp.y));
        await Task.Delay(200);
        var start = erika.transform.position;
        await Click(mouse); await Click(mouse);
        for (int i = 0; i < 12; i++)
        {
            await Task.Delay(200);
            sb.AppendLine($"t={(i+1)*0.2:F1} clip={Clip(anim)} moved={(erika.transform.position - start).magnitude:F2} dir={(erika.transform.position - start).normalized}");
        }
        return sb.ToString();
    }
}
