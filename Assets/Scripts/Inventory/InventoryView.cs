using System.Collections.Generic;
using UnityEngine;

public class InventoryView : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform inventoryContainer;
    [SerializeField] private Transform hotbarContainer;
    [SerializeField] private GameObject slotPrefab;

    private readonly List<ItemSlotView> inventorySlots = new List<ItemSlotView>();
    private readonly List<ItemSlotView> hotbarSlots = new List<ItemSlotView>();

    private InventoryModel model;
    private int selectedHotbarIndex;

    public int SelectedHotbarIndex => selectedHotbarIndex;
    public bool IsVisible => panel != null && panel.activeSelf;

    public void Initialize(InventoryModel inventoryModel, int inventoryCapacity, int hotbarCapacity)
    {
        model = inventoryModel;
        selectedHotbarIndex = 0;

        ClearChildren(inventoryContainer);
        ClearChildren(hotbarContainer);
        inventorySlots.Clear();
        hotbarSlots.Clear();

        for (int i = 0; i < inventoryCapacity; i++)
        {
            ItemSlotView inventorySlot = CreateSlot(inventoryContainer);

            if (inventorySlot != null)
            {
                inventorySlots.Add(inventorySlot);
            }
        }

        int hotbarSlotCount = Mathf.Min(hotbarCapacity, inventoryCapacity);

        for (int i = 0; i < hotbarSlotCount; i++)
        {
            ItemSlotView hotbarSlot = CreateSlot(hotbarContainer);

            if (hotbarSlot != null)
            {
                hotbarSlots.Add(hotbarSlot);
            }
        }

        SetVisible(false);
        Refresh();
    }

    public void SetVisible(bool visible)
    {
        if (panel != null)
        {
            panel.SetActive(visible);
        }

        if (visible)
        {
            Refresh();
        }
    }

    public void SelectHotbarSlot(int index)
    {
        if (index < 0 || index >= hotbarSlots.Count)
        {
            return;
        }

        selectedHotbarIndex = index;

        for (int i = 0; i < hotbarSlots.Count; i++)
        {
            hotbarSlots[i].SetSelected(i == selectedHotbarIndex);
        }
    }

    public void Refresh()
    {
        if (model == null)
        {
            return;
        }

        for (int i = 0; i < inventorySlots.Count; i++)
        {
            inventorySlots[i].SetItem(model.GetSlot(i));
            inventorySlots[i].SetSelected(false);
        }

        for (int i = 0; i < hotbarSlots.Count; i++)
        {
            hotbarSlots[i].SetItem(model.GetSlot(i));
        }

        SelectHotbarSlot(selectedHotbarIndex);
    }

    private ItemSlotView CreateSlot(Transform parent)
    {
        if (slotPrefab == null || parent == null)
        {
            return null;
        }

        GameObject slotObject = Instantiate(slotPrefab, parent);
        slotObject.name = $"{parent.name}_Slot_{parent.childCount - 1}";
        return slotObject.GetComponent<ItemSlotView>();
    }

    private static void ClearChildren(Transform parent)
    {
        if (parent == null)
        {
            return;
        }

        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Destroy(parent.GetChild(i).gameObject);
        }
    }
}
