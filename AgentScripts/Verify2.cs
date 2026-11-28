using UnityEngine;
using System.Threading.Tasks;
public static class Verify2
{
    public static async Task<string> Run()
    {
        var erika = GameObject.Find("Erika Archer");
        var agent = erika.GetComponent<UnityEngine.AI.NavMeshAgent>();
        var t = GameObject.Find("TestPowerUp");
        GameObject.Find("Mutant").GetComponent<ChaseAndAttack>().enabled = false;
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"erika={erika.transform.position} pickup={t.transform.position}");
        for (int i = 0; i < 80 && GameObject.Find("TestPowerUp") != null; i++)
        {
            var to = t.transform.position - erika.transform.position; to.y = 0;
            agent.Move(to.normalized * 0.12f);
            await Task.Delay(30);
        }
        await Task.Delay(300);
        foreach (var x in Object.FindAnyObjectByType<PowerUpToastUI>().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true))
            if (x.name.Contains("PowerUp")) sb.AppendLine($"{x.name}: '{x.text}' active={x.gameObject.activeSelf}");
        sb.AppendLine("pickup consumed=" + (GameObject.Find("TestPowerUp") == null) + " erika=" + erika.transform.position);
        return sb.ToString();
    }
}
