using System.Collections.Generic;
using UnityEngine;

public class InventoryObject : MonoBehaviour
{
    [SerializeField] public Vector2 size;
    [SerializeField] public Transform origin;

    public Transform cameraPlacementTarget;
    public float snapSize = 0.05f;

    void Start()
    {
        size.x =
            Mathf.Round(origin.lossyScale.x / snapSize) * snapSize;
        size.y =
            Mathf.Round(origin.lossyScale.z / snapSize) * snapSize;

        origin.localScale = new Vector3(size.x, origin.localScale.y, size.y);
    }

    public void AddItem(Item item)
    {
        // GameObject newItem = Instantiate(item.displayPrefab, origin.position, origin.rotation);

        // newItem.transform.parent = origin;
    }
    public void RemoveItem(Item item)
    {
        foreach (Transform child in origin)
        {
            if (GetComponent<InventoryItem>().item == item)
            {
                Destroy(child.gameObject);
                break;
            }
        }
    }
}
