using UnityEngine;

/// <summary>
/// Spawns an effect prefab wherever an attack lands. Listens to AttackLandedEvent only, so it
/// works for any attacker and needs no reference to one.
/// </summary>
public class ImpactVfxSpawner : MonoBehaviour
{
    [SerializeField] private GameObject impactPrefab;
    [SerializeField] private float lifetime = 3f;
    [Tooltip("Also play the effect when the attack misses (the target dodged).")]
    [SerializeField] private bool playOnMiss = true;

    private void OnEnable() => EventBus<AttackLandedEvent>.Subscribe(OnAttackLanded);
    private void OnDisable() => EventBus<AttackLandedEvent>.Unsubscribe(OnAttackLanded);

    private void OnAttackLanded(AttackLandedEvent e)
    {
        if (impactPrefab == null || (!e.Hit && !playOnMiss)) return;

        var vfx = Instantiate(impactPrefab, e.Position, Quaternion.identity);
        Destroy(vfx, lifetime);
    }
}
