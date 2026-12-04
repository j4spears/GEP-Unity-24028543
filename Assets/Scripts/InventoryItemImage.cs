using UnityEngine;
using UnityEngine.UI;

public class InventoryItemImage : MonoBehaviour
{
    private Image itemImage;

    private InventoryItem item;
    private void Awake()
    {
        itemImage = GetComponent<Image>();
    }

    public void SetItemImage(Sprite sprite)
    {
        itemImage.sprite = sprite;
    }

    public void SetItem(InventoryItem item)
    {
        this.item = item;
    }

    public InventoryItem GetItem()
    {
        return item;
    }
}
