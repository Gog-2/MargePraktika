using UnityEngine;

public class InventoryBootstrap : MonoBehaviour
{
    [SerializeField] private int _inventoryCapacity = 18;
    [SerializeField] private InventoryView _inventoryView;

    public IInventory Inventory { get; private set; }

    private void Awake()
    {
        Inventory = new Inventory(_inventoryCapacity);
        _inventoryView.Initialize(Inventory);
    }
}
