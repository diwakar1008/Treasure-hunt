using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryController : MonoBehaviour
{
    private const int HotbarActionCount = 5;

    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private PlayerData playerData;
    [SerializeField] private InventoryView inventoryView;

    private InventoryModel inventory;
    private InputAction toggleInventoryAction;
    private readonly InputAction[] hotbarActions = new InputAction[HotbarActionCount];

    private void Awake()
    {
        int inventoryCapacity = playerData != null ? playerData.inventoryCapacity : 20;
        int hotbarCapacity = playerData != null ? playerData.hotbarSize : HotbarActionCount;

        inventory = new InventoryModel(inventoryCapacity);

        if (playerData != null && playerData.startingItems != null)
        {
            foreach (InventoryItem startingItem in playerData.startingItems)
            {
                if (startingItem != null && startingItem.itemData != null)
                {
                    inventory.AddItem(startingItem.itemData, startingItem.quantity);
                }
            }
        }

        if (inventoryView != null)
        {
            inventoryView.Initialize(inventory, inventoryCapacity, hotbarCapacity);
        }

        CacheActions();
    }

    public bool AddItem(ItemData itemData, int quantity = 1)
    {
        bool added = inventory.AddItem(itemData, quantity);

        if (added)
        {
            inventoryView?.Refresh();
        }

        return added;
    }

    public bool RemoveItemAt(int index, int quantity = 1)
    {
        bool removed = inventory.RemoveItemAt(index, quantity);

        if (removed)
        {
            inventoryView?.Refresh();
        }

        return removed;
    }

    public InventoryItem GetSelectedHotbarItem()
    {
        int index = inventoryView != null ? inventoryView.SelectedHotbarIndex : 0;
        return inventory.GetSlot(index);
    }

    private void OnEnable()
    {
        EnableActions();
    }

    private void OnDisable()
    {
        DisableActions();
    }

    private void CacheActions()
    {
        InputActionMap actionMap = inputActions != null ? inputActions.FindActionMap("Inventory") : null;

        toggleInventoryAction = actionMap != null ? actionMap.FindAction("ToggleInventory") : null;

        for (int i = 0; i < hotbarActions.Length; i++)
        {
            hotbarActions[i] = actionMap != null ? actionMap.FindAction($"Hotbar{i + 1}") : null;
        }
    }

    private void EnableActions()
    {
        if (toggleInventoryAction != null)
        {
            toggleInventoryAction.performed += OnToggleInventoryPerformed;
            toggleInventoryAction.Enable();
        }

        foreach (InputAction action in hotbarActions)
        {
            if (action == null)
            {
                continue;
            }

            action.performed += OnHotbarActionPerformed;
            action.Enable();
        }
    }

    private void DisableActions()
    {
        if (toggleInventoryAction != null)
        {
            toggleInventoryAction.performed -= OnToggleInventoryPerformed;
            toggleInventoryAction.Disable();
        }

        foreach (InputAction action in hotbarActions)
        {
            if (action == null)
            {
                continue;
            }

            action.performed -= OnHotbarActionPerformed;
            action.Disable();
        }
    }

    private void OnToggleInventoryPerformed(InputAction.CallbackContext context)
    {
        if (inventoryView == null)
        {
            return;
        }

        inventoryView.SetVisible(!inventoryView.IsVisible);
    }

    private void OnHotbarActionPerformed(InputAction.CallbackContext context)
    {
        int index = System.Array.IndexOf(hotbarActions, context.action);

        if (index >= 0)
        {
            inventoryView?.SelectHotbarSlot(index);
        }
    }
}
