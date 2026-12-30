using System.Collections.Generic;
using UnityEngine;

public class Grid
{
    public Transform origin;
    private int width;
    private int height;
    private float cellSize;
    private int[,] gridArray;
    private GridObject[,] gridObjectsArray;

    public Grid(Transform origin, int width, int height, float cellSize)
    {
        this.origin = origin;
        this.width = width;
        this.height = height;
        this.cellSize = cellSize;

        gridArray = new int[width, height];
        gridObjectsArray = new GridObject[width, height];

        InitializeGridObjectsArray();
        AdjustBackCollider();
    }

    private void InitializeGridObjectsArray()
    {
        for (int x = 0; x < gridArray.GetLength(0); x++)
        {
            for (int y = 0; y < gridArray.GetLength(1); y++)
            {
                gridObjectsArray[x, y] = new GridObject();

                gridObjectsArray[x, y].Initialize(this, new Vector2Int(x,y));
                
            }
        }
    }

    public void VisualizeGrid()
    {
        for (int x = 0; x < gridArray.GetLength(0); x++)
        {
            for (int y = 0; y < gridArray.GetLength(1); y++)
            {
                Debug.DrawLine(GetWorldPosFromCell(x, y), GetWorldPosFromCell(x + 1, y), Color.white, 0.1f);
                Debug.DrawLine(GetWorldPosFromCell(x, y), GetWorldPosFromCell(x, y + 1), Color.white, .1f);
            }
        }
        Debug.DrawLine(GetWorldPosFromCell(0, height), GetWorldPosFromCell(width, height), Color.white, .1f);
        Debug.DrawLine(GetWorldPosFromCell(width, 0), GetWorldPosFromCell(width, height), Color.white, 0.1f);
    }

    public void AdjustBackCollider()
    {
        BoxCollider col = origin.GetComponent<BoxCollider>();

        float padding = 0.1f;
        col.size = new Vector3(width * cellSize + padding, height * cellSize + padding, 0.01f);

        Vector3 offset = -origin.forward * 0.0f;
        col.center = GetGridCenterLocal() + offset;
    }

    public Vector3 GetGridCenterLocal()
    {
        Vector3 cornerPos = GetWorldPosFromCell(width, height);

        Vector3 gridCenter= new Vector3(
            x: (cornerPos.x + origin.position.x) / 2,
            y: (cornerPos.y + origin.position.y) / 2,
            z: (cornerPos.z + origin.position.z) / 2
        );

        return origin.InverseTransformPoint(gridCenter);
    }

    public Vector3 GetWorldPosFromCell(int x, int y)
    {
        Vector3 worldPosition = origin.TransformPoint(GetLocalPosFromCell(x, y));
        return worldPosition;
    }
    public Vector3 GetLocalPosFromCell(int x, int y)
    {
        return new Vector3(x, y) * cellSize;
    }
    public void GetLocalPos(Vector3 position, out int x, out int y)
    {
        x = Mathf.FloorToInt((position.x / cellSize) + cellSize/2);
        y = Mathf.FloorToInt((position.y / cellSize) + cellSize/2);
    }

    public void GetGridPos(Vector3 worldPos, out int x, out int y)
    {
        GetLocalPos(origin.InverseTransformPoint(worldPos), out x, out y);
    }

    public void SetValue(int x, int y, int value)
    {
        if (isValidCell(x, y))
        {
            gridArray[x, y] = value;
        }
    }
    public void SetValue(Vector3 worldPosition, int value)
    {
        GetGridPos(worldPosition, out int x, out int y);
        SetValue(x, y, value);
    }

    public int GetValue(int x, int y)
    {
        if (isValidCell(x, y))
        {
            return gridArray[x, y];
        }
        else
        {
            return 0;
        }
    }

    public int GetValue(Vector3 worldPosition)
    {
        GetGridPos(worldPosition, out int x, out int y);
        return GetValue(x, y);
    }

    public bool isValidCell(int x, int y)
    {
        return x >= 0 && y >= 0 && x < width && y < height;
    }

    public GridObject GetGridObject(int x, int y)
    {
        if (isValidCell(x, y))
        {
            return gridObjectsArray[x, y];
        }
        else
        {
            return null;
        }
    }

    public GridObject GetGridObject(Vector3 worldPosition)
    {
        GetGridPos(worldPosition, out int x, out int y);
        return GetGridObject(x, y);
    }

    public bool AreCellsEmpty(List<Vector2Int> cells)
    {
        foreach (Vector2Int cell in cells)
        {
            if (GetGridObject(cell.x, cell.y) == null || GetGridObject(cell.x, cell.y).HasPlacedItem())
            {
                return false;
            }
        }

        return true;
    }
}
