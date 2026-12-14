using UnityEngine;
using UnityEngine.InputSystem;

public class WindRunnerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Rigidbody rigidbodyComponent;
    [SerializeField] private Animator animator;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float minJumpDistance = 0.01f;
    [SerializeField] private float maxJumpDistance = 0.65f;
    [SerializeField] private LayerMask groundMask;

    [Header("UI")]
    [SerializeField] private GameObject inventoryMenu;

    private PlayerControls controls;
    private Vector2 moveInput;
    private bool isSprinting;
    private bool isGrounded;
    private bool jumpRequested;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");

    void Awake()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        controls = new PlayerControls();

        controls.Player.Move.performed += context => moveInput = context.ReadValue<Vector2>();
        controls.Player.Move.canceled += context => moveInput = Vector2.zero;

        controls.Player.Sprint.performed += context => isSprinting = true;
        controls.Player.Sprint.canceled += context => isSprinting = false;

        controls.Player.Jump.performed += context => jumpRequested = true;

        controls.Player.InventoryTogle.performed += InventoryToggle;
    }

    void Start()
    {
        if (inventoryMenu != null)
            inventoryMenu.SetActive(false);
    }

    void OnEnable() => controls.Player.Enable();
    void OnDisable() => controls.Player.Disable();

    void OnDestroy()
    {
        if (controls == null) return;

        controls.Player.InventoryTogle.performed -= InventoryToggle;
        controls.Dispose();
    }

    private void InventoryToggle(InputAction.CallbackContext context)
    {
        if (inventoryMenu == null) return;

        inventoryMenu.SetActive(!inventoryMenu.activeSelf);
    }

    void FixedUpdate()
    {
        if (inventoryMenu != null && inventoryMenu.activeSelf)
        {
            StopMovement();
            return;
        }

        isGrounded = Physics.Raycast(groundCheck.position, Vector3.down, out RaycastHit hit, maxJumpDistance, groundMask)
                     && hit.distance >= minJumpDistance;

        Vector3 moveDirection = GetCameraRelativeDirection();
        bool isMoving = moveDirection.sqrMagnitude > 0.01f;

        float targetSpeed = 0f;
        float animationSpeed = 0f;

        if (isMoving)
        {
            targetSpeed = isSprinting ? runSpeed : walkSpeed;
            animationSpeed = targetSpeed / runSpeed;

            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            rigidbodyComponent.MoveRotation(
                Quaternion.Slerp(rigidbodyComponent.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime)
            );
        }

        Vector3 currentVelocity = rigidbodyComponent.linearVelocity;
        currentVelocity.x = moveDirection.x * targetSpeed;
        currentVelocity.z = moveDirection.z * targetSpeed;
        rigidbodyComponent.linearVelocity = currentVelocity;

        animator.SetFloat(SpeedHash, animationSpeed, 0.1f, Time.fixedDeltaTime);
        animator.SetBool(IsGroundedHash, isGrounded);

        if (jumpRequested && isGrounded)
        {
            rigidbodyComponent.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            animator.SetTrigger(JumpHash);
        }

        jumpRequested = false;
    }

    private void StopMovement()
    {
        Vector3 velocity = rigidbodyComponent.linearVelocity;
        velocity.x = 0f;
        velocity.z = 0f;
        rigidbodyComponent.linearVelocity = velocity;

        animator.SetFloat(SpeedHash, 0f, 0.1f, Time.fixedDeltaTime);
        jumpRequested = false;
    }

    private Vector3 GetCameraRelativeDirection()
    {
        if (moveInput.sqrMagnitude < 0.01f)
            return Vector3.zero;

        if (cameraTransform == null)
            return new Vector3(moveInput.x, 0f, moveInput.y).normalized;

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;

        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        return (camForward * moveInput.y + camRight * moveInput.x).normalized;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawRay(groundCheck.position, Vector3.down * maxJumpDistance);

        Gizmos.color = Color.green;
        Gizmos.DrawRay(groundCheck.position, Vector3.down * minJumpDistance);
    }
}