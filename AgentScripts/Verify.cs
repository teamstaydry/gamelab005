using UnityEngine;
using System.Threading.Tasks;
public static class Verify
{
    public static async Task<string> Run()
    {
        var sb = new System.Text.StringBuilder();
        var t = GameObject.Find("TestPowerUp");
        sb.AppendLine("pickup script on TestPowerUp: " + (t != null && t.GetComponent<PowerUpPickup>() != null));
        var erika = GameObject.Find("Erika Archer");
        var h = erika.GetComponent<Health>();
        var bar = Object.FindAnyObjectByType<HealthBarUI>();
        var label = bar.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        var mut = GameObject.Find("Mutant"); mut.GetComponent<ChaseAndAttack>().enabled = false;
        await Task.Delay(300);
        h.TakeDamage(35f); await Task.Delay(200);
        sb.AppendLine("after damage label=" + label.text);
        h.Heal(10f); await Task.Delay(200);
        sb.AppendLine("after heal label=" + label.text);
        // walk Erika through the pickup
        var agent = erika.GetComponent<UnityEngine.AI.NavMeshAgent>();
        agent.SetDestination(t.transform.position);
        for (int i = 0; i < 60 && GameObject.Find("TestPowerUp") != null; i++) await Task.Delay(100);
        await Task.Delay(300);
        var texts = Object.FindAnyObjectByType<PowerUpToastUI>().GetComponentsInChildren<TMPro.TextMeshProUGUI>(true);
        foreach (var x in texts) if (x.name.Contains("PowerUp")) sb.AppendLine($"{x.name}: '{x.text}' active={x.gameObject.activeSelf}");
        sb.AppendLine("pickup consumed=" + (GameObject.Find("TestPowerUp") == null));
        return sb.ToString();
    }
}
