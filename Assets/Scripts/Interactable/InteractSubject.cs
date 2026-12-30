using UnityEditor;
using UnityEngine;

public class InteractSubject : MonoBehaviour
{
    public enum InteractionType{
        pickup,
        animate,
        inventoryObject,
        destroy
    } 

    private float interactColliderRadius = 1f;

    public InteractionType interactType = InteractionType.pickup;
    public Item item;
    [SerializeField] private GameObject inventory;
    // private InventoryControls inventoryControls;
    private CameraManager cameraManager;
    private Transform player;


    void Start()
    {
        player = FindAnyObjectByType<PlayerMovement>().transform;

        // inventoryControls = player.GetComponent<InventoryControls>();

        if (inventory != null)
        {
            inventory.SetActive(false);
        }

        cameraManager = FindAnyObjectByType<CameraManager>();
        

        gameObject.layer = 6;

        SphereCollider interactCollider = gameObject.AddComponent<SphereCollider>();
        interactCollider.isTrigger = true;
        interactCollider.radius = interactColliderRadius;
    }

    public void Interact()
    {
        if (interactType == InteractionType.pickup)
        {
            // inventoryControls.HoldItem(item);
            Destroy(gameObject);
        }

        if (interactType == InteractionType.inventoryObject)
        {
            inventory.SetActive(true);
            cameraManager.InventoryMode(true, inventory.GetComponent<InventoryObject>());
        }
    }
}
