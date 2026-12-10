using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;

public class InventoryView : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private CanvasGridCell canvasGridCellPrefab;
    [SerializeField] private InventoryItemImage inventoryItemImagePrefab;
    [SerializeField] private GameManager gameManager;

    private Grid<CanvasGridCell> gridCells;
    private Grid<CanvasGridCell> chestGridCells;

    private Vector2Int selectedCell = new Vector2Int(0, 0);
   
    public InventoryItem grabbedItem;
    private InventoryItemImage grabbedItemImage;
    private List<InventoryItemImage> itemImages = new List<InventoryItemImage>();

    private GameObject inventoryGrid;
    private GameObject chestGrid;
    private GameObject itemLayer;
    private GridLayoutGroup gridLayoutGroup;
    private GridLayoutGroup chestGridLayoutGroup;

    private bool isChestOpen = false; 

    private void Awake()
    {
        inventoryGrid = transform.Find("InventoryGrid").gameObject;
        chestGrid = transform.Find("ChestGrid").gameObject;
        itemLayer = transform.Find("ItemLayer").gameObject;
        gridLayoutGroup = inventoryGrid.GetComponent<GridLayoutGroup>();
        chestGridLayoutGroup = chestGrid.GetComponent<GridLayoutGroup>();
        
        //Create gridCells
        int width = inventory.inventoryGrid.Width;
        int height = inventory.inventoryGrid.Height;

        gridCells = new Grid<CanvasGridCell>(width, height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                CanvasGridCell cell = Instantiate(canvasGridCellPrefab, inventoryGrid.transform);

                gridCells[x, y] = cell;
                RectTransform rectTransform = cell.GetComponent<RectTransform>();
                rectTransform.pivot = new Vector2(0, 1);
            }
        }

        
        SetSelectedCell();
    }

    private void OnEnable()
    {
        SetOccupiedCells();
        SetHighlightedCells();
        AddNewItemImages();

        print(isChestOpen);
    }

    private void OnDisable()
    {
        if (grabbedItem != null)
        {
            DropItem();
        }

        if (isChestOpen)
        {
            foreach (CanvasGridCell cell in chestGridCells)
            {
                Destroy(cell.gameObject);
            }
            
            isChestOpen = false;
        }
    }

    void Start()
    {
        StartCoroutine(CloseInventoryOnStart());
    }
    IEnumerator CloseInventoryOnStart()
    {
        yield return 0;
        gameManager.ChangeState(gameManager.GameplayState);
    }
   
    private void Update()
    {
        //Grabbing and Placing item
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if(grabbedItem != null && IsPlacementAvailable())
            {
                EmplaceItem();
            }
            else if (gridCells[selectedCell.x, selectedCell.y].IsOccupied() && grabbedItem == null)
            {
                GrabItem();
            }
        }

        if (grabbedItem != null) //moving and rotating grabbed item 
        {
            DragItem();

            if (Input.GetKeyDown(KeyCode.Q))
            {
                RotateGrabbedItem(1);
            }
            else if (Input.GetKeyDown(KeyCode.E))
            {
                RotateGrabbedItem(-1);
            }
            else if (Input.GetKeyDown(KeyCode.X))
            {
                DropItem();
            }
        }
        else //moving cell selection
        {
            if (Input.GetKeyDown(KeyCode.W))
            {
                selectedCell.y = Mathf.Max(0, selectedCell.y - 1);
                SetSelectedCell();
            }
            else if (Input.GetKeyDown(KeyCode.S))
            {
                selectedCell.y = Mathf.Min(inventory.inventoryGrid.Height - 1, selectedCell.y + 1);
                SetSelectedCell();
            }
            else if (Input.GetKeyDown(KeyCode.A))
            {
                selectedCell.x = Mathf.Max(0, selectedCell.x - 1);
                SetSelectedCell();
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                selectedCell.x = Mathf.Min(inventory.inventoryGrid.Width - 1, selectedCell.x + 1);
                SetSelectedCell();
            }
        }

        if(isChestOpen && Input.GetKeyDown(KeyCode.F))
        {
            gameManager.ChangeState(gameManager.GameplayState);
        }
    }

#region Moving Item
    private void GrabItem()
    {
        grabbedItem = inventory.inventoryGrid[selectedCell.x, selectedCell.y]; 
        
        if (grabbedItem != null)
        {
            inventory.RemoveFromInventoryGrid(grabbedItem);
            SetOccupiedCells();
        }
       
        //find the corresponding InventoryItemImage 
        grabbedItemImage = itemImages.Find(image => image.GetItem() == grabbedItem); 

        for (int x = 0; x < inventory.inventoryGrid.Width; x++) //deselect and unhighlight all cells, set cells to available
        {
            for (int y = 0; y < inventory.inventoryGrid.Height; y++)
            {
                if (gridCells[x,y].IsHighlighted())
                {
                    gridCells[x,y].SetAvailable(true);
                }
                
                gridCells[x, y].SetSelected(false);
                gridCells[x, y].SetHighlighted(false);
            }
        }
    }

    private void DragItem()
    {
        float image_move_x = 0;
        float image_move_y = 0;

        int cell_move_x = 0;
        int cell_move_y = 0;

        if (Input.GetKeyDown(KeyCode.W))
        {
            image_move_y = gridLayoutGroup.cellSize.y;
            cell_move_y = -1;
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            image_move_y  = -gridLayoutGroup.cellSize.y;
            cell_move_y = 1;
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            image_move_x  = -gridLayoutGroup.cellSize.x;
            cell_move_x = -1;
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            image_move_x = gridLayoutGroup.cellSize.x;
            cell_move_x = 1;
        }

        if (MovementIsOutsideGrid(cell_move_x, cell_move_y)){return;}

        grabbedItemImage.transform.position += new Vector3(image_move_x , image_move_y);

        selectedCell += new Vector2Int(cell_move_x, cell_move_y);
        grabbedItem.SetAnchor(grabbedItem.GetAnchor().x + cell_move_x , grabbedItem.GetAnchor().y + cell_move_y );

        MoveAvailabilityHighlighting(cell_move_x, cell_move_y);
    }

    private bool MovementIsOutsideGrid(int move_x, int move_y)
    {
        Vector2Int topLeft = GetTopLeft(grabbedItem);

        int width = grabbedItem.GetItemData().grid.Width;
        int height = grabbedItem.GetItemData().grid.Height;

        if (topLeft.x + move_x < 0 || topLeft.x + width - 1 + move_x >= inventory.inventoryGrid.Width)
        {
            return true;
        }

        if (topLeft.y + move_y < 0 || topLeft.y + height - 1 + move_y >= inventory.inventoryGrid.Height)
        {
            return true;
        }

        return false;
    }

#endregion

#region Rotating Item

    private void RotateGrabbedItem(int direction)
    {
        int newRotation = (((grabbedItem.GetRotation() + direction) % 4) + 4) % 4;

        if (!RotateAvailabilityHighlighting(newRotation)){return;}

        grabbedItemImage.GetComponent<RectTransform>().Rotate(0, 0, 90 * direction);

        UpdateAnchorBeforeRotation(direction);
        grabbedItem.SetRotation(newRotation);
        MoveImageAfterRotation(newRotation, direction);
    }

    private void UpdateAnchorBeforeRotation(int rotationDirection) 
    {
        Vector2Int topLeft = GetTopLeft(grabbedItem);

        Vector2Int anchorOffset = grabbedItem.GetAnchor() - topLeft;

        int width = grabbedItem.GetItemData().grid.GetGridRotated(grabbedItem.GetRotation()).Width;
        int height = grabbedItem.GetItemData().grid.GetGridRotated(grabbedItem.GetRotation() ).Height;

        if (rotationDirection == 1)
        {
            anchorOffset = new Vector2Int(height - 1 - anchorOffset.y, anchorOffset.x);
        }
        else 
        {
            anchorOffset = new Vector2Int(anchorOffset.y,width - 1 - anchorOffset.x);
        }

        grabbedItem.SetAnchor(topLeft.x + anchorOffset.x, topLeft.y + anchorOffset.y);
    }

    private Vector2Int GetTopLeft(InventoryItem item)
    {
        Vector2Int topLeft = item.GetAnchor();

        int width = item.GetItemData().grid.Width;
        int height = item.GetItemData().grid.Height;

        switch (item.GetRotation())
        {
            case 1:
                topLeft.x -= height - 1;
                break;

            case 2:
                topLeft.x -= width - 1;
                topLeft.y -= height - 1;
                break;

            case 3:
                topLeft.y -= width - 1;
                break;
        }

        return topLeft;
    }

    private void MoveImageAfterRotation(int rotation, int direction)
    {
        float width = grabbedItem.GetItemData().grid.Width * gridLayoutGroup.cellSize.x;
        float height = grabbedItem.GetItemData().grid.Height * gridLayoutGroup.cellSize.x;

        if(direction == -1)
        {
            switch(rotation)
            {
                case 0: grabbedItemImage.transform.position += new Vector3(0, width, 0);
                break;
                case 1: grabbedItemImage.transform.position += new Vector3(-width, height - width, 0);
                break;
                case 2: grabbedItemImage.transform.position += new Vector3(width - height, -height, 0);
                break;
                case 3: grabbedItemImage.transform.position += new Vector3(height, 0, 0);
                break;
            }
        }
        else
        {
            switch(rotation)
            {
                case 0: grabbedItemImage.transform.position += new Vector3(-height, 0, 0);
                break;
                case 1: grabbedItemImage.transform.position += new Vector3(0, -width, 0);
                break;
                case 2: grabbedItemImage.transform.position += new Vector3(width, width - height, 0);
                break;
                case 3: grabbedItemImage.transform.position += new Vector3(height - width, height, 0);
                break;
            }
        }
    }

#endregion

#region Placing Item
    private bool IsPlacementAvailable()
    {
        for (int x = 0 ; x < inventory.inventoryGrid.Width; x++)
        {
            for (int y = 0 ; y < inventory.inventoryGrid.Height; y++)
            {
                if (gridCells[x,y].IsUnavailable())
                {
                    return false;
                }
            }
        }

        return true;
    }

    private void EmplaceItem()
    {
        for (int x = 0 ; x < inventory.inventoryGrid.Width; x++)
        {
            for (int y = 0 ; y < inventory.inventoryGrid.Height; y++)
            {
                if (gridCells[x,y].IsAvailable())
                {
                    inventory.PlaceItemInCell(grabbedItem, x, y);
                }

                gridCells[x,y].SetOccupied(true);
                gridCells[x,y].SetAvailable(false);
            }
        }

        grabbedItem = null;
        SetOccupiedCells();
        SetSelectedCell();
    }

    private void DropItem()
    {
        //spawn new world item
        GameObject itemPrefab = grabbedItem.GetItemData().prefab;
        Instantiate(itemPrefab, new Vector3(0,0,0), Quaternion.identity);
        
        //remove inventory item from list and destroy it
        inventory.RemoveFromInventoryList(grabbedItem);
        inventory.RemoveFromInventoryGrid(grabbedItem);
        grabbedItem = null;
        Destroy(grabbedItemImage.gameObject);

        //remove availability highlighting (player is no longer attempting to place item in grid)
        for (int x = 0; x < inventory.inventoryGrid.Width; x++)
        {
            for (int y = 0; y < inventory.inventoryGrid.Height; y++)
            {
                gridCells[x, y].SetAvailable(false);
                gridCells[x, y].SetUnavailable(false);
            }
        }
    }

#endregion

#region Updating Cell States

    private void SetOccupiedCells() //set whether each cell is occupied
    {
        for (int y = 0; y < inventory.inventoryGrid.Height; y++)
        {
            for (int x = 0; x < inventory.inventoryGrid.Width; x++)
            {
                gridCells[x, y].SetOccupied(inventory.inventoryGrid[x, y] != null);
            }
        }
    }

    private void SetSelectedCell() //set whether each cell displays as selected
    {
        for (int x = 0; x < inventory.inventoryGrid.Width; x++)
        {
            for (int y = 0; y < inventory.inventoryGrid.Height; y++)
            {
                gridCells[x, y].SetSelected(x == selectedCell.x && y == selectedCell.y);
            }
        }

        SetHighlightedCells();
    }

    private void SetHighlightedCells() //highlighting all other cells that selectedItem occupies
    {
        InventoryItem selectedItem = inventory.inventoryGrid[selectedCell.x, selectedCell.y];

        for (int x = 0; x < inventory.inventoryGrid.Width; x++)
        {
            for (int y = 0; y < inventory.inventoryGrid.Height; y++)
            {
                if(selectedItem == null)
                {
                    gridCells[x, y].SetHighlighted(false);
                    continue;
                }

                gridCells[x, y].SetHighlighted(inventory.inventoryGrid[x, y] == selectedItem);
            }
        }
    }

    private void MoveAvailabilityHighlighting(int move_x, int move_y) 
    {
        // if input is left or up
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.A))
        {
            //loop through grid
            for (int x = 0 ; x < inventory.inventoryGrid.Width; x++)
            {
                for (int y = 0 ; y < inventory.inventoryGrid.Height; y++)
                {
                    if (!gridCells[x,y].IsAvailable() && !gridCells[x,y].IsUnavailable()){continue;} 

                    SetDestinationCellAvailability(x, y, move_x, move_y);
                }
            }
        }
        // if input is right or down
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.D))
        {
            //loop through the grid backwards
            for (int x = inventory.inventoryGrid.Width - 1 ; x > -1; x--)
            {
                for (int y = inventory.inventoryGrid.Height - 1; y > -1; y--)
                {
                    if (!gridCells[x,y].IsAvailable() && !gridCells[x,y].IsUnavailable()){continue;} 

                    SetDestinationCellAvailability(x, y, move_x, move_y);
                }
            }
        }
    }

    private void SetDestinationCellAvailability(int grid_x, int grid_y, int move_x, int move_y)
    {
        int x = grid_x;
        int y = grid_y;

        gridCells[x, y].SetAvailable(false);
        gridCells[x, y].SetUnavailable(false);
      
        if(gridCells[x + move_x, y + move_y].IsOccupied())
        {
            gridCells[x + move_x, y + move_y].SetUnavailable(true);
        }
        else
        {
            gridCells[x + move_x, y + move_y].SetAvailable(true);
        }
    }

    private bool RotateAvailabilityHighlighting(int rotation) 
    {
        //get item grid rotated to desired rotation
        Grid<bool?> rotated_availability_grid = grabbedItem.GetItemData().grid.GetGridRotated(rotation); 

        //check if the rotated item fits within the inventory grid
        for (int x = 0; x < rotated_availability_grid.Width; x++)  
        {
            for (int y = 0; y < rotated_availability_grid.Height; y++)
            {
                if (rotated_availability_grid[x, y] == null){continue;}

                int grid_x = GetTopLeft(grabbedItem).x + x;
                int grid_y = GetTopLeft(grabbedItem).y + y;

                if (grid_x < 0 || grid_x >= inventory.inventoryGrid.Width || grid_y < 0 || grid_y >= inventory.inventoryGrid.Height)
                {
                    return false;
                }
            }
        }

        //clear all availability highlighting
        for (int x = 0; x < inventory.inventoryGrid.Width; x++) 
        {
            for (int y = 0; y < inventory.inventoryGrid.Height; y++)
            {
                gridCells[x, y].SetAvailable(false);
                gridCells[x, y].SetUnavailable(false);
            }
        }

        //set new availability highlighting
        for (int x = 0; x < rotated_availability_grid.Width; x++)  
        {
            for (int y = 0; y < rotated_availability_grid.Height; y++)
            {
                if (rotated_availability_grid[x, y] == null){continue;}

                int grid_x = GetTopLeft(grabbedItem).x + x;
                int grid_y = GetTopLeft(grabbedItem).y + y;

                if (inventory.inventoryGrid[grid_x, grid_y] != null)
                {
                    gridCells[grid_x, grid_y].SetUnavailable(true);
                }
                else
                {
                    gridCells[grid_x, grid_y].SetAvailable(true);
                }
 
            }
        }

        return true;
    }

#endregion

#region Adding Item Images

    private void AddNewItemImages()
    {
        for (int y = 0; y < inventory.inventoryGrid.Height; y++)
        {
            for (int x = 0; x < inventory.inventoryGrid.Width; x++)
            {
                InventoryItem item = inventory.inventoryGrid[x, y];

                if(item != null && !ItemAlreadyHasImage(item))
                {
                    if (item.GetAnchor() == new Vector2Int(x, y))
                    {
                        CreateItemImage(item, x, y);
                    }    
                }
            }
        }
    }
    private bool ItemAlreadyHasImage(InventoryItem item)
    {
        foreach(InventoryItemImage itemImage in itemImages)
        {
            if(itemImage.GetItem() == item)
            {
                return true;
            }
        }
        return false;
    }

    private void CreateItemImage(InventoryItem item, int x, int y)
    {
        //Instantiate the item image and set its sprite
        InventoryItemImage itemImage = Instantiate(inventoryItemImagePrefab, itemLayer.transform);
        itemImage.SetItemImage(item.GetItemData().itemSprite);
        itemImage.SetItem(item);
        itemImages.Add(itemImage);

        RectTransform itemImageRectTransform = itemImage.GetComponent<RectTransform>();
        itemImageRectTransform.pivot = new Vector2(0, 1);
        Vector2 cellPosition = gridCells[x, y].GetComponent<RectTransform>().anchoredPosition;
        //Rotate the item image based on the item's rotation value
        itemImageRectTransform.rotation = Quaternion.Euler(0, 0, 90 * item.GetRotation());

        //set rect size of item imgage based on wifth and height of item grid multiplied by cell size
        itemImageRectTransform.sizeDelta = new Vector2(item.GetItemData().grid.Width * gridLayoutGroup.cellSize.x, item.GetItemData().grid.Height * gridLayoutGroup.cellSize.y);

        //Adjust the position of the item image based on its rotation
        switch (item.GetRotation())
        {
            case 1:
                cellPosition.y += 100 * item.GetItemData().grid.Height - gridLayoutGroup.cellSize.y;
                break;
            case 2:
                cellPosition.x -= 100 * item.GetItemData().grid.Width - gridLayoutGroup.cellSize.x;
                cellPosition.y += 100 * item.GetItemData().grid.Height - gridLayoutGroup.cellSize.y;
                break;
            case 3:
                cellPosition.x -= 100 * item.GetItemData().grid.Width - gridLayoutGroup.cellSize.x;
                break;
                
        }

        // Adjust the position of the item image to be centered in the cell
        cellPosition.x -= gridLayoutGroup.cellSize.x * 0.5f; 
        cellPosition.y += gridLayoutGroup.cellSize.y * 0.5f; 

        itemImageRectTransform.anchoredPosition = cellPosition;
    }

#endregion

#region Chests

    public void OpenChest(Inventory chestContents)
    {
        isChestOpen = true;

        //Create gridCells
        int width = chestContents.inventoryGrid.Width;
        int height = chestContents.inventoryGrid.Height;

        chestGridCells = new Grid<CanvasGridCell>(width, height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                CanvasGridCell cell = Instantiate(canvasGridCellPrefab, chestGrid.transform);

                chestGridCells[x, y] = cell;
                RectTransform rectTransform = cell.GetComponent<RectTransform>();
                rectTransform.pivot = new Vector2(0, 1);
            }
        }
    }



#endregion

}