using UnityEngine;

public class PlacedItem : MonoBehaviour
{
    public enum Dir
    {
        right,
        down,
        left,
        up
    }

    public static float GetRotationAngle(Dir dir)
    {
        switch (dir)
        {
            default:
            case Dir.down: return 90f;
            case Dir.left: return 180f;
            case Dir.up: return 270f;
            case Dir.right: return 0f;
        }
    }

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

    public static PlacedItem Create(Vector3 worldPosition, Vector2Int origin, Item item, Dir dir)
    {
        Transform placedObjectTransform = Instantiate(item.inventoryPrefab, worldPosition, Quaternion.Euler(0, 0, GetRotationAngle(dir))).transform;
    
        PlacedItem placedItem = placedObjectTransform.GetComponent<PlacedItem>();
        
        placedItem.item = item;
        placedItem.origin = origin;
        placedItem.dir = dir;

        return placedItem;
    }

    private Item item;
    private Vector2Int origin;
    public Dir dir;

    public Item GetItem()
    {
        return item;
    }
}
