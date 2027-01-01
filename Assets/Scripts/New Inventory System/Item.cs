using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    public GameObject equipPrefab;
    public GameObject dropPrefab;
    public GameObject inventoryPrefab;

    public int width = 1;
    public int height = 1;
    public PlacedItem.Dir defaultDir = PlacedItem.Dir.right;

    public List<Vector2Int> GetOccupiedCells(Vector2Int offset, PlacedItem.Dir dir)
    {
        List<Vector2Int> occupiedCells = new List<Vector2Int>();

        switch (dir)
        {
            default:
            case PlacedItem.Dir.up:
            case PlacedItem.Dir.down:
                for (int x = 0; x < height; x++)
                {
                    for (int y = 0; y < width; y++)
                    {
                        occupiedCells.Add(new Vector2Int(x, y) + offset);
                    }
                }
                break;
            case PlacedItem.Dir.right:
            case PlacedItem.Dir.left:
                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                    {
                        occupiedCells.Add(new Vector2Int(x, y) + offset);
                    }
                }
                break;
        }

        return occupiedCells;
    }

    public Vector2Int GetDirPosOffset(PlacedItem.Dir dir)
    {
        switch (dir)
        {
            default:
            case PlacedItem.Dir.right:
                return new Vector2Int(0, 0);

            case PlacedItem.Dir.down:
                return new Vector2Int(height, 0);

            case PlacedItem.Dir.left:
                return new Vector2Int(width + 1, height);

            case PlacedItem.Dir.up:
                return new Vector2Int(0, width);
        }
    }
    public Vector2Int GetDirCellOffset(PlacedItem.Dir dir)
    {
        switch (dir)
        {
            default:
            case PlacedItem.Dir.right:
                return new Vector2Int(0, 0);

            case PlacedItem.Dir.down:
                return new Vector2Int(-height + 1, 0);

            case PlacedItem.Dir.left:
                return new Vector2Int(-width + 1, -height + 1);

            case PlacedItem.Dir.up:
                return new Vector2Int(0, -width + 1);
        }
    }
    public Vector2Int RotateCellOffset(Vector2Int offset, PlacedItem.Dir from, PlacedItem.Dir to)
    {
        int rotation = ((int)to - (int)from + 4) % 4;

        for (int i = 0; i < rotation; i++)
        {
            // Clockwise rotation.
            offset = new Vector2Int(offset.y, -offset.x);
        }

        return offset;
    }
}
