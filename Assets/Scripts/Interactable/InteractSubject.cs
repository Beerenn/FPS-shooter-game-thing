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

    [HideInInspector] public InteractionType interactType = InteractionType.pickup;
    [HideInInspector] public Item item;


    private InventoryObject inventoryObject;

    private PlayerInventory inven;

    void Start()
    {
        gameObject.layer = 6;
        inven = FindAnyObjectByType<PlayerInventory>();

        if (interactType == InteractionType.inventoryObject)
        {
            inventoryObject = GetComponent<InventoryObject>();
        }

        SphereCollider interactCollider = gameObject.AddComponent<SphereCollider>();
        interactCollider.isTrigger = true;
        interactCollider.radius = interactColliderRadius;
    }

    public void Interact()
    {
        if (interactType == InteractionType.pickup)
        {
            if (inven.addItem(item))
            {
                Destroy(gameObject);
            }
        }

        if (interactType == InteractionType.inventoryObject)
        {
            inventoryObject.Open();
        }
    }

    [CustomEditor(typeof(InteractSubject))]
    public class Interact_editor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            var script = (InteractSubject)target;
            
            script.interactType = (InteractionType)EditorGUILayout.EnumPopup("Interaction Type", script.interactType);
        
            if (script.interactType == InteractionType.pickup)
            {
                script.item = EditorGUILayout.ObjectField("Item: ", script.item, typeof(Item),allowSceneObjects:false) as Item;
            }
            if (script.interactType == InteractionType.inventoryObject)
            {
                // If nececssary, put variables for only Inventory Objects here
            }
        } 
    }
}
