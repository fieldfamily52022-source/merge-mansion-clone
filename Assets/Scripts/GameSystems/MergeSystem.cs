using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Manages merge mechanics for the game board (5x6 grid)
/// Detects 3-way merges and executes merge logic
/// </summary>
public class MergeSystem : MonoBehaviour
{
    [System.Serializable]
    public class CellData
    {
        public int x;
        public int y;
        public int itemId;
        public int level;
    }

    [System.Serializable]
    public class MergeResult
    {
        public bool successful;
        public CellData resultItem;
        public List<(int, int)> mergedCells;
        public int coinsAwarded;
    }

    private const int BOARD_WIDTH = 5;
    private const int BOARD_HEIGHT = 6;
    private CellData[,] board = new CellData[BOARD_WIDTH, BOARD_HEIGHT];
    private List<MergeResult> mergeHistory = new List<MergeResult>();

    public static MergeSystem Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        InitializeBoard();
    }

    private void InitializeBoard()
    {
        for (int x = 0; x < BOARD_WIDTH; x++)
        {
            for (int y = 0; y < BOARD_HEIGHT; y++)
            {
                board[x, y] = new CellData { x = x, y = y, itemId = 0, level = 0 };
            }
        }
        Debug.Log($"✓ Game board initialized ({BOARD_WIDTH}x{BOARD_HEIGHT})");
    }

    /// <summary>
    /// Attempt to merge three items into one higher-level item
    /// Returns null if merge is not possible
    /// </summary>
    public MergeResult TryMerge(List<(int x, int y)> selectedCells)
    {
        MergeResult result = new MergeResult
        {
            successful = false,
            mergedCells = new List<(int, int)>()
        };

        // Validate input
        if (selectedCells == null || selectedCells.Count != 3)
        {
            Debug.LogWarning($"Invalid merge selection: expected 3 items, got {selectedCells?.Count ?? 0}");
            return result;
        }

        // Validate all cells are within bounds
        if (!selectedCells.All(cell => IsValidCell(cell.x, cell.y)))
        {
            Debug.LogWarning("One or more selected cells are out of bounds");
            return result;
        }

        // Get items from selected cells
        var items = selectedCells.Select(cell => board[cell.x, cell.y]).ToList();

        // Validate all selected cells have items
        if (items.Any(item => item.itemId == 0))
        {
            Debug.LogWarning("Cannot merge: one or more selected cells are empty");
            return result;
        }

        // Validate all items are the same type and level
        int itemType = items[0].itemId;
        int itemLevel = items[0].level;

        if (!items.All(item => item.itemId == itemType && item.level == itemLevel))
        {
            Debug.LogWarning("Cannot merge: selected items must be identical type and level");
            return result;
        }

        // Perform merge: 3 items → 1 item at next level
        result = ExecuteMerge(selectedCells, itemType, itemLevel);

        if (result.successful)
        {
            mergeHistory.Add(result);
            Debug.Log($"✓ Merge successful: {result.mergedCells.Count} items merged, {result.coinsAwarded} coins awarded");
        }

        return result;
    }

    private MergeResult ExecuteMerge(List<(int x, int y)> mergedCells, int itemType, int itemLevel)
    {
        MergeResult result = new MergeResult
        {
            mergedCells = mergedCells.Select(c => (c.x, c.y)).ToList(),
            coinsAwarded = CalculateMergeReward(itemType, itemLevel),
            successful = false
        };

        try
        {
            // Clear first two cells
            board[mergedCells[0].x, mergedCells[0].y] = new CellData
            {
                x = mergedCells[0].x,
                y = mergedCells[0].y,
                itemId = 0,
                level = 0
            };

            board[mergedCells[1].x, mergedCells[1].y] = new CellData
            {
                x = mergedCells[1].x,
                y = mergedCells[1].y,
                itemId = 0,
                level = 0
            };

            // Create merged item in third cell (one level higher)
            int nextLevel = itemLevel + 1;
            var resultItem = new CellData
            {
                x = mergedCells[2].x,
                y = mergedCells[2].y,
                itemId = itemType,
                level = nextLevel
            };

            board[mergedCells[2].x, mergedCells[2].y] = resultItem;
            result.resultItem = resultItem;
            result.successful = true;

            return result;
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error executing merge: {ex.Message}");
            return result;
        }
    }

    private int CalculateMergeReward(int itemType, int itemLevel)
    {
        // Exponential reward: base 10 * 2^(level)
        return 10 * (int)Mathf.Pow(2, itemLevel);
    }

    /// <summary>
    /// Place an item on the board
    /// </summary>
    public bool PlaceItem(int x, int y, int itemId, int level = 1)
    {
        if (!IsValidCell(x, y))
        {
            Debug.LogWarning($"Invalid cell position: ({x}, {y})");
            return false;
        }

        if (board[x, y].itemId != 0)
        {
            Debug.LogWarning($"Cell ({x}, {y}) is already occupied");
            return false;
        }

        board[x, y] = new CellData { x = x, y = y, itemId = itemId, level = level };
        return true;
    }

    /// <summary>
    /// Get item at board position
    /// </summary>
    public CellData GetCell(int x, int y)
    {
        return IsValidCell(x, y) ? board[x, y] : null;
    }

    /// <summary>
    /// Get all items on the board
    /// </summary>
    public List<CellData> GetAllItems()
    {
        var items = new List<CellData>();
        for (int x = 0; x < BOARD_WIDTH; x++)
        {
            for (int y = 0; y < BOARD_HEIGHT; y++)
            {
                if (board[x, y].itemId != 0)
                    items.Add(board[x, y]);
            }
        }
        return items;
    }

    /// <summary>
    /// Check if a cell position is valid
    /// </summary>
    private bool IsValidCell(int x, int y)
    {
        return x >= 0 && x < BOARD_WIDTH && y >= 0 && y < BOARD_HEIGHT;
    }

    /// <summary>
    /// Check if merge is possible for selected cells
    /// </summary>
    public bool CanMerge(List<(int x, int y)> selectedCells)
    {
        if (selectedCells == null || selectedCells.Count != 3)
            return false;

        if (!selectedCells.All(cell => IsValidCell(cell.x, cell.y)))
            return false;

        var items = selectedCells.Select(cell => board[cell.x, cell.y]).ToList();

        if (items.Any(item => item.itemId == 0))
            return false;

        int itemType = items[0].itemId;
        int itemLevel = items[0].level;

        return items.All(item => item.itemId == itemType && item.level == itemLevel);
    }

    /// <summary>
    /// Get merge history
    /// </summary>
    public List<MergeResult> GetMergeHistory() => new List<MergeResult>(mergeHistory);

    /// <summary>
    /// Clear board
    /// </summary>
    public void ClearBoard()
    {
        for (int x = 0; x < BOARD_WIDTH; x++)
        {
            for (int y = 0; y < BOARD_HEIGHT; y++)
            {
                board[x, y] = new CellData { x = x, y = y, itemId = 0, level = 0 };
            }
        }
        mergeHistory.Clear();
    }

    public int GetBoardWidth() => BOARD_WIDTH;
    public int GetBoardHeight() => BOARD_HEIGHT;
}
