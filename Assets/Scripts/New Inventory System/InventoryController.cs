using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
public class InventoryController : MonoBehaviour
{
    public static InventoryController Instance {get; private set;}

    [SerializeField] private List<Item> testItem1;
    private Item selectedItem;
    private PlacedItem.Dir draggedItemDir;
    private Vector2Int mouseOffset;
    private PlacedItem draggedVisual;
    private Grid grid;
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

    void Awake()
    {
        Instance = this;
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
        Vector3 mouseWorldPos = Utils.GetMouseWorldPosition(out RaycastHit hit);
        if (hit.transform != null) {
            grid = hit.transform.GetComponent<Inventory>().GetGrid();
        }

        bool gridExists = grid != null;
        if (useAction.WasPressedThisFrame() && gridExists)
        {
            grid.GetGridPosFromWorld(mouseWorldPos, out int x, out int y);
            
            PlaceGridObject(grid.GetWorldPosFromCell(x, y), testItem1[Random.Range(0, testItem1.Count)]);
        }

        if (clickAction.WasPressedThisFrame() && gridExists)
        {
            GridObject tempGridObject = grid.GetGridObject(mouseWorldPos);
            if (tempGridObject != null)
            {
                InitiateDrag(tempGridObject);
            }
        }

        if (clickAction.WasReleasedThisFrame() && dragging && gridExists)
        {
            StopDrag();
        }

        if (rotateAction.WasPressedThisFrame() && dragging && gridExists)
        {
            Rotate();
        }

        if (dragging && gridExists)
        {
            Drag();
        }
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

            grid.GetInventory().AddItem(placedItem);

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

        grid.GetInventory().RemoveItem(placedItem);
        Destroy(placedItem.gameObject);

        draggedVisual = PlacedItem.Create(
            GetItemWorldPosition(startCell, draggedItemDir),
            startCell,
            selectedItem,
            draggedItemDir
        );

        
        dragging = true;
        foreach (Vector2Int cell in placedItem.GetItem().GetOccupiedCells(
            placedItem.GetOrigin(), placedItem.dir))
        {
            grid.GetGridObject(cell.x, cell.y).ClearPlacedItem();
        }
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
        
        if (x == -1 || y == -1) {
            draggedVisual.SetBoundingColorRed(true);
            return;
        }
        else if (!grid.AreCellsEmpty(draggedVisual.GetItem().GetOccupiedCells(new Vector2Int(draggedVisual.GetOrigin().x, draggedVisual.GetOrigin().y), draggedVisual.dir)))
        {
            draggedVisual.SetBoundingColorRed(true);
        }
        else
        {
            draggedVisual.SetBoundingColorRed(false);
        }
        
        Vector2Int origin = mouseCell
            - mouseOffset
            + selectedItem.GetDirCellOffset(draggedItemDir);

        draggedVisual.transform.position =
            GetItemWorldPosition(origin, draggedItemDir);
    
    }

    // private Vector2Int GetObjectOriginCell(PlacedItem placedItem)
    // {
    //     Vector2Int objectCell;

    //     grid.GetGridPosFromWorld(placedItem.transform.position, out int x, out int y);

    //     objectCell = new Vector2Int(x, y);
    //     objectCell += placedItem.GetItem().GetDirCellOffset(placedItem.dir);

    //     return objectCell;
    // }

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
}
