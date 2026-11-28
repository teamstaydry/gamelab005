using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Chases a target with a NavMeshAgent, plays walk / attack / death animations, and attacks with a
/// leap: it records where the target is when the attack starts, jumps to that spot, and damages the
/// target if it is still in range on landing (so a moving target can dodge). It only needs a Transform to follow and a Health on that target to
/// hurt; it knows nothing about the player. Damage goes through Health, which publishes
/// HealthLostEvent (with this object's EntityId as the source). If this object has its own Health,
/// the death animation plays when that Health reaches zero (listened to via HealthLostEvent).
///
/// Animator parameters expected: float "speed", trigger "attack", trigger "die".
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class ChaseAndAttack : MonoBehaviour
{
    [SerializeField] private Transform target;

    [Header("Chase")]
    [SerializeField] private float repathInterval = 0.2f;

    [Header("Attack")]
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float damage = 10f;
    [Tooltip("Time between attack starts. Should be at least the attack clip length (3.7s for JumpAttack).")]
    [SerializeField] private float attackCooldown = 4f;
    [Tooltip("Seconds into the attack animation at which the mutant leaves the ground.")]
    [SerializeField] private float leapStartDelay = 0.6f;
    [Tooltip("How long the leap takes. Takeoff + duration should be when the clip lands (about 1.7s for JumpAttack).")]
    [SerializeField] private float leapDuration = 1.1f;
    [Tooltip("Stop this far short of the recorded target position (0 = land exactly on it).")]
    [SerializeField] private float landingStandoff = 0f;
    [Tooltip("How long the agent stays rooted while the attack animation plays.")]
    [SerializeField] private float attackLockTime = 3.5f;

    [Header("After Target Dies")]
    [Tooltip("How far (units) the mutant walks away from the dead target before switching itself off. ~10 steps.")]
    [SerializeField] private float retreatDistance = 10f;

    [Header("Animator Parameters")]
    [SerializeField] private string speedParam = "speed";
    [SerializeField] private string attackParam = "attack";
    [SerializeField] private string dieParam = "die";

    private NavMeshAgent agent;
    private Animator animator;
    private Health targetHealth;
    private int speedHash, attackHash, dieHash;
    private float nextRepathTime;
    private float nextAttackTime;
    private bool isAttacking;
    private bool isDead;
    private bool targetDead;
    private bool retreating;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        speedHash = Animator.StringToHash(speedParam);
        attackHash = Animator.StringToHash(attackParam);
        dieHash = Animator.StringToHash(dieParam);

        // Stop just inside attack range so the robot doesn't push into the target.
        agent.stoppingDistance = attackRange * 0.8f;

        // The agent moves us; animations must not.
        if (animator != null) animator.applyRootMotion = false;
    }

    private void OnEnable()
    {
        EventBus<HealthLostEvent>.Subscribe(OnHealthLost);
        EventBus<EntityDiedEvent>.Subscribe(OnEntityDied);
    }

    private void OnDisable()
    {
        EventBus<HealthLostEvent>.Unsubscribe(OnHealthLost);
        EventBus<EntityDiedEvent>.Unsubscribe(OnEntityDied);
    }

    private void Start()
    {
        CacheTargetHealth();
    }

    private void Update()
    {
        if (isDead) return;

        UpdateWalkAnimation();

        // Target is dead: let any attack in progress finish, then walk away and switch off.
        if (targetDead)
        {
            if (!isAttacking) UpdateRetreat();
            return;
        }

        if (target == null || !agent.isOnNavMesh || isAttacking) return;

        if (targetHealth == null) CacheTargetHealth();
        if (targetHealth != null && targetHealth.IsDead)
        {
            agent.ResetPath();
            return;
        }

        if (Time.time >= nextRepathTime)
        {
            nextRepathTime = Time.time + repathInterval;
            agent.SetDestination(target.position);
        }

        TryStartAttack();
    }

    private void UpdateWalkAnimation()
    {
        if (animator == null) return;
        // Walk clip speed follows how fast the agent is really moving (0 when stopped).
        float normalized = agent.enabled && agent.speed > 0f ? agent.velocity.magnitude / agent.speed : 0f;
        animator.SetFloat(speedHash, Mathf.Clamp01(normalized));
    }

    private bool TargetInRange()
    {
        Vector3 offset = target.position - transform.position;
        offset.y = 0f;
        return offset.sqrMagnitude <= attackRange * attackRange;
    }

    private void TryStartAttack()
    {
        if (targetHealth == null || Time.time < nextAttackTime || !TargetInRange()) return;
        StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;

        agent.isStopped = true;
        agent.ResetPath();
        FaceTarget();
        if (animator != null) animator.SetTrigger(attackHash);

        // Remember where the target was when the attack started; the leap goes there, not to where it moves to.
        Vector3 launchPos = transform.position;
        Vector3 landPos = ResolveLandingPoint(launchPos, target.position);

        if (targetHealth != null)
            EventBus<AttackStartedEvent>.Publish(new AttackStartedEvent(
                gameObject.GetEntityId(), targetHealth.EntityId, launchPos, landPos,
                Time.time + leapStartDelay + leapDuration));

        yield return new WaitForSeconds(leapStartDelay);

        // Leave the NavMesh agent's control while airborne, then hand control back on landing.
        agent.enabled = false;
        float t = 0f;
        while (t < leapDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / leapDuration));
            transform.position = Vector3.Lerp(launchPos, landPos, k);
            yield return null;
        }
        transform.position = landPos;
        agent.enabled = true;
        agent.Warp(landPos);
        agent.isStopped = true;

        // The hit only lands if the target is still close and alive when the mutant touches down.
        bool hit = !isDead && targetHealth != null && TargetInRange();
        if (hit) targetHealth.TakeDamage(damage, gameObject.GetEntityId());

        EventBus<AttackLandedEvent>.Publish(new AttackLandedEvent(
            gameObject.GetEntityId(),
            targetHealth != null ? targetHealth.EntityId : default,
            landPos, hit));

        float elapsed = leapStartDelay + leapDuration;
        yield return new WaitForSeconds(Mathf.Max(0f, attackLockTime - elapsed));

        if (!isDead) agent.isStopped = false;
        isAttacking = false;
    }

    // Landing spot = recorded target position (optionally stopping short), snapped onto the NavMesh.
    private Vector3 ResolveLandingPoint(Vector3 from, Vector3 targetPos)
    {
        Vector3 pos = targetPos;
        if (landingStandoff > 0f)
        {
            Vector3 toSelf = from - targetPos;
            toSelf.y = 0f;
            if (toSelf.sqrMagnitude > 0.0001f) pos += toSelf.normalized * landingStandoff;
        }
        return NavMesh.SamplePosition(pos, out var hit, 2f, NavMesh.AllAreas) ? hit.position : from;
    }

    private void FaceTarget()
    {
        Vector3 dir = target.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(dir);
    }

    private void OnHealthLost(HealthLostEvent e)
    {
        if (isDead || e.CurrentHealth > 0f) return;
        if (e.TargetId != gameObject.GetEntityId()) return;
        Die();
    }

    // The target died: stop hunting. An attack in progress is left to finish; Update then handles the retreat.
    private void OnEntityDied(EntityDiedEvent e)
    {
        if (isDead || targetHealth == null || e.EntityId != targetHealth.EntityId) return;
        targetDead = true;
    }

    private void UpdateRetreat()
    {
        if (!agent.isOnNavMesh) { FinishRetreat(); return; }

        if (!retreating)
        {
            retreating = true;
            Vector3 away = transform.position - target.position;
            away.y = 0f;
            away = away.sqrMagnitude > 0.001f ? away.normalized : -transform.forward;

            Vector3 goal = transform.position + away * retreatDistance;
            if (!NavMesh.SamplePosition(goal, out var hit, 5f, NavMesh.AllAreas)) { FinishRetreat(); return; }

            agent.stoppingDistance = 0.1f;
            agent.isStopped = false;
            agent.SetDestination(hit.position);
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
            FinishRetreat();
    }

    private void FinishRetreat()
    {
        if (agent.isOnNavMesh)
        {
            agent.ResetPath();
            agent.isStopped = true;
        }
        if (animator != null) animator.SetFloat(speedHash, 0f);
        enabled = false;
    }

    private void Die()
    {
        isDead = true;
        StopAllCoroutines();
        if (agent.isOnNavMesh) agent.isStopped = true;
        agent.enabled = false;
        if (animator != null) animator.SetTrigger(dieHash);
    }

    private void CacheTargetHealth()
    {
        if (target != null) targetHealth = target.GetComponentInParent<Health>();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
