using UnityEngine;

public class GridObject {
    private Item placedItem;

    public void ClearPlacedItem()
    {
        placedItem = null;
    }

    public void SetPlacedItem(Item item)
    {
        placedItem = item;
    }

    public Item GetPlacedItem()
    {
        return placedItem;
    }

    public bool HasPlacedItem()
    {
        return placedItem != null;
    }
}
