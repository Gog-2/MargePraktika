using UnityEngine;
using UnityEngine.InputSystem;

public class inventory_button : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private GameInput _gameInput;

    [Header("Inventory_panel")]
    [SerializeField] private GameObject _panelInventory;
    private bool _isOpen;

    void Start()
    {
        _isOpen = _panelInventory.activeSelf;
        _gameInput.Controls.Player.InventoryTogle.performed += TogglePanel;
    }

    void OnDestroy()
    {
        _gameInput.Controls.Player.InventoryTogle.performed -= TogglePanel;
    }

    public void TogglePanel(InputAction.CallbackContext context)
    {
        _isOpen = !_isOpen;
        _panelInventory.SetActive(_isOpen);
    }
}
