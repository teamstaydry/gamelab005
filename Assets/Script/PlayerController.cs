using UnityEngine;
using UnityEngine.InputSystem; // Required for Keyboard.current

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Animation Parameter Names")]
    [SerializeField] private string walkBoolName = "walk";
    [SerializeField] private string punchTriggerName = "punch";

    // Component References
    private CharacterController characterController;
    private Animator animator;
    private Vector3 movementDirection;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();

        if (animator == null)
        {
            Debug.LogError($"[PlayerController] No Animator found on {gameObject.name} or its children!");
        }
    }

    private void Update()
    {
        HandleInput();
        HandleMovement();
        HandleRotation();
        UpdateAnimationStates();
    }

    private void HandleInput()
    {
        // Safety check to ensure a keyboard is connected and active
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        float horizontal = 0f;
        float vertical = 0f;

        // Combined Direct Keyboard Checks (WASD + Arrow Keys)
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)    vertical += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)  vertical -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) horizontal += 1f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)  horizontal -= 1f;

        // Process final direction vector
        movementDirection = Vector3.ClampMagnitude(new Vector3(horizontal, 0f, vertical), 1f);

        // Direct Check for Punch Action (Spacebar)
        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            TriggerPunch();
        }
    }

    private void HandleMovement()
    {
        if (movementDirection.magnitude >= 0.1f)
        {
            characterController.Move(movementDirection * moveSpeed * Time.deltaTime);
        }
    }

    private void HandleRotation()
    {
        if (movementDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movementDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    private void UpdateAnimationStates()
    {
        if (animator == null) return;

        bool isWalking = movementDirection.magnitude > 0.1f;
        animator.SetBool(walkBoolName, isWalking);
    }

    private void TriggerPunch()
    {
        if (animator == null) return;

        animator.SetTrigger(punchTriggerName);
    }
}
