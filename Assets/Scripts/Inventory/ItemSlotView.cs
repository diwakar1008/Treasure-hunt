using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlotView : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text itemCountText;
    [SerializeField] private Image selectionImage;

    private void Awake()
    {
        SetSelected(false);
    }

    public void SetItem(InventoryItem item)
    {
        bool hasItem = item != null && !item.IsEmpty;
        bool hasIcon = hasItem && item.itemData.icon != null;

        if (iconImage != null)
        {
            iconImage.sprite = hasIcon ? item.itemData.icon : null;
            iconImage.color = hasIcon ? Color.white : new Color(1f, 1f, 1f, 0f);
        }

        if (itemNameText != null)
        {
            itemNameText.text = hasItem ? item.itemData.itemName : string.Empty;
        }

        if (itemCountText != null)
        {
            itemCountText.text = hasItem && item.quantity > 1 ? item.quantity.ToString() : string.Empty;
        }
    }

    public void SetSelected(bool selected)
    {
        if (selectionImage != null)
        {
            selectionImage.gameObject.SetActive(selected);
        }
    }
}
