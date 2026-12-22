using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private GameInput _gameInput;

    [Header("Items_image")]
    [SerializeField] private Image[] items;

    [Header("Slot_objects")]
    [SerializeField] private GameObject[] slotObjects;

    [Header("Inventory")]
    [SerializeField] private InventoryBootstrap _inventoryBootstrap;

    [Header("Animation_stat")]
    [SerializeField] private float selectedScale = 1.5f;
    [SerializeField] private float normalScale = 1f;
    [SerializeField] private float lerpSpeed = 10f;

    private IInventory _inventory;
    private int selectedIndex = -1;

    void Start()
    {
        for (int i = 0; i < slotObjects.Length; i++)
        {
            slotObjects[i].SetActive(false);
        }

        _inventory = _inventoryBootstrap.Inventory;
        _inventory.OnChanged += RefreshSlots;
        RefreshSlots();

        _gameInput.Controls.Player.Slot1.performed += OnItem1Selected;
        _gameInput.Controls.Player.Slot2.performed += OnItem2Selected;
        _gameInput.Controls.Player.Slot3.performed += OnItem3Selected;
        _gameInput.Controls.Player.Slot4.performed += OnItem4Selected;
        _gameInput.Controls.Player.Slot5.performed += OnItem5Selected;
    }

    void OnDestroy()
    {
        _inventory.OnChanged -= RefreshSlots;

        _gameInput.Controls.Player.Slot1.performed -= OnItem1Selected;
        _gameInput.Controls.Player.Slot2.performed -= OnItem2Selected;
        _gameInput.Controls.Player.Slot3.performed -= OnItem3Selected;
        _gameInput.Controls.Player.Slot4.performed -= OnItem4Selected;
        _gameInput.Controls.Player.Slot5.performed -= OnItem5Selected;
    }

    public void RefreshSlots()
    {
        for (int i = 0; i < items.Length; i++)
        {
            IInventorySlot slot = _inventory.Slots[i];

            if (slot.IsEmpty)
            {
                items[i].enabled = false;
                items[i].sprite = null;
            }
            else
            {
                items[i].enabled = true;
                items[i].sprite = slot.Item.Icon;
            }
        }
    }

    public IInventorySlot GetSelectedSlot()
    {
        if (selectedIndex < 0)
        {
            return null;
        }

        return _inventory.Slots[selectedIndex];
    }

    public void OnItem1Selected(InputAction.CallbackContext context)
    {
        if (context.performed) SelectSlot(0);
    }

    public void OnItem2Selected(InputAction.CallbackContext context)
    {
        if (context.performed) SelectSlot(1);
    }

    public void OnItem3Selected(InputAction.CallbackContext context)
    {
        if (context.performed) SelectSlot(2);
    }

    public void OnItem4Selected(InputAction.CallbackContext context)
    {
        if (context.performed) SelectSlot(3);
    }

    public void OnItem5Selected(InputAction.CallbackContext context)
    {
        if (context.performed) SelectSlot(4);
    }

    private void SelectSlot(int index)
    {
        if (index < 0 || index >= items.Length) return;

        if (selectedIndex == index) return;

        selectedIndex = index;

        for (int i = 0; i < slotObjects.Length; i++)
        {
            slotObjects[i].SetActive(i == index);
        }
    }

    void Update()
    {
        for (int i = 0; i < items.Length; i++)
        {
            float targetScale;
            if (i == selectedIndex)
            {
                targetScale = selectedScale;
            }
            else
            {
                targetScale = normalScale;
            }

            Vector3 currentScale = items[i].rectTransform.localScale;

            Vector3 newScale = new Vector3(
                Mathf.Lerp(currentScale.x, targetScale, Time.deltaTime * lerpSpeed),
                Mathf.Lerp(currentScale.y, targetScale, Time.deltaTime * lerpSpeed),
                currentScale.z
            );

            items[i].rectTransform.localScale = newScale;
        }
    }
}