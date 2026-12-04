using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Inventory/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;

    public GameObject prefab;

    public Sprite itemSprite;

    public ItemShapeGrid grid = new ItemShapeGrid()
    {
        { true, false, false },
        { false, null, null },
        { false, null, null }
    };

    public int maxStackSize;

}
