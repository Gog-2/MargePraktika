using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private InputActionReference _interactAction;
    [SerializeField] private float _interactDistance = 10f;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private LayerMask _raycastMask = ~0;

    private void OnEnable()
    {
        _interactAction.action.Enable();
        _interactAction.action.performed += OnInteract;
    }

    private void OnDisable()
    {
        _interactAction.action.performed -= OnInteract;
        _interactAction.action.Disable();
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (TryRaycast(out RaycastHit hit) &&
            hit.collider.TryGetComponent(out IInteractable interactable))
        {
            interactable.Interact();
        }
    }

    private bool TryRaycast(out RaycastHit hit)
    {
        Ray ray = new Ray(_cameraTransform.position, _cameraTransform.forward);
        return Physics.Raycast(ray, out hit, _interactDistance, _raycastMask);
    }

    private void OnDrawGizmos()
    {
        if (_cameraTransform == null) return;

        Vector3 origin = _cameraTransform.position;
        Vector3 end = origin + _cameraTransform.forward * _interactDistance;

        if (TryRaycast(out RaycastHit hit))
        {
            end = hit.point;
            Gizmos.color = hit.collider.TryGetComponent(out IInteractable _)
                ? Color.green
                : Color.yellow;
            Gizmos.DrawWireSphere(end, 0.1f);
        }
        else
        {
            Gizmos.color = Color.red;
        }

        Gizmos.DrawLine(origin, end);
    }
}