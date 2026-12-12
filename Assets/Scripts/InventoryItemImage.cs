using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryItemImage : MonoBehaviour
{
    private Image itemImage;
    private TMP_Text text;
    private InventoryItem item;
    private void Awake()
    {
        itemImage = GetComponent<Image>();
        text = transform.Find("Text (TMP)").GetComponent<TMP_Text>();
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

    public void Update() 
    {
        if(item.GetCurrentStackSize() < 2)
        {
            text.text = "";
        }
        else
        {
            text.text = item.GetCurrentStackSize().ToString();
        }
    }
}
