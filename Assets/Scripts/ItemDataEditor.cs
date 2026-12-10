
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ItemData))]
public class ItemDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        ItemData itemData = (ItemData)target;

        // Draw the normal ItemData fields, excluding the grid
        DrawPropertiesExcluding(serializedObject, "grid");

        EditorGUILayout.Space(15);
        EditorGUILayout.LabelField("Item Shape", EditorStyles.boldLabel);

        ItemShapeGrid grid = itemData.grid;

        if (grid == null)
        {
            grid = new ItemShapeGrid(3, 3);
            itemData.grid = grid;
        }

        // Width and height fields
        int newWidth = EditorGUILayout.IntField("Width", grid.Width);
        int newHeight = EditorGUILayout.IntField("Height", grid.Height);
        newWidth = Mathf.Max(1, newWidth);
        newHeight = Mathf.Max(1, newHeight);

        // Resize grid if dimensions change
        if (newWidth != grid.Width || newHeight != grid.Height)
        {
            ItemShapeGrid newGrid = new ItemShapeGrid(newWidth, newHeight);

            for (int y = 0; y < Mathf.Min(grid.Height, newHeight); y++)
            {
                for (int x = 0; x < Mathf.Min(grid.Width, newWidth); x++)
                {
                    newGrid[x, y] = grid[x, y];
                }
            }

            itemData.grid = newGrid;
            grid = newGrid;
        }

        // Draw the grid
        for (int y = 0; y < grid.Height; y++)
        {
            EditorGUILayout.BeginHorizontal();

            for (int x = 0; x < grid.Width; x++)
            {
                bool? cell = grid[x, y];

                // Choose colour based on cell's value
                if (cell == true)
                {
                    GUI.backgroundColor = Color.green;
                }
                else if (cell == false)
                {
                    GUI.backgroundColor = Color.white;
                }
                else
                {
                    GUI.backgroundColor = Color.gray;
                }

                if (GUILayout.Button("", GUILayout.Width(40), GUILayout.Height(40)))
                {
                    // Cycle through true, false and null
                    if (cell == true)
                    {
                        grid[x, y] = false;
                    }
                    else if (cell == false)
                    {
                        grid[x, y] = null;
                    }
                    else
                    {
                        grid[x, y] = true;
                    }
                }
            }

            EditorGUILayout.EndHorizontal();
        }

        GUI.backgroundColor = Color.white;

        serializedObject.ApplyModifiedProperties();

        // Tell Unity that the asset has changed
        if (GUI.changed)
        {
            EditorUtility.SetDirty(itemData);
        }
    }
}
