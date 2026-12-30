// using UnityEngine;
// using UnityEngine.InputSystem;

// public class InventoryControls : MonoBehaviour
// {
//     private PlayerInput input;
//     private InputAction mousePos;
//     private InputAction clickAction;
//     private InputAction useAction;
//     private InputAction grabAction;
//     private InputAction exitAction;
//     private InputAction dropGameAction;
//     private InputAction dropInvenAction;

//     private InputActionMap Inventory;

//     private bool dragging;

//     private Camera cam;

//     [HideInInspector] public InventoryObject currentInventoryObject;


//     RaycastHit hit;
//     private CameraManager cameraManager;

//     private Vector2 size;
//     private Transform origin;

//     private float snapSize = 0.05f;
//     private Vector3 InitialPos;

//     [SerializeField] private Transform heldParent;
//     [SerializeField] private Transform dropTransform;

//     private Transform selectedObject;
//     private InventoryItem inventoryItem;
//     private Rigidbody rb;

//     public Item heldItem;
//     public GameObject heldObject;
//     private bool holdingItem;

//     void Awake()
//     {
//         cameraManager = FindAnyObjectByType<CameraManager>();

//         cam = FindAnyObjectByType<CameraManager>().GetComponentInChildren<Camera>();

        // input = FindAnyObjectByType<PlayerInput>();

        // mousePos = input.actions["Mouse Position"];
        // clickAction = input.actions["Click"];
        // useAction = input.actions["Equip"];
        // grabAction = input.actions["Grab"];
        // dropGameAction = input.actions["Drop1"];
        // dropInvenAction = input.actions["Drop"];
        // exitAction = input.actions["Exit"];

        // Inventory = input.actions.FindActionMap("Inventory");

        // Inventory.Disable();
//     }

//     void Update()
//     {
//         if (currentInventoryObject != null)
//         {
//             Ray ray = cam.ScreenPointToRay(mousePos.ReadValue<Vector2>());
//             Physics.Raycast(ray, out hit);   
//         }
//     }
//     void FixedUpdate()
//     {

//         if (clickAction.ReadValue<float>() == 0 && dragging && !holdingItem)
//         {
//             Invoke(nameof(StopDrag), 0.05f);
//         }
//         else if((clickAction.ReadValue<float>() == 1 && dragging) || (dragging && holdingItem))
//         {
//             Drag(selectedObject, hit.point);

//             if (holdingItem && clickAction.ReadValue<float>() == 1)
//             {
//                 StopDrag();
//             }
//         }
//         else if (clickAction.ReadValue<float>() == 1 && !dragging)
//         {
//             StartDragging();
//         }
//     }

//     public Vector3 SnapToGrid(Vector3 pos)
//     {
//         Vector3 currentPos = ToInventoryPos(pos);
        
//         Vector3 newPos = ToWorldPos(new Vector3( Mathf.Round( currentPos.x / snapSize ) * snapSize,
//                               Mathf.Round( currentPos.y / snapSize ) * snapSize,
//                               Mathf.Round( currentPos.z / snapSize ) * snapSize ));
        
//         return newPos;
//     }

//     public Vector3 ClampPosToGrid(Vector3 position, Vector3 scale)
//     {
//         Vector3 returnAdjsuted = position;

//          if (Mathf.Abs(position.x) + (scale.x/2) > (size.x/2))
//         {
//             if (position.x + (scale.x/2) > size.x/2)
//             {
//                  returnAdjsuted.x = size.x / 2 - scale.x/2;
//             }
//             else
//             {
//                 returnAdjsuted.x = -(size.x / 2) + scale.x/2;
//             }
//         }

//         if(Mathf.Abs(position.z) + (scale.z/2) > (size.y / 2))
//         {
//             if (position.z + (scale.z/2) > size.y/2)
//             {
//                  returnAdjsuted.z = size.y / 2 - scale.z/2;
//             }
//             else
//             {
//                 returnAdjsuted.z = -(size.y / 2) + scale.z/2;
//             }
//         }


//         return returnAdjsuted;
//     }

//     public Vector3 ToWorldPos(Vector3 inventoryPosition)
//     {
//         return origin.TransformPoint(inventoryPosition);
//     }
//     public Vector3 ToInventoryPos(Vector3 inventoryPosition)
//     {
//         return origin.InverseTransformPoint(inventoryPosition);
//     }

//     public void Drag(Transform toMove, Vector3 point)
//     {
//         Vector3 newPos;

//         newPos = point;
//         newPos = ToInventoryPos(newPos);
//         newPos.y = 0f;

//         newPos = ClampPosToGrid(newPos, toMove.localScale);

//         newPos = ToWorldPos(newPos);

//         rb.MovePosition(SnapToGrid(newPos));
//     }

//     public void InitiateDrag(bool doSelectObject = true)
//     {       
//         dragging = true;
        
//         if (doSelectObject)
//         {
//             InitialPos = ToInventoryPos(hit.transform.position);
//             selectedObject = hit.transform;
//         }
        
//         inventoryItem = selectedObject.GetComponent<InventoryItem>();
//         rb = selectedObject.GetComponent<Rigidbody>();

//         rb.constraints = RigidbodyConstraints.FreezeRotation;
//     }

//     public void StopDrag()
//     {
//         if (inventoryItem.isIntersecting())
//         {
//             if (holdingItem)
//             {
//                 return;
//             }
//             else
//             {
//                 PlaceBack();
//             }
            
//         }
//         dragging = false;

//         rb.constraints = RigidbodyConstraints.FreezeAll;
//         if (holdingItem) {holdingItem = false;}
//     }

//     void OnEnable()
//     {
//         useAction.performed += UseSelected;
//         grabAction.performed += GrabSelected;
//         dropGameAction.performed += DropItemFromHands;
//         dropInvenAction.performed += DropItemFromInven;
//         exitAction.performed += InventoryExit;
//     }

//     void OnDisable()
//     {
//         useAction.performed -= UseSelected;
//         dropGameAction.performed -= DropItemFromHands;
//         dropInvenAction.performed -= DropItemFromInven;
//         grabAction.performed -= GrabSelected;
//         exitAction.performed -= InventoryExit;
//     }

//     void StartDragging()
//     {
//         if (hit.transform != null)
//         {
//             if (hit.transform.tag == "ITEM")
//             {
//                 InitiateDrag();   
//                 dragging = true;
//             }
//         }
//     }

//     void PlaceBack()
//     {
//         print("hello");
//         rb.MovePosition(ToWorldPos(InitialPos));
//         dragging = false;
//     }

//     void InventoryExit(InputAction.CallbackContext obj)
//     {
//         cameraManager.InventoryMode(false);

//         if (holdingItem)
//         {
//             HoldItem(heldItem);
//             Destroy(selectedObject);
//             dragging = false;
//         }
//         else if (dragging)
//         {
//             StopDrag();
//         }

//         currentInventoryObject.gameObject.SetActive(false);
//         currentInventoryObject = null;
//     }

//     void UseSelected(InputAction.CallbackContext obj)
//     {
//         if (hit.transform != null)
//         {
            
//         }
//     }
//     void GrabSelected(InputAction.CallbackContext obj)
//     {
//         if (hit.transform != null)
//         {
            
//         }
//     }

//     public void OpenInventoryControls(InventoryObject toOpen)
//     {
//         currentInventoryObject = toOpen;

//         size = currentInventoryObject.size;
//         origin = currentInventoryObject.origin;
//         snapSize = currentInventoryObject.snapSize;

//         if (holdingItem)
//         {
//             PlaceItem();
//             InitiateDrag(false);
//         }
//     }

//     public void HoldItem(Item item)
//     {
//         if (holdingItem)
//         {
//             DropItemFromHands(new InputAction.CallbackContext());
//         }
//         heldItem = item;
//         holdingItem = true;

//         heldObject = Instantiate(item.equipPrefab, heldParent.position, heldParent.rotation, heldParent);
//     }

//     public void DropItemFromInven(InputAction.CallbackContext obj)
//     {
//         Instantiate(inventoryItem.item.dropPrefab, dropTransform.position, dropTransform.rotation);
//         Destroy(selectedObject.gameObject);
//         selectedObject = null;

//         print("Dropped");
//     }
//     public void DropItemFromHands(InputAction.CallbackContext obj)
//     {
//         Instantiate(heldItem.dropPrefab, dropTransform.position, dropTransform.rotation);
//         Destroy(heldObject);
//         holdingItem = false;
//     }


//     public void PlaceItem()
//     {
//         GameObject temp = Instantiate(heldItem.displayPrefab, origin.position, origin.rotation);

//         temp.transform.parent = currentInventoryObject.transform;

//         selectedObject = temp.transform;
//         Destroy(heldObject);
//     }
// }
