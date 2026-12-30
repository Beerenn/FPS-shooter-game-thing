using UnityEngine;

public class GridObject
{
    private PlacedItem placedItem;
    private Grid parentGrid;
    private Vector2Int cell;

    public void ClearPlacedItem()
    {
        placedItem = null;
    }

    public Vector2Int GetCell()
    {
        return cell;
    }

    public void Initialize(Grid parentGrid, Vector2Int cell)
    {
        this.parentGrid = parentGrid;
        this.cell = cell;
    }

    public void SetPlacedItem(PlacedItem item)
    {

        placedItem = item;
    }

    public PlacedItem GetPlacedItem()
    {
        return placedItem;
    }

    public bool HasPlacedItem()
    {
        return placedItem != null;
    }
}
