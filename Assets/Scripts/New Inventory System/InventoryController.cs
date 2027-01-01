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
    private Vector2Int mouseOffset;
    private PlacedItem draggedVisual;

    private PlayerInput input;
    private InputAction clickAction;
    private InputAction useAction;
    private InputAction grabAction;
    private InputAction rotateAction;
    private InputAction exitAction;
    private InputAction dropAction;

    private InputActionMap Inventory;


    private bool dragging;

    private Vector2Int startCell;
    private Vector2Int startOffset;

    void Awake()
    {
        grid = new Grid(transform, width, height, cellSize);
    }

    void Start()
    {
        input = FindAnyObjectByType<PlayerInput>();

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
            Rotate();
        }

        if (dragging)
        {
            Drag();
        }

        grid.VisualizeGrid();
    }

    private Vector2Int GetCurrentDragOrigin()
    {
        grid.GetGridPosFromWorld(
            Utils.GetMouseWorldPosition(),
            out int x,
            out int y
        );

        Vector2Int mouseCell = new Vector2Int(x, y);

        return mouseCell
            - mouseOffset
            + selectedItem.GetDirCellOffset(draggedItemDir);
    }

    private void Rotate()
    {
        PlacedItem.Dir previousDir = draggedItemDir;

        draggedItemDir = PlacedItem.GetNextDir(draggedItemDir);

        // Rotate the position of the cell that was originally grabbed.
        mouseOffset = selectedItem.RotateCellOffset(
            mouseOffset,
            previousDir,
            draggedItemDir
        );

        draggedVisual.dir = draggedItemDir;

        draggedVisual.transform.rotation = Quaternion.Euler(
            0,
            0,
            PlacedItem.GetRotationAngle(draggedItemDir)
        );

        Drag();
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
            Vector2Int offsetCell = item.GetDirCellOffset(dir ?? item.defaultDir);

            PlacedItem placedItem = PlacedItem.Create(grid.GetWorldPosFromCell(x, y) + new Vector3(offset.x + offsetCell.x, offset.y + offsetCell.y) * grid.GetCellSize(), new Vector2Int(x, y), item, dir ?? item.defaultDir);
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
        if (!gridObject.HasPlacedItem()) return;

        PlacedItem placedItem = gridObject.GetPlacedItem();

        selectedItem = placedItem.GetItem();
        draggedItemDir = placedItem.dir;

        startCell = placedItem.GetOrigin();

        mouseOffset = gridObject.GetCell() - (
            startCell + selectedItem.GetDirCellOffset(draggedItemDir)
        );

        dragging = true;

        Destroy(placedItem.gameObject);

        draggedVisual = PlacedItem.Create(
            GetItemWorldPosition(startCell, draggedItemDir),
            startCell,
            selectedItem,
            draggedItemDir
        );
    }
    private Vector3 GetItemWorldPosition(Vector2Int origin, PlacedItem.Dir dir)
    {
        Vector2Int offset = selectedItem.GetDirPosOffset(dir);

        return grid.GetWorldPosFromCell(origin.x, origin.y)
            + new Vector3(offset.x, offset.y, 0) * grid.GetCellSize();
    }

    private void Drag()
    {
        grid.GetGridPosFromWorld(
            Utils.GetMouseWorldPosition(),
            out int x,
            out int y
        );
        
        Vector2Int mouseCell = new Vector2Int(x, y);

        Vector2Int origin = mouseCell
            - mouseOffset
            + selectedItem.GetDirCellOffset(draggedItemDir);

        draggedVisual.transform.position =
            GetItemWorldPosition(origin, draggedItemDir);
        
        if (x == -1 || y == -1) {
            draggedVisual.SetBoundingColorRed(true);
            return;
        }
        else if (!grid.AreCellsEmpty(draggedVisual.GetItem().GetOccupiedCells(new Vector2Int(x, y), draggedVisual.dir)))
        {
            draggedVisual.SetBoundingColorRed(true);
        }
        else
        {
            draggedVisual.SetBoundingColorRed(false);
        }
    }

    private Vector2Int GetObjectOriginCell(PlacedItem placedItem)
    {
        Vector2Int objectCell;

        grid.GetGridPosFromWorld(placedItem.transform.position, out int x, out int y);

        objectCell = new Vector2Int(x, y);
        objectCell += placedItem.GetItem().GetDirCellOffset(placedItem.dir);

        return objectCell;
    }

    private void StopDrag()
    {
        Vector2Int origin = GetCurrentDragOrigin();

        if (!PlaceGridObject(
            origin.x,
            origin.y,
            selectedItem,
            draggedItemDir
        ))
        {
            PlaceGridObject(
                startCell.x,
                startCell.y,
                selectedItem,
                draggedItemDir
            );
        }

        Destroy(draggedVisual.gameObject);

        draggedVisual = null;
        dragging = false;
    }
    public static void DestroyPlacedObject(GameObject toDestroy)
    {
        Destroy(toDestroy);
    }
}
