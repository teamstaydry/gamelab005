using UnityEngine;

// All game events live here. Add new ones as small readonly structs.
// Events identify entities by Unity's EntityId, never by object reference or concrete type.
// Resolve one back to an object with Resources.EntityIdToObject(id) if you really need to.

public readonly struct HealthGainedEvent : IGameEvent
{
    public readonly EntityId TargetId;
    public readonly float Amount;
    public readonly float CurrentHealth;
    public readonly float MaxHealth;

    public HealthGainedEvent(EntityId targetId, float amount, float currentHealth, float maxHealth)
    {
        TargetId = targetId;
        Amount = amount;
        CurrentHealth = currentHealth;
        MaxHealth = maxHealth;
    }
}

public readonly struct HealthLostEvent : IGameEvent
{
    public readonly EntityId TargetId;
    public readonly EntityId SourceId; // EntityId.None if there is no source (e.g. environmental damage)
    public readonly float Amount;
    public readonly float CurrentHealth;
    public readonly float MaxHealth;

    public HealthLostEvent(EntityId targetId, EntityId sourceId, float amount, float currentHealth, float maxHealth)
    {
        TargetId = targetId;
        SourceId = sourceId;
        Amount = amount;
        CurrentHealth = currentHealth;
        MaxHealth = maxHealth;
    }
}

public enum PowerUpType
{
    SpeedBoost,
    Shield,
    DamageBoost,
    Soup
}

/// <summary>
/// Published by a pickup when any collider touches it. CollectorId can be the player, an NPC...
/// whoever cares (UI, speed system, audio) filters on the ID.
/// </summary>
public readonly struct PowerUpCollectedEvent : IGameEvent
{
    public readonly EntityId CollectorId;
    public readonly PowerUpType Type;
    public readonly Vector3 Position;

    public PowerUpCollectedEvent(EntityId collectorId, PowerUpType type, Vector3 position)
    {
        CollectorId = collectorId;
        Type = type;
        Position = position;
    }
}

/// <summary>
/// Published when an entity commits to an attack on a target, before it lands. Lets the target
/// (or UI, audio...) react, e.g. dodge. AttackerPosition is where it started, LandingPosition is
/// where the attack will hit, ImpactTime is the Time.time at which it lands.
/// </summary>
public readonly struct AttackStartedEvent : IGameEvent
{
    public readonly EntityId AttackerId;
    public readonly EntityId TargetId;
    public readonly Vector3 AttackerPosition;
    public readonly Vector3 LandingPosition;
    public readonly float ImpactTime;

    public AttackStartedEvent(EntityId attackerId, EntityId targetId, Vector3 attackerPosition,
                              Vector3 landingPosition, float impactTime)
    {
        AttackerId = attackerId;
        TargetId = targetId;
        AttackerPosition = attackerPosition;
        LandingPosition = landingPosition;
        ImpactTime = impactTime;
    }
}

/// <summary>
/// Published at the moment an attack lands (e.g. the mutant touches down after its leap).
/// Hit says whether the target was still in range. Position is the point of impact.
/// </summary>
public readonly struct AttackLandedEvent : IGameEvent
{
    public readonly EntityId AttackerId;
    public readonly EntityId TargetId;
    public readonly Vector3 Position;
    public readonly bool Hit;

    public AttackLandedEvent(EntityId attackerId, EntityId targetId, Vector3 position, bool hit)
    {
        AttackerId = attackerId;
        TargetId = targetId;
        Position = position;
        Hit = hit;
    }
}

/// <summary>
/// Published once by Health when an entity's health reaches zero (after its final HealthLostEvent).
/// Anything that cares (death animation, game over UI, enemy AI...) filters on EntityId.
/// </summary>
public readonly struct EntityDiedEvent : IGameEvent
{
    public readonly EntityId EntityId;
    public readonly EntityId KillerId; // EntityId.None if there was no source

    public EntityDiedEvent(EntityId entityId, EntityId killerId)
    {
        EntityId = entityId;
        KillerId = killerId;
    }
}
