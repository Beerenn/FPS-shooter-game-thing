using UnityEngine;

public class PlacedItem : MonoBehaviour
{
    public static PlacedItem Create(Vector3 worldPosition, Vector2Int origin, Item item)
    {
        Transform placedObjectTransform = Instantiate(item.inventoryPrefab, worldPosition, Quaternion.identity).transform;
    
        PlacedItem placedItem = placedObjectTransform.GetComponent<PlacedItem>();
        print(item);
        placedItem.item = item;
        placedItem.origin = origin;

        return placedItem;
    }

    private Item item;
    private Vector2Int origin;
    
    public Item GetItem()
    {
        return item;
    }
}
