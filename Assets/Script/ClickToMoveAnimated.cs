using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

/// <summary>
/// Copy of the AI Navigation sample ClickToMove that also drives the character's walk animation.
/// Left click sets the NavMeshAgent destination; the Animator's walk bool is true while the agent moves.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class ClickToMoveAnimated : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private string walkBoolName = "walk";
    [Tooltip("Agent speed (units/sec) above which the walk animation plays.")]
    [SerializeField] private float walkSpeedThreshold = 0.1f;

    /// <summary>While true (e.g. during a dodge) clicks are ignored and the walk animation is off.</summary>
    public bool InputLocked { get; set; }

    private NavMeshAgent agent;
    private Animator animator;
    private int walkHash;
    private RaycastHit hitInfo;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        walkHash = Animator.StringToHash(walkBoolName);

        if (animator == null)
        {
            Debug.LogError($"[ClickToMoveAnimated] No Animator found on {gameObject.name} or its children!");
            return;
        }

        // The NavMeshAgent moves the character, so the animation must not move it as well.
        animator.applyRootMotion = false;
    }

    private void Update()
    {
        HandleClick();
        UpdateAnimation();
    }

    private void HandleClick()
    {
        if (InputLocked) return;

        var mouse = Mouse.current;
        if (mouse == null) return;

        var keyboard = Keyboard.current;
        bool shiftPressed = keyboard != null && keyboard.leftShiftKey.isPressed;

        if (mouse.leftButton.wasPressedThisFrame && !shiftPressed)
        {
            var cam = Camera.main;
            if (cam == null) return;

            var ray = cam.ScreenPointToRay(mouse.position.ReadValue());
            if (Physics.Raycast(ray.origin, ray.direction, out hitInfo))
                agent.destination = hitInfo.point;
        }
    }

    private void UpdateAnimation()
    {
        if (animator == null) return;

        bool isWalking = !InputLocked && agent.velocity.magnitude > walkSpeedThreshold;
        animator.SetBool(walkHash, isWalking);
    }
}
