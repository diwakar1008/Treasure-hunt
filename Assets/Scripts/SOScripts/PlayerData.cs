using System.Collections.Generic;
using UnityEngine;
using TMPro;

[CreateAssetMenu(fileName = "PlayerData", menuName = "TreasureHunt/PlayerData", order = 0)]
public class PlayerData : ScriptableObject
{
    public string playerName;

    [Header("Inventory")]
    public int inventoryCapacity = 20;
    public int hotbarSize = 5;
    public List<InventoryItem> startingItems = new List<InventoryItem>();
}
