using UnityEngine;

public class InventoryItem
{
    private ItemData itemData;

    private int currentStackSize = 1;
    private int gridAnchorX;
    private int gridAnchorY;
    private int rotation = 0;

    public void SetAnchor(int x, int y)
    {
        gridAnchorX = x;
        gridAnchorY = y;
    }

    public Vector2Int GetAnchor()
    {
        return new Vector2Int(gridAnchorX, gridAnchorY);
    }
    public void SetItemData(ItemData data)
    {
        itemData = data;
    }

    public ItemData GetItemData()
    {
        return itemData;
    }

    public int GetCurrentStackSize()
    {
        return currentStackSize;
    }

    public void IncrementStackSize()
    {
        currentStackSize++;
    }

    public void DecrementStackSize()
    {
        currentStackSize--;
    }

    public void ResetStackSize()
    {
        currentStackSize = 1;
    }

    public void SetRotation(int newRotation)
    {
        rotation = ((newRotation % 4) + 4) % 4;
    }

    public int GetRotation()
    {
        return rotation;
    }
}
