using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

/// <summary>
/// Double left-click to dive. The dive heads toward the clicked point, but if an attack on this
/// entity is incoming (AttackStartedEvent), it never dives toward the attacker: it dives directly
/// away from it instead. The dive moves the NavMeshAgent with agent.Move, so it stays on the NavMesh.
/// Knows nothing about the Mutant; it only listens to the event.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class DodgeDive : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private float doubleClickWindow = 0.3f;

    [Header("Dive")]
    [SerializeField] private float diveDistance = 5f;
    [Tooltip("Roughly the length of the dive animation's travel (diveForward is 1.63s).")]
    [SerializeField] private float diveDuration = 1.3f;
    [SerializeField] private float diveCooldown = 1f;

    [Header("Animator")]
    [SerializeField] private string diveTriggerName = "dive";

    private NavMeshAgent agent;
    private Animator animator;
    private ClickToMoveAnimated clickToMove;
    private int diveHash;
    private float lastClickTime = -10f;
    private float nextDiveTime;
    private bool isDiving;

    // Most recent attack aimed at us.
    private bool hasIncomingAttack;
    private AttackStartedEvent incoming;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        clickToMove = GetComponent<ClickToMoveAnimated>();
        diveHash = Animator.StringToHash(diveTriggerName);
    }

    private void OnEnable() => EventBus<AttackStartedEvent>.Subscribe(OnAttackStarted);
    private void OnDisable()
    {
        EventBus<AttackStartedEvent>.Unsubscribe(OnAttackStarted);

        // Disabled mid-dive (e.g. on death): stop moving and release input.
        StopAllCoroutines();
        isDiving = false;
        if (clickToMove != null) clickToMove.InputLocked = false;
    }

    private void OnAttackStarted(AttackStartedEvent e)
    {
        if (e.TargetId != gameObject.GetEntityId()) return;
        incoming = e;
        hasIncomingAttack = true;
    }

    private void Update()
    {
        if (isDiving) return;

        var mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;

        bool isDouble = Time.time - lastClickTime <= doubleClickWindow;
        lastClickTime = Time.time;
        if (!isDouble || Time.time < nextDiveTime) return;

        lastClickTime = -10f; // a third click must not chain another dive
        StartCoroutine(Dive(ChooseDirection(mouse.position.ReadValue())));
    }

    private Vector3 ChooseDirection(Vector2 screenPos)
    {
        // Toward the clicked point, falling back to the way we are facing.
        Vector3 dir = transform.forward;
        var cam = Camera.main;
        if (cam != null && Physics.Raycast(cam.ScreenPointToRay(screenPos), out var hit))
            dir = hit.point - transform.position;
        dir.y = 0f;
        dir = dir.sqrMagnitude > 0.001f ? dir.normalized : transform.forward;

        // Never dive toward an attacker whose attack has not landed yet.
        if (hasIncomingAttack && Time.time < incoming.ImpactTime)
        {
            Vector3 away = transform.position - incoming.AttackerPosition;
            away.y = 0f;
            if (away.sqrMagnitude > 0.001f)
            {
                away.Normalize();
                if (Vector3.Dot(dir, away) < -0.3f) dir = away; // clicked toward the attacker
            }
        }
        return dir;
    }

    private IEnumerator Dive(Vector3 dir)
    {
        isDiving = true;
        nextDiveTime = Time.time + diveDuration + diveCooldown;
        if (clickToMove != null) clickToMove.InputLocked = true;

        agent.ResetPath();
        transform.rotation = Quaternion.LookRotation(dir);
        if (animator != null) animator.SetTrigger(diveHash);

        float t = 0f;
        float travelled = 0f;
        while (t < diveDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / diveDuration));
            float step = diveDistance * k - travelled;
            if (step > 0f)
            {
                agent.Move(dir * step);   // stays on the NavMesh, stops at its edge
                travelled += step;
            }
            yield return null;
        }

        agent.ResetPath();
        if (clickToMove != null) clickToMove.InputLocked = false;
        isDiving = false;
    }
}
