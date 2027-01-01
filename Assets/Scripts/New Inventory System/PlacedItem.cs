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

    [SerializeField] private Transform boundingBox;
    [SerializeField] private Material boundingBoxNormal;
    [SerializeField] private Material boundingBoxRed;
    MeshRenderer boundingBoxMaterialRef;

    void Start()
    {
        boundingBoxMaterialRef = boundingBox.GetComponent<MeshRenderer>();
    }

    public static float GetRotationAngle(Dir dir)
    {
        switch (dir)
        {
            default:
            case Dir.down: return 90f;
            case Dir.right: return 0f;
        }
    }

    public static Dir GetNextDir(Dir dir)
    {
        switch (dir)
        {
            default:
            case Dir.down: return Dir.right;
            case Dir.right: return Dir.down;
        }
    }

    public Vector2Int GetOrigin()
    {
        return origin;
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

    public void SetBoundingColorRed(bool isRed)
    {
        if (IsRed() == isRed) return;
        if (isRed && boundingBoxMaterialRef != null)
        {
            boundingBoxMaterialRef.material = boundingBoxRed;
        }
        else
        {
            boundingBoxMaterialRef.material = boundingBoxNormal;
        }
    }

    public bool IsRed()
    {
        if (boundingBoxRed == null) return false;
        return boundingBoxMaterialRef.material == boundingBoxRed;
    }


    private Item item;
    private Vector2Int origin;
    public Dir dir;

    public Item GetItem()
    {
        return item;
    }
}
