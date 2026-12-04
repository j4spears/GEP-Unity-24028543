using UnityEngine;

[System.Serializable]
public class ItemShapeGrid : Grid<bool?>, ISerializationCallbackReceiver
{
    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private bool[] cellValues;
    [SerializeField] private bool[] cellHasValue;

    public ItemShapeGrid() : base(3, 3){}

    public ItemShapeGrid(int width, int height) : base(width, height){}

    public void OnBeforeSerialize()
    {
        width = Width;
        height = Height;

        cellValues = new bool[width * height];
        cellHasValue = new bool[width * height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int index = y * width + x;

                cellHasValue[index] = this[x, y].HasValue;
                cellValues[index] = this[x, y] ?? false;
            }
        }
    }

    public void OnAfterDeserialize()
    {
        Initialize(width, height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int index = y * width + x;

                this[x, y] = cellHasValue[index] ? cellValues[index] : null;
            }
        }
    }
}