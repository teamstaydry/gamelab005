using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Reacts to this entity's own death (EntityDiedEvent): plays the die animation, stops any
/// NavMeshAgent movement and switches off the behaviours you list (input, abilities...).
/// It knows nothing about what those behaviours are, nor about game over UI or enemies;
/// they listen to the same event on their own.
///
/// Animator parameter expected: trigger "die".
/// </summary>
public class DeathHandler : MonoBehaviour
{
    [Tooltip("Behaviours to disable on death (click-to-move, dodge, player controller...).")]
    [SerializeField] private Behaviour[] disableOnDeath;
    [SerializeField] private string dieParam = "die";

    private Animator animator;
    private NavMeshAgent agent;
    private Health health;
    private int dieHash;
    private bool isDead;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();
        dieHash = Animator.StringToHash(dieParam);
    }

    private void OnEnable() => EventBus<EntityDiedEvent>.Subscribe(OnEntityDied);
    private void OnDisable() => EventBus<EntityDiedEvent>.Unsubscribe(OnEntityDied);

    private void OnEntityDied(EntityDiedEvent e)
    {
        if (isDead || health == null || e.EntityId != health.EntityId) return;
        isDead = true;

        foreach (var b in disableOnDeath)
            if (b != null) b.enabled = false;

        if (agent != null && agent.isOnNavMesh)
        {
            agent.ResetPath();
            agent.isStopped = true;
        }

        if (animator != null) animator.SetTrigger(dieHash);
    }
}
