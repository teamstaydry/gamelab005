using UnityEngine;

/// <summary>
/// Example listener: add to any GameObject to see events in the Console.
/// Shows the subscribe/unsubscribe pattern (always pair OnEnable/OnDisable).
/// </summary>
public class EventLogger : MonoBehaviour
{
    private void OnEnable()
    {
        EventBus<HealthGainedEvent>.Subscribe(OnHealthGained);
        EventBus<HealthLostEvent>.Subscribe(OnHealthLost);
        EventBus<PowerUpCollectedEvent>.Subscribe(OnPowerUpCollected);
    }

    private void OnDisable()
    {
        EventBus<HealthGainedEvent>.Unsubscribe(OnHealthGained);
        EventBus<HealthLostEvent>.Unsubscribe(OnHealthLost);
        EventBus<PowerUpCollectedEvent>.Unsubscribe(OnPowerUpCollected);
    }

    private void OnHealthGained(HealthGainedEvent e) =>
        Debug.Log($"{NameOf(e.TargetId)} gained {e.Amount} HP ({e.CurrentHealth}/{e.MaxHealth})");

    private void OnHealthLost(HealthLostEvent e) =>
        Debug.Log($"{NameOf(e.TargetId)} lost {e.Amount} HP ({e.CurrentHealth}/{e.MaxHealth})");

    private void OnPowerUpCollected(PowerUpCollectedEvent e) =>
        Debug.Log($"{NameOf(e.CollectorId)} collected {e.Type}");

    private static string NameOf(EntityId id)
    {
        var obj = Resources.EntityIdToObject(id);
        return obj != null ? obj.name : $"Entity#{id}";
    }
}
