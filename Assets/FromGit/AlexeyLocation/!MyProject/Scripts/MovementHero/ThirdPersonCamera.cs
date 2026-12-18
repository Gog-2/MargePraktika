using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameInput _gameInput;
    [SerializeField] private WindRunnerMovement _windRunnerMovement;
    [SerializeField] private Transform _target;
    [SerializeField] private Vector3 _targetOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Orbit")]
    [SerializeField] private float _distance = 4.5f;
    [SerializeField] private float _sensitivity = 0.15f;
    [SerializeField] private float _minPitch = -30f;
    [SerializeField] private float _maxPitch = 70f;

    [Header("Collision")]
    [SerializeField] private LayerMask _collisionMask = ~0;
    [SerializeField] private float _cameraRadius = 0.2f;
    [SerializeField] private float _minDistance = 0.8f;

    private Transform _transform;
    private InputAction _lookAction;
    private float _yaw;
    private float _pitch;

    private void Awake()
    {
        _transform = transform;

        Vector3 startAngles = _transform.eulerAngles;
        _yaw = startAngles.y;
        _pitch = startAngles.x;
        _pitch = Mathf.Clamp(_pitch, _minPitch, _maxPitch);
    }

    private void Start()
    {
        _lookAction = _gameInput.Controls.Player.Look;
        _windRunnerMovement.ChangeLockCamera(false);
    }

    private void LateUpdate()
    {
        if (_windRunnerMovement.IsWait)
        {
            return;
        }

        UpdateAngles();

        Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        Vector3 pivot = _target.position + _targetOffset;
        Vector3 direction = rotation * Vector3.back;
        float distance = GetCameraDistance(pivot, direction);

        _transform.SetPositionAndRotation(pivot + direction * distance, rotation);
    }

    private void UpdateAngles()
    {
        Vector2 look = _lookAction.ReadValue<Vector2>();
        if (look.sqrMagnitude <= 0f)
        {
            return;
        }

        _yaw += look.x * _sensitivity;
        _pitch -= look.y * _sensitivity;
        _pitch = Mathf.Clamp(_pitch, _minPitch, _maxPitch);
    }

    private float GetCameraDistance(Vector3 pivot, Vector3 direction)
    {
        RaycastHit hit;
        if (Physics.SphereCast(pivot, 
                _cameraRadius, 
                direction, out hit, 
                _distance, 
                _collisionMask, 
                QueryTriggerInteraction.Ignore))
        {
            return Mathf.Clamp(hit.distance, _minDistance, _distance);
        }

        return _distance;
    }

    private void OnValidate()
    {
        _minDistance = Mathf.Min(_minDistance, _distance);
        _maxPitch = Mathf.Max(_minPitch, _maxPitch);
    }
}
