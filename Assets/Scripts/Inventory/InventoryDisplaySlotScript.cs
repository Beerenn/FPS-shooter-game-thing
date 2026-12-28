using UnityEditor;
using UnityEngine;

public class InventoryDisplaySlotScript : MonoBehaviour
{
    public Item.ItemType type;

    public enum SlotType
    {
        bag,
        hotbar,
        inventoryObject
    }

    public SlotType slotType;
    private SphereCollider interactionColl;

    public Item displayedItem;
    public GameObject displayObject;

    bool displaying = false;
    [SerializeField] private float interactRadius = 3f;

    void Start()
    {
        interactionColl = gameObject.AddComponent<SphereCollider>();

        interactionColl.isTrigger = true;
        interactionColl.radius = interactRadius;

        gameObject.GetComponent<MeshRenderer>().enabled = false;
    }

    public void GenerateDisplayed()
    {
        displaying = true;
        if (displayedItem == null) {return;}

        displayObject = Instantiate(displayedItem.prefab, transform.position, transform.rotation);

        displayObject.transform.parent = transform;
        displayObject.layer = 7;
    }

    public void DestroyDisplayed()
    {
        displaying = false;
        Destroy(displayObject);
    }

    public void ChangeDisplayedItem(Item item)
    {
        if (displayedItem == item && displaying)
        {
            return;
        }

        displayedItem = item;
        DestroyDisplayed();
        GenerateDisplayed();
    }
}
