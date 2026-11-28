using UnityEngine;
using System.Threading.Tasks;

public static class Test
{
    public static async Task<string> Run()
    {
        var player = Object.FindAnyObjectByType<PlayerController>();
        var h = player.GetComponent<Health>();
        h.TakeDamage(30f, player.gameObject);
        h.Heal(10f);
        h.Heal(500f);          // should clamp to 60 actual
        h.TakeDamage(0f);      // ignored
        var cc = player.GetComponent<CharacterController>();
        for (int i = 0; i < 30; i++) { cc.Move(player.transform.forward * 0.1f); await Task.Delay(30); }
        bool pickupGone = GameObject.Find("TestPowerUp") == null;
        return $"hp={h.CurrentHealth}/{h.MaxHealth} pickupGone={pickupGone}";
    }
}
