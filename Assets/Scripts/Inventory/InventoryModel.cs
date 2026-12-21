using System.Collections.Generic;
using UnityEngine;

public class InventoryModel
{
    private readonly List<InventoryItem> slots = new List<InventoryItem>();

    public int Capacity => slots.Count;

    public InventoryModel(int capacity)
    {
        capacity = Mathf.Max(0, capacity);

        for (int i = 0; i < capacity; i++)
        {
            slots.Add(new InventoryItem());
        }
    }

    public InventoryItem GetSlot(int index)
    {
        if (index < 0 || index >= slots.Count)
        {
            return null;
        }

        return slots[index];
    }

    public bool AddItem(ItemData itemData, int quantity = 1)
    {
        if (itemData == null || quantity <= 0)
        {
            return false;
        }

        int remaining = quantity;
        int maxStackSize = Mathf.Max(1, itemData.maxStackSize);

        if (maxStackSize > 1)
        {
            foreach (InventoryItem slot in slots)
            {
                if (remaining <= 0)
                {
                    break;
                }

                if (slot.itemData == itemData && slot.quantity < maxStackSize)
                {
                    int amountToAdd = Mathf.Min(maxStackSize - slot.quantity, remaining);
                    slot.quantity += amountToAdd;
                    remaining -= amountToAdd;
                }
            }
        }

        for (int i = 0; i < slots.Count && remaining > 0; i++)
        {
            InventoryItem slot = slots[i];

            if (slot.IsEmpty)
            {
                int amountToAdd = Mathf.Min(maxStackSize, remaining);
                slot.itemData = itemData;
                slot.quantity = amountToAdd;
                remaining -= amountToAdd;
            }
        }

        return remaining == 0;
    }

    public bool RemoveItemAt(int index, int quantity = 1)
    {
        InventoryItem slot = GetSlot(index);

        if (slot == null || slot.IsEmpty || slot.quantity < quantity)
        {
            return false;
        }

        slot.quantity -= quantity;

        if (slot.quantity <= 0)
        {
            slot.Clear();
        }

        return true;
    }
}
