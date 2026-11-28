using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class Setup
{
    public static string All()
    {
        var player = Object.FindFirstObjectByType<PlayerController>();
        if (player == null) return "no player";
        var go = player.gameObject;
        if (go.GetComponent<Health>() == null) go.AddComponent<Health>();
        if (go.GetComponent<HealthDebugKeys>() == null) go.AddComponent<HealthDebugKeys>();
        if (go.GetComponent<EventLogger>() == null) go.AddComponent<EventLogger>();

        if (GameObject.Find("TestPowerUp") == null)
        {
            var p = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            p.name = "TestPowerUp";
            p.transform.localScale = Vector3.one * 0.6f;
            p.transform.position = go.transform.position + go.transform.forward * 2f + Vector3.up * 0.8f;
            p.GetComponent<Collider>().isTrigger = true;
            p.AddComponent<PowerUpPickup>();
        }
        EditorSceneManager.MarkSceneDirty(go.scene);
        EditorSceneManager.SaveScene(go.scene);
        return $"ok player={go.name} pos={go.transform.position} fwd={go.transform.forward}";
    }
}
