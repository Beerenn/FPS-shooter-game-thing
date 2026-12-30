using UnityEngine;
using UnityEngine.InputSystem;
public class InventoryController : MonoBehaviour
{
    Grid grid;

    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private float cellSize;
    [SerializeField] private Item testItem;
    private Item selectedItem;
    private Transform draggedTransform;

    private PlayerInput input;
    private InputAction mousePos;
    private InputAction clickAction;
    private InputAction useAction;
    private InputAction grabAction;
    private InputAction exitAction;
    private InputAction dropAction;

    private InputActionMap Inventory;

    private bool dragging;

    private Vector2Int startCell;

    void Awake()
    {
       grid = new Grid(transform, width, height, cellSize);
    }

    void Start()
    {
        input = FindAnyObjectByType<PlayerInput>();

        mousePos = input.actions["Mouse Position"];
        clickAction = input.actions["Click"];
        useAction = input.actions["Equip"];
        grabAction = input.actions["Grab"];
        dropAction = input.actions["Drop"];
        exitAction = input.actions["Exit"];

        Inventory = input.actions.FindActionMap("Inventory");
    }

    void Update()
    {
        if (useAction.WasPressedThisFrame())
        {
            grid.GetGridPos(Utils.GetMouseWorldPosition(), out int x, out int y);
            PlaceGridObject(grid.GetWorldPosFromCell(x, y), testItem);
        }

        if (clickAction.WasPressedThisFrame())
        {
            InitiateDrag(grid.GetGridObject(Utils.GetMouseWorldPosition()));
        }

        if (clickAction.WasReleasedThisFrame() && dragging)
        {
            StopDrag();
        }

        if (dragging)
        {
            Drag();
        }        

        grid.VisualizeGrid();
    }

    private bool PlaceGridObject(Vector3 worldPosition, Item item)
    {
        grid.GetGridPos(worldPosition, out int x, out int y);

        return PlaceGridObject(x, y, item);
    }
    private bool PlaceGridObject(int x, int y, Item item)
    {
        if (grid.AreCellsEmpty(item.GetOccupiedCells(new Vector2Int(x, y))))
        {
            PlacedItem placedItem = PlacedItem.Create(grid.GetWorldPosFromCell(x, y), new Vector2Int(x, y), item);

            foreach (Vector2Int cell in item.GetOccupiedCells(new Vector2Int(x, y)))
            {
                GridObject gridObject = grid.GetGridObject(cell.x, cell.y);
                gridObject.SetPlacedItem(placedItem);
            }

            return true;
        }

        return false;
    }

    private void InitiateDrag(GridObject gridObject)
    {
        if (!gridObject.HasPlacedItem()) {return;}
        selectedItem = gridObject.GetPlacedItem().GetItem();

        dragging = true;

        Destroy(gridObject.GetPlacedItem().gameObject);
        gridObject.ClearPlacedItem();

        draggedTransform = InstantiatePlacedObject(selectedItem.inventoryPrefab,
                 grid.GetWorldPosFromCell(gridObject.GetCell().x, gridObject.GetCell().y),
                 Quaternion.identity, grid.origin).transform;

        startCell = gridObject.GetCell();
    }

    private void Drag()
    {
        grid.GetGridPos(Utils.GetMouseWorldPosition(), out int x, out int y);
        draggedTransform.position = grid.GetWorldPosFromCell(x, y);
    }

    private void StopDrag()
    {
        grid.GetGridPos(Utils.GetMouseWorldPosition(), out int x, out int y);
        Destroy(draggedTransform.gameObject);

        if (!PlaceGridObject(x, y, selectedItem))
        {
            PlaceGridObject(startCell.x, startCell.y, selectedItem);
        }

        dragging = false;
    }
    public static GameObject InstantiatePlacedObject(GameObject toInstantiate, Vector3 position, Quaternion rotation, Transform parent)
    {
        GameObject gO = Instantiate(toInstantiate, position, rotation);
        gO.transform.parent = parent;
        return gO;
    }

    public static void DestroyPlacedObject(GameObject toDestroy)
    {
        Destroy(toDestroy);
    }
}
