using UnityEngine;
using System.Threading.Tasks;
public static class Test3
{
    public static async Task<string> Run()
    {
        // NPC: a plain entity with no player scripts, touching a fresh pickup.
        var npc = new GameObject("NPC_Test");
        
        var rb = npc.AddComponent<Rigidbody>(); rb.isKinematic = true;
        npc.AddComponent<SphereCollider>();
        npc.transform.position = new Vector3(5, 1, 5);
        var p = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        p.name = "NpcPowerUp";
        p.GetComponent<Collider>().isTrigger = true;
        p.AddComponent<PowerUpPickup>();
        p.transform.position = new Vector3(5, 1, 5);
        await Task.Delay(500);
        var player = Object.FindAnyObjectByType<PlayerController>();
        player.GetComponent<Health>().TakeDamage(20f, npc.GetEntityId());
        await Task.Delay(300);
        return $"npcPickupGone={GameObject.Find("NpcPowerUp") == null}";
    }
}
