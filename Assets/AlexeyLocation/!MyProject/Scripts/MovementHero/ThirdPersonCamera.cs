using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Orbit Settings")]
    [SerializeField] private float distance = 4.5f;
    [SerializeField] private float sensitivity = 0.15f;
    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 70f;
    [SerializeField] private float rotationSmoothTime = 0.05f;

    [Header("Collision")]
    [SerializeField] private LayerMask collisionMask;
    [SerializeField] private float cameraRadius = 0.2f;
    [SerializeField] private float minDistance = 0.8f;

    private PlayerControls controls;
    private Vector2 lookInput;
    private float yaw;
    private float pitch = 15f;
    private Vector3 currentRotation;
    private Vector3 rotationVelocity;

    void Awake()
    {
        controls = new PlayerControls();
        controls.Player.Look.performed += context => lookInput = context.ReadValue<Vector2>();
        controls.Player.Look.canceled += context => lookInput = Vector2.zero;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnEnable() => controls.Player.Enable();
    void OnDisable() => controls.Player.Disable();

    void LateUpdate()
    {
        yaw += lookInput.x * sensitivity;
        pitch -= lookInput.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Vector3 targetRotation = new Vector3(pitch, yaw, 0f);
        currentRotation = Vector3.SmoothDamp(currentRotation, targetRotation, ref rotationVelocity, rotationSmoothTime);

        Quaternion rotation = Quaternion.Euler(currentRotation);
        Vector3 pivotPosition = target.position + targetOffset;
        Vector3 direction = rotation * Vector3.back;

        float actualDistance = distance;
        if (Physics.SphereCast(pivotPosition, cameraRadius, direction, out RaycastHit hit, distance, collisionMask))
        {
            actualDistance = Mathf.Clamp(hit.distance, minDistance, distance);
        }

        transform.position = pivotPosition + direction * actualDistance;
        transform.rotation = rotation;
    }
}