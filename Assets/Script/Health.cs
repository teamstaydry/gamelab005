using UnityEngine;

/// <summary>
/// Holds health for any entity (player, NPCs...). It never talks to UI, audio, etc.
/// directly; it just publishes events on the EventBus, tagged with this object's EntityId.
/// </summary>
public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float startingHealth = 100f;

    public float CurrentHealth { get; private set; }
    public float MaxHealth => maxHealth;
    public bool IsDead => CurrentHealth <= 0f;
    public EntityId EntityId => gameObject.GetEntityId();

    private void Awake()
    {
        CurrentHealth = Mathf.Clamp(startingHealth, 0f, maxHealth);
    }

    public void TakeDamage(float amount, EntityId sourceId = default)
    {
        if (amount <= 0f || IsDead) return;

        float previous = CurrentHealth;
        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        float actual = previous - CurrentHealth;

        EventBus<HealthLostEvent>.Publish(
            new HealthLostEvent(EntityId, sourceId, actual, CurrentHealth, maxHealth));

        if (IsDead)
            EventBus<EntityDiedEvent>.Publish(new EntityDiedEvent(EntityId, sourceId));
    }

    public void Heal(float amount)
    {
        if (amount <= 0f || IsDead || CurrentHealth >= maxHealth) return;

        float previous = CurrentHealth;
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        float actual = CurrentHealth - previous;

        EventBus<HealthGainedEvent>.Publish(
            new HealthGainedEvent(EntityId, actual, CurrentHealth, maxHealth));
    }
}
