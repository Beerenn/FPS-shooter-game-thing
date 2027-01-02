using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    
    [Serializable]
    public class SaveObject
    {
        public PlacedItem.SaveObject[] placedItemSaveObjects;
    }

    public SaveObject Save()
    {
        List<PlacedItem.SaveObject> placedSaveList = new();

        foreach (PlacedItem placedItem in placedItems)
        {
            placedSaveList.Add(placedItem.Save());
        }

        return new()
        {
            placedItemSaveObjects = placedSaveList.ToArray(),
        };
    }

    public void Load(SaveObject saveObject)
    {
        foreach (PlacedItem.SaveObject placedItem1 in saveObject.placedItemSaveObjects.ToList())
        {
            Vector2Int offset = placedItem1.item.GetDirPosOffset(placedItem1.dir);
            Vector2Int offsetCell = placedItem1.item.GetDirCellOffset(placedItem1.dir);

            PlacedItem placedItem = PlacedItem.Create(
                grid.GetWorldPosFromCell(placedItem1.origin.x,
                placedItem1.origin.y) + 
                new Vector3(offset.x + offsetCell.x, offset.y + offsetCell.y)
                 * grid.GetCellSize(), 
                placedItem1.origin,
                placedItem1.item, 
                placedItem1.dir)
                .GetComponent<PlacedItem>();
                
            foreach (Vector2Int cell in placedItem1.item.GetOccupiedCells(new Vector2Int(placedItem.GetOrigin().x, placedItem.GetOrigin().y), placedItem.dir))
            {
                GridObject gridObject = grid.GetGridObject(cell.x, cell.y);
                gridObject.SetPlacedItem(placedItem);
            }

            AddItem(placedItem);
        
        }
    }



    Grid grid;

    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private float cellSize = 0.25f;
    private List<PlacedItem> placedItems = new();

    void Start()
    {
        grid = new Grid(this, transform, width, height, cellSize);
        
        SaveSystem.Instance.LoadInventory(this);
    }

    public void AddItem(PlacedItem placedItem)
    {
        placedItems.Add(placedItem);

        SaveSystem.Instance.SaveInventory(this);
    }
    
    public void RemoveItem(PlacedItem placedItem)
    {
        placedItems.Remove(placedItem);
        SaveSystem.Instance.SaveInventory(this);
    }

    public Grid GetGrid()
    {
        return grid;
    }

    void Update()
    {
        grid.VisualizeGrid();
    }
}
