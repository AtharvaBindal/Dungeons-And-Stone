using UnityEngine;
using System.Collections.Generic;

public class GridInventory : MonoBehaviour
{
    [Header("Grid Size")]
    [Tooltip("Dynamically generated based on Character Class.")]
    public int columns;
    public int rows;

    // 2D representation of slots (false = empty, true = filled)
    private bool[,] gridSlots;

    [Header("Stored Items")]
    public List<ItemData> storedItems = new List<ItemData>();
    
    private PlayerStats playerStats;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    /// <summary>
    /// Called by the system after PlayerStats is initialized 
    /// so the Grid knows how big the Class's inventory is.
    /// </summary>
    public void InitializeGrid()
    {
        if (playerStats != null && playerStats.CurrentClass != null)
        {
            columns = playerStats.CurrentClass.baseGridWidth;
            rows = playerStats.CurrentClass.baseGridHeight;
        }
        else
        {
            // Fallback
            columns = 5;
            rows = 5;
        }

        gridSlots = new bool[columns, rows];
        Debug.Log($"GridInventory Initialized: {columns}x{rows} slots available.");
    }

    /// <summary>
    /// Attempts to find a space for an item in the Tetris grid.
    /// Scans top-left to bottom-right.
    /// </summary>
    public bool TryAddItem(ItemData item)
    {
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                if (CanFitAt(x, y, item.gridWidth, item.gridHeight))
                {
                    PlaceItemAt(x, y, item.gridWidth, item.gridHeight);
                    storedItems.Add(item);
                    
                    if (playerStats != null)
                    {
                        playerStats.AddCarryWeight(item.weight);
                    }

                    Debug.Log($"Inventory: Successfully stored {item.itemName} at [{x},{y}]");
                    return true;
                }
            }
        }

        Debug.LogError($"Inventory Full! No {item.gridWidth}x{item.gridHeight} space found for {item.itemName}.");
        return false;
    }

    private bool CanFitAt(int startX, int startY, int itemWidth, int itemHeight)
    {
        // Out of bounds check
        if (startX + itemWidth > columns || startY + itemHeight > rows)
            return false;

        // Overlap check
        for (int y = startY; y < startY + itemHeight; y++)
        {
            for (int x = startX; x < startX + itemWidth; x++)
            {
                if (gridSlots[x, y] == true) 
                    return false; // Slot is already taken
            }
        }

        return true;
    }

    private void PlaceItemAt(int startX, int startY, int itemWidth, int itemHeight)
    {
        for (int y = startY; y < startY + itemHeight; y++)
        {
            for (int x = startX; x < startX + itemWidth; x++)
            {
                gridSlots[x, y] = true;
            }
        }
    }
}
