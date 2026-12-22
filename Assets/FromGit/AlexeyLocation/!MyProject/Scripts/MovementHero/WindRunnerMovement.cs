using Cysharp.Threading.Tasks;
using KTs.Practice.Scripts;
using UnityEngine;
using UnityEngine.InputSystem;

public class WindRunnerMovement : MonoBehaviour
{
    public static WindRunnerMovement instance;
    
    [Header("References")]
    [SerializeField] private GameInput _input;
    [SerializeField] private Unit _unit;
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

    [Header("Setting Fight")] 
    [SerializeField] private float _coldownFight = 1.9f;

    [Header("UI")]
    [SerializeField] private GameObject inventoryMenu;

    public bool IsWait => _isStay;
    
    private Vector2 moveInput;
    private bool isSprinting;
    private bool isGrounded;
    private bool jumpRequested;
    private bool _isStay;
    private bool _canFight = true;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int FightHash = Animator.StringToHash("Fight");

    void Start()
    {
        instance = this;
        

        _input.Controls.Player.Move.performed += context => moveInput = context.ReadValue<Vector2>();
        _input.Controls.Player.Move.canceled += context => moveInput = Vector2.zero;

        _input.Controls.Player.Sprint.performed += context => isSprinting = true;
        _input.Controls.Player.Sprint.canceled += context => isSprinting = false;

        _input.Controls.Player.Jump.performed += context => jumpRequested = true;

        _input.Controls.Player.InventoryTogle.performed += InventoryToggle;

        _input.Controls.Player.Attack.performed += Attack;
        
        inventoryMenu.SetActive(false);
    }

    void OnEnable() =>  _input.Controls.Player.Enable();
    void OnDisable() =>  _input.Controls.Player.Disable();

    void OnDestroy()
    {
        _input.Controls.Player.InventoryTogle.performed -= InventoryToggle;
        _input.Controls.Dispose();
    }

    private void Attack(InputAction.CallbackContext context)
    {
        if (_canFight)
        {
            _canFight = false;
            _unit.Attack();
            animator.SetTrigger(FightHash);
            HitColdown().Forget();
        }
    }

    private async UniTaskVoid HitColdown()
    {
        await UniTask.WaitForSeconds(_coldownFight);
        animator.ResetTrigger(FightHash);
        _canFight = true;
    }

    private void InventoryToggle(InputAction.CallbackContext context)
    {
        inventoryMenu.SetActive(!inventoryMenu.activeSelf);
        ChangeLockCamera(inventoryMenu.activeSelf);
    }

    public void ChangeLockCamera(bool lockCamera)
    {
        if (lockCamera)
        {
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
            _isStay = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            _isStay = false;
        }
    }

    void FixedUpdate()
    {
        if (_isStay)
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
        Gizmos.color = Color.red;
        Gizmos.DrawRay(groundCheck.position, Vector3.down * maxJumpDistance);

        Gizmos.color = Color.green;
        Gizmos.DrawRay(groundCheck.position, Vector3.down * minJumpDistance);
    }
}