using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Temporary test helper: J = take 10 damage, K = heal 10. Remove once real damage sources exist.
/// </summary>
[RequireComponent(typeof(Health))]
public class HealthDebugKeys : MonoBehaviour
{
    private Health health;

    private void Awake() => health = GetComponent<Health>();

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.jKey.wasPressedThisFrame) health.TakeDamage(10f, health.EntityId);
        if (keyboard.kKey.wasPressedThisFrame) health.Heal(10f);
    }
}
