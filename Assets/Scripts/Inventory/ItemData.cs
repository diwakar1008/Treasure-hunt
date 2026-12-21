using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "TreasureHunt/Items/Item Data", order = 0)]
public class ItemData : ScriptableObject
{
    public string itemName = "New Item";
    [TextArea] public string description;
    public Sprite icon;
    public int maxStackSize = 1;
}
