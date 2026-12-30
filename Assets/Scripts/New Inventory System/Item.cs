using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    public static Dir GetNextDir(Dir dir)
    {
        switch (dir)
        {
            default: 
            case Dir.up: return Dir.right;
            case Dir.right: return Dir.down;
            case Dir.down: return Dir.left;
            case Dir.left: return Dir.up;
        }
    }

    public enum Dir
    {
        right,
        down,
        left,
        up
    }

    public GameObject equipPrefab;
    public GameObject dropPrefab;
    public GameObject inventoryPrefab;

    public int width = 1;
    public int height = 1;

    public List<Vector2Int> GetOccupiedCells(Vector2Int offset)
    {
        List<Vector2Int> occupiedCells = new List<Vector2Int>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                occupiedCells.Add(new Vector2Int(x, y) + offset);
            }
        }

        return occupiedCells;
    }
}
