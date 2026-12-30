using UnityEngine;
using UnityEngine.InputSystem;
public class InventoryController : MonoBehaviour
{
    Grid grid;

    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private float cellSize;
    [SerializeField] private Item item;

    void Start()
    {
       grid = new Grid(transform, width, height, cellSize);
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            CreateGridObject(Utils.GetMouseWorldPosition());
        }
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            Debug.Log(grid.GetValue(Utils.GetMouseWorldPosition()));
        }

        grid.VisualizeGrid();
    }

    private void CreateGridObject(Vector3 worldPosition)
    {
        grid.GetGridPos(worldPosition, out int x, out int y);

        if (grid.isValidCell(x, y))
        {
            GridObject gridObject = grid.GetGridObject(worldPosition);
            if (gridObject.GetPlacedItem() == null)
            {
                gridObject.SetPlacedItem(item);
                Instantiate(item.inventoryPrefab, grid.GetWorldPosFromCell(x, y), Quaternion.identity);
            }
        }
    }
}
