using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Marker interface for all game events. Implement it on a struct (no GC allocations).
/// </summary>
public interface IGameEvent { }

/// <summary>
/// Typed, static event bus. Publishers and subscribers only need to know the event type,
/// never each other.
///
///   EventBus<HealthLostEvent>.Subscribe(OnHealthLost);
///   EventBus<HealthLostEvent>.Unsubscribe(OnHealthLost);
///   EventBus<HealthLostEvent>.Publish(new HealthLostEvent(gameObject, 10, 90, 100));
/// </summary>
public static class EventBus<T> where T : struct, IGameEvent
{
    private static readonly List<Action<T>> handlers = new List<Action<T>>();

    static EventBus()
    {
        EventBusRegistry.Register(Clear);
    }

    public static void Subscribe(Action<T> handler)
    {
        if (handler == null || handlers.Contains(handler)) return;
        handlers.Add(handler);
    }

    public static void Unsubscribe(Action<T> handler)
    {
        handlers.Remove(handler);
    }

    public static void Publish(T evt)
    {
        // Iterate backwards so handlers can safely unsubscribe themselves while being called.
        for (int i = handlers.Count - 1; i >= 0; i--)
        {
            if (i >= handlers.Count) continue;
            try
            {
                handlers[i].Invoke(evt);
            }
            catch (Exception e)
            {
                // One broken listener must not stop the others.
                Debug.LogException(e);
            }
        }
    }

    public static void Clear() => handlers.Clear();
}

/// <summary>
/// Clears every bus on play-mode start, so stale subscribers don't survive
/// when "Enter Play Mode Options" (domain reload disabled) is used.
/// </summary>
internal static class EventBusRegistry
{
    private static readonly List<Action> clearActions = new List<Action>();

    public static void Register(Action clear) => clearActions.Add(clear);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ClearAll()
    {
        foreach (var clear in clearActions) clear();
    }
}
