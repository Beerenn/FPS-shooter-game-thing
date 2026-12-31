using UnityEditor.Experimental.GraphView;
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
    private PlacedItem.Dir draggedItemDir;

    private PlayerInput input;
    private InputAction mousePos;
    private InputAction clickAction;
    private InputAction useAction;
    private InputAction grabAction;
    private InputAction rotateAction;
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
        rotateAction = input.actions["Rotate"];
        dropAction = input.actions["Drop"];
        exitAction = input.actions["Exit"];

        Inventory = input.actions.FindActionMap("Inventory");
    }

    void Update()
    {
        if (useAction.WasPressedThisFrame())
        {
            grid.GetGridPosFromWorld(Utils.GetMouseWorldPosition(), out int x, out int y);
            PlaceGridObject(grid.GetWorldPosFromCell(x, y), testItem);
        }

        if (clickAction.WasPressedThisFrame())
        {
            GridObject tempGridObject = grid.GetGridObject(Utils.GetMouseWorldPosition());
            if (tempGridObject != null)
            {
                InitiateDrag(tempGridObject);
            }
        }

        if (clickAction.WasReleasedThisFrame() && dragging)
        {
            StopDrag();
        }

        if (rotateAction.WasPressedThisFrame() && dragging)
        {
            draggedItemDir = PlacedItem.GetNextDir(draggedItemDir);
            draggedTransform.rotation *= Quaternion.Euler(0, 0, PlacedItem.GetRotationAngle(draggedItemDir));
            print(draggedItemDir);
        }

        if (dragging)
        {
            Drag();
        }        

        grid.VisualizeGrid();
    }
    private bool PlaceGridObject(Vector3 worldPosition, Item item, PlacedItem.Dir? dir = null)
    {
        grid.GetGridPosFromWorld(worldPosition, out int x, out int y);

        return PlaceGridObject(x, y, item, dir ?? item.defaultDir);
    }
    private bool PlaceGridObject(int x, int y, Item item, PlacedItem.Dir? dir = null)
    {
        if (grid.AreCellsEmpty(item.GetOccupiedCells(new Vector2Int(x, y), dir ?? item.defaultDir)))
        {
            Vector2Int offset = item.GetDirPosOffset(dir ?? item.defaultDir);
            PlacedItem placedItem = PlacedItem.Create(grid.GetWorldPosFromCell(x, y) + new Vector3(offset.x, offset.y) * grid.GetCellSize(), new Vector2Int(x, y), item, dir ?? item.defaultDir);
            foreach (Vector2Int cell in item.GetOccupiedCells(new Vector2Int(x, y), dir ?? item.defaultDir))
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
        draggedItemDir = gridObject.GetPlacedItem().dir;

        dragging = true;

        Destroy(gridObject.GetPlacedItem().gameObject);
        gridObject.ClearPlacedItem();

        Vector2Int offset = selectedItem.GetDirPosOffset(draggedItemDir);
        draggedTransform = InstantiatePlacedObject(selectedItem.inventoryPrefab,
                grid.GetWorldPosFromCell(gridObject.GetCell().x, gridObject.GetCell().y) + new Vector3(offset.x, offset.y)*grid.GetCellSize(),
                Quaternion.Euler(0, 0, PlacedItem.GetRotationAngle(draggedItemDir)), grid.origin).transform;

        startCell = gridObject.GetCell();
    }

    private void Drag()
    {
        grid.GetGridPosFromWorld(Utils.GetMouseWorldPosition(), out int x, out int y);
        
        if (x != -1 && grid.CanPlaceThere(x, y, selectedItem, draggedItemDir))
        {
            Vector2Int offset = selectedItem.GetDirPosOffset(draggedItemDir);
            draggedTransform.position = grid.GetWorldPosFromCell(x, y) + new Vector3(offset.x, offset.y) * grid.GetCellSize();   
        }
    }

    private void StopDrag()
    {
        grid.GetGridPosFromWorld(Utils.GetMouseWorldPosition(), out int x, out int y);
        Destroy(draggedTransform.gameObject);

        if (!PlaceGridObject(x, y, selectedItem, draggedItemDir))
        {
            PlaceGridObject(startCell.x, startCell.y, selectedItem, draggedItemDir);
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
